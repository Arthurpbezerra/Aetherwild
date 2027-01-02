using System;
using System.Numerics;
using Cubetuzas.Voxels;

namespace Cubetuzas.Exploracao;

internal enum Comportamento { Repouso, Passeio, Alerta, Fuga }

internal sealed class Brumelo
{
    internal const float Altura=1.48f*Escalas.PorteBrumelo;
    internal const float Contato=Corpo.Raio+.61f*Escalas.PorteBrumelo;
    private Corpo CorpoPet(Vector3 p)=>new(mundo,p,Altura,.34f*Escalas.PorteBrumelo,Corpo.LinhaAgua*Escalas.PorteBrumelo);
    internal EspeciePet Especie {get;set;}
    internal int NivelVinculo {get;set;}=1;
    internal string Nome=>Especie.ToString();
    private readonly Secoes mundo;
    private readonly Vector3 inicio,fim;
    private Vector3 destino;
    private float espera=2;
    private bool assustado;
    private Vector3? retorno;
    private Vector3 direcaoFuga;
    internal Vector3 Posicao {get;private set;}
    internal Vector3 Frente {get;private set;}=Vector3.UnitX;
    internal Comportamento Estado {get;private set;}
    internal float Percurso {get;private set;}
    internal float Tempo {get;private set;}

    internal Brumelo(Secoes dados,Vector3 a,Vector3 b)
    {
        mundo=dados;
        inicio=Posicao=a;
        fim=destino=b;
    }

    // O animal terrestre só pisa em superfícies contínuas, secas e na mesma altura.
    internal static bool Livre(Secoes dados,Vector3 p)
    {
        const float raio=.66f*Escalas.PorteBrumelo;
        int z=(int)p.Z;
        for(int x=(int)MathF.Floor(p.X-raio);x<p.X+raio;x++)
        for(int y=(int)MathF.Floor(p.Y-raio);y<p.Y+raio;y++)
        {
            if(!dados.Residente(x,y) || !Liquido.Bloqueia(dados.Ler(x,y,z-1)) ||
                dados.Ler(x,y,z)!=0 || dados.Ler(x,y,z+1)!=0 || Liquido.Bloqueia(dados.Ler(x,y,z+2))) return false;
        }
        return true;
    }

    internal static Brumelo? Encontrar(Secoes dados,Vector3 jogador)
    {
        // O jogador inicia olhando para -X. Procurar um trecho lateral livre perto da clareira.
        for(int d=4;d<=12;d++)
        for(int lateral=2;lateral<=d;lateral++)
        foreach(int lado in new[]{1,-1})
        for(int h=0;h<=4;h++)
        {
            var a=jogador+new Vector3(-d+.5f,lado*(lateral-.5f),h switch {1=>1,2=>-1,3=>2,4=>-2,_=>0});
            if(!Livre(dados,a)) continue;
            foreach(var eixo in new[]{lado*Vector3.UnitY,-Vector3.UnitX,-lado*Vector3.UnitY,Vector3.UnitX})
            {
                int n=0;
                while(n<4 && Livre(dados,a+eixo*(n+1)) && Vector3.Distance(a+eixo*(n+1),jogador)>3.5f) n++;
                if(n>=2) return new(dados,a,a+eixo*n);
            }
        }
        return null;
    }

    internal static Brumelo? Atrair(Secoes mundo,Vector3 jogador,Vector3 frente)
    {
        // O visitante precisa ficar visível, com espaço para um pequeno passeio.
        var lateral=new Vector3(-frente.Y,frente.X,0);
        for(int d=4;d<=7;d++)
        foreach(int lado in new[]{0,-1,1,-2,2})
        foreach(int h in new[]{0,1,-1,2,-2})
        {
            var alvo=jogador+frente*d+lateral*lado;
            var p=new Vector3(MathF.Floor(alvo.X)+.5f,MathF.Floor(alvo.Y)+.5f,MathF.Round(alvo.Z)+h);
            if(!Livre(mundo,p) || !Interacao.CaminhoLivre(mundo,jogador+Vector3.UnitZ*Corpo.Olhos,p+Vector3.UnitZ*.7f))continue;
            var eixo=MathF.Abs(lateral.X)>.7f?Vector3.UnitX:Vector3.UnitY;
            foreach(int sentido in new[]{1,-1})
            {
                var q=p+eixo*sentido;
                if(Livre(mundo,q))return new(mundo,p,q){Especie=EspeciePet.Luneco};
            }
        }
        return null;
    }

    internal bool Encosta(Vector3 p)=>p.Z<Posicao.Z+Altura && p.Z+Corpo.Altura>Posicao.Z &&
        MathF.Abs(p.X-Posicao.X)<Contato && MathF.Abs(p.Y-Posicao.Y)<Contato;

    private Corpo? seguidor;
    private float travado,proximaBusca;
    internal bool Amigo=>seguidor!=null;
    internal bool Perto(Vector3 jogador)=>Vector3.DistanceSquared(jogador,Posicao)<=3.2f*3.2f &&
        Interacao.CaminhoLivre(mundo,jogador+Vector3.UnitZ*Corpo.Olhos,Posicao+Vector3.UnitZ*(.9f*Escalas.PorteBrumelo));

