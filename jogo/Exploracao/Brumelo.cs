using System;
using System.Numerics;
using Cubetuzas.Voxels;

namespace Cubetuzas.Exploracao;

internal enum Comportamento { Repouso, Passeio, Alerta, Fuga }

internal sealed class Brumelo
{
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
        const float raio=.66f;
        int z=(int)p.Z;
        for(int x=(int)MathF.Floor(p.X-raio);x<p.X+raio;x++)
        for(int y=(int)MathF.Floor(p.Y-raio);y<p.Y+raio;y++)
        {
            if(!dados.Residente(x,y) || !Liquido.Bloqueia(dados.Ler(x,y,z-1)) ||
                dados.Ler(x,y,z)!=0 || dados.Ler(x,y,z+1)!=0) return false;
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

    internal bool Encosta(Vector3 p)=>p.Z<Posicao.Z+1.45f && p.Z+Corpo.Altura>Posicao.Z &&
        MathF.Abs(p.X-Posicao.X)<.95f && MathF.Abs(p.Y-Posicao.Y)<.95f;

    internal void Avancar(Vector3 jogador,float dt)
    {
        Tempo+=dt;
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
