using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Cubetuzas.WorldGen;
using Godot;
using static System.FormattableString;

public partial class TesteContinentes
{
    private static void Conferir(bool ok,string caso)
    {
        if(!ok) throw new InvalidDataException(caso);
    }

    private static void Sinteticos()
    {
        const int n=9;
        var terreno=new CelulaContinental[n*n];
        void Z(int x,int y,float z)=>terreno[y*n+x]=new(0,0,0,z);
        Lagos Resolver()=>new(terreno,new Litoral(terreno,n));
        Array.Fill(terreno,new CelulaContinental(0,0,0,80));
        Conferir(Resolver().Bacias.IsEmpty,"Planalto sem lago");
        Z(3,4,30); Z(4,4,63); Z(5,4,54);
        var fechada=Resolver();
        Conferir(fechada.Bacias.Length==1 && fechada.Bacias[0].Nivel==80 &&
            fechada.Bacias[0].Area==3 && fechada.Bacias[0].Saida==3*n+3 &&
            fechada.Bacias.SequenceEqual(Resolver().Bacias),"Bacia fechada com saídas empatadas");
        for(int x=3;x<=5;x++) Conferir(fechada.Superficie(4*n+x)==80,"Nível da bacia");
        GD.Print("PASS planalto, bacia fechada e empate estável");

        // Corte de oeste a leste com soleiras de 55 e 68 e fundos distintos.
        float[] perfil={40,55,52,51,68,56,60,80,80};
        for(int x=0;x<n;x++) Z(x,4,perfil[x]);
        var cadeia=Resolver();
        Conferir(cadeia.Bacias.Length==2 && cadeia.Bacias[0]==new Bacia(55,2,38,37)
            && cadeia.Bacias[1]==new Bacia(68,2,41,40)
            && cadeia.Superficie(39)==55 && cadeia.Superficie(42)==68
            && cadeia.Superficie(40)==null,"Bacias encadeadas");
        Z(4,4,54);
        var unida=Resolver();
        Conferir(unida.Bacias.Length==1 && unida.Bacias[0].Area==3 &&
            unida.Superficie(40)==55 && unida.Superficie(41)==null,"Soleira rebaixada");
        Array.Fill(terreno,new CelulaContinental(0,0,0,80));
        Z(3,4,50); Z(5,4,52); Z(4,4,60);
        for(int y=0;y<4;y++) Z(4,y,55);
        var gemeas=Resolver();
        Conferir(gemeas.Bacias.Length==2 && gemeas.Bacias[0].Saida==40 &&
            gemeas.Bacias[1].Saida==40,"Duas bacias com soleira comum");
        GD.Print("PASS bacias encadeadas, soleira rebaixada e saída comum");
    }

    private void ValidarLagos()
    {
        Sinteticos();
        var tempos=new double[5];
        for(int i=0;i<tempos.Length;i++)
        {
            long inicio=Stopwatch.GetTimestamp();
            var copia=new Lagos(mapa,litoral);
            tempos[i]=Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;
            Conferir(copia.Ids.SequenceEqual(lagos.Ids) && copia.Bacias.SequenceEqual(lagos.Bacias),"Repetição dos lagos");
        }
        int n=litoral.Lado;
        var areas=new int[lagos.Bacias.Length];
        using var bytes=new MemoryStream();
        using var w=new BinaryWriter(bytes);
        for(int i=0;i<lagos.Ids.Length;i++)
        {
            int id=lagos.Ids[i];
            w.Write(id);
            if(litoral.Dados[i]==Zona.Depressao) Conferir(id>=0,"Depressão sem lago");
            if(id<0) continue;
            areas[id]++;
            float h=lagos.Bacias[id].Nivel;
            Conferir(litoral.Dados[i]!=Zona.Oceano && mapa.Dados[i].Altitude<h,"Profundidade");
            foreach(int j in new[]{i-1,i+1,i-n,i+n})
                Conferir(mapa.Dados[j].Altitude>=h || lagos.Ids[j]==id,"Margem aberta ou nível inconsistente");
        }
        for(int id=0;id<areas.Length;id++)
        {
            var b=lagos.Bacias[id];
            int a=b.MargemInterna,s=b.Saida;
            Conferir(areas[id]==b.Area && lagos.Ids[a]==id && lagos.Ids[s]<0 &&
                mapa.Dados[s].Altitude==b.Nivel && Math.Abs(s%n-a%n)+Math.Abs(s/n-a/n)==1,"Extravasor");
            w.Write(b.Nivel); w.Write(b.Area); w.Write(a); w.Write(s);
        }
        GD.Print(Invariant($"lagos={areas.Length} células={areas.Sum()} maior={areas.DefaultIfEmpty().Max()} mediana5={tempos.Order().ElementAt(2):F3} ms pico={Process.GetCurrentProcess().PeakWorkingSet64}"));
        GD.Print($"PASS lagos SHA256={Convert.ToHexString(SHA256.HashData(bytes.ToArray()))}");
    }
}
