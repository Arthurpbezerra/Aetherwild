using Godot;
using System;
using System.Linq;
using System.Threading.Tasks;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using Cubetuzas.Voxels;
using D=System.Numerics.Vector2;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private const float PassoTeste=1f/60;

    private static void ValidarPiso()
    {
        var plano=new Secoes();
        plano.Adicionar(new Secao(0,0,0),g=>{
            for(int y=0;y<32;y++)
            for(int x=0;x<32;x++)
            {
                g[x,y,0]=1;
                if(x>=16) g[x,y,1]=1;
                if(x==22) g[x,y,2]=g[x,y,3]=1;
            }
        });
        foreach(float v in new[]{Corpo.Caminhada,Corpo.Corrida})
        {
            var inicio=new V(2.5f,2.5f,1);
            var corpo=new Corpo(plano,inicio);
            for(int i=0;i<60;i++) corpo.Avancar(D.One,false,PassoTeste,v);
            Verificar(Math.Abs(V.Distance(inicio,corpo.Posicao)-v)<.002f,"Diagonal");
            corpo=new Corpo(plano,inicio);
            corpo.Avancar(D.UnitX,true,PassoTeste,v);
            Verificar(!corpo.NoChao,"Impulsão");
            for(int i=1;i<30;i++) corpo.Avancar(D.Zero,false,PassoTeste);
            Verificar(Math.Abs(corpo.Posicao.X-inicio.X-Math.Min(v,Corpo.LimiteSaltoAgua)/2)<.002f,"Impulso horizontal");
            for(int i=0;i<60;i++) corpo.Avancar(D.Zero,false,PassoTeste);
            Verificar(corpo.NoChao && corpo.Posicao.Z==1,"Pouso");
            for(int i=0;i<300;i++) corpo.Avancar(D.UnitX,false,PassoTeste,v);
            Verificar(corpo.Posicao.X is >21.5f and <21.67f && corpo.Posicao.Z==2,"Degrau e parede");

            var m=new Passada();
            float max=0;
            int suspenso=0;
            bool corrida=v==Corpo.Corrida;
            // Amostrar o ciclo em alta resolução, inclusive o contato inicial.
            for(int i=0;i<2400;i++)
            {
                var anterior=m.Pe(false);
                float fase=m.Fase;
                m.Avancar(v/1200,true,1f/1200,0,corrida?1:0);
                if(i<300) continue;
                var d=m.Pe(false);
                var e=m.Pe(true);
                max=Math.Max(max,Math.Abs(d.Z-e.Z));
                if(d.Y>0 && e.Y>0) suspenso++;
                if(fase<m.Fase && anterior.Y==0 && d.Y==0)
                    Verificar(Math.Abs(d.Z-anterior.Z+v/1200/(float)Escalas.VoxelFigura)<.0001f,"Pé deslizando");
            }
            Verificar(max<=(corrida?10:8.001f) && (suspenso>0)==corrida,"Amplitude e suspensão");
            GD.Print($"PASS velocidade={v} abertura={max:F3} suspensão={suspenso} diagonal, impulso, pouso, degrau e parede");
        }
    }

    // O mesmo trecho para todas as proporções, inclusive as combinações manuais.
    private void ValidarProporcoes()
    {
        foreach(var especie in Enum.GetValues<Especie>())
        foreach(var corpo in Enum.GetValues<CorpoVisual>())
        {
            var visual=Aparencia.Modelos.First(m=>m.Visual.Especie==especie).Visual with {Corpo=corpo};
            Personagem.Raiz.Free();
            Personagem=new Avatar(visual:visual.Montar());
            AddChild(Personagem.Raiz);
            Reiniciar();
            float proporcao=Personagem.Movimento.Proporcao;
            Verificar(Math.Abs(proporcao-(1+.04f*visual.Montar().DeltaPerna))<.0001f,"Proporção após reinício");
            float inicio=Jogador.Posicao.X;
            bool voo=false,pousou=false,acelerou=false,retomou=false;
            for(int i=0;i<240;i++)
            {
                float v=Velocidade;
                Mover(i<210?D.UnitX:D.Zero,i==97,PassoTeste,i>=75 && i<150);
                Verificar(Math.Abs(Velocidade-v)<=.701f,"Rampa de velocidade");
                if(i==89) acelerou=Velocidade>10.99f;
                if(i==165) retomou=Velocidade<4.01f;
                if(i>=97 && !Jogador.NoChao) voo=true;
                if(voo && Jogador.NoChao) pousou=true;
            }
            Verificar(acelerou && retomou && voo && pousou && Jogador.Posicao.X>inicio+12 &&
                Personagem.Movimento.Peso==0 && Velocidade==4,"Transição no mundo");
            GD.Print($"PASS mundo {especie} {corpo} escala={proporcao:F2} deslocamento={Jogador.Posicao.X-inicio:F2}");
        }
    }

    private async void ValidarLocomocao()
    {
        SetPhysicsProcess(false);
        ajuda.Visible=false;
        static void Tecla(Key k,bool pressionada)
        {
            using var evento=new InputEventKey{Keycode=k,PhysicalKeycode=k,Pressed=pressionada};
            Input.ParseInputEvent(evento);
            Input.FlushBufferedEvents();
        }
        try
        {
            ValidarPiso();
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Capturar(true);
            Tecla(Key.S,true);
            async Task Trecho(bool correr,string nome)
            {
                Tecla(Key.Shift,correr);
                float inicio=Jogador.Posicao.X;
                float max=0;
                for(int i=0;i<60;i++)
                {
                    float v=Velocidade;
                    _PhysicsProcess(PassoTeste);
                    Verificar(Math.Abs(Velocidade-v)<=.701f,"Troca abrupta");
                    var m=Personagem.Movimento;
                    float abertura=Math.Abs(m.Pe(false).Z-m.Pe(true).Z);
                    if(i<15 || abertura<=max || !Jogador.NoChao) continue;
                    max=abertura;
                    if(Ensaio24y && i!=15)continue;
                    var alvo=Personagem.Raiz.GlobalPosition+Vector3.Up*1.17f;
                    camera.LookAtFromPosition(alvo+Vector3.Back*2.5f,alvo);
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    using var img=GetViewport().GetTexture().GetImage();
                    Verificar(img.SavePng($"res://testes/etapa-{(Ensaio24y?"24y":"18b.3")}/{nome}.png")==Error.Ok,"Perfil");
                }
                float dx=Jogador.Posicao.X-inicio;
                GD.Print($"F5 {nome} deslocamento={dx:F3} velocidade={Velocidade:F2} abertura={max:F2}");
                Verificar(Math.Abs(Velocidade-(correr?11:4))<.001f && max>6 && dx>(correr?9.9f:3.9f),"Entrada "+nome);
            }
            await Trecho(false,"caminhada");
            await Trecho(true,"corrida");
            await Trecho(false,"desaceleracao");
            Tecla(Key.S,false);
            for(int i=0;i<20;i++) _PhysicsProcess(PassoTeste);
            Verificar(Personagem.Movimento.Peso==0 && Personagem.Movimento.Corrida==0,"Parada");
            ValidarProporcoes();
            if(Ensaio24y)
            {
                var v=vila!;
                var (x,y)=v.Celula(0,-12);
                Posicionar(x,y,Mathf.Atan2(-v.Dx,v.Dy));
                var inicio=Jogador.Posicao;
                animal!.RestaurarVinculo(v.Ponto(0,-14));
                float maior=0;
                for(int i=0;i<240;i++)
                {
                    var antes=animal.Posicao;
                    AvancarBrumelo(PassoTeste);
                    Verificar(V.Distance(antes,animal.Posicao)<.22f,"Reagrupamento na pista");
                    float curva=i<120?0:Math.Clamp((i-120)/18f,0,1)*Mathf.Pi;
                    Mover(new D(v.Dx*Mathf.Cos(curva)+v.Dy*Mathf.Sin(curva),
                        v.Dy*Mathf.Cos(curva)-v.Dx*Mathf.Sin(curva)),false,PassoTeste,true);
                    maior=Math.Max(maior,V.Distance(animal.Posicao,Jogador.Posicao));
                    if(i==119)Verificar(V.Distance(inicio,Jogador.Posicao)>20,"Corrida na rua");
                }
                Verificar(maior<7 && animal.Amigo && V.Distance(inicio,Jogador.Posicao)<6,"Retorno e pet");
                GD.Print($"PASS curva e Brumelo sem reposição, separação máxima={maior:F3}");
            }
            GD.Print("PASS S, Shift, transições e repouso no F5");
            GetTree().Quit();
        }
        catch(Exception e) { GD.PushError(e.ToString()); GetTree().Quit(1); }
        finally { Tecla(Key.S,false); Tecla(Key.Shift,false); }
    }
}
