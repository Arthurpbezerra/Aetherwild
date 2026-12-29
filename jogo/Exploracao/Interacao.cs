using System;
using System.Numerics;
using Cubetuzas.Voxels;

namespace Cubetuzas.Exploracao;

internal readonly record struct Alvo(int X,int Y,int Z,byte Material,Vector3 Ponto);

internal static class Interacao
{
    internal const float Alcance=4;

    internal static Alvo? Selecionar(Secoes mundo,Vector3 peito,Vector3 camera,Vector3 direcao)
    {
        if(direcao.LengthSquared()<1e-8f) return null;
        var alvo=Primeiro(mundo,camera,Vector3.Normalize(direcao),Vector3.Distance(camera,peito)+Alcance);
        if(alvo is not {} a) return null;
        var delta=a.Ponto-peito;
        float distancia=delta.Length();
        if(distancia>Alcance || distancia<.001f) return null;
        // A câmera pode ver por cima da parede. Confirmar a mesma célula a partir do corpo.
        var visto=Primeiro(mundo,peito,delta/distancia,distancia+.001f);
        return visto is {} b && b.X==a.X && b.Y==a.Y && b.Z==a.Z ? a : null;
    }

    internal static bool CaminhoLivre(Secoes mundo,Vector3 a,Vector3 b)
    {
        var delta=b-a;
        float d=delta.Length();
        return d<.001f || Primeiro(mundo,a,delta/d,d,true)==null;
    }

    // Percorrer as faces da grade em ordem de distância, sem saltar voxels finos.
    internal static Alvo? Primeiro(Secoes mundo,Vector3 p,Vector3 d,float limite,bool ignorarTufos=false,bool pararNaBorda=false)
    {
        int x=(int)MathF.Floor(p.X),y=(int)MathF.Floor(p.Y),z=(int)MathF.Floor(p.Z);
        static float Passo(float v)=>v==0?float.PositiveInfinity:1/MathF.Abs(v);
        static float Face(int i,float p,float v)=>v==0?float.PositiveInfinity:(i+(v>0?1:0)-p)/v;
        float dx=Passo(d.X),dy=Passo(d.Y),dz=Passo(d.Z);
        float tx=Face(x,p.X,d.X),ty=Face(y,p.Y,d.Y),tz=Face(z,p.Z,d.Z);
        for(float t=0;t<=limite;)
        {
            if(!mundo.Residente(x,y)) return pararNaBorda?new Alvo(x,y,z,0,p+t*d):null;
            byte id=mundo.Ler(x,y,z);
            if(ignorarTufos?Liquido.Bloqueia(id):Liquido.Solido(id)) return new(x,y,z,id,p+t*d);
            t=Math.Min(tx,Math.Min(ty,tz));
            if(tx==t) {x+=Math.Sign(d.X); tx+=dx;}
            if(ty==t) {y+=Math.Sign(d.Y); ty+=dy;}
            if(tz==t) {z+=Math.Sign(d.Z); tz+=dz;}
        }
        return null;
    }
}
