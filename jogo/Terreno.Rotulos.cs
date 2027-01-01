using Godot;
using Cubetuzas.Exploracao;
using System.Collections.Generic;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private readonly Control rotulos=new(){MouseFilter=Control.MouseFilterEnum.Ignore};
    private readonly List<Rect2> ocupados=new();
    private readonly List<Cascardo> proximos=new();

    private void DesenharRotulos()
    {
        if(!PodeExaminar || atalhos)return;
        var tela=GetViewport().GetVisibleRect();
        var olho=Simular(camera.GlobalPosition);
        ocupados.Clear();
        ocupados.Add(new Rect2(barras.Position,barras.Size*barras.Scale));
        if(arcoFolego.Visible)ocupados.Add(new Rect2(arcoFolego.Position,arcoFolego.Size*arcoFolego.Scale));
        if(missao.Visible)ocupados.Add(missao.GetRect());
        if(faixa.Visible)ocupados.Add(faixa.GetRect());
        if(painelVida is {Visible:true})ocupados.Add(painelVida.GetRect());
        foreach(var v in valores)if(v.No is {Visible:true})ocupados.Add(v.No.GetRect());
        proximos.Clear();
        foreach(var h in inimigos)
            if(!h.Chefe && h.Vida.Vivo && V.DistanceSquared(h.Posicao,Jogador.Posicao)<=40*40)
                proximos.Add(h);
        proximos.Sort((a,b)=>V.DistanceSquared(a.Posicao,Jogador.Posicao)
            .CompareTo(V.DistanceSquared(b.Posicao,Jogador.Posicao)));
        foreach(var h in proximos)
            Exibir(h.Id<0?h.Nome:$"{h.Nome}  ·  Nv. {h.Nivel}",h.Posicao,h.Elite?2.02f:1.64f,h.Vida.Fracao);
        if(nara?.Raiz.Visible==true)
            Exibir(nara.Nome,Casa,2.3f*nara.Raiz.Scale.Y,marcador:!falouComNara && animal?.Amigo!=true);
        if(animal!=null && figuraAnimal?.Raiz.Visible==true)
            Exibir(animal.Nome,animal.Posicao,1.5f*Escalas.PorteBrumelo,marcador:!animal.Amigo);

        void Exibir(string nome,V pes,float altura,float? vida=null,bool marcador=false)
        {
            float distancia=V.Distance(pes,Jogador.Posicao);
            float alcance=vida.HasValue?40:22;
            if(distancia>=alcance || !Mundo.Residente((int)pes.X,(int)pes.Y))return;
            var corpo=pes+V.UnitZ*(altura*.65f);
            var centro=MalhaGodot.World(corpo);
            if(!camera.IsPositionInFrustum(centro) || !Interacao.CaminhoLivre(Mundo,olho,corpo))return;
            var topo=MalhaGodot.World(pes+V.UnitZ*altura);
            if(camera.IsPositionBehind(topo))return;
            var ancora=camera.UnprojectPosition(topo).Round();
            float alto=vida.HasValue?34:24;
            float largura=Mathf.Max(112,cedro.GetStringSize(nome,fontSize:24).X+32);
            var area=new Rect2(ancora-new Vector2(largura/2,alto+5),new Vector2(largura,alto));
            // Empilhar somente vizinhos próximos da cabeça. Não ligar o nome ao alvo errado.
            for(int i=0;i<ocupados.Count;i++)
            {
                if(!area.Grow(2).Intersects(ocupados[i]))continue;
                area.Position=new Vector2(area.Position.X,ocupados[i].Position.Y-alto-4);
                if(ancora.Y-area.End.Y>86)return;
                i=-1;
            }
            if(!tela.Encloses(area))return;
            ocupados.Add(area);
            float a=Mathf.Clamp((alcance-distancia)/5f,0,1);
            var pos=area.Position+new Vector2(0,18);
            var escuro=new Color(.04f,.05f,.065f,a);
            rotulos.DrawStringOutline(cedro,pos,nome,HorizontalAlignment.Center,largura,24,4,escuro);
            rotulos.DrawString(cedro,pos,nome,HorizontalAlignment.Center,largura,24,new Color(1,1,1,a));
            if(marcador)
            {
                var p=area.Position+new Vector2(6,11);
                rotulos.DrawRect(new Rect2(p-new Vector2(5,2),new Vector2(10,4)),escuro);
                rotulos.DrawRect(new Rect2(p-new Vector2(2,5),new Vector2(4,10)),escuro);
                rotulos.DrawCircle(p,3,new Color(1,.8f,.26f,a));
            }
            if(vida is not {} fracao)return;
            var baseBarra=area.Position+new Vector2(largura/2-49,23);
            rotulos.DrawRect(new Rect2(baseBarra,new Vector2(98,11)),escuro);
            var inicio=baseBarra+new Vector2(2,2);
            rotulos.DrawRect(new Rect2(inicio,new Vector2(94,7)),new Color(.23f,.27f,.24f,a));
            int preenchimento=Mathf.Clamp(Mathf.RoundToInt(94*fracao),1,94);
            rotulos.DrawRect(new Rect2(inicio,new Vector2(preenchimento,7)),new Color(.17f,.76f,.34f,a));
            rotulos.DrawRect(new Rect2(inicio,new Vector2(preenchimento,2)),new Color(.61f,.96f,.42f,a));
        }
    }
}
