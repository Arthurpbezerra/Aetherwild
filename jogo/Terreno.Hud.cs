using Godot;
using Cubetuzas.Figuras;
using System;
using Cubetuzas.Exploracao;

public partial class Terreno
{
    private readonly Control barras=new(){Size=new(500,82),
        MouseFilter=Control.MouseFilterEnum.Ignore,Visible=false};
    private readonly Progressao progressao=new();
    private readonly Label avisoXp=new(){HorizontalAlignment=HorizontalAlignment.Center,
        MouseFilter=Control.MouseFilterEnum.Ignore,Visible=false};
    private float tempoXp;
    private void Premiar(int pontos)
    {
        int nivel=progressao.Nivel;
        int ganho=progressao.Receber(pontos);
        if(ganho==0)return;
        bool subiu=progressao.Nivel>nivel;
        if(subiu)RecalcularAtributos();
        barras.QueueRedraw();
        tempoXp=subiu?3:1.6f;
        avisoXp.Text=subiu?$"Nível {progressao.Nivel}   ·   +{ganho} XP":$"+{ganho} XP";
        avisoXp.AddThemeFontSizeOverride("font_size",subiu?32:22);
        if(subiu)SomDe(Som.Nivel);
    }
    private Font cedro=null!;
    private readonly Label estadosAtivos=new(){HorizontalAlignment=HorizontalAlignment.Center,
        MouseFilter=Control.MouseFilterEnum.Ignore,Visible=false};
    private int slotsHud;
    private Classe? classeHud;
    private bool atalhos;
    private readonly Recursos recursos=new();
    private int vidaHud=-1, manaHud=-1;
    private bool combateHud,exaustoHud,consultandoXp;
    private float fracaoFolego=-1;
    private readonly Control arcoFolego=new(){Size=new(80,80),Visible=false,MouseFilter=Control.MouseFilterEnum.Ignore};
    private static readonly Rect2 areaXp=new(50,58,446,24);
    private static float EscalaHud(Vector2 tela)=>Mathf.Clamp(Mathf.Min((tela.X-24)/500,tela.Y/540),.1f,tela.Y>=1080?1.5f:1f);
    private static float MargemHud(Vector2 tela)=>Mathf.Round(18*EscalaHud(tela));

