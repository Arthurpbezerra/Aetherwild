using Godot;
using Cubetuzas.Exploracao;
using System;
using System.Linq;

public partial class Terreno
{
    private static readonly string[] nomesEstilo=["A · Original","B · Vibrante","C · Suave"];
    private static readonly string[] chavesGraficas=["msaa","sombras","distancia","cor","brilho","contato"];
    private static readonly string[][] alternativas=[
        ["Desligado","MSAA 2×","MSAA 4×","MSAA 8×"],
        ["Desligadas","24 blocos","48 blocos"],
        ["Econômica · 64 / 192","Equilibrada · 96 / 320","Alta · 160 / 512","Ultra · 224 / 768"],
        nomesEstilo,["Desligado","Ligado"],["Leve","Completo"]];
    // A cor é uma preferência artística, independente do orçamento gráfico.
    private static readonly int[][] niveisGraficos=[
        [0,0,0,1,0,0], [1,1,1,1,1,1], [2,2,2,1,1,1], [3,2,3,1,1,1]];
    private static readonly string[] nomesQualidade=["Baixo","Médio","Alto","Ultra"];
    private static int[] padraoGrafico=>niveisGraficos[1];
    private OptionButton qualidade=null!;

    private static int IdentificarQualidade(int[] dados)=>
        Array.FindIndex(niveisGraficos,p=>p[0]==dados[0] && p[1]==dados[1] &&
            p[2]==dados[2] && p[4]==dados[4] && p[5]==dados[5]);

    private void EscolherQualidade(int indice)
    {
        int cor=seletores[3].Selected;
        SelecionarGraficos(niveisGraficos[indice]);
        seletores[3].Select(cor);
        AtualizarCampos();
    }
    private string? arquivoGrafico;
    private Viewport.Msaa aaInicial;
    private ColorRect? menuGrafico;
    private bool recapturar;
    private readonly OptionButton[] seletores=new OptionButton[6];
    private Button aplicarGrafico=null!, restaurarGrafico=null!;
    private Label mensagemGrafica=null!;
    private bool exibirPonto;
    private Assistencia assistencia;
    private OptionButton pontoMenu=null!,assistenciaMenu=null!;
    private static readonly string[] modosMira=Enum.GetNames<Assistencia>();

    private int[] ValoresGraficos()=>[(int)GetViewport().Msaa3D,alcanceSol,vistaAtual,estilo,
        brilhoAtivo?1:0,contatoAtivo?1:0];

