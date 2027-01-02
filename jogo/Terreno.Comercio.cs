using Godot;
using System;
using System.Linq;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using Cubetuzas.Voxels;
using static MenuAventura;
using static Cubetuzas.Exploracao.Inventario;

public partial class Terreno
{
    private FichaLocal? vendedor;
    private ColorRect fundoLoja=null!;
    private VBoxContainer catalogo=null!,detalhesLoja=null!;
    private Label saldoLoja=null!,falaLoja=null!;
    private Button? linhaAtiva;
    private string tomLoja=Ouro;
    private const Control.SizeFlags ExpandirLoja=Control.SizeFlags.ExpandFill;
    private static bool Atende(FichaLocal f)=>f.Trabalho is Oficio.Feira or Oficio.Carpintaria or Oficio.Forja or Oficio.Taverna;

    private static void LimparPrevia(Control pai)
    {
        foreach(Node n in pai.GetChildren()){pai.RemoveChild(n);n.QueueFree();}
    }

    private Button AcaoLoja(Control pai,string titulo,Action usar,bool destaque=false)
    {
        var b=new Button{Text=titulo,SizeFlagsHorizontal=ExpandirLoja,CustomMinimumSize=new(0,42)};
        Botao(b);
        if(destaque)
        {
            b.AddThemeStyleboxOverride("normal",Caixa("343129",tomLoja,12,8,2));
            b.AddThemeColorOverride("font_color",new Color(tomLoja));
        }
        pai.AddChild(b);
        b.Pressed+=()=>{if(vendedor!=null && b.IsInsideTree())usar();};
        return b;
    }

    private void FecharLoja()
    {
        vendedor=null;
        linhaAtiva=null;
        fundoLoja.Hide();
        fundoLoja.QueueFree();
        ajuda.Visible=true;
        Capturar(true);
    }

    private void AbrirLoja(FichaLocal f,string fala)
    {
        vendedor=f;
        salto=false;
        ajuda.Visible=false;
        Input.MouseMode=Input.MouseModeEnum.Visible;
        (string fundo,tomLoja)=f.Trabalho switch {
            Oficio.Carpintaria=>("172821","A6DA9A"),
            Oficio.Forja=>("30201E","FFA470"),
            Oficio.Taverna=>("302419","FFD184"),
            _=>("281F32","EAC484")};
        fundoLoja=new ColorRect();
        camada.AddChild(fundoLoja);
        var painel=MenuCedro.Abrir(fundoLoja);
        Moldura(painel);
        painel.AddThemeStyleboxOverride("panel",Caixa(fundo+"F9","A27D48",26,22,2));
        var coluna=new VBoxContainer{CustomMinimumSize=new(912,0)};
        coluna.AddThemeConstantOverride("separation",12);
        painel.AddChild(coluna);
        var topo=new HBoxContainer();
        topo.AddThemeConstantOverride("separation",16);
        coluna.AddChild(topo);
        var rosto=new Avatar(visual:f.Montar());
        rosto.Raiz.RotationDegrees=new(0,20,0);
        ExporModelo(topo,rosto.Raiz,new(106,106),1.34f,1.48f,false);
        var identidade=new VBoxContainer{SizeFlagsHorizontal=ExpandirLoja,Alignment=BoxContainer.AlignmentMode.Center};
        topo.AddChild(identidade);
        identidade.AddChild(Texto(f.Nome,27));
        identidade.AddChild(Texto($"{f.Profissao}   ·   {f.Lugar}",18,tomLoja));
        topo.AddChild(new TextureRect{Texture=Desenho("Moeda"),StretchMode=TextureRect.StretchModeEnum.KeepCentered});
        topo.AddChild(saldoLoja=Texto("",23,Ouro));
        coluna.AddChild(new HSeparator());
        var corpoLoja=new HBoxContainer();
        corpoLoja.AddThemeConstantOverride("separation",20);
        coluna.AddChild(corpoLoja);
        corpoLoja.AddChild(catalogo=new VBoxContainer{CustomMinimumSize=new(408,406)});
        detalhesLoja=new VBoxContainer{CustomMinimumSize=new(452,388),SizeFlagsHorizontal=ExpandirLoja};
        detalhesLoja.AddThemeConstantOverride("separation",7);
        var quadro=Quadro(corpoLoja,detalhesLoja);
        quadro.SizeFlagsHorizontal=ExpandirLoja;
        quadro.AddThemeStyleboxOverride("panel",Caixa("121716D0","68573D",12,10));
        var rodape=new HBoxContainer();
        coluna.AddChild(rodape);
        falaLoja=Texto(fala,16,Cinza);
        falaLoja.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        falaLoja.CustomMinimumSize=new(694,46);
        rodape.AddChild(falaLoja);
        AcaoLoja(rodape,"Sair   Esc",FecharLoja);
        MostrarLoja(false,fala);
    }

