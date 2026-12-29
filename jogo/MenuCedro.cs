using Godot;
using System;

// A mesma fonte do HUD, com contraste independente da iluminação do cenário.
internal static class MenuCedro
{
    internal const string Fundo="171A19", Superficie="242926", Texto="FFF8E9",
        Secundario="C0CEC3", Destaque="FFCF75", Ativo="88E4AD";
    internal static Font Fonte=>GD.Load<FontFile>("res://Assets/HUD/CedroPixel.ttf") ?? ThemeDB.FallbackFont;

    internal static StyleBoxFlat Caixa(string cor,int x,int y)
    {
        var estilo=new StyleBoxFlat{BgColor=new Color(cor),AntiAliasing=false,
            ContentMarginLeft=x,ContentMarginRight=x,ContentMarginTop=y,ContentMarginBottom=y};
        estilo.SetCornerRadiusAll(3);
        estilo.CornerDetail=1;
        return estilo;
    }

    internal static Theme Tema(int tamanho=20)
    {
        var tema=new Theme{DefaultFont=Fonte,DefaultFontSize=tamanho};
        var foco=Caixa("00000000",0,0);
        foco.SetBorderWidthAll(2);
        foco.BorderColor=new Color(Ativo);
        var selecionado=Caixa("24533D",10,6);
        selecionado.BorderWidthLeft=4;
        selecionado.BorderColor=new Color(Ativo);
        foreach(string tipo in new[]{"Button","OptionButton"})
        {
            tema.SetStylebox("normal",tipo,Caixa("323934",10,6));
            tema.SetStylebox("hover",tipo,Caixa("434D45",10,6));
            tema.SetStylebox("pressed",tipo,selecionado);
            tema.SetStylebox("hover_pressed",tipo,selecionado);
            tema.SetStylebox("disabled",tipo,Caixa("272B28",10,6));
            tema.SetStylebox("focus",tipo,foco);
            tema.SetColor("font_color",tipo,new Color(Texto));
            tema.SetColor("font_hover_color",tipo,new Color(Destaque));
            tema.SetColor("font_pressed_color",tipo,new Color(Ativo));
            tema.SetColor("font_disabled_color",tipo,new Color("99A39A"));
        }
        tema.SetColor("font_color","Label",new Color(Texto));
        tema.SetStylebox("panel","PopupMenu",Caixa(Fundo,8,8));
        tema.SetStylebox("hover","PopupMenu",selecionado);
        tema.SetColor("font_hover_color","PopupMenu",new Color(Ativo));
        tema.SetConstant("v_separation","PopupMenu",9);
        tema.SetStylebox("slider","HSlider",Caixa("434D45",2,3));
        tema.SetStylebox("grabber_area","HSlider",Caixa(Ativo,2,3));
        tema.SetStylebox("grabber_area_highlight","HSlider",Caixa(Destaque,2,3));
        tema.SetStylebox("focus","HSlider",foco);
        tema.SetStylebox("separator","HSeparator",Caixa("485049",0,1));
        return tema;
    }

    internal static PanelContainer Abrir(ColorRect cortina)
    {
        cortina.Color=new Color("090B0BB8");
        cortina.Theme=Tema();
        cortina.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var painel=new PanelContainer();
        painel.AddThemeStyleboxOverride("panel",Caixa("181C19F5",24,20));
        cortina.AddChild(painel);
        void Ajustar()
        {
            var tamanho=painel.GetCombinedMinimumSize();
            if(tamanho.X<=0 || tamanho.Y<=0)return;
            float escala=Math.Clamp(Math.Min((cortina.Size.X-24)/tamanho.X,(cortina.Size.Y-24)/tamanho.Y),.01f,1);
            painel.Size=tamanho;
            painel.Scale=Vector2.One*escala;
            painel.Position=((cortina.Size-tamanho*escala)/2).Round();
        }
        cortina.Resized+=Ajustar;
        painel.MinimumSizeChanged+=Ajustar;
        cortina.VisibilityChanged+=Ajustar;
        Ajustar();
        return painel;
    }

    internal static void Principal(Button botao)
    {
        botao.AddThemeStyleboxOverride("normal",Caixa("285C41",12,8));
        botao.AddThemeStyleboxOverride("hover",Caixa("367856",12,8));
        botao.AddThemeColorOverride("font_color",new Color("CEFFE0"));
    }

    internal static Control Icone(bool fruta)
    {
        var icone=new Control{CustomMinimumSize=new(40,40),MouseFilter=Control.MouseFilterEnum.Ignore};
        string[] pixels=fruta?
            ["....gg..","...gg...",".rr.rrr.","rwwrrrrr","rwrrrrrr","rrrrrrrd",".rrrrdd.","..dd.dd."]:
            ["......g.","gg...gg.","ggg.gg..",".gg.g...","...ggggg",".gggggg.","gg.g....","..g....."];
        icone.Draw+=()=>{
            for(int y=0;y<8;y++)
            for(int x=0;x<8;x++)
            {
                char p=pixels[y][x];
                if(p=='.')continue;
                var cor=p switch {'g'=>y<4?"A4EC75":"58B571",'w'=>"FFD6C0",'d'=>"B43542",_=>"F65C54"};
                icone.DrawRect(new Rect2(4+x*4,4+y*4,4,4),new Color(cor));
            }
        };
        return icone;
    }
}
