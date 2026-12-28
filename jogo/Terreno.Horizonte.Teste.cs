using Godot;
using System;
using System.Threading.Tasks;

public partial class Terreno
{
    private async void ValidarHorizonte()
    {
        SetPhysicsProcess(false);
        SetProcessUnhandledInput(false);
        try
        {
            bool refino=Array.IndexOf(OS.GetCmdlineUserArgs(),"--validar-24rs")>=0;
            string pasta=refino?"res://testes/etapa-24rs/":"res://testes/etapa-24l.1/";
            System.IO.Directory.CreateDirectory(ProjectSettings.GlobalizePath(pasta));
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            async Task Foto(string nome,bool fundo=true)
            {
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var imagem=GetViewport().GetTexture().GetImage();
                Verificar(imagem.SavePng(pasta+nome+".png")==Error.Ok,"PNG");
                Verificar(Fluxo.Residentes==16 && horizonte!.Visible==fundo,"Janela");
            }
            async Task SemFundo(string nome)
            {
                if(refino)return;
                horizonte!.Visible=paisagem.Visible=false;
                atmosfera.FogMode=Godot.Environment.FogModeEnum.Exponential;
                atmosfera.FogDensity=.0035f;
                await Foto(nome+"-sem-fundo",false);
                horizonte.Visible=paisagem.Visible=true;
                Nevoa(0);
            }
            terceira=false;
            Posicionar(527,737,0);
            var olho=camera.Position+Vector3.Up*24;
            camera.LookAtFromPosition(olho,olho+new Vector3(-1,-.29f,.15f));
            await SemFundo("mirante");
            var hash=Mundo.Hash();
            foreach(int alcance in new[]{320,512,768,192})
            {
                if(alcance!=320)
                {
                    using var h=new InputEventKey{Keycode=Key.H,Pressed=true};
                    GetViewport().PushInput(h,true);
                }
                await Foto("mirante"+alcance);
                Verificar(atmosfera.FogDepthEnd==alcance && camera.Far==alcance+8 && hash==Mundo.Hash(),"Alcance");
                var t=System.Diagnostics.Stopwatch.StartNew();
                for(int i=0;i<20;i++)
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                GD.Print($"Amostra parada {alcance} blocos, 20 quadros, média={t.Elapsed.TotalMilliseconds/20:F2} ms");
                GD.Print($"PASS alcance={alcance} residentes={Fluxo.Residentes} hash={hash}");
            }
            if(refino)
            {
                for(int i=1;i<=12;i++)
                {
                    camera.Position=olho+new Vector3(-i,i*.3f,i*.5f);
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    if(i%6==0)await Foto("encosta"+i);
                }
            }
            vistaAtual=1;
            ConfigurarVista();
            Posicionar(495,737,-Mathf.Pi/2);
            pitch=-.16f;
            AtualizarCamera();
            await SemFundo("antes");
            await Foto("antes");
            var anterior=Fluxo.Origem;
            Posicionar(496,737,-Mathf.Pi/2);
            pitch=-.16f;
            AtualizarCamera();
            await SemFundo("depois");
            await Foto("depois");
            Verificar(anterior!=Fluxo.Origem,"Mudança de seção");
            GD.Print($"PASS fronteira {anterior} -> {Fluxo.Origem}");
            var raiz=System.Linq.Enumerable.First(vegetacao!.Raizes(470,680,540,752),
                r=>r.Tipo.Tipo==Cubetuzas.WorldGen.TipoArvore.Pinheiro);
            GD.Print($"Pinheiro {raiz.X},{raiz.Y} a 41 blocos");
            var pe=new Vector3(raiz.X+.5f,raiz.Z,-raiz.Y-.5f);
            camera.LookAtFromPosition(pe+new Vector3(-41,24,0),pe+Vector3.Up*15);
            await Foto("pinheiro41");
            camera.LookAtFromPosition(pe+new Vector3(0,30,-41),pe+Vector3.Up*15);
            await Foto("pinheiro41-norte");

            // A câmara observa a mesma árvore de fora da janela detalhada.
            Fluxo.Planejar(new System.Numerics.Vector3(raiz.X,raiz.Y-105,raiz.Z),Remover);
            Fluxo.Inicializar(Instalar);
            camera.LookAtFromPosition(pe+new Vector3(0,38,105),pe+Vector3.Up*15);
            await Foto("pinheiro105");
            Verificar(residentes!.GetPixel(raiz.X/32,raiz.Y/32).R==0,"LOD fora da janela");
            if(refino)
            {
                foreach(var especie in new[]{Cubetuzas.WorldGen.TipoArvore.Carvalho,Cubetuzas.WorldGen.TipoArvore.Morta})
                {
                    var r=System.Linq.Enumerable.First(vegetacao!.Raizes(80,80,940,940),
                        a=>a.Tipo.Tipo==especie &&
                            !System.Linq.Enumerable.Any(vegetacao.Raizes(a.X-9,a.Y-32,a.X+32,a.Y+9),
                                b=>b!=a && b.Z+b.Tipo.Tronco>a.Z+3) &&
                            vila!.Amostrar(a.X+12,a.Y-12).Topo<a.Z+5 && !vila!.Reservado(a.X,a.Y) && residentes.GetPixel(a.X/32,a.Y/32).R==0);
                    var baseArvore=new Vector3(r.X+.5f,r.Z,-r.Y-.5f);
                    camera.LookAtFromPosition(baseArvore+new Vector3(20,19,22),baseArvore+Vector3.Up*6);
                    await Foto(especie.ToString());
                    GD.Print($"PASS {especie} {r.X},{r.Y}");
                }
            }
            vistaAtual=0;
            ConfigurarVista();
            Reiniciar(true);
            pitch=-.15f;
            AtualizarCamera();
            await Foto("costa192");
            vistaAtual=3;
            ConfigurarVista();
            await SemFundo("costa");
            await Foto("costa768");
            GD.Print("PASS costa");
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
