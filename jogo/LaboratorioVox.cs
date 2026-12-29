using Godot;
using System;
using System.Linq;
using System.Collections.Generic;
using Cubetuzas.Voxels;

public partial class LaboratorioVox : Node3D
{
    private readonly Camera3D camera=new(){Projection=Camera3D.ProjectionType.Orthogonal};
    private readonly MeshInstance3D modelo=new(), grade=new(), contorno=new();
    private readonly CollisionShape3D colisao=new();
    private readonly OptionButton lista=new(){CustomMinimumSize=new(240,42)};
    private readonly Label dados=new(), medida=new(), aviso=new();
    private readonly CheckButton regua=new(){Text="Régua  [G]",ButtonPressed=true};
    private readonly CheckButton caixa=new(){Text="Colisão  [C]"};
    private readonly CheckButton comparar=new(){Text="Modelo D  [D]"};
    private readonly Avatar figura=new();
    private bool cama;
    private readonly List<string> caminhos=new();
    private float giro,elevacao,zoom,baseZoom;
    private Vector3 alvo;
    private bool arrastando;

    public override void _Ready()
    {
        camera.Environment=new Godot.Environment{BackgroundMode=Godot.Environment.BGMode.Color,BackgroundColor=new("102034")};
        AddChild(camera);
        AddChild(modelo);
        AddChild(grade);
        AddChild(contorno);
        var corpo=new StaticBody3D();
        AddChild(corpo);
        corpo.AddChild(colisao);
        figura.Raiz.Visible=false;
        AddChild(figura.Raiz);
        Interface();
        AtualizarLista();
        if(OS.GetCmdlineUserArgs().Contains("--validar-24g")) TestarCompactacao();
        else if(OS.GetCmdlineUserArgs().Contains("--validar-24b")) Testar();
        else if(OS.GetCmdlineUserArgs().Contains("--validar-24c")) TestarMoveis();
        else if(OS.GetCmdlineUserArgs().Contains("--validar-24d")) TestarNatureza();
        else if(OS.GetCmdlineUserArgs().Contains("--validar-24e")) TestarArquitetura();
    }

    private void Interface()
    {
        var ui=new CanvasLayer();
        AddChild(ui);
        var raiz=new MarginContainer();
        ui.AddChild(raiz);
        raiz.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        foreach(string s in new[]{"left","right","top","bottom"}) raiz.AddThemeConstantOverride("margin_"+s,24);
        var painel=new VBoxContainer();
        raiz.AddChild(painel);
        var topo=new HBoxContainer();
        painel.AddChild(topo);
        var titulo=new Label{Text="AETHERWILD    /    Laboratório voxel",Modulate=new("FFD177"),
            SizeFlagsHorizontal=Control.SizeFlags.ExpandFill};
        titulo.AddThemeFontSizeOverride("font_size",24);
        topo.AddChild(titulo);
        var fachada=new Button{Text="Fachada [A]",FocusMode=Control.FocusModeEnum.None};
        fachada.Pressed+=AbrirFachada;
        topo.AddChild(fachada);
        topo.AddChild(lista);
        lista.ItemSelected+=i=>Selecionar((int)i);
        var recarregar=new Button{Text="Atualizar  [R]"};
        topo.AddChild(recarregar);
        recarregar.Pressed+=AtualizarLista;
        dados.Modulate=new("AFD4E9");
        painel.AddChild(dados);
        PainelNatureza(painel);
        aviso.Modulate=new("FF9D81");
        aviso.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        painel.AddChild(aviso);
        medida.Modulate=new("83E7CA");
        medida.SizeFlagsVertical=Control.SizeFlags.ExpandFill;
        medida.VerticalAlignment=VerticalAlignment.Bottom;
        painel.AddChild(medida);
        var controles=new HBoxContainer();
        painel.AddChild(controles);
        controles.AddChild(regua);
        controles.AddChild(caixa);
        controles.AddChild(comparar);
        comparar.Toggled+=_=>Posicionar();
        regua.TooltipText="Cada quadrado mede um bloco. A barra verde tem oito divisões.";
        caixa.TooltipText="A caixa dourada representa a colisão de referência. A cama usa um bloco de altura física.";
        regua.Toggled+=visivel=>grade.Visible=visivel && !alcance.ButtonPressed;
        caixa.Toggled+=visivel=>contorno.Visible=visivel;
        controles.AddChild(new Label{Text="Arraste para girar   ·   Roda para zoom   ·   ← →",
            HorizontalAlignment=HorizontalAlignment.Center,SizeFlagsHorizontal=Control.SizeFlags.ExpandFill});
        var reset=new Button{Text="Enquadrar  [Espaço]"};
        controles.AddChild(reset);
        reset.Pressed+=Enquadrar;
        foreach(var b in new BaseButton[]{lista,recarregar,regua,caixa,comparar,reset}) b.FocusMode=Control.FocusModeEnum.None;
    }

