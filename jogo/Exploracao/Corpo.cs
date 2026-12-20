using System;
using System.Numerics;
using Cubetuzas.Voxels;

namespace Cubetuzas.Exploracao;

// Posição dos pés na simulação, com Z vertical. Caixa alinhada aos voxels.
public sealed class Corpo
{
    public const float Altura = (float)(Escalas.AlturaFigura * Escalas.VoxelFigura);
    private const float Raio = .34f;
    private readonly Secoes mundo;
    public Vector3 Posicao { get; private set; }
    public float Vertical { get; private set; }
    public bool NoChao { get; private set; }

    public Corpo(Secoes dados, Vector3 inicio)
    {
        mundo = dados;
        if (Ocupado(inicio)) throw new ArgumentException("Início dentro de bloco");
        Posicao = inicio;
        NoChao = Ocupado(inicio - Vector3.UnitZ*.001f);
    }

    private bool Ocupado(Vector3 p)
    {
        for (int y=(int)MathF.Floor(p.Y-Raio); y < p.Y+Raio; y++)
        for (int x=(int)MathF.Floor(p.X-Raio); x < p.X+Raio; x++)
        {
            if (!mundo.Residente(x,y)) return true;
            for (int z=(int)MathF.Floor(p.Z); z < p.Z+Altura; z++)
                if (Liquido.Solido(mundo.Ler(x,y,z))) return true;
        }
        return false;
    }

    private void Andar(Vector3 delta)
    {
        var alvo=Posicao+delta;
        if (!Ocupado(alvo)) Posicao=alvo;
        else if (NoChao && !Ocupado(Posicao+Vector3.UnitZ) && !Ocupado(alvo+Vector3.UnitZ))
            Posicao=alvo+Vector3.UnitZ;
    }

    public void Avancar(Vector2 direcao, bool pular, float dt)
    {
        if (direcao.LengthSquared()>1) direcao=Vector2.Normalize(direcao);
        if (pular && NoChao) { Vertical=10; NoChao=false; }

        // No máximo 0,25 bloco por subpasso mesmo em queda à velocidade terminal.
        int passos=Math.Max(1,(int)MathF.Ceiling(dt*32/.25f));
        float t=dt/passos;
        for (int i=0;i<passos;i++)
        {
            Andar(Vector3.UnitX*(direcao.X*6*t));
            Andar(Vector3.UnitY*(direcao.Y*6*t));
            Vertical=Math.Max(-32,Vertical-22*t);
            var alvo=Posicao+Vector3.UnitZ*(Vertical*t);
            NoChao=false;
            if (Ocupado(alvo))
            {
                NoChao=Vertical<0;
                alvo.Z=NoChao ? MathF.Floor(Posicao.Z) : MathF.Ceiling(Posicao.Z+Altura)-Altura;
                Vertical=0;
            }
            Posicao=alvo;
        }
    }
}
