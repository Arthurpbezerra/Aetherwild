using Godot;
using Cubetuzas.Figuras;
using Cubetuzas.Exploracao;

public partial class EstudoEscala : Node3D
{
    private readonly Avatar[] figuras=new Avatar[4];
    private readonly Control tela=new(){Size=new(1152,768)};
    private const float U=(float)Escalas.VoxelFigura;

    public override async void _Ready()
    {
        RenderingServer.SetDefaultClearColor(new Color("212A30"));
        var camera=new Camera3D{Projection=Camera3D.ProjectionType.Orthogonal,Current=true};
        AddChild(camera);
        var camada=new CanvasLayer();
        AddChild(camada);
        camada.AddChild(tela);
        tela.Theme=MenuCedro.Tema();
        void Ajustar()
        {
            var janela=GetViewport().GetVisibleRect().Size;
            float fator=Mathf.Min(janela.X/1152,janela.Y/768);
            tela.Scale=Vector2.One*fator;
            tela.Position=(janela-tela.Size*fator)/2;
            camera.Size=janela.Y*U/(fator*12);
            camera.Position=new(0,10*U,6);
        }
        GetViewport().SizeChanged+=Ajustar;
        Ajustar();
        void Texto(string texto,int x,int y,int largura,int tamanho,string cor)
        {
            var l=new Label{Text=texto,HorizontalAlignment=HorizontalAlignment.Center};
            l.AddThemeColorOverride("font_color",new Color(cor));
            l.AddThemeFontSizeOverride("font_size",tamanho);
            tela.AddChild(l);
            l.Position=new(x,y);
            l.Size=new(largura,36);
        }
        Texto("Modelo D   /   Estudo de proporções",0,42,1152,32,MenuCedro.Destaque);
        Texto("Mesma câmera e linha de chão    ·    Setas para girar",0,92,1152,19,MenuCedro.Secundario);
        tela.AddChild(new ColorRect{Color=new("627372"),Position=new(28,504),Size=new(1096,2)});
        string[] nomes=["A   Atual","B   Miniatura","C   Cabeça grande","D   Compacto"];
        string[] volumes=["100%","12,5%","50%","6,25%"];
        float metadeVolume=Mathf.Pow(.5f,1f/3);
        float[] cabecas=[1,1,2*metadeVolume,metadeVolume];
        for(int i=0;i<4;i++)
        {
            var a=figuras[i]=new Avatar(porte:Avatar.PorteVisual.Original);
            AddChild(a.Raiz);
            a.Raiz.Position=Vector3.Right*(i-1.5f)*24*U;
            a.Raiz.Scale=Vector3.One*(i==0?1:.5f);
            a[Osso.Cabeca].Scale=Vector3.One*cabecas[i];
            Texto(nomes[i],288*i,536,288,21,MenuCedro.Ativo);
            Texto(i==0?"Corpo original":"Corpo a 50%",288*i,578,288,18,MenuCedro.Texto);
            Texto("Cabeça  "+volumes[i],288*i,608,288,18,MenuCedro.Texto);
        }
        Texto("Cabeça em % do volume original",0,690,1152,18,MenuCedro.Secundario);
        if(System.Array.IndexOf(OS.GetCmdlineUserArgs(),"--exportar-escala")<0)return;
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        var erro=GetViewport().GetTexture().GetImage().SavePng("res://../docs/arte/estudo-escala.png");
        GetTree().Quit((int)erro);
    }

    public override void _UnhandledKeyInput(InputEvent e)
    {
        if(e is InputEventKey {Pressed:true} k && k.Keycode is Key.Left or Key.Right)
            foreach(var a in figuras)a.Raiz.RotateY((k.Keycode==Key.Left?-1:1)*Mathf.Pi/12);
    }
}
