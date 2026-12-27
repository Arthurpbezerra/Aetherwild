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
            string pasta="res://testes/etapa-24l.1/";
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
