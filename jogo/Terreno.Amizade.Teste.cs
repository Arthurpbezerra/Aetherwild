using System;
using System.Threading.Tasks;
using Godot;
using Cubetuzas.Exploracao;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private async void ValidarAmizade()
    {
        SetPhysicsProcess(false);
        void Tecla(Key k,bool ativa)
        {
            using var e=new InputEventKey{Keycode=k,PhysicalKeycode=k,Pressed=ativa};
            Input.ParseInputEvent(e);
            Input.FlushBufferedEvents();
        }
        void Tocar(Key k) {Tecla(k,true);Tecla(k,false);}
        void Andar(Key k,int quadros)
        {
            Tecla(k,true);
            for(int i=0;i<quadros;i++) _PhysicsProcess(1d/60);
            Tecla(k,false);
        }
        void Mirar(float horizontal,float vertical)
        {
            using var m=new InputEventMouseMotion{Relative=new((yaw-horizontal)/.0025f,(pitch-vertical)/.0025f)};
            GetViewport().PushInput(m,true);
        }
        try
        {
            string dir=ProjectSettings.GlobalizePath(Ensaio24f?Pasta24f+"missao/":Teste23?"res://testes/etapa-23/":
                Array.IndexOf(OS.GetCmdlineUserArgs(),"--regressao-24")>=0?"res://testes/etapa-24/missao/":"res://testes/etapa-22/");
            System.IO.Directory.CreateDirectory(dir);
            async Task Foto(string nome)
            {
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                using var img=GetViewport().GetTexture().GetImage();
                Verificar(img.SavePng(dir+nome+".png")==Error.Ok,"Foto");
            }
            if(Array.IndexOf(OS.GetCmdlineUserArgs(),"--24o")>=0)
            {
                Verificar(IdentificarQualidade(ValoresGraficos())==3,"Reabrir Ultra");
                GD.Print("PASS perfil Ultra restaurado fora da partida");
            }
            var b=animal??throw new InvalidOperationException("Brumelo ausente");
            await Foto("inicio");
            Capturar(true);
            if(Ensaio24f && Continuar24f)
            {
                Verificar(erroPartida==null && Bolsa.Quantidade(Recurso.Fruta)==1 && encontrou && !terceira,"Retomar coleta");
                Tocar(Key.F);
                Verificar(leitura.Text.Contains("já colhida") && Bolsa.Quantidade(Recurso.Fruta)==1,"Bloquear repetição");
                ConferirColheita();
                await Foto("retomada");
            }
            else
            {
            Tocar(Key.G);
            Verificar(!b.Amigo && !encontrou,"Conclusão antecipada");
            Andar(Key.W,35);
            GD.Print($"Jogador {Jogador.Posicao} animal {b.Posicao} encontrou {encontrou}");
            Tocar(Key.G);
            Verificar(encontrou && !b.Amigo && Bolsa.Quantidade(Recurso.Fruta)==0,"Sem fruta");
            await Foto("encontro");
            Tocar(Key.V);
            for(int j=0;j<36 && Selecionar() is not {Material:72 or 73};j++)
            for(int k=0;k<12 && Selecionar() is not {Material:72 or 73};k++)
                Mirar(Mathf.Pi/2+(j-16)*.06f,-.08f*k);
            if(Ensaio24f)await Foto("disponivel");
            Tocar(Key.F);
            Verificar(!b.Amigo && Bolsa.Quantidade(Recurso.Fruta)==1,"Coleta sozinha");
            if(Ensaio24f)
            {
                ConferirColheita();
                await Foto("colhida");
                Tocar(Key.P);
                while(gravacao!=null)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                if(confirmarTroca.HasValue)
                {
                    Tocar(Key.P);
                    while(gravacao!=null)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                }
                Verificar(Partida.Ler(arquivoPartida)?.Id==partidaId,"Salvar fruta");
                GD.Print("PASS fruta colhida e salva");
                GetTree().Quit();
                return;
            }
            }
            Mirar(Mathf.Pi/2,-.45f);
            Tocar(Key.V);
            Andar(Key.S,45);
            Tocar(Key.G);
            Verificar(!b.Amigo && Bolsa.Quantidade(Recurso.Fruta)==1,"Entrega à distância");
            for(int i=0;i<100 && !b.Perto(Jogador.Posicao);i++)
            {
                var d=b.Posicao-Jogador.Posicao;
                Mirar(Mathf.Atan2(-d.X,d.Y),-.45f);
                Andar(Key.W,1);
            }
            for(int i=0;i<24;i++) _PhysicsProcess(1d/60);
            GD.Print($"oferta {Jogador.Posicao} animal {b.Posicao}");
            Tocar(Key.V);
            Mirar(yaw,-.6f);
            await Foto("oferta");
            Verificar(duracao==0 && objetivo.Text.Contains("Oferecer"),"Aviso de oferta");
            Tocar(Key.G);
            Verificar(b.Amigo && Bolsa.Quantidade(Recurso.Fruta)==0 && tituloMissao.Text.Contains("concluída"),"Vínculo");
            Tocar(Key.G);
            Verificar(Bolsa.Quantidade(Recurso.Fruta)==0 && animal==b,"Repetição");
            _PhysicsProcess(1d/60);
            await Foto("amizade");
            var inicio=b.Posicao;
            var t=System.Diagnostics.Stopwatch.GetTimestamp();
            Andar(Key.S,85);
            for(int i=0;i<100;i++) _PhysicsProcess(1d/60);
            float distancia=V.Distance(b.Posicao,Jogador.Posicao);
            GD.Print($"185 passos {System.Diagnostics.Stopwatch.GetElapsedTime(t).TotalMilliseconds:F2} ms, percurso {V.Distance(inicio,b.Posicao):F2}, distância {distancia:F2}");
            Verificar(V.Distance(inicio,b.Posicao)>1 && distancia<3.2f && b.Amigo,"Acompanhamento");
            var direcao=b.Posicao-Jogador.Posicao;
            Mirar(Mathf.Atan2(-direcao.X,direcao.Y),Mathf.Atan2(direcao.Z-1.1f,distancia));
            await Foto("pet");
            // Após a partida, verificar repetição com outra fruta disponível.
            var reserva=new Inventario();
            reserva.Colher(new(0,0,0,Recurso.Fruta));
            Verificar(!b.Alimentar(b.Posicao,reserva) && reserva.Quantidade(Recurso.Fruta)==1,"Consumo duplo");
            if(Teste23)
            {
                Verificar(Bolsa.Colher(new(45,32,57,Recurso.Erva)),"Erva de controle");
                var t0=System.Diagnostics.Stopwatch.GetTimestamp();
                Tocar(Key.P);
                GD.Print($"Disparo {System.Diagnostics.Stopwatch.GetElapsedTime(t0).TotalMilliseconds:F2} ms");
                while(gravacao!=null) await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                if(confirmarTroca.HasValue)
                {
                    Tocar(Key.P);
                    while(gravacao!=null) await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                }
                GD.Print($"Gravação {System.Diagnostics.Stopwatch.GetElapsedTime(t0).TotalMilliseconds:F2} ms");
                Verificar(Partida.Ler(arquivoPartida)?.Id==partidaId,"Gravação");
                await Foto("salva");
            }
            GD.Print("PASS missão pelo teclado e mouse, sem atalhos de posição");
            GetTree().Quit();
        }
        catch(Exception ex) {GD.PushError(ex.ToString());GetTree().Quit(1);}
    }
}
