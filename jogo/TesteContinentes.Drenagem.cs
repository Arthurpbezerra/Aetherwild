using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Godot;
using Cubetuzas.WorldGen;
using static System.FormattableString;

public partial class TesteContinentes
{
    private static void VerificarCaminhos(Continentes? mapaReal, CelulaContinental[]? sintetico,
        Litoral costa,Lagos agua,Drenagem d)
    {
        int n=costa.Lado,total=n*n;
        float Altura(int i)=>costa.Dados[i]==Zona.Oceano?Escalas.Mar:
            agua.Superficie(i)??(mapaReal!=null?mapaReal.Dados[i]:sintetico![i]).Altitude;
        var contagem=new int[total];
        var visitas=new int[total];
        int fontes=0,mar=0,borda=0,maior=0;
        for(int origem=0;origem<total;origem++)
        {
            int i=origem, passos=0;
            bool contribui=costa.Dados[i]!=Zona.Oceano;
            if(contribui) fontes++;
            while(true)
            {
                Conferir(visitas[i]!=origem+1,"Ciclo no caminho");
                visitas[i]=origem+1;
                if(contribui) contagem[i]++;
                int j=d.Sucessor[i];
                bool oceano=costa.Dados[i]==Zona.Oceano;
                bool limite=i%n==0 || i%n==n-1 || i<n || i>=total-n;
                Conferir((j==-1)==(oceano||limite),"Destino inválido");
                if(j==-1) break;
                Conferir((uint)j<total && Math.Abs(i%n-j%n)+Math.Abs(i/n-j/n)==1,"Salto na grade");
                float a=Altura(i),b=Altura(j);
                Conferir(a>b || (a==b && d.Distancia[i]==d.Distancia[j]+1),"Subida ou empate inválido");
                int id=agua.Ids[i];
                if(id>=0 && agua.Ids[j]!=id)
                    Conferir(agua.Bacias[id].MargemInterna==i && agua.Bacias[id].Saida==j,"Extravasor ignorado");
                i=j;
                passos++;
            }
            maior=Math.Max(maior,passos);
        }
        Conferir(d.Fluxo.SequenceEqual(contagem),"Acumulação diferente da contagem direta");
        for(int i=0;i<total;i++)
            if(d.Sucessor[i]==-1)
            {
                if(costa.Dados[i]==Zona.Oceano) mar+=d.Fluxo[i];
                else borda+=d.Fluxo[i];
            }
        Conferir(fontes==mar+borda,"Perda de contribuição");
        GD.Print($"PASS caminhos={total} ciclos=0 máximo={maior} contribuição={fontes} oceano={mar} borda={borda}");
    }

    private void ValidarDrenagem()
    {
        const int n=9;
        var t=new CelulaContinental[n*n];
        Drenagem Resolver()
        {
            var c=new Litoral(t,n);
            var l=new Lagos(t,c);
            var d=new Drenagem(t,c,l);
            VerificarCaminhos(null,t,c,l,d);
            return d;
        }
        Array.Fill(t,new CelulaContinental(0,0,0,80));
        var plano=Resolver();
        for(int i=0;i<t.Length;i++)
            Conferir(plano.Distancia[i]==Math.Min(Math.Min(i%n,n-1-i%n),Math.Min(i/n,n-1-i/n)),"Distância no planalto");
        t[40]=new(0,0,0,30);
        Conferir(Resolver().Sucessor[40]==31,"Bacia fechada");
        float[] perfil={40,55,52,51,68,56,60,80,80};
        for(int x=0;x<n;x++) t[36+x]=new(0,0,0,perfil[x]);
        var cadeia=Resolver();
        for(int i=37;i<=42;i++) Conferir(cadeia.Sucessor[i]==i-1,"Bacias encadeadas");
        Array.Fill(t,new CelulaContinental(0,0,0,48));
        t[0]=default;
        Resolver();
        Array.Clear(t);
        Resolver();
        GD.Print("PASS planalto, bacia, encadeamento, nível do mar e oceano integral");
        VerificarCaminhos(mapa,null,litoral,lagos,drenagem);
        var tempos=new double[5];
        for(int k=0;k<5;k++)
        {
            long inicio=Stopwatch.GetTimestamp();
            var outra=new Drenagem(mapa,litoral,lagos);
            tempos[k]=Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;
            Conferir(drenagem.Sucessor.SequenceEqual(outra.Sucessor) &&
                drenagem.Distancia.SequenceEqual(outra.Distancia) &&
                drenagem.Fluxo.SequenceEqual(outra.Fluxo),"Repetição de drenagem");
        }
        using var bytes=new MemoryStream();
        using var w=new BinaryWriter(bytes);
        for(int i=0;i<drenagem.Fluxo.Length;i++)
        {
            w.Write(drenagem.Sucessor[i]); w.Write(drenagem.Distancia[i]); w.Write(drenagem.Fluxo[i]);
        }
        GD.Print(Invariant($"drenagem mediana5={tempos.Order().ElementAt(2):F3} ms pico={Process.GetCurrentProcess().PeakWorkingSet64} bytes"));
        GD.Print($"PASS drenagem SHA256={Convert.ToHexString(SHA256.HashData(bytes.ToArray()))}");
    }
}
