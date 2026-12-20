using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Cubetuzas.Figuras;
using Cubetuzas.Voxels;
using V=System.Numerics.Vector3;

public partial class TesteCabeca : Node3D
{
    private const float Unit=(float)Escalas.VoxelFigura;
    private MeshInstance3D rosto=null!;
    private Camera3D camera=null!;
    private Peca[] pecas=null!;
    private int pele,cabelo;
    private bool automatico;

    private static void Check(bool ok,string nome)
    {
        if (!ok) throw new Exception(nome);
        GD.Print("PASS "+nome);
    }

    private void Validar()
    {
        Check(Cabeca.Unir('S','.')=='S' && Cabeca.Unir('S','o')=='.' &&
            Cabeca.Unir('S','h')=='h' && Cabeca.Unir('!','o')=='!' &&
            Cabeca.Unir('!','h')=='!',"vazio, oco, cheio e protegido");
        var antes=Cabeca.Montar(pecas[0],pecas[1]);
        var g=Cabeca.Montar(pecas);
        char M(int x,int y,int z)=>Cabeca.Materiais[g[x,y,z]];
        int cortes=0;
        for(int z=0;z<18;z++)
        for(int y=0;y<18;y++)
        for(int x=0;x<18;x++)
            if (antes[x,y,z]!=0 && g[x,y,z]==0) cortes++;
        Check(cortes>0 && g[0,6,6]!=0 && g[17,6,6]!=0,$"largura 18 e {cortes} cortes no crânio");
        // A união deve formar uma única peça por contato de faces.
        var fila=new Queue<(int,int,int)>();
        var vistos=new HashSet<(int,int,int)>();
        fila.Enqueue((8,1,6));
        while(fila.TryDequeue(out var ponto))
        {
            var (x,y,z)=ponto;
            if(g[x,y,z]==0 || !vistos.Add(ponto)) continue;
            fila.Enqueue((x+1,y,z)); fila.Enqueue((x-1,y,z));
            fila.Enqueue((x,y+1,z)); fila.Enqueue((x,y-1,z));
            fila.Enqueue((x,y,z+1)); fila.Enqueue((x,y,z-1));
        }
        Check(vistos.Count==g.Dados.ToArray().Count(id=>id!=0),$"{vistos.Count} voxels conectados");
        foreach (int x0 in new[]{4,10})
        {
            var olhos=(from z in Enumerable.Range(6,3) from x in Enumerable.Range(x0,4) select M(x,2,z)).ToArray();
            Check(olhos.All(c=>"WeE".Contains(c)) && olhos.Count(c=>c=='W')==7 &&
                olhos.Count(c=>c=='e')==2 && olhos.Count(c=>c=='E')==3,$"olho 4x3 em x={x0}");
        }
        Check(M(8,1,6)=='L' && M(9,1,5)=='D' && M(7,2,3)=='c' && M(6,2,2)=='c',"nariz e boca em relevo");
        V[] P(int s,int h)=>Cabeca.Paleta(s,h,pecas[0].Cor);
        var a=P(0,0); var b=P(1,0); var d=P(0,1);
        var ids=g.Dados.ToArray().Distinct().ToArray();
        Check(ids.All(i=>(a[i]!=b[i])=="SLD!".Contains(Cabeca.Materiais[i])),"pele isolada");
        Check(ids.All(i=>(a[i]!=d[i])=="ghHa".Contains(Cabeca.Materiais[i])) &&
            M(5,2,10)=='g' && V.Distance(d[g[5,2,10]],d[g[8,2,15]])<.0001f &&
            Cabeca.Tingir(a[5],d[7])==a[5],"cabelo, sobrancelha e preservação da íris");
        var m=Mesher.Build(g,a);
        var n=Mesher.Build(Cabeca.Montar(pecas),a);
        Check(m.Vertices.SequenceEqual(n.Vertices) && m.Indices.SequenceEqual(n.Indices),"malha determinística");
    }

    private void Montar(bool medir=false)
    {
        long t=Stopwatch.GetTimestamp();
        var g=Cabeca.Montar(pecas);
        long u=Stopwatch.GetTimestamp();
        var m=Mesher.Build(g,Cabeca.Paleta(pele,cabelo,pecas[0].Cor));
        long v=Stopwatch.GetTimestamp();
        var old=rosto.Mesh;
        rosto.Mesh=MalhaGodot.Upload(m);
        old?.Dispose();
        long fim=Stopwatch.GetTimestamp();
        static double Ms(long a,long b)=>Stopwatch.GetElapsedTime(a,b).TotalMilliseconds;
        if(medir) GD.Print(FormattableString.Invariant($"faces={m.Faces} união={Ms(t,u):F4} malha={Ms(u,v):F4} envio={Ms(v,fim):F4} ms"));
    }

    private void Vista(int i)
    {
        var eixo=i switch { 0=>Vector3.Back,1=>Vector3.Right,_=>new Vector3(.65f,.24f,1) };
        camera.LookAtFromPosition(eixo*5,Vector3.Zero);
    }

    public override void _UnhandledKeyInput(InputEvent e)
    {
        if(automatico || e is not InputEventKey {Pressed:true,Echo:false} k) return;
        switch(k.Keycode)
        {
            case Key.Key1: Vista(0); break;
            case Key.Key2: Vista(1); break;
            case Key.Key3: Vista(2); break;
            case Key.P: pele^=1; Montar(); break;
            case Key.C: cabelo^=1; Montar(); break;
        }
    }

    public override async void _Ready()
    {
        try
        {
            pecas=new[]{"cranio","olhos","cabelo"}.Select(nome=>Peca.Ler(
                FileAccess.GetFileAsString($"res://Figuras/{nome}.txt"))).ToArray();
            var args=OS.GetCmdlineUserArgs();
            if(args.Contains("--teste"))
            {
                Validar();
                GetTree().Quit();
                return;
            }
            automatico=args.Contains("--capturar");
            RenderingServer.SetDefaultClearColor(new Color("152339"));
            camera=new Camera3D { Projection=Camera3D.ProjectionType.Orthogonal,Size=21*Unit };
            rosto=new MeshInstance3D();
            AddChild(camera);
            AddChild(rosto);
            rosto.Scale=Vector3.One*Unit;
            rosto.Position=new Vector3(-9,-9,8)*Unit;
            rosto.MaterialOverride=new StandardMaterial3D {VertexColorUseAsAlbedo=true,
                ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded};
            Vista(0);
            Montar(automatico);
            if(!automatico) return;
            for(int i=0;i<5;i++) Montar(true);
            var dir=ProjectSettings.GlobalizePath("res://testes/etapa-6a/");
            System.IO.Directory.CreateDirectory(dir);
            foreach(var (nome,s,h) in new[]{("base",0,0),("pele",1,0),("cabelo",1,1)})
            {
                pele=s; cabelo=h;
                Montar();
                for(int i=0;i<2;i++)
                {
                    Vista(i);
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    using var img=GetViewport().GetTexture().GetImage();
                    string arquivo=nome+(i==0?"-frente":"-perfil");
                    Check(img.GetPixel(0,0)!=img.GetPixel(img.GetWidth()/2,img.GetHeight()/2) &&
                        img.SavePng(dir+arquivo+".png")==Error.Ok,arquivo);
                }
            }
            GetTree().Quit();
        }
        catch(Exception error) { GD.PushError(error.ToString()); GetTree().Quit(1); }
    }
}
