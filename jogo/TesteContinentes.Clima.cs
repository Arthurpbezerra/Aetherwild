using Godot;
using Cubetuzas.WorldGen;
using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Security.Cryptography;
using static System.FormattableString;

public partial class TesteContinentes
{
    private Clima clima=null!;
    private int campo;
    private static readonly string[,] Campos={
        {"Temperatura final","Ruído de temperatura","Posto de temperatura","Posto de altitude","Ruído de rocha"},
        {"Umidade final","Ruído de umidade","Posto de umidade","Posto de fluxo","Antes da evaporação"}
    };
    private bool Termica=>vista==Vista.Temperatura;
    private float Valor(CelulaClima c)=>Termica ? campo switch {
        0=>(c.Temperatura+1)/2,1=>c.BaseT,2=>c.PostoT,3=>c.PostoAltitude,_=>c.Rocha
    } : campo switch {
        0=>c.Umidade,1=>c.BaseU,2=>c.PostoU,3=>c.PostoFluxo,_=>c.Antes
    };

    private Color Gradiente(float t)=>Gradiente(t,Termica);
    private static Color Gradiente(float t,bool termica)
    {
        var a=termica?new Color("4055AD"):new Color("BC7045");
        var b=termica?new Color("FFF2AD"):new Color("EBDF9D");
        var c=termica?new Color("CB342D"):new Color("008A93");
        return t<.5f?a.Lerp(b,t*2):b.Lerp(c,t*2-1);
    }

    private void PainelClima()
    {
        void Texto(int x,int y,string s,int tam=18,string cor="F3F4EE")=>
            DrawString(ThemeDB.FallbackFont,new(x,y),s,HorizontalAlignment.Left,-1,tam,new Color(cor));
        Texto(736,108,"Escala normalizada",22);
        for(int i=0;i<=200;i++)
            DrawRect(new Rect2(736,137+i,32,1),Gradiente(1-i/200f));
        float Escala(float v)=>Termica && campo==0?2*v-1:v;
        for(int i=0;i<=4;i++) Texto(785,145+50*i,Escala(1-i/4f).ToString("F2"));
        float min=1,max=0;
        for(int i=0;i<clima.Dados.Length;i++)
        {
            if(litoral.Dados[i]==Zona.Oceano) continue;
            float v=Valor(clima.Dados[i]);
            min=Math.Min(v,min);
            max=Math.Max(v,max);
        }
        Texto(736,385,min<=max?$"Observado   {Escala(min):F3} a {Escala(max):F3}":"Sem terra");
        Texto(736,436,"C   Alternar campo",20,"88DCCE");
        for(int i=0;i<Campos.GetLength(1);i++)
            Texto(736,478+i*35,(campo==i?"›  ":"   ")+Campos[Termica?0:1,i],18,campo==i?"FFDF83":"C0D2DE");
        Texto(736,700,"Oceano fora da amostra",16);
    }

    private void ValidarClima()
    {
        static void Exigir(bool ok) { if(!ok) throw new InvalidDataException("Clima inválido"); }
        Exigir(Clima.Postos(new float[]{5,1,3,1,5}).SequenceEqual(new[]{.875f,.125f,.5f,.125f,.875f}));
        Exigir(Clima.Postos(new[]{2f})[0]==.5f);
        Exigir(Clima.Postos(new float[65536]).All(v=>v==.5f));
        Exigir(Clima.Temperatura(.5f,1,.5f)<Clima.Temperatura(.5f,0,.5f));
        Exigir(Clima.Evaporar(1,.4f)==1 && Clima.Evaporar(1,.7f)>Clima.Evaporar(1,1));
        float tMin=1,tMax=-1,uMin=1,uMax=0;
        int quentes=0;
        using var bytes=new MemoryStream();
        using var w=new BinaryWriter(bytes);
        for(int i=0;i<clima.Dados.Length;i++)
        {
            var c=clima.Dados[i];
            if(litoral.Dados[i]==Zona.Oceano) { Exigir(c==default); continue; }
            w.Write(i);
            foreach(float v in new[]{c.BaseT,c.BaseU,c.Rocha,c.PostoT,c.PostoU,c.PostoAltitude,c.PostoFluxo,c.Antes,c.Umidade})
            {
                Exigir(v>=0 && v<=1);
                w.Write(v);
            }
            w.Write(c.Temperatura);
            Exigir(c.Temperatura is >=-1 and <=1);
            if(c.Temperatura>.4f) { Exigir(c.Umidade<c.Antes); quentes++; }
            else Exigir(c.Umidade==c.Antes);
            tMin=Math.Min(tMin,c.Temperatura); tMax=Math.Max(tMax,c.Temperatura);
            uMin=Math.Min(uMin,c.Umidade); uMax=Math.Max(uMax,c.Umidade);
        }
        var tempos=new double[5];
        for(int i=0;i<5;i++)
        {
            long inicio=Stopwatch.GetTimestamp();
            var copia=new Clima(mapa,litoral,drenagem);
            tempos[i]=Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;
            Exigir(copia.Dados.SequenceEqual(clima.Dados));
        }
        GD.Print(Invariant($"PASS clima empates constante altitude evaporação={quentes} T={tMin:F3}..{tMax:F3} U={uMin:F3}..{uMax:F3}"));
        GD.Print(Invariant($"clima mediana5={tempos.Order().ElementAt(2):F3} ms pico={Process.GetCurrentProcess().PeakWorkingSet64} bytes"));
        GD.Print($"PASS clima SHA256={Convert.ToHexString(SHA256.HashData(bytes.ToArray()))}");
    }
}
