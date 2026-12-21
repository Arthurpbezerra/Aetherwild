using System;
using System.Collections.Generic;

namespace Cubetuzas.WorldGen;

// Índices lineares com X variando primeiro. A saída é a soleira seca adjacente.
public readonly record struct Bacia(float Nivel,int Area,int MargemInterna,int Saida);

public sealed class Lagos
{
    private readonly int[] ids;
    private readonly Bacia[] bacias;
    public ReadOnlySpan<int> Ids=>ids;
    public ReadOnlySpan<Bacia> Bacias=>bacias;
    public float? Superficie(int i)=>ids[i]<0 ? null : bacias[ids[i]].Nivel;

    public Lagos(Continentes mapa,Litoral litoral) : this(mapa.Dados,litoral) {}

    internal Lagos(ReadOnlySpan<CelulaContinental> dados,Litoral litoral)
    {
        int n=litoral.Lado;
        if(dados.Length!=litoral.Dados.Length) throw new ArgumentException("Grades incompatíveis");
        ids=new int[dados.Length];
        Array.Fill(ids,-1);
        var lista=new List<Bacia>();
        var vistos=new bool[dados.Length];
        var frente=new PriorityQueue<int,(float nivel,int indice)>();
        var fila=new int[dados.Length];
        Span<int> vizinhos=stackalloc int[4];

        // O oceano e o perímetro seco são as saídas naturais do recorte.
        for(int i=0;i<dados.Length;i++)
        {
            bool mar=litoral.Dados[i]==Zona.Oceano;
            if(!mar && i>=n && i<dados.Length-n && i%n!=0 && i%n!=n-1) continue;
            vistos[i]=true;
            frente.Enqueue(i,(mar?Escalas.Mar:dados[i].Altitude,i));
        }

        // A primeira passagem para terreno mais baixo fixa o menor nível de escape.
        while(frente.TryDequeue(out int soleira,out var prioridade))
        {
            float nivel=prioridade.nivel;
            int fim=1;
            fila[0]=soleira;
            for(int k=0;k<fim;k++)
            {
                int i=fila[k], count=0;
                if(i%n>0) vizinhos[count++]=i-1;
                if(i%n<n-1) vizinhos[count++]=i+1;
                if(i>=n) vizinhos[count++]=i-n;
                if(i<dados.Length-n) vizinhos[count++]=i+n;
                for(int v=0;v<count;v++)
                {
                    int j=vizinhos[v];
                    if(vistos[j]) continue;
                    float z=dados[j].Altitude;
                    if(z<nivel)
                    {
                        // Cada braço separado da mesma soleira precisa de seu próprio ID.
                        if(k==0 && fim>1) continue;
                        ids[j]=lista.Count;
                        fila[fim++]=j;
                    }
                    else frente.Enqueue(j,(z,j));
                    vistos[j]=true;
                }
            }
            if(fim>1)
            {
                lista.Add(new(nivel,fim-1,fila[1],soleira));
                frente.Enqueue(soleira,prioridade);
            }
        }
        bacias=lista.ToArray();
    }
}
