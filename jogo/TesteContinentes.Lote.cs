using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Cubetuzas.Voxels;
using Cubetuzas.WorldGen;
using Godot;
using static System.FormattableString;
using static Cubetuzas.WorldGen.Continentes;

public partial class TesteContinentes
{
    private string AssinaturaMapa()
    {
        using var dados=new MemoryStream();
        using var w=new BinaryWriter(dados);
        w.Write(Hash(mapa));
        w.Write(HashBiomas(biomas));
        for(int i=0;i<Lado*Lado;i++)
        {
            w.Write((byte)litoral.Dados[i]);
            w.Write(lagos.Ids[i]);
            w.Write(drenagem.Sucessor[i]); w.Write(drenagem.Distancia[i]); w.Write(drenagem.Fluxo[i]);
            w.Write(rios.Terreno[i]);
            var c=clima.Dados[i];
            w.Write(c.BaseT); w.Write(c.BaseU); w.Write(c.Rocha);
            w.Write(c.PostoT); w.Write(c.PostoU); w.Write(c.PostoAltitude); w.Write(c.PostoFluxo);
            w.Write(c.Temperatura); w.Write(c.Antes); w.Write(c.Umidade);
        }
        foreach(var b in lagos.Bacias)
        {
            w.Write(b.Nivel); w.Write(b.Area); w.Write(b.MargemInterna); w.Write(b.Saida);
        }
        foreach(var c in rios.Canais)
        {
            w.Write(c.De); w.Write(c.Para); w.Write(c.Largura); w.Write(c.Fundo);
            w.Write(c.Nivel); w.Write(c.Afluentes); w.Write(c.SaidaDeLago);
        }
        return Convert.ToHexString(SHA256.HashData(dados.GetBuffer().AsSpan(0,(int)dados.Length)));
    }

    private static string JanelaLote(int seed,bool inverso,out double ms)
    {
        var fonte=new TerrenoContinental(seed);
        var inicio=Stopwatch.GetTimestamp();
        var mata=new Floresta(seed,continente:fonte);
        var mundo=new Secoes();
        var (x,y)=fonte.Inicio;
        for(int i=0;i<16;i++)
        {
            int k=inverso?15-i:i;
            var chave=new Chunk(Fluxo.Base(x+.5f)+k%4,Fluxo.Base(y+.5f)+k/4);
            var r=Fluxo.GerarFonte(chave,0,seed,Terreno.Cores,fonte,mata);
            foreach(var parte in r.Partes) mundo.Instalar(parte.Chave,parte.Grade);
        }
        var jogador=new Cubetuzas.Exploracao.Corpo(mundo,new(x+.5f,y+.5f,fonte.Amostrar(x,y).Topo+1));
        Conferir(jogador.NoChao,"Início sem apoio");
        ms=Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;
        return mundo.Hash();
    }

