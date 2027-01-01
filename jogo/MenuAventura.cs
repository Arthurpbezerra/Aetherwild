using Godot;

internal static class MenuAventura
{
    internal const string Ouro="E6BC73",Claro="F5EAD4",Verde="99DBB7",Cinza="BDC9CF";

    internal static StyleBoxFlat Caixa(string fundo,string borda,int x=8,int y=5,int espessura=1)
    {
        var estilo=MenuCedro.Caixa(fundo,x,y);
        estilo.SetBorderWidthAll(espessura);
        estilo.BorderColor=new Color(borda);
        return estilo;
    }

    internal static void Moldura(PanelContainer painel)
    {
        var fundo=Caixa("1A252EF9","AC8350",24,18,2);
        fundo.ShadowColor=new Color("08070599");
        fundo.ShadowSize=9;
        painel.AddThemeStyleboxOverride("panel",fundo);
        painel.Draw+=()=>{
            var tamanho=painel.Size;
            painel.DrawRect(new Rect2(5,5,tamanho.X-10,tamanho.Y-10),new Color("5A5042"),false,1);
            foreach(int x in new[]{1,-1})
            foreach(int y in new[]{1,-1})
            {
                var p=new Vector2(x==1?0:tamanho.X,y==1?0:tamanho.Y);
                void Traco(int a,int b,int c,int d,string cor)
                    =>painel.DrawLine(p+new Vector2(x*a,y*b),p+new Vector2(x*c,y*d),new Color(cor),2);
                Traco(3,3,30,3,Ouro);
                Traco(3,3,3,30,Ouro);
                Traco(3,18,18,3,"C1995F");
                Traco(5,9,9,5,Ouro);
            }
        };
        painel.Resized+=painel.QueueRedraw;
    }

    internal static PanelContainer Quadro(Control pai,Control filho)
    {
        var q=new PanelContainer();
        q.AddThemeStyleboxOverride("panel",Caixa("111C24","45535B",10,6));
        pai.AddChild(q);
        q.AddChild(filho);
        return q;
    }

    internal static Label Texto(string texto,int tamanho=18,string cor=Claro)
    {
        var l=new Label{Text=texto,VerticalAlignment=VerticalAlignment.Center};
        l.AddThemeColorOverride("font_color",new Color(cor));
        l.AddThemeFontSizeOverride("font_size",tamanho);
        return l;
    }

    internal static void Botao(Button b,bool ouro=false)
    {
        b.AddThemeStyleboxOverride("normal",Caixa(ouro?"674A29":"293843",ouro?"CAA065":"57656A",10,7));
        b.AddThemeStyleboxOverride("hover",Caixa(ouro?"855F32":"374D59",Ouro,10,7));
        b.AddThemeStyleboxOverride("pressed",Caixa("4D3923",Ouro,10,7));
        b.AddThemeStyleboxOverride("hover_pressed",Caixa("674A29",Ouro,10,7));
        b.AddThemeColorOverride("font_pressed_color",new Color(Ouro));
        b.MouseDefaultCursorShape=Control.CursorShape.PointingHand;
    }

