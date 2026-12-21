using System;

namespace Cubetuzas.WorldGen;

public sealed class Drenagem
{
    private readonly int[] sucessor, fluxo, distancia;
    public ReadOnlySpan<int> Sucessor=>sucessor;
    public ReadOnlySpan<int> Fluxo=>fluxo;
    public ReadOnlySpan<int> Distancia=>distancia;

    public Drenagem(Continentes mapa,Litoral litoral,Lagos lagos)
        : this(mapa.Dados,litoral,lagos) {}

    internal Drenagem(ReadOnlySpan<CelulaContinental> dados,Litoral litoral,Lagos lagos)
    {
        int n=litoral.Lado, total=dados.Length;
        if(total!=litoral.Dados.Length || total!=lagos.Ids.Length)
            throw new ArgumentException("Grades incompatíveis");
        sucessor=new int[total];
        fluxo=new int[total];
        distancia=new int[total];
        Array.Fill(sucessor,-1);
        Array.Fill(distancia,-1);
        var altura=new float[total];
        var fila=new int[total];
        int fim=0;
        Span<int> viz=new int[4];

        for(int i=0;i<total;i++)
        {
            bool mar=litoral.Dados[i]==Zona.Oceano;
            altura[i]=mar?Escalas.Mar:lagos.Superficie(i)??dados[i].Altitude;
            fluxo[i]=mar?0:1;
        }

        // Saídas do recorte e pontos com descida imediata iniciam a busca inversa.
        for(int i=0;i<total;i++)
        {
            int count=Vizinhos(i,n,viz);
            if(count==4 && litoral.Dados[i]!=Zona.Oceano)
            {
                float menor=altura[i];
                foreach(int j in viz)
                    if(altura[j]<menor)
                    {
                        menor=altura[j];
                        sucessor[i]=j;
                    }
                if(sucessor[i]<0) continue;
            }
            distancia[i]=0;
            fila[fim++]=i;
        }

        // A primeira visita é o caminho plano mais curto até uma saída válida.
        for(int k=0;k<fim;k++)
        {
            int i=fila[k];
            int count=Vizinhos(i,n,viz);
            foreach(int j in viz[..count])
            {
                if(distancia[j]>=0 || altura[j]!=altura[i]) continue;
                int id=lagos.Ids[j];
                if(id>=0 && lagos.Ids[i]!=id)
                {
                    var b=lagos.Bacias[id];
                    if(j!=b.MargemInterna || i!=b.Saida) continue;
                }
                distancia[j]=distancia[i]+1;
                sucessor[j]=i;
                fila[fim++]=j;
            }
        }
        if(fim!=total) throw new InvalidOperationException("Área plana sem saída");

        // Kahn: só repassar a contribuição após receber todos os afluentes.
        var entradas=new int[total];
        foreach(int j in sucessor) if(j>=0) entradas[j]++;
        fim=0;
        for(int i=0;i<total;i++) if(entradas[i]==0) fila[fim++]=i;
        for(int k=0;k<fim;k++)
        {
            int i=fila[k], j=sucessor[i];
            if(j<0) continue;
            fluxo[j]+=fluxo[i];
            if(--entradas[j]==0) fila[fim++]=j;
        }
        if(fim!=total) throw new InvalidOperationException("Ciclo na drenagem");
    }

    private static int Vizinhos(int i,int n,Span<int> viz)
    {
        int k=0;
        if(i%n>0) viz[k++]=i-1;
        if(i%n<n-1) viz[k++]=i+1;
        if(i>=n) viz[k++]=i-n;
        if(i<n*(n-1)) viz[k++]=i+n;
        return k;
    }
}
