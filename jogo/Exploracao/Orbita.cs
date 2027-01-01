using System;
using System.Numerics;
using Cubetuzas.Voxels;

namespace Cubetuzas.Exploracao;

internal sealed class Orbita
{
    internal const float Minimo=2.4f,Maximo=9f;
    internal float Zoom { get; private set; }=4.6f;
    internal float Distancia { get; private set; }=4.6f;
    internal float Altura { get; private set; }
    private float guia;

    internal void Reiniciar(float z)
    {
        guia=Altura=z;
        Distancia=Zoom;
    }

    internal void Aproximar(float passos)=>Zoom=Math.Clamp(Zoom-.5f*passos,Minimo,Maximo);

    internal void Acompanhar(float z,float dt)
    {
        // Dois filtros em série evitam um salto de velocidade na troca de degrau.
        float a=1-MathF.Exp(-22*dt);
        guia+=(z-guia)*a;
        Altura=Math.Clamp(Altura+(guia-Altura)*a,z-1.02f,z+1.02f);
    }

    // Coordenadas da simulação. Expandir cada voxel protege o plano próximo
    // mesmo quando o centro da câmera passa ao lado de uma quina.
    internal float Resolver(Secoes mundo,Vector3 alvo,Vector3 eixo,float dt,float extra=0)
    {
        const float raio=.16f;
        float limite=Maximo;
        var fim=alvo+eixo*limite;
        var min=Vector3.Min(alvo,fim)-new Vector3(raio);
        var max=Vector3.Max(alvo,fim)+new Vector3(raio);
        for(int z=(int)MathF.Floor(min.Z);z<=max.Z;z++)
        for(int y=(int)MathF.Floor(min.Y);y<=max.Y;y++)
        for(int x=(int)MathF.Floor(min.X);x<=max.X;x++)
        {
            float entrada=0,saida=limite;
            if(!Cortar(alvo.X,eixo.X,x,ref entrada,ref saida) ||
               !Cortar(alvo.Y,eixo.Y,y,ref entrada,ref saida) ||
               !Cortar(alvo.Z,eixo.Z,z,ref entrada,ref saida)) continue;
            if(Liquido.Bloqueia(mundo.Ler(x,y,z))) limite=entrada;
        }
        // Restringir imediatamente só ao encontrar um sólido. A roda e o
        // afastamento após uma colisão convergem sem alterar a direção.
        Distancia=Math.Min(limite,Distancia+(Math.Min(Maximo,Zoom+extra)-Distancia)*(1-MathF.Exp(-10*dt)));
        return Distancia;

        static bool Cortar(float p,float d,int bloco,ref float entrada,ref float saida)
        {
            float a=bloco-raio-p,b=bloco+1+raio-p;
            if(MathF.Abs(d)<.000001f) return a<=0 && b>=0;
            a/=d; b/=d;
            entrada=Math.Max(entrada,Math.Min(a,b));
            saida=Math.Min(saida,Math.Max(a,b));
            return entrada<=saida;
        }
    }
}
