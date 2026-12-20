using System;
using System.Linq;
using System.Numerics;
using System.IO;
using Cubetuzas.Voxels;

namespace Cubetuzas.Figuras;

public sealed record Peca(int X,int Y,int Z,int Largura,int Fundo,int Altura,string Dados,uint Cor)
{
    public static Peca Ler(string texto)
    {
        using var reader=new StringReader(texto);
        var campos=(reader.ReadLine()??"").Split(' ',StringSplitOptions.RemoveEmptyEntries);
        if (campos.Length is not (6 or 7)) throw new InvalidDataException("Cabeçalho inválido");
        var v=campos.Take(6).Select(int.Parse).ToArray();
        uint cor=campos.Length==7 ? Convert.ToUInt32(campos[6],16) : 0;
        var linhas=reader.ReadToEnd().Split(new[]{'\n','\r'},StringSplitOptions.RemoveEmptyEntries);
        if (v.Take(3).Any(n=>n<=0) || linhas.Length!=checked(v[1]*v[2]) || linhas.Any(l=>l.Length!=v[0]))
            throw new InvalidDataException("Dimensões inconsistentes");
        var dados=string.Concat(linhas);
        if (dados.Any(c=>c!='o' && !Cabeca.Materiais.Contains(c)) || (dados.Contains('c') && campos.Length!=7))
            throw new InvalidDataException("Material inválido");
        return new(v[3],v[4],v[5],v[0],v[1],v[2],dados,cor);
    }
}

public static class Cabeca
{
    public const string Materiais=".SLDWeEhgcHa!tTbBpQ";
    public static char Unir(char baseAtual,char nova) =>
        baseAtual=='!' || nova=='.' ? baseAtual : nova=='o' ? '.' : nova;

    public static Grade Montar(params Peca[] pecas) => UnirPecas(new Grade(18),pecas);

    internal static Grade UnirPecas(Grade grade,params Peca[] pecas)
    {
        foreach (var p in pecas)
        {
            int i=0;
            for (int z=p.Z;z<p.Z+p.Altura;z++)
            for (int y=p.Y;y<p.Y+p.Fundo;y++)
            for (int x=p.X;x<p.X+p.Largura;x++)
            {
                char atual=Materiais[grade[x,y,z]];
                grade[x,y,z]=(byte)Materiais.IndexOf(Unir(atual,p.Dados[i++]));
            }
        }
        return grade;
    }

    internal static Vector3 Rgb(uint c) => new Vector3(c>>16,(c>>8)&255,c&255)/255f;
    internal static Vector3 Tingir(Vector3 original,Vector3 cabelo) =>
        original.X==original.Y && original.Y==original.Z ? cabelo*(original.X*255f/178f) : original;

    public static Vector3[] Paleta(int pele,int cabelo,uint fixa)
    {
        var s=Rgb(pele switch {0=>0xffb57du,1=>0xbf724du,_=>0x884938u});
        var h=Rgb(cabelo switch {0=>0x603047u,1=>0xe67636u,_=>0x293456u});
        return [Vector3.Zero,s,Vector3.Lerp(s,Vector3.One,.20f),s*new Vector3(.79f,.63f,.66f),
            Vector3.One,Rgb(0x28c6ba),Rgb(0x17334b),h,Tingir(Rgb(0xb2b2b2),h),Rgb(fixa),
            Vector3.Lerp(h,Vector3.One,.18f),h*.72f,s];
    }
}
