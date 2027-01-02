using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using Cubetuzas.Figuras;

public partial class Criacao : Control
{
    private const string Fundo=MenuCedro.Fundo,Painel=MenuCedro.Superficie,Tinta=MenuCedro.Texto,Suave=MenuCedro.Secundario,Ouro=MenuCedro.Destaque,Verde=MenuCedro.Ativo;
    private readonly Control pagina=new(){Size=new(1152,768)};
    private readonly SubViewport vitrine=new(){Size=new(500,424),TransparentBg=true,OwnWorld3D=true,RenderTargetUpdateMode=SubViewport.UpdateMode.Once};
    private readonly Camera3D camera=new(){Position=new(0,1.28f,3),Projection=Camera3D.ProjectionType.Orthogonal,Size=3.05f};
    private readonly LineEdit nome=new(){PlaceholderText="Digite um nome",ClearButtonEnabled=true};
    private readonly List<Action> atualizar=new();
    private readonly List<Button> abas=new();
    private readonly List<Button> avancos=new();
    private readonly List<Button[]> cores=new();
    private Aparencia visual=Aparencia.Inicial(0,EstiloVisual.Masculino);
    private Avatar previa=null!;
    private Terreno? mundo;
    private Label titulo=null!,aviso=null!;
    private Button entrar=null!;
    private int modelo=0;
    private float angulo;
    private bool arrastando;

    private static StyleBoxFlat Caixa(string cor,string borda="",int raio=8)
    {
        var estilo=new StyleBoxFlat{BgColor=new Color(cor)};
        estilo.SetCornerRadiusAll(System.Math.Min(raio,3));
        estilo.CornerDetail=1;
        estilo.AntiAliasing=false;
        if(borda!="") { estilo.BorderColor=new Color(borda); estilo.SetBorderWidthAll(2); }
        return estilo;
    }

    private T Colocar<T>(T c,float x,float y,float w,float h) where T:Control
    {
        pagina.AddChild(c);
        c.Position=new(x,y);
        c.Size=new(w,h);
        return c;
    }

    private Label Texto(string s,int x,int y,int w,int tam,string cor=Suave,bool centro=false)
    {
        var l=new Label{Text=s,VerticalAlignment=VerticalAlignment.Center,MouseFilter=MouseFilterEnum.Ignore,
            HorizontalAlignment=centro?HorizontalAlignment.Center:HorizontalAlignment.Left};
        l.AddThemeFontSizeOverride("font_size",tam);
        l.AddThemeColorOverride("font_color",new Color(cor));
        return Colocar(l,x,y,w,tam+12);
    }

    private void Bloco(int x,int y,int w,int h,string cor)
    {
        var p=Colocar(new Panel(),x,y,w,h);
        p.AddThemeStyleboxOverride("panel",Caixa(cor,"",14));
    }

    private static void Estilo(Button b,string fundo,string letra,string borda="")
    {
        b.AddThemeStyleboxOverride("normal",Caixa(fundo,borda));
        b.AddThemeStyleboxOverride("hover",Caixa(fundo,Tinta));
        b.AddThemeStyleboxOverride("pressed",Caixa(fundo,Verde));
        b.AddThemeStyleboxOverride("focus",new StyleBoxEmpty());
        foreach(string k in new[]{"font_color","font_hover_color","font_pressed_color","font_focus_color"})
            b.AddThemeColorOverride(k,new Color(letra));
    }

    private Button Botao(string texto,int x,int y,int largura,int altura,Action acao)
    {
        var b=new Button{Text=texto,MouseDefaultCursorShape=CursorShape.PointingHand,FocusMode=FocusModeEnum.None};
        b.AddThemeFontSizeOverride("font_size",16);
        Estilo(b,"323934",Tinta);
        b.Pressed+=()=>{nome.ReleaseFocus();acao();};
        return Colocar(b,x,y,largura,altura);
    }

