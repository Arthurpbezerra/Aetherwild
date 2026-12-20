using Godot;
using System;

using System.Collections.Generic;
using Cubetuzas.Voxels;
using V=System.Numerics.Vector3;

namespace Cubetuzas.Figuras;

// Duas células de desenho por voxel da figura. Compartilhado entre F5 e o estúdio.
internal sealed class ModeloD
{
    public Color Cabelo=new("80428F"),Tunica=new("118F98");
    public float AberturaMaos=15,InclinacaoMaos=17;
    public bool Crista;
    public Color Pele=new("FFD1A6");
    public bool Mochila=true,Espada;

    public Node3D Criar(bool estudo=false,Action<Grade,V[]>? conferir=null)
    {
        var grade=new Grade(64,64,56);
        var cores=new List<V>{V.Zero};
        var material=new StandardMaterial3D{VertexColorUseAsAlbedo=true,ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded};
        var raiz=new Node3D();
        // X lateral, Y para trás, Z para cima. Depois vêm largura, profundidade, altura e cor.
        void Pintar(int x,int y,int z,int l,int p,int a,string hex,int corte=0)
        {
            var c=new Color(hex);
            var cor=new V(c.R,c.G,c.B);
            if(!cores.Contains(cor)) cores.Add(cor);
            byte id=(byte)cores.IndexOf(cor);
            for(int k=0;k<a;k++)
            for(int j=0;j<p;j++)
            for(int i=0;i<l;i++)
                if(Math.Min(i,l-1-i)+Math.Min(j,p-1-j)>=corte)
                    grade[32+x+i,32+y+j,z+k]=id;
        }
        void Montar(string nome,Vector3 pos=default,float angulo=0)
        {
            var malha=Mesher.Build(grade,cores.ToArray());
            var parte=new Node3D{Name=nome,Position=pos/2,RotationDegrees=new(0,0,angulo),Scale=Vector3.One/2};
            raiz.AddChild(parte);
            parte.AddChild(new MeshInstance3D{Mesh=MalhaGodot.Upload(malha),MaterialOverride=material,
                Position=new(-32,0,32),Layers=2});

            grade.Fill(0);
        }
        string roxo=Cabelo.ToHtml(false),sombra=Cabelo.Darkened(.27f).ToHtml(false),
            brilho=Cabelo.Lightened(.14f).ToHtml(false),tecido=Tunica.ToHtml(false);
        string pele=Pele.ToHtml(false),couro="754329",ouro="FFC451";
        // Rosto
        Pintar(-11,-10,26,22,19,16,pele,1);
        Pintar(-10,-10,26,20,1,1,Pele.Darkened(.13f).ToHtml(false));

        foreach(int lado in new[]{-1,1})
        {
            int x=lado<0?-9:3;
            int iris=lado<0?-7:3;
            // 6 × 8 células = 3 × 4 voxels. Reflexo no mesmo lado da luz.
            Pintar(x,-10,30,6,1,8,"FFF7EA");
            Pintar(iris,-10,30,4,1,8,"154356");
            Pintar(iris,-10,30,4,1,4,"1CBAC1");
            Pintar(iris,-10,36,2,1,2,"FFFFFF");
            string sobrancelha=Cabelo.Darkened(.51f).ToHtml(false);
            Pintar(x,-11,39,6,2,1,sobrancelha);
            Pintar(x+(lado<0?1:0),-11,40,5,2,1,sobrancelha);
            Pintar(lado<0?-9:5,-10,28,4,1,1,Pele.Lerp(new Color("CD535D"),.3f).ToHtml(false));
            int orelha=lado<0?-14:11;
            Pintar(orelha,-4,30,3,5,5,pele,1);
            Pintar(lado<0?-14:13,-3,31,1,3,3,Pele.Darkened(.23f).ToHtml(false));
        }
        // Mechas curvas. Cada seção da mecha afina em direção à ponta.
        void Mecha(V raiz,V curva,V ponta,V raio,string cor)
        {
            for(int passo=0;passo<=32;passo++)
            {
                float t=passo/32f;
                var centro=V.Lerp(V.Lerp(raiz,curva,t),V.Lerp(curva,ponta,t),t);
                var r=raio*(1-.72f*t*t);
                for(int z=Math.Max(26,(int)(centro.Z-r.Z));z<Math.Min(50,centro.Z+r.Z);z++)
                for(int y=Math.Max(-12,(int)MathF.Floor(centro.Y-r.Y));y<Math.Min(12,centro.Y+r.Y);y++)
                for(int x=Math.Max(-14,(int)MathF.Floor(centro.X-r.X));x<Math.Min(14,centro.X+r.X);x++)
                    if(!(y<=-10 && Math.Abs(x+.5f) is >=3 and <9 && z<=40) &&
                       ((new V(x+.5f,y+.5f,z+.5f)-centro)/r).LengthSquared()<=1)
                        Pintar(x,y,z,1,1,1,cor);
            }
        }
        string medio=Cabelo.Darkened(.12f).ToHtml(false);
        string claro=Cabelo.Lightened(.07f).ToHtml(false);
        // Massa principal e nuca. A risca fica deslocada para a direita.
        Pintar(-12,3,31,24,7,11,sombra,2);
        Pintar(-13,-10,41,26,20,3,medio,3);
        Mecha(new(0,0,42),new(-1,0,44),new(-2,2,46),new(13.6f,11,6),roxo);
        foreach(int lado in new[]{-1,1})
        {
            int x=lado*11;
            Mecha(new(x,3,40),new(x*1.15f,6,33),new(x,5,27),new(3,4,5),medio);
            Mecha(new(x,-6,40),new(x*1.2f,-6,33),new(x,-9,26),new(3,3,5),sombra);
            Mecha(new(x,-7,41),new(x*1.21f,-8,36),new(x,-9,28),new(2.7f,2.5f,4),roxo);
            Mecha(new(x,0,42),new(x*1.25f,1,38),new(x*1.2f,3,32),new(3,5,5),roxo);
        }
        // Mechas sobrepostas na nuca
        for(int i=0;i<7;i++)
        {
            float x=-10+3.3f*i;
            float y=10.2f-x*x*.014f;
            int bas=new[]{28,29,32,34,32,29,27}[i];
            Mecha(new(x,y,40),new(x-2,y+1,34),new(x+1,y,bas),new(3.5f,2.5f,5),i%2==0?medio:sombra);
            Mecha(new(x,y-.6f,42),new(x+3,y+2,37),new(x-2,y+1,bas+2),new(3.8f,2.4f,4),i%3==1?claro:roxo);
        }
        // Coroa com mechas que se abrem em leque.
        for(int i=0;i<6;i++)
        {
            float x=-11+4*i;
            Mecha(new(2,1,45),new(x,7,48),new(x+1,10-x*x*.012f,37+i%3),
                new(3.9f,3.2f,3.2f),i%2==0?claro:roxo);
        }
        if(Crista)
        {
            // Fileira central inclinada para a nuca.
            for(int i=0;i<5;i++)
            {
                int y=-8+i*4;
                Mecha(new(0,y,42),new(-1,y,47),new(1,y+3,49-i%2),
                    new(4,3,4),i%2==0?claro:roxo);
            }
        }
        else
        {
            Mecha(new(4,-1,46),new(-6,-3,50),new(-13,-4,39),new(4,5,3),roxo);
            Mecha(new(4,-3,46),new(-5,-6,49),new(-12,-8,38),new(4,4,3),claro);
            Mecha(new(4,-5,46),new(11,-5,45),new(13,-8,36),new(3,4,3),roxo);
            Mecha(new(3,-7,44),new(10,-10,44),new(11,-10,36),new(3,3,3),claro);
            Mecha(new(3,-7,45),new(-4,-11,44),new(-10,-11,37),new(4,3,3),roxo);
            Mecha(new(4,-8,44),new(0,-11,42),new(-1,-11,38),new(3,2.5f,3),claro);
            Mecha(new(3,-2,47),new(-2,-2,51),new(-6,-1,49),new(2,2,2),brilho);
        }
        Mecha(new(4,7,44),new(0,13,39),new(-6,11,32),new(3.6f,2.1f,4),roxo);
        Mecha(new(7,7,43),new(10,12,38),new(5,11,31),new(3,2,4),medio);
        Mecha(new(-4,7,44),new(-10,11,39),new(-9,10,34),new(3,2,4),medio);
        if(!Crista)
        {
            Mecha(new(4,1,47),new(9,4,50),new(11,7,42),new(3,3,2),claro);
            Mecha(new(3,1,48),new(-3,6,50),new(-8,8,44),new(3,3,2),roxo);
        }
        conferir?.Invoke(grade,cores.ToArray());
        Montar("Cabeca");
        // Túnica e cinto
        Pintar(-8,-5,14,16,10,12,tecido,1);
        Pintar(-9,-6,20,18,12,6,tecido,2);
        Pintar(-9,-6,14,18,12,1,"157781",1);
        Pintar(-5,-7,25,10,12,1,"105361",1);
        Pintar(-3,-7,24,6,2,2,"0A6974");
        Pintar(-2,-7,25,4,2,1,"E69D70");
        Pintar(-1,-7,23,2,1,1,ouro);
        Pintar(-9,-6,15,18,12,3,couro,1);
        Pintar(-3,-7,14,6,2,5,ouro);
        Pintar(-2,-7,15,4,1,3,"643421");
        Pintar(-5,6,25,10,6,1,"54D7CE",1);
        Montar("Roupa");
        foreach(int x in new[]{-8,1}) Pintar(x,-4,6,7,8,9,"303955",1);
        Montar("Calca");
        foreach(int lado in new[]{-1,1})
        {
            int x=lado<0?-8:1;

            Pintar(x,-7,0,7,12,1,"47282A",1);
            Pintar(x,-7,1,7,12,2,couro,1);
            Pintar(x,-5,3,7,10,2,"643423",1);
            Pintar(x,-6,5,7,11,1,"A15D36",1);
            Pintar(x+1,-7,2,5,2,1,"995432");
            Montar($"Bota{lado}");
        }
        foreach(int lado in new[]{-1,1})
        {
            Pintar(-3,-4,0,6,9,5,tecido,1);
            Pintar(-3,-4,0,6,9,1,"42C3BA",1);
            Pintar(-2,-3,5,4,7,1,"259FA3",1);
            Montar($"Manga{lado}",new(lado*13,20,0),lado*24);
            // O centro do punho serve de pivô.
            Pintar(-3,-3,0,6,6,6,pele,1);
            Pintar(-1,-3,1,2,2,2,"985433");
            Pintar(lado<0?1:-3,-3,2,2,2,3,"F6B686");
            Montar($"Mao{lado}",new(lado*AberturaMaos,10,5),lado*InclinacaoMaos);
        }
        foreach(int x in new[]{-8,6}) Pintar(x,-6,18,2,12,8,couro);
        Pintar(-7,5,14,14,7,11,couro,1);
        Pintar(-7,6,21,14,7,4,"A3673B",1);
        Pintar(-5,11,15,10,2,5,"915633");
        foreach(int x in new[]{-5,3})
        {
            Pintar(x,12,18,2,2,6,"583127");
            Pintar(x,13,19,2,1,2,ouro);
        }
        Montar("Mochila");
        if(!estudo) return raiz;
        Pintar(-1,-1,0,2,2,9,couro);
        Pintar(-2,-1,0,4,2,2,ouro);
        Pintar(-5,-1,8,10,3,2,"B88237");
        Pintar(-2,-1,10,4,2,15,"ACBDCF");
        Pintar(-2,-1,10,1,1,15,"F2F6FF");
        Pintar(-1,-1,25,2,2,2,"D4DEEB");
        Montar("Espada",new(-AberturaMaos-3,14.5f,6),-116);
        raiz.GetNode<Node3D>("Espada").Visible=Espada;
        raiz.GetNode<Node3D>("Mochila").Visible=Mochila;
        return raiz;
    }
}
