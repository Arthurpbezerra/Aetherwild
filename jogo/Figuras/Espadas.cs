using Godot;
using Cubetuzas.Voxels;
using V=System.Numerics.Vector3;

namespace Cubetuzas.Figuras;

// Catálogo visual. Não faz parte do enum de equipamentos serializado na partida.
internal sealed record Espada(char Id,string Nome,int Comprimento,bool Dupla)
{
    internal static readonly Espada[] Catalogo=[
        new('A',"Longa",78,false), new('C',"Reforçada",90,false),
        new('B',"Larga",106,true), new('E',"Rúnica",116,true), new('F',"Ferro pesado",122,true)
    ];
    internal static Espada Inicial=>Catalogo[0];
    private int Pomo=>Dupla?29:14;
    private int Guarda=>Dupla?12:10;
    internal Vector3 BaseFio=>Vector3.Up*(Guarda*Unidade);
    // O chanfro de F termina nas células de -11 a -8, fora do eixo do cabo.
    internal Vector3 PontaFio=>new Vector3(Id=='F'?-9:0,Comprimento-Pomo,0)*Unidade;
    internal string Titulo=>$"{Id}  ·  {Nome}  /  {(Dupla?"2 mãos":"1 mão")}";
    // A altura de referência do Modelo D é 25 voxels. Cada célula da espada mede 1/4 de voxel.
    internal const float Unidade=.25f;
    internal const int Separacao=18;
    private const int Centro=20,Meio=6;
    private static readonly V[] Cores=[
        V.Zero,new(.15f,.065f,.055f),new(.41f,.19f,.105f),new(.64f,.32f,.13f),
        new(.55f,.28f,.06f),new(.94f,.59f,.11f),new(1,.85f,.35f),
        new(.13f,.20f,.31f),new(.32f,.43f,.56f),new(.59f,.70f,.80f),
        new(.91f,.97f,1),new(.05f,.12f,.26f),new(.03f,.42f,.77f),
        new(.09f,.87f,.94f),new(.64f,1,1),new(.47f,.19f,.10f),
        new(.83f,.41f,.20f),new(.98f,.65f,.36f),new(.22f,.23f,.29f)
    ];

    internal Grade Esculpir()
    {
        int baseCabo=Pomo;
        var g=new Grade(Centro*2,Meio*2,Comprimento);
        void Celula(int x,int y,int h,int cor)=>g[Centro+x,Meio+y,baseCabo+h]=(byte)cor;
        void Faixa(int h,int largura,int espessura,int cor)
        {
            for(int x=-largura;x<largura;x++)
            for(int y=-espessura;y<espessura;y++)Celula(x,y,h,cor);
        }
        int metal=Id=='F'?15:4;
        // Couro enrolado, anéis e contrapeso facetado.
        for(int h=-baseCabo;h<8;h++)
        {
            int i=h+baseCabo;
            if(i<5)Faixa(h,i is 0 or 4?3:4,3,metal+(i==2?2:1));
            else if(i==5 || h==6 || Dupla && h is -10 or -9)Faixa(h,3,3,metal+1);
            else Faixa(h,2,2,i%3==0?1:Id=='E'?11:2);
        }
        int guarda=Id switch {'A'=>9,'C'=>12,'E'=>16,'F'=>14,_=>13};
        for(int x=-guarda;x<guarda;x++)
        {
            int d=x<0?-1-x:x;
            int curva=Id switch {'C'=>-System.Math.Max(0,d-5)*2/3,'E'=>System.Math.Max(0,d-7)/2,
                'B'=>System.Math.Max(0,d-8)/2,_=>0};
            for(int k=0;k<(Dupla?5:3);k++)
            for(int y=-3;y<3;y++)
                Celula(x,y,7+curva+k,Id=='E' && d>5 && d<14 && k is 1 or 2 or 3?11:
                    metal+(k==0?0:k==1?1:2));
        }
        int topo=Comprimento-baseCabo;
        int inicio=Guarda;
        for(int h=inicio;h<topo;h++)
        {
            int t=topo-h;
            int largura=Id switch {
                'A'=>t>28?4:3, 'C'=>t>33?5:4, 'B'=>8,
                'E'=>h<19?7:t<20?10:8, _=>11};
            int ponta=Id switch {'A'=>13,'C'=>18,'B'=>15,'E'=>16,_=>10};
            int raio=System.Math.Min(largura,(largura*t+ponta-1)/ponta);
            int esquerda=Id=='F'?-11: -raio;
            int direita=Id=='F'?System.Math.Min(11,2*t-9):raio;
            for(int x=esquerda;x<direita;x++)
            {
                int borda=System.Math.Min(x-esquerda,direita-1-x);
                int centro=x<0?-1-x:x;
                int cor=borda==0?10:borda==1?9:8;
                int relevo=borda==0?1:2;
                if(Id=='F')
                {
                    cor=borda==0?9:x>6?8:x< -7?7:18;
                    if(x is -6 or -5)cor=7;
                }
                else if(centro<(Dupla?3:1) && t>ponta && h>inicio+3)
                {
                    cor=Id=='E'?(centro==0?14:centro==1?13:11):7;
                    relevo=1;
                }
                else if(borda>=2 && x<0)cor=9;
                for(int y=-relevo;y<relevo;y++)Celula(x,y,h,cor);
            }
        }
        // Engaste em losango. A peça pesada usa rebites de ferro no lugar de uma gema.
        if(Id is 'B' or 'E' or 'C')
        {
            int raio=Id=='C'?3:6;
            for(int h=-raio+1;h<raio;h++)
            {
                int w=raio-System.Math.Abs(h);
                Faixa(9+h,w,4,metal+1);
                if(w>2)Faixa(9+h,w-2,5,Id=='C'?6:Id=='E'?13:h>0?12:11);
            }
        }
        if(Id=='F')
            foreach(int z in new[]{27,54})
                for(int i=-2;i<=2;i++)Faixa(z+i,3-System.Math.Abs(i),3,i>0?10:8);
        return g;
    }

    internal MeshInstance3D Criar()
    {
        int baseCabo=Pomo;
        return new MeshInstance3D{Name="Espada"+Id,Mesh=MalhaGodot.Upload(Mesher.Build(Esculpir(),Cores)),
            MaterialOverride=new StandardMaterial3D{VertexColorUseAsAlbedo=true,ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded},
            Layers=2,Scale=Vector3.One*Unidade,Position=new Vector3(-Centro,-baseCabo,Meio)*Unidade};
    }
}
