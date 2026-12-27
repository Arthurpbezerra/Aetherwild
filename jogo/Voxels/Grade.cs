using System;
using System.Collections.Generic;
using System.Numerics;

namespace Cubetuzas.Voxels;

// Um byte por célula. O índice zero é ar, inclusive fora do volume isolado.
public sealed class Grade
{
    private readonly byte[] cells;
    internal ReadOnlySpan<byte> Dados => cells;
    private readonly Func<int,int,int,byte>? outside;
    public int Width { get; }
    public int Depth { get; }
    public int Height { get; }
    public Grade(int size) : this(size,size,size) {}
    public Grade(int width, int depth, int height, Func<int,int,int,byte>? outside = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(depth);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        (Width,Depth,Height) = (width,depth,height);
        this.outside = outside;
        cells = new byte[checked(width * depth * height)];
    }

    private bool Contains(int x, int y, int z) =>
        (uint)x < Width && (uint)y < Depth && (uint)z < Height;

    public byte this[int x, int y, int z]
    {
        get => Contains(x,y,z) ? cells[x + Width * (y + Depth * z)] : outside?.Invoke(x,y,z) ?? 0;
        set
        {
            if (!Contains(x,y,z)) throw new IndexOutOfRangeException();
            cells[x + Width * (y + Depth * z)] = value;
        }
    }

    public void Fill(byte material) => Array.Fill(cells, material);
}

public readonly record struct Vertex(Vector3 Position, Vector3 Normal, Vector3 Color);
public sealed class Malha
{
    public readonly List<Vertex> Vertices = new();
    public readonly List<int> Indices = new();
    public int Faces => Indices.Count / 6;
}

public static class Liquido
{
    public const byte Id=77;
    // Tufos e arbustos baixos não bloqueiam a caminhada ou a câmera.
    public static bool Bloqueia(byte id)=>Solido(id) && id is not (71 or 72 or 73);
    public static bool Solido(byte id)=>id!=0 && id!=Id;
}

public static class Mesher
{
    private static readonly Vector3[] Axes = [Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ];
    private static readonly float[] Light = [1f, .81f, .62f, .43f];

    // No terreno o sol já escurece os planos ocultos. Conservar a gradação nas quinas.
    private static readonly float[] LuzTerreno = [1f,.86f,.71f,.57f];

    public static Malha Build(Grade grid, Vector3[] palette, Malha? agua=null)
        => BuildRegion(grid,palette,(0,0,0),(grid.Width,grid.Depth,grid.Height),agua);

    // Restringe apenas a varredura. Vizinhança, AO e coordenadas permanecem na grade original.
    internal static Malha BuildRegion(Grade grid,Vector3[] palette,(int x,int y,int z) inicio,
        (int x,int y,int z) fim,Malha? agua=null)
    {
        var mesh = new Malha();
        for (int z = inicio.z; z < fim.z; z++)
        for (int y = inicio.y; y < fim.y; y++)
        for (int x = inicio.x; x < fim.x; x++)
        {
            byte id = grid[x,y,z];
            if (id == 0) continue;
            var p = new Vector3(x,y,z);
            for (int axis = 0; axis < 3; axis++)
            for (int sign = -1; sign <= 1; sign += 2)
            {
                var n = Axes[axis] * sign;
                var q=p+n;
                byte vizinho=grid[(int)q.X,(int)q.Y,(int)q.Z];
                bool liquido=agua!=null && id==Liquido.Id;
                if (vizinho!=0 && (agua==null || liquido || vizinho!=Liquido.Id)) continue;
                Face(liquido ? agua! : mesh, grid, p, n, Axes[(axis+1)%3], Axes[(axis+2)%3] * sign, palette[id],agua!=null);
            }
        }
        return mesh;
    }

    private static bool Full(Grade g, Vector3 p,bool separar)
    {
        byte id=g[(int)p.X,(int)p.Y,(int)p.Z];
        return separar ? Liquido.Solido(id) : id!=0;
    }

    internal static int Occlusion(bool a, bool b, bool diagonal) =>
        a && b ? 3 : (a || b ? 1 : 0) + (diagonal ? 1 : 0);

    private static void Face(Malha mesh, Grade grid, Vector3 p, Vector3 n, Vector3 u, Vector3 v, Vector3 color,bool separar)
    {
        float tone = n.Z > 0 ? 1f : n.Z < 0 ? .48f : n.X != 0 ? .68f : .84f;
        var center = p + (Vector3.One + n) * .5f;
        var outside = p + n;
        var luz=separar && grid[(int)p.X,(int)p.Y,(int)p.Z]!=Liquido.Id ? LuzTerreno : Light;
        int start = mesh.Vertices.Count;
        Span<int> ao = stackalloc int[4];
        for (int i = 0; i < 4; i++)
        {
            var a = i is 1 or 2 ? u : -u;
            var b = i >= 2 ? v : -v;
            ao[i] = Occlusion(Full(grid, outside+a,separar), Full(grid, outside+b,separar), Full(grid, outside+a+b,separar));
            mesh.Vertices.Add(new(center + (a+b)*.5f, n, color * (tone * luz[ao[i]])));
        }
        // Escolhe a diagonal para suavizar a interpolação. Godot usa frente horária.
        int d = ao[0]+ao[2] > ao[1]+ao[3] ? 1 : 0;
        mesh.Indices.Add(start+d);
        mesh.Indices.Add(start+d+2);
        mesh.Indices.Add(start+d+1);
        mesh.Indices.Add(start+d);
        mesh.Indices.Add(start+(d+3)%4);
        mesh.Indices.Add(start+d+2);
    }
}
