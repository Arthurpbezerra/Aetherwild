using Godot;
using System;
using System.Threading.Tasks;
using Cubetuzas.Exploracao;
using Cubetuzas.Voxels;
using D=System.Numerics.Vector2;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private static void ValidarOrbita()
    {
        const float dt=1f/60;
        var o=new Orbita();
        foreach(float sinal in new[]{1f,-1f})
        {
            o.Reiniciar(10);
            float max=0;
            for(int i=0;i<40;i++)
            {
                float antes=o.Altura;
                o.Acompanhar(10+sinal,dt);
                float passo=(o.Altura-antes)*sinal;
                Verificar(passo>=0 && passo<.16f,"Degrau abrupto");
                max=Math.Max(max,passo);
            }
            Verificar(Math.Abs(o.Altura-10-sinal)<.001f,"Altura não estabilizou");
            GD.Print($"PASS degrau={sinal} pico por tick={max:F4} final={o.Altura:F4}");
        }
        var mundo=new Secoes();
        mundo.Adicionar(new Secao(0,0,0),g=>{
            g[12,10,10]=Liquido.Id;
            g[13,10,10]=1;
        });
        var alvo=new V(10.5f,10.5f,10.5f);
        float perto=o.Resolver(mundo,alvo,V.UnitX,dt);
        Verificar(Math.Abs(perto-2.34f)<.001f,"Parede ou água");
        float retorno=o.Resolver(mundo,alvo,-V.UnitX,dt);
        Verificar(retorno>perto && retorno<o.Zoom,"Retorno instantâneo");
        for(int i=0;i<60;i++) o.Resolver(mundo,alvo,-V.UnitX,dt);
        Verificar(Math.Abs(o.Distancia-o.Zoom)<.001f,"Distância não recuperada");
        Verificar(o.Resolver(mundo,alvo+V.UnitY*.6f,V.UnitX,dt)<2.35f,"Quina lateral");
        GD.Print($"PASS água, parede={perto:F3}, quina e retorno gradual={retorno:F3}");
    }

    private async void ValidarCamera()
    {
        SetPhysicsProcess(false);
        const float dt=1f/60;
        try
        {
            ValidarOrbita();
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Capturar(true);
            ajuda.Visible=false;
            void Girar(float x,float y)
            {
                using var e=new InputEventMouseMotion{Relative=new Vector2(x,y)};
                _UnhandledInput(e);
            }
            void Rodar(MouseButton botao,int cliques)
            {
                using var e=new InputEventMouseButton{ButtonIndex=botao,Pressed=true};
                for(int i=0;i<cliques;i++) _UnhandledInput(e);
                for(int i=0;i<60;i++) Mover(D.Zero,false,dt);
            }
            void Tecla(Key key)
            {
                using var e=new InputEventKey{Keycode=key,Pressed=true};
                _UnhandledInput(e);
            }
            async Task Foto(string nome)
            {
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var img=GetViewport().GetTexture().GetImage();
                Verificar(img.SavePng($"res://testes/etapa-{(Ensaio24y?"24y":"18b.3")}/{nome}.png")==Error.Ok,"Foto");
            }
            var tempos=new double[3600];
            for(int i=0;i<tempos.Length;i++)
            {
                float angulo=i*Mathf.Tau/360;
                var eixo=new V(MathF.Cos(angulo),MathF.Sin(angulo),.4f);
                long t=System.Diagnostics.Stopwatch.GetTimestamp();
                orbita.Resolver(Mundo,Jogador.Posicao+V.UnitZ*1.25f,V.Normalize(eixo),dt);
                tempos[i]=System.Diagnostics.Stopwatch.GetElapsedTime(t).TotalMilliseconds;
            }
            Array.Sort(tempos);
            GD.Print($"Órbita isolada ms mediana={tempos[1800]:F4} p99={tempos[3563]:F4} pior={tempos[^1]:F4}");
            orbita.Reiniciar(Jogador.Posicao.Z);
            var original=camera.Basis;
            Girar(Mathf.Tau/.0025f,0);
            Verificar(camera.Basis.IsEqualApprox(original),"Rotação completa");
            Girar(0,(pitch-.22f)/.0025f);
            Verificar(Math.Abs(camera.Rotation.X-.22f)<.001f && Personagem.Raiz.Visible,"Órbita baixa");
            await Foto("baixa");
            Girar(0,2000);
            Verificar(camera.Rotation.X< -1.55f,"Vista superior");
            await Foto("superior");
            Girar(0,(pitch+.42f)/.0025f);
            Rodar(MouseButton.WheelUp,24);
            Verificar(Math.Abs(orbita.Distancia-Orbita.Minimo)<.001f,"Zoom mínimo");
            await Foto("perto");
            Rodar(MouseButton.WheelDown,24);
            Verificar(orbita.Zoom==Orbita.Maximo && orbita.Distancia>4.6f,"Zoom máximo");
            await Foto("longe");
            var enquadramento=camera.Transform;
            using var mapa=new InputEventKey{Keycode=Key.M,Pressed=true};
            _UnhandledKeyInput(mapa);
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            Verificar(atlas!=null && atlas.NoInicio,"Abertura do mapa");
            _UnhandledKeyInput(mapa);
            Verificar(atlas==null && camera.Transform.IsEqualApprox(enquadramento),"Retorno do mapa");
            GD.Print("PASS M preserva enquadramento");
            Tecla(Key.V);
            Verificar(!Personagem.Raiz.Visible && !terceira,"Primeira pessoa");
            Rodar(MouseButton.WheelUp,2);
            Tecla(Key.V);
            Verificar(terceira && orbita.Zoom==Orbita.Maximo,"Preferência de zoom");
            Rodar(MouseButton.WheelUp,9);
            float inicial=Jogador.Posicao.Z,pico=inicial;
            for(int i=0;i<100;i++)
            {
                Mover(D.Zero,i==0,dt);
                pico=Math.Max(pico,orbita.Altura);
                Verificar(Math.Abs(camera.Rotation.X-pitch)<.001f,"Inclinação mudou no salto");
            }
            Verificar(pico>inicial+1 && Math.Abs(orbita.Altura-inicial)<.01f,"Amortecimento do salto");
            GD.Print($"PASS órbita 360, ângulos, zoom, V e salto={pico-inicial:F3}");
            float max=0;
            int degraus=0;
            for(int i=0;i<240;i++)
            {
                float antes=orbita.Altura,z=Jogador.Posicao.Z;
                Mover(D.UnitX,false,dt,i>=120);
                if(Jogador.Posicao.Z-z>.8f) degraus++;
                max=Math.Max(max,Math.Abs(orbita.Altura-antes));
                Verificar(Math.Abs(camera.Rotation.X-pitch)<.001f,"Inclinação mudou na encosta");
            }
            GD.Print($"PASS caminhada e corrida degraus={degraus} pico vertical do alvo={max:F4}");
            GetTree().Quit();
        }
        catch(Exception e) { GD.PushError(e.ToString()); GetTree().Quit(1); }
    }
}