    private void AtualizarRecursosHud(Vector2 tela)
    {
        bool visivel=!Automatico && vista<0 && atlas==null && !BolsaAberta &&
            !EditandoGolpe && !ArsenalAberto && menuGrafico is not {Visible:true};
        barras.Visible=visivel;
        if(!visivel){arcoFolego.Hide();return;}

        float escala=EscalaHud(tela);
        barras.Scale=Vector2.One*escala;
        barras.Position=new Vector2((tela.X-barras.Size.X*escala)/2,
            tela.Y-barras.Size.Y*escala-MargemHud(tela)).Round();
        bool consultar=Input.MouseMode==Input.MouseModeEnum.Visible && areaXp.HasPoint(barras.GetLocalMousePosition());
        informeMagia.Visible=tempoInforme>0;
        string estado=habilidades.Furia>0?$"Fúria   +{(habilidades.Multiplicador-1)*100:0.#}% dano físico   {Math.Ceiling(habilidades.Furia)} s":
            habilidades.Veu>0?$"Invisibilidade   {Math.Ceiling(habilidades.Veu)} s":
            habilidades.Barreira>0?$"Barreira   dano bloqueado   {Math.Ceiling(habilidades.Barreira)} s":"";
        estadosAtivos.Visible=estado!="";
        if(estadosAtivos.Text!=estado)estadosAtivos.Text=estado;
        int estadoSlots=0;
        for(int i=0;i<3;i++)
            if(Habilidade.Buscar(ClasseAtiva,i) is {} arte)
            {
                if(!arte.Aceita(Personagem.Arma,Personagem.Escudo))estadoSlots|=1<<i;
                if(habilidades.Restante(arte)>0)estadoSlots|=8<<i;
            }
        if(classeHud!=ClasseAtiva || slotsHud!=estadoSlots || estadoSlots>=8)
        {
            slotsHud=estadoSlots;
            classeHud=ClasseAtiva;
            barras.QueueRedraw();
        }
        var saldo=recursos.Estado;
        int hp=vidaJogador.Exibida, mana=(int)saldo.Mana;
        if(vidaHud!=hp || manaHud!=mana || combateHud!=recursos.EmCombate || consultar!=consultandoXp)
        {
            vidaHud=hp;
            manaHud=mana;
            combateHud=recursos.EmCombate;
            consultandoXp=consultar;
            barras.QueueRedraw();
        }

        arcoFolego.Visible=saldo.Stamina<atributos.StaminaMaxima;
        if(!arcoFolego.Visible)return;
        var centro=tela*.5f;
        if(terceira && Personagem.Raiz.Visible)
        {
            var torso=Personagem.Raiz.GlobalPosition+Vector3.Up*Personagem.Raiz.Scale.Y;
            if(!camera.IsPositionBehind(torso))
            {
                var pos=camera.UnprojectPosition(torso);
                var lateral=camera.UnprojectPosition(torso+camera.GlobalBasis.X*Personagem.Raiz.Scale.Y);
                centro=pos+Vector2.Right*Mathf.Max(38*escala,lateral.X-pos.X);
            }
        }
        else centro.X+=64*escala;
        centro.X=Mathf.Clamp(centro.X,42*escala,Mathf.Max(42*escala,tela.X-44*escala));
        centro.Y=Mathf.Clamp(centro.Y,44*escala,Mathf.Max(44*escala,barras.Position.Y-48*escala));
        arcoFolego.Scale=Vector2.One*escala;
        arcoFolego.Position=(centro-Vector2.One*40*escala).Round();
        float fracao=saldo.Stamina/atributos.StaminaMaxima;
        if(fracao!=fracaoFolego || saldo.Exausto!=exaustoHud)
        {
            fracaoFolego=fracao;
            exaustoHud=saldo.Exausto;
            arcoFolego.QueueRedraw();
        }
    }

    private void DesenharFolego()
    {
        var centro=new Vector2(40,40);
        const float inicio=-Mathf.Pi/2;
        float fim=inicio+Mathf.Pi*fracaoFolego;
        arcoFolego.DrawArc(centro,32,inicio,-inicio,52,new Color("13170FE6"),8,true);
        arcoFolego.DrawArc(centro,32,inicio,-inicio,52,new Color(exaustoHud?"854639":"4C5844"),5,true);
        if(fracaoFolego<=0)return;
        arcoFolego.DrawArc(centro,32,inicio,fim,52,new Color(exaustoHud?"FFB35B":"94DF58"),5,true);
        arcoFolego.DrawArc(centro,34,inicio,fim,52,new Color(exaustoHud?"FFDA81":"DDFFA6"),1,true);
    }

