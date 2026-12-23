using Godot;
using System;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;

public partial class Terreno
{
    internal Inventario Bolsa {get;}=new();
    private readonly ColorRect cortina=new(){Color=new Color("06122099"),Visible=false};
    private readonly Label armas=new(),avisoBolsa=new();
    private readonly Label[] contadores=[new(),new()];
    private readonly Button[] consumir=[new(),new()];
    private bool BolsaAberta=>cortina.Visible;

    private void PrepararBolsa()
    {
        camada.AddChild(cortina);
        cortina.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var painel=new PanelContainer{CustomMinimumSize=new(480,0)};
        var centro=new CenterContainer();
        cortina.AddChild(centro);
        centro.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        centro.AddChild(painel);
        var fundo=new StyleBoxFlat{BgColor=new Color("102235")};
        fundo.SetCornerRadiusAll(14);
        fundo.SetContentMarginAll(26);
        painel.AddThemeStyleboxOverride("panel",fundo);
        var coluna=new VBoxContainer();
        painel.AddChild(coluna);
        coluna.AddThemeConstantOverride("separation",14);
        void Texto(Label l,string s,int tamanho,string cor)
        {
            l.Text=s;
            l.AddThemeFontSizeOverride("font_size",tamanho);
            l.AddThemeColorOverride("font_color",new Color(cor));
            coluna.AddChild(l);
        }
        Texto(new(),"Inventário",28,"FFCF75");
        if(NomeJogador.Length>0) Texto(new(),NomeJogador,18,"F4F6EE");
        Texto(new(),"EQUIPAMENTO   ·   "+(ClasseInicial?.ToString()??"Exploração livre"),15,"6AE3CB");
        Texto(armas,"",18,"F4F6EE");
        coluna.AddChild(new HSeparator());
        Texto(new(),"RECURSOS",15,"6AE3CB");
        foreach(var tipo in Enum.GetValues<Recurso>())
        {
            var linha=new HBoxContainer();
            coluna.AddChild(linha);
            var l=contadores[(int)tipo];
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
        Texto(avisoBolsa,"",15,"B6CADA");
        var salvar=new Button{Text="Salvar partida    ·    P",CustomMinimumSize=new(0,40)};
        coluna.AddChild(salvar);
        salvar.Pressed+=SalvarPartida;
        var fechar=new Button{Text="Voltar à exploração    ·    I / Esc",CustomMinimumSize=new(0,40)};
        coluna.AddChild(fechar);
        fechar.Pressed+=()=>AbrirBolsa(false);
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
            consumir[(int)tipo].Disabled=n==0;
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
            AtualizarBolsa("Use F em arbustos ou tufos de grama para coletar.");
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
        materialExibido=0;
        duracao=2.5f;
        AtualizarInteracao(0);
    }
}
