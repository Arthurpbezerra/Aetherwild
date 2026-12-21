using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Cubetuzas.WorldGen;
using Godot;
using static System.FormattableString;
using static Cubetuzas.WorldGen.Continentes;

public partial class TesteContinentes
{
    private Rios rios=null!;
    private Canal[] destaque=Array.Empty<Canal>();
    private int nascentes,confluencias,emissarios;
    private bool realcar=true;

    private void ResumirRios()
    {
        destaque=rios.Destaque();
        foreach(var c in rios.Canais)
        {
            if(c.Afluentes>=2) confluencias++;
            if(c.SaidaDeLago) emissarios++;
            if(c.Afluentes!=0 || c.SaidaDeLago) continue;
            nascentes++;
        }
    }

    private static void Confluencia()
    {
        // Vale em V com dois braços laterais e um eixo central até o mar.
        var dados=new CelulaContinental[81];
        for(int y=0;y<9;y++)
        for(int x=0;x<9;x++)
            dados[y*9+x]=new(0,0,0,y==0?40:55+y+3*Math.Abs(x-4));
        var costa=new Litoral(dados,9);
        var agua=new Lagos(dados,costa);
        var d=new Drenagem(dados,costa,agua);
        var r=new Rios(dados,costa,agua,d,2);
        Conferir(r[39]?.Para==40 && r[41]?.Para==40 && r[49]?.Para==40 &&
            r[40]?.Afluentes==3 && r[40]?.Para==31,"Confluência em Y");
        Conferir(d.Fluxo[40]==1+d.Fluxo[39]+d.Fluxo[41]+d.Fluxo[49],"Soma na junção");
        var a=r.Trajeto(39).Skip(1).ToArray();
        Conferir(a.SequenceEqual(r.Trajeto(41).Skip(1)) && a[^1].Para==4 &&
            r[4]==null && costa.Dados[4]==Zona.Oceano,"Trecho compartilhado");
        GD.Print("PASS confluência sintética, soma e foz no mar");
    }

    private void ValidarRios()
    {
        Confluencia();
        var tempos=new double[5];
        for(int k=0;k<5;k++)
        {
            long inicio=Stopwatch.GetTimestamp();
            var outra=new Rios(mapa,litoral,lagos,drenagem);
            tempos[k]=Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;
            Conferir(outra.Canais.SequenceEqual(rios.Canais) && outra.Terreno.SequenceEqual(rios.Terreno),"Repetição dos canais");
        }
        var vistos=new bool[Lado*Lado];
        int mar=0,lago=0,borda=0;
        for(int i=0;i<vistos.Length;i++)
        {
            bool canal=litoral.Dados[i]!=Zona.Oceano && lagos.Ids[i]<0 && drenagem.Fluxo[i]>=Rios.Limiar;
            Conferir(rios[i].HasValue==canal,"Limiar");
            if(!canal) Conferir(rios.Terreno[i]==mapa.Dados[i].Altitude,"Escavação fora do canal");
        }
        using var bytes=new MemoryStream();
        using var w=new BinaryWriter(bytes);
        foreach(var c in rios.Canais)
        {
            w.Write(c.De); w.Write(c.Para); w.Write(c.Largura); w.Write(c.Fundo);
            w.Write(c.Nivel); w.Write(c.Afluentes); w.Write(c.SaidaDeLago);
            Conferir(c.Largura>0 && c.Fundo>=0 && c.Fundo<c.Nivel && c.Nivel==mapa.Dados[c.De].Altitude &&
                c.Fundo==rios.Terreno[c.De] && c.Para==drenagem.Sucessor[c.De],"Perfil");
            int j=c.Para;
            if(j<0) borda++;
            else
            {
                Conferir(Math.Abs(c.De%Lado-j%Lado)+Math.Abs(c.De/Lado-j/Lado)==1,"Descontinuidade");
                if(rios[j] is Canal prox)
                    Conferir(prox.Nivel<=c.Nivel && prox.Fundo<=c.Fundo && prox.Largura>=c.Largura,"Perfil a jusante");
                else if(litoral.Dados[j]==Zona.Oceano) { mar++; Conferir(c.Nivel>=Escalas.Mar,"Mar"); }
                else { lago++; Conferir(lagos.Superficie(j)<=c.Nivel,"Lago ou canal interrompido"); }
            }
            if(c.Afluentes==0)
                foreach(var passo in rios.Trajeto(c.De)) vistos[passo.De]=true;
        }
        Conferir(vistos.Count(x=>x)==rios.Canais.Length,"Trecho inalcançável");
        GD.Print($"PASS canais={rios.Canais.Length} nascentes={nascentes} confluências={confluencias} saídasDeLago={emissarios} fozMar={mar} fozLago={lago} borda={borda}");
        if(destaque.Length>0)
        {
            int a=destaque[0].De,b=destaque[^1].Para;
            GD.Print($"PASS nascente=({a%Lado},{a/Lado}) destino=({b%Lado},{b/Lado}) {Destino(b)} trechos={destaque.Length}");
        }
        GD.Print(Invariant($"rios mediana5={tempos.Order().ElementAt(2):F3} ms pico={Process.GetCurrentProcess().PeakWorkingSet64} bytes"));
        GD.Print($"PASS rios SHA256={Convert.ToHexString(SHA256.HashData(bytes.ToArray()))}");
    }

    private string Destino(int i)=>litoral.Dados[i]==Zona.Oceano?"Oceano":"Lago";
}
