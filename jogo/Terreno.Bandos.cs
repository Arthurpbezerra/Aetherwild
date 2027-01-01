using System;
using System.Collections.Generic;
using System.Linq;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using Godot;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private readonly List<Cascardo> inimigos=new();
    private readonly Dictionary<int,float> feridos=new();
    // Prazos em tempo simulado. Salvar apenas o saldo para não contar o jogo fechado.
    private readonly Dictionary<int,double> retornos=new();
    private double relogioBandos;
    private void RegistrarDerrota(Cascardo h)
    {
        if(arena!=MundoAberto)return;
        if(h.Guardiao)
        {
            if(entradaAtual is {} r && expedicoes.Vencer(h,Semente,Bandos.Dificuldade(r.Bioma)))
            {
                revisarSaque=0;
                Premiar(Progressao.Premio(h.Nivel)*(h.Chefe?5:1));
                if(h.Chefe)
                {
                    SomDe(Som.Nivel);
                    AvisoPartida("Guardião vencido · recolha Seiva Ancestral com E");
                }
                if(h.Elite)AvisoPartida(h.Nome+" derrotado · baú liberado no centro");
                if(h.Id/2==1 && !inimigos.Exists(o=>o.Id/2==1 && o.Vida.Vivo))
                    AvisoPartida("Saguão seguro · três alas para explorar");
            }
            return;
        }
        int premio=Progressao.PremioDerrota(h,retornos,relogioBandos);
        if(premio==0)return;
        Registrar(h);
        if(Continente!=null)
        {
            saque.Derrota(Semente,h,Bandos.Dificuldade(Continente.Amostrar((int)h.Posto.X,(int)h.Posto.Y).Superficie));
            revisarSaque=0;
        }
        Premiar(premio);
    }

    private readonly HashSet<int> setoresAtivos=new();
    private readonly List<CascardoVisual> modelosBando=new();
    private float revisar, intervaloAtaque;
    private const int MundoAberto=-1, TreinoIndividual=-2;
    private int arena=MundoAberto;
    private static string RotuloInimigo(Cascardo h)=>h.Guardiao?h.Nome:h.Nome+" "+(h.Id<0?-h.Id:h.Id+1);

    private void Registrar(Cascardo h)
    {
        if(!h.Guardiao && h.Id>=0 && h.Vida.Atual<Cascardo.Maxima)feridos[h.Id]=h.Vida.Atual;
    }
    private EstadoBando[] EstadosGrupos()
    {
        foreach(var h in inimigos)Registrar(h);
        return feridos.OrderBy(p=>p.Key).Select(p=>new EstadoBando(p.Key,p.Value,
            p.Value>0?null:Math.Clamp(retornos[p.Key]-relogioBandos,0,Progressao.Intervalo))).ToArray();
    }
    private void SairArena()
    {
        foreach(var h in inimigos)Registrar(h);
        inimigos.Clear();
        setoresAtivos.Clear();
        arena=MundoAberto;
        revisar=intervaloAtaque=0;
        quadrosBando=-1;
    }

    private void AtualizarBandos(float dt)
    {
        if(vila==null || Continente==null || Automatico)return;
        relogioBandos+=dt;
        if((revisar-=dt)>0)return;
        revisar=.35f;
        var p=Jogador.Posicao;
        if(arena!=MundoAberto)
        {
            if(V.DistanceSquared(p,vila.Ponto(10*LadoEncontro,0))<24*24)return;
            SairArena();
        }
        int sx=(int)p.X/Escalas.Secao,sy=(int)p.Y/Escalas.Secao;
        bool Fora(int setor)
        {
            int x=setor%Bandos.Setores,y=setor/Bandos.Setores;
            return Math.Abs(x-sx)>1 || Math.Abs(y-sy)>1 ||
                !Mundo.Residente(x*Escalas.Secao,y*Escalas.Secao);
        }
        for(int i=inimigos.Count-1;i>=0;i--)
        {
            var h=inimigos[i];
            if(!Fora(h.Id/3))
            {
                if(!h.Vida.Vivo && retornos.TryGetValue(h.Id,out double prazo) &&
                   Progressao.PodeVoltar(prazo-relogioBandos,h.Posto,p) && Brumelo.Livre(Mundo,h.Posto) &&
                   !inimigos.Exists(outro=>outro.Vida.Vivo && V.DistanceSquared(outro.Posicao,h.Posto)<2))
                {
                    h.Repor(Cascardo.Maxima,p);
                    retornos.Remove(h.Id);
                    feridos.Remove(h.Id);
                }
                continue;
            }
            Registrar(h);
            inimigos.RemoveAt(i);
        }
        setoresAtivos.RemoveWhere(Fora);
        var vilaXY=vila.Ponto(0,0);
        for(int y=sy-1;y<=sy+1;y++)
        for(int x=sx-1;x<=sx+1;x++)
        {
            int setor=y*Bandos.Setores+x;
            if((uint)x>=Bandos.Setores || (uint)y>=Bandos.Setores || Fora(setor) || !setoresAtivos.Add(setor))continue;
            foreach(var (id,pos) in Bandos.Planejar(Semente,x,y,Continente,Mundo,
                new(Continente.Inicio.X,Continente.Inicio.Y),new(vilaXY.X,vilaXY.Y)))
            {
                float vida=feridos.GetValueOrDefault(id,Cascardo.Maxima);
                int dificuldade=Bandos.Dificuldade(Continente.Amostrar((int)pos.X,(int)pos.Y).Superficie);
                int nivel=Progressao.NivelRegional(setor,new(Continente.Inicio.X,Continente.Inicio.Y),dificuldade);
                var h=new Cascardo(pos,id%2==0?V.UnitX:V.UnitY){Id=id,Vizinhos=inimigos,Nivel=nivel,Variante=(Casco)(id%3)};
                h.Repor(vida,p);
                if(vida>0 && (!Brumelo.Livre(Mundo,h.Posicao) || V.DistanceSquared(h.Posicao,p)<1))continue;
                inimigos.Add(h);
            }
        }
    }

    private Cascardo? MaisProximo(V p,bool exigirVisao=false)
    {
        Cascardo? escolhido=null;
        float menor=float.MaxValue;
        foreach(var h in inimigos)
        {
            float d=V.DistanceSquared(p,h.Posicao);
            if(!h.Vida.Vivo || d>=menor || exigirVisao && (d>=16 ||
                !Interacao.CaminhoLivre(Mundo,p+V.UnitZ,h.Posicao+V.UnitZ)))continue;
            menor=d;
            escolhido=h;
        }
        return escolhido;
    }

    private readonly Dictionary<Cascardo,VigiaVisual> vigias=new();
    private void PosarBandos()
    {
        int i=0;
        foreach(var h in inimigos)
        {
            var p=h.Posicao;
            if(h.Chefe)continue;
            if(h.Guardiao && !h.Vida.Vivo && h.Tempo>=.5f && vigias.Remove(h,out var caido))
                caido.Raiz.QueueFree();
            if(vista>=0 || !Mundo.Residente((int)p.X,(int)p.Y) || !h.Vida.Vivo && h.Tempo>=.5f)continue;
            if(h.Guardiao)
            {
                if(V.DistanceSquared(p,Jogador.Posicao)>72*72)
                {
                    if(vigias.TryGetValue(h,out var distante))distante.Raiz.Hide();
                    continue;
                }
                if(!vigias.TryGetValue(h,out var vigia))
                {
                    vigias[h]=vigia=new VigiaVisual(h.Tipo,h.Elite);
                    saloes!.AddChild(vigia.Raiz);
                }
                vigia.Raiz.Show();
                vigia.Posar(h);
                continue;
            }
            if(i==modelosBando.Count)
            {
                var novo=new CascardoVisual();
                AddChild(novo.Raiz);
                modelosBando.Add(novo);
            }
            var modelo=modelosBando[i++];
            modelo.Raiz.Show();
            modelo.Posar(h,ComEfeito);
        }
        while(i<modelosBando.Count)modelosBando[i++].Raiz.Hide();
    }

    private readonly double[] temposBando=new double[300];
    private int quadrosBando=-1;
    private ulong ultimoQuadro,simulacaoUs,posesUs,efeitosUs;
    private int filaPico;
    private double maiorIntervalo;
    private long memoriaInicial;
    private Intensidade modoMedido;
    private void CompararBandos()
    {
        int quantidade=arena switch {0=>1,1=>3,_=>0};
        IrAoEncontro(quantidade);
        if(inimigos.Count!=quantidade)
        {
            AvisoPartida("Espaço insuficiente para a comparação. Medição cancelada.");
            return;
        }
        modoMedido=efeitos;
        quadrosBando=-31;
        AvisoPartida($"F7 · {inimigos.Count} inimigos · 30 quadros de aquecimento + 300 de medição");
    }

    private void MedirBandos()
    {
        if(quadrosBando==-1)return;
        if(!PodeExaminar || efeitos!=modoMedido || ArsenalAberto || EditandoGolpe)
        {
            quadrosBando=-1;
            GD.Print("30d · amostra interrompida por mudança de modo ou interface");
            return;
        }
        if(quadrosBando<0)
        {
            if(++quadrosBando==-1)
            {
                quadrosBando=0;
                memoriaInicial=System.Environment.WorkingSet;
                simulacaoUs=posesUs=efeitosUs=0;
                maiorIntervalo=0;
                ultimoQuadro=Time.GetTicksUsec();
            }
            return;
        }
        ulong agora=Time.GetTicksUsec();
        temposBando[quadrosBando++]=(agora-ultimoQuadro)/1000d;
        if(temposBando[quadrosBando-1]>maiorIntervalo)
        {
            maiorIntervalo=temposBando[quadrosBando-1];
            filaPico=Fluxo.Pendentes;
        }
        ultimoQuadro=agora;
        if(quadrosBando<temposBando.Length)return;
        int quadroPico=Array.IndexOf(temposBando,maiorIntervalo)+1;
        Array.Sort(temposBando);
        GD.Print($"30d seed={Semente} gráficos={string.Join('/',ValoresGraficos())} tela={GetViewport().GetVisibleRect().Size} atores={inimigos.Count} vivos={inimigos.Count(h=>h.Vida.Vivo)} efeitos={efeitos} n=300 ms mediana={(temposBando[149]+temposBando[150])/2:F2} p99={temposBando[296]:F2} pico={temposBando[^1]:F2} quadro={quadroPico} fila={filaPico} ms/quadro IA+tiros={simulacaoUs/300000d:F3} poses+HUD={posesUs/300000d:F3} efeitos={efeitosUs/300000d:F3} RSS MiB={memoriaInicial/1048576d:F1}→{System.Environment.WorkingSet/1048576d:F1}");
        AvisoPartida("30d · medição concluída na saída do Godot");
        quadrosBando=-1;
    }
}
