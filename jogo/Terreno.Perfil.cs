using Godot;
using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using D=System.Numerics.Vector2;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    // O percurso também compila na etapa 24 para comparação.
    partial void ConferirLotes(ref int quantidade,ref int grupos);
    partial void MedirObjetos(ref double total,ref double maximo,bool reiniciar);
    private async void PerfilVila()
    {
        SetPhysicsProcess(false);
        SetProcessUnhandledInput(false);
        using var processo=Process.GetCurrentProcess();
        async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        int desenhosReais=0;
        void Contar()=>desenhosReais++;
        RenderingServer.FramePostDraw+=Contar;
        try
        {
            System.IO.Directory.CreateDirectory(ProjectSettings.GlobalizePath("res://testes/etapa-24g/"));
            var origem=Jogador.Posicao;
            var hash=Mundo.Hash();
            bool comparar=OS.GetCmdlineUserArgs().Contains("--validar-24o");
            bool triagem=comparar || OS.GetCmdlineUserArgs().Contains("--triagem");
            var rid=GetViewport().GetViewportRid();
            bool transicao=OS.GetCmdlineUserArgs().Contains("--24u");
            if(transicao)RenderingServer.ViewportSetMeasureRenderTime(rid,true);
            if(comparar)
            {
                System.IO.Directory.CreateDirectory(ProjectSettings.GlobalizePath(Ensaio24v?Pasta24v:"res://testes/etapa-24o/"));
                RenderingServer.ViewportSetMeasureRenderTime(rid,true);
                await Frame();
                AbrirGraficos();
                SelecionarGraficos([1,1,1,2,1,1]);
                EscolherQualidade(3);
                Verificar(seletores[3].Selected==2,"Cor independente");
                SelecionarGraficos(padraoGrafico);
                await Frame();
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var foto=GetViewport().GetTexture().GetImage();
                Verificar(foto.SavePng((Ensaio24v?Pasta24v:"res://testes/etapa-24o/")+"menu.png")==Error.Ok,"Menu");
                FecharGraficos();
            }
            bool curto=triagem || OS.GetCmdlineUserArgs().Contains("--rapido");
            if(triagem)
            {
                Engine.MaxFps=60;
                GD.Print("Triagem acelerada 6x, limite 60 FPS, sem capturas. Não mede FPS livre.");
            }
            for(int i=0;i<(triagem?20:90);i++)await Frame();
            if(OS.GetCmdlineUserArgs().Contains("--controle-24g"))
            {
                // Distinguir custo do desenho forçado de um limite da janela.
                foreach(bool forcar in new[]{false,true})
                {
                    var relogio=Stopwatch.StartNew();
                    int quadros=0;
                    int desenhos=desenhosReais;
                    while(relogio.Elapsed.TotalSeconds<10)
                    {
                        await Frame();
                        if(forcar)RenderingServer.ForceDraw();
                        quadros++;
                    }
                    GD.Print($"controle forcar={forcar} foco={GetWindow().HasFocus()} vsync={DisplayServer.WindowGetVsyncMode()} fpsMax={Engine.MaxFps} ciclos={quadros} desenhos={desenhosReais-desenhos} ms={relogio.Elapsed.TotalMilliseconds/quadros:F3}");
                }
                GetTree().Quit();
                return;
            }
            for(int volta=1;volta<=(comparar?4:curto?1:3);volta++)
            {
                double gpu=0;
                if(comparar)
                {
                    int nivel=volta-1;
                    AbrirGraficos();
                    SelecionarGraficos(padraoGrafico);
                    qualidade.EmitSignal(OptionButton.SignalName.ItemSelected,(long)nivel);
                    aplicarGrafico.EmitSignal(BaseButton.SignalName.Pressed);
                    Verificar(ValoresGraficos().SequenceEqual(niveisGraficos[nivel]) &&
                        qualidade.Selected==nivel && Mundo.Hash()==hash,"Aplicar perfil");
                    for(int i=0;i<20;i++)await Frame();
                    GD.Print($"Perfil {nomesQualidade[nivel]} setores={setoresLod.Count(s=>s.No.Visible)}/{setoresLod.Count}");
                }
                processo.Refresh();
                long antes=processo.WorkingSet64;
                int desenhados=desenhosReais, forcados=0;
                int tick=0, fila=0, pico=0, lotesAtivos=0;
                double anterior=0, chamadas=0, triangulos=0, mover=0;
                double gc=GC.GetTotalPauseDuration().TotalMilliseconds,envio=EnvioMs;
                double visual=tempoVisuais,inicioVisual=visual,inicioLocal=envio;
                int enviosAntes=enviosVisuais, trocas=0, perdas=0;
                var janela=Fluxo.Origem;
                var locais=lotes.Keys.ToHashSet();
                var piores=new Dictionary<string,(double ms,string dados)>();
                var lentos=new List<string>();
                var tempos=new List<double>(18000);
                var tempo=Stopwatch.StartNew();
                double inicioObjetos=0,totalObjetos=0,maxObjetos=0;
                MedirObjetos(ref inicioObjetos,ref maxObjetos,true);
                MaiorEnvioMs=0;
                while(tick<3600)
                {
                    await Frame();
                    if(desenhosReais-desenhados<=tempos.Count)
                    {
                        RenderingServer.ForceDraw();
                        forcados++;
                    }
                    if(comparar)gpu+=RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid);
                    double agora=tempo.Elapsed.TotalMilliseconds;
                    double pausa=GC.GetTotalPauseDuration().TotalMilliseconds;
                    if(transicao)
                    {
                        if(janela!=Fluxo.Origem)
                        {
                            trocas++;
                            foreach(var c in locais)
                                if(!lotes.ContainsKey(c) && !visuais.ContainsKey(c))perdas++;
                            janela=Fluxo.Origem;
                        }
                        locais.Clear();
                        locais.UnionWith(lotes.Keys);
                        double dt=agora-anterior;
                        double render=RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid);
                        string trecho=tick<1200?"ida":tick<2400?"volta":tick<3000?"vila":"retorno";
                        if(dt>piores.GetValueOrDefault(trecho).ms)
                            piores[trecho]=(dt,FormattableString.Invariant($"tick={tick} ms={dt:F3} gpu={render:F3} gc={pausa-gc:F3} local={EnvioMs-envio:F3} visual={tempoVisuais-visual:F3} tarefas={Fluxo.Ativos}+{gerandoVista.Count}"));
                        visual=tempoVisuais;
                    }
                    if(agora-anterior>(triagem?33.34:16.67))
                        lentos.Add(FormattableString.Invariant($"tick={tick} lento={agora-anterior:F3} gc={pausa-gc:F3} envio={EnvioMs-envio:F3} fila={Fluxo.Pendentes}"));
                    gc=pausa;
                    envio=EnvioMs;
                    tempos.Add(agora-anterior);
                    anterior=agora;
                    chamadas+=Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame);
                    triangulos+=Performance.GetMonitor(Performance.Monitor.RenderTotalPrimitivesInFrame);
                    fila=Math.Max(fila,Fluxo.Pendentes);
                    int alvo=triagem?tick+6:curto?tick+4:Math.Min(3600,(int)(agora*.06));
                    while(tick<alvo)
                    {
                        var destino=tick<1200?new D(130,0):tick<2400?D.Zero:tick<3000?new D(0,-48):D.Zero;
                        var p=Jogador.Posicao-origem;
                        yaw=tick<1200?-Mathf.Pi/2:tick<2400?Mathf.Pi/2:tick<3000?Mathf.Pi:0;
                        pitch=-.19f;
                        long t=Stopwatch.GetTimestamp();
                        AvancarBrumelo(1f/60);
                        Mover((destino-new D(p.X,p.Y))*7.5f,false,1f/60,true,subir:Jogador.Nadando);
                        mover+=Stopwatch.GetElapsedTime(t).TotalMilliseconds;
                        tick++;
                        if(tick is 1199 or 2399 or 2790 or 2999 or 3599)
                        {
                            int n=0,grupos=0;
                            ConferirLotes(ref n,ref grupos);
                            pico=Math.Max(n,pico);
                            lotesAtivos=Math.Max(grupos,lotesAtivos);
                            GD.Print($"tick={tick} pos={Jogador.Posicao} objetos={n} grupos={grupos} fila={Fluxo.Pendentes}");
                            if(curto && !triagem)
                            {
                                RenderingServer.ForceDraw();
                                using var img=GetViewport().GetTexture().GetImage();
                                Verificar(img.SavePng($"res://testes/etapa-24g/p{tick}.png")==Error.Ok,"Captura");
                            }
                            if(tick!=2790)Verificar(D.Distance(destino,new(p.X,p.Y))<.15f,"Destino "+tick);
                        }
                    }
                }
                GD.Print($"ciclos={tempos.Count} desenhos={desenhosReais-desenhados} forcados={forcados}");
                Verificar(desenhosReais-desenhados>=tempos.Count,"Quadros ausentes");
                for(int i=0;i<(triagem?20:90);i++)await Frame();
                Verificar(Fluxo.Pendentes==0 && Fluxo.Residentes==16 && Mundo.Hash()==hash && V.Distance(origem,Jogador.Posicao)<.15f,"Retorno");
                if(transicao)
                {
                    foreach(var p in piores)GD.Print($"{p.Key} {p.Value.dados}");
                    GD.Print($"trocas={trocas} perdas={perdas} enviosExtras={enviosVisuais-enviosAntes} visualMs={tempoVisuais-inicioVisual:F2} localMs={EnvioMs-inicioLocal:F2}");
                }
                foreach(var linha in lentos.Take(triagem?5:int.MaxValue))GD.Print(linha);
                processo.Refresh();
                MedirObjetos(ref totalObjetos,ref maxObjetos,false);
                if(comparar)GD.Print($"GPU média={gpu/tempos.Count:F3} ms");
                tempos.Sort();
                double P(double q)=>tempos[(int)Math.Ceiling(tempos.Count*q)-1];
                GD.Print(FormattableString.Invariant($"volta={volta} tempo={anterior:F1} media={tempos.Average():F3} p95={P(.95):F3} p99={P(.99):F3} max={P(1):F3} lentos={tempos.Count(x=>x>(triagem?33.34:16.67))} chamadas={chamadas/tempos.Count:F1} primitivas={triangulos/tempos.Count:F0} objetos={pico} grupos={lotesAtivos} antes={antes} rss={processo.WorkingSet64} pico={processo.PeakWorkingSet64} filaMax={fila} movimento={mover:F2} envioMax={MaiorEnvioMs:F2} objetosMs={totalObjetos-inicioObjetos:F2} objetosMax={maxObjetos:F2}"));
            }
            if(comparar)
            {
                RenderingServer.ViewportSetMeasureRenderTime(rid,false);
                var alto=horizonte!.GetChild<MeshInstance3D>(0).Mesh;
                UsarGraficos(padraoGrafico);
                UsarGraficos(niveisGraficos[3]);
                Verificar(alto==horizonte.GetChild<MeshInstance3D>(0).Mesh && Mundo.Hash()==hash,"Reuso do horizonte");
                GD.Print("PASS perfis, simulação, regeneração e retorno");
            }
            GD.Print("PASS perfil vila");
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
        finally{RenderingServer.FramePostDraw-=Contar;}
    }
}
