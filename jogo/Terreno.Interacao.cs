using Godot;
using Cubetuzas.Exploracao;
using Cubetuzas.Voxels;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private readonly Label mira=new(){Text="•",HorizontalAlignment=HorizontalAlignment.Center,
        VerticalAlignment=VerticalAlignment.Center,Size=new(32,32)};
    private readonly Label leitura=new(){HorizontalAlignment=HorizontalAlignment.Center,
        VerticalAlignment=VerticalAlignment.Center};
    private readonly Panel faixa=new();
    private float duracao;
    private bool PodeExaminar=>!BolsaAberta && !Automatico && atlas==null && vista<0 &&
        Input.MouseMode==Input.MouseModeEnum.Captured;

    private void PrepararInteracao()
    {
        camada.AddChild(mira);
        mira.Draw+=DesenharMira;
        mira.AddThemeFontSizeOverride("font_size",23);
        mira.AddThemeConstantOverride("outline_size",5);
        camada.AddChild(faixa);
        var fundo=new StyleBoxFlat{BgColor=new Color("102131EC")};
        fundo.SetCornerRadiusAll(9);
        faixa.AddThemeStyleboxOverride("panel",fundo);
        faixa.AddChild(leitura);
        leitura.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        leitura.AddThemeFontSizeOverride("font_size",17);
        faixa.MouseFilter=Control.MouseFilterEnum.Ignore;
        leitura.MouseFilter=Control.MouseFilterEnum.Ignore;
        mira.MouseFilter=Control.MouseFilterEnum.Ignore;
        faixa.Hide();
        mira.Hide();
    }

    private void DesenharMira()
    {
        if(mira.Text!="")return;
        var centro=mira.Size/2;
        float carga=ArcoEquipado && disparo.Ativo && disparo.Tempo<BalanceamentoCombate.Arco.Soltura?disparo.Carga:0;
        var cor=carga>=1?new Color("64FFCE"):Colors.White;
        float raio=10-5*carga;
        for(int i=0;i<4;i++)
        {
            var d=Vector2.Right.Rotated(i*Mathf.Pi/2);
            var a=centro+d*raio;
            var b=a+d*5;
            mira.DrawLine(a,b,Colors.Black,4,true);
            mira.DrawLine(a,b,cor,2,true);
        }
        mira.DrawCircle(centro,2,Colors.Black);
        mira.DrawCircle(centro,1,cor);
    }

    private Vector2 CentroMira()=>GetViewport().GetVisibleRect().Size*
        new Vector2(!PodeMirar && terceira && Personagem.Raiz.Visible ? .62f : .5f,.5f);

    private Alvo? Selecionar()
    {
        static V Sim(Vector3 p)=>new(p.X,-p.Z,p.Y);
        return Interacao.Selecionar(Mundo,Jogador.Posicao+V.UnitZ*Cubetuzas.Exploracao.Corpo.Olhos,
            Sim(camera.Position),Sim(camera.ProjectRayNormal(CentroMira())));
    }

    private static string NomeObjeto(byte id)=>id switch {
        96 or 97=>"Caminho",98 or 99=>"Pedra lavrada",100 or 101 or 102=>"Madeira",
        103=>"Parede",>=104 and <=107=>"Telhado",108=>"Lanterna",>=109=>"Decoração",
        >=12 and <=14=>"Carvalho", >=39 and <=41=>"Pinheiro", >=66 and <=68=>"Madeira seca",
        >=15 and <=38 or >=42 and <=65=>"Folhagem",
        69 or 70=>"Pedra",71=>"Tufo de grama",72 or 73=>"Arbusto",
        1 or 78 or 79=>"Rocha",82 or 83=>"Areia",84 or 85=>"Neve",
        86 or 87=>"Solo de floresta",88 or 89=>"Pradaria",90 or 91=>"Solo de savana",
        92 or 93=>"Solo de taiga",94 or 95=>"Solo de selva",_=>"Terreno"
    };

    private void Examinar()
    {
        if(!PodeExaminar) return;
        // Revalidar no evento de tecla, inclusive depois de girar a câmera.
        var alvo=Selecionar();
        leitura.Text=alvo is {} a?NomeObjeto(a.Material)
            :"Aproxime-se e mire em um objeto visível";
        duracao=2.5f;
        AtualizarInteracao(0);
    }

    private void AtualizarInteracao(float dt)
    {
        if(!PodeExaminar)
        {
            duracao=0;
            faixa.Hide();
            mira.Hide();
            return;
        }
        var tamanho=GetViewport().GetVisibleRect().Size;
        mira.Position=CentroMira()-mira.Size/2;
        bool mirar=PodeMirar;
        mira.Text=mirar?"":"•";
        if(mirar && ArcoEquipado && disparo.Ativo)mira.QueueRedraw();
        mira.Visible=mirar || exibirPonto;
        var alvo=Selecionar();
        mira.Modulate=!mirar && alvo.HasValue?new Color("FFCF75"):Colors.White;
        duracao=Mathf.Max(0,duracao-dt);
        var passagem=Portal();
        if(passagem!=null && leitura.Text.StartsWith("Descoberta"))duracao=0;
        if(duracao<=0)
        {
            string dica="";
            if(passagem is {} portal)dica=DentroRuina?"[E]   Cruzar portal · Sair":$"[E]   Entrar · {portal.Nome} · Nv. {NivelRuina(portal)}";
            if(passagem!=null && (DentroRuina || expedicoes.Visitada(passagem.Id)))dica+="   ·   R Nova tentativa";
            else if(FocoMecanismo() is {} acao)dica=acao.Texto;
            else if(PodeConversar())dica=$"E   Conversar com {nara!.Nome}";
            else if(FocoMorador() is {} morador)dica=Atende(morador.Ficha)?$"E   {morador.Ficha.Profissao} · {morador.Ficha.Nome}":$"E   Conversar com {morador.Ficha.Nome}";
            else if(visitanteLua!=null && visitanteLua.Perto(Jogador.Posicao))
                dica="G   Oferecer erva ao Luneco";
            else if(animal is {Amigo:false} && animal.Perto(Jogador.Posicao) && Bolsa.Quantidade(Recurso.Fruta)>0)
                dica=$"G   Oferecer fruta a {animal.Nome}";
            else if(alvo is {} a)
            {
                if(Fonte.Localizar(Mundo,a) is {} f)
                    dica=Bolsa.Colhida(f)?"Planta já colhida":f.Tipo==Recurso.Fruta?"F   Coletar fruta":"F   Coletar erva";
                else if((atalhos || a.Material>=96 || a.Material is 69 or 70) && (!PodeSaquear || FocoSaque()==null))
                    dica="E   Examinar  ·  "+NomeObjeto(a.Material);
            }
            faixa.Visible=dica.Length>0;
            if(!faixa.Visible)return;
            if(leitura.Text!=dica)leitura.Text=dica;
        }
        else faixa.Show();
        faixa.Size=new(Mathf.Min(tamanho.X-24,duracao>0 || passagem!=null || DentroRuina?560:380),duracao>0?62:46);
        faixa.Position=new((tamanho.X-faixa.Size.X)/2,Mathf.Max(0,tamanho.Y-faixa.Size.Y-MargemHud(tamanho)-(barras.Size.Y+29)*EscalaHud(tamanho)));
    }
}
