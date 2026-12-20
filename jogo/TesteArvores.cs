using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Cubetuzas.WorldGen;
using Cubetuzas.Voxels;
using Godot;

public partial class TesteArvores : Node3D
{
    private static readonly ConfigArvore[] Tipos=[ConfigArvore.Carvalho,ConfigArvore.Pinheiro,ConfigArvore.Morta];
    private const int Solo=4;
    private Camera3D camera=null!;
    private Node3D grupo=null!;
    private bool auto;
    private int seed=42;
    private bool perfil;

    private static Arvore Criar(int s,ConfigArvore tipo)=>new(s,64,32,Solo,tipo);
    private static void Exigir(bool ok,string msg)
    {
        if(!ok) throw new Exception(msg);
    }

    private static void Verificar(Arvore a,ConfigArvore tipo,int s)
    {
        var folhas=a.Blocos.Where(p=>Arvore.EhFolha(p.Value)).Select(p=>p.Key).ToArray();
        int Largura(int faixa)
        {
            var grupo=folhas.Where(p=>(p.z-Solo)*3/a.Altura==faixa).ToArray();
            if(grupo.Length==0) return 0;
            return Math.Max(grupo.Max(p=>p.x)-grupo.Min(p=>p.x),grupo.Max(p=>p.y)-grupo.Min(p=>p.y))+1;
        }
        int baseCopa=Largura(0), meio=Largura(1), topo=Largura(2);
        GD.Print($"{tipo.Tipo} seed={s} altura={a.Altura} folhas={folhas.Length} madeira={a.Blocos.Count-folhas.Length} larguras={baseCopa}/{meio}/{topo} níveis={string.Join('/',a.PorNivel)} segmentos={a.Segmentos} visitas={a.Visitados}");
        Exigir(a.Raizes==4 && a.Blocos.Keys.Any(p=>p.z<Solo),"Raízes");
        var repetida=Criar(s,tipo);
        Exigir(repetida.Blocos.Count==a.Blocos.Count && a.Blocos.All(p=>
            repetida.Blocos.TryGetValue(p.Key,out byte id) && id==p.Value),"Determinismo");
        if(tipo.Tipo==TipoArvore.Pinheiro)
        {
            Exigir(a.PorNivel.Length==2 && a.PorNivel[1] is >=30 and <=39,"Ramificação do pinheiro");
            Exigir(a.Altura>baseCopa && baseCopa>meio && meio>topo && topo>0,"Cone");
            Exigir(a.Blocos.Values.Where(Arvore.EhFolha).Distinct().Count()>=3,"Cor das agulhas");
        }
        if(tipo.Tipo==TipoArvore.Morta)
        {
            Exigir(folhas.Length==0 && a.Blocos.Values.All(id=>id is >=66 and <=68),"Folha na árvore seca");
            Exigir(a.PorNivel.Length==4 && a.PorNivel.All(n=>n>0) &&
                a.Blocos.Keys.Where(p=>p.z>Solo+6).Select(p=>(p.x>64,p.y>32)).Distinct().Count()>=3,"Ramos secos");
        }
    }

    private static void Testes()
    {
        foreach(var tipo in Tipos)
        {
            for(int i=0;i<6;i++)
            {
                long t=Stopwatch.GetTimestamp();
                var exemplar=Criar(42,tipo);
                double tempo=Stopwatch.GetElapsedTime(t).TotalMilliseconds;
                GD.Print(FormattableString.Invariant($"{tipo.Tipo} #{i} {tempo:F4} ms {exemplar.Segmentos} segmentos"));
            }
            var a=Criar(42,tipo);
            var b=Criar(73,tipo);
            Verificar(a,tipo,42);
            Verificar(b,tipo,73);
            Exigir(a.Altura!=b.Altura && !a.Blocos.Keys.ToHashSet().SetEquals(b.Blocos.Keys),"Silhuetas iguais");
            if(tipo.Folha>0) Exigir(Math.Abs(a.Tom-b.Tom)>.1f,"Tom repetido");
        }
        GD.Print("PASS três topologias e duas sementes");
    }

