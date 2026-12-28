using System;
using System.Collections.Generic;
using static Cubetuzas.WorldGen.Continentes;

namespace Cubetuzas.WorldGen;

// Nível é o último voxel líquido. Zero em nivel indica coluna seca.
internal sealed class Aguas
{
    const int B=Escalas.BlocosPorCelula, M=Lado*B;
    private readonly byte[] nivel=new byte[M*M], fundo=new byte[M*M];

    internal static (int X,int Y) Centro(int i)=>(i%Lado*B+B/2-1,i/Lado*B+B/2-1);

    // Cada avanço muda um único eixo, inclusive no empate de uma diagonal.
    internal static IEnumerable<(int X,int Y)> Linha((int X,int Y) a,(int X,int Y) b)
    {
        int dx=Math.Abs(b.X-a.X),dy=Math.Abs(b.Y-a.Y);
        int sx=Math.Sign(b.X-a.X),sy=Math.Sign(b.Y-a.Y);
        int x=0,y=0;
        yield return a;
        while(x<dx || y<dy)
        {
            if((2*x+1)*dy<=(2*y+1)*dx) x++;
            else y++;
            yield return (a.X+x*sx,a.Y+y*sy);
        }
    }

    internal static (int X,int Y) Fim(Canal c)
    {
        if(c.Para>=0) return Centro(c.Para);
        var (x,y)=Centro(c.De);
        return c.De%Lado==0 ? (0,y) : c.De%Lado==Lado-1 ? (M-1,y) :
            c.De<Lado ? (x,0) : (x,M-1);
    }

    internal Aguas(Litoral litoral,Lagos lagos,Rios rios)
    {
        for(int i=0;i<Lado*Lado;i++)
        {
            float? superficie=litoral.Dados[i]==Zona.Oceano ? Escalas.Mar : lagos.Superficie(i);
            if(superficie==null) continue;
            byte z=(byte)Math.Max(1,(int)superficie.Value);
            for(int y=0;y<B;y++)
            for(int x=0;x<B;x++)
            {
                int k=(i/Lado*B+y)*M+i%Lado*B+x;
                nivel[k]=z;
                fundo[k]=(byte)(z-1);
            }
        }

        // A margem mais próxima vence. Os eixos e as bacias têm prioridade.
        var distancia=new byte[M*M];
        Array.Fill(distancia,byte.MaxValue);
        void Marcar(int x,int y,float h,float leito,float largura)
        {
            int raio=(int)(largura/2);
            for(int dy=-raio;dy<=raio;dy++)
            for(int dx=-raio;dx<=raio;dx++)
            {
                int px=x+dx,py=y+dy,d=dx*dx+dy*dy;
                if((uint)px>=M || (uint)py>=M || 4*d>largura*largura) continue;
                int k=py*M+px;
                if(d>=distancia[k] || (nivel[k]!=0 && distancia[k]==byte.MaxValue)) continue;
                distancia[k]=(byte)d;
                nivel[k]=(byte)Math.Max(1,(int)h);
                fundo[k]=(byte)Math.Clamp((int)leito,0,nivel[k]-1);
            }
        }

        foreach(var c in rios.Canais)
        {
            var a=Centro(c.De);
            var b=Fim(c);
            var prox=c.Para<0 ? null : rios[c.Para];
            float fim=prox?.Nivel ?? (c.Para<0 ? c.Nivel : lagos.Superficie(c.Para) ?? Escalas.Mar);
            float baseFim=prox?.Fundo ?? fim-(c.Nivel-c.Fundo);
            int n=Math.Abs(b.X-a.X)+Math.Abs(b.Y-a.Y),j=0;
            foreach(var (x,y) in Linha(a,b))
            {
                float t=j++/(float)n;
                // O centro seguinte é preenchido pelo próprio trecho ou pela bacia.
                if(t==1 && c.Para>=0) break;
                Marcar(x,y,c.Nivel+t*(fim-c.Nivel),c.Fundo+t*(baseFim-c.Fundo),
                    c.Largura+t*((prox?.Largura ?? c.Largura)-c.Largura));
            }
        }
        foreach(var b in lagos.Bacias)
            if(rios[b.Saida]!=null)
                foreach(var (x,y) in Linha(Centro(b.MargemInterna),Centro(b.Saida)))
                    Marcar(x,y,b.Nivel,b.Nivel-1,1);

        // Em quedas, rebaixar o leito superior até os volumes compartilharem uma face.
        for(int k=0;k<nivel.Length;k++)
        {
            if(nivel[k]==0) continue;
            if(k%M!=0) Ligar(k,k-1);
            if(k>=M) Ligar(k,k-M);
        }
        void Ligar(int a,int b)
        {
            if(nivel[b]==0) return;
            fundo[a]=(byte)Math.Min(fundo[a],nivel[b]-1);
            fundo[b]=(byte)Math.Min(fundo[b],nivel[a]-1);
        }
    }

    internal ReadOnlySpan<byte> Niveis=>nivel;

    internal Coluna Preencher(int x,int y,Coluna solo)
    {
        int k=y*M+x;
        if(nivel[k]==0) return solo;
        return solo with { Topo=Math.Min(solo.Topo,fundo[k]), Agua=nivel[k] };
    }
}
