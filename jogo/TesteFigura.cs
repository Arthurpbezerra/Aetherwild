using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Cubetuzas.Figuras;
using Cubetuzas.Voxels;
using Godot;
using V=System.Numerics.Vector3;

public partial class TesteFigura : Node3D
{
    private const float Unidade=(float)Escalas.VoxelFigura;
    private Figura figura=null!;
    private Node3D grupo=null!;
    private StandardMaterial3D material=null!;
    private Camera3D camera=null!;
    private Label ajuda=null!;
    private bool crista,barba,auto;
    private int paleta,vista;

    private static void Exigir(bool ok,string falha)
    {
        if(!ok) throw new Exception(falha);
    }

    private static void Conferir(ParteFigura[] ossos)
    {
        Exigir(ossos.Select(o=>o.Osso).Distinct().Count()==9 && ossos.Length==9,"Esqueleto");
        var todos=new Dictionary<V,byte>();
        foreach(var parte in ossos)
        {
            var g=parte.Volume;
            for(int z=0;z<g.Height;z++)
            for(int y=0;y<g.Depth;y++)
            for(int x=0;x<g.Width;x++)
                if(g[x,y,z]!=0)
                    Exigir(todos.TryAdd(parte.Origem+new V(x,y,z),g[x,y,z]),"Sobreposição");
        }
        Exigir(todos.Keys.Min(p=>p.Z)==0 && todos.Keys.Max(p=>p.Z)+1==Escalas.AlturaFigura,"Altura");
        Exigir(!todos.Keys.Any(p=>p.Z<5 && p.X>=8 && p.X<=9),"Vão entre pernas");
        Exigir(Cabeca.Materiais[todos[new V(6,6,9)]]=='t' &&
            Cabeca.Materiais[todos[new V(8,8,9)]]=='S',"Túnica sobre pele");
        var fila=new Queue<V>();
        fila.Enqueue(todos.Keys.First());
        V[] eixos=[V.UnitX,V.UnitY,V.UnitZ];
        while(fila.TryDequeue(out var ponto))
            if(todos.Remove(ponto))
                foreach(var eixo in eixos) { fila.Enqueue(ponto+eixo); fila.Enqueue(ponto-eixo); }
        Exigir(todos.Count==0,$"Voxels desconectados: {todos.Count}");
    }

    private void Testes()
    {
        var assinaturas=new HashSet<string>();
        var perfis=new HashSet<string>();
        for(int i=0;i<12;i++)
        {
            var ossos=figura.Montar((i&2)!=0,(i&1)!=0);
            var cores=figura.Paleta(i/4);
            Conferir(ossos);
            var rosto=ossos.Single(p=>p.Osso==Osso.Cabeca).Volume;
            var perfil=new List<byte>();
            for(int z=0;z<rosto.Height;z++)
            for(int y=0;y<rosto.Depth;y++)
                perfil.Add((byte)(Enumerable.Range(0,rosto.Width).Any(x=>rosto[x,y,z]!=0)?1:0));
            perfis.Add(Convert.ToHexString(perfil.ToArray()));
            using var hash=System.Security.Cryptography.IncrementalHash.CreateHash(System.Security.Cryptography.HashAlgorithmName.SHA256);
            int faces=0;
            foreach(var parte in ossos)
            {
                hash.AppendData(parte.Volume.Dados);
                faces+=Mesher.Build(parte.Volume,cores).Faces;
            }
            foreach(var c in cores) hash.AppendData(new[]{(byte)(255*c.X),(byte)(255*c.Y),(byte)(255*c.Z)});
            Exigir(assinaturas.Add(Convert.ToHexString(hash.GetHashAndReset())),"Combinação repetida");
            GD.Print($"PASS paleta={i/4+1} crista={(i&2)!=0} barba={(i&1)!=0} ossos=9 altura=25 faces={faces}");
        }
        Exigir(perfis.Count==4,"Silhuetas de perfil");
        GD.Print("PASS 12 combinações, 4 perfis, encaixes, túnica, vão e escala");
    }

