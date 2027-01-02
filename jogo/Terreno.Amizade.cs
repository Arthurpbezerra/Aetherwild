using Godot;
using Cubetuzas.Exploracao;

public partial class Terreno
{
    private bool encontrou,detalharMissao;
    private readonly Label comandoMissao=new();
    private const string Longe="Aproxime-se do Brumelo para oferecer a fruta.";
    private const string SemFruta="O Brumelo gosta de frutas. Use F em um arbusto.";
    private float celebracao;
    private readonly PanelContainer missao=new(){Visible=false,MouseFilter=Control.MouseFilterEnum.Ignore};
    private readonly Label tituloMissao=new(),objetivo=new();

    private void PrepararMissao()
    {
        camada.AddChild(missao);
        var coluna=new VBoxContainer();
        missao.AddChild(coluna);
        coluna.AddChild(tituloMissao);
        coluna.AddChild(objetivo);
        tituloMissao.AddThemeColorOverride("font_color",new Color("FFCF75"));
        objetivo.AddThemeColorOverride("font_color",new Color("D7F8EC"));
        coluna.AddChild(comandoMissao);
        comandoMissao.AddThemeColorOverride("font_color",new Color("FFE09E"));
    }

    private void Oferecer()
    {
        if(!PodeExaminar || animal==null || DentroRuina) return;
        if(animal.Amigo)
        {
            if(arena!=MundoAberto)return;
            celebracao=0;
            leitura.Text=ChamarCompanheiro();
            AvancarBrumelo(0);
        }
        else if(!animal.Perto(Jogador.Posicao))
            leitura.Text=Longe;
        else if(!animal.Alimentar(Jogador.Posicao,Bolsa))
            leitura.Text=SemFruta;
        else
        {
            encontrou=true;
            celebracao=5;
            Premiar(Progressao.PremioBrumelo);
            Jogador.Animal=null;
            leitura.Text="−1 fruta    ·    O Brumelo agora acompanha você!";
        }
        duracao=3;
        AtualizarInteracao(0);
        AtualizarMissao(0);
    }

    private string AcaoPet()=>vinculos.LunecoDomado?$"Chamar {vinculos.Alternar().Ativo}":
        visitanteLua==null?"Atrair Luneco":"Oferecer erva";

    private void AtualizarMissao(float dt)
    {
        if(Automatico || Continente==null) return;
        if(UsaPerfil && animal==null && vila!=null)
        {
            missao.Visible=!DentroRuina && PodeExaminar && !falouComNara;
            if(!missao.Visible)return;
            tituloMissao.Text=vila.Nome;
            objetivo.Text="Siga a estrada até a casa de telhado azul.";
            comandoMissao.Text="E  Falar com Nara";
            return;
        }
        missao.Visible=!DentroRuina && PodeExaminar && animal!=null;
        if(!missao.Visible || animal==null) return;
        if(duracao>0 && ((leitura.Text==Longe && animal.Perto(Jogador.Posicao)) ||
            (leitura.Text==SemFruta && Bolsa.Quantidade(Recurso.Fruta)>0)))
            duracao=0;
        celebracao=Mathf.Max(0,celebracao-dt);
        bool perto=animal.Perto(Jogador.Posicao);
        bool fruta=Bolsa.Quantidade(Recurso.Fruta)>0;
        bool emCombate=inimigos.Exists(h=>h.Acao is AcaoInseto.Preparo or AcaoInseto.Golpe or AcaoInseto.Perseguicao);
        float opacidade=emCombate && !detalharMissao?.48f:1;
        missao.Modulate=Colors.White with { A=Mathf.MoveToward(missao.Modulate.A,opacidade,dt*3) };
        string titulo=animal.Amigo?(celebracao>0?"Missão concluída":animal.Nome):"Um amigo na floresta";
        string texto=animal.Amigo?$"Vínculo {vinculos.Nivel}  ·  G {AcaoPet()}":!encontrou?"Encontre o Brumelo":
            !fruta?"Colha uma fruta":perto?"Oferecer fruta":"Volte ao Brumelo";
        if(UsaPerfil && !detalharMissao)
        {
            if(!animal.Amigo)
                texto=!encontrou?"Procure as orelhas verdes na clareira":
                    !fruta?"F  Colher fruta em um arbusto":perto?"G  Oferecer fruta":"Leve a fruta ao Brumelo";
            else if(!falouComNara && vila!=null && celebracao<=0)
            {
                titulo=vila.Nome;
                texto=(Casa-Jogador.Posicao).Length()<4?"E  Conversar com Nara":
                    $"Siga a estrada até a casa de telhado azul · {(Casa-Jogador.Posicao).Length():0} blocos";
            }
        }
        if(detalharMissao)
        {
            texto=animal.Amigo?$"Vínculo {vinculos.Nivel} · {vinculos.Percurso:0}/{Companheiros.Limite} blocos\nG  {AcaoPet()}"+
                (!vinculos.LunecoDomado?"\nColha uma erva com F. Aproxime-se do Luneco para oferecê-la.":""):
                !encontrou?"Procure o Brumelo de orelhas verdes na clareira.":
                !fruta?"Mire em um arbusto com frutos e pressione F para colher.":
                perto?"Oferecer uma fruta ao Brumelo com G.":"Aproxime-se do Brumelo com a fruta e pressione G.";
        }
        if(animal.Amigo && artesaoLocal!=null && Bolsa.Pedido==PedidoLocal.EmAndamento)
        {
            titulo="Visita à carpintaria";
            texto=vinculos.Ativo==EspeciePet.Brumelo?
                $"E  Falar com {artesaoLocal.Ficha.Nome} · {(artesaoLocal.Posicao-Jogador.Posicao).Length():0} blocos":
                "G  Chamar Brumelo · I > Pets";
            if(detalharMissao)texto+=$"\n{vila!.Nome} · {Inventario.PremioVisita} moedas\nAtivo · {animal.Nome} · Vínculo {vinculos.Nivel}";
        }
        else if(animal.Amigo && detalharMissao && Bolsa.Pedido==PedidoLocal.Disponivel && artesaoLocal!=null)
            texto+=$"\nFale com Nara · {vila!.Nome} · {(Casa-Jogador.Posicao).Length():0} blocos";
        if(!animal.Amigo && (!encontrou || fruta) && !perto)
            texto+=$"\n{(animal.Posicao-Jogador.Posicao).Length():0} blocos";
        if(detalharMissao && !animal.Amigo && vila!=null && !falouComNara)
            texto+=$"\nNara  ·  {vila.Nome}  ·  {(Casa-Jogador.Posicao).Length():0} blocos\nCasa do telhado azul";
        comandoMissao.Text=detalharMissao?"Tab  Recolher":"Tab  Detalhes";
        if(tituloMissao.Text!=titulo || objetivo.Text!=texto)
        {
            tituloMissao.Text=titulo;
            objetivo.Text=texto;
            missao.ResetSize();
        }
    }
}
