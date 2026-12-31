using System;
using System.Collections.Generic;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using Godot;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private sealed record Viagem(Arte Tipo,V De,V Ate,float Dano,float Duracao)
    {
        internal float Tempo;
        internal readonly HashSet<Cascardo> Acertos=new();
        internal bool Boneco;
    }
    private sealed record Pulso(Arte Tipo,V Centro,float Dano,float Raio,float Atraso);
    private Viagem? viagem;
    private float danoPouso;
    private readonly List<Pulso> pulsos=new();


    private bool AplicarArte(Habilidade h,V inicio,V alvo)
    {
        float potencia=h.Potencia(progressao.Nivel);
        var tipo=h.Tipo;
        var centro=Jogador.Posicao;
        float dano=CorpoACorpo?RolarArma(Personagem.Perfil.DanoHabilidade*MultiplicadorFisico*potencia).Dano:0;
        if(tipo!=Arte.Veu)habilidades.Revelar();
        if(MiraNecessaria(tipo))
        {
            var perfil=Personagem.PerfilTiro!;
            float multiplicador=(ArcoEquipado?atributos.Fisico:atributos.Magico)*potencia;
            perfil=perfil with {Base=RolarArma(perfil.Base*multiplicador).Dano,Alcance=h.Alcance};
            SomDe(ArcoEquipado?Som.Corda:Som.Magia);
            var rumo=V.Normalize(alvo-inicio);
            if(tipo is Arte.Chuva or Arte.Meteoro)
            {
                if(tipo==Arte.Chuva)Rastro(tipo,Simular(Personagem.Tiro!.Origem),0,.22f,FrenteArte);
                float atraso=tipo==Arte.Chuva?.32f:.8f;
                float raio=tipo==Arte.Chuva?3.4f:4;
                for(int i=0;i<(tipo==Arte.Chuva?7:1);i++)
                {
                    pulsos.Add(new(tipo,alvo,perfil.Dano,raio,atraso+i*.14f));
                    Rastro(tipo,alvo,raio,atraso+i*.14f);
                }
            }
            else if(tipo==Arte.Perfurante)Perfurar(inicio,rumo,perfil);
            else if(tipo==Arte.Leque)
            {
                for(int i=-1;i<=1;i++)
                    EmitirTiro(inicio,V.Transform(rumo,System.Numerics.Quaternion.CreateFromAxisAngle(V.UnitZ,i*.14f)),perfil,true,false,true);
                Rastro(tipo,inicio,1,.25f,rumo);
            }
            else EmitirTiro(inicio,rumo,perfil,false,true);
            return true;
        }
        if(tipo is not (Arte.Teleporte or Arte.Salto))SomDe(tipo switch {
            Arte.Cura=>Som.Cura,Arte.Barreira=>Som.Barreira,Arte.Veu or Arte.Avanco=>Som.Vento,
            Arte.Furia=>Som.Furia,Arte.Escudo=>Som.Defesa,Arte.Sismo=>Som.Abalo,
            Arte.Tormenta=>Som.Magia,Arte.Danca=>Som.Vento,_=>Som.Corte});
        switch(tipo)
        {
            case Arte.Teleporte:
                if(!Jogador.Teleportar(FrenteArte,h.Alcance*potencia))return false;
                alvo=Jogador.Posicao;
                SomDe(Som.Dobra);
                Rastro(tipo,centro,1,.38f);
                Rastro(tipo,alvo,1,.38f);
                Personagem.Raiz.Position=MalhaGodot.World(alvo);
                break;
            case Arte.Avanco: case Arte.Salto:
                if(tipo==Arte.Salto && !Jogador.NoChao)
                {
                    if(!Jogador.ImpulsoAereo(FrenteArte))return false;
                    SomDe(Som.Vento);
                    danoPouso=dano;
                    Rastro(tipo,centro,1,.3f);
                    break;
                }
                viagem=new(tipo,centro,alvo,dano,tipo==Arte.Avanco?.32f:.5f);
                if(tipo==Arte.Salto){SomDe(Som.Vento);Rastro(tipo,centro,1,viagem.Duracao,FrenteArte);}
                break;
            case Arte.Furia: case Arte.Veu: case Arte.Barreira:
                habilidades.Ativar(tipo,potencia);
                Rastro(tipo,centro,tipo==Arte.Barreira?1.2f:1,tipo==Arte.Furia?habilidades.Furia:potencia);
                break;
            case Arte.Cura:
                vidaJogador.Curar(potencia*atributos.Magico);
                Rastro(tipo,centro,1,.85f);
                break;
            case Arte.Sismo:
                ImpactoMachado(tipo,dano,h.Alcance);
                break;
            case Arte.Tormenta: case Arte.Danca:
                int n=tipo==Arte.Danca?7:5;
                Impactar(tipo,centro+V.UnitZ,dano,h.Alcance);
                float intervalo=tipo==Arte.Danca?GestoArte.IntervaloDanca:GestoArte.IntervaloTormenta;
                for(int i=1;i<n;i++)pulsos.Add(new(tipo,centro,dano,h.Alcance,i*intervalo));
                break;
            default:
                Impactar(tipo,centro+V.UnitZ,dano,h.Alcance);
                break;
        }
        return true;
    }

    private void Perfurar(V de,V rumo,PerfilDisparo perfil)
    {
        var parede=Interacao.Primeiro(Mundo,de,rumo,perfil.Alcance,true,true);
        var ate=parede?.Ponto??de+rumo*perfil.Alcance;
        Rastro(Arte.Perfurante,de,V.Distance(de,ate),.22f,rumo);
        void Testar(V pes,Cascardo? h)
        {
            float r=h==null?.45f:.61f;
            if(CorteEspada.Segmento(de,ate,pes+new V(-r,-r,h==null?.57f:.18f),
                pes+new V(r,r,h==null?2.09f:1.51f),out float t))
                Acertar(h==null?ContatoTiro.Boneco:ContatoTiro.Cascardo,perfil.Dano,V.Lerp(de,ate,t),hostil:h);
        }
        if(vidaTreino.Vivo)Testar(alvoTreino,null);
        if(PodeAtingirHostis)foreach(var h in inimigos)if(h.Vida.Vivo)Testar(h.Posicao,h);
    }

    private void ImpactoMachado(Arte tipo,float dano,float raio)
    {
        var fio=Personagem.Fio();
        var batida=(fio.Base+fio.Ponta)*.5f;
        var de=Jogador.Posicao+V.UnitZ;
        var dir=batida+V.UnitZ-de;
        if(dir.LengthSquared()>.001f &&
           Interacao.Primeiro(Mundo,de,V.Normalize(dir),dir.Length(),true) is {} parede)
            batida=parede.Ponto-V.Normalize(dir)*.1f;
        if(Interacao.Primeiro(Mundo,batida+V.UnitZ*1.5f,-V.UnitZ,4,true) is {} piso)
            batida=piso.Ponto;
        Impactar(tipo,batida+V.UnitZ*.85f,dano,raio);
    }

    private void Impactar(Arte tipo,V centro,float dano,float raio)
    {
        if(tipo==Arte.Salto)SomDe(Som.Abalo);
        bool frontal=tipo is Arte.Escudo or Arte.Rapido;
        bool explosao=tipo is Arte.Fogo or Arte.Meteoro or Arte.Chuva;
        var frente=FrenteArte;
        float menor=float.PositiveInfinity;
        Cascardo? proximo=null;
        V contato=default;
        void Testar(V pes,Cascardo? h)
        {
            var ponto=pes+V.UnitZ;
            if(!Habilidades.Alcanca(Mundo,centro,ponto,raio,frontal?frente:null))return;
            if(tipo==Arte.Rapido)
            {
                float d=V.DistanceSquared(centro,ponto);
                if(d<menor)(menor,proximo,contato)=(d,h,ponto);
                return;
            }
            Acertar(h==null?ContatoTiro.Boneco:ContatoTiro.Cascardo,dano,ponto,
                tipo is Arte.Escudo or Arte.Sismo?1.15f:.28f,hostil:h);
        }
        if(vidaTreino.Vivo)Testar(alvoTreino,null);
        if(PodeAtingirHostis)foreach(var h in inimigos)if(h.Vida.Vivo)Testar(h.Posicao,h);
        if(float.IsFinite(menor))
            Acertar(proximo==null?ContatoTiro.Boneco:ContatoTiro.Cascardo,dano,contato,.28f,hostil:proximo);
        if(tipo!=Arte.Chuva)Rastro(tipo==Arte.Meteoro?Arte.Fogo:tipo,
            explosao?centro:centro-V.UnitZ*(tipo is Arte.Sismo or Arte.Salto?.8f:1),raio,tipo==Arte.Sismo?.72f:tipo==Arte.Tormenta?.55f:.38f,frente);
    }

    private void MoverArte(float dt)
    {
        if(viagem is not {} v)return;
        dt=Math.Min(dt,v.Duracao-v.Tempo);
        v.Tempo+=dt;
        float t=Math.Min(1,v.Tempo/v.Duracao);

        if(v.Tipo==Arte.Avanco)
        {
            var delta=v.Ate-v.De;
            var frente=V.Normalize(delta);
            var antes=Jogador.Posicao;
            Jogador.Avancar(new(frente.X,frente.Y),false,dt,delta.Length()/v.Duracao);
            var de=antes+V.UnitZ;
            var ate=Jogador.Posicao+V.UnitZ;
            if(!v.Boneco && vidaTreino.Vivo && Habilidades.FaixaInvestida(Mundo,de,ate,frente,alvoTreino+V.UnitZ))
            {
                v.Boneco=true;
                Acertar(ContatoTiro.Boneco,v.Dano,alvoTreino+V.UnitZ);
            }
            if(PodeAtingirHostis)foreach(var h in inimigos)
                if(h.Vida.Vivo && !v.Acertos.Contains(h) &&
                   Habilidades.FaixaInvestida(Mundo,de,ate,frente,h.Posicao+V.UnitZ))
                {
                    v.Acertos.Add(h);
                    Acertar(ContatoTiro.Cascardo,v.Dano,h.Posicao+V.UnitZ,hostil:h);
                }
            if(t<1 && V.DistanceSquared(antes,Jogador.Posicao)>.00001f)return;
            viagem=null;
            Rastro(Arte.Avanco,v.De,V.Distance(v.De,Jogador.Posicao),.19f,frente);
            return;
        }
        else if(!Jogador.Deslocar(Corpo.Arco(v.De,v.Ate,t)))
        {
            viagem=null;
            return;
        }
        else if(t<1)return;
        viagem=null;
        danoPouso=v.Dano;
    }

    private void AtualizarArtes(float dt)
    {
        if(danoPouso>0 && (Jogador.NoChao || Jogador.Imersao>0))
        {
            float dano=danoPouso;
            danoPouso=0;
            if(Jogador.NoChao)
            {
                if(animando?.Tipo==Arte.Salto || continuacao==Arte.Salto)
                {
                    tempoPouso=tempoVisual;
                    PosarArte(Arte.Salto,1,0);
                    ImpactoMachado(Arte.Salto,dano,3.5f);
                }
                else Impactar(Arte.Salto,Jogador.Posicao+V.UnitZ,dano,3.5f);
            }
        }
        if(habilidades.Veu>0)Personagem.Raiz.Visible=false;
        for(int i=pulsos.Count-1;i>=0;i--)
        {
            var p=pulsos[i];
            if(p.Atraso>dt){pulsos[i]=p with {Atraso=p.Atraso-dt};continue;}
            pulsos.RemoveAt(i);
            var centro=p.Tipo is Arte.Danca or Arte.Tormenta?Jogador.Posicao+V.UnitZ:p.Centro;
            if(p.Tipo==Arte.Meteoro)SomDe(Som.Abalo,1);
            if(p.Tipo==Arte.Tormenta)SomDe(Som.Vento,.65f);
            if(p.Tipo==Arte.Danca)SomDe(Som.Adaga,.2f);
            Impactar(p.Tipo,centro,p.Dano,p.Raio);
        }
        AnimarRastros(dt);
    }

    private void LimparArtes()
    {
        viagem=null;
        danoPouso=0;
        habilidades.LimparEfeitos();
        pulsos.Clear();
        foreach(var r in rastros)r.No.QueueFree();
        rastros.Clear();
    }
}
