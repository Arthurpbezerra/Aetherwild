using Godot;
using Cubetuzas.Exploracao;

namespace Cubetuzas.Figuras;

// Coordenadas do avatar em voxels de figura: +Z à frente, +Y acima.
// A malha tem largura em X e comprimento em Y. O fio segue a tangente do arco.
internal static class GestoEspada
{
    internal static Transform3D Cabo(bool dupla,RitmoCorte ritmo,float t,float folego,float passo,bool machado=false,bool escudo=false)
    {
        float peso=ritmo.Peso(t);
        var origem=dupla?new Vector3(-2.9f,1.55f,8.5f):new Vector3(-8.2f,-.55f,4.4f);
        origem.Y+=.11f*folego+.18f*passo;
        origem.Z+=(dupla?.25f:.95f)*passo;
        var guarda=new Basis(Vector3.Up,dupla?-.78f:-.53f)*
            new Basis(Vector3.Right,Mathf.Pi/2-(dupla?.54f:.18f)-.04f*passo)*
            new Basis(Vector3.Up,-.55f);
        if(peso==0)return new(guarda,origem);

        float u=ritmo.Arco(t);
        var tipo=ritmo.Tipo;
        Vector3 punho;
        Basis eixos;
        if(tipo==Golpe.Estocada)
        {
            // O cabo recua para armar e depois avança no mesmo eixo da ponta.
            punho=new Vector3(-.65f,2.95f,(dupla?7.7f:5.6f)+u*(dupla?4.3f:5.5f));
            eixos=new Basis(Vector3.Right,Mathf.Pi/2);
        }
        else
        {
            bool inverso=tipo==Golpe.HorizontalEsquerdo;
            var plano=tipo switch {
                Golpe.Descendente=>new Vector3(.81f,-.59f,0).Normalized(),
                Golpe.DiagonalInversa=>new Vector3(-.81f,-.59f,0).Normalized(),
                Golpe.Ascendente=>new Vector3(.81f,.59f,0).Normalized(),
                Golpe.Vertical=>Vector3.Down,
                _=>Vector3.Right
            };
            // Limitar o extremo inferior das diagonais para não enterrar a ponta.
            float amplitude=escudo?1.05f:machado?(dupla?1.52f:1.23f):dupla?1.48f:1.30f;
            float baixo=dupla?.60f:.66f;
            (float inicio,float fim)=tipo switch {
                Golpe.Vertical=>(dupla?-1.32f:-1.15f,.32f),
                Golpe.Descendente or Golpe.DiagonalInversa=>(-amplitude,baixo),
                Golpe.Ascendente=>(-baixo,amplitude),
                _=>(-amplitude,amplitude)
            };
            float angulo=Mathf.Lerp(inicio,fim,inverso?1-u:u);
            float seno=Mathf.Sin(angulo),cos=Mathf.Cos(angulo);
            var eixo=Vector3.Back*cos+plano*seno;
            var fio=plano*cos-Vector3.Back*seno;
            eixos=new Basis(fio,eixo,fio.Cross(eixo));
            // Punhos e lâmina descrevem círculos concêntricos no mesmo plano.
            float raio=machado?(dupla?5.8f:6.2f):dupla?5.2f:6.6f;
            punho=new Vector3(dupla?-.45f:-1.25f,3.2f,dupla?4.6f:2.2f)+raio*eixo;
            // Abrir o arco pelos lados e elevar a preparação sem aumentar o alcance frontal.
            float abrir=escudo?.25f:dupla?1.65f:.65f;
            punho.X+=abrir*eixo.X;
            if(eixo.Y>0)
            {
                punho.Y+=abrir*eixo.Y;
                punho.Z+=(dupla?3.5f:4.5f)*eixo.Y*eixo.Y;
            }
        }
        return new(guarda.Slerp(eixos,peso),origem.Lerp(punho,peso));
    }

    // Avanço quase retilíneo. O punho ativo parte do próprio lado, sem cruzar o peito.
    internal static Transform3D Estocar(RitmoCorte ritmo,float t,bool esquerda)
    {
        float u=ritmo.Arco(t);
        float lado=esquerda?1:-1;
        bool alta=ritmo.Tipo==Golpe.PontaAlta, longa=ritmo.Tipo==Golpe.PontaLonga;
        var origem=new Vector3(lado*6.4f,alta?-.55f:1.65f,3.5f);
        var fim=new Vector3(lado*2.8f,alta?3.9f:esquerda?2.35f:1.65f,longa?13.6f:11.8f);
        var eixo=(fim-origem).Normalized();
        var fio=eixo.Cross(Vector3.Up).Normalized();
        return new(new Basis(fio,eixo,fio.Cross(eixo)),origem.Lerp(fim,u));
    }

    internal static Basis Tronco(RitmoCorte ritmo,float t,bool dupla)
    {
        float u=ritmo.Arco(t);
        float peso=ritmo.Peso(t)*ritmo.Corpo;
        float giro=Mathf.Lerp(dupla?-.57f:-.42f,dupla?.60f:.46f,u);
        if(ritmo.Tipo is Golpe.HorizontalDireito or Golpe.HorizontalEsquerdo or Golpe.Descendente or Golpe.DiagonalInversa or Golpe.Ascendente)
            giro*=dupla?1.32f:1.10f;
        float inclinacao=ritmo.Tipo switch {
            Golpe.Vertical=>dupla?Mathf.Lerp(-.25f,.42f,u):Mathf.Lerp(-.17f,.32f,u),
            Golpe.Descendente or Golpe.DiagonalInversa=>Mathf.Lerp(-.09f,.23f,u),
            Golpe.Ascendente=>Mathf.Lerp(.22f,-.08f,u),
            Golpe.Estocada=>Mathf.Lerp(-.06f,.30f,u),
            Golpe.PontaAlta=>Mathf.Lerp(.18f,-.05f,u),
            Golpe.PontaLonga=>Mathf.Lerp(-.09f,.41f,u),
            _=>dupla?.13f:.075f
        };
        giro*=ritmo.Tipo switch {Golpe.HorizontalEsquerdo or Golpe.DiagonalInversa=>-1,Golpe.Vertical=>.18f,Golpe.Estocada=>.6f,_=>1};
        return new Basis(Vector3.Up,giro*peso)*new Basis(Vector3.Right,inclinacao*peso);
    }
}
