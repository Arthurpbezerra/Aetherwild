using System;
using System.Linq;
using Godot;
using Cubetuzas.Exploracao;
using Cubetuzas.WorldGen;

internal partial class MapaAventura : Control
{
    private const int N=Escalas.Mapa,B=Escalas.BlocosPorCelula,L=N*B;
    private Cartografia carta=null!;
    private Povoado vila=null!;
    private Func<Entrada,int> nivel=null!;
    private ImageTexture inteiro=null!,parcial=null!;
    private Vector2 centro,direcao;
    private float zoom=8,tempo;
    private bool arrastando;
    private PinMapa? editar,mover;
    private readonly LineEdit nome=new(){MaxLength=32,PlaceholderText="Nome do PIN",CustomMinimumSize=new(210,36)};
    private readonly HBoxContainer editor=new();
    private readonly Button modo=new(),apagar=new(){Text="Apagar"},mudar=new(){Text="Mover"};
    private readonly Label dica=new();
    private static readonly Color Ouro=new("FFD77C"),Tinta=new("112029"),Azul=new("79ECFF");
    internal Vector2 Posicao {get;private set;}
    internal Action Fechar=null!;
    internal bool Completo {get;private set;}
    private float Escala=>Mathf.Max(1,Mathf.Min(Size.X,Size.Y-118))*zoom/L;
    private Vector2 Meio=>Size*.5f+new Vector2(0,8);
    internal Vector2 Tela(Vector2 p)=>Meio+(p-centro)*new Vector2(1,-1)*Escala;
    internal Vector2 Mundo(Vector2 t)=>centro+(t-Meio)*new Vector2(1,-1)/Escala;
    private void Limitar()=>centro=centro.Clamp(Vector2.Zero,Vector2.One*L);

    internal static Image TerrenoBase(Povoado vila)
    {
        var img=Image.CreateEmpty(N,N,false,Image.Format.Rgba8);
        for(int y=0;y<N;y++)
        for(int x=0;x<N;x++)
        {
            var c=vila.Amostrar(x*B+B/2,y*B+B/2);
            var tinta=new Color(c.Agua>c.Topo?"317D98":c.Superficie switch {
                82 or 83=>"DFC384",84 or 85=>"D5E4E3",86 or 87=>"427951",88 or 89=>"96BA61",
                90 or 91=>"B5AB63",92 or 93=>"46776E",94 or 95=>"30705B",>=96=>"CD9358",_=>"899187"});
            float relevo=Math.Clamp((c.Topo-Escalas.Mar)*.006f,-.25f,.25f);
            img.SetPixel(x,N-1-y,relevo<0?tinta.Darkened(-relevo):tinta.Lightened(relevo));
        }
        return img;
    }

    internal void Iniciar(Image img,Cartografia registro,Povoado mundo,Func<Entrada,int> nivelEntrada,Vector2 p,float yaw)
    {
        carta=registro;
        vila=mundo;
        nivel=nivelEntrada;
        Posicao=centro=p;
        direcao=new(-Mathf.Sin(yaw),-Mathf.Cos(yaw));
        inteiro=ImageTexture.CreateFromImage(img);
        using var fog=Image.CreateEmpty(N,N,false,Image.Format.Rgba8);
        fog.Fill(new Color("1D333D"));
        for(int y=0;y<N;y++)
        for(int x=0;x<N;x++)
            if(carta.Visivel(x,y))fog.SetPixel(x,N-1-y,img.GetPixel(x,N-1-y));
        parcial=ImageTexture.CreateFromImage(fog);
    }

    private Ruinas? planta;
    private int salas;
    internal void IniciarInterior(Ruinas mapa,int reveladas,Vector2 p,float yaw)
    {
        planta=mapa;
        salas=reveladas;
        Posicao=p;
        direcao=new(-Mathf.Sin(yaw),-Mathf.Cos(yaw));
    }