    private void PrepararHud()
    {
        cedro=MenuCedro.Fonte;
        camada.AddChild(rotulos);
        rotulos.Draw+=DesenharRotulos;
        camada.AddChild(arcoFolego);
        arcoFolego.Draw+=DesenharFolego;
        camada.AddChild(barras);
        camada.AddChild(avisoXp);
        barras.AddChild(estadosAtivos);
        estadosAtivos.Position=new(0,-56);
        estadosAtivos.Size=new(500,26);
        estadosAtivos.AddThemeFontOverride("font",cedro);
        estadosAtivos.AddThemeFontSizeOverride("font_size",19);
        estadosAtivos.AddThemeColorOverride("font_color",new Color("FFDC87"));
        estadosAtivos.AddThemeConstantOverride("outline_size",4);
        barras.AddChild(informeMagia);
        informeMagia.Position=new(0,-30);
        informeMagia.Size=new(500,28);
        informeMagia.AddThemeFontOverride("font",cedro);
        informeMagia.AddThemeFontSizeOverride("font_size",20);
        informeMagia.AddThemeConstantOverride("outline_size",4);
        avisoXp.AddThemeFontOverride("font",cedro);
        avisoXp.AddThemeColorOverride("font_color",new Color(MenuCedro.Destaque));
        avisoXp.AddThemeColorOverride("font_outline_color",new Color("101010DC"));
        avisoXp.AddThemeConstantOverride("outline_size",4);
        barras.Draw+=DesenharBarras;
        foreach(var label in new[]{tituloMissao,objetivo,comandoMissao,leitura})
        {
            label.AddThemeFontOverride("font",cedro);
            label.AddThemeFontSizeOverride("font_size",label==tituloMissao?24:20);
            label.AddThemeColorOverride("font_outline_color",new Color("101010DC"));
            label.AddThemeConstantOverride("outline_size",3);
            label.AddThemeColorOverride("font_shadow_color",new Color("00000090"));
            label.AddThemeConstantOverride("shadow_offset_y",2);
        }
        tituloMissao.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        objetivo.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        leitura.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        var moldura=new StyleBoxEmpty();
        moldura.SetContentMarginAll(12);
        missao.AddThemeStyleboxOverride("panel",moldura);
        faixa.AddThemeStyleboxOverride("panel",moldura);
        ajuda.AutowrapMode=TextServer.AutowrapMode.WordSmart;
    }

    private void AtualizarHud()
    {
        bool jogo=PodeExaminar && !EditandoGolpe && !ArsenalAberto && menuGrafico is not {Visible:true};
        var tela=GetViewport().GetVisibleRect().Size;
        AtualizarRecursosHud(tela);
        avisoXp.Visible=jogo && tempoXp>0;
        if(avisoXp.Visible)
        {
            avisoXp.Size=new(tela.X,44);
            avisoXp.Position=new(0,Mathf.Round(tela.Y*.19f+tempoXp*6));
            avisoXp.Modulate=new Color(1,1,1,Mathf.Min(1,tempoXp*2));
        }
        rotulos.Size=tela;
        rotulos.Visible=jogo && !atalhos;
        if(rotulos.Visible)rotulos.QueueRedraw();
        ajuda.Visible=!Automatico && !BolsaAberta && atlas==null && !ArsenalAberto && !EditandoGolpe &&
            menuGrafico is not {Visible:true} && (vista>=0 || !jogo || atalhos);
        ajuda.Position=new(16,14);
        ajuda.Size=new(Math.Max(100,tela.X-32),0);
        if(!jogo)
        {
            missao.Hide();
            return;
        }
        float largura=Math.Clamp(tela.X*.38f,240,detalharMissao?404:310);
        if(objetivo.CustomMinimumSize.X!=largura-24)
        {
            objetivo.CustomMinimumSize=new(largura-24,0);
            missao.ResetSize();
        }
        float limite=barras.Position.Y-missao.Size.Y-30;
        missao.Position=new(6,Mathf.Round(Mathf.Clamp(tela.Y*.35f-12,64,Math.Max(64,limite))));
        if(atalhos)missao.Hide();
    }

