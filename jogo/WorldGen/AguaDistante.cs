using System;
using System.Numerics;
using Cubetuzas.Voxels;

namespace Cubetuzas.WorldGen;

// Mesma cota da água local, inclusive nos canais de uma célula.
internal static class AguaDistante
{
    internal static Malha Construir(ReadOnlySpan<byte> niveis,int lado,Vector3 cor)
    {
        var agua=new Malha();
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
            if(vizinho==0)return;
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
        return agua;
    }
}
