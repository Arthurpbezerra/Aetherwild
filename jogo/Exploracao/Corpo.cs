using System;
using System.Numerics;
using Cubetuzas.Voxels;

namespace Cubetuzas.Exploracao;

// Posição dos pés na simulação, com Z vertical. Caixa alinhada aos voxels.
public sealed class Corpo
{
    // Mesmo volume jogável para as aparências. Cabelo e acessórios não bloqueiam passagens.
    public const float Altura=1.55f, Olhos=1.24f;
    internal const float Raio=.34f*Escalas.PorteD;
    private readonly float alturaFisica,raioFisico,linhaFisica;
    private readonly Secoes mundo;
    public Vector3 Posicao { get; private set; }
    public float Vertical { get; private set; }
    public bool Nadando { get; private set; }
    public float Imersao { get; private set; }
    public const float LinhaAgua=1.1f;
    public bool NoChao { get; private set; }

    public Corpo(Secoes dados, Vector3 inicio):this(dados,inicio,Altura,Raio,LinhaAgua) {}

    internal Corpo(Secoes dados,Vector3 inicio,float altura,float raio,float linha)
    {
        alturaFisica=altura;
        raioFisico=raio;
        linhaFisica=linha;
        mundo = dados;
        if (Ocupado(inicio)) throw new ArgumentException("Início dentro de bloco");
        Posicao = inicio;
        NoChao = Ocupado(inicio - Vector3.UnitZ*.001f);
        MedirAgua();
    }

    private bool Ocupado(Vector3 p)
    {
        for (int y=(int)MathF.Floor(p.Y-raioFisico); y < p.Y+raioFisico; y++)
        for (int x=(int)MathF.Floor(p.X-raioFisico); x < p.X+raioFisico; x++)
        {
            if (!mundo.Residente(x,y)) return true;
            for (int z=(int)MathF.Floor(p.Z); z < p.Z+alturaFisica; z++)
                if (Liquido.Bloqueia(mundo.Ler(x,y,z))) return true;
        }
        return false;
    }

    private void MedirAgua()
    {
        int x=(int)MathF.Floor(Posicao.X),y=(int)MathF.Floor(Posicao.Y),z=(int)MathF.Floor(Posicao.Z);
        if(mundo.Ler(x,y,z)!=Liquido.Id)
        {
            Imersao=0;
            Nadando=false;
            return;
        }
        int topo=z+1;
        while(topo<Escalas.Altura && mundo.Ler(x,y,topo)==Liquido.Id) topo++;
        Imersao=topo-Posicao.Z;
        bool profundo=topo-z>=2 || mundo.Ler(x,y,z-1)==Liquido.Id;
        if(profundo && Imersao>=.35f)
        {
            impulso=null;
            if(!Nadando) Vertical=Math.Clamp(Vertical,-3,3);
            Nadando=true;
        }
        else Nadando=false;
    }

    internal System.Collections.Generic.List<Cascardo>? Hostis {get;set;}
    internal Vector3? Boneco {get;set;}
    internal Vector3? Morador {get;set;}
    internal Brumelo? Animal {get;set;}

    private bool EntidadeBloqueia(Vector3 alvo)
    {
        if(Hostis!=null)foreach(var h in Hostis)
        if(h.Vida.Vivo && alvo.Z<h.Posicao.Z+h.Topo && alvo.Z+alturaFisica>h.Posicao.Z &&
            Vector2.DistanceSquared(new(alvo.X,alvo.Y),new(h.Posicao.X,h.Posicao.Y))<(h.RaioCorpo+.02f+Raio)*(h.RaioCorpo+.02f+Raio) &&
            Vector3.DistanceSquared(alvo,h.Posicao)<Vector3.DistanceSquared(Posicao,h.Posicao)) return true;
        if(Boneco is {} b && alvo.Z<b.Z+2 && alvo.Z+alturaFisica>b.Z &&
            Math.Abs(alvo.X-b.X)<.39f+Raio && Math.Abs(alvo.Y-b.Y)<.39f+Raio &&
            Vector3.DistanceSquared(alvo,b)<Vector3.DistanceSquared(Posicao,b)) return true;
        if(Morador is {} npc && alvo.Z<npc.Z+1.67f && alvo.Z+alturaFisica>npc.Z &&
            Math.Abs(alvo.X-npc.X)<.42f*Escalas.PorteD+Raio && Math.Abs(alvo.Y-npc.Y)<.42f*Escalas.PorteD+Raio &&
            Vector3.DistanceSquared(alvo,npc)<Vector3.DistanceSquared(Posicao,npc)) return true;
        if(Animal is {} animal && animal.Encosta(alvo) &&
            Vector3.DistanceSquared(alvo,animal.Posicao)<Vector3.DistanceSquared(Posicao,animal.Posicao)) return true;
        return false;
    }

