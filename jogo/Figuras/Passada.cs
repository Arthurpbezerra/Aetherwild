using System;
using System.Numerics;

namespace Cubetuzas.Figuras;

internal enum VariantePassada { Atual, Moderada, Longa, Agil }

// Deslocamento em voxels de figura. Y é a elevação e Z aponta para a frente do modelo.
public sealed class Passada
{
    public const float Ciclo=16, CicloCorrida=22.8f;
    private const float CicloAntigo=22;
    public float Corrida { get; private set; }
    internal float Proporcao {get;init;}=1;
    internal bool Original {get;set;}
    internal bool Agil=>Variante==VariantePassada.Agil;
    internal float VelocidadeCorrida=>Agil?Exploracao.Corpo.Corrida:8f;
    internal float Apoio=>.5f-(Agil?.26f:.14f)*Corrida;
    internal VariantePassada Alternativa(bool historico)=>historico
        ?(VariantePassada)(((int)Variante+1)%3)
        :Agil?VariantePassada.Atual:VariantePassada.Agil;
    internal VariantePassada Variante {get;set;}=VariantePassada.Agil;
    internal string Nome=>Variante switch {
        VariantePassada.Agil=>"D · Ágil", VariantePassada.Moderada=>"B · Moderada", VariantePassada.Longa=>"C · Longa", _=>"A · Atual"};
    internal float Extensao(bool correr)=>Variante switch {
        VariantePassada.Moderada=>correr?1.12f:1.10f,
        VariantePassada.Longa=>correr?1.22f:1.18f,
        VariantePassada.Agil when correr=>VelocidadeCorrida/8f,
        _=>1f};
    public float Comprimento
    {
        get
        {
            if(Original)return Ciclo+(CicloAntigo-Ciclo)*Corrida;
            float andar=Ciclo*Extensao(false);
            return Proporcao*(andar+(CicloCorrida*Extensao(true)-andar)*Corrida);
        }
    }
    internal static float Suave(float x)=>x*x*(3-2*x);
    internal static float Rampa(float atual,bool acelerar,float dt)=>
        Math.Clamp(atual+(acelerar?1:-1)*dt/.25f,0,1);
    public float Fase { get; private set; }
    public float Peso { get; private set; }
    public float Tempo { get; private set; }

    private float voo, intensidadePouso, tempoPouso, lider=1;
    internal float Aereo {get;private set;}
    internal float Queda {get;private set;}
    internal float Pouso {get;private set;}
    private float Oscilacao=>MathF.Sin(voo*6)*Queda;
    private float Lado(bool esquerda)=>(esquerda?-1:1)*lider;

    private void Salto(float dz,bool chao,float dt)
    {
        if(!chao)
        {
            // Preservar o pé que ia à frente ao perder o apoio.
            if(voo==0)lider=Pe(false).Z>=Pe(true).Z?1:-1;
            voo+=dt;
            Pouso=intensidadePouso=0;
            Aereo=Suave(Math.Min(1,voo/.14f));
            float descida=dt>0?Math.Clamp(.5f-dz/dt/8,0,1):0;
            Queda+=(descida-Queda)*(1-MathF.Exp(-dt*16));
        }
        else
        {
            if(voo>0)
            {
                intensidadePouso=Math.Min(1,voo/.32f);
                tempoPouso=0;
            }
            voo=0;
            tempoPouso+=dt;
            Pouso=intensidadePouso*MathF.Sin(MathF.PI*Math.Min(1,tempoPouso/.22f));
            Aereo=Math.Max(0,Aereo-dt/.11f);
            if(Aereo==0)Queda=0;
        }
    }

    internal Vector3 PeAereo(bool esquerda)
    {
        float lado=Lado(esquerda);
        float altura=1.75f+lado*.75f-Queda*(1.05f+lado*.35f)+lado*.22f*Oscilacao;
        return new Vector3(esquerda?.28f:-.28f,altura,lado*(2.5f-.95f*Queda+.28f*Oscilacao)-.35f);
    }

    internal float BotaAerea(bool esquerda)=>.16f-.26f*Lado(esquerda)+.1f*Queda;
    internal float BracoAereo(bool esquerda)=>Aereo*(.2f+.48f*Lado(esquerda)+.09f*Oscilacao);

