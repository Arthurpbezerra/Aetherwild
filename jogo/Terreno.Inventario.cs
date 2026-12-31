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
    private readonly Button[] celulas=new Button[28],filtros=new Button[3];
    private readonly Label[] quantidades=new Label[28];
    private readonly Dictionary<string,Texture2D> icones=new();
    private readonly List<(string Nome,int Quantidade,Recurso? Tipo)> pilhas=new();
    private bool BolsaAberta=>cortina.Visible;
    private int filtroBolsa,selecionado;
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
        MenuCedro.Principal(salvar);
        salvar.Pressed+=SalvarPartida;
        fecharBolsa.Pressed+=()=>AbrirBolsa(false);
    }
    private readonly Button abaFicha=new(){Text="Personagem   C"},abaBolsa=new(){Text="Inventário   I"};

    private void PrepararGrade()
    {
        var barra=new HBoxContainer();
        paginaBolsa.AddChild(barra);
        string[] nomes=["Todos","Recursos","Equipamento"];
        for(int i=0;i<3;i++)
        {
            int n=i;
            var b=filtros[i]=new Button{Text=nomes[i],ToggleMode=true};
            Botao(b);
            barra.AddChild(b);
            b.Pressed+=()=>{filtroBolsa=n;selecionado=0;AtualizarBolsa();};
        }
        ocupacao.SizeFlagsHorizontal=Control.SizeFlags.ExpandFill;
        ocupacao.HorizontalAlignment=HorizontalAlignment.Right;
        barra.AddChild(ocupacao);
        var grade=new GridContainer{Columns=7};
        grade.AddThemeConstantOverride("h_separation",7);
        grade.AddThemeConstantOverride("v_separation",7);
        paginaBolsa.AddChild(grade);
        var vazio=Caixa("101A22","46545B",2,2,2);
        var cheio=Caixa("20313A","73838A",2,2,2);
        var marcado=Caixa("403726",Ouro,2,2,2);
        for(int i=0;i<celulas.Length;i++)
        {
            int indice=i;
            var b=celulas[i]=new Button{CustomMinimumSize=new(76,72),ToggleMode=true,
                IconAlignment=HorizontalAlignment.Center,TextureFilter=CanvasItem.TextureFilterEnum.Nearest};
            b.AddThemeStyleboxOverride("disabled",vazio);
            b.AddThemeStyleboxOverride("normal",cheio);
            foreach(var modo in new[]{"hover","pressed","hover_pressed"})b.AddThemeStyleboxOverride(modo,marcado);
            grade.AddChild(b);
            var q=quantidades[i]=Texto("",18);
            q.MouseFilter=Control.MouseFilterEnum.Ignore;
            q.AddThemeConstantOverride("outline_size",4);
            q.AddThemeColorOverride("font_outline_color",Colors.Black);
            q.HorizontalAlignment=HorizontalAlignment.Right;
            q.Position=new(5,44);
            q.Size=new(64,24);
            b.AddChild(q);
            b.Pressed+=()=>SelecionarPilha(indice);
        }
        var detalhe=new VBoxContainer{CustomMinimumSize=new(0,84)};
        Quadro(paginaBolsa,detalhe);
        descricaoItem.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        descricaoItem.CustomMinimumSize=new(510,36);
        detalhe.AddChild(descricaoItem);
        var acoes=new HBoxContainer();
        detalhe.AddChild(acoes);
        foreach(var b in new[]{consumirItem,descartarItem,equiparItem})
        {
            Botao(b,b!=descartarItem);
            acoes.AddChild(b);
        }
        consumirItem.Pressed+=()=>RemoverUnidade(false);
        descartarItem.Pressed+=()=>RemoverUnidade(true);
        equiparItem.Pressed+=()=>{
            DevolverEquipamento();
            Personagem.Reaplicar();
            AtualizarBolsa("Conjunto original equipado.");
        };
    }

    private void AtualizarBolsa(string aviso="")
    {
        pilhas.Clear();
        pilhas.AddRange(Bolsa.Pilhas());
        ocupacao.Text=$"{pilhas.Count} / {celulas.Length}";
        if(filtroBolsa!=0)pilhas.RemoveAll(p=>p.Tipo.HasValue!=(filtroBolsa==1));
        for(int i=0;i<filtros.Length;i++)filtros[i].SetPressedNoSignal(i==filtroBolsa);
        for(int i=0;i<celulas.Length;i++)
        {
            var b=celulas[i];
            b.Disabled=i>=pilhas.Count;
            b.MouseDefaultCursorShape=b.Disabled?Control.CursorShape.Arrow:Control.CursorShape.PointingHand;
            b.Icon=null;
            b.TooltipText=quantidades[i].Text="";
            if(b.Disabled)continue;
            var p=pilhas[i];
            if(!icones.TryGetValue(p.Nome,out var icone))icones[p.Nome]=icone=Icone(p.Nome,4);
            b.Icon=icone;
            b.TooltipText=$"{p.Nome}  ×{p.Quantidade}\n"+Dica(p.Tipo);
            quantidades[i].Text=p.Quantidade>1?$"×{p.Quantidade}":"";
        }
        SelecionarPilha(Math.Min(selecionado,pilhas.Count-1));
        avisoBolsa.Text=aviso;
    }

    private string Dica(Recurso? tipo)=>tipo switch
    {
        Recurso.Fruta=>"Ofereça ao Brumelo com G durante a exploração.",
        Recurso.Erva=>"Erva colhida no campo.",
        _=>emprestada?"Conjunto guardado durante o treino.":"Equipado   ·   "+Equipado?.Descricao
    };

    private void SelecionarPilha(int indice)
    {
        confirmarDescarte=false;
        descartarItem.Text="Descartar 1";
        selecionado=Math.Max(0,indice);
        for(int i=0;i<celulas.Length;i++)celulas[i].SetPressedNoSignal(i==indice);
        bool tem=indice>=0 && indice<pilhas.Count;
        bool recurso=tem && pilhas[indice].Tipo.HasValue;
        consumirItem.Visible=descartarItem.Visible=recurso;
        equiparItem.Visible=tem && !recurso && emprestada;
        descricaoItem.Text=tem?$"{pilhas[indice].Nome}  ×{pilhas[indice].Quantidade}    ·    {Dica(pilhas[indice].Tipo)}":
            filtroBolsa==0?"Mochila vazia":"Nenhum item nesta categoria";
    }

    private void RemoverUnidade(bool descartar)
    {
        if(!BolsaAberta || !paginaBolsa.Visible || selecionado>=pilhas.Count || pilhas[selecionado].Tipo is not {} tipo)return;
        if(descartar && !confirmarDescarte)
        {
            confirmarDescarte=true;
            descartarItem.Text="Confirmar descarte";
            return;
        }
        if(!Bolsa.Consumir(tipo))return;
        AtualizarBolsa($"{tipo}   ·   {(descartar?"1 descartada":"1 consumida")}");
        if(pilhas.Count==0)fecharBolsa.GrabFocus();
        else celulas[selecionado].GrabFocus();
    }

    private void Pagina(bool ficha)
    {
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
        else AtualizarBolsa();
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
            filtroBolsa=selecionado=0;
            Pagina(ficha);
            AtualizarInteracao(0);
        }
        else
        {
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
