using System;
using System.Diagnostics;
using System.Collections.Generic;
using Godot;
using Cubetuzas.WorldGen;
using Cubetuzas.Exploracao;
using Cubetuzas.Voxels;
using D = System.Numerics.Vector2;
using V = System.Numerics.Vector3;

public partial class Terreno : Node3D
{
    [Export] public int Semente { get; set; } = 42;
    internal static readonly V[] Cores = [V.Zero, new(.31f,.32f,.42f), new(.76f,.48f,.30f),
        new(.10f,.39f,.38f), new(.12f,.48f,.40f), new(.17f,.56f,.40f),
        new(.27f,.63f,.41f), new(.40f,.70f,.42f), new(.56f,.77f,.42f),
        new(.72f,.82f,.47f), new(.86f,.86f,.54f), new(.99f,.90f,.64f), ..Arvore.Cores, ..Floresta.Cores,
        new(.65f,.53f,.32f),new(.81f,.72f,.48f),new(.83f,.74f,.56f),new(.04f,.53f,.69f)];
    private readonly Camera3D camera = new() { Projection=Camera3D.ProjectionType.Orthogonal };
    private int vista;
    internal Secoes Mundo { get; private set; } = null!;
    internal Corpo Jogador { get; private set; } = null!;
    internal bool Mostruario { get; set; }
    internal bool FiguraAnterior { get; set; }
    internal bool Automatico { get; set; }
    internal Avatar Personagem { get; private set; } = null!;
    private bool terceira=true;
    private float yaw, pitch, suavizacao;
    private bool salto;
    private readonly Label ajuda = new();

    public override void _Ready()
    {
        RenderingServer.SetDefaultClearColor(new Color("152339"));
        AddChild(camera);
        camera.Environment=atmosfera;
        agua.Shader=GD.Load<Shader>("res://Agua.gdshader");
        AddChild(new DirectionalLight3D { RotationDegrees=new(-54,-32,0),
            LightColor=new Color("fff0ce"), LightEnergy=.7f });
        GetViewport().SizeChanged += Enquadrar;
        Construir();
        Personagem=new Avatar(FiguraAnterior);
        AddChild(Personagem.Raiz);
        var camada = new CanvasLayer();
        AddChild(camada);
        camada.AddChild(ajuda);
        ajuda.Position = new Vector2(16,14);
        ajuda.AddThemeConstantOverride("outline_size",5);
        ajuda.AddThemeColorOverride("font_outline_color",new Color("142236"));
        Reiniciar();
        Mostrar(-1);
    }

    internal Fluxo Fluxo { get; private set; } = null!;
    private readonly Dictionary<Secao,MeshInstance3D> nos=new();
    private readonly StandardMaterial3D material=new() { VertexColorUseAsAlbedo=true,
        Roughness=1, SpecularMode=BaseMaterial3D.SpecularModeEnum.Disabled };
    internal readonly ShaderMaterial agua=new();
    // O céu não muda entre câmeras. Evita recriar as texturas de radiância a cada carga.
    private static readonly Sky Ceu=new() { SkyMaterial=new ProceduralSkyMaterial {
        SkyTopColor=new Color("388bc7"),SkyHorizonColor=new Color("d1ede9"),
        GroundHorizonColor=new Color("d1ede9"),GroundBottomColor=new Color("82b8c7") }};
    private readonly Godot.Environment atmosfera=new()
    {
        BackgroundMode=Godot.Environment.BGMode.Sky, Sky=Ceu,
        AmbientLightSource=Godot.Environment.AmbientSource.Color,
        AmbientLightColor=new Color("d8ebff"),AmbientLightEnergy=.68f,
        FogEnabled=true,FogDensity=.0035f,FogLightColor=new Color("bde2ed"),FogSkyAffect=.16f
    };
    public override void _ExitTree()
    {
        // Desvincula os recursos exclusivos antes que a próxima câmera ocupe a janela.
        camera.Environment=null;
        atmosfera.Dispose();
    }

    internal int Faces { get; private set; }
    internal int Instalados { get; private set; }
    internal double DadosMs, MalhaMs, EnvioMs, MaiorEnvioMs;

    private void Construir()
    {
        Mundo=new Secoes();
        Fluxo=Mostruario ? new Fluxo(Semente,Cores,null,Arvore.Demonstracao(Semente))
            : new Fluxo(Semente,Cores,new Floresta(Semente,true));
        Fluxo.Planejar(new V(75.5f,40.5f,0),Remover);
        Fluxo.Inicializar(Instalar);
        GD.Print(FormattableString.Invariant($"seed={Semente} sections={Mundo.Quantidade} faces={Faces} fill={DadosMs:F3} mesh={MalhaMs:F3} upload={EnvioMs:F3} ms"));
        MaiorEnvioMs=0;
    }

