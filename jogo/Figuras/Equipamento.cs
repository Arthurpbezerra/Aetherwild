using Godot;
using System;
using Cubetuzas.Voxels;
using V=System.Numerics.Vector3;

namespace Cubetuzas.Figuras;

internal enum Classe { Aventureiro, Patrulheiro, Ladino, Mago, Guerreiro, Paladino }
internal enum ItemInicial { Espada, Arco, Adaga, Cajado, Machado, Escudo }

internal readonly record struct Equipamento(ItemInicial Direita,ItemInicial? Esquerda=null)
{
    internal static Equipamento Inicial(Classe classe)=>classe switch {
        Classe.Aventureiro=>new(ItemInicial.Espada),
        Classe.Patrulheiro=>new(ItemInicial.Arco),
        Classe.Ladino=>new(ItemInicial.Adaga,ItemInicial.Adaga),
        Classe.Mago=>new(ItemInicial.Cajado),
        Classe.Guerreiro=>new(ItemInicial.Machado),
        Classe.Paladino=>new(ItemInicial.Espada,ItemInicial.Escudo),
        _=>throw new ArgumentOutOfRangeException(nameof(classe))
    };

    internal string Descricao=>Esquerda switch {
        ItemInicial.Adaga=>"Duas adagas",
        ItemInicial.Escudo=>"Espada e escudo",
        _=>Direita.ToString()
    };

    internal void Vestir(Avatar avatar,Espada? modelo=null)
    {
        var espada=Direita==ItemInicial.Espada?modelo??Espada.Inicial:null;
        avatar.EspadaAtiva=espada;
        avatar.TempoCorte=-1;
        void Mao(Marker3D ponto,ItemInicial? item,bool esquerda)
        {
            avatar.Desarmar(esquerda);
            avatar.PosarPunho(esquerda,item is {} equipado?Repouso(equipado,esquerda):null);
            if(item is not {} tipo) return;
            var suporte=new Node3D{Name="Item"};
            ponto.AddChild(suporte);
            suporte.AddChild(tipo==ItemInicial.Espada?espada!.Criar():Esculpir(tipo));
            avatar.Equipar(esquerda,new Porte(tipo,ponto,suporte,esquerda));
        }
        Mao(avatar.EmpunhaduraD,Direita,false);
        Mao(avatar.EmpunhaduraE,espada?.Dupla==true?null:Esquerda,true);
    }

    // +Z aponta para a frente do avatar. O cabo segue +Y local do punho.
    private static Transform3D Repouso(ItemInicial item,bool esquerda)
    {
        static Transform3D Pose(Vector3 cabo,float giro,Vector3 deslocamento)
        {
            var y=cabo.Normalized();
            var x=y.Cross(Vector3.Back).Normalized().Rotated(y,Mathf.DegToRad(giro));
            return new(new Basis(x,y,x.Cross(y)),deslocamento);
        }
        return item switch {
            ItemInicial.Espada=>Pose(new(-.44f,-.39f,.88f),-28,new(-.2f,.35f,1.25f)),
            ItemInicial.Adaga when esquerda=>Pose(new(.30f,-.32f,.90f),24,new(.2f,.42f,1.1f)),
            ItemInicial.Adaga=>Pose(new(-.35f,-.55f,.84f),-24,new(-.15f,-.12f,.4f)),
            ItemInicial.Arco=>Pose(new(-.44f,1,.18f),45,new(-1,.6f,2.75f)),
            ItemInicial.Cajado=>Pose(new(-.16f,1,.13f),15,new(-.7f,.4f,1.5f)),
            ItemInicial.Machado=>Pose(new(-.52f,-.29f,.86f),-152,new(-.45f,.65f,1.35f)),
            ItemInicial.Escudo=>Pose(new(.06f,1,.08f),32,new(.55f,.95f,1.55f)),
            _=>throw new ArgumentOutOfRangeException(nameof(item))
        };
    }

    // O centro da grade coincide com a empunhadura. Z é a altura da peça.
    private static MeshInstance3D Esculpir(ItemInicial tipo)
    {
        var g=new Grade(32,24,44);
        V[] paleta=[V.Zero,new(.28f,.14f,.10f),new(.65f,.34f,.16f),new(.98f,.65f,.21f),
            new(.38f,.50f,.62f),new(.78f,.87f,.93f),new(.96f,.99f,1),new(.10f,.69f,.86f),
            new(.13f,.22f,.35f),new(.22f,.40f,.65f)];
        void Bloco(int x,int y,int z,int l,int p,int h,byte cor)
        {
            for(int i=x;i<x+l;i++)
            for(int j=y;j<y+p;j++)
            for(int k=z;k<z+h;k++) g[16+i,12+j,14+k]=cor;
        }
        switch(tipo)
        {
            case ItemInicial.Adaga:
                const int largura=4;
                const int altura=8;
                Bloco(-1,-1,-6,2,2,11,1);
                Bloco(-2,-2,-7,4,4,2,3);
                Bloco(-1,-2,-8,2,4,1,8);
                Bloco(-largura,-1,4,2*largura,2,2,3);
                Bloco(-2,-2,4,4,4,2,8);
                Bloco(-1,-3,4,2,1,2,7);
                Bloco(-2,-1,6,4,2,altura,5);
                Bloco(-2,-1,6,1,2,altura,6);
                Bloco(1,-1,6,1,2,altura,4);
                Bloco(-1,-2,6,2,4,altura-1,4);
                Bloco(-1,-2,7,1,4,altura-2,5);
                Bloco(-1,-1,6+altura,2,2,2,6);
                break;
            case ItemInicial.Arco:
                Bloco(-1,-1,-4,2,2,8,1);
                for(int i=0;i<10;i++)
                {
                    int x=i*i/9;
                    foreach(int z in new[]{3+i,-4-i})
                        Bloco(x-1,-1,z,i>5?3:2,2,1,i is 0 or 9?(byte)3:(byte)2);
                }
                Bloco(9,0,-12,1,1,24,5);
                foreach(int z in new[]{-7,5}) Bloco(-1,-2,z,3,4,2,3);
                break;
            case ItemInicial.Cajado:
                Bloco(-1,-1,-10,2,2,27,1);
                Bloco(-1,-1,-10,2,2,2,3);
                Bloco(-2,-2,5,4,4,1,3);
                Bloco(-2,-2,12,4,4,2,3);
                Bloco(-4,-1,15,8,2,2,3);
                foreach(int x in new[]{-5,3}) Bloco(x,-1,16,2,2,5,3);
                Bloco(-2,-2,17,4,4,7,7);
                Bloco(-1,-2,23,2,4,2,6);
                Bloco(-1,-3,19,1,1,4,6);
                break;
            case ItemInicial.Machado:
                Bloco(-1,-1,-6,2,2,25,2);
                Bloco(-2,-2,12,4,4,5,8);
                Bloco(-2,-2,11,4,4,2,3);
                Bloco(2,-1,13,4,3,4,4);
                for(int i=0;i<6;i++)
                {
                    int h=3+i/2;
                    int p=i>=4?1:2;
                    Bloco(-3-i,-p,15-h,1,2*p,h*2,i==5?(byte)6:i==4?(byte)5:(byte)4);
                }
                break;
            case ItemInicial.Escudo:
                Bloco(-1,-1,-5,2,2,10,1);
                foreach(int z in new[]{-5,4}) Bloco(-1,-5,z,2,6,1,8);
                for(int z=-9;z<=8;z++)
                {
                    int r=z< -4?z+11:z>6?5:7;
                    Bloco(-r,-6,z,2*r,2,1,3);
                    if(z>-8 && z<7) Bloco(1-r,-7,z,2*r-2,2,1,9);
                }
                Bloco(-1,-8,-6,2,1,13,3);
                Bloco(-5,-8,1,10,1,2,3);
                Bloco(-2,-9,0,4,1,4,8);
                Bloco(-1,-10,1,2,1,2,7);
                break;
        }
        return new MeshInstance3D{Name=tipo.ToString(),Mesh=MalhaGodot.Upload(Mesher.Build(g,paleta)),
            MaterialOverride=new StandardMaterial3D{VertexColorUseAsAlbedo=true,ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded},
            Layers=2,Scale=Vector3.One*.43f,Position=new Vector3(-16,-14,12)*.43f};
    }
}