    private string MedirSemente(int seed,bool inverso,Image painel,out string tempo)
    {
        var inicio=Stopwatch.GetTimestamp();
        mapa=new(seed);
        litoral=new(mapa);
        lagos=new(mapa,litoral);
        drenagem=new(mapa,litoral,lagos);
        rios=new(mapa,litoral,lagos,drenagem);
        clima=new(mapa,litoral,drenagem);
        biomas=new(mapa,litoral,lagos,rios,clima);
        double ms=Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;
        VerificarCaminhos(mapa,null,litoral,lagos,drenagem);
        var n=new int[Paleta.Length];
        var areas=new int[lagos.Bacias.Length];
        double soma=0;
        float max=0;
        const int total=Lado*Lado;
        for(int i=0;i<total;i++)
        {
            var h=mapa.Dados[i].Altitude;
            Conferir(h>=0 && h<Escalas.Altura,"Altitude");
            soma+=h;
            max=Math.Max(max,h);
            n[(int)biomas.Dados[i].Tipo]++;
            int id=lagos.Ids[i];
            if(id>=0) areas[id]++;
            bool canal=id<0 && litoral.Dados[i]!=Zona.Oceano && drenagem.Fluxo[i]>=Rios.Limiar;
            var tipo=biomas.Dados[i].Tipo;
            Conferir((tipo==Bioma.Lago)==(id>=0) && (tipo==Bioma.Rio)==canal &&
                (tipo==Bioma.Oceano)==(litoral.Dados[i]==Zona.Oceano),"Água e bioma");
            Conferir(canal==rios[i].HasValue,"Canal ausente ou indevido");
            painel.SetPixel(seed%6*(Lado+4)+i%Lado,seed/6*(Lado+4)+Lado-1-i/Lado,CorBioma(i));
        }
        for(int i=0;i<areas.Length;i++) Conferir(areas[i]==lagos.Bacias[i].Area,"Área do lago");
        var comprimentos=rios.Canais.ToArray().Where(c=>c.Afluentes==0 && !c.SaidaDeLago)
            .Select(c=>rios.Trajeto(c.De).Count()).ToArray();
        int fozMar=0,fozLago=0,saidas=0;
        foreach(var c in rios.Canais)
        {
            int j=c.Para;
            Conferir(j==drenagem.Sucessor[c.De] && c.Fundo<c.Nivel && c.Largura>0,"Leito");
            if(j<0) saidas++;
            else if(rios[j] is Canal prox)
                Conferir(prox.Nivel<=c.Nivel && prox.Fundo<=c.Fundo && prox.Largura>=c.Largura,"Perfil");
            else if(litoral.Dados[j]==Zona.Oceano) fozMar++;
            else { Conferir(lagos.Superficie(j)<=c.Nivel,"Foz"); fozLago++; }
        }
        int terra=n.Skip(3).Sum();
        if(seed<=2) Conferir(n.All(v=>v>0) && n.Skip(3).Max()*2<=terra && rios.Destaque().Length>0,"Variedade");
        if(n.Skip(3).Any(v=>v==0 || v*2>terra))
            GD.Print($"Revisar composição da semente {seed}");
        var hash=AssinaturaMapa();
        string janela=JanelaLote(seed,inverso,out double carga);
        tempo=Invariant($"{seed},{ms:F3},{carga:F3}");
        return Invariant($"{seed},{1.0-terra/(double)total:F6},{terra/(double)total:F6},{soma/total:F3},{max:F3},{comprimentos.Length},{rios.Canais.Length},{comprimentos.DefaultIfEmpty().Average():F2},{comprimentos.DefaultIfEmpty().Max()},{fozMar},{fozLago},{saidas},{areas.Length},{areas.Sum()},{areas.DefaultIfEmpty().Max()},0,")
            +string.Join(",",n)+","+string.Join(",",n.Skip(3).Select(v=>Invariant($"{100.0*v/terra:F3}")))+","+hash+","+janela;
    }

    private void ValidarLote(bool inverso)
    {
        string dir=ProjectSettings.GlobalizePath("res://testes/etapa-17/");
        Directory.CreateDirectory(dir);
        var nomes=Enum.GetNames<Bioma>();
        string ordem=inverso?"inverso":"direto";
        using var painel=Image.CreateEmpty(6*(Lado+4)-4,5*(Lado+4)-4,false,Image.Format.Rgb8);
        painel.Fill(new Color("101821"));
        using var csv=new StreamWriter(dir+ordem+".csv");
        using var tempos=new StreamWriter(dir+"tempos-"+ordem+".csv");
        csv.WriteLine("seed,agua,terra,altMedia,altMax,nascentes,canais,compMedio,compMax,fozMar,fozLago,borda,lagos,areaTotal,areaMax,ciclos,"+
            string.Join(",",nomes)+","+string.Join(",",nomes.Skip(3).Select(v=>"pct"+v))+",mapa,janela");
        tempos.WriteLine("seed,mapaMs,janelaMs");
        var hashes=new System.Collections.Generic.HashSet<string>();
        var referencia=inverso?File.ReadAllLines(dir+"direto.csv"):null;
        int falhas=0;
        for(int seed=0;seed<30;seed++)
        {
            try
            {
                string linha=MedirSemente(seed,inverso,painel,out string tempo);
                csv.WriteLine(linha);
                tempos.WriteLine(tempo);
                Conferir(hashes.Add(linha.Split(',')[^2]),"Mapa duplicado");
                if(referencia!=null) Conferir(referencia[seed+1]==linha,"Dados divergentes");
                GD.Print("PASS "+tempo);
            }
            catch(Exception e) { falhas++; GD.PushError($"seed={seed} {e}"); }
        }
        if(!inverso) Conferir(painel.SavePng(dir+"painel.png")==Error.Ok,"Painel");
        Conferir(falhas==0,$"Falhas no lote {ordem} = {falhas}");
        using var processo=Process.GetCurrentProcess();
        GD.Print($"pico={processo.PeakWorkingSet64}");
        GD.Print($"PASS lote {ordem} 30/30");
    }
}
