using Godot;
using System;
using System.Linq;

public partial class Terreno
{
    private static readonly string[] nomesEstilo=["A · Original","B · Vibrante","C · Suave"];
    private static readonly string[] chavesGraficas=["msaa","sombras","distancia","cor","brilho","contato"];
    private static readonly string[][] alternativas=[
        ["Desligado","MSAA 2×","MSAA 4×","MSAA 8×"],
        ["Desligadas","24 blocos","48 blocos"],
        ["Econômica · 192","Equilibrada · 320","Alta · 512","Ultra · 768"],
        nomesEstilo,["Desligado","Ligado"],["Leve","Completo"]];
    private static readonly int[] padraoGrafico=[1,1,1,1,1,1];
    private string? arquivoGrafico;
    private Viewport.Msaa aaInicial;
    private ColorRect? menuGrafico;
    private bool recapturar;
    private readonly OptionButton[] seletores=new OptionButton[6];
    private Button aplicarGrafico=null!, restaurarGrafico=null!;
    private Label mensagemGrafica=null!;

    private int[] ValoresGraficos()=>[(int)GetViewport().Msaa3D,alcanceSol,vistaAtual,estilo,
        brilhoAtivo?1:0,contatoAtivo?1:0];

    private void PrepararGraficos(string[] args)
    {
        if(!luzVibrante || Automatico || horizonte==null)return;
        aaInicial=GetViewport().Msaa3D;
        if(args.Contains("--validar-24n"))
            arquivoGrafico="res://testes/etapa-24n/graficos.cfg";
        else if(!args.Any(a=>a.StartsWith("--validar-") || a=="--teste") && !Teste23)
            arquivoGrafico="user://graficos.cfg";
        if(arquivoGrafico==null)
        {
            if(args.Contains("--validar-24g"))GetViewport().Msaa3D=(Viewport.Msaa)padraoGrafico[0];
            return;
        }
        using var cfg=new ConfigFile();
        var dados=(int[])padraoGrafico.Clone();
        if(cfg.Load(arquivoGrafico)==Error.Ok)
        {
            for(int i=0;i<dados.Length;i++)
            {
                var v=cfg.GetValue("video",chavesGraficas[i],dados[i]);
                if(v.VariantType==Variant.Type.Int && v.AsInt64()>=0 && v.AsInt64()<alternativas[i].Length)
                    dados[i]=v.AsInt32();
            }
        }
        UsarGraficos(dados);
    }

    private void UsarGraficos(int[] g)
    {
        GetViewport().Msaa3D=(Viewport.Msaa)g[0];
        if(alcanceSol!=g[1])Sombras(g[1]);
        if(vistaAtual!=g[2]){vistaAtual=g[2]; ConfigurarVista();}
        brilhoAtivo=g[4]!=0;
        Previa(g[3]);
        if(contatoAtivo!=(g[5]!=0))AlternarContato();
    }

    private bool GravarGraficos(int[] valores)
    {
        if(arquivoGrafico==null)return true;
        using var cfg=new ConfigFile();
        for(int i=0;i<valores.Length;i++)cfg.SetValue("video",chavesGraficas[i],valores[i]);
        return cfg.Save(arquivoGrafico)==Error.Ok;
    }

    private void SelecionarGraficos(int[] valores)
    {
        for(int i=0;i<seletores.Length;i++)seletores[i].Select(valores[i]);
        AtualizarCampos();
    }

    private void AtualizarCampos()
    {
        seletores[4].Disabled=seletores[3].Selected==0;
        mensagemGrafica.Text=seletores[4].Disabled?"O estilo Original não usa brilho seletivo.":"Aplicar salva as opções para as próximas sessões.";
    }

    private void CriarMenuGrafico()
    {
        menuGrafico=new ColorRect{Color=new Color("081727aa")};
        camada.AddChild(menuGrafico);
        menuGrafico.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var centro=new CenterContainer();
        menuGrafico.AddChild(centro);
        centro.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var painel=new PanelContainer();
        centro.AddChild(painel);
        painel.AddThemeStyleboxOverride("panel",new StyleBoxFlat{
            BgColor=new Color("112339"),BorderColor=new Color("438d90"),BorderWidthTop=3,
            CornerRadiusTopLeft=12,CornerRadiusTopRight=12,CornerRadiusBottomLeft=12,CornerRadiusBottomRight=12,
            ContentMarginLeft=26,ContentMarginRight=26,ContentMarginTop=20,ContentMarginBottom=22});
        var coluna=new VBoxContainer();
        painel.AddChild(coluna);
        coluna.AddThemeConstantOverride("separation",11);
        var titulo=new Label{Text="Configurações gráficas"};
        titulo.AddThemeFontSizeOverride("font_size",24);
        titulo.AddThemeColorOverride("font_color",new Color("ffdc94"));
        coluna.AddChild(titulo);
        var grade=new GridContainer{Columns=2};
        grade.AddThemeConstantOverride("h_separation",36);
        grade.AddThemeConstantOverride("v_separation",8);
        coluna.AddChild(grade);
        string[] nomes=["Antisserrilhamento","Sombras solares","Distância de visão","Estilo de cor","Brilho seletivo","Sombras de contato"];
        for(int i=0;i<nomes.Length;i++)
        {
            grade.AddChild(new Label{Text=nomes[i]});
            var campo=new OptionButton{CustomMinimumSize=new Vector2(224,36)};
            foreach(string item in alternativas[i])campo.AddItem(item);
            grade.AddChild(campo);
            seletores[i]=campo;
        }
        seletores[3].ItemSelected+=_=>AtualizarCampos();
        mensagemGrafica=new Label();
        mensagemGrafica.AddThemeColorOverride("font_color",new Color("aadad9"));
        coluna.AddChild(mensagemGrafica);
        var botoes=new HBoxContainer();
        coluna.AddChild(botoes);
        Button Botao(string texto,Action acao)
        {
            var botao=new Button{Text=texto,CustomMinimumSize=new Vector2(0,38),
                SizeFlagsHorizontal=Control.SizeFlags.ExpandFill};
            botao.Pressed+=acao;
            botoes.AddChild(botao);
            return botao;
        }
        restaurarGrafico=Botao("Padrões",()=>SelecionarGraficos(padraoGrafico));
        Botao("Cancelar",FecharGraficos);
        aplicarGrafico=Botao("Aplicar",()=>{
            var dados=seletores.Select(s=>s.Selected).ToArray();
            if(!GravarGraficos(dados)){mensagemGrafica.Text="Falha ao salvar as opções.";return;}
            UsarGraficos(dados);
            FecharGraficos();
        });
        aplicarGrafico.AddThemeColorOverride("font_color",new Color("ffdc94"));
    }

    private void AbrirGraficos()
    {
        if(menuGrafico==null)CriarMenuGrafico();
        recapturar=Input.MouseMode==Input.MouseModeEnum.Captured;
        salto=false;
        Capturar(false);
        ajuda.Hide();
        SelecionarGraficos(ValoresGraficos());
        menuGrafico!.Show();
        seletores[0].GrabFocus();
    }

    private void FecharGraficos()
    {
        menuGrafico!.Hide();
        Capturar(recapturar);
        ajuda.Show();
    }
}
