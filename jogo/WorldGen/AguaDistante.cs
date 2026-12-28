using System;
using System.Numerics;
using Cubetuzas.Voxels;

namespace Cubetuzas.WorldGen;

// Mesma cota da água local, inclusive nos canais de uma célula.
internal static class AguaDistante
{
    internal static (Malha Agua,Malha Margem) Construir(ReadOnlySpan<byte> niveis,int lado,Vector3 cor,float[,] alturas)
    {
        var agua=new Malha();
        var margem=new Malha();
        // O recorte na encosta precisa de uma parede até a lâmina.
        // Interpolar a grade de quatro blocos nas extremidades de cada segmento.
        float Cota(Vector3 p)
        {
            int x=Math.Min((int)p.X/4,lado/4-1),y=Math.Min((int)p.Y/4,lado/4-1);
            float u=p.X/4-x,v=p.Y/4-y;
            float a=alturas[x,y],b=alturas[x+1,y],c=alturas[x,y+1],d=alturas[x+1,y+1];
            float k=a-b-c+d;
            return a+(b-a)*u+(c-a)*v+Math.Max(k*Math.Min(u,v),k*Math.Max(0,u+v-1));
        }
        static void Face(Malha m,Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 normal,Vector3 cor)
        {
            int i=m.Vertices.Count;
            m.Vertices.Add(new(a,normal,cor));
            m.Vertices.Add(new(b,normal,cor));
            m.Vertices.Add(new(c,normal,cor));
            m.Vertices.Add(new(d,normal,cor));
            m.Indices.AddRange([i,i+2,i+1,i,i+3,i+2]);
        }
        void Queda(int x,int y,int h,int vizinho,Vector3 eixo,Vector3 n)
        {
            if(vizinho>=h)return;
            var a=new Vector3(x,y,h+1);
            if(vizinho==0)
            {
                var fim=a+eixo;
                float z0=Math.Max(a.Z,Cota(a)),z1=Math.Max(a.Z,Cota(fim));
                if(z0>a.Z || z1>a.Z)
                    Face(margem,a,fim,new(fim.X,fim.Y,z1),new(x,y,z0),-n,new(.52f,.39f,.24f));
                return;
            }
            var b=new Vector3(x,y,vizinho+1);
            Face(agua,a,a+eixo,b+eixo,b,n,cor);
        }
        for(int y=0;y<lado;y++)
        for(int x=0;x<lado;)
        {
            int inicio=x,h=niveis[y*lado+x];
            if(h==0){x++;continue;}
            while(x<lado && niveis[y*lado+x]==h)
            {
                int k=y*lado+x;
                if(x>0)Queda(x,y,h,niveis[k-1],Vector3.UnitY,-Vector3.UnitX);
                if(x+1<lado)Queda(x+1,y,h,niveis[k+1],Vector3.UnitY,Vector3.UnitX);
                if(y>0)Queda(x,y,h,niveis[k-lado],Vector3.UnitX,-Vector3.UnitY);
                if(y+1<lado)Queda(x,y+1,h,niveis[k+lado],Vector3.UnitX,Vector3.UnitY);
                x++;
            }
            int z=h+1;
            Face(agua,new(inicio,y,z),new(x,y,z),new(x,y+1,z),new(inicio,y+1,z),Vector3.UnitZ,cor);
        }
        return (agua,margem);
    }
}
