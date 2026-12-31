using Godot;
using Cubetuzas.Exploracao;

namespace Cubetuzas.Figuras;

// Uma só curva cobre a recuperação anterior e o preparo seguinte.
// Os extremos são as poses reais das duas janelas de contato.
internal readonly record struct TransicaoCombo(RitmoCorte De,RitmoCorte Para,bool MaoAnterior,
    bool MaoSeguinte,float Progresso,float Peso)
{
    internal static TransicaoCombo Amostrar(RitmoCorte de,RitmoCorte para,bool anterior,bool seguinte,
        float tempoDesdeFim,float peso=1)
    {
        float total=de.Duracao-de.Fim+para.Inicio;
        float u=Mathf.Clamp(tempoDesdeFim/total,0,1);
        return new(de,para,anterior,seguinte,Mathf.SmoothStep(0,1,u),peso);
    }

    private float Arco=>4*Progresso*(1-Progresso);

    internal Basis Tronco(bool dupla,bool adagas)
    {
        var a=GestoEspada.Tronco(De,De.Fim,dupla);
        var b=GestoEspada.Tronco(Para,Para.Inicio,dupla);
        if(adagas)
        {
            a=new Basis(Vector3.Up,MaoAnterior?-.32f:.32f)*a;
            b=new Basis(Vector3.Up,MaoSeguinte?-.32f:.32f)*b;
        }
        return new Basis(Vector3.Right,Arco*(dupla?.12f:.04f))*a.Slerp(b,Progresso);
    }

    internal Transform3D Cabo(bool dupla,bool machado,bool escudo)
    {
        var a=GestoEspada.Cabo(dupla,De,De.Fim,0,0,machado,escudo);
        var b=GestoEspada.Cabo(dupla,Para,Para.Inicio,0,0,machado,escudo);
        float u=Progresso;
        var meio=a.InterpolateWith(b,.5f);
        // Passar pela frente do peito quando a cabeça da arma troca de lado.
        if(a.Basis.Y.Dot(b.Basis.Y)<.3f)
        {
            var eixo=new Vector3(-.12f,Para.Tipo==Golpe.Vertical?.85f:.24f,1).Normalized();
            var fio=eixo.Cross(Vector3.Up).Normalized();
            meio.Basis=new Basis(fio,eixo,fio.Cross(eixo));
        }
        float lado=a.Origin.X<0?-1:1;
        var curva=(machado,dupla,escudo) switch {
            (true,true,_)=>new Vector3(lado*2.1f,1.8f,3.1f),
            (true,false,_)=>new Vector3(lado*3.2f,1.3f,1.8f),
            (false,true,_)=>new Vector3(lado*1.7f,2.3f,2.8f),
            (_,_,true)=>new Vector3(-1.3f,.4f,1.4f),
            _=>new Vector3(lado*.95f,.9f,Para.Tipo==Golpe.Estocada?-.7f:1.7f)
        };
        var baseCabo=a.Basis.Slerp(meio.Basis,u).Slerp(meio.Basis.Slerp(b.Basis,u),u);
        // Prolongar a saída antes de inverter a direção em cortes alternados.
        var pos=a.Origin.Lerp(b.Origin,u)+curva*Arco;
        return new(baseCabo,pos);
    }

    internal Transform3D Adaga(bool esquerda,Transform3D repouso)
    {
        bool saindo=esquerda==MaoAnterior;
        var a=saindo?GestoEspada.Estocar(De,De.Fim,esquerda):repouso;
        var b=esquerda==MaoSeguinte?GestoEspada.Estocar(Para,Para.Inicio,esquerda):repouso;
        float u=saindo?Mathf.SmoothStep(0,.87f,Progresso):Mathf.SmoothStep(.08f,1,Progresso);
        var pose=a.InterpolateWith(b,u);
        pose.Origin+=new Vector3(esquerda?.8f:-.8f,saindo?-.45f:.55f,0)*Arco;
        return pose;
    }
}
