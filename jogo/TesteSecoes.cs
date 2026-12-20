using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Cubetuzas.Voxels;
using Godot;
using V = System.Numerics.Vector3;

public partial class TesteSecoes : Node3D
{
    private static readonly Secao A = new(0,0,0), B = new(1,0,0);
    private static readonly V[] Palette = [V.Zero, new(.25f,.81f,.76f), new(1f,.72f,.32f)];

    private static void Require(bool ok, string message)
    {
        if (!ok) throw new Exception(message);
    }

    // Ignora a ordem de emissão das faces, preservando a diagonal e a orientação.
    private static HashSet<(Vertex,Vertex,Vertex)> Triangles(Dictionary<Secao,Malha> parts)
    {
        var result = new HashSet<(Vertex,Vertex,Vertex)>();
        foreach (var (s,m) in parts)
        {
            var origin = new V(s.X,s.Y,s.Z)*Escalas.Secao;
            Vertex At(int i)
            {
                var v = m.Vertices[m.Indices[i]];
                return v with { Position = v.Position + origin };
            }
            for (int i=0; i<m.Indices.Count; i+=3)
                Require(result.Add((At(i),At(i+1),At(i+2))),"Triângulo repetido");
        }
        return result;
    }

    private static void Compare(Dictionary<Secao,Malha> parts, Grade reference, int faces)
    {
        var single = Mesher.Build(reference,Palette);
        Require(parts.Count==2 && parts.Values.Sum(m=>m.Faces)==faces && single.Faces==faces,"Faces");
        Require(Triangles(parts).SetEquals(Triangles(new() { [A]=single })),"Geometria ou AO divergente");
        GD.Print($"PASS {faces} faces, {faces*2} triângulos idênticos ao volume único, incluindo AO");
    }

    private static void Tests()
    {
        foreach (bool reverse in new[] {false,true})
        {
            var world = new Secoes();
            var reference = new Grade(64,32,32);
            for (int z=0; z<32; z++)
            for (int y=0; y<32; y++)
            for (int x=0; x<64; x++) reference[x,y,z] = (byte)(x<32 ? 1 : 2);
            GD.Print(reverse ? "B → A" : "A → B");
            foreach (var key in reverse ? new[]{B,A} : new[]{A,B})
            {
                world.Adicionar(key,(byte)(key==A ? 1 : 2));
                if (key==(reverse ? B : A))
                    Require(world.Atualizar(Palette)[key].Faces==6144,"Primeira seção");
            }
            var original = world.Atualizar(Palette);
            Compare(original,reference,10240);
            world.Editar(31,15,31,0);
            reference[31,15,31]=0;
            var edited = world.Atualizar(Palette);
            Compare(edited,reference,10244);
            Require(edited[A].Faces==5123 && edited[B].Faces==5121,"Face exposta na seção B");
            Require(edited[B].Vertices.Any(v=>v.Normal == -V.UnitX && v.Color.X < .68f),"AO na cavidade");
            world.Editar(31,15,31,0);
            Require(world.Atualizar(Palette).Count==0,"Edição redundante");
            world.Editar(10,10,10,0);
            Require(world.Atualizar(Palette).Keys.Single()==A,"Edição interna");
        }

        var edge = new Secoes();
        for (int x=-1; x<=0; x++)
        for (int y=-1; y<=0; y++)
        for (int z=-1; z<=0; z++) edge.Adicionar(new(x,y,z),0);
        edge.Editar(-1,-1,-1,1);
        var before = edge.Atualizar(Palette)[new(-1,-1,-1)];
        edge.Editar(0,0,0,1);
        var after = edge.Atualizar(Palette);
        var diagonal = after[new(-1,-1,-1)];
        Require(after.Count==8 && diagonal.Faces==6 &&
            diagonal.Vertices.Zip(before.Vertices).Count(pair=>pair.First.Color!=pair.Second.Color)==3,
            "Oclusão diagonal em oito seções");
        GD.Print("PASS invalidação local, edição redundante e AO diagonal em coordenadas negativas");
    }

    private async System.Threading.Tasks.Task Capture(Camera3D camera, string name, Vector3 target, Vector3 offset, float size)
    {
        camera.Size = size;
        camera.LookAtFromPosition(target+offset,target);
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        using var frame = GetViewport().GetTexture().GetImage();
        string dir = ProjectSettings.GlobalizePath("res://testes/etapa-2/");
        System.IO.Directory.CreateDirectory(dir);
        Require(frame.GetPixel(50,frame.GetHeight()/2)!=frame.GetPixel(frame.GetWidth()/2,frame.GetHeight()/2) &&
                frame.SavePng(dir+name+".png")==Error.Ok,"Captura " + name);
        GD.Print($"PASS {name} {frame.GetSize()}");
    }

    private async System.Threading.Tasks.Task Render()
    {
        RenderingServer.SetDefaultClearColor(new Color("101b2d"));
        var camera = new Camera3D { Projection=Camera3D.ProjectionType.Orthogonal };
        AddChild(camera);
        var nodes = new Dictionary<Secao,MeshInstance3D>();
        foreach (var s in new[]{A,B})
        {
            var node = new MeshInstance3D { Position=new Vector3(s.X*32,0,0),
                MaterialOverride=new StandardMaterial3D { VertexColorUseAsAlbedo=true,
                    ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded } };
            nodes.Add(s,node);
            AddChild(node);
        }
        var world = new Secoes();
        for (int i=0;i<6;i++)
        {
            long start=Stopwatch.GetTimestamp();
            world = new Secoes();
            world.Adicionar(A,1);
            world.Adicionar(B,2);
            long filled=Stopwatch.GetTimestamp();
            var meshes = world.Atualizar(Palette);
            long built=Stopwatch.GetTimestamp();
            foreach (var (s,m) in meshes)
            {
                var old = nodes[s].Mesh;
                nodes[s].Mesh=MalhaGodot.Upload(m);
                old?.Dispose();
            }
            long end=Stopwatch.GetTimestamp();
            static double Ms(long a,long b) => Stopwatch.GetElapsedTime(a,b).TotalMilliseconds;
            GD.Print(FormattableString.Invariant($"#{i} fill={Ms(start,filled):F4} mesh={Ms(filled,built):F4} upload={Ms(built,end):F4} ms"));
        }
        await Capture(camera,"uniao",new(32,16,-16),new(40,60,100),62);
        world.Editar(31,15,31,0);
        var changed = world.Atualizar(Palette);
        Require(changed.Count==2,"Atualizar duas malhas");
        foreach (var (s,m) in changed) nodes[s].Mesh=MalhaGodot.Upload(m);
        await Capture(camera,"edicao",new(31.5f,31.75f,-15.5f),new(-3,8,4),3.6f);
        using var process = Process.GetCurrentProcess();
        GD.Print($"PASS duas malhas atualizadas, pico parcial {process.PeakWorkingSet64} bytes");
    }

    public override async void _Ready()
    {
        try
        {
            if (OS.GetCmdlineUserArgs().Contains("--teste")) Tests();
            else await Render();
            GetTree().Quit();
        }
        catch (Exception error)
        {
            GD.PushError(error.ToString());
            GetTree().Quit(1);
        }
    }
}