    private void MostrarLoja(bool vender,string aviso)
    {
        if(vendedor is not {} f)return;
        saldoLoja.Text=$"{Bolsa.Moedas} moedas";
        falaLoja.Text=aviso;
        linhaAtiva=null;
        LimparPrevia(catalogo);
        LimparPrevia(detalhesLoja);
        catalogo.AddThemeConstantOverride("separation",10);
        if(f.Trabalho==Oficio.Taverna)
        {
            catalogo.AddChild(Texto("Serviços da casa",21,tomLoja));
            void Servico(bool completo)=>MostrarLoja(false,Bolsa.Descansar(completo,vidaJogador,recursos,atributos));
            AcaoLoja(catalogo,$"Infusão   ·   {Inventario.Infusao} moedas",()=>Servico(false)).Icon=Desenho("Erva");
            catalogo.AddChild(Texto("Recupera toda a mana.",16,Cinza));
            AcaoLoja(catalogo,$"Descanso   ·   {Inventario.Pernoite} moedas",()=>Servico(true)).Icon=Desenho("Vitalidade");
            catalogo.AddChild(Texto("Recupera vida, mana e vigor.",16,Cinza));
            var hospede=new Avatar(visual:VisualInicial?.Montar());
            hospede.TrocarTraje(Bolsa.Aparato);
            ExporModelo(detalhesLoja,hospede.Raiz,new(452,272),2.5f,.95f,true);
            detalhesLoja.AddChild(Texto($"Vida   {vidaJogador.Exibida} / {vidaJogador.Maxima:0}",18));
            detalhesLoja.AddChild(Texto($"Mana   {recursos.Estado.Mana:0} / {atributos.ManaMaxima:0}",18));
            detalhesLoja.AddChild(Texto($"Vigor   {recursos.Estado.Stamina:0} / {atributos.StaminaMaxima:0}",18));
            return;
        }
        var modos=new HBoxContainer();
        catalogo.AddChild(modos);
        AcaoLoja(modos,"Comprar",()=>MostrarLoja(false,"Escolha uma peça da loja."),!vender);
        AcaoLoja(modos,"Vender",()=>MostrarLoja(true,"Apenas peças desequipadas podem ser vendidas."),vender);
        var itens=vender?Bolsa.Pecas.Where(i=>i.Local==LocalItem.Mochila):Bolsa.Estoque(f);
        var janela=new ScrollContainer{CustomMinimumSize=new(408,346),HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};
        catalogo.AddChild(janela);
        var lista=new VBoxContainer{SizeFlagsHorizontal=ExpandirLoja};
        janela.AddChild(lista);
        lista.AddThemeConstantOverride("separation",6);
        foreach(var item in itens)
        {
            var modelo=Modelo(item);
            int preco=Inventario.Preco(item)/(vender?2:1);
            var b=new Button{CustomMinimumSize=new(0,70),TooltipText=modelo.Nome};
            Botao(b);
            lista.AddChild(b);
            var linha=new HBoxContainer{MouseFilter=Control.MouseFilterEnum.Ignore};
            b.AddChild(linha);
            linha.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect,margin:12);
            linha.AddThemeConstantOverride("separation",10);
            linha.AddChild(new TextureRect{Texture=Desenho(IconePeca(item)),Modulate=CorPeca(item),StretchMode=TextureRect.StretchModeEnum.KeepCentered});
            var nome=Texto(modelo.Nome,17,CorRaridade(item.Raridade).ToHtml(false));
            nome.SizeFlagsHorizontal=ExpandirLoja;
            nome.ClipText=true;
            linha.AddChild(nome);
            linha.AddChild(new TextureRect{Texture=Icone("Moeda",2),StretchMode=TextureRect.StretchModeEnum.KeepCentered});
            linha.AddChild(Texto(preco.ToString(),17,Ouro));
            foreach(Control filho in linha.GetChildren())filho.MouseFilter=Control.MouseFilterEnum.Ignore;
            void Selecionar()
            {
                if(linhaAtiva!=null)Botao(linhaAtiva);
                linhaAtiva=b;
                b.AddThemeStyleboxOverride("normal",Caixa("423625",tomLoja,10,7,2));
                DetalharProduto(f,item,preco,vender);
            }
            b.Pressed+=Selecionar;
            if(linhaAtiva==null)Selecionar();
        }
        if(linhaAtiva==null)
        {
            detalhesLoja.Alignment=BoxContainer.AlignmentMode.Center;
            detalhesLoja.AddChild(Texto(vender?"Nenhuma peça disponível para venda.":"Estoque esgotado.",18,Cinza));
        }
    }

    private void DetalharProduto(FichaLocal f,Exemplar item,int preco,bool vender)
    {
        LimparPrevia(detalhesLoja);
        detalhesLoja.Alignment=BoxContainer.AlignmentMode.Begin;
        var m=Modelo(item);
        var titulo=Texto(m.Nome,21);
        titulo.ClipText=true;
        detalhesLoja.AddChild(titulo);
        detalhesLoja.AddChild(Texto($"Nv. {item.Nivel}   ·   {item.Raridade}   ·   Arraste para girar",15,CorRaridade(item.Raridade).ToHtml(false)));
        ExporProduto(item);
        var simulado=Bolsa.SimularEquipamento(item,Destino(item),out string erro);
        var info=new RichTextLabel{BbcodeEnabled=true,CustomMinimumSize=new(0,102),SizeFlagsVertical=ExpandirLoja,
            Text=m.Descricao+"\n"+(erro==""?Comparar(item,simulado):erro+string.Concat(item.Bonus.Select(b=>$"   {b.Tipo} +{b.Valor:0.##}")))};
        info.AddThemeFontOverride("normal_font",MenuCedro.Fonte);
        info.AddThemeFontSizeOverride("normal_font_size",16);
        detalhesLoja.AddChild(info);
        string acao=vender?"Vender":Bolsa.Moedas<preco?"Saldo insuficiente":"Comprar";
        var confirmar=AcaoLoja(detalhesLoja,$"{acao}   ·   {preco} moedas",()=>
            MostrarLoja(vender,Bolsa.Negociar(f,item.Id,!vender)),true);
        confirmar.Disabled=!vender && Bolsa.Moedas<preco;
    }

    private void ExporProduto(Exemplar item)
    {
        var m=Modelo(item);
        var tamanho=new Vector2I(452,172);
        if(m.Categoria==null && !m.Anel)
        {
            var avatar=new Avatar(visual:VisualInicial?.Montar());
            var traje=default(Traje);
            avatar.TrocarTraje(m.Encaixe switch {
                LocalItem.Capacete=>traje with {Cabeca=m.Estilo},
                LocalItem.Peitoral=>traje with {Peito=m.Estilo},
                LocalItem.Luvas=>traje with {Luvas=m.Estilo},
                LocalItem.Calcas=>traje with {Calcas=m.Estilo},
                LocalItem.Botas=>traje with {Botas=m.Estilo},
                _=>traje with {Colar=true}});
            ExporModelo(detalhesLoja,avatar.Raiz,tamanho,2.25f,.92f,true);
            return;
        }
        var pivo=new Node3D();
        var suporte=new Node3D();
        pivo.AddChild(suporte);
        var malha=m.Anel?AnelLoja():m.Visual?.Lamina?.Criar()??Equipamento.Esculpir(m.Categoria!.Value,m.Visual);
        suporte.AddChild(malha);
        if(m.Categoria==ItemInicial.Arco)new TiroVisual(suporte,true,m.Visual!.Estilo);
        var limites=malha.Transform*malha.GetAabb();
        suporte.Position=-limites.GetCenter();
        pivo.RotationDegrees=new(0,-18,m.Anel || m.Categoria==ItemInicial.Escudo?0:-36);
        ExporModelo(detalhesLoja,pivo,tamanho,limites.Size.Length()*1.12f,0,true);
    }

    private static MeshInstance3D AnelLoja()
    {
        // O anel não possui malha vestível. Extrusão do ícone da mochila.
        var grade=new Grade(16);
        using var imagem=Icone("Anel",1).GetImage();
        for(int x=0;x<12;x++)
        for(int y=0;y<12;y++)
        {
            var c=imagem.GetPixel(x,y);
            if(c.A==0)continue;
            for(int z=0;z<3;z++)grade[x,z,12-y]=(byte)(z>0?1:c.B>c.R?3:2);
        }
        return new MeshInstance3D{Mesh=MalhaGodot.Upload(Mesher.Build(grade,
            [new(0,0,0),new(.6f,.3f,.08f),new(1,.76f,.23f),new(.15f,.85f,1)])),
            MaterialOverride=new StandardMaterial3D{VertexColorUseAsAlbedo=true,ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded}};
    }

    internal static void ExporModelo(Control pai,Node3D modelo,Vector2I tamanho,float altura,float centro,bool girar)
    {
        var tela=new TextureRect{CustomMinimumSize=tamanho,ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,TextureFilter=CanvasItem.TextureFilterEnum.Nearest};
        pai.AddChild(tela);
        var vista=new SubViewport{Size=tamanho,OwnWorld3D=true,TransparentBg=true,
            RenderTargetUpdateMode=SubViewport.UpdateMode.Once};
        tela.AddChild(vista);
        vista.AddChild(new Camera3D{Position=new(0,centro,80),Projection=Camera3D.ProjectionType.Orthogonal,Size=altura,Current=true});
        vista.AddChild(modelo);
        tela.Texture=vista.GetTexture();
        if(!girar)return;
        tela.MouseDefaultCursorShape=Control.CursorShape.Drag;
        tela.GuiInput+=evento=>{
            if(evento is InputEventMouseMotion mov && mov.ButtonMask.HasFlag(MouseButtonMask.Left))
            {
                modelo.RotateY(mov.Relative.X*.018f);
                vista.RenderTargetUpdateMode=SubViewport.UpdateMode.Once;
            }
        };
    }
}