    public Vector3 Mao(bool esquerda)
    {
        float lado=esquerda?1:-1;
        float passo=lado*MathF.Cos(Fase*MathF.Tau)*Peso;
        float respirar=MathF.Sin(Tempo*MathF.Tau/3)*(1-Peso);
        float arco=passo*passo;
        var delta=new Vector3(.24f*arco,(.38f+.44f*Corrida)*arco+.08f*respirar,
            (1.9f+1.35f*Corrida)*passo+.12f*respirar);
        // Braços em oposição às pernas. Na queda, mãos à frente e abaixo dos ombros.
        float oposto=-Lado(esquerda);
        var alvo=new Vector3(.45f+.8f*Queda,1.1f+.8f*oposto+.38f*Oscilacao,
            1.1f+oposto*(2.5f-1.2f*Queda)+Queda);
        delta=Vector3.Lerp(delta,alvo,Aereo);
        delta.X*=lado;
        return delta;
    }

    public void Avancar(float distancia,bool noChao,float dt,float dz=0,float corrida=0)
    {
        Salto(dz,noChao,dt);
        Tempo=(Tempo+dt)%3;
        bool andando=noChao && distancia>.00001f;
        Peso=Math.Clamp(Peso+(andando ? 1 : -1)*dt/.18f,0,1);
        Corrida=Math.Clamp(Corrida+Math.Clamp((andando?corrida:0)-Corrida,-6*dt,6*dt),0,1);
        if(andando) Fase=(Fase+distancia/(float)Escalas.VoxelFigura/Comprimento)%1;
        if(Peso==0) Fase=0;
    }

    // O laboratório amostra a mesma curva usada na exploração.
    internal void Amostrar(float fase,bool corrida)
    {
        Fase=fase-MathF.Floor(fase);
        Peso=1;
        Corrida=corrida?1:0;
    }

    internal float Inclinacao(bool esquerda)
    {
        float t=(Fase+(esquerda?.5f:0))%1;

        // Conservar o giro da bota dentro do apoio mais curto de D.
        if(Agil && Corrida>0)
        {
            float antigo=.5f-.14f*Corrida;
            t=t<Apoio?t*antigo/Apoio:antigo+(t-Apoio)*(1-antigo)/(1-Apoio);
        }
        // Calcanhar, planta, ponta e retorno com o joelho à frente.
        float graus=t switch {
            <.12f=>-13*(1-Suave(t/.12f)),
            <.36f=>0,
            <.50f=>16*Suave((t-.36f)/.14f),
            <.68f=>16+10*Suave((t-.50f)/.18f),
            _=>26-39*Suave((t-.68f)/.32f)
        };
        float corrida=t switch {
            <.09f=>-10*(1-Suave(t/.09f)),
            <.22f=>0,
            <.36f=>18*Suave((t-.22f)/.14f),
            <.52f=>18+13*Suave((t-.36f)/.16f),
            <.91f=>31-41*Suave((t-.52f)/.39f),
            _=>-10
        };
        return (graus+(corrida-graus)*Corrida)*MathF.PI/180;
    }

    public Vector3 Pe(bool esquerdo)
    {
        float t=(Fase+(esquerdo ? .5f:0))%1;
        // O pé apoiado compensa exatamente o avanço da raiz em piso plano.
        float apoio=Apoio;
        if(t<apoio) return new Vector3(0,0,Comprimento*(apoio*.5f-t)*Peso);
        float u=(t-apoio)/(1-apoio);
        float curva=u*u*(3-2*u);
        // Antecipar a recuperação, sem mudar valor ou derivada nas duas
        // extremidades. A raiz percorre mais distância durante a suspensão.
        if(Agil)curva+=4f*Corrida*u*u*(1-u)*(1-u)*(1-2*u);
        float arco=MathF.Sin(MathF.PI*u);
        float altura=Original?1.45f+.9f*Corrida:(1.45f+1.38f*Corrida)*Proporcao;
        return new Vector3(0,altura*arco*arco,Comprimento*(apoio*.5f-t+curva))*Peso;
    }
}
