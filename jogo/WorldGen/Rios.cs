using System;
using System.Collections.Generic;
using System.Linq;

namespace Cubetuzas.WorldGen;

// De e Para são índices de células. Para = -1 indica a borda seca.
public readonly record struct Canal(int De,int Para,float Largura,float Fundo,float Nivel,
    int Afluentes,bool SaidaDeLago);

public sealed class Rios
{
    public const int Limiar=48;
    private readonly Canal[] canais;
    private readonly int[] indice;
    private readonly float[] terreno;
    public ReadOnlySpan<Canal> Canais=>canais;
    public ReadOnlySpan<float> Terreno=>terreno;
    public Canal? this[int i]=>indice[i]<0?null:canais[indice[i]];

    public Rios(Continentes mapa,Litoral litoral,Lagos lagos,Drenagem drenagem)
        : this(mapa.Dados,litoral,lagos,drenagem,Limiar) {}

    internal Rios(ReadOnlySpan<CelulaContinental> dados,Litoral litoral,Lagos lagos,
        Drenagem drenagem,int limiar)
    {
        int total=dados.Length;
        if(limiar<1 || total!=litoral.Dados.Length || total!=lagos.Ids.Length || total!=drenagem.Fluxo.Length)
            throw new ArgumentException("Parâmetros de rios incompatíveis");
        terreno=new float[total];
        indice=new int[total];
        Array.Fill(indice,-1);
        var entradas=new int[total];
        var emissario=new bool[total];
        foreach(var b in lagos.Bacias) emissario[b.Saida]=true;

        int quantidade=0;
        for(int i=0;i<total;i++)
        {
            terreno[i]=dados[i].Altitude;
            if(litoral.Dados[i]==Zona.Oceano || lagos.Ids[i]>=0 || drenagem.Fluxo[i]<limiar) continue;
            indice[i]=quantidade++;
            int j=drenagem.Sucessor[i];
            if(j>=0) entradas[j]++;
        }

        // A cota original já é não crescente. A profundidade cresce com a
        // contribuição, portanto o fundo também não sobe entre trechos.
        canais=new Canal[quantidade];
        for(int i=0;i<total;i++)
        {
            if(indice[i]<0) continue;
            float escala=MathF.Log2((float)drenagem.Fluxo[i]/limiar);
            float largura=Math.Min(12,1.5f+1.25f*escala);
            float profundidade=Math.Min(5,1+.5f*escala);
            float nivel=terreno[i];
            terreno[i]=nivel-profundidade;
            canais[indice[i]]=new(i,drenagem.Sucessor[i],largura,terreno[i],nivel,entradas[i],emissario[i]);
        }
    }

    internal Canal[] Destaque()
    {
        Canal[] maior=[];
        foreach(var c in canais)
        {
            if(c.Afluentes!=0 || c.SaidaDeLago) continue;
            var rota=Trajeto(c.De).ToArray();
            if(rota[^1].Para>=0 && rota.Length>maior.Length) maior=rota;
        }
        return maior;
    }

    // Um trecho comum após uma confluência tem apenas um registro.
    public IEnumerable<Canal> Trajeto(int inicio)
    {
        for(int i=inicio;i>=0 && indice[i]>=0;)
        {
            var trecho=canais[indice[i]];
            yield return trecho;
            i=trecho.Para;
        }
    }
}