    // Varre o volume inteiro, inclusive entre o ponto de partida e o destino do teleporte.
    internal bool TrechoLivre(Vector3 ate)=>LivreEntre(Posicao,ate);
    private bool LivreEntre(Vector3 de,Vector3 ate,bool ignorarAtores=false)
    {
        int n=Math.Max(1,(int)MathF.Ceiling(Vector3.Distance(de,ate)/.1f));
        for(int i=1;i<=n;i++)
        {
            var p=Vector3.Lerp(de,ate,i/(float)n);
            if(Ocupado(p) || !ignorarAtores && EntidadeBloqueia(p))return false;
        }
        return true;
    }

    internal bool Apoiado(Vector3 p)=>Ocupado(p-Vector3.UnitZ*.06f) && !Ocupado(p);
    // Salto testa a parábola, teleporte permite passar por atores, nunca terminar dentro deles.
    internal bool PlanejarArte(Arte tipo,Vector3 rumo,float alcance,out Vector3 destino)
    {
        destino=Posicao;
        bool salto=tipo==Arte.Salto;
        for(float d=alcance;d>=.25f;d-=.25f)
        {
            var p=Posicao+rumo*d;
            if(tipo==Arte.Teleporte && !NoChao)
            {
                if(EntidadeBloqueia(p) || !LivreEntre(Posicao,p,true))continue;
                destino=p;
                return true;
            }
            for(int z=salto?2:1;z>=-3;z--)
            {
                var fim=p+Vector3.UnitZ*z;
                if(!Apoiado(fim) || EntidadeBloqueia(fim))continue;
                if(salto)
                {
                    var anterior=Posicao;
                    bool livre=true;
                    for(int i=1;i<=24;i++)
                    {
                        var proximo=Arco(Posicao,fim,i/24f);
                        if(!LivreEntre(anterior,proximo)){livre=false;break;}
                        anterior=proximo;
                    }
                    if(!livre)continue;
                }
                else
                {
                    var alto=Vector3.UnitZ*Math.Max(0,z);
                    if(!LivreEntre(Posicao,Posicao+alto,true) ||
                       !LivreEntre(Posicao+alto,p+alto,true) || !LivreEntre(p+alto,fim,true))continue;
                }
                destino=fim;
                return true;
            }
        }
        return false;
    }

    internal static Vector3 Arco(Vector3 a,Vector3 b,float t)=>
        Vector3.Lerp(a,b,t)+Vector3.UnitZ*(10*t*(1-t));

    // Disponível inclusive no quadro de contato para o futuro cálculo de dano de queda.
    internal bool PousoProtegido { get; private set; }

    internal bool Teleportar(Vector3 rumo,float alcance)
    {
        if(!PlanejarArte(Arte.Teleporte,rumo,alcance,out var fim))return false;
        PousoProtegido=!NoChao;
        Reposicionar(fim);
        return true;
    }

    internal bool Deslocar(Vector3 ate)
    {
        if(!TrechoLivre(ate))return false;
        Reposicionar(ate);
        return true;
    }

