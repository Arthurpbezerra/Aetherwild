using System;
using static Cubetuzas.WorldGen.Continentes;

namespace Cubetuzas.WorldGen;

public readonly record struct CelulaClima(float BaseT,float BaseU,float Rocha,
    float PostoT,float PostoU,float PostoAltitude,float PostoFluxo,
    float Temperatura,float Antes,float Umidade);

public sealed class Clima
{
    private readonly CelulaClima[] dados=new CelulaClima[Lado*Lado];
    public ReadOnlySpan<CelulaClima> Dados=>dados;

    // Ordena os índices para devolver os postos na ordem espacial original.
    internal static float[] Postos(float[] valores)
    {
        int n=valores.Length;
        var ordem=new int[n];
        var postos=new float[n];
        for(int i=0;i<n;i++) ordem[i]=i;
        Array.Sort(ordem,(a,b)=>valores[a].CompareTo(valores[b]));
        for(int i=0;i<n;)
        {
            int fim=i+1;
            while(fim<n && valores[ordem[fim]]==valores[ordem[i]]) fim++;
            float posto=n==1 ? .5f : (i+fim-1)/(2f*(n-1));
            while(i<fim) postos[ordem[i++]]=posto;
        }
        return postos;
    }

    internal static float Temperatura(float t,float altitude,float rocha)=>
        (t+2*(1-altitude)+rocha)*.5f-1;

    internal static float Evaporar(float u,float t)=>u*(1-.5f*Math.Max(0,t-.4f)/.6f);

    public Clima(Continentes mapa,Litoral litoral,Drenagem drenagem)
    {
        int n=0;
        foreach(var zona in litoral.Dados) if(zona!=Zona.Oceano) n++;
        var t=new float[n];
        var u=new float[n];
        var z=new float[n];
        var f=new float[n];
        var ruido=new Relevo(mapa.Semente);
        int j=0;
        for(int i=0;i<dados.Length;i++)
        {
            if(litoral.Dados[i]==Zona.Oceano) continue;
            int x=i%Lado,y=i/Lado;
            double N(int escala,uint dominio)=>ruido.Noise(4*x+3*y,4*y-3*x,5*escala,dominio);
            t[j]=(float)(.75*N(61,312)+.25*N(23,313));
            u[j]=(float)(.75*N(49,314)+.25*N(17,315));
            z[j]=mapa.Dados[i].Altitude;
            f[j]=drenagem.Fluxo[i];
            dados[i]=new(t[j],u[j],(float)N(87,316),0,0,0,0,0,0,0);
            j++;
        }
        var pt=Postos(t);
        var pu=Postos(u);
        var pz=Postos(z);
        var pf=Postos(f);
        j=0;
        for(int i=0;i<dados.Length;i++)
        {
            if(litoral.Dados[i]==Zona.Oceano) continue;
            float temp=Temperatura(pt[j],pz[j],dados[i].Rocha);
            float antes=(pu[j]+pf[j]+.75f*.5f)/2.75f;
            dados[i]=dados[i] with { PostoT=pt[j],PostoU=pu[j],PostoAltitude=pz[j],
                PostoFluxo=pf[j],Temperatura=temp,Antes=antes,Umidade=Evaporar(antes,temp) };
            j++;
        }
    }
}
