using Godot;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private async void ValidarGraficos()
    {
        SetPhysicsProcess(false);
        SetProcessUnhandledInput(false);
        const string pasta="res://testes/etapa-24n/";
        async Task Frame()=>await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        void Tecla(Key k)
        {
            using var e=new InputEventKey{Keycode=k,Pressed=true};
            GetViewport().PushInput(e,true);
            e.Pressed=false;
            GetViewport().PushInput(e,true);
        }
        async Task Foto(string nome)
        {
            await Frame();
            await Frame();
            using var imagem=GetViewport().GetTexture().GetImage();
            Verificar(imagem.SavePng(pasta+nome+".png")==Error.Ok,"PNG");
        }
        try
        {
            System.IO.Directory.CreateDirectory(ProjectSettings.GlobalizePath(pasta));
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            int[] personalizado=[2,2,2,2,0,0];
            bool retomar=OS.GetCmdlineUserArgs().Contains("--retomar-24n");
            if(retomar)Verificar(ValoresGraficos().SequenceEqual(personalizado),"Persistência");
            var jogador=Jogador.Posicao;
            Tecla(Key.F3);
            Verificar(menuGrafico is {Visible:true},"F3");
            restaurarGrafico.EmitSignal(BaseButton.SignalName.Pressed);
            aplicarGrafico.EmitSignal(BaseButton.SignalName.Pressed);
            Verificar(ValoresGraficos().SequenceEqual(padraoGrafico),"Padrões");
            if(retomar)
            {
                GD.Print("PASS reinício e restauração");
                GetTree().Quit();
                return;
            }
            Tecla(Key.F3);
            await Foto("menu");
            SelecionarGraficos(personalizado);
            Tecla(Key.Escape);
            Verificar(!menuGrafico!.Visible && ValoresGraficos().SequenceEqual(padraoGrafico),"Cancelar");
            Tecla(Key.F3);
            SelecionarGraficos(personalizado);
            aplicarGrafico.EmitSignal(BaseButton.SignalName.Pressed);
            Verificar(ValoresGraficos().SequenceEqual(personalizado) && Jogador.Posicao==jogador,"Aplicar");
            GD.Print("PASS F3, cancelar, aplicar e gravar");
            UsarGraficos(padraoGrafico);
            SetProcess(false);
            ajuda.Hide();
            var rid=GetViewport().GetViewportRid();
            RenderingServer.ViewportSetMeasureRenderTime(rid,true);
            async Task Comparar(string nome)
            {
                AtualizarHorizonte();
                AtualizarContato();
                var inicio=camera.GlobalTransform;
                for(int i=0;i<4;i++)
                {
                    GetViewport().Msaa3D=(Viewport.Msaa)i;
                    camera.GlobalTransform=inicio;
                    await Frame();
                    await Frame();
                    await Foto(nome+i);
                    // Aguardar o quadro após a leitura de volta da imagem.
                    await Frame();
                    double gpu=0,cpu=0;
                    long t=Stopwatch.GetTimestamp();
                    for(int passo=1;passo<=12;passo++)
                    {
                        camera.GlobalTransform=new Transform3D(inicio.Basis.Rotated(Vector3.Up,.003f*Math.Min(passo,12-passo)),inicio.Origin);
                        await Frame();
                        gpu+=RenderingServer.ViewportGetMeasuredRenderTimeGpu(rid);
                        cpu+=RenderingServer.ViewportGetMeasuredRenderTimeCpu(rid);
                    }
                    double media=Stopwatch.GetElapsedTime(t).TotalMilliseconds/12;
                    Verificar((int)GetViewport().Msaa3D==i && camera.GlobalTransform.IsEqualApprox(inicio),"Giro");
                    GD.Print($"PASS {nome} {alternativas[0][i]} giro média={media:F3} ms GPU={gpu/12:F3} CPU={cpu/12:F3}");
                }
            }
            terceira=true;
            Posicionar(397,737,Mathf.Pi/2);
            pitch=-.22f;
            yaw+=Mathf.Pi;
            AtualizarCamera();
            await Comparar("cabelo-folhas");
            terceira=false;
            Posicionar(397,702,Mathf.Pi);
            AtualizarCamera();
            var casa=vila!.Ponto(0,13);
            camera.LookAtFromPosition(MalhaGodot.World(casa+new V(10,14,11)),MalhaGodot.World(casa+V.UnitZ*5));
            await Comparar("telhado");
            RenderingServer.ViewportSetMeasureRenderTime(rid,false);
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