    private void DesenharBarras()
    {
        void Caixa(int x,int y,int w,int h,string cor)
        {
            if(w>0)barras.DrawRect(new Rect2(x,y,w,h),new Color(cor));
        }
        void Texto(string valor,int x,int y,int largura,int tamanho,string cor)
        {
            var ponto=new Vector2(x,y);
            barras.DrawStringOutline(cedro,ponto,valor,HorizontalAlignment.Center,largura,tamanho,3,new Color("100E0CEE"));
            barras.DrawString(cedro,ponto,valor,HorizontalAlignment.Center,largura,tamanho,new Color(cor));
        }
        // Metal escurecido com filetes de luz e cantos em degraus.
        void Moldura(int x,int y,int w,int h)
        {
            Caixa(x+2,y-1,w-4,h+3,"120F0DE8");
            Caixa(x-1,y+2,w+2,h-4,"120F0DE8");
            Caixa(x+2,y,w-4,h,"79664B");
            Caixa(x,y+2,w,h-4,"79664B");
            Caixa(x+3,y,w-6,1,"B6A17A");
            Caixa(x+2,y+2,w-4,h-4,"171615");
            Caixa(x+3,y+3,w-6,h-6,"302C27");
        }
        void Medidor(int y,int atual,int maximo,string cor,string luz,string sombra)
        {
            Moldura(4,y,322,22);
            int n=Mathf.RoundToInt(316f*atual/maximo);
            if(atual>0)n=Math.Max(1,n);
            Caixa(7,y+3,n,16,cor);
            Caixa(7,y+3,n,2,luz);
            Caixa(7,y+16,n,3,sombra);
            Caixa(7,y+5,n,5,"FFFFFF12");
            Texto($"{atual} / {maximo}",4,y+17,322,17,"FFF3D9");
        }
        Medidor(4,vidaHud,(int)vidaJogador.Maxima,"932921","CF6450","541418");
        Medidor(32,manaHud,atributos.ManaMaxima,"225289","5E9AC7","153251");
        // Atalho e custo permanecem visíveis durante a recarga.
        for(int i=0;i<3;i++)
        {
            int x=338+i*54;
            Moldura(x,4,49,50);
            Caixa(x+4,8,41,42,"201F1D");
            Caixa(x+5,9,39,39,"272725");
            if(Habilidade.Buscar(classeHud,i) is {} arte)
            {
                bool aceita=(slotsHud&(1<<i))==0;
                float restante=habilidades.Restante(arte);
                PainelArtes.Desenhar(barras,arte,x+17,9,3,aceita && manaHud>=arte.Mana?
                    PainelArtes.Cor(arte.Classe):new Color("847E76"));
                if(restante>0)
                {
                    Caixa(x+4,8,41,26,"111318DA");
                    Texto(Math.Ceiling(restante).ToString("0"),x,28,49,17,"FFFFFF");
                }
                Texto((i+1).ToString(),x+2,22,15,15,"FFCE85");
                Texto(aceita?arte.Mana.ToString("0"):"X",x,47,49,15,!aceita || arte.Mana>manaHud?"FF8274":"A5DFFF");
            }
            for(int j=0;j<2;j++)
            {
                int canto=x+3+42*j;
                Caixa(canto-6*j,7,7,1,"BDAC88");
                Caixa(canto,7,1,7,"BDAC88");
                Caixa(canto-6*j,50,7,1,"928060");
                Caixa(canto,44,1,7,"928060");
            }
        }

        int custo=Progressao.Custo(progressao.Nivel);
        float xp=progressao.Maximo?1:progressao.Parcial/(float)custo;
        Texto($"Nv. {progressao.Nivel}",0,76,51,17,"E6D2A1");
        Moldura(53,64,442,12);
        int cheio=xp>0?Math.Max(1,(int)(436*xp)):0;
        Caixa(56,67,cheio,6,"A87B19");
        Caixa(56,67,cheio,1,"E3B94F");
        Caixa(56,72,cheio,1,"604212");
        for(int i=1;i<10;i++)Caixa(56+Mathf.RoundToInt(43.6f*i),66,1,8,"1C180FBA");
        if(consultandoXp)
        {
            string texto=progressao.Maximo?"Nível máximo   ·   100%":
                $"{progressao.Parcial} / {custo} XP   ·   {xp*100:0.0}% para o nível {progressao.Nivel+1}";
            Moldura(50,-48,400,36);
            Texto(texto,50,-24,400,19,"FFE4A0");
        }
        else if(combateHud)Texto("Em combate",0,-7,500,18,"FFD5A0");
    }
}
