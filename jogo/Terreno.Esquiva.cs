using System;
using Cubetuzas.Exploracao;
using Godot;
using D=System.Numerics.Vector2;

public partial class Terreno
{
    private readonly Esquiva esquiva=new();
    private bool testarDash,testarProtecao;

    private D DirecaoTeclas()
    {
        static int Tecla(Key k)=>Input.IsPhysicalKeyPressed(k)?1:0;
        var frente=new D(-MathF.Sin(yaw),MathF.Cos(yaw));
        return frente*(Tecla(Key.W)-Tecla(Key.S))+new D(frente.Y,-frente.X)*(Tecla(Key.D)-Tecla(Key.A));
    }

    private void Esquivar()
    {
        if(viagem!=null || hostil==null || !Jogador.NoChao || Jogador.Imersao>0 || Jogador.Nadando || Personagem.Natacao.Peso>0)return;
        var d=DirecaoTeclas();
        float velocidade=d==D.Zero?0:Velocidade;
        if(d==D.Zero)d=new(-MathF.Sin(yaw),MathF.Cos(yaw));
        var resultado=recursos.Tentar(Recursos.CustoEsquiva,0,()=>esquiva.Iniciar(d,testarDash,testarProtecao,corte,velocidade));
        if(resultado==Falta.Stamina)AvisoPartida($"Esquiva requer {Recursos.CustoEsquiva} de stamina");
        if(resultado!=Falta.Nenhuma)return;
        if(DentroRuina)esquivasRuina++;
        // A física verifica o botão a cada quadro, inclusive durante a recuperação.
        PararCorte(preservarRepeticao:true);
        ataqueNaSaida=segurandoAtaque;
        salto=false;
        resumoCorte="";
    }

    private string EstadoDefesa()
    {
        string fase=esquiva.Ativa?esquiva.Passo.Fase(esquiva.Tempo):
            esquiva.Tempo<Esquiva.Intervalo?"Recarga":recursos.Estado.Stamina<Recursos.CustoEsquiva?"Sem stamina":"Pronto";
        if(!AtalhosDeTeste)return $"Q  Rolamento  ·  {fase}";
        return $"Q  {(testarDash?"Dash":"Rolamento")}  ·  {fase}  ·  7  Trocar  ·  8  Proteção {(testarProtecao?"sim":"não")}";
    }
}
