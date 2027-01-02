using System;
using System.IO;
using System.Linq;
using Cubetuzas.Exploracao;
using Godot;
using static MenuCedro;

public partial class Inicio : Control
{
    internal static string Pasta=>ProjectSettings.GlobalizePath("user://perfis");
    private readonly Control pagina=new(){Size=new(960,640)};
    private readonly VBoxContainer lista=new(){CustomMinimumSize=new(444,0)};
    private readonly Label aviso=new(){Position=new(52,565),Size=new(852,64),AutowrapMode=TextServer.AutowrapMode.WordSmart};
    private readonly Label ficha=new(){HorizontalAlignment=HorizontalAlignment.Center,Position=new(540,391),Size=new(360,80)};
    private readonly Control vitrine=new(){Position=new(580,105)};
    private readonly Button mundos=new(){Text="Mundos",Disabled=true};
    private readonly System.Collections.Generic.Dictionary<Guid,MundoSalvo> catalogo=new();
    private readonly Button jogar=new(){Text="Continuar",Disabled=true};
    private string? escolhido;
    private bool recuperar,saindo;

    internal static void Entrar(Node origem,Terreno terreno)
    {
        terreno.UsaPerfil=!terreno.Desenvolvedor;
        Callable.From(()=>{
            var arvore=origem.GetTree();
            arvore.Root.RemoveChild(origem);
            origem.QueueFree();
            arvore.Root.AddChild(terreno);
            arvore.CurrentScene=terreno;
        }).CallDeferred();
    }

    private void Ajustar()
    {
        float escala=Math.Min(Size.X/960,Size.Y/640);
        pagina.Scale=Vector2.One*escala;
        pagina.Position=(Size-pagina.Size*escala)/2;
        if(painelMundos!=null)
        {
            painelMundos.Scale=pagina.Scale;
            painelMundos.Position=pagina.Position;
        }
    }

    private void Por(Control item,int x,int y,int w,int h)
    {
        pagina.AddChild(item);
        item.Position=new(x,y);
        item.Size=new(w,h);
    }

