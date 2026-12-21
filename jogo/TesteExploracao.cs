using System;
using System.Diagnostics;
using System.Linq;
using Godot;
using Cubetuzas.Exploracao;
using Cubetuzas.Voxels;
using V = System.Numerics.Vector3;
using D = System.Numerics.Vector2;

public partial class TesteExploracao : Node
{
    private const float Dt=1f/60;
    private static void Check(bool ok,string msg)
    {
        if (!ok) throw new Exception(msg);
    }

    private static void Percurso(Secoes mundo,bool log)
    {
        var corpo=new Corpo(mundo,new V(22.5f,11.5f,23));
        int subidas=0;
        for (int tick=1;tick<=190;tick++)
        {
            var p=corpo.Posicao;
            corpo.Avancar(D.UnitX,false,Dt,6);
            var q=corpo.Posicao;
            Check(corpo.NoChao && q.Z>=p.Z && q.Z<=p.Z+1 && corpo.Vertical==0,$"Piso no tick {tick}: {q}");
            if (q.Z>p.Z) subidas++;
            if (log && (q.Z>p.Z || (p.X<32 && q.X>=32))) GD.Print($"tick {tick} pés={q} chão={corpo.NoChao}");
        }
        Check(subidas==3 && V.Distance(corpo.Posicao,new V(41.5f,11.5f,26))<.002f,"Posição final");
        if (log) GD.Print($"PASS travessia e três degraus {corpo.Posicao}");
    }

    private static void Testar(Secoes mundo)
    {
        for (int i=0;i<6;i++)
        {
            long t=Stopwatch.GetTimestamp();
            Percurso(mundo,false);
            var ms=Stopwatch.GetElapsedTime(t).TotalMilliseconds;
            GD.Print(FormattableString.Invariant($"190 ticks #{i} {ms:F4} ms"));
        }
        Percurso(mundo,true);
        var queda=new Corpo(mundo,new V(32,11.5f,33));
        int tick=0;
        while (!queda.NoChao && tick++<120)
        {
            queda.Avancar(D.Zero,false,Dt);
            Check(queda.Posicao.Z>=25,"Atravessou a emenda");
        }
        Check(queda.NoChao && queda.Posicao.Z==25 && queda.Vertical==0 && tick>1,"Queda");
        for (int i=0;i<120;i++) queda.Avancar(D.Zero,false,Dt);
        Check(queda.Posicao==new V(32,11.5f,25) && queda.NoChao && queda.Vertical==0,"Repouso");
        GD.Print($"PASS queda de 8 blocos em {tick} ticks na emenda e repouso 120 ticks {queda.Posicao}");
        queda.Avancar(D.Zero,true,Dt);
        Check(queda.Vertical>0 && !queda.NoChao,"Salto");
        for (int i=0;i<90;i++) queda.Avancar(D.Zero,false,Dt);
        Check(queda.Posicao.Z==25 && queda.NoChao,"Pouso");
        var parede=new Corpo(mundo,new V(52.5f,36.5f,20));
        for (int i=0;i<60;i++) parede.Avancar(D.UnitX,false,Dt);
        Check(parede.Posicao.X<53 && parede.Posicao.Z==20,"Parede de dois blocos");
        GD.Print($"PASS salto, pouso e bloqueio lateral {parede.Posicao}");
    }

    public override async void _Ready()
    {
        try
        {
            var cena=GD.Load<PackedScene>("res://Terreno.tscn").Instantiate<Terreno>();
            cena.Historico=true; cena.Automatico=true;
            cena.Semente=42;
            AddChild(cena);
            cena.AlternarCamera();
            Testar(cena.Mundo);
            var inicio=cena.Jogador.Posicao;
            var camera=GetViewport().GetCamera3D()!;
            var original=camera.Transform;
            for (int i=0;i<3;i++)
            {
                cena.Mostrar(i);
                Check(camera.Projection==Camera3D.ProjectionType.Orthogonal,"Vista de inspeção");
            }
            cena.Mostrar(-1);
            Check(camera.Projection==Camera3D.ProjectionType.Perspective &&
                  camera.Transform.IsEqualApprox(original),"Retorno à primeira pessoa");
            GD.Print("PASS três vistas e retorno à primeira pessoa");
            bool render=!OS.GetCmdlineUserArgs().Contains("--teste");
            for (int i=0;i<=100;i++)
            {
                if (i>0) cena.Mover(-D.UnitX,i==12,Dt);
                if (render && i is 0 or 32 or 100)
                {
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    using var img=GetViewport().GetTexture().GetImage();
                    var dir=ProjectSettings.GlobalizePath("res://testes/etapa-4/");
                    System.IO.Directory.CreateDirectory(dir);
                    Check(img.SavePng(dir+$"vista-{i}.png")==Error.Ok,"PNG");
                }
            }
            Check(Math.Abs(cena.Jogador.Posicao.X-inicio.X+10)<.002f,"Deslocamento da cena");
            GD.Print($"PASS cena {inicio} → {cena.Jogador.Posicao}");
            GetTree().Quit();
        }
        catch (Exception error)
        {
            GD.PushError(error.ToString());
            GetTree().Quit(1);
        }
    }
}