    private void PrepararGraficos(string[] args)
    {
        if(!luzVibrante || Automatico || horizonte==null)return;
        aaInicial=GetViewport().Msaa3D;
        if(Ensaio24v)arquivoGrafico=Pasta24v+(args.Contains("--validar-24t")?"alcances.cfg":"graficos.cfg");
        else if(args.Contains("--validar-24t"))arquivoGrafico="res://testes/etapa-24t/graficos.cfg";
        else if(args.Contains("--validar-24o") || args.Contains("--24o"))arquivoGrafico="res://testes/etapa-24o/graficos.cfg";
        else if(args.Contains("--validar-24n"))
            arquivoGrafico="res://testes/etapa-24n/graficos.cfg";
        else if(!args.Any(a=>a.StartsWith("--validar-") || a=="--teste") && !Teste23)
            arquivoGrafico="user://graficos.cfg";
        if(arquivoGrafico==null)
        {
            if(args.Contains("--validar-24g"))
            {
                if(args.Contains("--baixo-24o"))UsarGraficos(niveisGraficos[0]);
                else GetViewport().Msaa3D=(Viewport.Msaa)padraoGrafico[0];
            }
            return;
        }
        using var cfg=new ConfigFile();
        var dados=(int[])padraoGrafico.Clone();
        if(cfg.Load(arquivoGrafico)==Error.Ok)
        {
            var ponto=cfg.GetValue("interface","ponto",false);
            exibirPonto=ponto.VariantType==Variant.Type.Bool && ponto.AsBool();
            var nivel=cfg.GetValue("interface","assistencia",0);
            if(nivel.VariantType==Variant.Type.Int && nivel.AsInt64()>=0 && nivel.AsInt64()<modosMira.Length)
                assistencia=(Assistencia)nivel.AsInt32();
            for(int i=0;i<dados.Length;i++)
            {
                var v=cfg.GetValue("video",chavesGraficas[i],dados[i]);
                if(v.VariantType==Variant.Type.Int && v.AsInt64()>=0 && v.AsInt64()<alternativas[i].Length)
                    dados[i]=v.AsInt32();
            }
        }
        UsarGraficos(dados);
        if(Ensaio24v && args.Contains("--retomar-24"))
        {
            Verificar(ValoresGraficos().SequenceEqual(niveisGraficos[3]),"Persistência Ultra");
            GD.Print("PASS Ultra reaberto");
        }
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

    private bool GravarGraficos(int[] valores,bool? ponto=null,Assistencia? nivel=null)
    {
        if(arquivoGrafico==null)return true;
        using var cfg=new ConfigFile();
        for(int i=0;i<valores.Length;i++)cfg.SetValue("video",chavesGraficas[i],valores[i]);
        cfg.SetValue("interface","ponto",ponto??exibirPonto);
        cfg.SetValue("interface","assistencia",(int)(nivel??assistencia));
        return cfg.Save(arquivoGrafico)==Error.Ok;
    }

    private void SelecionarGraficos(int[] valores)
    {
        for(int i=0;i<seletores.Length;i++)seletores[i].Select(valores[i]);
        AtualizarCampos();
    }

    private void AtualizarCampos()
    {
        int nivel=IdentificarQualidade(seletores.Select(s=>s.Selected).ToArray());
        qualidade.Select(nivel<0?4:nivel);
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
        coluna.AddThemeConstantOverride("separation",6);
        var titulo=new Label{Text="Gráficos e mira"};
        titulo.AddThemeFontSizeOverride("font_size",24);
        titulo.AddThemeColorOverride("font_color",new Color("ffdc94"));
        coluna.AddChild(titulo);
        var grade=new GridContainer{Columns=2};
        grade.AddThemeConstantOverride("h_separation",36);
        grade.AddThemeConstantOverride("v_separation",4);
        coluna.AddChild(grade);
        grade.AddChild(new Label{Text="Qualidade"});
        qualidade=new OptionButton{CustomMinimumSize=new Vector2(224,36)};
        foreach(string nivel in nomesQualidade)qualidade.AddItem(nivel);
        qualidade.AddItem("Personalizado");
        qualidade.SetItemDisabled(4,true);
        qualidade.ItemSelected+=i=>EscolherQualidade((int)i);
        grade.AddChild(qualidade);
        string[] nomes=["Antisserrilhamento","Sombras solares","Detalhe / horizonte","Estilo de cor","Brilho seletivo","Sombras de contato"];
        for(int i=0;i<nomes.Length;i++)
        {
            grade.AddChild(new Label{Text=nomes[i]});
            var campo=new OptionButton{CustomMinimumSize=new Vector2(224,36)};
            foreach(string item in alternativas[i])campo.AddItem(item);
            grade.AddChild(campo);
            seletores[i]=campo;
        }
        foreach(var campo in seletores)campo.ItemSelected+=_=>AtualizarCampos();
        // Independentes da qualidade gráfica, inclusive ao alternar perfis.
        grade.AddChild(new Label{Text="Ponto de interação"});
        pontoMenu=new();
        assistenciaMenu=new();
        pontoMenu.AddItem("Oculto");
        pontoMenu.AddItem("Visível");
        grade.AddChild(pontoMenu);
        grade.AddChild(new Label{Text="Assistência de mira"});
        foreach(string nome in modosMira)assistenciaMenu.AddItem(nome);
        grade.AddChild(assistenciaMenu);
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
        restaurarGrafico=Botao("Padrões",()=>{
            SelecionarGraficos(padraoGrafico);
            pontoMenu.Select(0);
            assistenciaMenu.Select(0);
        });
        Botao("Cancelar",FecharGraficos);
        aplicarGrafico=Botao("Aplicar",()=>{
            var dados=seletores.Select(s=>s.Selected).ToArray();
            bool ponto=pontoMenu.Selected==1;
            var nivel=(Assistencia)assistenciaMenu.Selected;
            if(!GravarGraficos(dados,ponto,nivel)){mensagemGrafica.Text="Falha ao salvar as opções.";return;}
            exibirPonto=ponto;
            DefinirAssistencia(nivel);
            bool mudouDistancia=vistaAtual!=dados[2];
            UsarGraficos(dados);
            FecharGraficos();
            if(mudouDistancia)AvisarAlcance();
        });
        aplicarGrafico.AddThemeColorOverride("font_color",new Color("ffdc94"));
    }

    private void AvisarAlcance()=>AvisoPartida(
        $"{perfis[vistaAtual]} · detalhe {raiosDetalhe[vistaAtual]} · horizonte {alcancesVista[vistaAtual]}");

    private void AbrirGraficos()
    {
        if(menuGrafico==null)CriarMenuGrafico();
        recapturar=Input.MouseMode==Input.MouseModeEnum.Captured;
        salto=false;
        Capturar(false);
        ajuda.Hide();
        SelecionarGraficos(ValoresGraficos());
        pontoMenu.Select(exibirPonto?1:0);
        assistenciaMenu.Select((int)assistencia);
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
