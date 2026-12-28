using System;
using System.Numerics;

namespace Cubetuzas.Exploracao;

internal readonly record struct Lamina(Vector3 Base,Vector3 Ponta)
{
    internal Lamina Ate(Lamina outra,float t)=>new(Vector3.Lerp(Base,outra.Base,t),Vector3.Lerp(Ponta,outra.Ponta,t));
}

// Relógio em segundos. O laboratório pode amostrar qualquer instante sem reproduzir o histórico.
internal sealed class CorteEspada
{
    internal const float Inicio=.20f,Fim=.35f,Duracao=.65f;
    internal float Tempo {get;private set;}=Duracao;
    internal bool EmCurso=>Tempo<Duracao;
    internal bool Acertou {get;private set;}
    internal static string Fase(float t)=>t switch {
        <0 or >=Duracao=>"Repouso", <Inicio=>"Preparação", <Fim=>"Corte ativo", _=>"Recuperação"};
    internal static float Peso(float t)
    {
        float u=Math.Clamp(Math.Min(t/Inicio,(Duracao-t)/(Duracao-Fim)),0,1);
        return u*u*(3-2*u);
    }
    internal bool Iniciar()
    {
        if(EmCurso)return false;
        Tempo=0;
        Acertou=false;
        return true;
    }
    internal void Cancelar()=>Tempo=Duracao;
    internal void Avancar(float dt)=>Tempo=Math.Min(Duracao,Tempo+dt);

    // Um único boneco na E.1. Recortar o intervalo antes de varrer o fio em espaço de mundo.
    internal bool Atingir(float anterior,Lamina de,Lamina para,Vector3 peitoAntes,Vector3 peito,
        Vector3 alvo,Func<int,int,int,bool> solido)
    {
        if(Acertou || anterior>=Fim || Tempo<Inicio || Tempo<=anterior)return false;
        float a=Math.Max(0,(Inicio-anterior)/(Tempo-anterior));
        float b=Math.Min(1,(Fim-anterior)/(Tempo-anterior));
        float viagem=Math.Max(Vector3.Distance(de.Base,para.Base),Vector3.Distance(de.Ponta,para.Ponta));
        int passos=Math.Max(1,(int)MathF.Ceiling(viagem*(b-a)/.025f));
        // Tronco e cabeça do boneco, com margem da meia largura do fio.
        for(int i=0;i<=passos;i++)
        {
            float t=a+(b-a)*i/passos;
            var fio=de.Ate(para,t);
            if(!Segmento(fio.Base,fio.Ponta,alvo+new Vector3(-.45f,-.45f,.57f),
                alvo+new Vector3(.45f,.45f,1.63f),out float entrada) &&
               !Segmento(fio.Base,fio.Ponta,alvo+new Vector3(-.30f,-.30f,1.51f),
                alvo+new Vector3(.30f,.30f,2.09f),out entrada))continue;
            var ponto=Vector3.Lerp(fio.Base,fio.Ponta,entrada);
            var origem=Vector3.Lerp(peitoAntes,peito,t);
            if(Bloqueado(origem,fio.Base,solido) || Bloqueado(fio.Base,ponto,solido) ||
               Bloqueado(origem,ponto,solido))continue;
            Acertou=true;
            return true;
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

    private static bool Segmento(Vector3 a,Vector3 b,Vector3 min,Vector3 max,out float entrada)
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
