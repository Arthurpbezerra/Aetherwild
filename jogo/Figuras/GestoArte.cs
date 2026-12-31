using Cubetuzas.Exploracao;
using Godot;

namespace Cubetuzas.Figuras;

// Transformações no espaço do peito do Modelo D. O eixo local Y acompanha o cabo.
internal readonly record struct GestoArte(Arte Tipo,float Peso,Transform3D Direita,Transform3D Esquerda,
    Basis Tronco,float Cabeca,float Altura,float Joelhos,float Corda)
{
    internal float Batida {get;init;}
    internal const float IntervaloDanca=.12f,IntervaloTormenta=.38f;
    private static float Curva(float a,float b,float x)=>Mathf.SmoothStep(a,b,x);
    private static Transform3D Mao(float x,float y,float z,float inclinacao=0,float giro=0,float lateral=0)=>
        new(new Basis(Vector3.Up,giro)*new Basis(Vector3.Right,inclinacao)*new Basis(Vector3.Back,lateral),new(x,y,z));

    internal static GestoArte Amostrar(Arte tipo,float preparo,float depois,float retorno,float mira,
        float escala,float voo=0)
    {
        float p=Mathf.Clamp(preparo,0,1);
        float t=Mathf.Max(0,depois);
        float peso=Curva(0,.58f,p)*(1-Curva(.36f,1,retorno));
        float soltar=Curva(.48f,1,p);
        float recuo=Mathf.Sin(Mathf.Pi*Mathf.Clamp(t/.19f,0,1));
        float bater=0,incl=0,torcao=0,cabeca=0,altura=0,joelhos=0,corda=-1;
        var d=Mao(-8,0,4,.45f);
        var e=Mao(8,0,4);
        switch(tipo)
        {
            case Arte.Giro:
                d=Mao(-6,2,3,1.52f,-1.3f).InterpolateWith(Mao(-8,2,4,1.52f,-1.53f),soltar);
                e=Mao(9,3,-1);torcao=.65f-1.1f*soltar;altura=-.6f;break;
            case Arte.Avanco:
                incl=.49f;cabeca=-.14f;altura=-1;
                d=Mao(-3,2,3+7*soltar,1.53f);e=Mao(8,1,-3,.65f);break;
            case Arte.Tormenta:
                float volta=t*Mathf.Tau/IntervaloTormenta;
                float abrir=Curva(0,.28f,t);
                d=Mao(-8,9,6,.16f,-.35f).InterpolateWith(
                    Mao(-7+2*Mathf.Sin(volta),4+2*Mathf.Cos(volta),7,1.05f,-.65f+.54f*Mathf.Sin(volta)),abrir);
                e=Mao(9,4+2*abrir,4);torcao=.28f*Mathf.Sin(volta);cabeca=-.22f*(1-abrir);break;
            case Arte.Sismo:
            case Arte.Salto:
                bool salto=tipo==Arte.Salto;
                bater=salto?Curva(.65f,1,voo):Curva(.72f,1,p);
                // O Avatar inverte X para o machado. O fio segue a tangente do arco vertical.
                float arcoMachado=Mathf.Lerp(-.52f,Mathf.Pi/2,bater);
                var cabo=new Vector3(0,Mathf.Cos(arcoMachado),Mathf.Sin(arcoMachado));
                var fio=new Vector3(0,-cabo.Z,cabo.Y);
                d=new(new Basis(fio,cabo,fio.Cross(cabo)),new Vector3(-7,9,4).Lerp(new(-1,1,9),bater));
                e=Mao(7,6,5).InterpolateWith(Mao(8,1,0),bater);
                incl=-.24f+.79f*bater;altura=-1.75f*bater;cabeca=.23f*bater;
                joelhos=salto?Mathf.Sin(Mathf.Pi*voo):0;
                break;
            case Arte.Furia:
                d=Mao(-10,4,2,.15f,-.3f,.55f).InterpolateWith(Mao(-9,10,3,-.25f,-.5f,.4f),soltar);
                e=Mao(11,4+4*soltar,1,-.55f);incl=-.21f;cabeca=-.42f;altura=.65f;break;
            case Arte.Rapido:
                d=Mao(-5,2,0,1.45f).InterpolateWith(Mao(-1,3,13,1.57f),soltar);
                e=Mao(8,0,-2,1.82f,1.5f);torcao=-.56f;incl=.32f;break;
            case Arte.Veu:
                d=Mao(-6,1,-2,2.1f,-1.7f);e=Mao(6,1,-2,2.1f,1.7f);
                altura=-2.15f;incl=.48f;cabeca=.24f;break;
            case Arte.Danca:
                float fase=Mathf.Pi*(depois/IntervaloDanca);
                float alternar=Mathf.Cos(fase),cortar=Mathf.Sin(fase);
                d=Mao(-4+4*cortar,2+2*cortar,6+5*alternar,1.5f,.68f*cortar);
                e=Mao(4-4*cortar,2-2*cortar,6-5*alternar,1.5f,-.68f*cortar);
                torcao=-.6f*alternar;incl=.28f;altura=-.85f;break;
            case Arte.Leque:
            case Arte.Perfurante:
            case Arte.Chuva:
                bool chuva=tipo==Arte.Chuva, forte=tipo==Arte.Perfurante;
                float angulo=chuva?1.12f:mira;
                float rolagem=tipo==Arte.Leque?1.32f:chuva?-.3f:.08f;
                var eixo=new Basis(Vector3.Right,-angulo-.13f*recuo)*new Basis(Vector3.Back,rolagem);
                var centro=new Vector3(chuva?-8:-1,chuva?3:4,chuva?5:0)+
                    eixo.Z*((forte?12:11)-(forte?2.5f:1)*recuo);
                d=new(eixo*new Basis(Vector3.Up,Mathf.Pi/2),centro);
                corda=BalanceamentoCombate.Arco.Soltura*p+t;
                e=new(eixo,centro+eixo*new Vector3(0,.65f,-(4+5.6f*p))*escala);
                torcao=forte?.48f:.2f;cabeca=-angulo*.45f;incl=chuva?-.24f:-.2f*recuo;break;
            case Arte.Fogo:
                d=Mao(-8,3,5,.15f).InterpolateWith(Mao(-5,3,7,1.15f-mira),soltar);
                e=Mao(5,2,5).InterpolateWith(Mao(2,4,11,-.65f),soltar);
                torcao=.35f*soltar;incl=.19f*soltar;break;
            case Arte.Teleporte:
                d=Mao(-5,2,4,.32f,0,-.27f);e=Mao(2,3,6,-.3f);
                incl=.56f;altura=-1.35f;cabeca=.15f;break;
            case Arte.Meteoro:
                d=Mao(-9,10,4,-.15f);e=Mao(9,11,5,-.7f).InterpolateWith(Mao(5,-1,9,.6f),soltar);
                cabeca=-.52f+.68f*soltar;incl=-.2f+.52f*soltar;break;
            case Arte.Escudo:
                d=Mao(-9,0,-2,1.6f,-1.8f);e=Mao(5,3,3).InterpolateWith(Mao(1,3,12),soltar);
                torcao=.57f*soltar;incl=.34f*soltar;altura=-.75f;break;
            case Arte.Cura:
                d=Mao(-9,-1,2,1.77f,-.86f);e=Mao(1,2,6,.13f);
                cabeca=.41f;incl=.14f;altura=-.82f;break;
            case Arte.Barreira:
                d=Mao(-8,0,3,1.45f,-1.05f);e=Mao(6,4,6).InterpolateWith(Mao(8,11,7,-.88f),soltar);
                cabeca=-.35f;incl=-.13f;break;
            default:throw new System.ArgumentOutOfRangeException(nameof(tipo));
        }
        return new(tipo,peso,d,e,new Basis(Vector3.Up,torcao)*new Basis(Vector3.Right,incl),
            cabeca,altura,joelhos,corda){Batida=bater};
    }
}
