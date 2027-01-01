using System;
using System.Collections.Generic;
using System.Linq;
using Cubetuzas.Exploracao;
using Godot;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private readonly Saque saque=new();
    private Saque SaqueLocal=>DentroRuina?expedicoes.Tesouro:saque;
    private readonly Dictionary<int,Bau?> baus=[];
    private readonly Dictionary<object,(Node3D Raiz,Label3D Texto)> sinais=[];
    private float revisarSaque;
    private bool PodeSaquear=>PodeExaminar && arena==MundoAberto && vidaJogador.Vivo &&
        !ArsenalAberto && !EditandoGolpe && menuGrafico is not {Visible:true};

    private static V LocalSaque(object o)=>o is Bau b?b.Ponto:((Achado)o).Ponto;
    // O baú do chefe representa a própria peça pendente, inclusive após resgate.
    private static bool PremioChefe(object o)=>o is Achado a && a.Item.Modelo==Cubetuzas.Figuras.ModeloArma.Seiva.Chave;
    private static string NomeSaque(object o)=>PremioChefe(o)?"Baú do Guardião · Seiva Ancestral":o is Achado a?
        (a.Resgate?"Resgate · ":"")+$"{ModeloItem.Buscar(a.Item.Modelo).Nome} · {a.Item.Raridade} · Nv. {a.Item.Nivel}":o is Bau {Especial:true}?"Baú de relíquias":"Baú";
    private Texture2D SpriteSaque(Exemplar item)
    {
        string nome=IconePeca(item),chave="saque."+nome;
        if(icones.TryGetValue(chave,out var pronta))return pronta;
        // Contorno de um pixel e relevo nas bordas, sem alterar a textura da mochila.
        using var fonte=Desenho(nome).GetImage();
        fonte.Resize(12,12,Image.Interpolation.Nearest);
        using var img=Image.CreateEmpty(14,14,false,Image.Format.Rgba8);
        bool Cheio(int x,int y)=>(uint)x<12 && (uint)y<12 && fonte.GetPixel(x,y).A>0;
        for(int y=-1;y<=12;y++)
        for(int x=-1;x<=12;x++)
        {
            if(Cheio(x,y))
            {
                var tinta=fonte.GetPixel(x,y);
                if(!Cheio(x,y+1) || !Cheio(x+1,y))tinta=tinta.Darkened(.34f);
                else if(!Cheio(x,y-1))tinta=tinta.Lightened(.22f);
                img.SetPixel(x+1,y+1,tinta);
            }
            else if(Cheio(x-1,y)||Cheio(x+1,y)||Cheio(x,y-1)||Cheio(x,y+1))
                img.SetPixel(x+1,y+1,new Color("251F2C"));
        }
        return icones[chave]=ImageTexture.CreateFromImage(img);
    }

    private (Node3D,Label3D) CriarSinal(object o)
    {
        var raiz=new Node3D{Position=MalhaGodot.World(LocalSaque(o))};
        Color cor=o is Achado a?CorRaridade(a.Item.Raridade):new Color("FFD277");
        void Bloco(Vector3 centro,Vector3 tamanho,Color tinta,bool luz=false)
        {
            raiz.AddChild(new MeshInstance3D{Position=centro,Mesh=new BoxMesh{Size=tamanho},
                MaterialOverride=new StandardMaterial3D{AlbedoColor=tinta,EmissionEnabled=luz,Emission=tinta,
                    Transparency=luz?BaseMaterial3D.TransparencyEnum.Alpha:BaseMaterial3D.TransparencyEnum.Disabled},
                CastShadow=luz?GeometryInstance3D.ShadowCastingSetting.Off:GeometryInstance3D.ShadowCastingSetting.On});
        }
        bool premio=PremioChefe(o);
        if(o is Bau || premio)
        {
            var modelo=new MeshInstance3D{Mesh=Ornamento(premio?"BauGuardiao":"BauCarvalho")};
            raiz.AddChild(modelo);
            if(o is Bau {Especial:true})
                Bloco(new(0,.91f,0),new(.23f,.16f,.23f),new("54FFDF"),true);
        }
        else
        {
            var item=((Achado)o).Item;
            raiz.AddChild(new Sprite3D{Texture=SpriteSaque(item),Modulate=CorPeca(item),
                PixelSize=.043f,Position=Vector3.Up*.39f,Shaded=false,
                Billboard=BaseMaterial3D.BillboardModeEnum.Enabled,
                TextureFilter=BaseMaterial3D.TextureFilterEnum.Nearest,
                CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});
            Bloco(new(0,.79f,0),new(.03f,.36f,.03f),new Color(cor,.36f),true);
        }
        var texto=new Label3D{Modulate=cor,OutlineSize=6,FontSize=32,PixelSize=.0032f,
            Billboard=BaseMaterial3D.BillboardModeEnum.Enabled,Position=Vector3.Up*(premio?2.05f:o is Bau?1.32f:1.12f)};
        raiz.AddChild(texto);
        return (raiz,texto);
    }

    private object? FocoSaque()
    {
        object? foco=null;
        float limite=3*3;
        foreach(var o in sinais.Keys)
        {
            var pos=LocalSaque(o);
            float d=V.DistanceSquared(pos,Jogador.Posicao);
            if(d>=limite || !Mundo.Residente((int)pos.X,(int)pos.Y) ||
                !Interacao.CaminhoLivre(Mundo,Jogador.Posicao+V.UnitZ,pos+V.UnitZ*.55f))continue;
            foco=o;
            limite=d;
        }
        return foco;
    }

    private bool UsarSaque()
    {
        if(!PodeSaquear)return false;
        var alvo=FocoSaque();
        if(alvo is Bau b)SaqueLocal.Abrir(DentroRuina?expedicoes.SementeSaque(Semente)^0x53414C41:Semente,b);
        else if(alvo is Achado a)
            AvisoPartida(SaqueLocal.Recolher(a,Bolsa)?"Recebeu "+NomeSaque(a):"Mochila cheia. O item continua no chão.");
        else return false;
        revisarSaque=0;
        AtualizarSaque(0);
        return true;
    }

    private void AtualizarSaque(float dt)
    {
        if(Automatico || Continente==null || vila==null || (revisarSaque-=dt)>0)return;
        revisarSaque=.15f;
        var ativos=new HashSet<object>();
        if(expedicoes.Atual is {} planta && entradaAtual is {} r)
        {
            if(!SaqueLocal.Aberto(r.Id))ativos.Add(new Bau(r.Id,planta.Tesouro.Centro,Bandos.Dificuldade(r.Bioma),NivelRuina(r)));
            var d=expedicoes.Desafios;
            void Especial(Passagem porta,int id)
            {
                if(d.Feito(porta.Abertura) && d.Vencido(porta,expedicoes.Mortos) && !SaqueLocal.Aberto(id))
                {
                    // Reservar o centro da arena para o Guardião e a recompensa da vitória.
                    var ponto=porta.Destino.Centro;
                    if(porta==d.Arena)ponto+=V.Cross(porta.Rumo,V.UnitZ)*6-porta.Rumo*10;
                    ativos.Add(new Bau(id,ponto,Bandos.Dificuldade(r.Bioma),NivelRuina(r),true));
                }
            }
            Especial(d.Secreta,r.Id+16);
            Especial(d.Arena,r.Id+32);
            // Exibir uma peça resgatada de cada vez para não sobrepor os rótulos.
            bool resgate=false;
            foreach(var a in SaqueLocal.Pendentes)
            {
                if(a.Resgate && resgate)continue;
                resgate|=a.Resgate;
                ativos.Add(a);
            }
        }
        else if(arena==MundoAberto && vista<0)
        {
            foreach(int s in baus.Keys.Where(s=>!setoresAtivos.Contains(s)).ToArray())baus.Remove(s);
            foreach(int s in setoresAtivos)
            {
                if(saque.Aberto(s))continue;
                if(!baus.TryGetValue(s,out var b))
                    baus[s]=b=Saque.Planejar(Semente,s,vila,Mundo,new(Continente.Inicio.X,Continente.Inicio.Y));
                if(b!=null)ativos.Add(b);
            }
            foreach(var a in saque.Pendentes)
                if(V.DistanceSquared(a.Ponto,Jogador.Posicao)<48*48 && Mundo.Residente((int)a.Ponto.X,(int)a.Ponto.Y))
                    ativos.Add(a);
        }
        foreach(var o in sinais.Keys.Where(o=>!ativos.Contains(o)).ToArray())
        {
            sinais[o].Raiz.QueueFree();
            sinais.Remove(o);
        }
        foreach(var o in ativos)
        {
            if(sinais.ContainsKey(o))continue;
            sinais[o]=CriarSinal(o);
            AddChild(sinais[o].Raiz);
        }
        var foco=PodeSaquear && !PodeConversar() && FocoMorador()==null?FocoSaque():null;
        foreach(var (o,sinal) in sinais)
        {
            sinal.Texto.Visible=PodeSaquear && V.DistanceSquared(Jogador.Posicao,LocalSaque(o))<9*9;
            if(sinal.Texto.Visible)sinal.Texto.Text=NomeSaque(o)+(o==foco?(o is Bau || PremioChefe(o)?" · [E] Abrir":" · [E] Recolher"):"");
        }
    }
}
