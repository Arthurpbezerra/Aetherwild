using Godot;
using Cubetuzas.Figuras;
using Cubetuzas.WorldGen;
using Cubetuzas.Voxels;
using System;
using System.Collections.Generic;

public partial class Terreno
{
    private bool contatoAtivo;
    private readonly PlaneMesh planoContato=new(){Size=Vector2.One};
    private readonly List<MeshInstance3D> apoios=new();

    private void PrepararContato()
    {
        if(!luzVibrante)return;
        var args=OS.GetCmdlineUserArgs();
        // Comparação isolada da 24j, sem empilhar SSAO e sombras locais.
        bool nativo=Array.IndexOf(args,"--ssao-24j")>=0;
        atmosfera.SsaoRadius=.55f;
        atmosfera.SsaoIntensity=.85f;
        atmosfera.SsaoPower=1.1f;
        atmosfera.SsaoDetail=.3f;
        atmosfera.SsaoEnabled=nativo;
        contatoAtivo=!nativo && Array.IndexOf(args,"--sem-contato")<0 && Array.IndexOf(args,"--validar-24i")<0;
        planoContato.Material=new ShaderMaterial{Shader=GD.Load<Shader>("res://Contato.gdshader")};
        for(int i=0;i<5;i++)
        {
            var no=new MeshInstance3D{Mesh=planoContato,Visible=false,
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};
            apoios.Add(no);
            AddChild(no);
        }
    }

    private void AlternarContato()
    {
        atmosfera.SsaoEnabled=false;
        contatoAtivo=!contatoAtivo;
        foreach(var lote in lotes.Values)
            if(lote.No.GetNodeOrNull<Node3D>("Apoios") is {} grupo)grupo.Visible=contatoAtivo;
        AtualizarContato();
    }

    // Uma chamada por lote. O pivô de cada VOX está na base e o recorte acompanha sua orientação.
    private void ApoiarObjetos(Node3D raiz,List<ObjetoVox> itens)
    {
        if(!luzVibrante)return;
        var poses=new List<Transform3D>();
        foreach(var item in itens)
        {
            bool movel=item.Tipo is "Chair_Wood" or "Table_Wood" or "Bookshelf_Wood" or "Bed_Wood";
            float tamanho=item.Tipo switch
            {
                "Rock_Field" or "Bush_Berry"=>.98f,
                "Mushroom_Grove" or "Flower_Meadow" or "Herb_Sprig"=>.6f,
                "Sign_Road"=>.72f,
                _=>0
            };
            if(!movel && tamanho==0)continue;
            var pos=MalhaGodot.World(item.Posicao)+Vector3.Up*.008f;
            var giro=new Basis(Vector3.Up,item.Giro);
            void Inserir(Vector3 p,float x,float z)=>poses.Add(new(giro*Basis.FromScale(new(x,1,z)),p));
            if(!movel)
            {
                float d=tamanho*Math.Min(1,item.Escala);
                Inserir(pos,d,d);
                continue;
            }
            var caixa=modelosVox[Arquivo(item)].GetAabb();
            float largura=caixa.Size.X, fundo=caixa.Size.Z;
            var meio=caixa.GetCenter();
            pos+=giro*new Vector3(meio.X,0,meio.Z);
            Inserir(pos,largura+.44f,fundo+.44f);
            for(int x=-1;x<=1;x+=2)
            for(int z=-1;z<=1;z+=2)
                Inserir(pos+giro*new Vector3(x*(largura*.5f-.12f),0,z*(fundo*.5f-.12f)),.53f,.53f);
        }
        if(poses.Count==0)return;
        var instancias=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,
            Mesh=planoContato,InstanceCount=poses.Count};
        for(int i=0;i<poses.Count;i++)instancias.SetInstanceTransform(i,poses[i]);
        var grupo=new Node3D{Name="Apoios",Visible=contatoAtivo};
        grupo.AddChild(new MultiMeshInstance3D{Name="Manchas",Multimesh=instancias,
            CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
        raiz.AddChild(grupo);
    }

    private void AtualizarContato()
    {
        if(apoios.Count==0)return;
        void Apoio(int indice,Vector3 p,float altura,float diametro)
        {
            var contato=apoios[indice];
            int x=Mathf.FloorToInt(p.X),y=Mathf.FloorToInt(-p.Z);
            int piso=Mathf.RoundToInt(altura);
            float distancia=Mathf.Abs(altura-piso);
            bool Sustenta(int a,int b)=>Liquido.Bloqueia(Mundo.Ler(a,b,piso-1)) && Mundo.Ler(a,b,piso)!=Liquido.Id;
            if(distancia>.25f || !Sustenta(x,y))return;
            contato.Position=new(p.X,piso+.009f,p.Z);
            float tamanho=diametro*(1-distancia*2);
            // Encolher junto a degraus e bordas em vez de projetar no vazio.
            float u=p.X-x,v=-p.Z-y;
            if(u<tamanho/2 && !Sustenta(x-1,y))tamanho=2*u;
            if(1-u<tamanho/2 && !Sustenta(x+1,y))tamanho=2*(1-u);
            if(v<tamanho/2 && !Sustenta(x,y-1))tamanho=2*v;
            if(1-v<tamanho/2 && !Sustenta(x,y+1))tamanho=2*(1-v);
            if(tamanho<.02f)return;
            contato.Scale=new(tamanho,1,tamanho);
            contato.Visible=true;
        }
        void Pes(Avatar figura,int inicio)
        {
            if(!figura.Raiz.Visible)return;
            for(int i=0;i<2;i++)
            {
                var pe=figura[i==0?Osso.PeD:Osso.PeE].GlobalPosition;
                var escala=figura.Raiz.Scale.Y;
                Apoio(inicio+i,pe,pe.Y-2f*(float)Escalas.VoxelFigura*escala,.72f*escala);
            }
        }
        foreach(var apoio in apoios)apoio.Visible=false;
        if(!contatoAtivo)return;
        if(Jogador.NoChao && !Jogador.Nadando)Pes(Personagem,0);
        if(nara!=null)Pes(nara,2);
        if(figuraAnimal?.Raiz.Visible==true && animal!=null)
            Apoio(4,figuraAnimal.Raiz.GlobalPosition,animal.Posicao.Z,1.05f*Escalas.PorteBrumelo);
    }
}
