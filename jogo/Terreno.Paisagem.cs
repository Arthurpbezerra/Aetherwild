using Godot;
using Cubetuzas.WorldGen;
using System.Collections.Generic;
using System.Linq;

public partial class Terreno
{
    private readonly Node3D paisagem=new();
    private readonly ShaderMaterial materialLod=new();
    private readonly record struct PecaLod(Transform3D Transformacao,Color Cor,Color Dados);
    private static readonly string[] perfis=["Econômica","Equilibrada","Alta","Ultra"];
    // Árvores, arquitetura e vegetação baixa.
    private static readonly Vector3[] limitesLod=[new(96,128,48),new(160,224,64),new(256,384,96),new(384,512,128)];

    private readonly List<(MultiMeshInstance3D No,int Tipo,Vector2 Min,Vector2 Max)> setoresLod=new();
    private Vector2 centroLod=Vector2.Inf;

    private void FiltrarSetores(Vector2 centro)
    {
        // A distância usa a raiz, igual ao shader. A folga cobre o intervalo entre revisões.
        if(centro.DistanceSquaredTo(centroLod)<64)return;
        centroLod=centro;
        foreach(var (no,tipo,min,max) in setoresLod)
        {
            float raio=limitesLod[vistaAtual][tipo]+8;
            bool visivel=centro.DistanceSquaredTo(centro.Clamp(min,max))<=raio*raio;
            if(no.Visible!=visivel)no.Visible=visivel;
        }
    }

    private void MontarPaisagem()
    {
        materialLod.Shader=GD.Load<Shader>("res://Paisagem.gdshader");
        materialLod.SetShaderParameter("instalados",texturaResidentes!);
        AddChild(paisagem);
        var grupos=new Dictionary<(int,int,int),List<PecaLod>>();
        const int lado=Escalas.Mapa*Escalas.BlocosPorCelula;
        void Caixa(int tipo,float x,float y,float z,float largura,float altura,float fundo,int id,
            float dx=0,float dy=0,bool detalhe=false)
        {
            var grupo=((int)x/128,(int)y/128,tipo);
            if(!grupos.TryGetValue(grupo,out var lista))grupos[grupo]=lista=new();
            var t=new Transform3D(Basis.Identity.Scaled(new Vector3(largura,altura,fundo)),
                new Vector3(x+dx,z+altura/2,-y-dy));
            var c=Cores[id];
            lista.Add(new(t,new Color(c.X,c.Y,c.Z),new Color(x,-y,tipo,detalhe?1:0)));
        }

        int arvores=0;
        foreach(var r in vegetacao!.Raizes(0,0,lado-1,lado-1))
        {
            if(vila!.Reservado(r.X,r.Y))continue;
            arvores++;
            float x=r.X+.5f,y=r.Y+.5f,s=Arvore.EscalaEm(Semente,r.X,r.Y);
            float h=r.Tipo.Tronco*s;
            Caixa(0,x,y,r.Z-3,2*s,h+3,2*s,r.Tipo.Casca+1);
            int folha=r.Tipo.InicioFolhas;
            if(r.Tipo.Tipo==TipoArvore.Pinheiro)
            {
                for(int i=0;i<5;i++)
                {
                    float l=(10-1.75f*i)*s;
                    Caixa(0,x,y,r.Z+h*(.16f+.17f*i),l,.19f*h,l,folha+5+i*3);
                    Caixa(0,x,y,r.Z+h*(.18f+.17f*i),l+5,2*s,l*.5f,folha+7+i*3,detalhe:true);
                    Caixa(0,x,y,r.Z+h*(.18f+.17f*i),l*.5f,2*s,l+5,folha+7+i*3,detalhe:true);
                }
            }
            else if(r.Tipo.Tipo==TipoArvore.Carvalho)
            {
                Caixa(0,x,y,r.Z+h*.68f,13*s,8*s,13*s,folha+8);
                Caixa(0,x,y,r.Z+h*1.35f,9*s,4*s,9*s,folha+15);
                foreach(int d in new[]{-1,1})
                {
                    Caixa(0,x,y,r.Z+h*.76f,6*s,5*s,8*s,folha+11,d*6*s,0,true);
                    Caixa(0,x,y,r.Z+h*.81f,8*s,6*s,5*s,folha+12,0,d*6*s,true);
                }
            }
            else
            {
                Caixa(0,x,y,r.Z+h*.6f,7*s,s,s,67);
                Caixa(0,x,y,r.Z+h*.8f,s,s,5*s,68);
            }
        }

        foreach(var (x,y,coluna) in vila!.ColunasLod())
        foreach(var (baseZ,altura,id) in Povoado.FaixasLod(coluna))
        {
            int apoio=baseZ==vila.Z+1?2:0;
            Caixa(1,x+.5f,y+.5f,baseZ-apoio,1,altura+apoio,1,id);
        }
        foreach(var item in vila.TelhadosLod())
        {
            var p=item.Posicao;
            // A fileira tem dois blocos no eixo local de profundidade.
            bool lateral=Mathf.Abs(Mathf.Sin(item.Giro))>.5f;
            Caixa(1,p.X,p.Y,p.Z,lateral?2:1,1.125f,lateral?1:2,item.Variante==1?104:106);
        }

        for(int y=0;y<lado;y++)
        for(int x=0;x<lado;x++)
        {
            if(!vegetacao.Detalhe(x,y,out int z,out bool pedra,out bool tufo) || vila.Reservado(x,y))continue;
            float l=tufo?.65f:1.65f;
            Caixa(2,x+.5f,y+.5f,z-1,l,tufo?1.8f:2.5f,l,pedra?69:tufo?71:72);
        }

        var cubo=new BoxMesh();
        foreach(var lista in grupos.Values)
        {
            var lote=new MultiMesh{Mesh=cubo,TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,
                UseColors=true,UseCustomData=true,InstanceCount=lista.Count};
            var min=Vector2.Inf;
            var max=-Vector2.Inf;
            for(int i=0;i<lista.Count;i++)
            {
                var raiz=new Vector2(lista[i].Dados.R,lista[i].Dados.G);
                min=min.Min(raiz);
                max=max.Max(raiz);
                lote.SetInstanceTransform(i,lista[i].Transformacao);
                lote.SetInstanceColor(i,lista[i].Cor);
                lote.SetInstanceCustomData(i,lista[i].Dados);
            }
            var grupo=new MultiMeshInstance3D{Multimesh=lote,MaterialOverride=materialLod,
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
            setoresLod.Add((grupo,(int)lista[0].Dados.B,min,max));
            paisagem.AddChild(grupo);
        }
        GD.Print($"LOD árvores={arvores} grupos={grupos.Count} peças={grupos.Values.Sum(l=>l.Count)}");
    }
}
