using System;
using System.Numerics;
using Cubetuzas.Voxels;

namespace Cubetuzas.Exploracao;

internal sealed class Disparo
{
    internal float Tempo {get;private set;}=-1;
    internal bool Ativo=>Tempo>=0;
    internal float Carga {get;private set;}
    private bool repeticao,solto,liberouArco,proximaFlecha;

    internal void SoltarArco()
    {
        if(Ativo && !solto)liberouArco=true;
    }

    internal void PuxarArco()
    {
        // Uma nova pressão pode encurtar a recuperação, nunca cancelar a flecha anterior.
        if(Ativo && !solto){proximaFlecha=true;return;}
        Cancelar();
        Comecar(true);
    }

    internal void Comecar(bool clique)
    {
        if(Ativo)return;
        Tempo=0;
        repeticao=!clique;
        Carga=0;
        solto=false;
    }
    internal void Cancelar()
    {
        Tempo=-1;
        liberouArco=proximaFlecha=false;
    }

    internal bool Avancar(PerfilDisparo perfil,bool segurando,float dt)
    {
        if(!Ativo)return false;
        bool arco=perfil==BalanceamentoCombate.Arco;
        if(arco && solto && proximaFlecha)PuxarArco();
        if(arco && liberouArco)segurando=false;
        // A repetição já começou. Soltar impede apenas o próximo ciclo.
        Tempo+=dt;
        if(!solto && arco)
        {
            Carga=Math.Clamp((Tempo-perfil.Preparo)/perfil.Sustentacao,0,1);
            if(segurando)
            {
                // Manter a última pose com a flecha encaixada, sem entrar no retorno.
                Tempo=Math.Min(Tempo,MathF.BitDecrement(perfil.Soltura));
                return false;
            }
        }
        if(!solto && Tempo>=((repeticao || segurando)?perfil.Soltura:perfil.Preparo))
        {
            solto=true;
            Tempo=perfil.Soltura;
            return true;
        }
        if(Tempo>=perfil.Ciclo)Cancelar();
        return false;
    }
}

internal enum ContatoTiro { Livre, Parede, Boneco, Cascardo, Fim }

internal sealed class Projetil(Vector3 origem,Vector3 direcao,PerfilDisparo perfil)
{
    internal Vector3 Posicao {get;private set;}=origem;
    internal readonly float Dano=perfil.Dano;
    private float restante=perfil.Alcance;

    // A mira e o voo escolhem o primeiro contato no segmento inteiro do quadro.
    internal static ContatoTiro Rastrear(Secoes mundo,Vector3 a,Vector3 b,Vector3 boneco,
        System.Collections.Generic.List<Cascardo> inimigos,out Vector3 ponto,out Cascardo? atingido)
    {
        var d=b-a;
        float comprimento=d.Length();
        ponto=b;
        atingido=null;
        if(comprimento<.00001f)return ContatoTiro.Livre;
        var barreira=Interacao.Primeiro(mundo,a,d/comprimento,comprimento,true,true);
        float menor=barreira is {} bloco?Vector3.Distance(a,bloco.Ponto)/comprimento:1.00001f;
        var contato=barreira is null?ContatoTiro.Livre:ContatoTiro.Parede;
        void Caixa(Vector3 centro,float raio,float baseZ,float topo,ContatoTiro alvo)
        {
            if(CorteEspada.Segmento(a,b,centro+new Vector3(-raio,-raio,baseZ),
                centro+new Vector3(raio,raio,topo),out float t) && t<menor)
                (menor,contato)=(t,alvo);
        }
        Caixa(boneco,.45f,.57f,1.63f,ContatoTiro.Boneco);
        Caixa(boneco,.30f,1.51f,2.09f,ContatoTiro.Boneco);
        foreach(var h in inimigos)
        {
            if(!h.Vida.Vivo)continue;
            float antes=menor;
            Caixa(h.Posicao,h.RaioCorpo,.18f,h.Topo,ContatoTiro.Cascardo);
            if(menor<antes)atingido=h;
        }
        ponto=a+d*Math.Min(1,menor);
        return contato;
    }

    internal ContatoTiro Avancar(Secoes mundo,float dt,Vector3 boneco,System.Collections.Generic.List<Cascardo> inimigos,out Cascardo? atingido)
    {
        float passo=Math.Min(restante,perfil.Velocidade*dt);
        var contato=Rastrear(mundo,Posicao,Posicao+direcao*passo,boneco,inimigos,out var fim,out atingido);
        Posicao=fim;
        restante-=passo;
        return contato==ContatoTiro.Livre && restante<=0?ContatoTiro.Fim:contato;
    }
}
