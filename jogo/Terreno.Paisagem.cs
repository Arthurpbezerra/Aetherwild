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
            int casca=r.Tipo.Casca,folha=r.Tipo.InicioFolhas;
            float raio=r.Tipo.Raio*s;
            Caixa(0,x,y,r.Z-1,2*raio,2.6f*s,2*raio,casca);
            Caixa(0,x,y,r.Z,1.55f*raio,h*.62f,1.55f*raio,casca+1);
            Caixa(0,x,y,r.Z+h*.59f,raio,h*.41f,raio,casca+2);
            float fase=(r.X*13+r.Y*7)%17;
            for(int d=0;d<4;d++)
            {
                float a=d*Mathf.Pi/2;
                float dx=Mathf.Cos(a),dy=Mathf.Sin(a);
                void Ramo(float z,float alcance,float esp,int id,bool folhas=false)
                {
                    Caixa(0,x,y,z,esp+Mathf.Abs(dx)*alcance,esp,esp+Mathf.Abs(dy)*alcance,
                        id,dx*alcance/2,dy*alcance/2,folhas);
                }
                float f=Mathf.Sin(fase+d*2);
                if(r.Tipo.Tipo==TipoArvore.Pinheiro)
                {
                    for(int i=0;i<6;i++)
                    {
                        float z=r.Z+h*(.18f+.145f*i);
                        float l=(7.6f-i*1.21f)*s;
                        if(d==0)Caixa(0,x,y,z,l*1.23f,h*.158f,l*1.23f,folha+4+i*3,0,0,true);
                        float alcance=l*(.81f+.12f*Mathf.Sin(fase+i+d*2));
                        if(i<3)Ramo(z,alcance*.84f,s,casca+1);
                        Ramo(z+s*(.4f+.4f*f),alcance,l*.34f+.6f*s,folha+6+i*3,true);
                    }
                }
                else
                {
                    float z=r.Z+h*(.48f+.08f*d);
                    float l=(3.6f+f)*s;
                    Ramo(z,l,1.3f*s,casca+1);
                    Caixa(0,x,y,z,s,3*s,s,casca+2,dx*l,dy*l);
                    if(r.Tipo.Tipo==TipoArvore.Morta)continue;
                    float baseCopa=z+2*s;
                    Caixa(0,x,y,baseCopa,7*s,6*s,7*s,folha+7+d,dx*l,dy*l,true);
                    Caixa(0,x,y,baseCopa+4*s,5*s,4*s,5*s,folha+14+d,dx*l,dy*l,true);
                    if(d==0)Caixa(0,x,y,r.Z+h*.82f,9*s,9*s,9*s,folha+16,0,0,true);
                }
            }
        }

        foreach(var (x,y,coluna) in vila!.ColunasLod())
        {
            int solo=vila.Amostrar(x,y).Topo;
            foreach(var (baseZ,altura,id) in Povoado.FaixasLod(coluna))
            {
                int apoio=baseZ==solo+1?2:0;
                Caixa(1,x+.5f,y+.5f,baseZ-apoio,1,altura+apoio,1,id);
            }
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
            float l=tufo?.5f:1.5f;
            Caixa(2,x+.5f,y+.5f,z,l,tufo?.78f:.85f,l,pedra?69:tufo?71:72,0,0,!pedra);
            if(!tufo)Caixa(2,x+.5f,y+.5f,z+.8f,l*.68f,pedra?.4f:.65f,l*.72f,
                pedra?70:73,.17f,-.1f,!pedra);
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
