using System;
using System.Linq;
using System.Diagnostics;
using Cubetuzas.Voxels;
using Godot;
using V = System.Numerics.Vector3;

public partial class TesteGrade : Node3D
{
	private static readonly V[] Palette = [V.Zero, new(.26f,.80f,.74f), new(.16f,.57f,.60f),
		new(1f,.73f,.32f), new(.97f,.92f,.74f)];

	private static Grade Sample()
	{
		var g = new Grade(12);
		for (int z=0; z<12; z++)
		for (int y=0; y<12; y++)
		for (int x=0; x<12; x++)
		{
			bool tunnel = x is >= 3 and < 8 && z is >= 2 and < 7;
			bool well = x is >= 3 and < 8 && y is >= 4 and < 9 && z >= 7;
			bool notch = x >= 8 && y < 4 && z >= 8;
			if (!tunnel && !well && !notch)
				g[x,y,z] = z switch { 0 or 1 => 2, 7 => 3, 11 => 4, _ => 1 };
		}
		return g;
	}

	private static void Check(bool ok, string name)
	{
		if (!ok) throw new Exception(name);
		GD.Print("PASS " + name);
	}

	private static void Verify(Grade grid, int faces, string name)
	{
		var m = Mesher.Build(grid,Palette);
		Check(m.Faces == faces && m.Vertices.Count == faces*4 && m.Indices.Count == faces*6,
			$"{name}: {m.Faces} faces");
		for (int i=0; i<m.Indices.Count; i+=3)
		{
			var a = m.Vertices[m.Indices[i]];
			var b = m.Vertices[m.Indices[i+1]];
			var c = m.Vertices[m.Indices[i+2]];
			if (V.Cross(b.Position-a.Position,c.Position-a.Position) != -a.Normal)
				throw new Exception("Orientação incorreta");
		}
	}

	private static void Tests()
	{
		var g = new Grade(2);
		Verify(g,0,"vazio");
		g[0,0,0] = 1;
		Verify(g,6,"isolado");
		var isolated = Mesher.Build(g,Palette);
		float Tone(V normal) => isolated.Vertices.First(v => v.Normal == normal).Color.Y;
		Check(Tone(V.UnitZ)>Tone(V.UnitY) && Tone(V.UnitY)>Tone(V.UnitX) &&
			  Tone(V.UnitX)>Tone(-V.UnitZ), "tons por direção");
		g[0,1,0] = 2;
		Verify(g,10,"adjacentes de cores distintas");
		g.Fill(1);
		Verify(g,24,"2³");
		var solid = new Grade(12);
		solid.Fill(1);
		Verify(solid,864,"12³");
		Check(Mesher.Occlusion(false,false,false)==0 && Mesher.Occlusion(false,false,true)==1 &&
			  Mesher.Occlusion(true,false,true)==2 && Mesher.Occlusion(true,true,false)==3,
			  "quatro níveis de oclusão");
		var corner = new Grade(3);
		corner[1,1,0] = corner[0,1,1] = corner[1,0,1] = 1;
		var top = Mesher.Build(corner,Palette).Vertices.Where(v => v.Normal == V.UnitZ && v.Position.Z == 1).ToArray();
		Check(top.Length == 4 && top[0].Color.Y < top[1].Color.Y && top[1].Color.Y < top[2].Color.Y &&
			  top[3].Color == top[1].Color, "oclusão localizada nos vértices da quina");
		var terreno = Mesher.Build(corner,Palette,new Malha());
		var piso = terreno.Vertices.Where(v => v.Normal == V.UnitZ && v.Position.Z == 1).ToArray();
		Check(terreno.Indices.SequenceEqual(Mesher.Build(corner,Palette).Indices) &&
			  Math.Abs(piso[0].Color.Y / Palette[1].Y - .57f) < .001f &&
			  piso[0].Color.Y > top[0].Color.Y && piso[1].Color.Y > top[1].Color.Y &&
			  piso[2].Color == top[2].Color, "24j preserva diagonais e áreas abertas, suaviza a quina");
		var a = Mesher.Build(Sample(),Palette);
		var b = Mesher.Build(Sample(),Palette);
		Check(a.Vertices.SequenceEqual(b.Vertices) && a.Indices.SequenceEqual(b.Indices),
			$"amostra determinística: {a.Faces} faces");
	}

	private static void Measure()
	{
		for (int i=0; i<6; i++)
		{
			long start = Stopwatch.GetTimestamp();
			var grid = new Grade(32);
			grid.Fill(1);
			long filled = Stopwatch.GetTimestamp();
			var mesh = Mesher.Build(grid,Palette);
			long built = Stopwatch.GetTimestamp();
			using var resource = MalhaGodot.Upload(mesh);
			long end = Stopwatch.GetTimestamp();
			if (mesh.Faces != 6144 || resource.SurfaceGetArrayIndexLen(0) != 36864)
				throw new Exception("32³ inválido");
			static double Ms(long a,long b) => Stopwatch.GetElapsedTime(a,b).TotalMilliseconds;
			GD.Print(FormattableString.Invariant($"32³ #{i} fill={Ms(start,filled):F4} mesh={Ms(filled,built):F4} upload={Ms(built,end):F4} ms"));
		}
		using var process = Process.GetCurrentProcess();
		GD.Print($"PASS 32³ 6144 faces, 12288 triângulos, pico parcial do processo {process.PeakWorkingSet64} bytes");
	}

	public override async void _Ready()
	{
		try
		{
			if (OS.GetCmdlineUserArgs().Contains("--teste"))
			{
				Tests();
				GetTree().Quit();
				return;
			}
			Measure();
			RenderingServer.SetDefaultClearColor(new Color("101b2d"));
			AddChild(new MeshInstance3D {
				Mesh = MalhaGodot.Upload(Mesher.Build(Sample(),Palette)), Position = new Vector3(-6,-6,6),
				MaterialOverride = new StandardMaterial3D {
					VertexColorUseAsAlbedo = true, ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded
				}
			});
			var camera = new Camera3D { Projection = Camera3D.ProjectionType.Orthogonal, Size = 22 };
			AddChild(camera);
			var dir = ProjectSettings.GlobalizePath("res://testes/etapa-1/");
			System.IO.Directory.CreateDirectory(dir);
			foreach (var (name,eye) in new[] { ("quina",new Vector3(18,19,30)), ("tunel",new Vector3(-5,4,32)) })
			{
				camera.LookAtFromPosition(eye,Vector3.Zero);
				await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
				using var image = GetViewport().GetTexture().GetImage();
				if (image.GetPixel(0,0) == image.GetPixel(image.GetWidth()/2,image.GetHeight()/4) ||
					image.SavePng(dir+name+".png") != Error.Ok)
					throw new Exception("Captura inválida: " + name);
				GD.Print($"PASS {name} {image.GetSize()}");
			}
			GetTree().Quit();
		}
		catch (Exception error)
		{
			GD.PushError(error.ToString());
			GetTree().Quit(1);
		}
	}
}
