using Godot;
using System;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cubetuzas.WorldGen;
using D=System.Numerics.Vector2;
using V=System.Numerics.Vector3;

public partial class TesteFluxo : Node
{
    private Terreno cena=null!;
    private readonly Process processo=Process.GetCurrentProcess();
    private async Task Frame() => await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
    private static void Exigir(bool ok,string msg)
    {
        if (!ok) throw new Exception(msg);
    }

    private async Task Estabilizar(bool rapido)
    {
        long t=Stopwatch.GetTimestamp();
        while (cena.Fluxo.Pendentes>0 || (!rapido && Stopwatch.GetElapsedTime(t).TotalSeconds<2))
        {
            Exigir(Stopwatch.GetElapsedTime(t).TotalSeconds<10,"Fila não estabilizou");
            await Frame();
        }
        Exigir(cena.Fluxo.Residentes==16,"Janela incompleta");
    }

    private int desenhados;
    private void Desenhou() => desenhados++;

    private void Captura(string nome)
    {
        RenderingServer.ForceDraw();
        using var img=GetViewport().GetTexture().GetImage();
        Exigir(img.GetWidth()==1152 && img.GetHeight()==768 &&
            img.GetPixel(0,0)!=img.GetPixel(576,700),"Imagem ausente ou uniforme");
        string dir=ProjectSettings.GlobalizePath(OS.GetCmdlineUserArgs().Contains("--24g") ? "res://testes/etapa-24g/fluxo/" : OS.GetCmdlineUserArgs().Contains("--vila") ? "res://testes/etapa-24/fluxo/" : cena.Continente!=null ? "res://testes/etapa-18b.3/" : OS.GetCmdlineUserArgs().Contains("--agua") ? "res://testes/etapa-11/" : OS.GetCmdlineUserArgs().Contains("--floresta") ? "res://testes/etapa-10/" : "res://testes/etapa-5/");
        System.IO.Directory.CreateDirectory(dir);
        Exigir(img.SavePng(dir+nome+".png")==Error.Ok,"PNG");
    }

    private async Task Inicializacoes()
    {
        var prefab=GD.Load<PackedScene>("res://Terreno.tscn");
        string? baseHash=null;
        for (int i=0;i<6;i++)
        {
            var relogio=Stopwatch.StartNew();
            var terreno=prefab.Instantiate<Terreno>();
            terreno.Historico=!OS.GetCmdlineUserArgs().Contains("--continental");
            terreno.Automatico=true;
            terreno.Semente=42;
            AddChild(terreno);
            GD.Print($"carga={i} totalMs={relogio.Elapsed.TotalMilliseconds:F2}");
            string hash=terreno.Mundo.Hash();
            baseHash??=hash;
            Exigir(hash==baseHash && terreno.Fluxo.Residentes==16,"Carga inicial inconsistente");
            await Frame();
            RenderingServer.ForceDraw();
            terreno.Free();
            await Frame();
        }
        GD.Print("PASS seis inicializações");
    }

    private async Task TestarExtremos()
    {
        var janela=new Fluxo(42,new V[12]);
        var presentes=new HashSet<Chunk>();
        foreach (var pos in new[]{new V(0,0,0),new V(90,90,0),new V(1023,1023,0),new V(0,0,0)})
        {
            janela.Planejar(pos,c=>Exigir(presentes.Remove(c),"Descarte duplicado"));
            while (janela.Pendentes>0)
            {
                int integrados=0;
                janela.Processar(r=>{
                    integrados++;
                    Exigir(presentes.Add(r.Chave),"Carga duplicada");
                });
                Exigir(integrados<=1 && janela.Ativos<=2,"Limites por quadro");
                await Frame();
            }
            int alvo=pos.X==0 ? 0 : pos.X==90 ? 1 : 28;
            Exigir(presentes.Count==16 && presentes.All(c=>c.X>=alvo && c.X<alvo+4 &&
                   c.Y>=alvo && c.Y<alvo+4),"Janela fora dos limites");
        }
        GD.Print("PASS diagonal, extremos do mapa e limite por quadro");
    }

