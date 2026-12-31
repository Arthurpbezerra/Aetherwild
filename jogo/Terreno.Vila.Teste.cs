using Godot;
using Cubetuzas.WorldGen;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Cubetuzas.Exploracao;
using V=System.Numerics.Vector3;
using D=System.Numerics.Vector2;

public partial class Terreno
{
    private async void ValidarVila(Partida? salva)
    {
        SetPhysicsProcess(false);
        void Tecla(Key k,bool ativa)
        {
            using var e=new InputEventKey{Keycode=k,PhysicalKeycode=k,Pressed=ativa};
            Input.ParseInputEvent(e);
            Input.FlushBufferedEvents();
        }
        void Tocar(Key k) {Tecla(k,true);Tecla(k,false);}
        try
        {
            string dir=ProjectSettings.GlobalizePath(Ensaio24f?Pasta24f:"res://testes/etapa-24/");
            bool legado=Array.IndexOf(OS.GetCmdlineUserArgs(),"--legado-24")>=0;
            if(legado)
            {
                dir+="legado/";
                Verificar(salva?.Pet!=null && animal is {Amigo:true} && CapturarPartida().Ervas==1 &&
                    CapturarPartida().Frutas==0 && CapturarPartida().Equipado==salva.Equipado,"Pet e inventário");
            }
            System.IO.Directory.CreateDirectory(dir);
            async Task Foto(string nome)
            {
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var img=GetViewport().GetTexture().GetImage();
                Verificar(img.SavePng(dir+nome+".png")==Error.Ok,"Imagem");
            }
            var plano=vila!;
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Capturar(true);
            if(Array.IndexOf(OS.GetCmdlineUserArgs(),"--retomar-24")>=0)
            {
                Verificar(salva!=null && erroPartida==null && falouComNara && Jogador.Posicao==salva.Posicao &&
                    PodeConversar(),"Retomada na casa");
                Tocar(Key.E);
                await Foto("retorno");
                if(Ensaio24f && legado)
                {
                    Verificar(salva!.Gerador==(Continuar24f?3:2) && animal!.Amigo,"Pet da 24");
                    if(!Continuar24f)
                    {
                        Tocar(Key.P);
                        while(gravacao!=null)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                        Verificar(Partida.Ler(arquivoPartida)?.Gerador==Partida.VersaoGerador,"Atualização do gerador");
                    }
                    GD.Print("PASS pet, inventário e partida do gerador "+salva.Gerador);
                }
                GD.Print("PASS posição, conversa e casa na retomada");
                GetTree().Quit();
                return;
            }
            if(legado) Tocar(Key.R);
            else ValidarJanela("A");
            Verificar(!Conversar(),"Conversa distante");
            void Girar(float angulo,float inclinacao)
            {
                using var m=new InputEventMouseMotion{Relative=new((yaw-angulo)/.0025f,(pitch-inclinacao)/.0025f)};
                GetViewport().PushInput(m,true);
            }
            float rumo=Mathf.Atan2(-plano.Dx,plano.Dy);
            Girar(rumo,-.23f);
            await Foto("caminho");
            var amostras=new List<double>();
            async Task Ir(int v)
            {
                Tecla(Key.W,true);
                var p=plano.Ponto(0,v);
                for(int i=0;i<1000;i++)
                {
                    var d=p-Jogador.Posicao;
                    if(d.X*plano.Dx+d.Y*plano.Dy<.04f) break;
                    // Manter o rumo do ensaio mesmo com movimento externo do mouse.
                    if(Mathf.Abs(yaw-rumo)>.00001f) Girar(rumo,-.12f);
                    long inicio=Stopwatch.GetTimestamp();
                    _PhysicsProcess(1d/60);
                    amostras.Add(Stopwatch.GetElapsedTime(inicio).TotalMilliseconds);
                    if(i%4==0) await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                }
                Tecla(Key.W,false);
                for(int i=0;i<24;i++) _PhysicsProcess(1d/60);
                GD.Print($"caminhada {Jogador.Posicao} alvo={p}");
                Verificar(V.Distance(Jogador.Posicao,p)<.15f,"Caminho obstruído");
            }
            await Ir(-13);
            await Foto("rua");
            await Ir(0);
            while(Fluxo.Pendentes>0) await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Girar(rumo+.63f,-.25f);
            await Foto("praca");
            foreach(var (u,v,lado) in plano.Portas)
            {
                var porta=plano.Ponto(u,v);
                var eixo=lado==0?new D(plano.Dx,plano.Dy):new D(lado*plano.Dy,-lado*plano.Dx);
                var vetor=new V(eixo,0);
                GD.Print($"porta {u},{v} em {porta}");
                var corpo=new Corpo(Mundo,plano.Ponto(0,0));
                var avanco=new D(plano.Dx,plano.Dy)*Math.Sign(v);
                void Ate(V alvo,D rumoLocal)
                {
                    for(int i=0;i<240 && V.Distance(corpo.Posicao,alvo)>.05f;i++)
                        corpo.Avancar(rumoLocal,false,1f/60);
                    Verificar(V.Distance(corpo.Posicao,alvo)<.06f,"Trecho bloqueado "+corpo.Posicao+" até "+alvo);
                }
                if(lado!=0) Ate(plano.Ponto(0,v),avanco);
                Ate(porta-vetor*3,eixo);
                for(int i=0;i<90;i++) corpo.Avancar(eixo,false,1f/60);
                Verificar(V.Distance(corpo.Posicao,porta+vetor*3)<.08f && corpo.NoChao,"Porta "+porta);
                for(int i=0;i<90;i++) corpo.Avancar(-eixo,false,1f/60);
                Verificar(V.Distance(corpo.Posicao,porta-vetor*3)<.08f,"Saída");
            }
            if(Ensaio24f)
            {
                var (x,y)=plano.Celula(0,-8);
                Posicionar(x,y,rumo+Mathf.Pi/2);
                if(terceira) Tocar(Key.V);
                Girar(rumo+Mathf.Pi/2,0);
                await Foto("casas");
                var (cx,cy)=plano.Celula(-11,-8);
                Posicionar(cx,cy,rumo+Mathf.Pi/2);
                Girar(rumo+.72f,-.33f);
                await Foto("quarto");
                Girar(rumo+2.32f,-.3f);
                await Foto("mesa");
                var (px,py)=plano.Celula(0,0);
                Posicionar(px,py,rumo);
                Tocar(Key.V);
            }
            Girar(rumo,-.12f);
            await Ir(13);
            if(terceira) Tocar(Key.V);
            await Foto("interior");
            Girar(rumo,-.12f);
            Tocar(Key.E);
            Verificar(falouComNara && leitura.Text.StartsWith("Nara"),"Diálogo");
            await Foto("nara");
            Tocar(Key.P);
            while(gravacao!=null) await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            if(confirmarTroca.HasValue)
            {
                Tocar(Key.P);
                while(gravacao!=null) await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            }
            Verificar(Partida.Ler(arquivoPartida)?.Id==partidaId,"Salvar");
            if(!legado)
            foreach(int seed in new[]{0,1,2,42,73})
            {
                var mapa=new TerrenoContinental(seed);
                var a=new Povoado(mapa,seed);
                var b=new Povoado(mapa,seed);
                Verificar(a.Ponto(0,0)==b.Ponto(0,0) && a.Portas.Count==5,"Planta");
                int? anterior=null;
                for(int v=-a.Distancia;v<=13;v++)
                {
                    var (x,y)=a.Celula(0,v);
                    int h=a.Amostrar(x,y).Topo;
                    Verificar(Math.Abs(h-(anterior??h))<=1 && a.Blocos(x,y)?.ContainsKey(h+1)!=true,"Acesso "+seed);
                    anterior=h;
                }
                if(Ensaio24f) ConferirObjetos(seed,mapa,a,b);
                GD.Print($"seed {seed} {a.Nome} {a.Ponto(0,0)}");
            }
            amostras.Sort();
            GD.Print($"PASS cinco interiores, conversa e gravação. {amostras.Count} passos mediana={amostras[amostras.Count/2]:F3} p95={amostras[amostras.Count*95/100]:F3} max={amostras[^1]:F3} ms envio={MaiorEnvioMs:F2} ms");
            GetTree().Quit();
        }
        catch(Exception e) {GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
