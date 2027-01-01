using System;
using System.Numerics;
using Cubetuzas.Figuras;

namespace Cubetuzas.Exploracao;

internal readonly record struct Lamina(Vector3 Base,Vector3 Ponta,bool Pesada=false)
{
    internal Lamina Ate(Lamina outra,float t)=>new(Vector3.Lerp(Base,outra.Base,t),Vector3.Lerp(Ponta,outra.Ponta,t),Pesada);
}

internal enum Golpe { HorizontalDireito, HorizontalEsquerdo, Descendente, Ascendente, Vertical, Estocada, DiagonalInversa, PontaAlta, PontaLonga }

// Capturar uma cópia dos parâmetros ao iniciar a ação. Modificadores futuros
// multiplicam AttackSpeed sem modificar os valores salvos ou o relógio do jogo.
internal readonly record struct AjusteGolpe(Golpe Tipo,float AttackSpeed,float Preparo,
    float Execucao,float Recuperacao,float Corpo,float Mobilidade)
{
    internal static readonly AjusteGolpe Padrao=new(Golpe.HorizontalDireito,1,1,1,1,1,1);

    internal RitmoCorte Calcular(bool dupla,float multiplicador=1)=>
        (dupla?BalanceamentoCombate.EspadaGrande:BalanceamentoCombate.Espada).Calcular(this,multiplicador);
}

internal readonly record struct RitmoCorte(float Inicio,float Fim,float Duracao,float Reducao,Golpe Tipo,float Corpo)
{
    internal static readonly RitmoCorte Leve=AjusteGolpe.Padrao.Calcular(false);

    internal string Fase(float t)=>t<0 || t>=Duracao?"Repouso":
        t<Inicio?"Preparação":t<Fim?"Corte ativo":"Recuperação";

    // A passada desacelera suavemente, independentemente da pose dos punhos.
    internal float Mobilidade(float t)
    {
        float u=Math.Clamp(Math.Min(t/Inicio,(Duracao-t)/(Duracao-Fim)),0,1);
        return 1-Reducao*u*u*(3-2*u);
    }

    // Integral da redução suave para amostragem direta no laboratório.
    internal float TempoPerdido(float t)
    {
        static float Integral(float u)=>u*u*u*(1-.5f*u);
        if(t<=0)return 0;
        float entrada=Inicio*Integral(Math.Clamp(t/Inicio,0,1));
        float ativo=Math.Clamp(t-Inicio,0,Fim-Inicio);
        float volta=Duracao-Fim;
        float saida=volta*(.5f-Integral(Math.Clamp((Duracao-t)/volta,0,1)));
        return Reducao*(entrada+ativo+saida);
    }

    internal float Peso(float t)
    {
        float u=Math.Clamp(Math.Min(t/Inicio,(Duracao-t)/(Duracao-Fim)),0,1);
        // O punho começa a responder já no primeiro instante da preparação.
        return t<Inicio?u*(2-u):u*u*(3-2*u);
    }

    // Acelerar o fio no meio do golpe e desacelerar perto dos extremos.
    internal float Arco(float t)
    {
        float u=Math.Clamp((t-Inicio)/(Fim-Inicio),0,1);
        return u*u*(3-2*u);
    }
}

internal sealed class CorteEspada
{
    internal RitmoCorte Ritmo {get;private set;}=RitmoCorte.Leve;
    internal float Tempo {get;private set;}=RitmoCorte.Leve.Duracao;
    internal bool EmCurso=>Tempo<Ritmo.Duracao;
    private readonly System.Collections.Generic.HashSet<int> atingidos=new();
    internal bool Acertou=>atingidos.Count>0;

    internal Vector3 Contato {get;private set;}

    internal bool Iniciar(RitmoCorte ritmo)
    {
        if(EmCurso)return false;
        Ritmo=ritmo;
        Tempo=0;
        atingidos.Clear();
        return true;
    }
    internal void Cancelar()=>Tempo=Ritmo.Duracao;
    internal void Avancar(float dt)=>Tempo=Math.Min(Ritmo.Duracao,Tempo+dt);

    internal bool Registrar(int id,bool unico)
    {
        if(unico && Acertou)return false;
        return atingidos.Add(id);
    }

