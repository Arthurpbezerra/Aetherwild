using Godot;
using System;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private enum Intensidade { Completos, Reduzidos, Desligados }
    private Intensidade efeitos;
    private Rastro? trilha;
    private SonsCombate? sons;
    private float pausaImpacto, vibracao, balanco;
    private bool tocouParede,oculto;
    private float PesoArma=>Personagem.Dupla?1:Personagem.Arma switch {
        ItemInicial.Adaga=>.22f,ItemInicial.Machado=>.79f,_=>.55f};
    private bool Completo=>efeitos==Intensidade.Completos;
    private bool ComEfeito=>efeitos!=Intensidade.Desligados;
    private readonly (MeshInstance3D No,Vector3 Vel,float Vida)[] cacos=new (MeshInstance3D,Vector3,float)[36];
    private readonly (Label No,V Ponto,float Vida)[] valores=new (Label,V,float)[8];
    private int caco,numero;

    private void PrepararEfeitos()
    {
        trilha=new Rastro(this);
        sons=new SonsCombate(this);
        var cubo=new BoxMesh{Size=Vector3.One*.055f};
        for(int i=0;i<cacos.Length;i++)
        {
            var no=new MeshInstance3D{Mesh=cubo,Visible=false,
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,
                MaterialOverride=new StandardMaterial3D{ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded}};
            AddChild(no);
            cacos[i].No=no;
        }
        for(int i=0;i<valores.Length;i++)
        {
            var l=new Label{Visible=false,MouseFilter=Control.MouseFilterEnum.Ignore,
                HorizontalAlignment=HorizontalAlignment.Center,Size=new(154,30)};
            l.AddThemeFontSizeOverride("font_size",17);
            l.AddThemeConstantOverride("outline_size",5);
            camada.AddChild(l);
            valores[i].No=l;
        }
    }

    private void SomDe(Som som,float peso=.5f)
    {
        if(ComEfeito)sons?.Tocar(som,peso);
    }

    private void LimparEfeitos()
    {
        if(trilha==null)return;
        trilha.Limpar();
        sons?.Silenciar();
        pausaImpacto=vibracao=balanco=camera.HOffset=0;
        if(boneco!=null)boneco.Scale=Vector3.One;
        for(int i=0;i<cacos.Length;i++){cacos[i].Vida=0;cacos[i].No.Hide();}
        for(int i=0;i<valores.Length;i++){valores[i].Vida=0;valores[i].No.Hide();}
    }

    private void AlternarEfeitos()
    {
        LimparEfeitos();
        efeitos=(Intensidade)(((int)efeitos+1)%3);
        AvisoPartida($"L · Resposta de combate · {efeitos}");
    }

    private void Resposta(Som som,V ponto,float peso,string nome="",float dano=0,bool soar=true)
    {
        if(!ComEfeito || trilha==null || V.DistanceSquared(ponto,Jogador.Posicao)>42*42)return;
        if(soar)SomDe(som,peso);
        bool pedra=som==Som.Pedra,defesa=som==Som.Defesa;
        var cor=new Color(pedra?"CABBAA":defesa?"62DBFF":nome=="Você"?"FF8069":"FFD471");
        int quantidade=Completo?(pedra?4:8):3;
        for(int i=0;i<quantidade;i++)
        {
            ref var p=ref cacos[caco];
            caco=(caco+1)%cacos.Length;
            p.No.Position=MalhaGodot.World(ponto);
            ((StandardMaterial3D)p.No.MaterialOverride).AlbedoColor=cor;
            p.No.Show();
            float a=i*2.4f;
            p.Vel=new Vector3(Mathf.Cos(a),.6f+i%3*.55f,Mathf.Sin(a))*(1+peso);
            p.Vida=.17f+.035f*(i%3);
        }
        if(pedra)return;
        if(Completo && V.DistanceSquared(ponto,Jogador.Posicao)<16)
        {
            pausaImpacto=.025f+.035f*peso;
            vibracao=.015f+.025f*peso;
        }
        if(nome=="Treino")balanco=peso;
        ref var v=ref valores[numero];
        numero=(numero+1)%valores.Length;
        v.Ponto=ponto;
        v.Vida=.78f;
        v.No.Modulate=cor;
        v.No.Text=defesa?"Bloqueio":$"{nome}  −{MathF.Round(dano,3):0.###}";
    }

    private void ExibirEfeitos(float dt)
    {
        if(trilha==null)return;
        if(!PodeExaminar || ArsenalAberto || EditandoGolpe || menuGrafico is {Visible:true})
        {
            if(!oculto)LimparEfeitos();
            oculto=true;
            return;
        }
        oculto=false;
        trilha.Desenhar(Completo?.62f:.28f);
        vibracao=Mathf.MoveToward(vibracao,0,dt*.32f);
        camera.HOffset=vibracao*Mathf.Sin(vibracao*240);
        balanco=Mathf.MoveToward(balanco,0,dt*4);
        if(boneco!=null)boneco.Scale=new Vector3(1,1-.11f*balanco,1-.2f*balanco);
        for(int i=0;i<cacos.Length;i++)
        {
            ref var p=ref cacos[i];
            if(p.Vida<=0)continue;
            if((p.Vida-=dt)<=0){p.No.Hide();continue;}
            p.No.Position+=p.Vel*dt;
            p.Vel.Y-=12*dt;
            p.No.Scale=Vector3.One*Math.Min(1,p.Vida*8);
        }
        var tela=GetViewport().GetVisibleRect().Size;
        for(int i=0;i<valores.Length;i++)
        {
            ref var v=ref valores[i];
            if(v.Vida<=0)continue;
            var pos=MalhaGodot.World(v.Ponto);
            if((v.Vida-=dt)<=0 || camera.IsPositionBehind(pos) || !Mundo.Residente((int)v.Ponto.X,(int)v.Ponto.Y)
                || V.DistanceSquared(v.Ponto,Jogador.Posicao)>42*42)
            {v.No.Hide();v.Vida=0;continue;}
            var xy=v.No.Text.StartsWith("Você")?tela*new Vector2(.5f,.72f):camera.UnprojectPosition(pos);
            var origem=xy-new Vector2(77,38+(.78f-v.Vida)*54);
            for(int j=0;j<i;j++)
            {
                var outro=valores[j].No;
                if(outro.Visible && new Rect2(origem,v.No.Size).Intersects(outro.GetRect()))
                {origem.Y=outro.Position.Y-v.No.Size.Y-1;j=-1;}
            }
            v.No.Position=origem;
            v.No.Visible=origem.Y>0 && origem.Y<tela.Y && xy.X>=0 && xy.X<tela.X;
            v.No.SelfModulate=new Color(1,1,1,Math.Min(1,v.Vida*5));
        }
    }
}