    // Cada desenho ocupa uma grade de 12 × 12. Não depende de glifos do sistema.
    internal static Texture2D Icone(string id,int escala=3)
    {
        string desenho=id switch {
            "Moeda"=>"....yyyy/...ywwwyy/..ywyyyyyb/.ywyybbyyyb/.ywybyybyyb/.yyybyybyyb/.yyybyybyyb/.yyyybbyyyb/..yyyyyyyb/...byyyyb/....bbbb",
            "Capacete"=>"...wwwww/..wwwwwww/.wwwwwwwww/.wwwwwwwww/wwwwwwwwwww/..ww.w.ww/.ww..w..ww/.ww.....ww/.w.......w",
            "Peitoral"=>"..ww...ww/.wwww.wwww/wwwwwwwwwww/ww.wwwww.ww/...wwwww/...ww.ww/...wwwww/...wwwww/..wwwwwww",
            "Calcas"=>".wwwwwwww/.wwwwwwww/.www..www/.www..www/.www..www/.www..www/.www..www/.www..www",
            "Luvas"=>"..w.w.w/.wwwwwww/.wwwwwww/.wwwwwww..w/.wwwwwwwww/..wwwwwww/...wwwww/...wwwww",
            "Botas"=>"..wwwww/..wwwww/...www/...www/...wwwww/...wwwwwww/..wwwwwwww/..wwwwwwww",
            "Colar"=>"w.........w/ww.......ww/.ww.....ww/..ww...ww/...ww.ww/....yyy/...ycccy/...ycccy/....yyy/.....y",
            "Anel"=>"....cc/..yywwyy/.yy....yy/.y......y/.y......y/.yy....yy/..yy..yy/...yyyy",
            "Fruta"=>"......g/.....ggg/.....b/..rrr.rrr/.rwwrrrrrr/.rwrrrrrrd/.rrrrrrrdd/.rrrrrrrdd/..rrrrrdd/...dd.dd",
            "Erva"=>".........g/.......ggg/..g...gggg/..gg.gggv/..ggggvv/..vgggv..gg/...vvgggggg/.ggg.gggvv/...ggg../....v/....v",
            "Espada"=>".........ww/........wsw/.......wss/......wss/.....wss/..y.wss/...yss/....y/...b.y/..b...y/.y",
            "Adaga"=>"........www/.......wss/......wss/.....wss/..y.wss/...yss/....y/...b.y/..b...y/.y",
            "Machado"=>"....bb/...byybbb/..byyywww/.b..bbsss/....b.sss/....b..ss/...b...ww/...b....w/..b/..b/.y",
            "Arco"=>".......yy/......y.b/.....y...b/....s....y/...s.....y/..s......b/.s......b/s......b/.ss...y/...ssy/....y",
            "Cajado"=>".......yy/......yccy/......ycwy/......byy/.....by/....bb/...bb/..bb/.bb/b",
            "Resistencia" or "Escudo"=>".....ww/...wwssww/.wwssssssww/.wsswwssssw/.wsswwssssw/.wsswwssssw/..wsswsssw/..wsswsssw/...wwssww/.....ww",
            "Vitalidade"=>"../..rrr..rrr/.rwrrr rrrr/.rwrrrrrrrr/.rrrrrrrrrd/..rrrrrrdd/...rrrrdd/....rrdd/.....rd/.....d",
            "Destreza"=>"...yyy/...ybb/...ybb/..ybb/...bb/..bbbb..bb/..bbbbbbbb/..yyyyyyyy/..bbbbbbbb",
            "Inteligencia"=>"../.yyyyyyyyy/.ywwwwwwww/.ywwssssww/.ywwwwwwww/.ywwssssww/.ywwwwwwww/.ywwwwwwww/.ybbbbbbbb/.yyyyyyyyy",
            _=>"....yyyy/...ybbby/..yyyyyyyy/..ybbbbbbby/..ybbbbbbby/..yyyyyyyyy/..ybbwwbbby/..ybbbbbbby/..ybbbbbbby/..yyyyyyyyy"
        };
        var img=Image.CreateEmpty(12*escala,12*escala,false,Image.Format.Rgba8);
        var linhas=desenho.Split('/');
        for(int y=0;y<linhas.Length;y++)
        for(int x=0;x<linhas[y].Length;x++)
        {
            var hex=linhas[y][x] switch {
                'r'=>"EA5549",'d'=>"A93233",'g'=>"93D45F",'v'=>"46895D",'y'=>"E6B760",
                'b'=>"9A6239",'s'=>"8CA6BD",'w'=>"FFF4D8",'c'=>"54CAEF",_=>null};
            if(hex!=null)img.FillRect(new Rect2I(x*escala,y*escala,escala,escala),new Color(hex));
        }
        return ImageTexture.CreateFromImage(img);
    }
}
