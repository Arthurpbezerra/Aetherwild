using System;

namespace Cubetuzas.WorldGen;

public enum Zona : byte { Interior, Costa, Oceano, Depressao }

public sealed class Litoral
{
    private readonly Zona[] zonas;
    public int Lado { get; }
    public ReadOnlySpan<Zona> Dados=>zonas;
    public Zona this[int x,int y] => (uint)x<Lado && (uint)y<Lado
        ? zonas[y*Lado+x] : throw new ArgumentOutOfRangeException();

    public Litoral(Continentes mapa) : this(mapa.Dados,Continentes.Lado) {}

    internal Litoral(ReadOnlySpan<CelulaContinental> dados,int lado)
    {
        if(lado<1 || (long)lado*lado!=dados.Length) throw new ArgumentException("Grade inválida");
        Lado=lado;
        zonas=new Zona[dados.Length];
        var fila=new int[dados.Length];
        int fim=0;
        for(int i=0;i<dados.Length;i++)
        {
            float z=dados[i].Altitude;
            if(!float.IsFinite(z)) throw new ArgumentException("Altitude inválida");
            if(z>=Escalas.Mar) continue;
            int x=i%lado, y=i/lado;
            if(x==0 || x==lado-1 || y==0 || y==lado-1)
            {
                zonas[i]=Zona.Oceano;
                fila[fim++]=i;
            }
            else zonas[i]=Zona.Depressao;
        }

        // Marcar ao enfileirar garante uma visita por célula. Só atravessar lados.
        void Visitar(int i)
        {
            if(zonas[i]==Zona.Depressao)
            {
                zonas[i]=Zona.Oceano;
                fila[fim++]=i;
            }
            else if(zonas[i]==Zona.Interior) zonas[i]=Zona.Costa;
        }
        for(int inicio=0;inicio<fim;inicio++)
        {
            int i=fila[inicio];
            if(i%lado>0) Visitar(i-1);
            if(i%lado<lado-1) Visitar(i+1);
            if(i>=lado) Visitar(i-lado);
            if(i<zonas.Length-lado) Visitar(i+lado);
        }
    }
}
