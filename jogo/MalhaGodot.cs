using Godot;
using Cubetuzas.Voxels;
using V = System.Numerics.Vector3;

internal static class MalhaGodot
{
    internal static Vector3 World(V p) => new(p.X,p.Z,-p.Y);

	internal static ArrayMesh Upload(Malha mesh)
    {
        var result=new ArrayMesh();
        Adicionar(result,mesh);
        return result;
    }

    internal static void Adicionar(ArrayMesh result,Malha mesh,bool[]? vento=null)
    {
		var positions = new Vector3[mesh.Vertices.Count];
		var normals = new Vector3[positions.Length];
		var colors = new Color[positions.Length];
		for (int i=0; i<positions.Length; i++)
		{
			var v = mesh.Vertices[i];
			positions[i] = World(v.Position);
			normals[i] = World(v.Normal);
			colors[i] = new Color(v.Color.X,v.Color.Y,v.Color.Z,vento==null || vento[i]?1f:0f);
		}
		using var arrays = new Godot.Collections.Array();
		arrays.Resize((int)Mesh.ArrayType.Max);
		arrays[(int)Mesh.ArrayType.Vertex] = positions;
		arrays[(int)Mesh.ArrayType.Normal] = normals;
		arrays[(int)Mesh.ArrayType.Color] = colors;
		arrays[(int)Mesh.ArrayType.Index] = mesh.Indices.ToArray();

		result.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);

	}
}
