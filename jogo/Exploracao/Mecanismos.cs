using System;
using System.Numerics;
using Cubetuzas.WorldGen;

namespace Cubetuzas.Exploracao;

[Flags]
internal enum Marco { Nenhum=0, Chave=1, Portao=2, Alavanca=4 }

internal sealed record Passagem(Sala Destino,Vector3 Rumo,Vector3 Centro,Marco Abertura)
{
    internal Vector3 Frente=>Centro-Rumo*1.5f;
    internal static Passagem Criar(Ruinas mapa,TipoSala tipo,Marco abertura)
    {
        var fim=Array.Find(mapa.Salas,s=>s.Tipo==tipo)!;
        var pai=mapa.Salas[fim.Pai];
        var rumo=Vector3.Normalize(new Vector3(fim.X-pai.X,fim.Y-pai.Y,0));
        return new(fim,rumo,fim.Centro-rumo*(fim.Raio+1),abertura);
    }

    // O vão entre ombreiras mede sete blocos por seis. A grade visual é independente.
    internal void Fechar(Ruinas mapa,bool fechado)
    {
        for(int i=-Ruinas.Vao;i<=Ruinas.Vao;i++)
        for(int z=0;z<6;z++)
            mapa.Mundo.Editar((int)(Centro.X+i*Rumo.Y),(int)(Centro.Y-i*Rumo.X),
                (int)Centro.Z+z,fechado?(byte)98:(byte)0);
    }
}

internal sealed class Mecanismos
{
    private readonly Ruinas mapa;
    internal readonly Passagem Arena,Secreta;
    internal readonly Vector3 Chave,Alavanca;
    internal Marco Estado {get;private set;}
    internal bool Feito(Marco m)=>(Estado&m)==m;
    internal int IdVigia(Passagem porta)=>2*Array.IndexOf(mapa.Salas,porta.Destino);
    internal bool Vencido(Passagem porta,int mortos)=>(mortos&(1<<IdVigia(porta)))!=0;

    internal Mecanismos(Ruinas planta,Marco estado)
    {
        mapa=planta;
        Estado=estado;
        Arena=Passagem.Criar(mapa,TipoSala.Arena,Marco.Portao);
        Secreta=Passagem.Criar(mapa,TipoSala.Segredo,Marco.Alavanca);
        Chave=mapa.Salas[1].Centro;
        var pai=mapa.Salas[Secreta.Destino.Pai];
        Alavanca=pai.Centro+Secreta.Rumo*4+Vector3.Cross(Secreta.Rumo,Vector3.UnitZ)*3;
        // Na planta em árvore, apenas as duas folhas finais podem estar fechadas.
        if(mapa.Local(Chave)!=1 || mapa.Local(Alavanca)!=Secreta.Destino.Pai ||
            !Brumelo.Livre(mapa.Mundo,Chave) || !Brumelo.Livre(mapa.Mundo,Alavanca))
            throw new InvalidOperationException("Mecanismo inacessível");
    }

    internal void Instalar()
    {
        Arena.Fechar(mapa,!Feito(Marco.Portao));
        Secreta.Fechar(mapa,!Feito(Marco.Alavanca));
    }

    internal bool Ativar(Marco m)
    {
        if(Feito(m))return false;
        switch(m)
        {
            case Marco.Chave:break;
            case Marco.Portao when Feito(Marco.Chave):Arena.Fechar(mapa,false);break;
            case Marco.Alavanca:Secreta.Fechar(mapa,false);break;
            default:return false;
        }
        Estado|=m;
        return true;
    }
}

internal sealed class Runa(Vector3 centro)
{
    internal readonly Vector3 Centro=centro;
    internal const float Alerta=1.15f,Raio=1.85f;
    internal float Tempo {get;private set;}
    internal bool Avancar(Vector3 p,float dt)
    {
        bool perto=Vector2.DistanceSquared(new(p.X,p.Y),new(Centro.X,Centro.Y))<=Raio*Raio &&
            Math.Abs(p.Z-Centro.Z)<.65f;
        if(Tempo<0){Tempo=Math.Min(0,Tempo+dt);return false;}
        if(Tempo==0 && !perto)return false;
        Tempo+=dt;
        if(Tempo<Alerta)return false;
        Tempo=-3;
        return perto;
    }
}
