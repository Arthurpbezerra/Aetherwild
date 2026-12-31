using Godot;
using System;

namespace Cubetuzas.Figuras;

internal enum Som { Vento, Corte, Corda, Magia, Acerto, Pedra, Defesa, Alerta, Nivel, Furia, Abalo, Cura, Barreira, Dobra, Adaga }

// Efeitos curtos sintetizados uma vez. Quatro vozes com teto de amplitude por voz.
internal sealed class SonsCombate
{
    private readonly AudioStreamPlayer[] canais=new AudioStreamPlayer[4];
    private readonly AudioStreamWav[] banco=new AudioStreamWav[Enum.GetValues<Som>().Length];
    private int proximo;
    internal SonsCombate(Node pai)
    {
        foreach(var som in Enum.GetValues<Som>())banco[(int)som]=Gerar(som);
        for(int i=0;i<canais.Length;i++)
        {
            canais[i]=new AudioStreamPlayer{VolumeDb=-14};
            pai.AddChild(canais[i]);
        }
    }

    internal void Tocar(Som som,float peso)
    {
        var canal=canais[proximo++%canais.Length];
        canal.Stream=banco[(int)som];
        canal.PitchScale=1.15f-.32f*peso;
        canal.Play();
    }
    internal void Silenciar(){foreach(var c in canais)c.Stop();}

    private static AudioStreamWav Gerar(Som som)
    {
        var (hz,fim,ruido,ms)=som switch {
            Som.Vento=>(0,0,1f,160),Som.Corte=>(1350,190,.96f,148),
            Som.Corda=>(610,170,.28f,135),Som.Magia=>(980,310,.12f,245),
            Som.Acerto=>(160,48,.41f,126),Som.Pedra=>(410,110,.83f,86),
            Som.Furia=>(95,185,.24f,490),Som.Abalo=>(122,32,.32f,380),
            Som.Cura=>(520,1050,.02f,520),Som.Barreira=>(850,660,.04f,550),
            Som.Dobra=>(1640,180,.15f,200),Som.Adaga=>(880,380,.73f,82),
            Som.Nivel=>(490,1540,.015f,420),
            Som.Defesa=>(1320,1240,.16f,280),_=>(112,242,.26f,340)};
        const int taxa=24000;
        var bytes=new byte[2*ms*taxa/1000];
        var rng=new System.Random(29+(int)som);
        float fase=0,sopro=0,grave=0,vento=0;
        for(int i=0;i<bytes.Length/2;i++)
        {
            float t=2f*i/bytes.Length;
            fase+=Mathf.Tau*Mathf.Lerp(hz,fim,t)/taxa;
            sopro=Mathf.Lerp(sopro,2*rng.NextSingle()-1,som==Som.Corte?.2f:.77f);
            float tom=.68f*Mathf.Sin(fase)+.32f*Mathf.Sin(fase*2.43f);
            float env=Math.Min(1,i/65f)*(1-t)*(1-t);
            if(som is Som.Abalo or Som.Furia)
            {
                grave+=.036f*(sopro-grave);
                sopro=grave*2;
                tom*=.8f+.2f*Mathf.Sin(54*t);
            }
            if(som==Som.Corte)env*=Math.Min(1,4*t);
            if(som==Som.Vento)
            {
                // Ruído filtrado com ataque arredondado e cauda mais grave.
                float arco=Mathf.Sin(Mathf.Pi*Mathf.Sqrt(t));
                grave+=.045f*(sopro-grave);
                vento+=(.08f+.28f*arco)*(sopro-grave-vento);
                sopro=vento;
                env=.78f*arco*arco;
            }
            short v=(short)(30000*env*Mathf.Lerp(tom,sopro,ruido));
            bytes[2*i]=(byte)v;
            bytes[2*i+1]=(byte)(v>>8);
        }
        return new AudioStreamWav{Format=AudioStreamWav.FormatEnum.Format16Bits,MixRate=taxa,Data=bytes};
    }
}
