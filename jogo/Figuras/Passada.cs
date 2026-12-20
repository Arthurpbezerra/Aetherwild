using System;
using System.Numerics;

namespace Cubetuzas.Figuras;

// Deslocamento em voxels de figura. Y é a elevação e Z aponta para a frente do modelo.
public sealed class Passada
{
    public const float Ciclo=24;
    public float Fase { get; private set; }
    public float Peso { get; private set; }
    public float Tempo { get; private set; }

    private Vector3 gesto;
    private float voo, impacto;

    // O degrau mantém o contato com o piso. Só o tempo no ar arma o pouso.
    private void Salto(float dz,bool chao,float dt)
    {
        if(chao && voo>0) impacto=Math.Min(1,voo/.22f);
        voo=chao?0:voo+dt;
        impacto=Math.Max(0,impacto-dt*5);
        Vector3 alvo;
        if(chao) alvo=new Vector3(.25f,-.76f,.68f)*impacto;
        else if(dz<=0) alvo=new Vector3(1.12f,.5f,-.52f);
        else if(voo<.09f) alvo=new Vector3(.32f,-.54f,-1.12f);
        else alvo=new Vector3(.75f,.4f,1.28f);
        gesto=Vector3.Lerp(gesto,alvo,1-MathF.Exp(-dt*18));
    }

    public Vector3 Mao(bool esquerda)
    {
        float lado=esquerda?1:-1;
        float passo=lado*MathF.Cos(Fase*MathF.Tau)*Peso;
        float respirar=MathF.Sin(Tempo*MathF.Tau/3)*(1-Peso);
        float arco=passo*passo;
        var delta=gesto+new Vector3(.24f*arco,.43f*arco+.08f*respirar,
            2.55f*passo+.12f*respirar);
        delta.X*=lado;
        return delta;
    }

    public void Avancar(float distancia,bool noChao,float dt,float dz=0)
    {
        Salto(dz,noChao,dt);
        Tempo=(Tempo+dt)%3;
        bool andando=noChao && distancia>.00001f;
        Peso=Math.Clamp(Peso+(andando ? 1 : -1)*dt/.18f,0,1);
        if(andando) Fase=(Fase+distancia/(float)Escalas.VoxelFigura/Ciclo)%1;
        if(Peso==0) Fase=0;
    }

    public Vector3 Pe(bool esquerdo)
    {
        float t=(Fase+(esquerdo ? .5f:0))%1;
        // O pé apoiado compensa exatamente o avanço da raiz em piso plano.
        if(t<.5f) return new Vector3(0,0,Ciclo*(.25f-t)*Peso);
        float u=t*2-1;
        float curva=u*u*(3-2*u);
        float arco=MathF.Sin(MathF.PI*u);
        return new Vector3(0,1.55f*arco*arco,Ciclo*(-.25f-.5f*u+curva))*Peso;
    }
}