    private void Escolha(string rotulo,int x,int y,string[] itens,Func<int> ler,Func<int,Aparencia> alterar)
    {
        Texto(rotulo,x,y,230,14);
        void Mudar(int d)=>Editar(alterar((ler()+d+itens.Length)%itens.Length));
        var valor=Texto("",x+38,y+35,160,17,Tinta,true);
        var menos=Botao("‹",x,y+29,38,40,()=>Mudar(-1));
        var mais=Botao("›",x+198,y+29,38,40,()=>Mudar(1));
        menos.TooltipText=rotulo+" anterior";
        mais.TooltipText=rotulo+" seguinte";
        avancos.Add(mais);
        atualizar.Add(()=>valor.Text=itens[ler()]);
    }

    private void Amostras(string rotulo,int y,Func<PaletaEspecie,string[]> obter,Func<int> ler,Func<int,Aparencia> alterar)
    {
        Texto(rotulo,596,y+5,130,15,Tinta);
        var botoes=new Button[obter(visual.Cores).Length];
        for(int i=0;i<botoes.Length;i++)
        {
            int id=i;
            var b=botoes[i]=Botao("",736+58*i,y,46,36,()=>Editar(alterar(id)));
            b.Name=rotulo+(i+1);
            atualizar.Add(()=>{
                string cor=obter(visual.Cores)[id];
                b.Text=ler()==id?"✓":"";
                Estilo(b,cor,new Color(cor).V>.45f?Fundo:Tinta,ler()==id?Tinta:"");
            });
        }
        cores.Add(botoes);
    }

    private void Selecionar(int i)
    {
        modelo=i;
        visual=Aparencia.Inicial(i,visual.Estilo);
        Atualizar();
    }

    private void MudarEstilo(EstiloVisual estilo)
    {
        if(visual.Estilo==estilo)return;
        var anterior=Aparencia.Inicial(modelo,visual.Estilo);
        var novo=Aparencia.Inicial(modelo,estilo);
        Editar(visual with {
            Estilo=estilo,
            Corte=visual.Corte==anterior.Corte?novo.Corte:visual.Corte,
            Corpo=visual.Corpo==anterior.Corpo?novo.Corpo:visual.Corpo,
            Barba=visual.Barba==anterior.Barba?novo.Barba:visual.Barba
        });
    }

    private void Editar(Aparencia a)
    {
        if(a==visual) return;
        visual=a;
        Atualizar();
    }

    private void Atualizar()
    {
        foreach(var acao in atualizar) acao();
        for(int i=0;i<abas.Count;i++)
            Estilo(abas[i],modelo==i-1?Verde:"323934",modelo==i-1?Fundo:Tinta);
        titulo.Text=modelo<0?"Criação manual":Aparencia.Modelos[modelo].Nome+
            (visual==Aparencia.Inicial(modelo,visual.Estilo)?"":"  ·  editado");
        previa?.Raiz.Free();
        previa=new Avatar(visual:visual.Montar());
        vitrine.AddChild(previa.Raiz);
        Girar(angulo);
    }

    private void Girar(float graus)
    {
        vitrine.RenderTargetUpdateMode=SubViewport.UpdateMode.Once;
        angulo=graus%360;
        previa.Raiz.RotationDegrees=new(0,angulo,0);
    }

    private void Zoom(float passo)
    {
        vitrine.RenderTargetUpdateMode=SubViewport.UpdateMode.Once;
        camera.Size=Math.Clamp(camera.Size+passo,1.65f,3.05f);
        camera.Position=new(0,1.28f-(3.05f-camera.Size)*.04f,3);
        foreach(var p in plataforma) p.Visible=camera.Size>=3.04f;
    }

    private void Manipular(InputEvent e)
    {
        if(e is InputEventMouseButton b)
        {
            if(b.ButtonIndex==MouseButton.Left) arrastando=b.Pressed;
            if(b.Pressed && b.ButtonIndex==MouseButton.WheelUp) Zoom(-.2f);
            if(b.Pressed && b.ButtonIndex==MouseButton.WheelDown) Zoom(.2f);
        }
        if(e is InputEventMouseMotion m && arrastando && m.ButtonMask.HasFlag(MouseButtonMask.Left))
            Girar(angulo+m.Relative.X*.65f);
    }

