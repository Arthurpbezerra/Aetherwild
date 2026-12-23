using System.Collections.Generic;
using System.Numerics;

namespace Cubetuzas.Voxels;

// Executado só na importação, antes de aplicar pivô e escala.
// Mesher emite quatro vértices e seis índices consecutivos por face.
internal static class CompactadorVox
{
    internal static Malha Compactar(Malha fonte)
    {
        var saida=new Malha();
        var livres=new HashSet<Vertex>();
        var pontos=fonte.Vertices;
        for(int i=0;i<pontos.Count;i+=4)
        {
            var a=pontos[i];
            if(a.Color==pontos[i+1].Color && a.Color==pontos[i+2].Color && a.Color==pontos[i+3].Color)
                livres.Add(a);
            else
            {
                // Conservar a diagonal escolhida pela oclusão ambiente.
                int inicio=saida.Vertices.Count;
                for(int j=0;j<4;j++)saida.Vertices.Add(pontos[i+j]);
                for(int j=0;j<6;j++)saida.Indices.Add(inicio+fonte.Indices[i/4*6+j]-i);
            }
        }

        for(int i=0;i<pontos.Count;i+=4)
        {
            var a=pontos[i];
            if(!livres.Remove(a))continue;
            var u=pontos[i+1].Position-a.Position;
            var v=pontos[i+3].Position-a.Position;
            Vertex P(int x,int y)=>a with {Position=a.Position+u*x+v*y};
            int largura=1;
            while(livres.Remove(P(largura,0)))largura++;
            // A varredura de Mesher segue coordenadas positivas, inclusive nas faces negativas.
            int passo=Vector3.Dot(v,Vector3.One)>0?1:-1;
            int altura=1;
            while(true)
            {
                int x=0;
                while(x<largura && livres.Contains(P(x,altura*passo)))x++;
                if(x<largura)break;
                for(x=0;x<largura;x++)livres.Remove(P(x,altura*passo));
                altura++;
            }
            int y=passo>0?0:1-altura;
            int b=saida.Vertices.Count;
            saida.Vertices.Add(P(0,y));
            saida.Vertices.Add(P(largura,y));
            saida.Vertices.Add(P(largura,y+altura));
            saida.Vertices.Add(P(0,y+altura));
            saida.Indices.Add(b);
            saida.Indices.Add(b+2);
            saida.Indices.Add(b+1);
            saida.Indices.Add(b);
            saida.Indices.Add(b+3);
            saida.Indices.Add(b+2);
        }
        return saida;
    }
}
