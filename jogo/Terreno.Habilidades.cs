using System;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using Godot;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private static readonly StringName[] comandos=["habilidade_1","habilidade_2","habilidade_especial"];
    private readonly Habilidades habilidades=new();
    private readonly Label informeMagia=new(){HorizontalAlignment=HorizontalAlignment.Center,
        MouseFilter=Control.MouseFilterEnum.Ignore};
    private float tempoInforme;
    private int segundosHud=-1;
    private bool fogoHud;

    // Sem classe, o empréstimo só autoriza a prova contra o boneco.
    private Classe? ClasseAtiva=>ClasseInicial??(emprestada && Personagem.Arma==ItemInicial.Cajado
        && V.DistanceSquared(Jogador.Posicao,alvoTreino)<32*32?Classe.Mago:null);

    private void InformarMagia(string texto)
    {
        informeMagia.Text=texto;
        tempoInforme=1.6f;
        barras.QueueRedraw();
    }

    private bool ComandarHabilidade(InputEvent e)
    {
        if(e is not (InputEventKey or InputEventMouseButton) || !e.IsPressed() || e.IsEcho())return false;
        if(e is InputEventKey {Keycode:Key.Key1 or Key.Key2 or Key.Key3,AltPressed:true})return false;
        for(int i=0;i<comandos.Length;i++)
        {
            if(!e.IsActionPressed(comandos[i],false))continue;
            if(Habilidade.Buscar(ClasseAtiva,i) is not {} h)
                InformarMagia("Sem habilidade neste espaço");
            else
            {
                string erro=ConferirMagia(h,false,out _,out _);
                if(erro!="")InformarMagia(erro);
                else if(habilidades.Preparar(h))
                {
                    disparo.Comecar(true);
                    InformarMagia($"{h.Nome}   ·   Grau {h.Grau(progressao.Nivel)}");
                }
            }
            return true;
        }
        return false;
    }

    private string ConferirMagia(Habilidade h,bool soltura,out V inicio,out V direcao)
    {
        inicio=direcao=default;
        bool livre=boneco!=null && vidaJogador.Vivo && PodeExaminar && !esquiva.Ativa &&
            !Jogador.Nadando && Personagem.Natacao.Peso==0 && !corte.EmCurso &&
            Personagem.Tiro!=null && (soltura || !disparo.Ativo);
        var classe=ClasseAtiva;
        string Validar(float d,bool linha)=>habilidades.Validar(h,classe,progressao.Nivel,Personagem.Arma,
            livre,recursos,d,linha);
        string erro=Validar(0,true);
        if(erro!="")return erro;
        var olho=Simular(camera.Position);
        var raio=Simular(camera.ProjectRayNormal(CentroMira()));
        var contato=Projetil.Rastrear(Mundo,olho,olho+raio*64,alvoTreino,inimigos,out var alvo,out var inimigo);
        if(contato==ContatoTiro.Parede)return "Mira bloqueada";
        if(contato==ContatoTiro.Livre)return Validar(float.PositiveInfinity,false);
        if(contato==ContatoTiro.Boneco && !vidaTreino.Vivo)return "Aguarde o retorno do boneco";
        if(ClasseInicial==null && contato!=ContatoTiro.Boneco)return "Treino apenas no boneco";
        var peito=Jogador.Posicao+V.UnitZ*1.2f;
        inicio=soltura?Simular(Personagem.Tiro!.Origem):peito;
        if(Projetil.Rastrear(Mundo,peito,inicio,alvoTreino,inimigos,out _,out _)!=ContatoTiro.Livre)
            return "Cajado bloqueado";
        var delta=alvo-inicio;
        if(delta.LengthSquared()<.0001f)return "Alvo próximo demais";
        direcao=V.Normalize(delta);
        var linha=Projetil.Rastrear(Mundo,inicio,alvo+direcao*.02f,alvoTreino,inimigos,out _,out var atingido);
        return Validar(Math.Max(delta.Length(),V.Distance(peito,alvo)),linha==contato && atingido==inimigo);
    }

    private void SoltarMagia(Habilidade h,PerfilDisparo perfil)
    {
        string erro=ConferirMagia(h,true,out var inicio,out var direcao);
        if(erro!="")
        {
            habilidades.Interromper();
            InformarMagia(erro);
            return;
        }
        float baseMagica=perfil.Base*atributos.Magico*h.Graus[h.Grau(progressao.Nivel)-1].Potencia;
        if(habilidades.Executar(recursos,()=>{
            EmitirTiro(inicio,direcao,perfil with {Base=baseMagica,Alcance=h.Alcance},false,true);
            return true;
        }))
        {
            SomDe(Som.Magia);
            InformarMagia($"{h.Nome}   ·   -{h.Mana} mana");
        }
    }
}