    private void Reposicionar(Vector3 ate)
    {
        Posicao=ate;
        impulso=null;
        Vertical=0;
        NoChao=Apoiado(ate);
        MedirAgua();
    }

    private void Andar(Vector3 delta,bool subir)
    {
        var alvo=Posicao+delta;
        if(EntidadeBloqueia(alvo))return;
        if (!Ocupado(alvo)) Posicao=alvo;
        else if(Nadando && Imersao<=linhaFisica+.15f)
        {
            // A margem pode estar no nível da água ou, com Espaço, um bloco acima.
            for(int extra=Imersao>1 ? -1 : 0;extra<=(subir?1:0);extra++)
            {
                var elevacao=Vector3.UnitZ*(Imersao+extra);
                if(Ocupado(Posicao+elevacao)) break;
                if(Ocupado(alvo+elevacao)) continue;
                Posicao=alvo+elevacao;
                Vertical=0;
                break;
            }
        }
        else if (NoChao && !Ocupado(Posicao+Vector3.UnitZ) && !Ocupado(alvo+Vector3.UnitZ))
            Posicao=alvo+Vector3.UnitZ;
    }

    public const float Caminhada=5f;
    public const float MultiplicadorCorrida=2.75f;
    public const float Corrida=Caminhada*MultiplicadorCorrida;
    public const float BaseAgua=4, LimiteAgua=8;
    private Vector2? impulso;
    internal bool ImpulsoAereo(Vector3 frente)
    {
        if(NoChao || Imersao>0 || !TrechoLivre(Posicao+Vector3.UnitZ*.2f))return false;
        impulso=new Vector2(frente.X,frente.Y)*10;
        Vertical=10.5f;
        return true;
    }

    public void Avancar(Vector2 direcao, bool pular, float dt,float velocidade=Caminhada,
        bool subir=false,bool mergulhar=false,bool esquivando=false)
    {
        if (direcao.LengthSquared()>1) direcao=Vector2.Normalize(direcao);
        if(NoChao || Nadando)PousoProtegido=false;
        if(NoChao) impulso=null;
        float agua=Math.Min(velocidade,LimiteAgua);
        if (pular && NoChao && !Nadando)
        {
            impulso=direcao*(Imersao>0 ? agua*.65f : velocidade);
            Vertical=10;
            NoChao=false;
        }

        // No máximo 0,25 bloco por subpasso mesmo em queda à velocidade terminal.
        int passos=Math.Max(1,(int)MathF.Ceiling(dt*Math.Max(32,velocidade)/.25f));
        float t=dt/passos;
        for (int i=0;i<passos;i++)
        {
            float ritmo=Nadando ? 3+(agua-BaseAgua)*.5f : Imersao>0 ? agua*.65f : velocidade;
            var horizontal=esquivando && (!NoChao || Imersao>0)?Vector2.Zero:impulso ?? direcao*ritmo;
            Andar(Vector3.UnitX*(horizontal.X*t),subir);
            if(Nadando) MedirAgua();
            Andar(Vector3.UnitY*(horizontal.Y*t),subir);
            MedirAgua();
            if(Nadando)
            {
                float alvoVertical=mergulhar ? -3.5f :
                    Math.Clamp((Imersao-linhaFisica)*(subir?8:5),-3,subir?5:2.5f);
                Vertical+=(alvoVertical-Vertical)*(1-MathF.Exp(-18*t));
                if(!mergulhar && Math.Abs(Imersao-linhaFisica)<.001f && Math.Abs(Vertical)<.01f)
                    Vertical=0;
            }
            else Vertical=Math.Max(-32,Vertical-22*t);
            var alvo=Posicao+Vector3.UnitZ*(Vertical*t);
            NoChao=false;
            if (Ocupado(alvo))
            {
                NoChao=Vertical<0;
                alvo.Z=NoChao ? MathF.Floor(Posicao.Z) : MathF.Ceiling(Posicao.Z+alturaFisica)-alturaFisica;
                Vertical=0;
            }
            Posicao=alvo;
        }
        MedirAgua();
    }
}