    private void Remover(Chunk c)
    {
        for (int z=0;z<Escalas.Altura/Escalas.Secao;z++)
        {
            var s=new Secao(c.X,c.Y,z);
            Mundo.Remover(s);
            if (!nos.Remove(s,out var node)) continue;
            var mesh=(ArrayMesh)node.Mesh;
            for(int i=0;i<mesh.GetSurfaceCount();i++) Faces-=mesh.SurfaceGetArrayIndexLen(i)/6;
            node.Free();
            mesh.Dispose();
        }
    }

    private void Instalar(Resultado resultado)
    {
        long t=Stopwatch.GetTimestamp();
        foreach (var (s,g,m,l) in resultado.Partes)
        {
            Mundo.Instalar(s,g);
            if (m.Faces+l.Faces==0) continue;
            var mesh=new ArrayMesh();
            if(m.Faces>0)
            {
                MalhaGodot.Adicionar(mesh,m);
                mesh.SurfaceSetMaterial(0,material);
            }
            if(l.Faces>0)
            {
                MalhaGodot.Adicionar(mesh,l);
                mesh.SurfaceSetMaterial(mesh.GetSurfaceCount()-1,agua);
            }
            var node=new MeshInstance3D { Mesh=mesh,
                Position=MalhaGodot.World(new V(s.X,s.Y,s.Z)*Escalas.Secao) };
            nos.Add(s,node);
            AddChild(node);
            Faces+=m.Faces+l.Faces;
        }
        Instalados++;
        DadosMs+=resultado.DadosMs;
        MalhaMs+=resultado.MalhaMs;
        double ms=Stopwatch.GetElapsedTime(t).TotalMilliseconds;
        EnvioMs+=ms;
        MaiorEnvioMs=Math.Max(MaiorEnvioMs,ms);
    }

    public override void _Process(double delta)
    {
        if (Fluxo.Pendentes>0) Fluxo.Processar(Instalar);
    }

    internal void Mostrar(int index)
    {
        vista=index;
        atmosfera.FogEnabled=vista<0;
        Personagem.Raiz.Visible=vista>=0 || terceira;
        salto=false;
        ajuda.Visible=!Automatico;
        camera.Projection=vista<0 ? Camera3D.ProjectionType.Perspective : Camera3D.ProjectionType.Orthogonal;
        if (vista<0) AtualizarCamera();
        else Enquadrar();
        if (!Automatico) Capturar(vista<0);
    }

    private void Capturar(bool ativo)
    {
        Input.MouseMode=ativo ? Input.MouseModeEnum.Captured : Input.MouseModeEnum.Visible;
        ajuda.Text=vista>=0 ? "1–3  Vistas     4  Explorar" :
            ativo ? "WASD  Andar     Espaço  Pular     V  Câmera     5  Lago     R  Reiniciar     1–3  Vistas     Esc  Soltar mouse" :
            "Clique para explorar";
    }

    internal void Reiniciar(bool margem=false)
    {
        int x=margem ? Lago.X : 75,y=margem ? Lago.Y+10 : 40;
        Fluxo.Planejar(new V(x+.5f,y+.5f,0),Remover);
        Fluxo.Inicializar(Instalar);
        int z=Escalas.Altura-1;
        while (z>0 && !Liquido.Solido(Mundo.Ler(x,y,z))) z--;
        Jogador=new Corpo(Mundo,new V(x+.5f,y+.5f,z+1));
        yaw=margem ? Mathf.Pi : Mathf.Pi/2;
        pitch=-.42f;
        Personagem.Reiniciar(yaw+Mathf.Pi);
        Personagem.Raiz.Position=MalhaGodot.World(Jogador.Posicao);
        suavizacao=0;
        salto=false;
        AtualizarCamera();
    }

