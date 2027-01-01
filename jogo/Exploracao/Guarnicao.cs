using System;
using System.Collections.Generic;
using System.Numerics;
using Cubetuzas.Voxels;
using Cubetuzas.WorldGen;

namespace Cubetuzas.Exploracao;

internal enum Papel { Exterior, Sentinela, Bastiao, Arqueiro, Conjurador, Espreitador }

internal sealed partial class Cascardo
{
    internal bool Elite {get;init;}
    internal Papel Tipo {get;init;}
    internal bool Guardiao=>Chefe || Tipo!=Papel.Exterior;
    internal float Preparo=>Chefe?AvisoRaiz:Tipo switch {
        Papel.Sentinela=>.55f,Papel.Bastiao=>1.15f,Papel.Conjurador=>1.35f,
        Papel.Espreitador=>.9f,_=>Aviso};
    internal float DuracaoGolpe=>Chefe?JanelaRaiz:Tipo switch {Papel.Arqueiro=>.85f,Papel.Espreitador=>.46f,_=>Janela};
    internal float Potencia=>Chefe?(Furioso?3.2f:2.6f):Tipo switch {Papel.Bastiao=>1.5f,Papel.Conjurador=>1.35f,Papel.Arqueiro=>.8f,_=>1};
    internal string AvisoGolpe=>Chefe?Instrucao:Tipo switch {
        Papel.Sentinela=>"Sentinela · corte",Papel.Bastiao=>"Bastião · pancada",
        Papel.Arqueiro=>"Arqueiro · flecha",Papel.Conjurador=>"Conjurador · saia do círculo",
        Papel.Espreitador=>"Espreitador · esquive para o lado",_=>"Investida! Afaste-se"};
    internal float Defesa(Vector3 atacante)=>Tipo==Papel.Bastiao &&
        Acao is AcaoInseto.Patrulha or AcaoInseto.Perseguicao &&
        Vector3.Dot(Frente,atacante-Posicao)>0?.35f:1;
    internal Vector3 Marca {get;private set;}
    internal Vector3 Flecha {get;private set;}
    private Vector3 velocidade,ultimo;
    private float memoria;
    private Ruinas? planta;
    private bool Distante=>Tipo is Papel.Arqueiro or Papel.Conjurador;

    internal static IEnumerable<Cascardo> Guarnicao(Ruinas mapa,int nivel,int mortos,List<Cascardo> grupo)
    {
        for(int i=1;i<mapa.Salas.Length;i++)
        {
            var sala=mapa.Salas[i];
            bool especial=sala.Tipo is TipoSala.Arena or TipoSala.Segredo;
            for(int j=0;j<(sala.Tipo==TipoSala.Arena?1:2);j++)
            {
                int id=2*i+j;
                if((mortos&(1<<id))!=0)continue;
                var papel=(i,j) switch {
                    (1,0)=>Papel.Sentinela,(1,1)=>Papel.Arqueiro,
                    (2,0)=>Papel.Bastiao,(3,1)=>Papel.Conjurador,(4,0)=>Papel.Espreitador,
                    (_,0)=>i%2==0?Papel.Sentinela:Papel.Espreitador,
                    _=>i%2==0?Papel.Conjurador:Papel.Arqueiro};
                bool elite=especial && j==0;
                if(elite)papel=sala.Tipo==TipoSala.Arena?Papel.Bastiao:Papel.Espreitador;
                var posto=sala.Centro+(j==0?-1:1)*(Vector3.UnitX*(i==1?4:2)+Vector3.UnitY);
                var h=new Cascardo(posto,Vector3.UnitY){Id=id,Tipo=papel,planta=mapa,
                    Elite=elite,Nome=elite?(sala.Tipo==TipoSala.Arena?"Guardião da arena":"Espreitador de elite"):papel==Papel.Bastiao?"Bastião":papel.ToString(),Nivel=elite?Math.Min(Progressao.Limite,nivel+2):nivel,Vizinhos=grupo};
                float baseVida=papel switch {Papel.Bastiao=>115,Papel.Sentinela=>80,Papel.Espreitador=>65,_=>55};
                h.Vida.AjustarMaxima((baseVida+4*(h.Nivel-1))*(elite?1.65f:1));
                yield return h;
            }
        }
    }

