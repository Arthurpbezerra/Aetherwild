using System;
using System.Diagnostics;
using System.Linq;
using Godot;
using Cubetuzas.WorldGen;

public partial class Terreno
{
    private async void ValidarDetalhe()
    {
        SetPhysicsProcess(false);
        SetProcessUnhandledInput(false);
        try
        {
            string pasta=Ensaio24v?Pasta24v:"res://testes/etapa-24t/";
            System.IO.Directory.CreateDirectory(ProjectSettings.GlobalizePath(pasta));
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            terceira=false;
            Posicionar(527,737,0);
            var olho=camera.Position+Vector3.Up*35;
            int setoresFixos=horizonte!.GetChildCount()-visuais.Count;
            var hash=Mundo.Hash();
            var locais=lotes.ToDictionary(p=>p.Key,p=>p.Value.No);
            void Tecla(Key tecla)
            {
                using var evento=new InputEventKey{Keycode=tecla,Pressed=true};
                GetViewport().PushInput(evento,true);
            }
            if(Ensaio24v)
            {
                Tecla(Key.M);
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                Verificar(atlas is {Completo:false} && atlas.Posicao.X==Jogador.Posicao.X,"Mapa");
                using var mapa=GetViewport().GetTexture().GetImage();
                Verificar(mapa.SavePng(pasta+"mapa.png")==Error.Ok,"Mapa PNG");
                Tecla(Key.M);
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                Verificar(atlas==null && Mundo.Hash()==hash,"Voltar do mapa");
                GD.Print("PASS M, seed e retorno ao mundo");
            }
            // O fechamento do mapa restaura a câmera de exploração.
            camera.LookAtFromPosition(olho,olho+new Vector3(-1,-.33f,.15f));
            using var processo=Process.GetCurrentProcess();
            foreach(var (nivel,atalho) in new[]{(0,false),(1,true),(2,true),(3,false),(0,true)})
            {
                var tempo=Stopwatch.StartNew();
                if(atalho)
                    Tecla(Key.H);
                else
                {
                    Tecla(Key.F3);
                    Verificar(menuGrafico is {Visible:true},"F3");
                    qualidade.EmitSignal(OptionButton.SignalName.ItemSelected,(long)nivel);
                    aplicarGrafico.EmitSignal(BaseButton.SignalName.Pressed);
                }
                Verificar(vistaAtual==nivel,"Perfil");
                int quadros=0;
                do
                {
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    Verificar(++quadros<900,"Prazo da fila");
                }while(filaVista.Count+gerandoVista.Count>0 || !alvoVista.SetEquals(visuais.Keys));
                int Alcance(float angulo)
                {
                    var dir=Vector2.Right.Rotated(angulo);
                    for(int i=0;i<300;i++)
                    {
                        var p=focoVista+dir*i;
                        var c=new Chunk((int)(p.X/32),(int)(p.Y/32));
                        if(!visuais.ContainsKey(c) && !lotes.ContainsKey(c))return i-1;
                    }
                    return 299;
                }
                int Minimo(float giro)=>Enumerable.Range(0,4).Min(i=>Alcance(giro+i*Mathf.Pi/2));
                int eixo=Minimo(0),diagonal=Minimo(Mathf.Pi/4);
                processo.Refresh();
                GD.Print($"Nível={nivel} eixo={eixo} diagonal={diagonal} extras={visuais.Count} quadros={quadros} ms={tempo.ElapsedMilliseconds} RSS={processo.WorkingSet64/1048576}");
                Verificar(Math.Min(eixo,diagonal)>=raiosDetalhe[nivel],"Raio insuficiente");
                Verificar(horizonte!.GetChildCount()==setoresFixos+visuais.Count && Mundo.Hash()==hash && Fluxo.Residentes==16 && lotes.Count==16 &&
                    locais.All(p=>lotes[p.Key].No==p.Value) && visuais.All(p=>!lotes.ContainsKey(p.Key) &&
                    p.Value.GetChildren().All(no=>no is MeshInstance3D or MultiMeshInstance3D)),"Isolamento");
                if(nivel is 1 or 3)
                {
                    using var imagem=GetViewport().GetTexture().GetImage();
                    Verificar(imagem.SavePng(pasta+nivel+".png")==Error.Ok,"Foto");
                }
            }
            GD.Print("PASS F3, H, cobertura, redução e isolamento");
            GetTree().Quit();
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
    }
}
