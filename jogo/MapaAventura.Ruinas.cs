using System;
using System.Linq;
using Godot;
using Cubetuzas.WorldGen;

internal partial class MapaAventura
{
    private static readonly TipoSala[] LegendaSalas =
        [TipoSala.Entrada,TipoSala.Saguao,TipoSala.Tesouro,TipoSala.Arena,TipoSala.Segredo];

    private static (string Nome,Color Cor) EstiloSala(TipoSala tipo)=>tipo switch
    {
        TipoSala.Entrada=>("Saída",new("89DAF0")),
        TipoSala.Saguao=>("Saguão",new("F6D392")),
        TipoSala.Tesouro=>("Tesouro",new("FFB456")),
        TipoSala.Arena=>("Arena",new("ED91AC")),
        TipoSala.Segredo=>("Segredo",new("93E1AD")),
        _=>("Galeria",new("79ABA9"))
    };

    // Cantos chanfrados e duas fiadas de pedra em volta do piso.
    private void Camada(Vector2 p,float r,Color cor)
    {
        float a=r*.72f;
        DrawColoredPolygon([p+new Vector2(-a,-r),p+new Vector2(a,-r),p+new Vector2(r,-a),
            p+new Vector2(r,a),p+new Vector2(a,r),p+new Vector2(-a,r),
            p+new Vector2(-r,a),p+new Vector2(-r,-a)],cor);
    }

    private void Emblema(TipoSala tipo,Vector2 p,float raio,Color tinta)
    {
        Vector2 V(float x,float y)=>p+new Vector2(x,y)*raio;
        void Traco(float x,float y,float u,float v)=>DrawLine(V(x,y),V(u,v),tinta,Mathf.Max(1.5f,raio*.17f),true);
        switch(tipo)
        {
            case TipoSala.Entrada:
                Traco(-.7f,.8f,-.7f,-.5f);Traco(.7f,.8f,.7f,-.5f);
                Traco(-.7f,-.5f,0,-1);Traco(0,-1,.7f,-.5f);
                Traco(0,.85f,0,-.42f);Traco(0,-.42f,-.34f,0);Traco(0,-.42f,.34f,0);
                break;
            case TipoSala.Saguao:
                for(int i=0;i<4;i++)
                {
                    var d=Vector2.Up.Rotated(i*Mathf.Pi/2)*raio;
                    var t=d.Orthogonal()*.3f;
                    DrawColoredPolygon([p+d,p+t,p-t],tinta);
                }
                DrawCircle(p,raio*.2f,Tinta);
                break;
            case TipoSala.Tesouro:
                DrawRect(new Rect2(V(-.9f,-.65f),new Vector2(1.8f,1.35f)*raio),tinta,false,1.8f);
                Traco(-.9f,-.1f,.9f,-.1f);
                DrawRect(new Rect2(V(-.18f,-.22f),new Vector2(.36f,.5f)*raio),tinta);
                break;
            case TipoSala.Arena:
                foreach(int s in new[]{-1,1})
                {
                    Traco(-s*.85f,.85f,s*.8f,-.8f);
                    Traco(-s*.85f,.15f,-s*.15f,.85f);
                    DrawColoredPolygon([V(s,-1),V(.85f*s,-.4f),V(.4f*s,-.85f)],tinta);
                }
                break;
            case TipoSala.Segredo:
                Traco(-1,0,0,-.65f);Traco(0,-.65f,1,0);
                Traco(-1,0,0,.65f);Traco(0,.65f,1,0);
                DrawCircle(p,raio*.26f,tinta);
                break;
        }
    }

