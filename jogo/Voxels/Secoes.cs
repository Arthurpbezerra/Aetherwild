using System.Collections.Generic;
using System.Numerics;

namespace Cubetuzas.Voxels;

public readonly record struct Secao(int X, int Y, int Z);

public sealed class Secoes
{
    private const int N = Escalas.Secao;
    private readonly Dictionary<Secao,Grade> dados = new();
    private readonly HashSet<Secao> pendentes = new();
    internal int Quantidade => dados.Count;
    internal void Instalar(Secao s, Grade g) => dados.Add(s,g);
    internal void Remover(Secao s) => dados.Remove(s);
    internal bool Residente(int x,int y) => dados.ContainsKey(Dono(x,y,0));
    internal string Hash()
    {
        using var hash=System.Security.Cryptography.IncrementalHash.CreateHash(System.Security.Cryptography.HashAlgorithmName.SHA256);
        var chaves=new List<Secao>(dados.Keys);
        chaves.Sort((a,b)=>(a.X,a.Y,a.Z).CompareTo((b.X,b.Y,b.Z)));
        foreach (var s in chaves)
        {
            hash.AppendData(new byte[]{checked((byte)s.X),checked((byte)s.Y),checked((byte)s.Z)});
            hash.AppendData(dados[s].Dados);
        }
        return System.Convert.ToHexString(hash.GetHashAndReset());
    }

    // Divisão pelo piso também para a margem em coordenadas negativas.
    private static int Local(int x) => (x % N + N) % N;
    private static int Indice(int x) => x / N - (x % N < 0 ? 1 : 0);
    private static Secao Dono(int x,int y,int z) => new(Indice(x),Indice(y),Indice(z));

    public byte Ler(int x,int y,int z) =>
        dados.TryGetValue(Dono(x,y,z), out var g) ? g[Local(x),Local(y),Local(z)] : (byte)0;

    public void Adicionar(Secao s, byte material) => Adicionar(s, g => g.Fill(material));

    internal void Adicionar(Secao s, System.Action<Grade> preencher)
    {
        var g = new Grade(N,N,N,(x,y,z) => Ler(s.X*N+x,s.Y*N+y,s.Z*N+z));
        preencher(g);
        dados.Add(s,g);
        Invalidar(s.X*N,s.Y*N,s.Z*N,N);
    }

    public void Editar(int x,int y,int z,byte material)
    {
        var chave=Dono(x,y,z);
        if (!dados.TryGetValue(chave,out var g))
        {
            // Uma copa pode ocupar uma seção vazia acima de uma coluna residente.
            if (material==0) return;
            if ((uint)z>=Escalas.Altura || !Residente(x,y))
                throw new System.ArgumentOutOfRangeException(nameof(chave));
            Adicionar(chave,0);
            g=dados[chave];
        }
        if (g[Local(x),Local(y),Local(z)] == material) return;
        g[Local(x),Local(y),Local(z)] = material;
        Invalidar(x,y,z,1);
    }

    // Dilata o volume alterado em uma célula nos três eixos, incluindo diagonais de AO.
    private void Invalidar(int x,int y,int z,int lado)
    {
        var min = Dono(x-1,y-1,z-1);
        var max = Dono(x+lado,y+lado,z+lado);
        for (int k=min.Z; k<=max.Z; k++)
        for (int j=min.Y; j<=max.Y; j++)
        for (int i=min.X; i<=max.X; i++)
        {
            var s = new Secao(i,j,k);
            if (dados.ContainsKey(s)) pendentes.Add(s);
        }
    }

    public Dictionary<Secao,Malha> Atualizar(Vector3[] paleta,bool paralelo=false)
    {
        var resultado = new Dictionary<Secao,Malha>();
        // Instância já gerada e estável. Somente dados numéricos nas tarefas.
        if(paralelo && pendentes.Count>1)
        {
            var chaves=new Secao[pendentes.Count];
            pendentes.CopyTo(chaves);
            var malhas=new Malha[chaves.Length];
            System.Threading.Tasks.Parallel.For(0,chaves.Length,
                new System.Threading.Tasks.ParallelOptions{MaxDegreeOfParallelism=4},
                i=>malhas[i]=Mesher.Build(dados[chaves[i]],paleta));
            for(int i=0;i<chaves.Length;i++)resultado.Add(chaves[i],malhas[i]);
        }
        else foreach (var s in pendentes) resultado.Add(s,Mesher.Build(dados[s],paleta));
        pendentes.Clear();
        return resultado;
    }
}