    private readonly List<ColorRect> plataforma=new();
    private void CriarVitrine()
    {
        Bloco(36,163,500,578,"19394B");
        // Camadas de montanhas em degraus atrás da prévia.
        for(int i=0;i<25;i++)
        {
            int h=(int)(55+28*Math.Cos(i*.48)+18*Math.Sin(i*.8));
            Colocar(new ColorRect{Color=new("245164")},36+i*20,559-h,20,h);
            int j=(int)(24+16*Math.Sin(i*.7));
            Colocar(new ColorRect{Color=new("296574")},36+i*20,559-j,20,j);
        }
        Colocar(new ColorRect{Color=new("143144")},36,559,500,112);
        foreach(var (y,w,c) in new[]{(592,254,"0C2433"),(582,254,"428B88"),(582,234,"64B6A3")})
            plataforma.Add(Colocar(new ColorRect{Color=new(c)},286-w/2,y,w,12));
        AddChild(vitrine);
        vitrine.AddChild(camera);
        camera.Current=true;
        var imagem=Colocar(new TextureRect{Texture=vitrine.GetTexture(),MouseDefaultCursorShape=CursorShape.Drag,
            TextureFilter=TextureFilterEnum.Nearest,ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize},36,196,500,424);
        imagem.GuiInput+=Manipular;
        titulo=Texto("",46,176,480,19,Tinta,true);
        Texto("Arraste para girar   ·   Use a roda para ampliar",46,626,480,15,Suave,true);
        Botao("↶",76,674,62,42,()=>Girar(angulo-45));
        Botao("Frente",148,674,132,42,()=>{Girar(0);Zoom(3.05f-camera.Size);});
        Botao("Perfil",290,674,132,42,()=>Girar(-90));
        Botao("↷",432,674,62,42,()=>Girar(angulo+45));
    }

    private void MontarTela()
    {
        CriarVitrine();
        int inicio=pagina.GetChildCount();
        Texto("A E T H E R W I L D",38,16,400,14,Verde);
        Texto("Crie seu personagem",36,38,680,32,Tinta);
        Texto("Estilo",664,44,100,16,Suave);
        foreach(var estilo in Enum.GetValues<EstiloVisual>())
        {
            var b=Botao(estilo.ToString(),766+(int)estilo*180,36,170,44,()=>MudarEstilo(estilo));
            atualizar.Add(()=>Estilo(b,visual.Estilo==estilo?Verde:"323934",visual.Estilo==estilo?Fundo:Tinta));
        }
        for(int i=-1;i<6;i++)
        {
            int id=i;
            abas.Add(Botao(i<0?"Manual":Aparencia.Modelos[i].Nome,36+(i+1)*156,98,144,46,()=>Selecionar(id)));
        }

        Bloco(558,163,558,578,Painel);
        Texto("Nome",590,178,100,15);
        nome.AddThemeFontSizeOverride("font_size",18);
        var campo=Caixa("121613");
        campo.ContentMarginLeft=14;
        nome.AddThemeStyleboxOverride("normal",campo);
        nome.AddThemeStyleboxOverride("focus",Caixa("00000000",Verde));
        Colocar(nome,590,207,494,44);
        nome.TextChanged+=_=>aviso.Text="";
        Escolha("Espécie",590,263,new[]{"Humano","Elfo","Anão"},()=>(int)visual.Especie,i=>visual with{Especie=(Especie)i});
        Escolha("Corpo",848,263,Enum.GetNames<CorpoVisual>(),()=>(int)visual.Corpo,i=>visual with{Corpo=(CorpoVisual)i});
        Escolha("Cabelo",590,341,["Raspado","Franja","Longo","Coque","Coque alto","Rabo alto","Trança lateral","Tranças curtas","Médio"],()=>(int)visual.Corte,i=>visual with{Corte=(Corte)i});
        Escolha("Barba",848,341,Enum.GetNames<BarbaVisual>(),()=>(int)visual.Barba,i=>visual with{Barba=(BarbaVisual)i});
        Escolha("Olhar",590,419,Enum.GetNames<Olhar>(),()=>(int)visual.Olhar,i=>visual with{Olhar=(Olhar)i});
        Escolha("Vestuário",848,419,["Túnica","Faixa","Couro","Manto","Placas","Gala"],()=>(int)visual.Roupa,i=>visual with{Roupa=(RoupaVisual)i});
        Amostras("Pele",511,p=>p.Peles,()=>visual.Pele,i=>visual with{Pele=i});
        Amostras("Cabelo",560,p=>p.Cabelos,()=>visual.Cabelo,i=>visual with{Cabelo=i});
        Amostras("Íris",609,p=>p.Olhos,()=>visual.Olhos,i=>visual with{Olhos=i});
        aviso=Texto("",590,648,490,14,Ouro);
        entrar=Botao("Escolher classe",590,678,494,46,Avancar);
        Estilo(entrar,Ouro,Fundo);
        MontarClasses(inicio);
        Atualizar();
    }

