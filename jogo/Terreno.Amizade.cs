using Godot;
using Cubetuzas.Exploracao;

public partial class Terreno
{
    private bool encontrou;
    private const string Longe="Aproxime-se do Brumelo para oferecer a fruta.";
    private const string SemFruta="O Brumelo gosta de frutas. Use F em um arbusto.";
    private float celebracao;
    private readonly PanelContainer missao=new(){Visible=false,MouseFilter=Control.MouseFilterEnum.Ignore};
    private readonly Label tituloMissao=new(),objetivo=new();

    private void PrepararMissao()
    {
        camada.AddChild(missao);
        var fundo=new StyleBoxFlat{BgColor=new Color("102235EB")};
        fundo.SetCornerRadiusAll(10);
        fundo.SetContentMarginAll(14);
        missao.AddThemeStyleboxOverride("panel",fundo);
        var coluna=new VBoxContainer();
        missao.AddChild(coluna);
        coluna.AddChild(tituloMissao);
        coluna.AddChild(objetivo);
        tituloMissao.AddThemeColorOverride("font_color",new Color("FFCF75"));
        objetivo.AddThemeColorOverride("font_color",new Color("D7F8EC"));
        missao.Position=new(16,84);
    }

    private void Oferecer()
    {
        if(!PodeExaminar || animal==null || animal.Amigo) return;
        if(!animal.Perto(Jogador.Posicao))
            leitura.Text=Longe;
        else if(!animal.Alimentar(Jogador.Posicao,Bolsa))
            leitura.Text=SemFruta;
        else
        {
            encontrou=true;
            celebracao=5;
            Jogador.Animal=null;
            leitura.Text="−1 fruta    ·    O Brumelo agora acompanha você!";
        }
        materialExibido=0;
        duracao=3;
        AtualizarInteracao(0);
        AtualizarMissao(0);
    }

    private void AtualizarMissao(float dt)
    {
        if(Automatico || Continente==null) return;
        missao.Visible=PodeExaminar && animal!=null;
        if(!missao.Visible || animal==null) return;
        if(duracao>0 && ((leitura.Text==Longe && animal.Perto(Jogador.Posicao)) ||
            (leitura.Text==SemFruta && Bolsa.Quantidade(Recurso.Fruta)>0)))
            duracao=0;
        celebracao=Mathf.Max(0,celebracao-dt);
        string titulo=animal.Amigo?(celebracao>0?"Missão concluída   ·   Um amigo na floresta":"Brumelo   ·   Companheiro"):"Um amigo na floresta";
        string texto;
        if(animal.Amigo) texto=celebracao>0?"Você conquistou a confiança do Brumelo.":"Vínculo conquistado   ·   Um amigo na floresta";
        else if(!encontrou) texto="Encontre o Brumelo de orelhas verdes.";
        else if(Bolsa.Quantidade(Recurso.Fruta)==0) texto="Ele gosta de frutas! Mire num arbusto e use F.";
        else texto=animal.Perto(Jogador.Posicao)?"G   Oferecer uma fruta ao Brumelo":"Volte ao Brumelo com uma fruta.";
        if(!animal.Amigo && (!encontrou || Bolsa.Quantidade(Recurso.Fruta)>0))
        {
            var delta=animal.Posicao-Jogador.Posicao;
            if(delta.Length()>3.2f) texto+=$"   ·   {delta.Length():0} blocos";
        }
        if(tituloMissao.Text!=titulo || objetivo.Text!=texto)
        {
            tituloMissao.Text=titulo;
            objetivo.Text=texto;
            missao.ResetSize();
        }
    }
}
