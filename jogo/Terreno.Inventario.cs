using Godot;
using System;
using System.Collections.Generic;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using static MenuAventura;

public partial class Terreno
{
    internal Inventario Bolsa {get;}=new();
    private readonly ColorRect cortina=new(){Visible=false};
    private readonly VBoxContainer paginaBolsa=new(),paginaFicha=new();
    private readonly Label avisoBolsa=Texto("",17,Cinza),descricaoItem=Texto(""),ocupacao=Texto("",17,Ouro);
    private readonly Button fecharBolsa=new(){Text="Voltar   Esc"},consumirItem=new(){Text="Consumir 1"},
        descartarItem=new(){Text="Descartar 1"},equiparItem=new(){Text="Equipar conjunto"};
    private readonly Button[] celulas=new Button[Inventario.Capacidade];

    private readonly Dictionary<string,Texture2D> icones=new();
    private readonly List<(string Nome,int Quantidade,Recurso? Tipo)> pilhas=new();
    private bool BolsaAberta=>cortina.Visible || vendedor!=null;

    private bool confirmarDescarte;

    private void PrepararBolsa()
    {
        camada.AddChild(cortina);
        var painel=MenuCedro.Abrir(cortina);
        Moldura(painel);
        var coluna=new VBoxContainer();
        coluna.AddThemeConstantOverride("separation",10);
        painel.AddChild(coluna);
        var abas=new HBoxContainer();
        coluna.AddChild(abas);
        foreach(bool ficha in new[]{false,true})
        {
            var b=ficha?abaFicha:abaBolsa;
            b.ToggleMode=true;
            b.SizeFlagsHorizontal=Control.SizeFlags.ExpandFill;
            b.AddThemeFontSizeOverride("font_size",23);
            Botao(b);
            abas.AddChild(b);
            b.Pressed+=()=>Pagina(ficha);
        }
        Botao(abaArtes);
        abaArtes.Pressed+=AbrirArtes;
        abas.AddChild(abaArtes);
        Botao(abaPets);
        abas.AddChild(abaPets);
        abaPets.Pressed+=MostrarPets;
        coluna.AddChild(paginaPets);
        paginaArtes.Visible=false;
        paginaArtes.AddThemeConstantOverride("separation",12);
        coluna.AddChild(paginaArtes);
        coluna.AddChild(paginaBolsa);
        coluna.AddChild(paginaFicha);
        paginaBolsa.AddThemeConstantOverride("separation",10);
        PrepararGrade();
        PrepararAtributos();
        avisoBolsa.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        avisoBolsa.CustomMinimumSize=new(480,28);
        avisoBolsa.HorizontalAlignment=HorizontalAlignment.Center;
        coluna.AddChild(avisoBolsa);
        var acoes=new HBoxContainer();
        coluna.AddChild(acoes);
        var salvar=new Button{Text="Salvar partida   P"};
        foreach(var b in new[]{fecharBolsa,salvar})
        {
            b.SizeFlagsHorizontal=Control.SizeFlags.ExpandFill;
            acoes.AddChild(b);
            Botao(b);
        }
        if(UsaPerfil || Desenvolvedor)
        {
            var inicio=new Button{Text="Salvar e sair"};
            acoes.AddChild(inicio);
            Botao(inicio);
            inicio.Pressed+=()=>{
                if(gravacao!=null)return;
                SalvarPartida();
                voltarAoMenu=gravacao!=null;
            };
        }
        MenuCedro.Principal(salvar);
        salvar.Pressed+=SalvarPartida;
        fecharBolsa.Pressed+=()=>AbrirBolsa(false);
    }
    private readonly Button abaFicha=new(){Text="Personagem   C"},abaBolsa=new(){Text="Inventário   I"};

    private void Pagina(bool ficha)
    {
        confirmarDescarte=false;
        OcultarPets();
        paginaArtes.Visible=false;
        abaArtes.SetPressedNoSignal(false);
        paginaBolsa.Visible=!ficha;
        paginaFicha.Visible=ficha;
        abaFicha.SetPressedNoSignal(ficha);
        abaBolsa.SetPressedNoSignal(!ficha);
        if(ficha)
        {
            MostrarAvatar();
            ExibirAtributos();
            avisoBolsa.Text=previaPontos!=investidos?"Confirme os pontos antes de salvar.":"";
        }
        else AtualizarBolsa(emprestada?"O manequim mostra o equipamento permanente.":"");
        (ficha?abaFicha:abaBolsa).GrabFocus();
    }

    private void AbrirBolsa(bool abrir,bool ficha=false)
    {
        salto=false;
        cortina.Visible=abrir;
        ajuda.Visible=!abrir;
        if(abrir)
        {
            Input.MouseMode=Input.MouseModeEnum.Visible;
            previaPontos=investidos;
            pecaSelecionada=null;
            recursoSelecionado=null;
            Pagina(ficha);
            AtualizarInteracao(0);
        }
        else
        {
            OcultarPets();
            previaPontos=investidos;
            Capturar(true);
        }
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