    private void Avancar()
    {
        if(mundo!=null) return;
        if(string.IsNullOrWhiteSpace(nome.Text))
        {
            aviso.Text="Digite um nome para continuar.";
            nome.GrabFocus();
            return;
        }
        aviso.Text="";
        Alternar(true);
    }

    internal Cubetuzas.Exploracao.MundoSalvo? Destino {get;set;}
    private bool CriarPerfil=>Destino.HasValue;

    private void Explorar()
    {
        if(!confirmar.Visible || mundo!=null) return;
        if(CriarPerfil)
        {
            confirmar.Disabled=true;
            Inicio.Entrar(this,new Terreno{MundoInicial=Destino,Semente=Destino!.Value.Semente,ClasseInicial=classe,VisualInicial=visual,NomeJogador=nome.Text.Trim()});
            return;
        }
        pagina.Hide();
        vitrine.RenderTargetUpdateMode=SubViewport.UpdateMode.Disabled;
        mundo=new Terreno{ClasseInicial=classe,VisualInicial=visual,NomeJogador=nome.Text.Trim()};
        AddChild(mundo);
        var hud=new CanvasLayer();
        mundo.AddChild(hud);
        var legenda=new Label{Text=mundo.NomeJogador+"    ·    "+classe+"    ·    F2  Voltar à criação",Position=new(16,48)};
        legenda.AddThemeConstantOverride("outline_size",5);
        hud.AddChild(legenda);
    }

    private void Voltar()
    {
        mundo!.Free();
        mundo=null;
        Input.MouseMode=Input.MouseModeEnum.Visible;
        pagina.Show();
        vitrine.RenderTargetUpdateMode=SubViewport.UpdateMode.Once;
    }

    public override void _Input(InputEvent e)
    {
        if(CriarPerfil && !confirmar.Disabled && e is InputEventKey {Pressed:true,Echo:false,Keycode:Key.Escape})
        {
            GetViewport().SetInputAsHandled();
            GetTree().ChangeSceneToFile("res://Inicio.tscn");
            return;
        }
        if(mundo!=null && e is InputEventKey {Pressed:true,Echo:false,Keycode:Key.F2})
        {
            GetViewport().SetInputAsHandled();
            Callable.From(Voltar).CallDeferred();
        }
    }

    private void Ajustar()
    {
        float escala=Math.Min(Size.X/1152,Size.Y/768);
        pagina.Scale=Vector2.One*escala;
        pagina.Position=(Size-pagina.Size*escala)/2;
    }

    public override void _Ready()
    {
        RenderingServer.SetDefaultClearColor(new Color(Fundo));
        MouseFilter=MouseFilterEnum.Ignore;
        pagina.Theme=MenuCedro.Tema(16);
        AddChild(pagina);
        Colocar(new ColorRect{Color=new(Fundo)},0,0,1152,768);
        MontarTela();
        Resized+=Ajustar;
        Ajustar();
        if(OS.GetCmdlineUserArgs().Contains("--validar-51k")){ValidarEstilos();return;}
        if(OS.GetCmdlineUserArgs().Contains("--gravar-23"))
        {
            nome.Text="Lia da Serra";
            Selecionar(3);
            Editar(visual with {Pele=1,Olhar=Olhar.Estreito});
            Avancar();
            Escolher(Classe.Ladino);
            Explorar();
        }
        if(OS.GetCmdlineUserArgs().Any(x=>x is "--validar-18b" or "--validar-18c")) ValidarCriacao();
    }
}
