using System;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;
using Godot;
using Cubetuzas.WorldGen;
using Cubetuzas.Voxels;
using V=System.Numerics.Vector3;

public partial class TesteAgua : Node
{
    static void Verificar(bool ok,string msg)
    {
        if(!ok) throw new Exception(msg);
    }

    static void Dados(int seed,bool inversa)
    {
        var floresta=new Floresta(seed,true);
        var mundo=new Secoes();
        var topo=new HashSet<(int,int)>();
        var leito=new HashSet<(int,int)>();
        int blocos=0;
        foreach(int i in inversa ? new[]{3,2,1,0} : new[]{0,1,2,3})
        {
            var r=Fluxo.GerarComCamada(new Chunk(2+i%2,2+i/2),1,seed,Terreno.Cores,floresta);
            foreach(var parte in r.Partes)
            {
                var s=parte.Chave;
                mundo.Instalar(s,parte.Grade);
                var origem=new V(s.X,s.Y,s.Z)*Escalas.Secao;
                foreach(byte id in parte.Grade.Dados) if(id==Liquido.Id) blocos++;
                for(int k=0;k<parte.Agua.Vertices.Count;k+=4)
                {
                    var v=parte.Agua.Vertices[k];
                    var p=v.Position+origem;
                    Verificar(v.Normal==V.UnitZ && p.Z==Lago.Nivel+1 &&
                        topo.Add(((int)p.X,(int)p.Y)),"Face interna ou duplicada");
                }
                for(int k=0;k<parte.Malha.Vertices.Count;k+=4)
                {
                    var v=parte.Malha.Vertices[k];
                    var p=v.Position+origem;
                    if(v.Normal==V.UnitZ && p.Z<=Lago.Nivel &&
                       p.Z==floresta.Fonte.Amostrar((int)p.X,(int)p.Y).Topo+1)
                        leito.Add(((int)p.X,(int)p.Y));
                }
            }
        }
        int esperado=0,superficie=topo.Count;
        for(int x=90;x<=110;x++)
        for(int y=82;y<=102;y++)
        {
            if(Lago.Distancia(x,y)>=9) continue;
            Verificar(topo.Remove((x,y)) && leito.Contains((x,y)),"Interrupção na margem ou fundo");
            for(int z=floresta.Fonte.Amostrar(x,y).Topo+1;z<=Lago.Nivel;z++)
            {
                Verificar(mundo.Ler(x,y,z)==Liquido.Id,"Fenda");
                esperado++;
            }
        }
        Verificar(blocos==esperado && topo.Count==0,"Volume");
        var corpo=new Cubetuzas.Exploracao.Corpo(mundo,new V(100.5f,92.5f,29));
        Verificar(corpo.NoChao,"Colisão do fundo");
        GD.Print($"seed={seed} inversa={inversa} água={blocos} superfície={superficie} fundo={superficie} hash={mundo.Hash()}");
        hashes.Add(mundo.Hash());
    }
    static readonly HashSet<string> hashes=new();

    int forcados;
    async System.Threading.Tasks.Task Quadro()
    {
        var sinal=ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        if(!sinal.IsCompleted) { RenderingServer.ForceDraw(); forcados++; }
        Verificar(sinal.IsCompleted,"Sem desenho");
    }

    public override async void _Ready()
    {
        try
        {
            if(OS.GetCmdlineUserArgs().Contains("--teste"))
            {
                foreach(int seed in new[]{42,73})
                {
                    hashes.Clear();
                    Dados(seed,false);
                    Dados(seed,true);
                    Verificar(hashes.Count==1,"Ordem");
                }
                GD.Print("PASS água");
            }
            else
            {
                var cena=GD.Load<PackedScene>("res://Terreno.tscn").Instantiate<Terreno>();
                cena.Historico=true; cena.Automatico=true;
                cena.Semente=42;
                AddChild(cena);
                cena.Reiniciar(true);
                var camera=GetViewport().GetCamera3D()!;
                if(OS.GetCmdlineUserArgs().Contains("--medir"))
                {
                    for(int i=0;i<60;i++)
                        await Quadro();
                    forcados=0;
                    var ms=new double[600];
                    long inicio=Stopwatch.GetTimestamp(), anterior=inicio;
                    for(int i=0;i<ms.Length;i++)
                    {
                        await Quadro();
                        long agora=Stopwatch.GetTimestamp();
                        ms[i]=Stopwatch.GetElapsedTime(anterior,agora).TotalMilliseconds;
                        anterior=agora;
                    }
                    Array.Sort(ms);
                    double media=Stopwatch.GetElapsedTime(inicio,anterior).TotalMilliseconds/ms.Length;
                    GD.Print($"PASS margem frames={ms.Length} forçados={forcados} fps={1000/media:F2} média={media:F3} p95={ms[569]:F3} p99={ms[593]:F3} pior={ms[^1]:F3}");
                    GetTree().Quit();
                    return;
                }
                foreach(string nome in new[]{"margem","diagonal","fundo"})
                {
                    if(nome=="diagonal") camera.LookAtFromPosition(new Vector3(109,45,-100),new Vector3(100,32,-92));
                    if(nome=="fundo") cena.agua.SetShaderParameter("opacidade",0f);
                    await Quadro();
                    using var img=GetViewport().GetTexture().GetImage();
                    Verificar(img.SavePng($"res://testes/etapa-11/{nome}.png")==Error.Ok,nome);
                    GD.Print($"PASS {nome}");
                }
            }
            GetTree().Quit();
        }
        catch(Exception e) { GD.PushError(e.ToString()); GetTree().Quit(1); }
    }
}
