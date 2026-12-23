using Godot;
using Cubetuzas.Voxels;
using Cubetuzas.Exploracao;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using D=System.Numerics.Vector2;
using V=System.Numerics.Vector3;

// Banco de encaixe isolado da geração procedural. Eixo da porta em x=16,5.
public partial class Fachada : Node3D
{
    private const float Centro=16.5f;
    private const string Pasta="res://Assets/Architecture/";
    private readonly Dictionary<string,ArrayMesh> catalogo=new();
    private readonly List<OmniLight3D> luzes=new();
    private readonly List<MeshInstance3D> lampadas=new();
    private readonly List<Aabb> limites=new();
    private readonly Label titulo=new();
    private readonly Camera3D camera=new(){Projection=Camera3D.ProjectionType.Orthogonal};
    private readonly Avatar avatar=new();
    private readonly StandardMaterial3D material=new(){VertexColorUseAsAlbedo=true,Roughness=1};
    private Node3D conjunto=null!;
    private Corpo corpo=null!;
    private int raio=3;
    private bool ligada=true;
    private float giro=.27f,zoom=1;
    private int sentido;

    public override void _Ready()
    {
        camera.Environment=new Godot.Environment{
            BackgroundMode=Godot.Environment.BGMode.Color,BackgroundColor=new("14273B"),
            AmbientLightSource=Godot.Environment.AmbientSource.Color,
            AmbientLightColor=new("D9E7FF"),AmbientLightEnergy=.64f};
        AddChild(camera);
        AddChild(new DirectionalLight3D{RotationDegrees=new(-46,-32,0),LightColor=new("FFEAC7"),LightEnergy=.64f});
        AddChild(avatar.Raiz);
        var ui=new CanvasLayer();
        AddChild(ui);
        var margem=new MarginContainer();
        ui.AddChild(margem);
        margem.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        foreach(var lado in new[]{"left","right","top","bottom"})margem.AddThemeConstantOverride("margin_"+lado,20);
        var painel=new VBoxContainer();
        margem.AddChild(painel);
        titulo.AddThemeFontSizeOverride("font_size",21);
        titulo.Modulate=new("FFDA8F");
        painel.AddChild(titulo);
        painel.AddChild(new Control{SizeFlagsVertical=Control.SizeFlags.ExpandFill});
        var barra=new HBoxContainer{Alignment=BoxContainer.AlignmentMode.Center};
        painel.AddChild(barra);
        foreach(var (nome,tecla) in new[]{("7 blocos [1]",Key.Key1),("9 blocos [2]",Key.Key2),
            ("11 blocos [3]",Key.Key3),("Luz [L]",Key.L),("Atravessar [Espaço]",Key.Space),("Catálogo [A]",Key.A)})
        {
            var btn=new Button{Text=nome,FocusMode=Control.FocusModeEnum.None};
            btn.Pressed+=()=>Comando(tecla);
            barra.AddChild(btn);
        }
        painel.AddChild(new Label{Text="Arraste para girar    ·    Roda para zoom    ·    R para restaurar a vista",
            HorizontalAlignment=HorizontalAlignment.Center,Modulate=new("B8D4EB")});
        bool teste=Array.IndexOf(OS.GetCmdlineUserArgs(),"--validar-24e")>=0;
        try
        {
            Montar(3);
            if(teste) Validar();
        }
        catch(Exception ex)
        {
            titulo.Text=ex.Message;
            GD.PushError(ex.ToString());
            if(teste)GetTree().Quit(1);
        }
    }

    private MeshInstance3D Peca(string tipo,int v,float x,float h,float z,float angulo=0)
    {
        string arquivo=$"{Pasta}{tipo}_0{v}.vox";
        if(!catalogo.TryGetValue(arquivo,out var m))
        {
            m=GD.Load<ArrayMesh>(arquivo);
            if(m==null || m.GetMeta("escala").AsInt32()!=16 || m.GetAabb().Position.Y!=0)
                throw new InvalidOperationException("Reimporte a 16 voxels por bloco: "+arquivo);
            catalogo[arquivo]=m;
        }
        var no=new MeshInstance3D{Mesh=m,MaterialOverride=material,Position=new(x,h,z),Rotation=new(0,angulo,0)};
        conjunto.AddChild(no);
        limites.Add(no.Transform*m.GetAabb());
        return no;
    }

    private void Volume(Grade grade,V[] paleta,Vector3 pos,float escala)
    {
        conjunto.AddChild(new MeshInstance3D{Mesh=MalhaGodot.Upload(Mesher.Build(grade,paleta)),
            Position=pos,Scale=Vector3.One*escala,MaterialOverride=material});
    }