    private void Modelo(float x,float y,float angulo,bool penteado,bool pelos,bool medir=false)
    {
        long t=Stopwatch.GetTimestamp();
        var partes=figura.Montar(penteado,pelos);
        var cores=figura.Paleta(paleta);
        long u=Stopwatch.GetTimestamp();
        var malhas=partes.Select(p=>Mesher.Build(p.Volume,cores)).ToArray();
        long v=Stopwatch.GetTimestamp();
        var raiz=new Node3D {Position=new Vector3(x,y,0)*Unidade,RotationDegrees=new(0,angulo,0),Scale=Vector3.One*Unidade};
        grupo.AddChild(raiz);
        for(int i=0;i<partes.Length;i++)
        {
            var p=partes[i];
            var osso=new Node3D { Name=p.Osso.ToString(),Position=MalhaGodot.World(p.Pivo-new V(9,9,0)) };
            raiz.AddChild(osso);
            osso.AddChild(new MeshInstance3D { Position=MalhaGodot.World(p.Origem-p.Pivo),
                Mesh=MalhaGodot.Upload(malhas[i]),MaterialOverride=material });
        }
        long fim=Stopwatch.GetTimestamp();
        static double Ms(long a,long b)=>Stopwatch.GetElapsedTime(a,b).TotalMilliseconds;
        if(medir) GD.Print(FormattableString.Invariant($"união={Ms(t,u):F4} malha={Ms(u,v):F4} envio={Ms(v,fim):F4} ms"));
    }

    private void Limpar()
    {
        grupo?.Free();
        grupo=new Node3D();
        AddChild(grupo);
    }

    private void Regua(float x,float y)
    {
        var grade=new Grade(3,1,26);
        for(int z=0;z<=25;z++)
        {
            grade[0,0,z]=1;
            if(z%11==0 || z==25) grade[1,0,z]=grade[2,0,z]=2;
        }
        var m=Mesher.Build(grade,[V.Zero,new(.45f,.62f,.72f),new(1,.83f,.46f)]);
        grupo.AddChild(new MeshInstance3D {Mesh=MalhaGodot.Upload(m),MaterialOverride=material,
            Scale=Vector3.One*Unidade,Position=new Vector3(x,y-.5f,0)*Unidade});
    }

    private void Previa()
    {
        Limpar();
        Modelo(0,-12.5f,vista==0?0:vista==1?-90:-35,crista,barba);
        Regua(-15,-12.5f);
        ajuda.Text=$"1–3  Vistas     C  Cabelo     B  Barba     P  Paleta {paleta+1}/3     |     Régua  0 · 1 · 2 · 25/11 blocos";
    }

    public override void _UnhandledKeyInput(InputEvent e)
    {
        if(auto || e is not InputEventKey {Pressed:true,Echo:false} k) return;
        switch(k.Keycode)
        {
            case Key.Key1: vista=0; break;
            case Key.Key2: vista=1; break;
            case Key.Key3: vista=2; break;
            case Key.C: crista=!crista; break;
            case Key.B: barba=!barba; break;
            case Key.P: paleta=(paleta+1)%3; break;
            default:return;
        }
        Previa();
    }

    public override async void _Ready()
    {
        try
        {
            figura=new Figura(n=>FileAccess.GetFileAsString($"res://Figuras/{n}.txt"));
            var args=OS.GetCmdlineUserArgs();
            if(args.Contains("--teste")) { Testes(); GetTree().Quit(); return; }
            auto=args.Contains("--capturar");
            RenderingServer.SetDefaultClearColor(new Color("152339"));
            camera=new Camera3D {Projection=Camera3D.ProjectionType.Orthogonal,
                Size=(auto?64:32)*Unidade,Position=new(0,0,3)};
            AddChild(camera);
            material=new StandardMaterial3D {VertexColorUseAsAlbedo=true,ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded};
            ajuda=new Label {Position=new(14,8)};
            AddChild(ajuda);
            if(!auto) { Previa(); return; }
            for(int i=0;i<6;i++) { Limpar(); Modelo(0,-12.5f,0,false,false,true); }
            string dir=ProjectSettings.GlobalizePath("res://testes/etapa-6b/");
            System.IO.Directory.CreateDirectory(dir);
            for(paleta=0;paleta<3;paleta++)
            {
                Limpar();
                for(int i=0;i<4;i++)
                {
                    float x=i%2==0?-24:24, y=i<2?3:-29;
                    Regua(x-23,y);
                    Modelo(x-10,y,0,i>=2,i%2==1);
                    Modelo(x+10,y,-90,i>=2,i%2==1);
                }
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var img=GetViewport().GetTexture().GetImage();
                Exigir(img.GetWidth()==960 && img.GetHeight()==640 &&
                    img.SavePng(dir+$"paleta-{paleta+1}.png")==Error.Ok,"Captura");
                GD.Print($"PASS prancha {paleta+1}");
            }
            GetTree().Quit();
        }
        catch(Exception e) { GD.PushError(e.ToString()); GetTree().Quit(1); }
    }
}
