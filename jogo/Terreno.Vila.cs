using Godot;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using Cubetuzas.WorldGen;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private Povoado? vila;
    private Avatar? nara;
    private bool falouComNara;
    private Habitante? artesaoLocal;
    private Label? guia;
    private V Casa=>vila!.Ponto(0,16);

    internal static ModeloD VisualNara()
    {
        var visual=new Aparencia(Especie.Vareli,CorpoVisual.Regular,Corte.Coque,BarbaVisual.Nenhuma,
            2,4,1,RoupaVisual.Faixa).Montar();
        visual.Mochila=false;
        return visual;
    }

    private void PrepararVila()
    {
        if(vila==null || Automatico) return;
        moradores.AddRange(Habitante.Gerar(vila,Semente));
        artesaoLocal=moradores.Find(h=>h.Ficha.Trabalho==Oficio.Carpintaria && h.Ficha.Lugar==vila.Nome);
        var visual=VisualNara();
        nara=new Avatar(visual:visual,iluminado:luzVibrante){Nome="Nara"};
        nara.Raiz.Position=MalhaGodot.World(Casa);
        nara.Reiniciar(Mathf.Atan2(-vila.Dx,vila.Dy));
        IluminarFigura(nara.Raiz);
        AddChild(nara.Raiz);
        guia=new Label{Position=new(16,100),MouseFilter=Control.MouseFilterEnum.Ignore};
        guia.AddThemeColorOverride("font_color",new Color("FFE195"));
        guia.AddThemeConstantOverride("outline_size",5);
        camada.AddChild(guia);
    }

    private bool PodeConversar()
    {
        if(DentroRuina || nara==null || !PodeExaminar || V.DistanceSquared(Casa,Jogador.Posicao)>3.8f*3.8f) return false;
        var p=Jogador.Posicao+V.UnitZ*1.5f;
        var alvo=Casa+V.UnitZ*1.6f;
        return V.Dot(alvo-p,new V(-Mathf.Sin(yaw),Mathf.Cos(yaw),0))>0 &&
            Interacao.CaminhoLivre(Mundo,p,alvo);
    }

    private bool Conversar()
    {
        if(!PodeConversar())
        {
            if(FocoMorador() is not {} h)return false;
            string fala=h.Conversar(animal?.Amigo==true,Bolsa.Quantidade(Recurso.Fruta)>0);
            leitura.Text=$"{h.Ficha.Nome}  ·  {h.Ficha.Profissao}\n{fala}";
            if(Atende(h.Ficha))
            {
                PararCorte();
                if(h==artesaoLocal && Bolsa.Pedido==PedidoLocal.EmAndamento)
                    fala=Bolsa.ConcluirVisita(animal?.Amigo==true && vinculos.Ativo==EspeciePet.Brumelo)
                        ?$"Que belo Brumelo! Aqui estão suas {Inventario.PremioVisita} moedas."
                        :"Nara pediu que trouxesse o Brumelo. Chame-o em I > Pets e volte.";
                AbrirLoja(h.Ficha,fala);
                return true;
            }
            duracao=5;
            AtualizarInteracao(0);
            return true;
        }
        if(animal?.Amigo==true && artesaoLocal!=null && Bolsa.Pedido!=PedidoLocal.Concluido)
        {
            falouComNara=true;
            Bolsa.AceitarVisita();
            leitura.Text=$"Nara · Leve o Brumelo até {artesaoLocal.Ficha.Nome} na carpintaria.\nRecompensa de {Inventario.PremioVisita} moedas.";
            duracao=6;
            AtualizarInteracao(0);
            return true;
        }
        bool conhecida=falouComNara;
        falouComNara=true;
        leitura.Text=animal?.Amigo==true
            ? conhecida?"Nara  ·  Que bom rever vocês dois!":"Nara  ·  Um Brumelo já confia em você! Bem-vindos!"
            : Bolsa.Quantidade(Recurso.Fruta)>0?"Nara  ·  Ofereça a fruta com G perto do Brumelo."
            :"Nara  ·  Colha uma fruta com F para o Brumelo da clareira.";
        duracao=5;
        AtualizarInteracao(0);
        return true;
    }

    private void AtualizarVila(float dt)
    {
        if(vila==null || nara==null || guia==null) return;
        AtualizarMoradores(dt);
        var delta=Casa-Jogador.Posicao;
        nara.Raiz.Visible=Mundo.Residente((int)Casa.X,(int)Casa.Y);
        if(nara.Raiz.Visible && PodeExaminar) nara.Avancar(V.Zero,true,dt);
        guia.Visible=atalhos && PodeExaminar;
        if(!guia.Visible) return;
        float angulo=Mathf.Wrap(Mathf.Atan2(-delta.X,delta.Y)-yaw,-Mathf.Pi,Mathf.Pi);
        string seta=Mathf.Abs(angulo)<.13f?"↑":angulo>0?"←":"→";
        guia.Text=delta.Length()<4?"Nara   ·   Guardiã dos Brumelos":
            $"{seta}   {vila.Nome}   ·   Casa do telhado azul   ·   {delta.Length():0} blocos";
    }
}