    private void Montar(int r)
    {
        if(conjunto!=null){RemoveChild(conjunto);conjunto.QueueFree();}
        raio=r;
        conjunto=new Node3D();
        AddChild(conjunto);
        limites.Clear();
        lampadas.Clear();
        luzes.Clear();
        int estilo=r==5?2:1;
        int largura=2*r+1;
        var parede=new Grade(largura*8,8,(r+6)*8);
        var mundo=new Secoes();
        mundo.Adicionar(new Secao(0,0,0),g=>{
            for(int x=0;x<32;x++)
            for(int y=0;y<32;y++)g[x,y,0]=1;
            for(int x=-r;x<=r;x++)
            for(int h=0;h<5;h++)
            {
                int i=Math.Abs(x);
                if(i<=1 && h<4 || i==r-1 && h is 1 or 2)continue;
                g[16+x,14,1+h]=1;
                for(int a=0;a<8;a++)
                for(int b=0;b<8;b++)
                for(int k=0;k<8;k++)
                    parede[(x+r)*8+a,b,h*8+k]=(byte)(i==r || i==2 || h==4?2:h==0?3:1);
            }
        });
        // O degrau da empena coincide com os pares de voxels da telha.
        for(int x=0;x<largura*8;x++)
        {
            int altura=41+Math.Min(Math.Min(x,largura*8-1-x),r*8);
            for(int y=0;y<8;y++)
            for(int z=40;z<altura;z++)
                parede[x,y,z]=(byte)(Math.Abs(x-largura*4+.5f)<2 || z==46?2:1);
        }
        V[] cores=[V.Zero,new(1,.85f,.61f),new(.48f,.26f,.17f),new(.51f,.47f,.49f),
            new(.39f,.63f,.36f),new(.74f,.57f,.39f),new(.44f,.7f,.38f)];
        Volume(parede,cores,new(-largura*.5f,0,.5f),.125f);
        var piso=new Grade(largura+4,10,1);
        for(int x=0;x<piso.Width;x++)
        for(int y=0;y<10;y++)piso[x,y,0]=(byte)(Math.Abs(x-r-2)<=1?5:(x+y)%3==0?6:4);
        Volume(piso,cores,new(-piso.Width*.5f,-1,5),1);
        foreach(int s in new[]{-1,1})
        {
            Peca("Window_Oak",r==4?2:estilo,s*(r-1),1,.25f);
            Peca("Door_Oak",estilo,s*1.6875f,0,1.25f,-s*Mathf.Pi/2);
            Peca("Fence_Oak",estilo,s*3,0,3.1f);
            Luz(s*3.8125f,1.375f,3.1f,estilo);
        }
        Peca("Sign_Road",estilo,-r-.96f,0,4.02f);
        Luz(0,4,.875f,estilo);
        for(int fileira=0;fileira<2;fileira++)
        {
            float z=.75f-2*fileira;
            for(int i=0;i<=r;i++)
            foreach(int s in new[]{-1,1})
                Peca("Roof_Tile",estilo,s*(r+1-i),4.125f+i,z,s<0?0:Mathf.Pi);
            Peca("Roof_Ridge",estilo,0,5.125f+r,z);
        }
        corpo=new Corpo(mundo,new(Centro,10.5f,1));
        sentido=0;
        avatar.Reiniciar(0);
        Localizar();
        Iluminar();
        Vista();
    }

    private void Luz(float x,float y,float z,int variante)
    {
        lampadas.Add(Peca("Lantern_Amber",variante,x,y,z));
        var luz=new OmniLight3D{Position=new(x,y+.58f,z+.15f),LightColor=new("FFB84E"),LightEnergy=2.4f,OmniRange=3.45f};
        conjunto.AddChild(luz);
        luzes.Add(luz);
    }

    private void Iluminar()
    {
        foreach(var luz in luzes)luz.Visible=ligada;
        foreach(var lampada in lampadas)lampada.MaterialOverride=ligada?null:material;
        titulo.Text=$"AETHERWILD     /     Fachada de {2*raio+1} blocos     ·     Vão 3 × 4     ·     Luz "+(ligada?"acesa":"apagada");
    }

    private void Localizar()
    {
        var p=corpo.Posicao;
        avatar.Raiz.Position=new(p.X-Centro,p.Z-1,14.5f-p.Y);
    }

