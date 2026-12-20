using Godot;
using System;
using System.Linq;
using System.Collections.Generic;
using Cubetuzas.Voxels;
using V=System.Numerics.Vector3;

public partial class EstudoD : Node
{
    // F6 abre o estúdio. Cada unidade de desenho equivale a meio voxel da figura.
    [Export] public bool Espada {get;set;}=true;
    [Export] public bool Mochila {get;set;}=true;
    [Export] public float AberturaMaos {get;set;}=15;
    [Export] public float InclinacaoMaos {get;set;}=17;
    [Export] public bool Crista {get;set;}
    [Export] public Color Cabelo {get;set;}=new("80428F");
    [Export] public Color Tunica {get;set;}=new("118F98");
    Node3D modelo=null!;
    float giro=-30;

    public override void _UnhandledKeyInput(InputEvent evento)
    {
        if(evento is not InputEventKey {Pressed:true,Echo:false} tecla) return;
        if(tecla.Keycode==Key.Enter)
        {
            GetTree().ChangeSceneToFile("res://Terreno.tscn");
            return;
        }
        if(tecla.Keycode==Key.Left) giro-=15;
        if(tecla.Keycode==Key.Right) giro+=15;
        modelo.RotationDegrees=new(0,giro,0);
        if(tecla.Keycode is Key.E or Key.M)
        {
            var item=modelo.GetNode<Node3D>(tecla.Keycode==Key.E?"Espada":"Mochila");
            item.Visible=!item.Visible;
        }
    }
    public override async void _Ready()
    {
        try
        {
            var cena=GD.Load<PackedScene>("res://Terreno.tscn").Instantiate<Terreno>();
            cena.Automatico=true;
            cena.FiguraAnterior=true;
            AddChild(cena);
            var atual=cena.Personagem.Raiz;
            foreach(var osso in atual.GetChild(0).GetChildren())
                osso.GetChild<MeshInstance3D>(0).Layers=2;
            modelo=new Cubetuzas.Figuras.ModeloD{Crista=Crista,Paleta=new(){Cabelo=Cabelo,Tunica=Tunica},Mochila=Mochila,Espada=Espada,
                AberturaMaos=AberturaMaos,InclinacaoMaos=InclinacaoMaos}.Criar(true);
            AddChild(modelo);
            var cam=GetViewport().GetCamera3D()!;
            var ambiente=cam.Environment;
            var inicio=cam.Transform;
            var angulo=atual.Rotation;
            var centro=atual.Position+Vector3.Up*(12.5f/11);
            bool captura=OS.GetCmdlineUserArgs().Contains("--capturar");
            atual.Visible=false;
            cam.CullMask=2;
            cam.Environment=null;
            cam.SetOrthogonal(3.2f,.05f,100);
            cam.LookAtFromPosition(centro+new Vector3(0,6,20),centro);
            modelo.Position=atual.Position;
            modelo.Scale=Vector3.One/11;
            modelo.RotationDegrees=new(0,giro,0);
            if(!captura)
            {
                AddChild(new Label{Text="← →  Girar     E  Espada     M  Mochila     Enter  Explorar",Position=new(18,14)});
                GD.Print("Modelo D ativo");
                return;
            }
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            using(var fotoD=GetViewport().GetTexture().GetImage())
                fotoD.SavePng("res://testes/etapa-11a.2/aventureiro.png");
            using(var detalhe=Image.CreateEmpty(1000,480,false,Image.Format.Rgba8))
            {
                for(int lado=0;lado<2;lado++)
                {
                    modelo.RotationDegrees=new(0,lado==0?-30:155,0);
                    cam.LookAtFromPosition(centro+new Vector3(0,lado==0?7:12,20),centro);
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    using var vista=GetViewport().GetTexture().GetImage();
                    detalhe.BlitRect(vista,new Rect2I(200,60,500,480),new Vector2I(500*lado,0));
                }
                detalhe.SavePng("res://testes/etapa-11a.2/cabelo.png");
            }
            modelo.GetNode<Node3D>("Espada").Visible=false;
            using var painel=Image.CreateEmpty(1360,700,false,Image.Format.Rgba8);
            painel.Fill(new Color("0d1829"));
            var texto=new Label{HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
            AddChild(texto);
            texto.AddThemeFontSizeOverride("font_size",18);
            var nomes=new[]{"Frente","Perfil","Costas","Floresta","Lago"};
            for(int v=0;v<5;v++)
            {
                int largura=v<3?220:330;
                int linha=v<3?0:348;
                int coluna=v<3?10+v*450:15+(v-3)*670;
                if(v==4) cena.Reiniciar(true);
                for(int i=0;i<2;i++)
                {
                    int x=coluna+i*largura;
                    atual.Visible=modelo.Visible=false;
                    cam.CullMask=2;
                    cam.Environment=null;
                    texto.Visible=true;
                    texto.Text=nomes[v]+"  /  "+(i==0?"Atual":"Modelo D");
                    texto.AddThemeColorOverride("font_color",new Color(i==0?"ced9ea":"66e7d0"));
                    texto.Size=new(largura,40);
                    texto.Position=new(450-largura/2,280);
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    using var legenda=GetViewport().GetTexture().GetImage();
                    painel.BlitRect(legenda,new Rect2I(450-largura/2,280,largura,40),new Vector2I(x,linha+6));
                    texto.Visible=false;
                    if(v<3)
                    {
                        cam.SetOrthogonal(60f/11,.05f,100);
                        cam.LookAtFromPosition(centro+Vector3.Back*20,centro);
                        atual.RotationDegrees=new(0,new[]{0,-90,180}[v],0);
                    }
                    else
                    {
                        cam.Environment=ambiente;
                        cam.CullMask=3;
                        cam.SetPerspective(75,.05f,4000);
                        if(v==3) { cam.Transform=inicio; atual.Rotation=angulo; }
                    }
                    modelo.Transform=new Transform3D(atual.Basis.Scaled(Vector3.One/11),atual.Position);
                    atual.Visible=i==0;
                    modelo.Visible=i==1;
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    using var foto=GetViewport().GetTexture().GetImage();
                    painel.BlitRect(foto,new Rect2I(450-largura/2,150,largura,300),new Vector2I(x,linha+46));
                    if(v==0)
                    {
                        painel.FillRect(new Rect2I(x+9,linha+71,2,250),new Color("527283"));
                        foreach(int h in new[]{0,11,22,25})
                            painel.FillRect(new Rect2I(x+9,linha+320-h*10,9,2),new Color("eec271"));
                    }
                }
            }
            if(painel.SavePng("res://testes/etapa-11a.2/comparacao.png")!=Error.Ok) throw new Exception("PNG");
            GD.Print("PASS prancha");
            GetTree().Quit();
        }
        catch(Exception e){ GD.PushError(e.ToString()); GetTree().Quit(1); }
    }
}
