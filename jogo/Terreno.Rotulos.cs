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
        if(visitanteLua!=null && figuraLua?.Raiz.Visible==true)
            Exibir("Luneco",visitanteLua.Posicao,1.65f*Escalas.PorteBrumelo,marcador:true);
        if(animal!=null && figuraAnimal?.Raiz.Visible==true)
            Exibir(animal.Nome,animal.Posicao,1.5f*Escalas.PorteBrumelo,marcador:!animal.Amigo);

        if(!DentroRuina)DesenharNomes(tela,olho);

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

    private readonly record struct PlacaNpc(string Nome,Vector2 Ancora,float Distancia,
        bool Missao,bool Foco,float Mira);
    private readonly List<PlacaNpc> placas=new();
    private readonly Dictionary<string,float> opacidadeNpc=new();
    private readonly Dictionary<(string,int),(string Primeiro,string Restante,int Avanco,int Largura)> medidasNpc=new();
    private readonly StyleBoxFlat fundoNpc=new(){AntiAliasing=false,CornerRadiusTopLeft=3,
        CornerRadiusTopRight=3,CornerRadiusBottomLeft=3,CornerRadiusBottomRight=3};

    internal static int FonteNpc(float d)=>d<5?24:d<10?20:d<16?18:16;

    // Reservar também a ponta da seta. No máximo uma fileira acima da posição original.
    internal static Rect2? EncaixarNome(Vector2 ancora,Vector2 tamanho,Rect2 tela,List<Rect2> reservas)
    {
        var area=new Rect2((ancora-new Vector2(tamanho.X/2,tamanho.Y+4)).Round(),tamanho);
        float limite=area.Position.Y-44;
        for(int i=0;i<reservas.Count;i++)
        {
            if(!area.Grow(5).Intersects(reservas[i]))continue;
            area.Position=new(area.Position.X,Mathf.Floor(reservas[i].Position.Y-tamanho.Y-5));
            if(area.Position.Y<limite)return null;
            i=-1;
        }
        return tela.Encloses(area)?area:null;
    }

    private void DesenharNomes(Rect2 tela,V olho)
    {
        placas.Clear();
        bool focoNara=PodeConversar();
        var foco=focoNara?null:FocoMorador();
        var miraTela=CentroMira();
        void Incluir(string nome,V pes,float altura,bool missao,bool selecionado)
        {
            float d=V.Distance(pes,Jogador.Posicao);
            if(d>=22 || !Mundo.Residente((int)pes.X,(int)pes.Y))return;
            var corpo=pes+V.UnitZ*(altura*.65f);
            var centro=MalhaGodot.World(corpo);
            var topo=MalhaGodot.World(pes+V.UnitZ*altura);
            if(!camera.IsPositionInFrustum(centro) || camera.IsPositionBehind(topo) ||
                !Interacao.CaminhoLivre(Mundo,olho,corpo))return;
            var ancora=camera.UnprojectPosition(topo).Round();
            float erro=camera.UnprojectPosition(centro).DistanceTo(miraTela);
            placas.Add(new(nome,ancora,d,missao,selecionado,erro));
        }
        foreach(var (h,avatar) in vizinhosVisiveis)
            Incluir(h.Ficha.Nome,h.Posicao,2.3f*avatar.Raiz.Scale.Y,false,h==foco);
        if(nara?.Raiz.Visible==true)
            Incluir(nara.Nome,Casa,2.3f*nara.Raiz.Scale.Y,!falouComNara && animal?.Amigo!=true,focoNara);

        placas.Sort(static (a,b)=>{
            int ordem=b.Foco.CompareTo(a.Foco);
            if(ordem==0)ordem=Mathf.Min(a.Mira,28).CompareTo(Mathf.Min(b.Mira,28));
            if(ordem==0)ordem=b.Missao.CompareTo(a.Missao);
            if(ordem==0)ordem=a.Distancia.CompareTo(b.Distancia);
            return ordem!=0?ordem:string.CompareOrdinal(a.Nome,b.Nome);
        });
        foreach(var placa in placas)
        {
            int fonte=FonteNpc(placa.Distancia);
            var chave=(placa.Nome,fonte);
            if(!medidasNpc.TryGetValue(chave,out var texto))
            {
                int corte=placa.Nome.IndexOf(' ');
                string primeiro=corte<0?placa.Nome:placa.Nome[..corte];
                string resto=corte<0 || fonte<20?"":placa.Nome[corte..];
                int Medir(string parte)=>Mathf.CeilToInt(cedro.GetStringSize(parte,fontSize:fonte).X);
                int avanco=Medir(primeiro);
                texto=(primeiro,resto,avanco,avanco+(resto.Length>0?Medir(resto):0));
                medidasNpc[chave]=texto;
            }
            int margem=placa.Missao?14:0;
            int altura=Mathf.CeilToInt(cedro.GetHeight(fonte))+8;
            var tamanho=new Vector2(texto.Largura+16+margem,altura+5);
            if(EncaixarNome(placa.Ancora,tamanho,tela,ocupados) is not {} area)
            {
                opacidadeNpc[placa.Nome]=0;
                continue;
            }
            ocupados.Add(area);
            float entrada=Mathf.MoveToward(opacidadeNpc.GetValueOrDefault(placa.Nome),1,
                (float)GetProcessDeltaTime()*7);
            opacidadeNpc[placa.Nome]=entrada;
            float alfa=entrada*(1-Mathf.SmoothStep(16,22,placa.Distancia));
            var fundo=new Color(12/255f,16/255f,20/255f,.62f*alfa);
            fundoNpc.BgColor=fundo;
            rotulos.DrawStyleBox(fundoNpc,new Rect2(area.Position,new Vector2(area.Size.X,altura)));
            var ponta=new Vector2(placa.Ancora.X,area.End.Y);
            rotulos.DrawColoredPolygon([ponta,ponta+new Vector2(-5,-5),ponta+new Vector2(5,-5)],
                new Color(1,.92f,.73f,.92f*alfa));
            if(placa.Missao)
                rotulos.DrawCircle((area.Position+new Vector2(11,altura/2)).Round(),4,new Color(1,.8f,.26f,alfa));
            var baseTexto=area.Position+new Vector2(8+margem,4+Mathf.Ceil(cedro.GetAscent(fonte)));
            void Trecho(string parte,Vector2 pos,Color cor)
            {
                rotulos.DrawStringOutline(cedro,pos,parte,fontSize:fonte,size:2,modulate:new Color(0,0,0,alfa));
                rotulos.DrawString(cedro,pos,parte,fontSize:fonte,modulate:cor);
            }
            Trecho(texto.Primeiro,baseTexto,new Color(1,1,1,alfa));
            if(texto.Restante.Length>0)
                Trecho(texto.Restante,baseTexto+Vector2.Right*texto.Avanco,new Color(203/255f,213/255f,225/255f,alfa));
        }
    }
}