    private bool Territorio(Vector3 p)
    {
        int sala=planta!.Local(p);
        return (sala==Id/2 || sala<0) && Vector3.DistanceSquared(p,origem)<21*21;
    }
    private static Vector3 Plano(Vector3 p)=>new(p.X,p.Y,0);
    private bool Vigiar(Secoes mundo,Vector3 jogador,float dt,bool atacar,bool oculto)
    {
        var delta=Plano(jogador-Posicao);
        float d=delta.Length();
        var rumo=d>.001f?delta/d:Frente;
        var olho=Posicao+Vector3.UnitZ;
        var alvo=jogador+Vector3.UnitZ*.75f;
        bool ve=!oculto && d<16 && Territorio(jogador) && Interacao.CaminhoLivre(mundo,olho,alvo);
        if(ve){ultimo=jogador;memoria=1.6f;}else memoria-=dt;
        if(Acao==AcaoInseto.Preparo)
        {
            if(Tempo>=Preparo)
            {
                Entrar(AcaoInseto.Golpe);
                Flecha=olho;
                velocidade=Vector3.Normalize(Marca+Vector3.UnitZ*.75f-olho)*18;
            }
            return false;
        }
        if(Acao==AcaoInseto.Golpe)
        {
            if(Tempo>=DuracaoGolpe){Entrar(AcaoInseto.Recuperacao);return false;}
            if(atingiu)return false;
            if(Tipo==Papel.Arqueiro)
            {
                var p=Flecha+velocidade*dt;
                if(!Interacao.CaminhoLivre(mundo,Flecha,p) || !Territorio(p))
                {Entrar(AcaoInseto.Recuperacao);return false;}
                Flecha=p;
                atingiu=Vector3.DistanceSquared(p,alvo)<.38f;
            }
            else if(Tipo==Papel.Conjurador)
            {
                atingiu=true;
                return Vector3.DistanceSquared(jogador,Marca)<=2.2f*2.2f &&
                    Interacao.CaminhoLivre(mundo,olho,Marca+Vector3.UnitZ) &&
                    Interacao.CaminhoLivre(mundo,Marca+Vector3.UnitZ,alvo);
            }
            else
            {
                if(Tipo==Papel.Espreitador && !PassoLivre(mundo,Posicao+Frente*(15*dt),jogador) && d>1.5f)
                {Entrar(AcaoInseto.Recuperacao);return false;}
                atingiu=ve && Math.Abs(jogador.Z-Posicao.Z)<1.45f &&
                    d<=(Tipo==Papel.Espreitador?1.55f:2.35f) && Vector3.Dot(Frente,rumo)>.45f;
            }
            return atingiu;
        }
        if(Acao==AcaoInseto.Recuperacao)
        {
            if(Tempo>(Tipo==Papel.Sentinela?.85f:1.55f))Entrar(AcaoInseto.Perseguicao);
            return false;
        }
        if(ve || memoria>0)
        {
            if(Acao!=AcaoInseto.Perseguicao)Entrar(AcaoInseto.Perseguicao);
            float alcance=Distante?13:Tipo==Papel.Espreitador?7:1.8f;
            if(ve)Frente=rumo;
            if(ve && Distante && d<5 && PassoLivre(mundo,Posicao-rumo*(dt*3),jogador))return false;
            if(ve && d<=alcance && (Distante || Math.Abs(Posicao.Z-jogador.Z)<1.4f))
            {
                if(atacar){Marca=jogador;Entrar(AcaoInseto.Preparo);}
            }
            else Navegar(mundo,ultimo,jogador,3.6f*dt);
        }
        else if(Acao!=AcaoInseto.Patrulha)
        {
            if(Acao!=AcaoInseto.Retorno)Entrar(AcaoInseto.Retorno);
            if(Vector3.DistanceSquared(Posicao,origem)<.04f)Entrar(AcaoInseto.Patrulha);
            else Navegar(mundo,origem,jogador,dt*3);
        }
        else if(d<26)
        {
            var p=origem+eixo*sentido;
            Frente=eixo*sentido;
            if(Vector3.DistanceSquared(Posicao,p)<.02f || !PassoLivre(mundo,Posicao+Frente*dt,jogador))sentido=-sentido;
        }
        return false;
    }