    private void DesenharInterior(Ruinas mapa)
    {
        float escala=Mathf.Min(Size.X,Size.Y-110)/Ruinas.Lado;
        Vector2 Projetar(float x,float y)=>Meio+new Vector2(x-Ruinas.Lado/2,Ruinas.Lado/2-y)*escala;
        bool Conhecida(int i)=>(salas&(1<<i))!=0;
        for(int i=0;i<mapa.Salas.Length;i++)
        {
            if(!Conhecida(i))continue;
            var s=mapa.Salas[i];
            var p=Projetar(s.X,s.Y);
            foreach(var t in mapa.Salas.Where(t=>t.Pai==i || s.Pai>=0 && t==mapa.Salas[s.Pai]))
            {
                var q=Projetar(t.X,t.Y);
                DrawLine(p,p.Lerp(q,.51f),new Color("617779"),(2*Ruinas.MeioCorredor+1)*escala);
            }
        }
        for(int i=0;i<mapa.Salas.Length;i++)
        {
            if(!Conhecida(i))continue;
            var s=mapa.Salas[i];
            var p=Projetar(s.X,s.Y);
            var tamanho=Vector2.One*(2*s.Raio+1)*escala;
            var area=new Rect2(p-tamanho/2,tamanho);
            var cor=s.Tipo switch {TipoSala.Saguao or TipoSala.Entrada or TipoSala.Tesouro=>Ouro,TipoSala.Arena=>new Color("DD95F6"),
                TipoSala.Segredo=>new Color("A4F58A"),_=>Azul};
            DrawRect(area,cor.Darkened(.65f));
            DrawRect(area,cor,false,2);
            if(s.Tipo is TipoSala.Saguao or TipoSala.Entrada or TipoSala.Arena or TipoSala.Tesouro or TipoSala.Segredo)
                DrawString(MenuCedro.Fonte,p+new Vector2(-50,-tamanho.Y/2-4),s.Tipo==TipoSala.Entrada?"Saída":s.Tipo==TipoSala.Saguao?"Saguão":s.Tipo.ToString(),
                    HorizontalAlignment.Center,100,15,cor);
        }
        var pos=Projetar(Posicao.X,Posicao.Y);
        DrawCircle(pos,9,Tinta);
        var lado=direcao.Orthogonal()*7;
        DrawColoredPolygon([pos+direcao*11,pos-direcao*7+lado,pos-direcao*7-lado],Colors.White);
        DrawString(MenuCedro.Fonte,new Vector2(22,36),"RUÍNAS DA FLORESTA    /    "+Enumerable.Range(0,mapa.Salas.Length).Count(Conhecida)+
            " salas descobertas    ·    M voltar",fontSize:20,modulate:Ouro);
    }

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        if(planta!=null)
        {
            // Os controles de PIN pertencem somente à vista do continente.
            foreach(var controle in new Control[]{nome,editor,modo,apagar,mudar,dica})
            {
                controle.Hide();
                AddChild(controle);
            }
            return;
        }
        Theme=MenuCedro.Tema(17);
        TextureFilter=TextureFilterEnum.Nearest;
        var barra=new HBoxContainer{Position=new(16,12)};
        AddChild(barra);
        void Botao(HBoxContainer linha,Button b,Action acao)
        {
            linha.AddChild(b);
            b.FocusMode=FocusModeEnum.None;
            b.Pressed+=acao;
        }
        barra.AddChild(MenuAventura.Texto("  ATLAS   ",22,MenuAventura.Ouro));
        Botao(barra,modo,Alternar);
        Botao(barra,new(){Text="Centralizar"},()=>{centro=Posicao;zoom=6;});
        Botao(barra,new(){Text="Ver mundo"},()=>{centro=Vector2.One*L/2;zoom=1;});
        Botao(barra,new(){Text="Fechar  [M]"},Fechar);
        AddChild(editor);
        editor.Position=new(16,60);
        editor.AddChild(nome);
        nome.TextSubmitted+=_=>Salvar();
        Botao(editor,new(){Text="Salvar PIN"},Salvar);
        Botao(editor,mudar,()=>{mover=editar;FecharEditor();});
        Botao(editor,apagar,()=>{if(editar!=null)carta.Apagar(editar.Id);FecharEditor();});
        Botao(editor,new(){Text="Cancelar"},FecharEditor);
        editor.Hide();
        AddChild(dica);
        dica.MouseFilter=MouseFilterEnum.Ignore;
        dica.AddThemeColorOverride("font_color",Ouro);
        AtualizarModo();
    }
    private void AtualizarModo()=>modo.Text=Completo?"Voltar à exploração":"Ver completo";
    internal void Alternar(){Completo=!Completo;AtualizarModo();}
    private void FecharEditor()
    {
        nome.ReleaseFocus();
        editor.Hide();
        editar=null;
    }
    private void Salvar()
    {
        if(editar==null)return;
        var texto=nome.Text.Trim();
        if(!carta.Marcar(editar with {Nome=texto.Length>0?texto:"PIN"}))return;
        FecharEditor();
    }
    public override void _Input(InputEvent e)
    {
        if(e is InputEventKey {Pressed:true,Keycode:Key.Escape} && (editor.Visible || mover!=null))
        {
            mover=null;
            FecharEditor();
            GetViewport().SetInputAsHandled();
        }
    }
    public override void _GuiInput(InputEvent e)
    {
        if(planta!=null)return;
        if(e is InputEventMouseMotion m && arrastando)
        {
            centro-=m.Relative*new Vector2(1,-1)/Escala;
            Limitar();
        }
        if(e is not InputEventMouseButton b)return;
        if(!b.Pressed){if(b.ButtonIndex==MouseButton.Left)arrastando=false;return;}
        var p=Mundo(b.Position);
        if(b.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown)
        {
            zoom=Math.Clamp(zoom*(b.ButtonIndex==MouseButton.WheelUp?1.25f:.8f),1,32);
            centro+=p-Mundo(b.Position);
            Limitar();
            return;
        }
        if(b.Position.Y<56 || b.Position.Y>Size.Y-44)return;
        bool dentro=p.X>=0 && p.Y>=0 && p.X<L && p.Y<L;
        if(b.ButtonIndex==MouseButton.Left)
        {
            if(mover==null)arrastando=true;
            else if(dentro){carta.Marcar(mover with {X=(int)p.X,Y=(int)p.Y});mover=null;}
        }
        if(b.ButtonIndex!=MouseButton.Right)return;
        mover=null;
        var pin=carta.Pins.OrderBy(i=>Tela(new(i.X,i.Y)).DistanceSquaredTo(b.Position)).FirstOrDefault();
        if(pin!=null && Tela(new(pin.X,pin.Y)).DistanceTo(b.Position)>16)pin=null;
        if(pin==null && (!dentro || carta.Pins.Count>=128))return;
        editar=pin??new(Guid.NewGuid(),(int)p.X,(int)p.Y,"");
        mudar.Visible=apagar.Visible=pin!=null;
        nome.Text=editar.Nome;
        editor.Show();
        nome.GrabFocus();
        nome.SelectAll();
    }

    public override void _Process(double delta)
    {
        tempo+=(float)delta;
        QueueRedraw();
    }
    public override void _Draw()
    {
        DrawRect(new Rect2(Vector2.Zero,Size),new Color("0C181F"));
        if(planta!=null){DesenharInterior(planta);return;}
        var area=new Rect2(Tela(new(0,L)),Vector2.One*(L*Escala));
        DrawTextureRect(Completo?inteiro:parcial,area,false);
        DrawRect(area,new Color("526865"),false,2);
        string legenda=mover!=null?"Clique no destino do PIN   ·   Esc cancelar":
            $"Roda zoom   ·   Arraste o mapa   ·   Direito edita PIN ({carta.Pins.Count}/128)   ·   Ruínas em dourado";
        foreach(var r in vila.Ruinas)
        {
            if(!carta.Descoberta(r.Id))continue;
            var p=Tela(new(r.X+.5f,r.Y+.5f));
            DrawCircle(p,11,Tinta);
            DrawColoredPolygon([p+Vector2.Up*9,p+Vector2.Right*7,p+Vector2.Down*9,p+Vector2.Left*7],Ouro);
            if(p.DistanceTo(GetLocalMousePosition())<18)legenda=$"{r.Nome}    ·    Nível recomendado {nivel(r)}";
        }
        foreach(var pin in carta.Pins)
        {
            var p=Tela(new(pin.X,pin.Y));
            DrawLine(p,p+Vector2.Up*15,Tinta,4);
            DrawCircle(p+Vector2.Up*12,7,Tinta);
            DrawCircle(p+Vector2.Up*12,5,Azul);
            if(p.DistanceTo(GetLocalMousePosition())<17)legenda=pin.Nome+"    ·    Direito para editar";
        }
        var onde=Tela(Posicao);
        float onda=(Mathf.Sin(tempo*4)+1)/2;
        DrawArc(onde,14+6*onda,0,Mathf.Tau,36,new Color(Ouro,1-.7f*onda),2,true);
        DrawCircle(onde,12,Tinta);
        var lado=direcao.Orthogonal();
        DrawColoredPolygon([onde+direcao*14,onde-direcao*8+lado*8,onde-direcao*4,onde-direcao*8-lado*8],Colors.White);
        DrawRect(new Rect2(0,0,Size.X,56),Tinta);
        DrawRect(new Rect2(0,Size.Y-44,Size.X,44),Tinta);
        DrawString(MenuCedro.Fonte,new Vector2(Size.X-169,34),Completo?"COMPLETO":"EXPLORAÇÃO",fontSize:17,modulate:Ouro);
        dica.Position=new(20,Size.Y-34);
        dica.Text=legenda;
    }
}
