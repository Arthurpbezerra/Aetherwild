using System;
using static Cubetuzas.WorldGen.Continentes;

namespace Cubetuzas.WorldGen;

public enum Bioma : byte { Oceano, Lago, Rio, Neve, Montanha, Deserto, Selva, Savana, Taiga, Floresta, Grama }

public readonly record struct Ambiente(Bioma Tipo,float Densidade,float Carvalho,float Pinheiro,float Morta);

public sealed class Biomas
{
    private readonly Ambiente[] dados=new Ambiente[Lado*Lado];
    public ReadOnlySpan<Ambiente> Dados=>dados;

    public Biomas(Continentes mapa,Litoral litoral,Lagos lagos,Rios rios,Clima clima)
    {
        var ruido=new Relevo(mapa.Semente);
        for(int i=0;i<dados.Length;i++)
        {
            var a=mapa.Dados[i];
            var c=clima.Dados[i];
            float N(uint dominio)=>(float)ruido.Noise(i%Lado,i/Lado,19,dominio);
            dados[i]=Avaliar(litoral.Dados[i]==Zona.Oceano,lagos.Ids[i]>=0,rios[i]!=null,
                a.Altitude,a.Caos,c.Temperatura,c.Umidade,N(317),N(318),N(319),N(320));
        }
    }

    internal static Ambiente Avaliar(bool mar,bool lago,bool rio,float z,float caos,float t,float u,
        float mata,float carvalho,float pinheiro,float morta)
    {
        if(mar || lago || rio) return new(mar?Bioma.Oceano:lago?Bioma.Lago:Bioma.Rio,0,0,0,0);
        float frio=Math.Clamp((t+.65f)/.45f,0,1);
        float d=Math.Clamp((u-.31f)/.38f,0,1)*(.55f+.45f*mata)*frio;
        Bioma tipo=(t,u) switch {
            (<-.42f,_) when z>=65 => Bioma.Neve,
            _ when z>=77 && caos>.32f && d<.6f => Bioma.Montanha,
            (>.36f,<.31f) => Bioma.Deserto,
            (>.23f,>.58f) when d>.48f => Bioma.Selva,
            (>.24f,<.51f) => Bioma.Savana,
            (<-.22f,>.32f) => Bioma.Taiga,
            _ when d>.31f => Bioma.Floresta,
            _ => Bioma.Grama
        };
        // Pesos relativos das três formas existentes. A escolha da árvore fica para a integração.
        return new(tipo,d,d*u*(1+t)*.5f*(.3f+.7f*carvalho),
            d*(1-t)*.5f*(.3f+.7f*pinheiro),d*(1-u)*.2f*(.3f+.7f*morta));
    }
}
