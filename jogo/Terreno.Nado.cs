using Godot;
using System;
using System.Threading.Tasks;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using Cubetuzas.Voxels;
using Cubetuzas.WorldGen;
using D=System.Numerics.Vector2;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    internal void TestarTravessiaEquipada()
    {
        var (x,y,dx,dy,_)=RioDeTeste();
        Posicionar(x,y,Mathf.Atan2(-dx,dy));
        var a=Personagem;
        var direita=a.EmpunhaduraD.GetChild<Node3D>(0);
        var esquerda=a.EmpunhaduraE.GetChildOrNull<Node3D>(0);
        var direcao=new D(dx,dy);
        const float dt=1f/60;
        Jogador=new Corpo(Mundo,new V(x+.5f,y+.5f,Continente!.Amostrar(x,y).Agua+9));
        for(int i=0;i<180;i++) Mover(D.Zero,false,dt);
        Verificar(Jogador.Nadando && a.Costas.GetChildCount()==(esquerda==null?1:2) &&
            a.EmpunhaduraD.GetChildCount()+a.EmpunhaduraE.GetChildCount()==0,"Recolhimento");
        for(int i=0;i<32;i++) Mover(D.Zero,false,dt,mergulhar:true);
        Verificar(Jogador.Imersao>Corpo.Altura,"Mergulho equipado");
        for(int i=0;i<90;i++) Mover(D.Zero,false,dt,subir:true);
        for(int i=0;i<300 && Jogador.Nadando;i++) Mover(direcao,false,dt,subir:true);
        for(int i=0;i<8;i++) Mover(direcao,false,dt);
        for(int i=0;i<40;i++) Mover(D.Zero,false,dt);
        Verificar(!Jogador.Nadando && Jogador.NoChao && a.Costas.GetChildCount()==0 &&
            direita.GetParent()==a.EmpunhaduraD && (esquerda==null || esquerda.GetParent()==a.EmpunhaduraE),
            "Retorno dos itens "+ClasseInicial);
        GD.Print($"PASS rio e margem {ClasseInicial}");
    }

    private static void TestarPiscina()
    {
        const float dt=1f/60;
        var piscina=new Secoes();
        piscina.Adicionar(new Secao(0,0,0),g=>{
            for(int y=0;y<32;y++)
            for(int x=0;x<32;x++)
            {
                int fundo=y<6?7:1;
                for(int z=0;z<=8;z++) g[x,y,z]=z<=fundo?(byte)1:Liquido.Id;
                if(x>=24) for(int z=2;z<=(y<15?9:11);z++) g[x,y,z]=1;
                if(y==14 && x==23) g[x,y,11]=1;
            }
        });
        float Distancia(int y,float velocidade)
        {
            var c=new Corpo(piscina,new V(4.5f,y+.5f,y<6?8:9-Corpo.LinhaAgua));
            for(int i=0;i<60;i++) c.Avancar(D.UnitX,false,dt,velocidade);
            Verificar(c.Nadando==(y>=6) && c.NoChao==(y<6),"Estado no raso");
            return c.Posicao.X-4.5f;
        }
        float raso=Distancia(3,4),normal=Distancia(10,4),rapido=Distancia(10,8);
        Verificar(Math.Abs(raso-2.6f)<.002f && Math.Abs(normal-3)<.002f && Math.Abs(rapido-5)<.002f,"Ritmo");
        foreach(int y in new[]{10,14,18})
        {
            var c=new Corpo(piscina,new V(21.5f,y+.5f,9-Corpo.LinhaAgua));
            for(int i=0;i<60;i++) c.Avancar(D.UnitX,false,dt);
            Verificar(c.Posicao.X<24 && c.Nadando,"Parede");
            for(int i=0;i<60;i++) c.Avancar(D.UnitX,false,dt,subir:true);
            if(y==10) Verificar(c.Posicao.X>24 && c.Posicao.Z==10 && c.NoChao,"Saída com Espaço");
            else Verificar(c.Posicao.X<24 && c.Nadando,"Teto ou barranco");
        }
        var fundo=new Corpo(piscina,new V(6,10,6));
        for(int i=0;i<180;i++) fundo.Avancar(D.Zero,false,dt,mergulhar:true);
        Verificar(fundo.Posicao.Z==2 && fundo.NoChao && fundo.Nadando,"Colisão do fundo");
        for(int i=0;i<240;i++) fundo.Avancar(D.Zero,false,dt);
        Verificar(Math.Abs(fundo.Imersao-Corpo.LinhaAgua)<.002f,"Retorno do fundo");
        GD.Print($"PASS raso={raso:F3} nado={normal:F3} rápido={rapido:F3} margem, teto, barranco e fundo");
    }

    private (int X,int Y,int Dx,int Dy,int Passos) RioDeTeste()
    {
        var fonte=Continente!;
        foreach(var trecho in fonte.Rios.Canais)
        {
            var (x,y)=Aguas.Centro(trecho.De);
            var c=fonte.Amostrar(x,y);
            if(c.Agua-c.Topo<4) continue;
            foreach(var (dx,dy) in new[]{(1,0),(-1,0),(0,1),(0,-1)})
            for(int n=1;n<=12;n++)
            {
                var p=fonte.Amostrar(x+dx*n,y+dy*n);
                if(p.Agua==c.Agua && p.Agua-p.Topo>=2) continue;
                if(n>=3 && p.Agua<0 && p.Topo>=c.Agua && p.Topo<=c.Agua+1)
                    return (x,y,dx,dy,n);
                break;
            }
        }
        throw new InvalidOperationException("Sem rio profundo com margem na semente de referência");
    }

    private void TestarCicloAquatico()
    {
        const float dt=1f/60;
        var figura=Personagem;
        var baseInicial=figura.Raiz.GetChild<Node3D>(0).Transform;
        float maoAnterior=0,peAnterior=0,anguloAnterior=0;
        int bracadas=0,pernadas=0;
        for(int i=0;i<180;i++)
        {
            figura.Avancar(new V(0,-3*dt,0),false,dt,nadando:true);
            var m=figura.Natacao;
            Verificar(Math.Abs(m.Angulo-anguloAnterior)<=.101f,"Entrada brusca");
            anguloAnterior=m.Angulo;
            if(i<20) continue;
            float mao=figura[Osso.MaoD].Position.Y-figura[Osso.MaoE].Position.Y;
            float pe=figura[Osso.PeD].Position.Z-figura[Osso.PeE].Position.Z;
            if(mao*maoAnterior<0) bracadas++;
            if(pe*peAnterior<0) pernadas++;
            maoAnterior=mao;
            peAnterior=pe;
            Verificar(m.Peso==1 && m.Angulo>1 &&
                Math.Abs(figura[Osso.PeD].Position.Z+figura[Osso.PeE].Position.Z)<.001f,
                "Pernas ou inclinação");
        }
        Verificar(bracadas>=5 && pernadas>bracadas,"Alternância dos membros");
        for(int i=0;i<30;i++) figura.Avancar(V.Zero,true,dt);
        Verificar(figura.Natacao.Peso==0 && figura.Raiz.GetChild<Node3D>(0).Transform.IsEqualApprox(baseInicial),
            "Postura terrestre");
        GD.Print($"PASS trocas de mão={bracadas} de perna={pernadas} e retorno à pose terrestre");
    }

    private async void ValidarNado()
    {
        SetPhysicsProcess(false);
        const float dt=1f/60;
        static void Tecla(Key k,bool pressionada)
        {
            using var evento=new InputEventKey{Keycode=k,PhysicalKeycode=k,Pressed=pressionada};
            Input.ParseInputEvent(evento);
            Input.FlushBufferedEvents();
        }
        void Simular(int ticks)
        {
            for(int i=0;i<ticks;i++) _PhysicsProcess(dt);
        }
        async Task Foto(string nome)
        {
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            using var img=GetViewport().GetTexture().GetImage();
            string etapa=Ensaio24y?"24y":Ensaio24v?"24v":Array.IndexOf(OS.GetCmdlineUserArgs(),"--24pq")>=0?"24pq":Array.IndexOf(OS.GetCmdlineUserArgs(),"--24l")>=0?"24l":Array.IndexOf(OS.GetCmdlineUserArgs(),"--24k")>=0?"24k":"18b.3";
            Verificar(img.SavePng($"res://testes/etapa-{etapa}/{nome}.png")==Error.Ok,"Foto");
        }
        try
        {
            if(Ensaio24y)Equipamento.Inicial(Classe.Paladino).Vestir(Personagem);
            TestarPiscina();
            TestarCicloAquatico();
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Capturar(true);
            var (x,y,dx,dy,n)=RioDeTeste();
            Posicionar(x,y,Mathf.Atan2(-dx,dy));
            var c=Continente!.Amostrar(x,y);
            Jogador=new Corpo(Mundo,new V(x+.5f,y+.5f,c.Agua+9));
            orbita.Reiniciar(Jogador.Posicao.Z);
            float menor=Jogador.Posicao.Z;
            for(int i=0;i<180;i++)
            {
                Simular(1);
                menor=Math.Min(menor,Jogador.Posicao.Z);
            }
            Verificar(menor>c.Topo+1 && Jogador.Nadando && Math.Abs(Jogador.Imersao-Corpo.LinhaAgua)<.002f,"Flutuação");
            GD.Print($"PASS rio=({x},{y}) profundidade={c.Agua-c.Topo} queda=8 folga={menor-c.Topo-1:F3} imersão={Jogador.Imersao:F3}");
            Verificar(Personagem.Natacao.Peso==1 && Personagem.Natacao.Ritmo<.01f &&
                !CameraNaAgua() && misturaAgua==0,"Flutuação em repouso");
            await Foto("superficie");
            Tecla(Key.Ctrl,true);
            Simular(32);
            Tecla(Key.Ctrl,false);
            Verificar(Jogador.Imersao>Corpo.Altura && !Jogador.NoChao,"Ctrl");
            Verificar(CameraNaAgua() && misturaAgua is >0 and <1 && Personagem.Natacao.Angulo>1.55f,
                "Transição de mergulho");
            await Foto("mergulho");
            GD.Print($"câmera={camera.Position} mistura={misturaAgua} ângulo={Personagem.Natacao.Angulo}");
            AlternarCamera();
            Verificar(!Personagem.Raiz.Visible && CameraNaAgua() && misturaAgua==1 &&
                filtroAgua.Visible && atmosfera.FogDensity>.08f,"Visão subaquática em primeira pessoa");
            if(Ensaio24y)Verificar(Personagem.Costas.GetChildCount()==2,"Itens guardados");
            await Foto("submersa");
            AlternarCamera();
            float anterior=pitch;
            pitch=-1.5f;
            for(int i=0;i<12;i++) AtualizarCamera(dt);
            Verificar(!CameraNaAgua() && misturaAgua==0 && Jogador.Imersao>Corpo.Altura,"Câmera fora da água");
            pitch=anterior;
            for(int i=0;i<12;i++) AtualizarCamera(dt);
            Verificar(CameraNaAgua() && misturaAgua==1,"Reentrada da câmera");
            Simular(120);
            Verificar(!filtroAgua.Visible && mergulhoCamera==0 && misturaAgua==0,"Retorno à superfície");
            GD.Print("PASS V, cruzamentos da câmera, névoa e retorno à superfície");
            Verificar(Math.Abs(Jogador.Imersao-Corpo.LinhaAgua)<.002f,"Flutuação sem salto");
            Tecla(Key.Ctrl,true);
            Simular(32);
            Tecla(Key.Ctrl,false);
            Tecla(Key.Space,true);
            Simular(16);
            Verificar(Jogador.Vertical>2.5f,"Subida acelerada");
            Simular(60);
            Tecla(Key.W,true);
            Tecla(Key.Shift,true);
            Simular(18);
            Verificar(Velocidade==8 && Jogador.Nadando,"Shift no rio");
            Verificar(Personagem.Natacao.Ritmo>.95f && Personagem.Natacao.Angulo>1,"Nado horizontal");
            await Foto("bracada");
            var normal=camera.Transform;
            var centro=Personagem.Raiz.GlobalPosition+Vector3.Up*1.1f;
            camera.LookAtFromPosition(centro+new Vector3(dy*3,.65f,dx*3),centro);
            await Foto("perfil");
            camera.Transform=normal;
            Tecla(Key.Shift,false);
            for(int i=0;i<300 && Jogador.Nadando;i++) Simular(1);
            Tecla(Key.Space,false);
            Simular(8);
            Tecla(Key.W,false);
            Simular(30);
            Verificar(!Jogador.Nadando && Jogador.NoChao && Jogador.Imersao==0,"Saída real");
            GD.Print($"PASS Ctrl, retorno, Espaço, Shift e margem a {n} blocos. Pés={Jogador.Posicao}");
            Verificar(Personagem.Natacao.Peso==0 && Personagem.Natacao.Angulo==0 &&
                misturaAgua==0 && atmosfera.FogMode==Godot.Environment.FogModeEnum.Depth && atmosfera.FogDensity==1,"Resíduo na margem");
            if(Ensaio24y)
            {
                Verificar(Personagem.Costas.GetChildCount()==0 &&
                    Personagem.EmpunhaduraD.GetChildCount()==1 && Personagem.EmpunhaduraE.GetChildCount()==1,"Itens na margem");
                GD.Print("PASS recuperação da espada e do escudo");
            }
            await Foto("margem");
            GetTree().Quit();
        }
        catch(Exception e) { GD.PushError(e.ToString()); GetTree().Quit(1); }
        finally { foreach(var k in new[]{Key.W,Key.Ctrl,Key.Space,Key.Shift}) Tecla(k,false); }
    }
}
