using Godot;
using System;
using Cubetuzas.Exploracao;

public partial class Terreno
{
    private readonly Control barras=new(){Size=new(304,78),Position=new(16,16),
        MouseFilter=Control.MouseFilterEnum.Ignore,Visible=false};
    private Font cedro=null!;
    private bool atalhos;
    private float stamina=100, descanso;
    private int vidaHud=-1, staminaHud=-1;
    private static readonly string[] coracao=[
        ".rr..rr.","rwwrrrrr","rwrrrrrr","rrrrrrrr",".rrrrrr.","..rrrr..","...rr..."];
    private static readonly string[] raio=[
        "...yyy.","..yyy..","..yy...","yyyyyyy","...yyy.","..yyy..","..yy...",".y....."];

    private void PrepararHud()
    {
        cedro=GD.Load<FontFile>("res://Assets/HUD/CedroPixel.ttf") ?? ThemeDB.FallbackFont;
        camada.AddChild(rotulos);
        rotulos.Draw+=DesenharRotulos;
        camada.AddChild(barras);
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

    // Indicador visual experimental. Não altera velocidade, esquiva ou salvamento.
    private void AtualizarStamina(float dt,bool correndo)
    {
        if(correndo)
        {
            stamina=Math.Max(0,stamina-10*dt);
            descanso=.6f;
        }
        else if(descanso>0)descanso-=dt;
        else stamina=Math.Min(100,stamina+20*dt);
    }

    private void AtualizarHud()
    {
        bool jogo=PodeExaminar && !EditandoGolpe && !ArsenalAberto && menuGrafico is not {Visible:true};
        var tela=GetViewport().GetVisibleRect().Size;
        barras.Visible=jogo;
        rotulos.Size=tela;
        rotulos.Visible=jogo && !atalhos;
        if(rotulos.Visible)rotulos.QueueRedraw();
        ajuda.Visible=!Automatico && !BolsaAberta && atlas==null && !ArsenalAberto && !EditandoGolpe &&
            menuGrafico is not {Visible:true} && (vista>=0 || !jogo || atalhos);
        ajuda.Position=new(16,jogo?105:14);
        ajuda.Size=new(Math.Max(100,tela.X-32),0);
        if(!jogo)
        {
            missao.Hide();
            return;
        }
        int hp=vidaJogador.Exibida, vigor=(int)MathF.Ceiling(stamina);
        if(vidaHud!=hp || staminaHud!=vigor)
        {
            vidaHud=hp;
            staminaHud=vigor;
            barras.QueueRedraw();
        }
        float largura=Math.Clamp(tela.X*.38f,240,detalharMissao?404:310);
        if(objetivo.CustomMinimumSize.X!=largura-24)
        {
            objetivo.CustomMinimumSize=new(largura-24,0);
            missao.ResetSize();
        }
        float limite=tela.Y-missao.Size.Y-90;
        missao.Position=new(6,Mathf.Round(Mathf.Clamp(tela.Y*.35f-12,138,Math.Max(138,limite))));
        if(atalhos)missao.Hide();
    }

    private void DesenharBarras()
    {
        void Caixa(int x,int y,int w,int h,Color cor)=>barras.DrawRect(new Rect2(x,y,w,h),cor);
        void Barra(int y,int atual,int maximo,bool vida)
        {
            var icone=vida?coracao:raio;
            for(int i=0;i<icone.Length;i++)
            for(int j=0;j<icone[i].Length;j++)
                if(icone[i][j]!='.')Caixa(10+j*3,y+5+i*3,5,6,new Color("101010DE"));
            for(int i=0;i<icone.Length;i++)
            for(int j=0;j<icone[i].Length;j++)
            {
                char c=icone[i][j];
                if(c!='.')Caixa(11+j*3,y+6+i*3,3,3,c=='w'?Colors.White:c=='r'?new Color("FF5053"):new Color("FFCE50"));
            }
            Caixa(42,y+9,155,18,new Color("101010D0"));
            Caixa(44,y+11,151,14,new Color("494949C0"));
            int n=atual>0?Math.Max(1,151*atual/maximo):0;
            if(n>0)
            {
                Caixa(44,y+11,n,14,vida?new Color("DB3448"):new Color("42BB62"));
                Caixa(44,y+11,n,3,vida?new Color("FF8A7B"):new Color("A1F774"));
                Caixa(44,y+22,n,3,vida?new Color("AC213E"):new Color("168C57"));
            }
            string valor=$"{atual}/{maximo}";
            var pos=new Vector2(201,y+25);
            barras.DrawStringOutline(cedro,pos,valor,HorizontalAlignment.Right,89,24,3,new Color("101010DC"));
            barras.DrawString(cedro,pos,valor,HorizontalAlignment.Right,89,24,Colors.White);
        }
        Barra(0,vidaHud,(int)Vida.MaximaJogador,true);
        Barra(40,staminaHud,100,false);
    }
}
