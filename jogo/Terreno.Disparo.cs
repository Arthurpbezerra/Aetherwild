using System;
using System.Collections.Generic;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using Godot;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private readonly Disparo disparo=new();
    private readonly List<(Projetil Tiro,Node3D Visual,bool Fogo,bool Leque,bool Critico)> tiros=new();
    private bool segurandoAtaque,ataqueNaSaida;
    private bool ArcoEquipado=>Personagem?.Arma==ItemInicial.Arco;
    private float foco,alturaMira;
    private bool PodeMirar=>Distancia && !Jogador.Nadando && Personagem.Natacao.Peso==0;

    private void AtualizarFoco(float dt)
    {
        bool mirar=PodeMirar && PodeExaminar && !esquiva.Ativa && !ArsenalAberto && !EditandoGolpe;
        bool zoom=mirar && ArcoEquipado && Input.IsMouseButtonPressed(MouseButton.Right);
        foco=Mathf.MoveToward(foco,zoom?1:0,dt*6);
        camera.Fov=Mathf.Lerp(75,45,Mathf.SmoothStep(0,1,foco));
        alturaMira=Mathf.MoveToward(alturaMira,PodeMirar?1.2f:0,dt*6);
    }
    private bool Distancia=>Personagem.PerfilTiro!=null;


    private void ComandarAtaque(bool clique)
    {
        if(!combateAtivo || !vidaJogador.Vivo || Jogador.Nadando || Personagem.Natacao.Peso>0)return;
        // A reserva existe só enquanto o botão continuar pressionado.
        if(clique)segurandoAtaque=true;
        if(esquiva.Ativa || viagem!=null || animando!=null)
        {
            ataqueNaSaida=segurandoAtaque;
            if(animando?.Tipo!=Arte.Rapido || habilidades.Preparo!=null || viagem!=null || esquiva.Ativa)return;
            EncerrarGesto();
        }
        if(ataqueNaSaida){clique=true;ataqueNaSaida=false;}
        habilidades.Revelar();
        if(Distancia)
        {
            if(ArcoEquipado)
            {
                if(clique)disparo.PuxarArco();
            }
            else if(!disparo.Ativo)disparo.Comecar(clique);
        }
        else if(clique || !corte.EmCurso)IniciarCorte();
    }

    private void LimparTiros()
    {
        foreach(var par in tiros)par.Visual.QueueFree();
        tiros.Clear();
        LimparArtes();
    }

    private void Acertar(ContatoTiro contato,float dano,V ponto,float peso=.45f,bool projetil=false,Cascardo? hostil=null,bool critico=false)
    {
        if(contato==ContatoTiro.Parede && Mundo.Residente((int)ponto.X,(int)ponto.Y))Resposta(Som.Pedra,ponto,peso,soar:!projetil);
        if(contato==ContatoTiro.Cascardo && hostil is {Vida.Vivo:true})
        {
            float antes=hostil.Vida.Atual;
            recursos.Hostilidade();
            bool fraco=hostil.PontoFraco(ponto);
            bool fase=hostil.Furioso;
            hostil.Receber(dano*hostil.Defesa(Jogador.Posicao)*(fraco?1.8f:1));
            if(!fase && hostil.Furioso)
            {
                SomDe(Som.Furia);
                Rastro(Arte.Furia,hostil.Posicao,2.5f,.95f);
            }
            if(!hostil.Vida.Vivo)RegistrarDerrota(hostil);
            Resposta(Som.Acerto,ponto,peso,(fraco?"Ponto fraco · ":critico?"Crítico · ":"")+RotuloInimigo(hostil),antes-hostil.Vida.Atual,soar:!projetil);
            if(hostil.Vida.Vivo)hostil.Recuar(Mundo,Jogador.Posicao,peso);
        }
        if(contato==ContatoTiro.Boneco && vidaTreino.Vivo)
        {
            acertos++;
            impacto=.19f;
            float antes=vidaTreino.Atual;
            if(vidaTreino.Ferir(dano))rearme=2;
            Resposta(Som.Acerto,ponto,peso,critico?"Crítico":"Treino",antes-vidaTreino.Atual,soar:!projetil);
        }
    }

    private static V Simular(Vector3 p)=>new(p.X,-p.Z,p.Y);

    private void Lancar(PerfilDisparo perfil)
    {
        if(ArcoEquipado)perfil=perfil with {Base=Mathf.Lerp(20,perfil.Base,disparo.Carga),
            Velocidade=Mathf.Lerp(20,perfil.Velocidade,disparo.Carga)};
        var golpe=RolarArma(perfil.Base*(ArcoEquipado?atributos.Fisico:atributos.Magico),true);
        perfil=perfil with {Base=golpe.Dano};
        SomDe(ArcoEquipado?Som.Corda:Som.Magia);
        var inicio=Simular(Personagem.Tiro!.Origem);
        var peito=Jogador.Posicao+V.UnitZ*1.2f;
        // A arma pode passar visualmente da parede ao ser erguida.
        var bloqueio=Projetil.Rastrear(Mundo,peito,inicio,alvoTreino,inimigos,out var obstaculo,out var bloqueador);
        if(bloqueio!=ContatoTiro.Livre){Acertar(bloqueio,perfil.Dano,obstaculo,projetil:true,hostil:bloqueador,critico:golpe.Critico);return;}
        var olho=Simular(camera.Position);
        var raio=Simular(camera.ProjectRayNormal(CentroMira()));
        Projetil.Rastrear(Mundo,olho,olho+raio*(perfil.Alcance+V.Distance(olho,inicio)),alvoTreino,inimigos,out var alvo,out _);
        var delta=alvo-inicio;
        if(V.Dot(delta,raio)<=.001f)return;
        var direcao=V.Normalize(delta);
        bool arco=Personagem.Arma==ItemInicial.Arco;
        EmitirTiro(inicio,direcao,perfil,arco,false,critico:golpe.Critico);
        // Os tiros extras já carregam o dano final e não voltam a Lancar.
        void Extra(float angulo,float fator)
        {
            var rumo=V.Transform(direcao,System.Numerics.Quaternion.CreateFromAxisAngle(V.UnitZ,angulo));
            EmitirTiro(inicio,rumo,perfil with {Base=perfil.Base*fator},arco,false);
        }
        if(golpe.Efeito==Lenda.Flecha && disparo.Carga>=.999f)Extra(.014f,.45f);
        if(golpe.Efeito==Lenda.Prisma){Extra(-.09f,.25f);Extra(.09f,.25f);}
    }

    private void EmitirTiro(V inicio,V direcao,PerfilDisparo perfil,bool arco,bool fogo,bool leque=false,bool critico=false)
    {
        var visual=TiroVisual.Criar(arco,fogo?1:(Personagem.ModeloTeste?.Estilo??0),true);
        if(fogo)Incendiar(visual);
        AddChild(visual);
        var eixo=MalhaGodot.World(direcao);
        visual.Basis=Basis.LookingAt(eixo,Math.Abs(eixo.Y)>.99f?Vector3.Right:Vector3.Up,true);
        visual.Position=MalhaGodot.World(inicio);
        tiros.Add((new Projetil(inicio,direcao,perfil),visual,fogo,leque,critico));
    }

    private void AvancarTiros(float dt)
    {
        for(int i=tiros.Count-1;i>=0;i--)
        {
            var (tiro,visual,fogo,leque,critico)=tiros[i];
            var contato=tiro.Avancar(Mundo,dt,alvoTreino,inimigos,out var atingido);
            visual.Position=MalhaGodot.World(tiro.Posicao);
            if(contato==ContatoTiro.Livre)continue;
            if(fogo && contato!=ContatoTiro.Fim)
            {
                SomDe(Som.Magia);
                Impactar(Arte.Fogo,tiro.Posicao,tiro.Dano,2.8f);
            }
            else if(!leque || PodeAtingirHostis || contato!=ContatoTiro.Cascardo)
                Acertar(contato,tiro.Dano,tiro.Posicao,projetil:true,hostil:atingido,critico:critico);
            visual.QueueFree();
            tiros.RemoveAt(i);
        }
        if(!disparo.Ativo || Personagem.PerfilTiro is not {} perfil)return;
        bool soltar=disparo.Avancar(perfil,segurandoAtaque,dt*RitmoEquipado);
        Personagem.TempoTiro=disparo.Tempo;
        var raio=camera.ProjectRayNormal(CentroMira());
        Personagem.AnguloTiro=Mathf.Clamp(Mathf.Asin(raio.Y),-.85f,.85f);
        Personagem.Raiz.Rotation=new(0,Mathf.Atan2(raio.X,raio.Z),0);
        Personagem.Reaplicar();
        if(soltar)Lancar(perfil);
    }
}
