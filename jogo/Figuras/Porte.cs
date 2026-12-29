using Godot;

namespace Cubetuzas.Figuras;

// Uma instância por item. Todas as poses são absolutas para permitir retroceder no laboratório.
internal sealed class Porte(ItemInicial tipo,Marker3D mao,Node3D suporte,bool esquerda)
{
    internal ItemInicial Tipo=>tipo;
    internal Node3D Suporte=>suporte;
    private readonly Transform3D pegada=mao.Transform;

    private float ultimoPeso;
    internal void Liberar(Avatar a,float agua,Transform3D original)
    {
        if(ultimoPeso==agua) return;
        ultimoPeso=agua;
        var livre=new Transform3D(original.Basis.Orthonormalized(),Vector3.Zero);
        a.PosarPunho(esquerda,agua==1?null:agua==0?pegada:pegada.InterpolateWith(livre,Passada.Suave(agua)));
    }

    internal void Animar(ref Basis giro,ref Vector3 trajeto,float respirar,float andar,float correr,float passo,float agua,VariantePassada variante)
    {
        // Amortecer o arco do braço sem apagar o gesto de impulsão e pouso da passada.
        float peso=tipo switch {
            ItemInicial.Adaga=>.76f, ItemInicial.Espada=>.58f, ItemInicial.Arco=>.48f,
            ItemInicial.Machado=>.43f, _=>.35f
        };
        float movimento=andar+correr;
        var alvo=trajeto;
        alvo.Z=(alvo.Z+2.05f*andar+1.48f*correr)*peso;
        alvo.Y=alvo.Y*.55f+.22f*andar+.55f*correr;
        alvo.X+=(esquerda?1:-1)*(.32f*andar+.65f*correr);
        // D mantém a postura de caminhada da referência A.
        float guarda=andar;
        // Ensaio B/C: abrir a guarda no ponto em que o punho se aproxima da manga.
        if(tipo==ItemInicial.Escudo && variante!=VariantePassada.Atual)
        {
            float abertura=(.5f-.5f*passo);
            alvo.Y-=abertura*(1.05f*guarda+2.15f*correr);
        }
        if(tipo==ItemInicial.Espada && variante!=VariantePassada.Atual)
            alvo.Y-=(.65f-.35f*passo)*(.65f*guarda+1.3f*correr);
        // A inclinação de 25° aproxima a manga da guarda. Compensar
        // conforme a empunhadura, sem deslocar o cabo em relação à mão.
        if(variante==VariantePassada.Agil)
        {
            float baixar=tipo switch {
                ItemInicial.Adaga=>1.65f,
                ItemInicial.Arco=>1.4f,
                ItemInicial.Cajado=>1.8f,
                ItemInicial.Escudo or ItemInicial.Espada=>.95f,
                _=>1.35f
            };
            alvo+=new Vector3(esquerda?.45f:-.45f,-baixar,-.3f)*correr;
        }
        // Elevar a ponta ao acelerar. O cajado e o escudo ficam mais verticais.
        float levantar=tipo is ItemInicial.Adaga or ItemInicial.Machado or ItemInicial.Espada
            ? .13f*andar+.31f*correr : 0;
        float angulo=.025f*respirar-.075f*alvo.Z-.045f*movimento*passo-levantar;
        giro=new Basis(Vector3.Right,angulo).Slerp(giro,agua);
        trajeto=alvo.Lerp(trajeto,agua);
    }

    private Transform3D Guardado(Avatar avatar)
    {
        // O marcador Costas fica na superfície da mochila. Separar os pares por lado e profundidade.
        (float graus,Vector3 centro)=tipo switch {
            ItemInicial.Espada when avatar.EspadaAtiva is {} espada=>
                (-43,new Vector3(-4.6f,-4,-(espada.Dupla?2.8f:2.1f))),
            ItemInicial.Escudo=>(0,new Vector3(1.2f,-1,-1.2f)),
            ItemInicial.Adaga=>(esquerda?-25:25,new Vector3(esquerda?1.5f:-1.5f,-2.5f,-1.45f)),
            ItemInicial.Arco=>(-73,new Vector3(0,.6f,-1.6f)),
            ItemInicial.Cajado=>(-68,new Vector3(-2.8f,-2.2f,-1.6f)),
            ItemInicial.Machado=>(-78,new Vector3(-3.5f,-1.5f,-1.8f)),
            _=>(-68,new Vector3(-4,-2.7f,-1.4f))
        };
        return new(new Basis(Vector3.Back,Mathf.DegToRad(graus))*new Basis(Vector3.Up,Mathf.Pi),centro);
    }

    internal void Recolher(Avatar a,Osso osso,float agua)
    {
        float t=Passada.Suave(agua);
        var costas=a.Costas;
        var pai=t>=.5f?costas:mao;
        if(suporte.GetParent()!=pai) suporte.Reparent(pai,false);
        if(t==0) { suporte.Transform=Transform3D.Identity; return; }
        var fim=Guardado(a);
        fim.Basis=fim.Basis.Scaled(Vector3.One*a.CompensacaoPunho);
        if(t==1) { suporte.Transform=fim; return; }

        // Interpolar no referencial comum do corpo, passando por fora do ombro.
        var origem=a[osso].Transform*mao.Transform;
        var destino=a[Osso.Peito].Transform*costas.Transform;
        var pose=origem.InterpolateWith(destino*fim,t);
        pose.Origin+=new Vector3(esquerda?6:-6,2,-3)*Mathf.Sin(Mathf.Pi*t);
        suporte.Transform=(pai==mao?origem:destino).AffineInverse()*pose;
    }
}