    private void Mostrar()
    {
        grupo?.Free();
        grupo=new Node3D();
        AddChild(grupo);
        var mat=new StandardMaterial3D { VertexColorUseAsAlbedo=true,ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded };
        for(int i=0;i<Tipos.Length;i++)
        {
            var arvore=Criar(seed,Tipos[i]);
            var grade=new Grade(32,32,48);
            for(int x=3;x<29;x++)
            for(int y=7;y<25;y++)
            for(int z=0;z<Solo;z++) grade[x,y,z]=(byte)(z==Solo-1?4:2);
            foreach(var ((x,y,z),id) in arvore.Blocos)
                if(z>=Solo) grade[x-48,y-16,z]=id;
            var eixo=new Node3D { Position=new Vector3((i-1)*26,0,0),RotationDegrees=new Vector3(0,perfil?-90:0,0) };
            grupo.AddChild(eixo);
            eixo.AddChild(new MeshInstance3D { Mesh=MalhaGodot.Upload(Mesher.Build(grade,Terreno.Cores)),
                MaterialOverride=mat,Position=new Vector3(-16,-Solo,16) });
        }
        GetWindow().Title=$"Cubetuzas · Carvalho / Pinheiro / Árvore morta · Semente {seed} · 1 e 2 sementes · 3 perfil";
    }

    public override void _UnhandledKeyInput(InputEvent e)
    {
        if(auto || e is not InputEventKey {Pressed:true,Echo:false} k) return;
        switch(k.Keycode)
        {
            case Key.Key1: seed=42; break;
            case Key.Key2: seed=73; break;
            case Key.Key3: perfil=!perfil; break;
            default:return;
        }
        Mostrar();
    }

    public override async void _Ready()
    {
        try
        {
            var args=OS.GetCmdlineUserArgs();
            if(args.Contains("--teste")) { Testes(); GetTree().Quit(); return; }
            auto=args.Contains("--capturar");
            RenderingServer.SetDefaultClearColor(new Color("152339"));
            camera=new Camera3D {Projection=Camera3D.ProjectionType.Orthogonal,Size=54};
            AddChild(camera);
            camera.LookAtFromPosition(new(0,29,110),new(0,15,0));
            if(!auto) { Mostrar(); return; }
            var dir=ProjectSettings.GlobalizePath("res://testes/etapa-9/");
            System.IO.Directory.CreateDirectory(dir);
            foreach(int escolha in new[]{42,73})
            foreach(bool lado in new[]{false,true})
            {
                seed=escolha;
                perfil=lado;
                Mostrar();
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var img=GetViewport().GetTexture().GetImage();
                string nome=$"{seed}-{(perfil?"perfil":"frente")}";
                Exigir(img.SavePng(dir+nome+".png")==Error.Ok,nome);
                GD.Print($"PASS {nome}");
            }
            grupo.Free();
            camera.Free();
            var cena=GD.Load<PackedScene>("res://Terreno.tscn").Instantiate<Terreno>();
            cena.Mostruario=true;
            cena.Automatico=true;
            cena.Semente=42;
            AddChild(cena);
            var relevo=new Relevo(42);
            foreach(var arvore in Arvore.Demonstracao(42))
            foreach(var ((x,y,z),id) in arvore.Blocos)
                if(z>relevo.Amostrar(x,y).Topo) Exigir(cena.Mundo.Ler(x,y,z)==id,"Recorte");
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            using var foto=GetViewport().GetTexture().GetImage();
            Exigir(foto.SavePng(dir+"exploracao.png")==Error.Ok,"Exploração");
            GD.Print("PASS exploração");
            GetTree().Quit();
        }
        catch(Exception error) { GD.PushError(error.ToString()); GetTree().Quit(1); }
    }
}