    private bool Ocupado(Vector3 p)=>Vizinhos!=null && Vizinhos.Exists(h=>h!=this && h.Vida.Vivo &&
        Vector3.DistanceSquared(p,h.Posicao)<1.5f && Vector3.DistanceSquared(p,h.Posicao)<Vector3.DistanceSquared(Posicao,h.Posicao));

    private static bool Piso(Secoes m,ref Vector3 p)
    {
        int x=(int)p.X,y=(int)p.Y,z=(int)p.Z;
        if(!m.Residente(x,y))return false;
        if(m.Ler(x,y,z)!=0)z++;
        else if(m.Ler(x,y,z-1)==0)z--;
        p.Z=z;
        return Liquido.Bloqueia(m.Ler(x,y,z-1)) && m.Ler(x,y,z)==0 && m.Ler(x,y,z+1)==0;
    }
    private bool PassoLivre(Secoes m,Vector3 p,Vector3 jogador)
    {
        if(!Piso(m,ref p) || !Territorio(p) || Ocupado(p) || Vector3.DistanceSquared(p,jogador)<.95f)return false;
        for(int x=(int)(p.X-.32f);x<=p.X+.32f;x++)
        for(int y=(int)(p.Y-.32f);y<=p.Y+.32f;y++)
            if(m.Ler(x,y,(int)p.Z+1)!=0 || m.Ler(x,y,(int)p.Z+2)!=0)return false;
        Posicao=p;
        return true;
    }

    // Busca local apenas quando o caminho direto está obstruído. Cada aresta sobe ou desce no máximo um bloco.
    private Vector3 desvio;
    private float proximaBusca;
    private static readonly Vector3[] eixos=[Vector3.UnitX,-Vector3.UnitX,Vector3.UnitY,-Vector3.UnitY];
    private void Navegar(Secoes m,Vector3 destino,Vector3 jogador,float passo)
    {
        bool Andar(Vector3 alvo)
        {
            var d=Plano(alvo-Posicao);
            if(d.LengthSquared()<.0001f)return false;
            Frente=Vector3.Normalize(d);
            return PassoLivre(m,Posicao+Frente*Math.Min(passo,d.Length()),jogador);
        }
        if(desvio!=default && Plano(desvio-Posicao).LengthSquared()>.01f && Andar(desvio))return;
        desvio=default;
        if(Andar(destino) || Tempo<proximaBusca)return;
        proximaBusca=Tempo+.3f;
        var inicio=new Vector3((int)Posicao.X+.5f,(int)Posicao.Y+.5f,Posicao.Z);
        var fila=new PriorityQueue<Vector3,float>();
        var primeiro=new Dictionary<Vector3,Vector3>{{inicio,inicio}};
        fila.Enqueue(inicio,0);
        while(fila.TryDequeue(out var atual,out _) && primeiro.Count<360)
        {
            if(atual!=inicio && Plano(atual-destino).LengthSquared()<1.1f){desvio=primeiro[atual];return;}
            foreach(var dir in eixos)
            {
                var p=atual+dir;
                if(!Piso(m,ref p) || primeiro.ContainsKey(p) || !Territorio(p) || Ocupado(p))continue;
                primeiro[p]=atual==inicio?p:primeiro[atual];
                fila.Enqueue(p,Vector3.DistanceSquared(destino,p));
            }
        }
    }
}
