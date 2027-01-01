using System;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using Godot;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    private Cascardo? chefe;
    private GuardiaoVisual? figuraChefe;
    private Node3D? altar;
    private Control? barraChefe;
    private bool VitoriaRaiz
    {
        get
        {
            var d=expedicoes.Desafios;
            return (expedicoes.Mortos&(1<<(d.IdVigia(d.Arena)+1)))!=0;
        }
    }
    private void MontarAltar()
    {
        var d=expedicoes.Desafios;
        if(altar!=null || !d.Vencido(d.Arena,expedicoes.Mortos))return;
        var p=d.Arena.Destino.Centro+d.Arena.Rumo*(d.Arena.Destino.Raio-3);
        bool ganhou=VitoriaRaiz;
        altar=new Node3D{Position=MalhaGodot.World(p)};
        saloes!.AddChild(altar);
        if(ganhou)
        {
            // A face local do portal olha para o centro da arena.
            var arco=Limiar(altar,MalhaGodot.World(d.Arena.Rumo)*2.4f,true);
            arco.Rotation=new(0,Mathf.Atan2(-d.Arena.Rumo.X,d.Arena.Rumo.Y),0);
        }
        else
        {
            foreach(int s in new[]{-1,1})
                altar.AddChild(new MeshInstance3D{Mesh=Ornamento("Lanterna"),Position=new Vector3(s*1.35f,0,0).Rotated(Vector3.Up,Mathf.Atan2(-d.Arena.Rumo.X,d.Arena.Rumo.Y))});
            var gema=new StandardMaterial3D{AlbedoColor=new("39F2B1"),EmissionEnabled=true,Emission=new("32BD97")};
            for(int i=-3;i<=3;i++)
            {
                float w=.85f-.18f*Math.Abs(i);
                altar.AddChild(new MeshInstance3D{Mesh=new BoxMesh{Size=new(w,.17f,w),Material=gema},
                    Position=Vector3.Up*(1.45f+i*.17f),Rotation=new(0,.785f,0)});
            }
            altar.AddChild(new MeshInstance3D{Mesh=new BoxMesh{Size=new(1,.62f,1),
                Material=new StandardMaterial3D{AlbedoColor=new("554038")}},Position=Vector3.Up*.31f});
        }
        altar.AddChild(new Label3D{Text=ganhou?"Saída · Floresta":"Altar das Raízes",FontSize=36,
            Billboard=BaseMaterial3D.BillboardModeEnum.Enabled,Position=Vector3.Up*2.5f,PixelSize=.005f});
        mecanismos.Add(new(Marco.Nenhum,p,altar,ganhou?"[E]   Voltar à floresta":"[E]   Despertar o Guardião das Raízes"));
    }

    private bool UsarAltar()
    {
        if(!Jogador.NoChao || esquiva.Ativa)return true;
        if(VitoriaRaiz)
        {
            if(FocoSaque() is Achado)return UsarSaque();
            SairRuina();
            return true;
        }
        if(chefe!=null)return true;
        altar!.Hide();
        chefe=Cascardo.Invocar(expedicoes.Atual!,NivelRuina(entradaAtual!),inimigos);
        inimigos.Add(chefe);
        figuraChefe=new GuardiaoVisual();
        saloes!.AddChild(figuraChefe.Raiz);
        figuraChefe.Posar(chefe);
        barraChefe=new Control{MouseFilter=Control.MouseFilterEnum.Ignore};
        camada.AddChild(barraChefe);
        barraChefe.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        barraChefe.Draw+=DesenharChefe;
        SomDe(Som.Furia);
        return true;
    }

    private void DesenharChefe()
    {
        if(chefe is not {Vida.Vivo:true} h || barraChefe is not {} b || !PodeExaminar)return;
        float w=Mathf.Min(510,b.Size.X*.55f),x=(b.Size.X-w)*.5f;
        var cor=new Color(h.Furioso?"FF7346":"51E7B5");
        string dica=h.Acao switch {
            AcaoInseto.Preparo or AcaoInseto.Golpe=>$"{h.Elo+1}/{h.TotalCombo} · {h.Instrucao}",
            AcaoInseto.Recuperacao=>h.NucleoExposto?"Núcleo exposto":"Prepare-se · próximo golpe",
            _=>"Mire na coroa"};
        b.DrawRect(new Rect2(x-4,32,w+8,18),new Color("191322"));
        b.DrawRect(new Rect2(x,36,w*h.Vida.Fracao,10),cor);
        void Texto(string t,float y)
        {
            b.DrawStringOutline(cedro,new(x,y),t,HorizontalAlignment.Center,w,18,4,Colors.Black);
            b.DrawString(cedro,new(x,y),t,HorizontalAlignment.Center,w,18,Colors.White);
        }
        Texto(h.Nome+(h.Furioso?" · Fúria":" · Vigília")+"   "+h.Vida.Exibida+"/"+h.Vida.Maxima,26);
        Texto(dica,72);
    }

    private void LimparChefe()
    {
        if(barraChefe!=null){barraChefe.Draw-=DesenharChefe;barraChefe.QueueFree();}
        barraChefe=null;
        figuraChefe?.Raiz.QueueFree();
        figuraChefe=null;
        if(chefe!=null)inimigos.Remove(chefe);
        chefe=null;
        if(altar!=null)
        {
            mecanismos.RemoveAll(a=>a.Modelo==altar);
            altar.Hide();
            altar.QueueFree();
            altar=null;
        }
    }

    private void AtualizarChefe()
    {
        if(chefe is {} h)
        {
            barraChefe!.QueueRedraw();
            if(!h.NaArena(Jogador.Posicao) || !h.Vida.Vivo && h.Tempo>.85f)LimparChefe();
        }
        if(altar==null)MontarAltar();
    }
}