    private void AtualizarCamera()
    {
        camera.Rotation=new Vector3(pitch,yaw,0);
        var pes=MalhaGodot.World(Jogador.Posicao);
        var alvo=pes+Vector3.Up*(1.25f-suavizacao*.45f);
        float distancia=0;
        if(terceira)
        {
            // Eleva o braço da câmera em encostas antes de recorrer à visão interna.
            float melhor=pitch;
            for(float inclinacao=pitch;inclinacao>=-1.55f;inclinacao-=.12f)
            {
                var eixo=Basis.FromEuler(new Vector3(inclinacao,yaw,0)).Z;
                float livre=0;
                for(int i=1;i<=48;i++)
                {
                    var p=alvo+eixo*(i*.1f);
                    if(Liquido.Solido(Mundo.Ler(Mathf.FloorToInt(p.X),Mathf.FloorToInt(-p.Z),Mathf.FloorToInt(p.Y)))) break;
                    livre=i*.1f;
                }
                if(livre<=distancia) continue;
                var basePes=pes+Vector3.Up*.08f;
                var ateCamera=alvo+eixo*(livre-.2f)-basePes;
                for(int i=1;i<60;i++)
                {
                    var p=basePes+ateCamera*(i/60f);
                    if(!Liquido.Solido(Mundo.Ler(Mathf.FloorToInt(p.X),Mathf.FloorToInt(-p.Z),Mathf.FloorToInt(p.Y)))) continue;
                    livre=0;
                    break;
                }
                if(livre>distancia) { distancia=livre; melhor=inclinacao; }
                if(distancia>=3.8f) break;
            }
            camera.Rotation=new Vector3(melhor,yaw,0);
        }
        Personagem.Raiz.Visible=distancia>=1.9f;
        camera.Position=Personagem.Raiz.Visible ? alvo+camera.Basis.Z*(distancia-.2f) :
            pes+Vector3.Up*(1.93f-suavizacao);
    }

    internal void AlternarCamera()
    {
        terceira=!terceira;
        AtualizarCamera();
    }

    internal void Mover(D direcao,bool pular,float dt)
    {
        var anterior=Jogador.Posicao;
        Jogador.Avancar(direcao,pular,dt);
        Fluxo.Planejar(Jogador.Posicao,Remover);
        var deslocamento=Jogador.Posicao-anterior;
        Personagem.Raiz.Position=MalhaGodot.World(Jogador.Posicao);
        Personagem.Avancar(deslocamento,Jogador.NoChao,dt);
        float subida=deslocamento.Z;
        if (subida>.8f && Jogador.NoChao) suavizacao=Math.Min(1,suavizacao+subida);
        suavizacao=Mathf.MoveToward(suavizacao,0,dt*8);
        AtualizarCamera();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Automatico || vista>=0 || Input.MouseMode!=Input.MouseModeEnum.Captured) return;
        static int Tecla(Key k) => Input.IsPhysicalKeyPressed(k) ? 1 : 0;
        var frente=new D(-MathF.Sin(yaw),MathF.Cos(yaw));
        var direita=new D(frente.Y,-frente.X);
        Mover(frente*(Tecla(Key.W)-Tecla(Key.S))+direita*(Tecla(Key.D)-Tecla(Key.A)),salto,(float)delta);
        salto=false;
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (Automatico || vista>=0) return;
        if (e is InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Left}) Capturar(true);
        if (Input.MouseMode!=Input.MouseModeEnum.Captured) return;
        if (e is InputEventMouseMotion m)
        {
            yaw-=m.Relative.X*.0025f;
            pitch=Math.Clamp(pitch-m.Relative.Y*.0025f,-1.5f,1.5f);
            AtualizarCamera();
        }
        if (e is InputEventKey {Pressed:true,Echo:false} k)
        {
            if (k.Keycode==Key.Escape) { salto=false; Capturar(false); }
            if (k.Keycode==Key.Space) salto=true;
            if (k.Keycode==Key.R) Reiniciar();
            if (k.Keycode==Key.V) AlternarCamera();
        }
    }

    public override void _Notification(int what)
    {
        if (what==NotificationApplicationFocusOut && !Automatico && IsNodeReady() && vista<0)
        {
            salto=false;
            Capturar(false);
        }
    }

    private void Enquadrar()
    {
        if (vista<0) return;
        var size=GetViewport().GetVisibleRect().Size;
        if (size.X<=0 || size.Y<=0) return;
        var center=MalhaGodot.World(new V(Escalas.Janela/2+Fluxo.Origem.X*Escalas.Secao,
            Escalas.Janela/2+Fluxo.Origem.Y*Escalas.Secao,24));
        var offset=vista switch {1=>Vector3.Up,2=>Vector3.Back,_=>new Vector3(1,1.12f,1.4f)};
        camera.LookAtFromPosition(center+offset.Normalized()*250,center,vista==1 ? Vector3.Forward : Vector3.Up);
        float height=vista switch {1=>138,2=>75,_=>164};
        camera.Size=Math.Max(height,(vista==0 ? 193 : 138)*size.Y/size.X);
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (Automatico || @event is not InputEventKey {Pressed:true,Echo:false} key) return;
        switch (key.Keycode)
        {
            case Key.Key1: Mostrar(0); break;
            case Key.Key2: Mostrar(1); break;
            case Key.Key3: Mostrar(2); break;
            case Key.Key5: Reiniciar(true); Mostrar(-1); break;
            case Key.Key4: Mostrar(-1); break;
        }
    }
}
