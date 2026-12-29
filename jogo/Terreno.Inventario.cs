using Godot;
using System;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;

public partial class Terreno
{
    internal Inventario Bolsa {get;}=new();
    private readonly ColorRect cortina=new(){Visible=false};
    private readonly Label armas=new(),avisoBolsa=new();
    private readonly Label[] contadores=[new(),new()];
    private readonly Button fecharBolsa=new(){Text="Voltar   ·   I / Esc",CustomMinimumSize=new(0,42)};
    private readonly Button[] consumir=[new(),new()];
    private bool BolsaAberta=>cortina.Visible;

    private void PrepararBolsa()
    {
        camada.AddChild(cortina);
        var painel=MenuCedro.Abrir(cortina);
        var conteudo=new HBoxContainer();
        conteudo.AddThemeConstantOverride("separation",18);
        painel.AddChild(conteudo);
        var coluna=new VBoxContainer{CustomMinimumSize=new(464,0)};
        conteudo.AddChild(coluna);
        PrepararAtributos(conteudo);
        coluna.AddThemeConstantOverride("separation",14);
        void Texto(Label l,string s,int tamanho,string cor)
        {
            l.Text=s;
            l.AddThemeFontSizeOverride("font_size",tamanho);
            l.AddThemeColorOverride("font_color",new Color(cor));
            coluna.AddChild(l);
        }
        Texto(new(),"Inventário",36,MenuCedro.Destaque);
        armas.AutowrapMode=avisoBolsa.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        avisoBolsa.CustomMinimumSize=new(448,44);
        if(NomeJogador.Length>0)
            Texto(new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart},NomeJogador,20,MenuCedro.Texto);
        Texto(new(),"EQUIPAMENTO   ·   "+(ClasseInicial?.ToString()??"Exploração livre"),18,MenuCedro.Ativo);
        Texto(armas,"",22,MenuCedro.Texto);
        coluna.AddChild(new HSeparator());
        Texto(new(),"RECURSOS",18,MenuCedro.Ativo);
        foreach(var tipo in Enum.GetValues<Recurso>())
        {
            var linha=new HBoxContainer();
            var item=new PanelContainer();
            item.AddThemeStyleboxOverride("panel",MenuCedro.Caixa(MenuCedro.Superficie,10,8));
            coluna.AddChild(item);
            item.AddChild(linha);
            linha.AddThemeConstantOverride("separation",12);
            linha.AddChild(MenuCedro.Icone(tipo==Recurso.Fruta));
            var l=contadores[(int)tipo];
            l.VerticalAlignment=VerticalAlignment.Center;
            l.SizeFlagsHorizontal=Control.SizeFlags.ExpandFill;
            linha.AddChild(l);
            var b=consumir[(int)tipo];
            b.Text="Consumir 1";
            b.CustomMinimumSize=new(140,38);
            linha.AddChild(b);
            b.Pressed+=()=>{
                if(BolsaAberta && Bolsa.Consumir(tipo)) AtualizarBolsa($"Você consumiu 1 unidade de {tipo.ToString().ToLowerInvariant()}.");
            };
        }
        Texto(avisoBolsa,"",18,MenuCedro.Secundario);
        var salvar=new Button{Text="Salvar partida    ·    P",CustomMinimumSize=new(0,40)};
        var acoes=new HBoxContainer();
        coluna.AddChild(acoes);
        acoes.AddThemeConstantOverride("separation",10);
        acoes.AddChild(fecharBolsa);
        acoes.AddChild(salvar);
        fecharBolsa.SizeFlagsHorizontal=salvar.SizeFlagsHorizontal=Control.SizeFlags.ExpandFill;
        MenuCedro.Principal(salvar);
        salvar.Pressed+=SalvarPartida;
        fecharBolsa.Pressed+=()=>AbrirBolsa(false);
    }

    private void AtualizarBolsa(string aviso)
    {
        armas.Text="Mãos livres";
        if(Bolsa.Equipado is {} e)
        {
            armas.Text=$"{e.Direita}  × {Bolsa.Quantidade(e.Direita)}";
            if(e.Esquerda is {} outro && outro!=e.Direita) armas.Text+=$"     ·     {outro}  × 1";
        }
        foreach(var tipo in Enum.GetValues<Recurso>())
        {
            int n=Bolsa.Quantidade(tipo);
            contadores[(int)tipo].Text=$"{tipo}     {n} / {Inventario.Limite}";
            var botao=consumir[(int)tipo];
            if(n==0 && botao.HasFocus())fecharBolsa.GrabFocus();
            botao.Disabled=n==0;
        }
        avisoBolsa.Text=aviso;
    }

    private void AbrirBolsa(bool abrir)
    {
        salto=false;
        cortina.Visible=abrir;
        ajuda.Visible=!abrir;
        if(abrir)
        {
            Input.MouseMode=Input.MouseModeEnum.Visible;
            previaPontos=investidos;
            ExibirAtributos();
            AtualizarBolsa("Use F em arbustos ou tufos de grama para coletar.");
            fecharBolsa.GrabFocus();
            AtualizarInteracao(0);
        }
        else Capturar(true);
    }

    private void Coletar()
    {
        if(!PodeExaminar) return;
        if(Selecionar() is not {} alvo || Fonte.Localizar(Mundo,alvo) is not {} fonte)
            leitura.Text="Mire em um arbusto ou tufo de grama próximo";
        else if(Bolsa.Colher(fonte))
        {
            AtualizarPlanta(fonte);
            leitura.Text=$"+1 {fonte.Tipo}    ·    Total {Bolsa.Quantidade(fonte.Tipo)}    ·    I  Inventário";
        }
        else leitura.Text=Bolsa.Colhida(fonte)?"Planta já colhida":"Limite atingido    ·    I  Inventário";
        duracao=2.5f;
        AtualizarInteracao(0);
    }
}