    // Um contato por alvo e golpe. Recortar o intervalo antes de varrer o fio em espaço de mundo.
    internal bool Atingir(float anterior,Lamina de,Lamina para,Vector3 peitoAntes,Vector3 peito,
        Vector3 alvo,Func<int,int,int,bool> solido,bool inseto=false,int id=-100,ItemInicial? arma=null,bool consultar=false,Cascardo? vitima=null)
    {
        float Inicio=Ritmo.Inicio,Fim=Ritmo.Fim;
        bool adaga=arma==ItemInicial.Adaga;
        if(adaga && Acertou)return false;
        var margem=arma switch {
            ItemInicial.Adaga=>new Vector3(.19f,.19f,.12f),
            ItemInicial.Machado=>new Vector3(.27f,.27f,.19f),
            _=>Vector3.Zero};
        if(atingidos.Contains(id) || anterior>=Fim || Tempo<Inicio || Tempo<=anterior)return false;
        float a=Math.Max(0,(Inicio-anterior)/(Tempo-anterior));
        float b=Math.Min(1,(Fim-anterior)/(Tempo-anterior));
        float viagem=Math.Max(Vector3.Distance(de.Base,para.Base),Vector3.Distance(de.Ponta,para.Ponta));
        int passos=Math.Max(1,(int)MathF.Ceiling(viagem*(b-a)/.025f));
        // Tronco e cabeça do boneco, com margem da meia largura do fio.
        for(int i=0;i<=passos;i++)
        {
            float t=a+(b-a)*i/passos;
            var fio=de.Ate(para,t);
            if(adaga && Vector3.DistanceSquared(fio.Base,fio.Ponta)>.00001f)
                fio=fio with {Ponta=fio.Ponta+Vector3.Normalize(fio.Ponta-fio.Base)*.24f};
            var origem=Vector3.Lerp(peitoAntes,peito,t);
            var baseReal=fio.Base;
            // Incluir a porção interna da cabeça pesada sem prolongar a ponta ou a trilha.
            if(fio.Pesada && arma==ItemInicial.Machado)
            {
                var radial=origem-fio.Base;
                float recuo=Math.Clamp(radial.Length()-.85f,0,.95f);
                if(recuo>0)fio=fio with {Base=fio.Base+Vector3.Normalize(radial)*recuo};
            }
            float entrada;
            if(inseto)
            {
                float r=vitima?.RaioCorpo??.61f;
                if(!Segmento(fio.Base,fio.Ponta,alvo+new Vector3(-r,-r,.18f)-margem,
                    alvo+new Vector3(r,r,vitima?.Topo??1.51f)+margem,out entrada))continue;
            }
            else if(!Segmento(fio.Base,fio.Ponta,alvo+new Vector3(-.45f,-.45f,.57f)-margem,
                alvo+new Vector3(.45f,.45f,1.63f)+margem,out entrada) &&
               !Segmento(fio.Base,fio.Ponta,alvo+new Vector3(-.30f,-.30f,1.51f)-margem,
                alvo+new Vector3(.30f,.30f,2.09f)+margem,out entrada))continue;
            var ponto=Vector3.Lerp(fio.Base,fio.Ponta,entrada);
            if(Bloqueado(origem,baseReal,solido) || Bloqueado(baseReal,ponto,solido) ||
               Bloqueado(origem,ponto,solido))continue;
            if(margem!=Vector3.Zero && Bloqueado(ponto,alvo+Vector3.UnitZ,solido))continue;
            Contato=ponto;
            return consultar || Registrar(id,adaga);
        }
        return false;
    }

    private static bool Bloqueado(Vector3 a,Vector3 b,Func<int,int,int,bool> solido)
    {
        var min=Vector3.Min(a,b);
        var max=Vector3.Max(a,b);
        for(int z=(int)MathF.Floor(min.Z);z<=max.Z;z++)
        for(int y=(int)MathF.Floor(min.Y);y<=max.Y;y++)
        for(int x=(int)MathF.Floor(min.X);x<=max.X;x++)
        {
            var p=new Vector3(x,y,z);
            if(solido(x,y,z) && Segmento(a,b,p,p+Vector3.One,out _))return true;
        }
        return false;
    }

    internal static bool Segmento(Vector3 a,Vector3 b,Vector3 min,Vector3 max,out float entrada)
    {
        entrada=0;
        float saida=1;
        for(int i=0;i<3;i++)
        {
            float d=b[i]-a[i];
            if(Math.Abs(d)<1e-6f)
            {
                if(a[i]<min[i] || a[i]>max[i])return false;
                continue;
            }
            float u=(min[i]-a[i])/d,v=(max[i]-a[i])/d;
            entrada=Math.Max(entrada,Math.Min(u,v));
            saida=Math.Min(saida,Math.Max(u,v));
            if(entrada>saida)return false;
        }
        return true;
    }
}
