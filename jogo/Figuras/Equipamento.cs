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

    internal void Vestir(Avatar avatar,Espada? modelo=null,ModeloArma? variante=null)
    {
        var espada=Direita==ItemInicial.Espada?modelo??Espada.Inicial:null;
        avatar.EspadaAtiva=espada;
        avatar.ModeloTeste=variante;
        avatar.GolpeEsquerdo=avatar.Guarda=false;
        avatar.TempoCorte=avatar.TempoTiro=-1;
        void Mao(Marker3D ponto,ItemInicial? item,bool esquerda)
        {
            avatar.Desarmar(esquerda);
            avatar.PosarPunho(esquerda,item is {} equipado?Repouso(equipado,esquerda):null);
            if(item is not {} tipo) return;
            var suporte=new Node3D{Name="Item"};
            ponto.AddChild(suporte);
            suporte.AddChild(tipo==ItemInicial.Espada?espada!.Criar():Esculpir(tipo,variante));
            if(tipo is ItemInicial.Arco or ItemInicial.Cajado)
                avatar.Tiro=new TiroVisual(suporte,tipo==ItemInicial.Arco,variante?.Estilo??0);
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
            // Na vitrine o fio (-X) fica para fora e para baixo, com o cabo em diagonal.
            ItemInicial.Machado=>Pose(new(-.78f,.57f,.36f),0,new(-.45f,.65f,1.35f)),
            ItemInicial.Escudo=>Pose(new(.06f,1,.08f),32,new(.55f,.95f,1.55f)),
            _=>throw new ArgumentOutOfRangeException(nameof(item))
        };
    }

    // O centro da grade coincide com a empunhadura. Z é a altura da peça.
    internal static MeshInstance3D Esculpir(ItemInicial tipo,ModeloArma? variante)
    {
        var g=new Grade(32,24,variante is {Grande:true}?14+variante.Centro+variante.Gume:50);
        int estilo=variante?.Estilo??0;
        bool grande=variante?.Grande==true;
        V[] paleta=[V.Zero,new(.28f,.14f,.10f),new(.65f,.34f,.16f),new(.98f,.65f,.21f),
            new(.38f,.50f,.62f),new(.78f,.87f,.93f),new(.96f,.99f,1),new(.10f,.69f,.86f),
            new(.13f,.22f,.35f),new(.22f,.40f,.65f)];
        if(estilo==1)
        {
            paleta[7]=new(.98f,.27f,.08f);
            paleta[9]=new(.53f,.19f,.08f);
            paleta[4]=new(.19f,.21f,.29f);
        }
        if(estilo==2)
        {
            paleta[5]=new(.49f,.89f,.97f);
            paleta[9]=new(.11f,.48f,.56f);
            paleta[3]=new(.93f,.77f,.41f);
        }
        if(variante==ModeloArma.Seiva)
        {
            paleta[5]=new(.25f,.77f,.43f);
            paleta[6]=new(.68f,1,.65f);
            paleta[7]=new(.12f,1,.68f);
            paleta[4]=new(.22f,.34f,.25f);
        }
        void Bloco(int x,int y,int z,int l,int p,int h,byte cor)
        {
            for(int i=x;i<x+l;i++)
            for(int j=y;j<y+p;j++)
            for(int k=z;k<z+h;k++) g[16+i,12+j,14+k]=cor;
        }
        switch(tipo)
        {
            case ItemInicial.Adaga:
                int ponta=variante?.Ponta??18;
                Bloco(-1,-1,-6,2,2,11,1);
                Bloco(-2,-2,-7,4,4,2,3);
                Bloco(-4,-1,4,8,2,2,3);
                Bloco(-2,-2,4,4,4,2,8);
                Bloco(-1,-3,4,2,1,2,7);
                for(int z=6;z<ponta;z++)
                {
                    int r=z>=ponta-3?1:estilo==1 && z<10 || estilo==2 && z>=9 && z<=12?3:2;
                    Bloco(-r,-1,z,2*r,2,1,5);
                    Bloco(-r,-1,z,1,2,1,6);
                    if(r>1)Bloco(-1,-2,z,2,4,1,estilo==2?(byte)7:(byte)4);
                }
                if(estilo==1)foreach(int lado in new[]{-1,1})Bloco(4*lado-1,-1,5,2,2,3,3);
                break;
            case ItemInicial.Arco:
                Bloco(-1,-1,-4,2,2,8,1);
                int altura=TiroVisual.Altura(estilo), curva=TiroVisual.Curva(estilo);
                for(int i=3;i<altura;i++)
                {
                    int x=(i-3)*(i-3)*curva/((altura-4)*(altura-4));
                    foreach(int z in new[]{i,-i-1})
                    {
                        Bloco(x-1,-1,z,3,2,1,i==altura-1?(byte)3:(byte)2);
                        if(estilo==1 && i>=6 && i<=9)Bloco(x-3,-1,z,2,2,1,4);
                        if(estilo==2)Bloco(x-2,-1,z,1,2,1,5);
                    }
                }
                foreach(int z in new[]{-7,5})Bloco(-1,-2,z,3,4,2,3);
                foreach(int z in new[]{-6,5})Bloco(-2,-1,z,1,2,1,7);
                break;
            case ItemInicial.Cajado:
                int gema=TiroVisual.Gema(estilo);
                Bloco(-1,-1,-10,2,2,gema+7,1);
                foreach(int z in new[]{-10,5,gema-8})Bloco(-2,-2,z,4,4,2,3);
                Bloco(-4,-1,gema-5,8,2,2,3);
                foreach(int x in new[]{-5,3})
                {
                    Bloco(x,-1,gema-4,2,2,estilo==1?9:5,estilo==1?(byte)4:(byte)3);
                    if(estilo==2)Bloco(x,-1,gema,2,2,4,5);
                }
                if(estilo==2)Bloco(-4,-1,gema+4,8,2,1,3);
                Bloco(-2,-2,gema-3,4,4,6,7);
                Bloco(-1,-2,gema+3,2,4,1,6);
                Bloco(-1,-3,gema-1,1,1,4,6);
                break;
            case ItemInicial.Machado:
                int centro=variante?.Centro??15, raio=variante?.Raio??7, gume=variante?.Gume??5;
                Bloco(-1,-1,-7,2,2,centro+11,2);
                Bloco(-2,-2,-8,4,4,2,3);
                for(int z=3;z<centro-4;z+=4)Bloco(-1,-1,z,2,2,1,1);
                Bloco(-2,-2,centro-4,4,4,8,8);
                Bloco(-2,-2,centro-5,4,4,2,3);
                Bloco(-1,-3,centro-1,2,6,2,7);
                if(grande)
                {
                    // Empunhadura revestida, virolas e nervura até o encaixe da cabeça.
                    Bloco(-1,-1,-5,2,2,25,1);
                    foreach(int z in new[]{-6,6,19,centro-9})Bloco(-2,-2,z,4,4,1,3);
                    Bloco(-2,-2,centro-8,4,4,3,4);
                    Bloco(-3,-3,centro-3,6,6,6,8);
                    Bloco(-2,-4,centro-2,4,8,4,3);
                    Bloco(-1,-5,centro-1,2,10,2,7);
                }
                else Bloco(2,-1,centro-2,3,2,4,4);
                for(int lado=-1;lado<=(grande?1:-1);lado+=2)
                for(int i=2;i<raio;i++)
                {
                    int x=lado<0?-i-1:i;
                    int h=2+(gume-2)*(i-2)/(raio-3);
                    if(grande && estilo==0)h=(int)MathF.Round(2+(gume-2)*MathF.Sqrt((i-2f)/(raio-3)));
                    int baixo=estilo==1 && i>=raio-3?gume:h;
                    if(grande && estilo==1 && i>=raio-5 && i<raio-3)baixo=2;
                    int p=i>=raio-2?1:2;
                    Bloco(x,-p,centro-baixo,1,2*p,h+baixo,i==raio-1?(byte)6:i>=raio-3?(byte)5:(byte)4);
                    if(estilo==2 && i<raio-2)Bloco(x,-2,centro-1,1,4,2,7);
                }
                if(variante==ModeloArma.Seiva)
                {
                    for(int i=0;i<4;i++)Bloco(3+i,-1,centro+i,2,2,2,i==3?(byte)7:(byte)2);
                    Bloco(-2,-2,centro+5,4,4,2,3);
                }
                if(estilo==2)Bloco(-1,-1,centro+4,2,2,4,5);
                break;
            case ItemInicial.Escudo:
                Bloco(-1,-1,-5,2,2,10,1);
                foreach(int z in new[]{-5,4}) Bloco(-1,-5,z,2,6,1,8);
                for(int z=-9;z<=8;z++)
                {
                    int r=z< -4?z+11:z>6?5:7;
                    if(estilo==1)r=(int)MathF.Sqrt(82-z*z);
                    if(estilo==2)r=9-Math.Abs(z)/2;
                    Bloco(-r,-6,z,2*r,2,1,3);
                    if(z>-8 && z<7) Bloco(1-r,-7,z,2*r-2,2,1,9);
                }
                Bloco(-1,-8,-6,2,1,13,3);
                if(estilo==0)Bloco(-5,-8,1,10,1,2,3);
                else if(estilo==1)
                    for(int x=-5;x<=5;x+=5)Bloco(x,-8,-4,1,1,9,1);
                else for(int i=-5;i<=5;i++)Bloco(i,-8,5-Math.Abs(i),1,1,2,3);
                Bloco(-2,-9,0,4,1,4,8);
                Bloco(-1,-10,1,2,1,2,7);
                break;
        }
        // Ampliar o painel do escudo em torno da pega, preservando a profundidade.
        var escala=tipo switch {
            ItemInicial.Escudo=>new Vector3(.62f,.62f,.43f),
            ItemInicial.Arco=>TiroVisual.EscalaArco,
            ItemInicial.Machado=>Vector3.One*ModeloArma.UnidadeMachado,
            _=>Vector3.One*.43f
        };
        return new MeshInstance3D{Name=tipo.ToString(),Mesh=MalhaGodot.Upload(Mesher.Build(g,paleta)),
            MaterialOverride=new StandardMaterial3D{VertexColorUseAsAlbedo=true,ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded},
            Layers=2,Scale=escala,Position=new Vector3(-16,-14,12)*escala};
    }
}
