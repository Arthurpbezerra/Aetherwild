using Cubetuzas.Voxels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace Cubetuzas.Figuras;

public enum Osso { Cabeca, Peito, Calca, MaoE, MaoD, PeE, PeD, OmbroE, OmbroD }
public record ParteFigura(Osso Osso,Grade Volume,Vector3 Origem,Vector3 Pivo);

public sealed class Figura
{
    private readonly Dictionary<string,Peca> pecas;
    private static readonly int[] Camadas = [0,1,2,3,5,6,7,8,10,11,12,13,15,16];

    public Figura(Func<string,string> ler)
    {
        string[] nomes=["cranio","olhos","cabelo","crista","barba","peito","tunica","calca","ombro","mao","pe"];
        pecas=nomes.ToDictionary(n=>n,n=>Peca.Ler(ler(n)));
    }

    public Vector3[] Paleta(int indice)
    {
        uint[] traje=indice switch
        {
            0=>[0x157a81,0x41c7bb,0x613c49,0xf1ae4a,0x38415f,0xffd877],
            1=>[0x35548a,0x6bace1,0x512f45,0xd68b56,0x362943,0xffca65],
            2=>[0xa73550,0xf57856,0x332550,0xf2b655,0x473575,0xffdc8e],
            _=>throw new ArgumentOutOfRangeException(nameof(indice))
        };
        return [..Cabeca.Paleta(indice,indice,pecas["cranio"].Cor),..traje.Select(Cabeca.Rgb)];
    }

    private Grade Volume(string nome,bool espelho=false)
    {
        var p=pecas[nome];
        var grade=new Grade(p.Largura,p.Fundo,p.Altura);
        if(nome=="peito") return Cabeca.UnirPecas(grade,p,pecas["tunica"]);
        Cabeca.UnirPecas(grade,p);
        if(espelho)
            for(int z=0;z<p.Altura;z++)
            for(int y=0;y<p.Fundo;y++)
            for(int x=0;x<p.Largura/2;x++)
                (grade[x,y,z],grade[p.Largura-1-x,y,z])=(grade[p.Largura-1-x,y,z],grade[x,y,z]);
        return grade;
    }

    public ParteFigura[] Montar(bool crista,bool barba)
    {
        var partes=new List<Peca>{pecas["cranio"],pecas["olhos"],pecas[crista?"crista":"cabelo"]};
        if(barba) partes.Add(pecas["barba"]);
        var original=Cabeca.Montar(partes.ToArray());
        var rosto=new Grade(original.Width,original.Depth,Camadas.Length);
        for(int z=0;z<Camadas.Length;z++)
        for(int y=0;y<rosto.Depth;y++)
        for(int x=0;x<rosto.Width;x++) rosto[x,y,z]=original[x,y,Camadas[z]];

        // Origens e pivôs em voxels globais da figura, com o chão em Z=0.
        return [
            new(Osso.Cabeca,rosto,new(0,0,11),new(9,9,11)),
            new(Osso.Peito,Volume("peito"),new(4,6,6),new(9,9,6)),
            new(Osso.Calca,Volume("calca"),new(4,6,2),new(9,9,6)),
            new(Osso.MaoD,Volume("mao"),new(0,6,4),new(2,8,7)),
            new(Osso.MaoE,Volume("mao",true),new(14,6,4),new(16,8,7)),
            new(Osso.PeD,Volume("pe"),new(3,5,0),new(6,9,2)),
            new(Osso.PeE,Volume("pe",true),new(10,5,0),new(12,9,2)),
            new(Osso.OmbroD,Volume("ombro"),new(0,6,7),new(4,9,10)),
            new(Osso.OmbroE,Volume("ombro",true),new(14,6,7),new(14,9,10))
        ];
    }
}
