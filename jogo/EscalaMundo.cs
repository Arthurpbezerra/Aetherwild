using Godot;
using Cubetuzas.Figuras;

public partial class EscalaMundo : Node3D
{
    private readonly Node3D[] grupos=[new(),new(),new()];
    private readonly Control[] legendas=[new(),new(),new()];
    private readonly Control tela=new(){Size=new(1152,768)};
    private const float Pixels=96;
    public override void _Ready()
    {
        RenderingServer.SetDefaultClearColor(new Color("212A30"));
        var camera=new Camera3D{Projection=Camera3D.ProjectionType.Orthogonal,Current=true,Position=new(0,1.25f,8)};
        AddChild(camera);
        AddChild(new DirectionalLight3D{RotationDegrees=new(-40,145,0)});
        var camada=new CanvasLayer();
        AddChild(camada);
        camada.AddChild(tela);
        tela.Theme=MenuCedro.Tema();
        void Ajustar()
        {
            var size=GetViewport().GetVisibleRect().Size;
            float escala=Mathf.Min(size.X/1152,size.Y/768);
            tela.Scale=Vector2.One*escala;
            tela.Position=(size-tela.Size*escala)/2;
            camera.Size=size.Y/(Pixels*escala);
        }
        GetViewport().SizeChanged+=Ajustar;
        Ajustar();
        void Texto(Control pai,string texto,float x,int y,int largura,int tamanho,string cor)
        {
            var l=new Label{Text=texto,HorizontalAlignment=HorizontalAlignment.Center};
            l.AddThemeColorOverride("font_color",new Color(cor));
            l.AddThemeFontSizeOverride("font_size",tamanho);
            pai.AddChild(l);
            l.Position=new(576+x*Pixels-largura/2,y);
            l.Size=new(largura,36);
        }
        Texto(tela,"1   Aparências       2   Habitantes       3   Móveis",0,75,1152,26,MenuCedro.Destaque);
        Texto(tela,"Altura em blocos   ·   Cada intervalo da régua vale um bloco",0,676,1152,18,MenuCedro.Secundario);
        for(int i=0;i<=3;i++)
            tela.AddChild(new ColorRect{Color=new(i==0?"82958F":"435257"),Position=new(12,504-i*Pixels),Size=new(1128,1)});
        for(int i=0;i<3;i++)
        {
            AddChild(grupos[i]);
            tela.AddChild(legendas[i]);
        }
        void Incluir(int grupo,string nome,Node3D no,float x)
        {
            grupos[grupo].AddChild(no);
            no.Position=Vector3.Right*x;
            float topo=0;
            void Medir(Node n)
            {
                if(n is Node3D {Visible:false})return;
                if(n is MeshInstance3D m && m.Mesh!=null)
                    topo=Mathf.Max(topo,(m.GlobalTransform*m.GetAabb()).End.Y);
                foreach(var filho in n.GetChildren())Medir(filho);
            }
            Medir(no);
            Texto(legendas[grupo],nome,x,524,188,19,MenuCedro.Ativo);
            Texto(legendas[grupo],$"{topo:0.00}",x,562,188,18,MenuCedro.Texto);
            GD.Print($"Escala {nome} {topo:0.00}");
        }
        int indice=0;
        foreach(var (nome,visual) in Aparencia.Modelos)
            Incluir(0,nome,new Avatar(visual:visual.Montar()).Raiz,-5+2*indice++);
        Incluir(1,"Jogador",new Avatar().Raiz,-3.75f);
        Incluir(1,"Nara",new Avatar(visual:Terreno.VisualNara()).Raiz,-1.25f);
        Incluir(1,"Brumelo",new BrumeloVisual().Raiz,1.25f);
        Incluir(1,"Cascardo",new CascardoVisual().Raiz,3.75f);
        Incluir(2,"Jogador",new Avatar().Raiz,-4.9f);
        foreach(var (nome,id,x) in new[]{("Cadeira","Chair",-2.9f),("Mesa","Table",-.8f),("Cama","Bed",1.8f),("Estante","Bookshelf",4.4f)})
        {
            var mesh=GD.Load<ArrayMesh>($"res://Assets/Furniture/{id}_Wood_01.vox");
            Incluir(2,nome,new MeshInstance3D{Mesh=mesh,Scale=new(1,Escalas.EscalaVertical(id+"_Wood"),1)},x);
        }
        Mostrar(1);
    }

    private void Mostrar(int indice)
    {
        for(int i=0;i<3;i++)grupos[i].Visible=legendas[i].Visible=i==indice;
    }

    public override void _UnhandledKeyInput(InputEvent e)
    {
        if(e is InputEventKey {Pressed:true} k && k.Keycode is Key.Key1 or Key.Key2 or Key.Key3)
            Mostrar((int)k.Keycode-(int)Key.Key1);
    }
}
