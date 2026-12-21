using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Cubetuzas.WorldGen;
using Cubetuzas.Voxels;
using Godot;
using V=System.Numerics.Vector3;

public partial class TesteCarvalho : Node3D
{
    private static readonly int[] Sementes=[42,73];
    private readonly List<MeshInstance3D> modelos=new();
    private Camera3D camera=null!;
    private bool auto;

    private static void Exigir(bool ok,string msg)
    {
        if(!ok) throw new Exception(msg);
    }

    private static void Estrutura(Arvore a,int seed)
    {
        var madeira=a.Blocos.Where(p=>p.Value<Arvore.Folha).Select(p=>p.Key).ToArray();
        var folhas=a.Blocos.Values.Where(v=>v>=Arvore.Folha).ToArray();
        int solo=new Relevo(seed).Amostrar(64,32).Topo+1;
        GD.Print(FormattableString.Invariant($"seed={seed} altura={a.Altura} escala={a.Escala:F3} tom={a.Tom:F3} segmentos={a.Segmentos} candidatos={a.Visitados} madeira={madeira.Length} folhas={folhas.Length} níveis={string.Join('/',a.PorNivel)}"));
        Exigir(a.Altura>=Escalas.CarvalhoMin && a.Altura<=Escalas.CarvalhoMax,"Altura");
        Exigir(a.Raizes==4 && madeira.Any(p=>p.z<solo) && madeira.Any(p=>p.z==solo && Math.Abs(p.x-64)+Math.Abs(p.y-32)>=3),"Raízes");
        Exigir(madeira.Count(p=>p.z==solo)>madeira.Count(p=>p.z==solo+4),"Afilamento");
        Exigir(a.PorNivel.Length>=4 && a.PorNivel.All(n=>n>0) && madeira.Where(p=>p.z>solo+5)
            .Select(p=>(p.x>64,p.y>32)).Distinct().Count()==4,"Ramificação");
        Exigir(a.Vazios>0 && folhas.Distinct().Count()>=3 && a.Blocos.Keys.Any(p=>
            a.Blocos[p]>=Arvore.Folha && !a.Blocos.ContainsKey((p.x+1,p.y,p.z)) &&
            a.Blocos.ContainsKey((p.x+2,p.y,p.z))),"Variação e aberturas");
    }

    // Compara os triângulos internos ao recorte, excluindo só a borda externa do controle.
    private static void Registrar(Malha m,V origem,HashSet<(Vertex,Vertex,Vertex)> conjunto)
    {
        Vertex Ler(int i)
        {
            var v=m.Vertices[m.Indices[i]];
            return v with { Position=v.Position+origem };
        }
        for(int i=0;i<m.Indices.Count;i+=3)
        {
            var a=Ler(i); var b=Ler(i+1); var c=Ler(i+2);
            var p=(a.Position+b.Position+c.Position)/3-a.Normal*.5f;
            if(p.X<34 || p.X>=94 || p.Y<2 || p.Y>=62) continue;
            Exigir(conjunto.Add((a,b,c)),"Triângulo duplicado");
        }
    }

    private static void Fronteira(int seed)
    {
        var fonte=new Relevo(seed);
        var arvore=Arvore.Inicial(seed);
        var inteira=new Grade(64,64,64);
        for(int x=0;x<64;x++)
        for(int y=0;y<64;y++)
        {
            var coluna=fonte.Amostrar(x+32,y);
            for(int z=0;z<=coluna.Topo;z++) inteira[x,y,z]=coluna.Material(z);
        }
        foreach(var ((x,y,z),id) in arvore.Blocos)
            if(inteira[x-32,y,z]==0) inteira[x-32,y,z]=id;
        var controle=new HashSet<(Vertex,Vertex,Vertex)>();
        Registrar(Mesher.Build(inteira,Terreno.Cores),new V(32,0,0),controle);
        Chunk[] ordem=[new(1,0),new(2,0),new(1,1),new(2,1)];
        string? anterior=null;
        foreach(bool inversa in new[]{false,true})
        {
            var atual=new HashSet<(Vertex,Vertex,Vertex)>();
            var mundo=new Secoes();
            var planta=Arvore.Inicial(seed);
            foreach(var c in inversa?ordem.Reverse():ordem)
            {
                var r=Fluxo.Gerar(c,1,seed,Terreno.Cores,planta);
                int escritos=0;
                foreach(var parte in r.Partes)
                {
                    var s=parte.Chave;
                    mundo.Instalar(s,parte.Grade);
                    foreach(byte id in parte.Grade.Dados) if(id>=Arvore.Madeira) escritos++;
                    Registrar(parte.Malha,new V(s.X,s.Y,s.Z)*32,atual);
                }
                Exigir(escritos>0,"Chunk sem árvore");
            }
            for(int x=0;x<64;x++)
            for(int y=0;y<64;y++)
            for(int z=0;z<64;z++) Exigir(mundo.Ler(x+32,y,z)==inteira[x,y,z],"Divergência de voxel");
            Exigir(controle.SetEquals(atual),"Emenda de geometria ou oclusão");
            var hash=mundo.Hash();
            anterior??=hash;
            Exigir(hash==anterior,"Ordem alterou a grade");
            GD.Print($"PASS seed={seed} inversa={inversa} 4 chunks, {atual.Count} triângulos e AO hash={hash}");
        }
    }