    private void AbrirFachada()=>GetTree().ChangeSceneToFile("res://Fachada.tscn");

    private void Catalogar(string pasta)
    {
        using var d=DirAccess.Open(pasta);
        if(d==null) return;
        foreach(string f in d.GetFiles())
        {
            string nome=f.EndsWith(".vox.remap")?f[..^6]:f;
            if(nome.EndsWith(".vox",StringComparison.OrdinalIgnoreCase) && !nome.EndsWith("_Picked.vox",StringComparison.OrdinalIgnoreCase))
                caminhos.Add(pasta+"/"+nome);
        }
        foreach(string sub in d.GetDirectories())
            if(!sub.StartsWith('.') && !d.IsLink(sub)) Catalogar(pasta+"/"+sub);
    }

    private void AtualizarLista()
    {
        string anterior=lista.Selected>=0?caminhos[lista.Selected]:"res://Assets/Nature/Bush_Berry_01.vox";
        lista.Clear();
        caminhos.Clear();
        Catalogar("res://Assets");
        caminhos.Sort(StringComparer.Ordinal);
        foreach(string caminho in caminhos) lista.AddItem(caminho["res://Assets/".Length..]);
        Selecionar(Math.Max(0,caminhos.IndexOf(anterior)));
    }

    private void Selecionar(int i)
    {
        coleta.Visible=false;
        natureza.Visible=false;
        alternativo=null;
        disponivel=null;
        alcance.SetPressedNoSignal(false);
        camera.Projection=Camera3D.ProjectionType.Orthogonal;
        modelo.Mesh=contorno.Mesh=grade.Mesh=null;
        colisao.Shape=null;
        figura.Raiz.Visible=false;
        dados.Text=medida.Text=aviso.Text="";
        if(caminhos.Count==0){aviso.Text="Adicione um .vox em res://Assets/ e importe no editor.";return;}
        lista.Select(i);
        string nome=caminhos[i];
        try
        {
            if(OS.HasFeature("editor") && FileAccess.FileExists(nome))
            {
                using var f=FileAccess.Open(nome,FileAccess.ModeFlags.Read);
                if(f==null || f.GetLength()>LeitorVox.LimiteBytes) throw new System.IO.InvalidDataException("Arquivo inacessível ou maior que 16 MiB.");
                LeitorVox.Ler(f.GetBuffer((long)f.GetLength()));
            }
            var m=ResourceLoader.Load<ArrayMesh>(nome,"ArrayMesh",ResourceLoader.CacheMode.Ignore);
            if(m==null || !m.HasMeta("grade")) throw new System.IO.InvalidDataException("Compile o projeto, ative Aetherwild VOX no editor e reimporte.");
            PrepararNatureza(nome,m);
            modelo.Mesh=m;
            var tipo=System.IO.Path.GetFileNameWithoutExtension(nome);
            float vertical=tipo.EndsWith("_01") || tipo.EndsWith("_02") ? Escalas.EscalaVertical(tipo[..^3]) : 1;
            modelo.Scale=new Vector3(1,vertical,1);
            var b=new Transform3D(Basis.FromScale(modelo.Scale),Vector3.Zero)*m.GetAabb();
            cama=nome.StartsWith("res://Assets/Furniture/Bed_Wood_",StringComparison.Ordinal);
            var limite=cama?new Aabb(b.Position,new Vector3(b.Size.X,1,b.Size.Z)):b;
            colisao.Shape=new BoxShape3D{Size=limite.Size};
            colisao.Position=limite.GetCenter();
            alvo=b.GetCenter();
            baseZoom=b.Size.Length()*1.32f;
            Guias(limite);
            DescreverEstado();
            Enquadrar();
        }
        catch(System.IO.InvalidDataException e){aviso.Text=nome+"  ·  "+e.Message;}
    }

    private static ImmediateMesh Linhas(bool sobrepor)
    {
        var mesh=new ImmediateMesh();
        mesh.SurfaceBegin(Mesh.PrimitiveType.Lines,new StandardMaterial3D{
            ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded,NoDepthTest=sobrepor,VertexColorUseAsAlbedo=true,
            RenderPriority=sobrepor?1:0});
        return mesh;
    }

