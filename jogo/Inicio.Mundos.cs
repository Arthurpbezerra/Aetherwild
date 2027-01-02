using System;
using System.Globalization;
using System.Linq;
using Godot;
using Cubetuzas.Exploracao;
using static MenuCedro;

public partial class Inicio
{
    private Control? painelMundos;

    private void VoltarAosPerfis()
    {
        painelMundos?.QueueFree();
        painelMundos=null;
        pagina.Show();
    }

    public override void _UnhandledKeyInput(InputEvent e)
    {
        if(!saindo && painelMundos!=null && e is InputEventKey {Pressed:true,Echo:false,Keycode:Key.Escape})
            VoltarAosPerfis();
    }

    private void EscolherMundo(bool novo)
    {
        if(saindo || painelMundos!=null)return;
        Partida? perfil;
        try {perfil=novo?null:Perfis.Conferir(escolhido!);}
        catch(Exception ex){aviso.Text=ex.Message;return;}
        pagina.Hide();
        var painel=painelMundos=new Control{Size=pagina.Size};
        AddChild(painel);
        Ajustar();
        void Colocar(Control item,int x,int y,int w,int h)
        {
            painel.AddChild(item);
            item.Position=new(x,y);
            item.Size=new(w,h);
        }
        var titulo=new Label{Text=novo?"Mundos   /   Novo personagem":"Mundos   /   "+perfil!.Nome,ClipText=true};
        titulo.AddThemeFontSizeOverride("font_size",30);
        titulo.AddThemeColorOverride("font_color",new Color(Destaque));
        Colocar(titulo,42,26,710,52);
        var voltar=new Button{Text="Voltar   Esc"};
        voltar.Pressed+=VoltarAosPerfis;
        Colocar(voltar,760,28,158,48);
        Colocar(new Label{Text="MUNDOS SALVOS"},42,113,470,32);
        var scroll=new ScrollContainer{HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};
        Colocar(scroll,42,159,470,355);
        var linhas=new VBoxContainer{CustomMinimumSize=new(444,0)};
        scroll.AddChild(linhas);
        Colocar(new ColorRect{Color=new(Superficie)},536,108,382,406);
        var modo=new Label();
        modo.AddThemeColorOverride("font_color",new Color(Ativo));
        Colocar(modo,560,132,340,36);
        var gerador=new Label();
        Colocar(gerador,560,183,330,38);
        var campo=new LineEdit{PlaceholderText="Digite a semente",Alignment=HorizontalAlignment.Center};
        Colocar(campo,560,230,334,50);
        var sortear=new Button{Text="Sortear"};
        Colocar(sortear,560,298,146,45);
        var copiar=new Button{Text="Copiar dados"};
        Colocar(copiar,714,298,180,45);
        var criar=new Button{Text="+ Novo mundo"};
        Colocar(criar,42,526,446,54);
        var mensagem=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart};
        Colocar(mensagem,536,526,382,106);
        var viajar=new Button();
        Colocar(viajar,560,426,334,60);
        Principal(viajar);
        var dica=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart};
        Colocar(dica,560,353,334,68);
        MundoSalvo? destino=null;
        var grupo=new ButtonGroup();
        void Selecionar(MundoSalvo? mundo)
        {
            destino=mundo;
            mensagem.Text="";
            modo.Text=mundo is {} m?"Mundo  "+m.Id.ToString("N")[..8]:"Novo mundo";
            gerador.Text="Semente   ·   Gerador "+(mundo?.Gerador??Partida.VersaoGerador);
            campo.Editable=sortear.Visible=!mundo.HasValue;
            campo.Text=(mundo?.Semente??(int)Random.Shared.NextInt64(int.MinValue,1L+int.MaxValue)).ToString(CultureInfo.InvariantCulture);
            viajar.Text=novo?"Criar personagem":mundo.HasValue?"Entrar":"Criar e entrar";
            dica.Text=mundo.HasValue?"Progresso individual por personagem.":"Mesma semente e versão recriam a geografia.";
            if(mundo==null && grupo.GetPressedButton() is {} marcado)marcado.ButtonPressed=false;
        }
        foreach(var m in catalogo.Values.OrderByDescending(m=>m==perfil?.Mundo))
        {
            string estado=m==perfil?.Mundo?"Atual":perfil?.Viagens?.Outros.Any(l=>l.Mundo==m)==true?"Visitado":"Inexplorado";
            var linha=new Button{Text=$"{m.Id.ToString("N")[..8]}    ·    {estado}\nSemente {m.Semente}   ·   Gerador {m.Gerador}",
                Alignment=HorizontalAlignment.Left,ButtonGroup=grupo,ToggleMode=true,CustomMinimumSize=new(0,76)};
            linha.Pressed+=()=>Selecionar(m);
            linhas.AddChild(linha);
            if(m==perfil?.Mundo)linha.ButtonPressed=true;
        }
        if(catalogo.Count==0)linhas.AddChild(new Label{Text="Crie seu primeiro mundo ao lado."});
        Selecionar(perfil?.Mundo);
        criar.Pressed+=()=>Selecionar(null);
        sortear.Pressed+=()=>Selecionar(null);
        bool Ler(out int seed)
        {
            if(MundoSalvo.Interpretar(campo.Text,out seed))return true;
            mensagem.Text=campo.Text.Contains("gerador")?"Dados inválidos ou gerador incompatível.":
                "Use um inteiro de -2147483648 a 2147483647.";
            return false;
        }
        copiar.Pressed+=()=>{
            if(!Ler(out int seed))return;
            DisplayServer.ClipboardSet($"{seed} · gerador {destino?.Gerador??Partida.VersaoGerador}");
            mensagem.Text="Semente e versão copiadas.";
        };
        viajar.Pressed+=()=>{
            if(saindo || !Ler(out int seed))return;
            try
            {
                var m=destino??new MundoSalvo(Guid.NewGuid(),seed,Partida.VersaoGerador);
                if(perfil==null)
                {
                    m.ValidarInicio();
                    var criacao=GD.Load<PackedScene>("res://Criacao.tscn").Instantiate<Criacao>();
                    criacao.Destino=m;
                    var tree=GetTree();
                    tree.Root.AddChild(criacao);
                    tree.CurrentScene=criacao;
                    QueueFree();
                }
                else
                {
                    var dados=perfil.Viajar(m);
                    if(m!=perfil.Mundo)dados.Gravar(escolhido!,perfil.Id);
                    Entrar(this,new Terreno{Selecionada=dados});
                }
                saindo=true;
            }
            catch(Exception ex){mensagem.Text="Não foi possível entrar. "+ex.Message;}
        };
    }
}