    private void Caminhar(float dt)
    {
        var anterior=corpo.Posicao;
        corpo.Avancar(new D(0,sentido),false,dt);
        avatar.Avancar(corpo.Posicao-anterior,corpo.NoChao,dt);
        Localizar();
        if(corpo.Posicao.Y>=18.5f && sentido>0 || corpo.Posicao.Y<=10.5f && sentido<0) sentido=0;
    }

    public override void _PhysicsProcess(double delta)
    {
        if(sentido!=0)Caminhar((float)delta);
        else avatar.Avancar(V.Zero,true,(float)delta);
    }

    private void Vista()
    {
        camera.Size=(raio+11.35f)*zoom;
        camera.Rotation=new(-.22f,giro,0);
        camera.Position=new Vector3(0,(raio+5)*.48f,0)+camera.Basis.Z*28;
    }

    private void Comando(Key tecla)
    {
        switch(tecla)
        {
            case Key.Key1: Montar(3);break;
            case Key.Key2: Montar(4);break;
            case Key.Key3: Montar(5);break;
            case Key.L: ligada=!ligada;Iluminar();break;
            case Key.Space: sentido=sentido!=0?-sentido:corpo.Posicao.Y<14.5f?1:-1;break;
            case Key.R: giro=.27f;zoom=1;Vista();break;
            case Key.A: GetTree().ChangeSceneToFile("res://LaboratorioVox.tscn");break;
        }
    }

    public override void _Input(InputEvent e)
    {
        if(e is InputEventKey {Pressed:true,Echo:false} k)Comando(k.Keycode);
        if(e is InputEventMouseMotion m && m.ButtonMask.HasFlag(MouseButtonMask.Left))
        {
            giro-=m.Relative.X*.008f;
            Vista();
        }
        if(e is InputEventMouseButton {Pressed:true} b && b.ButtonIndex is MouseButton.WheelDown or MouseButton.WheelUp)
        {
            zoom=Mathf.Clamp(zoom*(b.ButtonIndex==MouseButton.WheelUp?.88f:1/.88f),.52f,1.8f);
            Vista();
        }
    }

    private async void Validar()
    {
        SetPhysicsProcess(false);
        try
        {
            string pasta=LaboratorioVox.PastaTeste("res://testes/etapa-24e/");
            System.IO.Directory.CreateDirectory(ProjectSettings.GlobalizePath(pasta));
            async Task<double> Foto(string nome)
            {
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var imagem=GetViewport().GetTexture().GetImage();
                if(imagem.SavePng(pasta+nome+".png")!=Error.Ok)throw new Exception("Imagem");
                double soma=0;
                for(int y=150;y<620;y+=2)
                for(int x=300;x<850;x+=2)soma+=imagem.GetPixel(x,y).R;
                return soma;
            }
            foreach(int r in new[]{3,4,5})
            {
                var inicio=Stopwatch.GetTimestamp();
                Montar(r);
                double ms=Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;
                var vao=new Aabb(new(-1.499f,0,-.5f),new(2.998f,3.999f,5));
                if(limites.Exists(b=>b.Intersects(vao)))throw new Exception("Peça bloqueando a passagem");
                for(int i=0;i<limites.Count;i++)
                for(int j=0;j<i;j++)
                    if(limites[i].Grow(-.001f).Intersects(limites[j]))throw new Exception($"Sobreposição {i} e {j}");
                double acesa=await Foto($"fachada-{r*2+1}");
                Comando(Key.L);
                double apagada=await Foto($"apagada-{r*2+1}");
                if(acesa<=apagada+10)throw new Exception("Luz sem efeito");
                Comando(Key.L);
                foreach(int sinal in new[]{1,-1})
                {
                    Comando(Key.Space);
                    for(int i=0;i<130 && sentido!=0;i++)
                    {
                        Caminhar(1f/60);
                        if(!corpo.NoChao || corpo.Posicao.Z!=1)throw new Exception("Saiu do piso");
                        if(sinal==1 && i==59)await Foto($"passagem-{r*2+1}");
                    }
                    if(Math.Abs(corpo.Posicao.Y-(sinal==1?18.5f:10.5f))>.08f)throw new Exception("Travessia");
                }
                GD.Print($"PASS largura={r*2+1} módulos={limites.Count} montar={ms:F2} ms diferença de luz={acesa-apagada:F1} ida e volta");
            }
            if(catalogo.Count!=14)throw new Exception("Variantes");
            GD.Print("PASS 14 módulos");
            GetTree().Quit();
        }
        catch(Exception ex){GD.PushError(ex.ToString());GetTree().Quit(1);}
    }
}