    public override async void _Ready()
    {
        bool conectado=false;
        try
        {
            bool rapido=OS.GetCmdlineUserArgs().Contains("--rapido");
            if (OS.GetCmdlineUserArgs().Contains("--inicio"))
            {
                await Inicializacoes();
                GetTree().Quit();
                return;
            }
            if (rapido) await TestarExtremos();
            cena=GD.Load<PackedScene>("res://Terreno.tscn").Instantiate<Terreno>();
            cena.Historico=!OS.GetCmdlineUserArgs().Contains("--continental");
            cena.Automatico=true;
            cena.Semente=42;
            AddChild(cena);
            var f=cena.Fluxo;
            string hash=cena.Mundo.Hash();
            int secoes=cena.Mundo.Quantidade,faces=cena.Faces;
            if(cena.Historico)
            {
                var referencia=Janela.Gerar(new Lago(new Relevo(42)));
                foreach(var ((x,y,z),id) in new Floresta(42,true).Recorte(0,0,127,127))
                    if(referencia.Ler(x,y,z)==0) referencia.Editar(x,y,z,id);
                Exigir(hash==referencia.Hash(),"Janela inicial divergente");
            }
            GD.Print($"inicial hash={hash} sections={secoes} faces={faces}");
            // Mudança de destino enquanto dois pedidos ainda aguardam integração.
            var ensaio=new Fluxo(42,new V[12]);
            ensaio.Planejar(new V(84,40,0),_=>{});
            ensaio.Processar(_=>throw new Exception("Integração prematura"));
            ensaio.Planejar(new V(85,85,0),_=>{});
            while (ensaio.Descartados<2)
            {
                await Frame();
                ensaio.Processar(_=>{});
            }
            GD.Print($"PASS obsoletos={ensaio.Descartados}");
            await Estabilizar(rapido);
            var inicio=cena.Jogador.Posicao;
            RenderingServer.FramePostDraw+=Desenhou;
            conectado=true;
            for (int r=1;r<=(rapido?1:3);r++)
            {
                double chamadas=0;
                var intervalos=new List<double>(16000);
                // Desvio pelo norte da árvore em (557,737), sem abrir corredor no mapa.
                D[] ida=cena.Historico ? [new(168,0)] : [new(153,0),new(153,5),new(168,5)];
                D[] retorno=cena.Historico ? [D.Zero] : [new(153,5),new(153,0),D.Zero];
                int etapa=0;
                int tick=0, cruzamentos=0, picoFila=0, picoSec=0, picoAtivos=0;
                int instalados=cena.Instalados;
                double dados=cena.DadosMs,malha=cena.MalhaMs,envio=cena.EnvioMs;
                cena.MaiorEnvioMs=0;
                double colisao=0;
                int baseQuadros=desenhados,forcados=0;
                var relogio=Stopwatch.StartNew();
                double anterior=0;
                var lentos=new List<string>();
                double envioAnterior=cena.EnvioMs, pausa=GC.GetTotalPauseDuration().TotalMilliseconds;
                int instalacao=cena.Instalados;
                while (tick<3600)
                {
                    double antes=relogio.Elapsed.TotalMilliseconds;
                    await Frame();
                    double depois=relogio.Elapsed.TotalMilliseconds;
                    if (!rapido && desenhados-baseQuadros<=intervalos.Count)
                    {
                        RenderingServer.ForceDraw();
                        forcados++;
                    }
                    double agora=relogio.Elapsed.TotalMilliseconds;
                    double gc=GC.GetTotalPauseDuration().TotalMilliseconds;
                    if(!rapido && agora-anterior>16.67)
                        lentos.Add(FormattableString.Invariant($"lento volta={r} tick={tick} ms={agora-anterior:F3} simulacao={antes-anterior:F3} espera={depois-antes:F3} forcar={agora-depois:F3} gc={gc-pausa:F3} upload={cena.EnvioMs-envioAnterior:F3} novos={cena.Instalados-instalacao} ativos={f.Ativos}"));
                    pausa=gc;
                    envioAnterior=cena.EnvioMs;
                    instalacao=cena.Instalados;
                    intervalos.Add(agora-anterior);
                    chamadas+=Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame);
                    anterior=agora;
                    int alvo=rapido?tick+6:Math.Min(3600,(int)(agora*60/1000));
                    long t=Stopwatch.GetTimestamp();
                    while (tick<alvo)
                    {
                        float x=cena.Jogador.Posicao.X;
                        if(tick==1800) etapa=0;
                        var rota=tick<1800?ida:retorno;
                        var atual=new D(x-inicio.X,cena.Jogador.Posicao.Y-inicio.Y);
                        if(etapa<rota.Length && D.Distance(atual,rota[etapa])<.02f) etapa++;
                        var rumo=etapa==rota.Length?D.Zero:rota[etapa]-atual;
                        bool correr=!cena.Historico && tick%1800>=600;
                        cena.Mover(rumo*(60f/(cena.Historico?6:8)),false,1f/60,correr,subir:cena.Jogador.Nadando);
                        var p=cena.Jogador.Posicao;
                        if ((int)x/32!=(int)p.X/32) cruzamentos++;
                        Exigir(p.Z>=1 && (tick!=1799 || etapa==ida.Length),$"Movimento bloqueado {tick} {p}");
                        tick++;
                    }
                    colisao+=Stopwatch.GetElapsedTime(t).TotalMilliseconds;
                    picoFila=Math.Max(picoFila,f.Pendentes);
                    picoAtivos=Math.Max(picoAtivos,f.Ativos);
                    picoSec=Math.Max(picoSec,cena.Mundo.Quantidade);
                    Exigir(f.Ativos<=2 && f.Pendentes<=18 && f.Residentes<=16 && picoSec<=80,"Limite excedido");
                }
                foreach(var linha in lentos) GD.Print(linha);
                GD.Print($"desenhados={desenhados-baseQuadros} forçados={forcados}");
                Exigir(rapido || desenhados-baseQuadros>=intervalos.Count,"Renderização incompleta");
                await Estabilizar(rapido);
                string volta=cena.Mundo.Hash();
                Exigir(volta==hash && cena.Mundo.Quantidade==secoes && cena.Faces==faces &&
                    V.Distance(inicio,cena.Jogador.Posicao)<.051f && cruzamentos>=8 && cena.Instalados-instalados>=32,"Retorno divergente");
                processo.Refresh();
                intervalos.Sort();
                double P(double q)=>intervalos[(int)Math.Ceiling(intervalos.Count*q)-1];
                double media=intervalos.Average();
                GD.Print(FormattableString.Invariant($"volta={r} tempo={anterior:F2} chamadas={chamadas/intervalos.Count:F1} frames={intervalos.Count} fps={1000/media:F2} media={media:F3} p95={P(.95):F3} p99={P(.99):F3} pior={P(1):F3} acima16={intervalos.Count(v=>v>16.67)} rss={processo.WorkingSet64} pico={processo.PeakWorkingSet64}"));
                GD.Print(FormattableString.Invariant($"cruzamentos={cruzamentos} instalados={cena.Instalados-instalados} picoFila={picoFila} ativos={picoAtivos} picoSec={picoSec} sections={cena.Mundo.Quantidade} residentes={f.Residentes} fila={f.Pendentes} fill={cena.DadosMs-dados:F2} mesh={cena.MalhaMs-malha:F2} upload={cena.EnvioMs-envio:F2} maxUpload={cena.MaiorEnvioMs:F2} movimento={colisao:F2} finalX={cena.Jogador.Posicao.X:F4} hash={volta}"));
            }
            if (!rapido) Captura("retorno");
            GD.Print("PASS fluxo");
            GetTree().Quit();
        }
        catch(Exception e) { GD.PushError(e.ToString()); GetTree().Quit(1); }
        finally
        {
            if (conectado) RenderingServer.FramePostDraw-=Desenhou;
            processo.Dispose();
        }
    }
}