    internal void RestaurarVinculo(Vector3 p)
    {
        travado=proximaBusca=0;
        seguidor=CorpoPet(p);
        Posicao=p;
        Estado=Comportamento.Repouso;
    }

    internal bool Alimentar(Vector3 jogador,Inventario bolsa)
    {
        var alimento=Especie==EspeciePet.Luneco?Recurso.Erva:Recurso.Fruta;
        if(Amigo || !Perto(jogador) || bolsa.Quantidade(alimento)<1) return false;
        var corpo=CorpoPet(Posicao);
        if(!bolsa.Consumir(alimento)) return false;
        seguidor=corpo;
        Estado=Comportamento.Repouso;
        return true;
    }

    private void Seguir(Vector3 jogador,float dt)
    {
        var delta=jogador-Posicao;
        delta.Z=0;
        float d=delta.Length();
        if(d>.01f) Frente=delta/d;
        float parada=Especie==EspeciePet.Luneco?1.45f:1.85f;
        bool andar=d>parada;
        var anterior=Posicao;
        var rumo=andar?new Vector2(Frente.X,Frente.Y):Vector2.Zero;
        seguidor!.Avancar(rumo,false,dt,Math.Clamp((d-parada+.15f)*(Especie==EspeciePet.Luneco?4:3),1.6f,Corpo.Corrida+1));
        Posicao=seguidor.Posicao;
        float passo=Vector3.Distance(anterior,Posicao);
        Percurso+=passo;
        Estado=passo>.001f?Comportamento.Passeio:Comportamento.Repouso;
        travado=andar && passo<dt*.1f?travado+dt:0;
    }

    internal void Reagrupar(Vector3 jogador)
    {
        if(!Amigo || Tempo<proximaBusca || (travado<Companheiros.EsperaPorNivel(NivelVinculo) && Vector3.DistanceSquared(Posicao,jogador)<144)) return;
        for(int r=2;r<=4;r++)
        for(int x=-r;x<=r;x++)
        for(int y=-r;y<=r;y++)
        {
            if(Math.Max(Math.Abs(x),Math.Abs(y))!=r) continue;
            var p=new Vector3(MathF.Floor(jogador.X)+x+.5f,MathF.Floor(jogador.Y)+y+.5f,MathF.Round(jogador.Z));
            if(!Livre(mundo,p) || Liquido.Bloqueia(mundo.Ler((int)p.X,(int)p.Y,(int)p.Z+2)) ||
                !Interacao.CaminhoLivre(mundo,jogador+Vector3.UnitZ,p+Vector3.UnitZ)) continue;
            seguidor=CorpoPet(p);
            Posicao=p;
            travado=0;
            return;
        }
        proximaBusca=Tempo+.5f;
    }

    internal void Avancar(Vector3 jogador,float dt,bool temFruta=false)
    {
        Tempo+=dt;
        if(Amigo) { Seguir(jogador,dt); return; }
        if(temFruta && Perto(jogador))
        {
            var olhar=jogador-Posicao;
            olhar.Z=0;
            if(olhar.LengthSquared()>.001f) Frente=Vector3.Normalize(olhar);
            Estado=Comportamento.Alerta;
            espera=.55f;
            return;
        }
        var delta=jogador-Posicao;
        float distancia=delta.Length();
        delta.Z=0;
        if(distancia>3.8f) assustado=false;
        if(!assustado && distancia<3.1f)
        {
            assustado=true;
            Estado=Comportamento.Alerta;
            espera=.55f;
        }
        if(Estado==Comportamento.Alerta)
        {
            if(delta.LengthSquared()>.001f) Frente=Vector3.Normalize(delta);
            if((espera-=dt)>0) return;
            retorno??=Posicao;
            direcaoFuga=-Frente;
            Estado=Comportamento.Fuga;
            espera=1.25f;
        }
        if(Estado==Comportamento.Repouso)
        {
            if((espera-=dt)>0) return;
            Estado=Comportamento.Passeio;
        }
        bool fuga=Estado==Comportamento.Fuga;
        var rumo=fuga?direcaoFuga:(retorno??destino)-Posicao;
        if(!fuga && retorno.HasValue && rumo.LengthSquared()<.001f)
        {
            retorno=null;
            rumo=destino-Posicao;
        }
        if(rumo.LengthSquared()<.001f || (fuga && (espera-=dt)<=0))
        {
            Parar();
            return;
        }
        var dir=Vector3.Normalize(rumo);
        float restante=Math.Min(dt*(fuga?2.9f:1.1f),rumo.Length());
        while(restante>0)
        {
            float passo=Math.Min(.12f,restante);
            var alvo=Posicao+dir*passo;
            if(!Livre(mundo,alvo) || Vector3.Distance(alvo,inicio)>6 ||
                (Vector3.Distance(alvo,jogador)<1.35f && Vector3.Distance(alvo,jogador)<Vector3.Distance(Posicao,jogador)))
            {
                Parar();
                return;
            }
            Frente=dir;
            Posicao=alvo;
            Percurso+=passo;
            restante-=passo;
        }
    }

    private void Parar()
    {
        if(Estado!=Comportamento.Fuga && !retorno.HasValue) destino=destino==fim?inicio:fim;
        Estado=Comportamento.Repouso;
        espera=1.6f;
    }
}
