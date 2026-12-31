using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using Cubetuzas.WorldGen;

namespace Cubetuzas.Exploracao;

internal record PinMapa(Guid Id,int X,int Y,string Nome);
internal record EstadoMapa(byte[] Visitado,int[] Descobertas,PinMapa[] Pins);

internal sealed class Cartografia
{
    private const int N=Escalas.Mapa,B=Escalas.BlocosPorCelula;
    private readonly byte[] visitado=new byte[N*N/8];
    private readonly HashSet<int> descobertas=[];
    private readonly List<PinMapa> pins=[];
    private int ultima=-1;
    internal IReadOnlyList<PinMapa> Pins=>pins;
    internal bool Descoberta(int id)=>descobertas.Contains(id);
    internal bool Visivel(int x,int y)
    {
        int i=y*N+x;
        return (uint)x<N && (uint)y<N && (visitado[i/8]&(1<<(i%8)))!=0;
    }
    internal Entrada? Visitar(Vector3 p,List<Entrada> entradas)
    {
        int x=(int)p.X/B,y=(int)p.Y/B;
        if(ultima!=y*N+x)
        {
            ultima=y*N+x;
            for(int a=Math.Max(0,x-6);a<=Math.Min(N-1,x+6);a++)
            for(int b=Math.Max(0,y-6);b<=Math.Min(N-1,y+6);b++)
            {
                if((a-x)*(a-x)+(b-y)*(b-y)>36)continue;
                int i=b*N+a;
                visitado[i/8]|=(byte)(1<<(i%8));
            }
        }
        foreach(var r in entradas)
            if(Vector3.DistanceSquared(p,r.Frente)<=16*16 && descobertas.Add(r.Id))return r;
        return null;
    }
    internal bool Marcar(PinMapa pin)
    {
        int i=pins.FindIndex(p=>p.Id==pin.Id);
        if(i>=0)pins[i]=pin;
        else if(pins.Count<128)pins.Add(pin);
        else return false;
        return true;
    }
    internal void Apagar(Guid id)=>pins.RemoveAll(p=>p.Id==id);
    internal EstadoMapa Capturar()=>new([..visitado],descobertas.Order().ToArray(),[..pins]);
    internal static void Validar(EstadoMapa e)
    {
        if(e.Visitado?.Length!=N*N/8 || e.Descobertas==null || e.Descobertas.Any(i=>(uint)i>=16) ||
            e.Descobertas.Distinct().Count()!=e.Descobertas.Length || e.Pins==null || e.Pins.Length>128 ||
            e.Pins.Any(p=>p==null || p.Id==Guid.Empty || (uint)p.X>=N*B || (uint)p.Y>=N*B ||
                string.IsNullOrWhiteSpace(p.Nome) || p.Nome.Length>32 || p.Nome.Any(char.IsControl)) ||
            e.Pins.Select(p=>p.Id).Distinct().Count()!=e.Pins.Length)throw new InvalidDataException("Mapa inválido.");
    }
    internal void Restaurar(EstadoMapa? e)
    {
        if(e==null)return;
        e.Visitado.CopyTo(visitado,0);
        descobertas.UnionWith(e.Descobertas);
        pins.AddRange(e.Pins);
    }
}