    private static Grade Amostra(int seed,bool corte)
    {
        var g=new Grade(32);
        for(int x=2;x<30;x++)
        for(int y=2;y<30;y++)
        for(int z=0;z<4;z++) g[x,y,z]=(byte)(z==3?4:2);
        var arvore=new Arvore(seed,64,32,4,ConfigArvore.Carvalho);
        foreach(var ((x,y,z),id) in arvore.Blocos)
            if(z>=4 && !(corte && id>=Arvore.Folha && y<=34))
                g[x-48,y-16,z]=id;
        return g;
    }

    private void Vista(int indice)
    {
        foreach(var modelo in modelos) modelo.QueueFree();
        modelos.Clear();
        var material=new StandardMaterial3D { VertexColorUseAsAlbedo=true,ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded };
        for(int i=0;i<2;i++)
        {
            var m=Mesher.Build(Amostra(Sementes[i],indice==1),Terreno.Cores);
            var no=new MeshInstance3D {Mesh=MalhaGodot.Upload(m),MaterialOverride=material,
                Position=new Vector3(-30+i*28,-4,16)};
            modelos.Add(no);
            AddChild(no);
        }
        var alvo=new Vector3(0,8,0);
        camera.LookAtFromPosition(alvo+(indice==2?new Vector3(0,90,1):new Vector3(6,14,90)),alvo);
    }

    public override void _UnhandledKeyInput(InputEvent e)
    {
        if(auto || e is not InputEventKey {Pressed:true,Echo:false} k) return;
        if(k.Keycode==Key.Key1) Vista(0);
        if(k.Keycode==Key.Key2) Vista(1);
        if(k.Keycode==Key.Key3) Vista(2);
    }

    public override async void _Ready()
    {
        try
        {
            var args=OS.GetCmdlineUserArgs();
            if(args.Contains("--teste"))
            {
                for(int i=0;i<6;i++)
                {
                    long t=Stopwatch.GetTimestamp();
                    var amostra=Arvore.Inicial(42);
                    GD.Print(FormattableString.Invariant($"carvalho #{i} {Stopwatch.GetElapsedTime(t).TotalMilliseconds:F4} ms, {amostra.Segmentos} segmentos"));
                }
                var a=Arvore.Inicial(Sementes[0]);
                var b=Arvore.Inicial(Sementes[1]);
                Estrutura(a,Sementes[0]);
                Estrutura(b,Sementes[1]);
                Exigir(a.Altura!=b.Altura && Math.Abs(a.Tom-b.Tom)>.1f,"Variação entre sementes");
                foreach(var seed in Sementes) Fronteira(seed);
                GD.Print("PASS carvalho");
                GetTree().Quit();
                return;
            }
            auto=args.Contains("--capturar");
            RenderingServer.SetDefaultClearColor(new Color("152339"));
            camera=new Camera3D { Projection=Camera3D.ProjectionType.Orthogonal,Size=34 };
            AddChild(camera);
            if(!auto) { Vista(0); return; }
            var dir=ProjectSettings.GlobalizePath("res://testes/etapa-8/");
            System.IO.Directory.CreateDirectory(dir);
            int index=0;
            foreach(string nome in new[]{"comparacao","corte","topo"})
            {
                Vista(index++);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var img=GetViewport().GetTexture().GetImage();
                Exigir(img.SavePng(dir+nome+".png")==Error.Ok,nome);
                GD.Print($"PASS {nome}");
            }
            foreach(var modelo in modelos) modelo.Free();
            camera.Free();
            var cena=GD.Load<PackedScene>("res://Terreno.tscn").Instantiate<Terreno>();
            cena.Historico=true; cena.Automatico=true;
            cena.Semente=42;
            AddChild(cena);
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            using var foto=GetViewport().GetTexture().GetImage();
            Exigir(foto.SavePng(dir+"exploracao.png")==Error.Ok,"Exploração");
            GD.Print("PASS exploração");
            GetTree().Quit();
        }
        catch(Exception e) { GD.PushError(e.ToString()); GetTree().Quit(1); }
    }
}
