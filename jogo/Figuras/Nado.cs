using Godot;

// Pose em voxels do Modelo D. +Y aponta para a cabeça e +Z para a frente.
internal sealed class Nado
{
    internal float Peso { get; private set; }
    internal float Ritmo { get; private set; }
    internal float Fase { get; private set; }
    internal float Angulo { get; private set; }
    internal float Rolagem=>Peso*Ritmo*.13f*Mathf.Cos(Fase);

    internal void Avancar(bool ativo,float velocidade,float vertical,float dt)
    {
        Peso=Mathf.MoveToward(Peso,ativo?1:0,dt*4);
        float esforco=ativo?Mathf.Clamp(Mathf.Max(velocidade,Mathf.Abs(vertical))/3,0,1):0;
        Ritmo=Mathf.MoveToward(Ritmo,esforco,dt*4);
        float inclinacao=ativo?12+54*Ritmo-Mathf.Clamp(vertical*10,-38,38):0;
        Angulo=Mathf.MoveToward(Angulo,Mathf.DegToRad(inclinacao),dt*6);
        if(Peso==0) { Fase=Angulo=0; return; }
        float ciclos=.48f+.45f*Ritmo+.13f*velocidade;
        Fase=(Fase+dt*Mathf.Tau*ciclos)%Mathf.Tau;
    }

    internal Vector3 Pe(bool esquerdo)
    {
        float batida=Mathf.Sin(2*Fase+.6f)*(esquerdo?1:-1);
        return new Vector3(0,.35f+.3f*batida,batida*(.75f+1.6f*Ritmo));
    }

    internal Vector3 Mao(bool esquerda)
    {
        float lado=esquerda?1:-1;
        float alcance=lado*Mathf.Cos(Fase), arco=lado*Mathf.Sin(Fase);
        // Recuperação lateral por fora dos ombros, seguida de tração sob o peito.
        return new Vector3(lado*(1.5f+1.4f*Ritmo*(1-arco*arco)),
            2+3*Ritmo+(1+4*Ritmo)*alcance, (.9f+3.2f*Ritmo)*arco);
    }
}