    private void Guias(Aabb b)
    {
        var moldura=Linhas(true);
        moldura.SurfaceSetColor(new("FFBB56"));
        for(int i=0;i<12;i++)
        {
            int eixo=i/4;
            var p=b.Position;
            int a=(eixo+1)%3,c=(eixo+2)%3;
            if((i&1)!=0) p[a]+=b.Size[a];
            if((i&2)!=0) p[c]+=b.Size[c];
            moldura.SurfaceAddVertex(p);
            p[eixo]+=b.Size[eixo];
            moldura.SurfaceAddVertex(p);
        }
        moldura.SurfaceEnd();
        contorno.Mesh=moldura;
        contorno.Visible=caixa.ButtonPressed;

        var linhas=Linhas(false);
        int raio=Math.Max(2,Mathf.CeilToInt(baseZoom*.58f));
        for(int i=-raio;i<=raio;i++)
        {
            linhas.SurfaceSetColor(new(i==0?"548199":"29435B"));
            linhas.SurfaceAddVertex(new(-raio,0,i)); linhas.SurfaceAddVertex(new(raio,0,i));
            linhas.SurfaceAddVertex(new(i,0,-raio)); linhas.SurfaceAddVertex(new(i,0,raio));
        }
        var inicio=new Vector3(-.5f,.005f,b.End.Z+.25f);
        linhas.SurfaceSetColor(new("83E7CA"));
        linhas.SurfaceAddVertex(inicio); linhas.SurfaceAddVertex(inicio+Vector3.Right);
        for(int i=0;i<=8;i++)
        {
            var p=inicio+Vector3.Right*i/8;
            linhas.SurfaceAddVertex(p);
            linhas.SurfaceAddVertex(p+Vector3.Up*(i%4==0?.1f:.045f));
        }
        linhas.SurfaceEnd();
        grade.Mesh=linhas;
        grade.Visible=regua.ButtonPressed;
    }

    private void Enquadrar()
    {
        giro=cama?.92f:.48f;
        elevacao=cama?.42f:.31f;
        zoom=1;
        Posicionar();
    }

    private void Posicionar()
    {
        grade.Visible=regua.ButtonPressed && !alcance.ButtonPressed;
        if(alcance.ButtonPressed)
        {
            VistaColeta();
            return;
        }
        camera.Projection=Camera3D.ProjectionType.Orthogonal;
        camera.Rotation=new(-elevacao,giro,0);
        var centro=alvo;
        float campo=baseZoom;
        figura.Raiz.Visible=comparar.ButtonPressed && modelo.Mesh!=null;
        if(figura.Raiz.Visible)
        {
            var eixo=camera.Basis.X;
            float metade=modelo.Mesh!.GetAabb().Size.Dot(eixo.Abs())*.5f;
            figura.Raiz.Position=eixo*(metade+1.18f);
            figura.Raiz.Rotation=new(0,giro,0);
            centro=eixo*1.05f+Vector3.Up*Mathf.Max(alvo.Y,1.1f);
            campo=Mathf.Max(campo,Mathf.Max(3.95f,(2*metade+2.6f)*.8f));
        }
        camera.Size=Mathf.Max(.1f,campo*zoom);
        camera.Position=centro+camera.Basis.Z*(campo+2);
    }

    public override void _Input(InputEvent e)
    {
        if(alcance.ButtonPressed && (e is InputEventMouseMotion || e is InputEventMouseButton)) return;
        if(e is InputEventMouseButton botao && botao.ButtonIndex==MouseButton.Left)
            arrastando=botao.Pressed && botao.Position.Y>110 && botao.Position.Y<GetViewport().GetVisibleRect().Size.Y-90;
        if(e is InputEventMouseMotion m && arrastando)
        {
            giro-=m.Relative.X*.009f;
            elevacao=Mathf.Clamp(elevacao+m.Relative.Y*.008f,-1.5f,1.5f);
            Posicionar();
        }
        if(e is InputEventMouseButton {Pressed:true} roda &&
            roda.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown)
        {
            zoom=Mathf.Clamp(zoom*(roda.ButtonIndex==MouseButton.WheelUp?.88f:1/.88f),.28f,3);
            Posicionar();
        }
        if(e is not InputEventKey {Pressed:true,Echo:false} k) return;
        switch(k.Keycode)
        {
            case Key.A: AbrirFachada();break;
            case Key.F: if(alternativo!=null) AlternarColeta();break;
            case Key.V: if(natureza.Visible) alcance.ButtonPressed=!alcance.ButtonPressed;break;
            case Key.D: comparar.ButtonPressed=!comparar.ButtonPressed;break;
            case Key.G: regua.ButtonPressed=!regua.ButtonPressed;break;
            case Key.C: caixa.ButtonPressed=!caixa.ButtonPressed;break;
            case Key.Space: alcance.ButtonPressed=false;Enquadrar();break;
            case Key.R: AtualizarLista();break;
            case Key.Right: case Key.Left:
                if(caminhos.Count>0) Selecionar((lista.Selected+(k.Keycode==Key.Left?-1:1)+caminhos.Count)%caminhos.Count);
                break;
        }
    }
}