    public override void _Ready()
    {
        if(OS.IsDebugBuild() && OS.GetCmdlineUserArgs().Length>0)
        {
            Callable.From(()=>GetTree().ChangeSceneToFile("res://Terreno.tscn")).CallDeferred();
            return;
        }
        Input.MouseMode=Input.MouseModeEnum.Visible;
        Theme=Tema(18);
        AddChild(new ColorRect{Color=new(Fundo),AnchorRight=1,AnchorBottom=1});
        AddChild(pagina);
        Resized+=Ajustar;
        Ajustar();
        var titulo=new Label{Text="Aetherwild"};
        titulo.AddThemeFontSizeOverride("font_size",40);
        titulo.AddThemeColorOverride("font_color",new Color(Destaque));
        Por(titulo,52,24,460,60);
        if(OS.IsDebugBuild())
        {
            var treino=new Button{Text="Desenvolvedor",TooltipText="Treino na seed 42 com salvamento separado"};
            Por(treino,666,34,234,44);
            treino.Pressed+=()=>{
                if(saindo)return;
                saindo=true;
                Entrar(this,new Terreno{Desenvolvedor=true,AtalhosDeTeste=true,Semente=42,
                    ClasseInicial=Cubetuzas.Figuras.Classe.Aventureiro,NomeJogador="Treino",
                    VisualInicial=Cubetuzas.Figuras.Aparencia.Modelos[0].Visual});
            };
        }
        Por(new Label{Text="PERSONAGENS     /     Última sessão"},52,112,470,36);
        var scroll=new ScrollContainer{HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};
        Por(scroll,52,162,468,298);
        scroll.AddChild(lista);
        Por(new ColorRect{Color=new(Superficie)},540,100,360,360);
        pagina.AddChild(vitrine);
        pagina.AddChild(ficha);
        pagina.AddChild(aviso);
        var novo=new Button{Text="Nova partida"};
        Por(novo,52,484,292,56);
        novo.Pressed+=()=>EscolherMundo(true);
        Por(mundos,540,484,154,56);
        mundos.Pressed+=()=>EscolherMundo(false);
        var sair=new Button{Text="Sair"};
        Por(sair,358,484,148,56);
        sair.Pressed+=()=>GetTree().Quit();
        Por(jogar,704,484,196,56);
        Principal(jogar);
        jogar.Pressed+=Continuar;
        try
        {
            Directory.CreateDirectory(Pasta);
            try {Perfis.Importar(Pasta,ProjectSettings.GlobalizePath("user://partida.json"));}
            catch(Exception ex){aviso.Text="Original preservado. Falha ao importar. "+ex.Message;}
            var arquivos=Directory.GetFiles(Pasta,"*.perfil").Concat(
                Directory.GetFiles(Pasta,"*.perfil.bak").Select(p=>p[..^4])).Distinct()
                .OrderByDescending(File.GetLastWriteTimeUtc);
            var grupo=new ButtonGroup();
            foreach(string arquivo in arquivos)
            {
                bool copia=false;
                Partida dados;
                try {dados=Perfis.Conferir(arquivo);}
                catch(Exception)
                {
                    copia=true;
                    try {dados=Perfis.Conferir(arquivo,true);}
                    catch(Exception)
                    {
                        lista.AddChild(new Button{Text="Indisponível   ·   "+Path.GetFileName(arquivo),Disabled=true,ClipText=true});
                        continue;
                    }
                }
                catalogo.TryAdd(dados.Mundo.Id,dados.Mundo);
                foreach(var local in dados.Viagens?.Outros??[])catalogo.TryAdd(local.Mundo.Id,local.Mundo);
                var xp=new Progressao();
                xp.Receber(dados.Experiencia);
                string nome=string.IsNullOrWhiteSpace(dados.Nome)?"Viajante":dados.Nome;
                string data=File.GetLastWriteTime(copia?arquivo+".bak":arquivo).ToString("dd/MM/yyyy   HH:mm");
                var b=new Button{Text=$"{nome}    ·    Nv. {xp.Nivel}    ·    {dados.Classe?.ToString()??"Livre"}\n{data}    ·    {(copia?"Recuperar cópia":dados.Id.ToString("N")[..6])}",
                    ToggleMode=true,ButtonGroup=grupo,Alignment=HorizontalAlignment.Left,ClipText=true,CustomMinimumSize=new(0,72)};
                lista.AddChild(b);
                void Selecionar()
                {
                    escolhido=arquivo;
                    recuperar=copia;
                    mundos.Disabled=copia;
                    jogar.Disabled=false;
                    jogar.Text=copia?"Recuperar cópia":"Continuar";
                    ficha.Text=$"Semente {dados.Semente}   ·   Geração {dados.Gerador}\nPartida {dados.Id.ToString("N")[..8]}";
                    foreach(Node n in vitrine.GetChildren())n.QueueFree();
                    var avatar=new Avatar(visual:dados.Visual?.Montar());
                    avatar.Raiz.RotationDegrees=new(0,18,0);
                    Terreno.ExporModelo(vitrine,avatar.Raiz,new(280,280),2.35f,.95f,true);
                    if(copia)aviso.Text="Falha na leitura. Recupere a cópia anterior para continuar. O arquivo danificado será preservado.";
                    else if(aviso.Text.StartsWith("Falha na leitura"))aviso.Text="";
                }
                b.Pressed+=Selecionar;
                if(escolhido==null){b.ButtonPressed=true;Selecionar();}
            }
            if(escolhido==null && aviso.Text=="")aviso.Text=lista.GetChildCount()==0?
                "Sua primeira jornada começa em Nova partida.":"Arquivos ilegíveis preservados. Nenhuma cópia válida.";
        }
        catch(Exception ex){aviso.Text="Falha ao abrir perfis. "+ex.Message;novo.Disabled=true;}
    }

    private void Continuar()
    {
        if(escolhido==null || saindo)return;
        try
        {
            if(recuperar)
            {
                Perfis.Recuperar(escolhido);
                GetTree().ReloadCurrentScene();
                return;
            }
            var dados=Perfis.Conferir(escolhido);
            File.SetLastWriteTimeUtc(escolhido,DateTime.UtcNow);
            saindo=true;
            Entrar(this,new Terreno{Selecionada=dados});
        }
        catch(Exception ex){aviso.Text="Falha ao abrir a partida. "+ex.Message;}
    }
}
