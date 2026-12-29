using Godot;
using Cubetuzas.Exploracao;

namespace Cubetuzas.Figuras;

internal sealed class CascardoVisual
{
    internal readonly Node3D Raiz=new(){Name="Cascardo"};
    private readonly Node3D casco=new();
    private readonly Node3D[] patas=new Node3D[6];
    private readonly StandardMaterial3D quitina=new(){AlbedoColor=new Color("137778")};
    private readonly StandardMaterial3D cobre=new(){AlbedoColor=new Color("FFB145")};

    internal CascardoVisual()
    {
        var sombra=new StandardMaterial3D{AlbedoColor=new Color("292037")};
        var borda=new StandardMaterial3D{AlbedoColor=new Color("40C6AD")};
        static MeshInstance3D Bloco(Node3D pai,Vector3 p,Vector3 tamanho,Material cor)
        {
            var bloco=new MeshInstance3D{Position=p,Mesh=new BoxMesh{Size=tamanho,Material=cor}};
            pai.AddChild(bloco);
            return bloco;
        }
        Raiz.AddChild(casco);
        casco.Position=new(0,.64f,0);
        Bloco(casco,new(0,-.10f,0),new(.91f,.47f,1.02f),sombra);
        Bloco(casco,new(0,.06f,.48f),new(.74f,.44f,.35f),sombra);
        for(int i=0;i<2;i++)
        {
            int lado=i*2-1;
            Bloco(casco,new(lado*.28f,.19f,-.11f),new(.51f,.42f,.96f),quitina);
            Bloco(casco,new(lado*.23f,.47f,-.12f),new(.40f,.17f,.71f),borda);
            Bloco(casco,new(lado*.19f,.06f,.67f),new(.18f,.10f,.05f),cobre);
            Bloco(casco,new(lado*.34f,-.14f,.64f),new(.12f,.19f,.22f),borda);
            for(int j=0;j<3;j++)
                patas[i*3+j]=Bloco(Raiz,new(lado*.49f,.18f,(j-1)*.41f),new(.21f,.36f,.19f),sombra);
        }
        Bloco(casco,new(0,.33f,.55f),new(.17f,.46f,.17f),cobre);
        Bloco(casco,new(0,.62f,.45f),new(.15f,.23f,.27f),cobre);
        Bloco(casco,new(0,.78f,.33f),new(.12f,.12f,.15f),cobre);
    }

    internal void Posar(Cascardo h,bool efeitos=true)
    {
        Raiz.Position=MalhaGodot.World(h.Posicao);
        Raiz.Rotation=new(0,Mathf.Atan2(h.Frente.X,-h.Frente.Y),0);
        float queda=h.Vida.Vivo?0:Mathf.Clamp(h.Tempo*2,0,1);
        bool aviso=h.Acao==AcaoInseto.Preparo;
        float carga=aviso?Mathf.Clamp(h.Tempo/Cascardo.Aviso,0,1):0;
        float golpe=h.Acao==AcaoInseto.Golpe?Mathf.Sin(Mathf.Pi*h.Tempo/Cascardo.Janela):0;
        bool marcha=h.Acao is AcaoInseto.Patrulha or AcaoInseto.Perseguicao or AcaoInseto.Retorno;
        float passo=marcha?Mathf.Sin(h.Tempo*(h.Acao==AcaoInseto.Patrulha?9:19)):0;
        casco.Position=new(0,.64f+.04f*Mathf.Abs(passo)-.14f*carga-.25f*queda,.52f*golpe-.12f*carga);
        casco.Rotation=new(-.36f*carga+.32f*golpe-(efeitos?h.Impacto:0),0,queda*1.55f);
        quitina.AlbedoColor=efeitos && h.Impacto>0?Colors.White:aviso?new Color("DF5128"):new Color("137778");
        for(int i=0;i<patas.Length;i++)
        {
            float levantar=Mathf.Max(0,i%2==0?passo:-passo);
            patas[i].Position=new(patas[i].Position.X,.18f+.09f*levantar,(i%3-1)*.41f);
        }
    }
}