    private void DesenharInterior(Ruinas mapa)
    {
        if(Size.X<100 || Size.Y<160)return;
        bool Conhecida(int i)=>(salas&(1<<i))!=0;
        var locais=Enumerable.Range(0,mapa.Salas.Length).Where(Conhecida).ToArray();
        int atual=mapa.Local(new(Posicao.X,Posicao.Y,0));
        Vector2 Centro(Sala s)=>new(s.X+.5f,s.Y+.5f);
        var limites=new Rect2(Posicao,Vector2.Zero);
        foreach(int i in locais)
        {
            var s=mapa.Salas[i];
            var r=Vector2.One*(s.Raio+1);
            limites=limites.Expand(Centro(s)-r).Expand(Centro(s)+r);
        }
        limites=limites.Grow(19);
        float escala=Mathf.Min(5,Mathf.Min((Size.X-48)/limites.Size.X,(Size.Y-136)/limites.Size.Y));
        Vector2 TelaLocal(Vector2 p)=>Size/2+(p-limites.GetCenter())*new Vector2(escala,-escala);
        var pos=TelaLocal(Posicao);
        var sombra=new Color("070F16");
        var bronze=new Color("8C7451");
        var marfim=new Color("F7EBD2");
        var mouse=GetLocalMousePosition();
        string nome=atual>=0 && Conhecida(atual)?EstiloSala(mapa.Salas[atual].Tipo).Nome:"Corredor";

        // Grade discreta de carta topográfica.
        for(float x=Size.X/2%36;x<Size.X;x+=36)
            DrawLine(new(x,62),new(x,Size.Y-58),new Color("16262D"));
        for(float y=80;y<Size.Y-58;y+=36)
            DrawLine(new(0,y),new(Size.X,y),new Color("16262D"));

        for(int i=1;i<mapa.Salas.Length;i++)
        {
            int pai=mapa.Salas[i].Pai;
            if(!Conhecida(pai) && !Conhecida(i))continue;
            var a=mapa.Salas[Conhecida(pai)?pai:i];
            var b=mapa.Salas[Conhecida(pai)?i:pai];
            var p=TelaLocal(Centro(a));
            var q=TelaLocal(Centro(b));
            var d=p.DirectionTo(q);
            bool aberta=Conhecida(i) && Conhecida(pai);
            float largura=Mathf.Max(5,escala*5);
            if(!aberta)q=p+d*(a.Raio+10)*escala;
            DrawLine(p,q,sombra,largura+6);
            DrawLine(p,q,new Color("587271"),largura+2);
            DrawLine(p,q,new Color("284045"),largura);
            var t=d.Orthogonal()*(largura*.4f);
            for(float k=(a.Raio+2)*escala;k<p.DistanceTo(q);k+=7)
                DrawLine(p+d*k-t,p+d*k+t,new Color("426062"));
            if(!aberta)Camada(q,3,Ouro);
        }

        foreach(int i in locais)
        {
            var s=mapa.Salas[i];
            var p=TelaLocal(Centro(s));
            float r=(s.Raio+.5f)*escala;
            var estilo=EstiloSala(s.Tipo);
            bool foco=Math.Abs(mouse.X-p.X)<=r && Math.Abs(mouse.Y-p.Y)<=r;
            if(foco)nome=estilo.Nome;
            var cor=foco?marfim:estilo.Cor;
            Camada(p+Vector2.Down*3,r+2,sombra);
            Camada(p,r+1,i==atual?Ouro:cor.Darkened(.28f));
            Camada(p,r*.97f,sombra);
            Camada(p,r*.9f,cor.Darkened(.55f));
            Camada(p,r*.84f,new Color("14252C").Lerp(cor,i==atual?.24f:.1f));
            if(r>19)
                foreach(int dx in new[]{-1,1})
                foreach(int dy in new[]{-1,1})
                    Camada(p+new Vector2(dx,dy)*r*.57f,Mathf.Min(3,r*.08f),cor.Darkened(.25f));
            float tamanho=Mathf.Min(17,r*.49f);
            if(p.DistanceTo(pos)>tamanho+12)Emblema(s.Tipo,p,tamanho,cor);
        }
        float pulso=(1+Mathf.Sin(tempo*3))*.5f;
        DrawCircle(pos,16+pulso*4,new Color(1,.8f,.36f,.18f));
        DrawCircle(pos,13,sombra);
        DrawArc(pos,12,0,Mathf.Tau,36,Ouro,1.6f,true);
        var lado=direcao.Orthogonal()*6;
        DrawColoredPolygon([pos+direcao*9,pos-direcao*6+lado,pos-direcao*3,pos-direcao*6-lado],Colors.White);

        float w=Size.X;
        DrawLine(new(22,58),new(w-22,58),bronze);
        DrawLine(new(22,Size.Y-55),new(w-22,Size.Y-55),bronze);
        DrawString(MenuCedro.Fonte,new(22,36),"Ruínas da Floresta",fontSize:w<720?16:22,modulate:Ouro);
        if(w>710)DrawString(MenuCedro.Fonte,new(0,36),nome,HorizontalAlignment.Center,w,18,marfim);
        DrawString(MenuCedro.Fonte,new(0,36),$"{locais.Length} salas   ·   M voltar",HorizontalAlignment.Right,w-22,16,marfim);
        float passo=Mathf.Min(155,(w-20)/LegendaSalas.Length);
        for(int i=0;i<LegendaSalas.Length;i++)
        {
            var tipo=LegendaSalas[i];
            var (titulo,cor)=EstiloSala(tipo);
            var ponto=new Vector2(w/2+(i-2.4f)*passo,Size.Y-28);
            Emblema(tipo,ponto,9,cor);
            if(w>=600)DrawString(MenuCedro.Fonte,ponto+new Vector2(18,6),titulo,fontSize:16,modulate:marfim);
        }
    }
}
