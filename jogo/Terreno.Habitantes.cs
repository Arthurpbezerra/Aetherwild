using System.Collections.Generic;
using Cubetuzas.Exploracao;
using Cubetuzas.Figuras;
using Godot;
using V=System.Numerics.Vector3;

public partial class Terreno
{
    // Só mede sob demanda no F5. Relógio real inclui esperas do renderizador.
    private readonly double[] quadrosVila=new double[180];
    private bool amostrandoVila;
    private int indiceVila;
    private ulong marcaVila;
    private long memoriaVila;
    private void IniciarAmostraVila()
    {
        indiceVila=0;
        amostrandoVila=true;
        AvisoPartida("Medindo 180 quadros · mantenha a câmera parada");
        memoriaVila=System.Environment.WorkingSet;
        marcaVila=Time.GetTicksUsec();
    }

    private void MedirAmostraVila()
    {
        if(!PodeExaminar || DentroRuina){amostrandoVila=false;return;}
        ulong agora=Time.GetTicksUsec();
        quadrosVila[indiceVila++]=(agora-marcaVila)/1000d;
        marcaVila=agora;
        if(indiceVila<quadrosVila.Length)return;
        amostrandoVila=false;
        System.Array.Sort(quadrosVila);
        string resultado=$"I.6 seed={Semente} posição={Jogador.Posicao} moradores={vizinhosVisiveis.Count} tela={GetViewport().GetVisibleRect().Size} gráficos={string.Join('/',ValoresGraficos())} n=180 mediana={(quadrosVila[89]+quadrosVila[90])/2:F2} ms p95={quadrosVila[170]:F2} ms pico={quadrosVila[^1]:F2} ms RSS={memoriaVila/1048576d:F1}→{System.Environment.WorkingSet/1048576d:F1} MiB";
        GD.Print(resultado);
        AvisoPartida($"p95 {quadrosVila[170]:F2} ms · detalhes na Saída");
    }

    private readonly List<Habitante> moradores=[];
    private readonly Dictionary<Habitante,Avatar> vizinhosVisiveis=[];

    private void AtualizarMoradores(float dt)
    {
        Habitante? proximo=null;
        float menor=34*34;
        foreach(var h in moradores)
        {
            var antes=h.Posicao;
            if(PodeExaminar && arena==MundoAberto)h.Avancar(dt);
            var p=h.Posicao;
            float distancia=V.DistanceSquared(p,Jogador.Posicao);
            if(arena!=MundoAberto || distancia>42*42 || !Mundo.Residente((int)p.X,(int)p.Y))
            {
                if(vizinhosVisiveis.Remove(h,out var antigo))antigo.Raiz.QueueFree();
                continue;
            }
            if(!vizinhosVisiveis.TryGetValue(h,out var avatar))
            {
                if(distancia<menor){menor=distancia;proximo=h;}
                continue;
            }
            avatar.Raiz.Position=MalhaGodot.World(p);
            if(!PodeExaminar)continue;
            var olhar=Jogador.Posicao-p;
            avatar.Avancar(p-antes,true,dt,mira:h.Conversando && distancia<25?
                Mathf.Atan2(olhar.X,-olhar.Y):null);
        }
        // Distribuir a montagem dos avatares entre quadros na chegada ao povoado.
        if(proximo==null)return;
        var modelo=proximo.Ficha.Montar();
        var novo=new Avatar(visual:modelo,iluminado:luzVibrante){Nome=proximo.Ficha.Nome};
        var frente=proximo.Caminho[2]-proximo.Caminho[0];
        novo.Reiniciar(Mathf.Atan2(frente.X,-frente.Y));
        novo.Raiz.Position=MalhaGodot.World(proximo.Posicao);
        IluminarFigura(novo.Raiz);
        AddChild(novo.Raiz);
        vizinhosVisiveis.Add(proximo,novo);
    }

    private Habitante? FocoMorador()
    {
        if(DentroRuina || !PodeExaminar || arena!=MundoAberto)return null;
        var frente=new V(-Mathf.Sin(yaw),Mathf.Cos(yaw),0);
        var olho=Jogador.Posicao+V.UnitZ*Corpo.Olhos;
        Habitante? escolhido=null;
        float melhor=float.MinValue;
        foreach(var h in vizinhosVisiveis.Keys)
        {
            var delta=h.Posicao-Jogador.Posicao;
            float d=delta.Length();
            if(d>3.8f || d<.001f)continue;
            float mira=V.Dot(delta,frente)/d;
            if(mira<.55f || mira*4-d<=melhor ||
                !Interacao.CaminhoLivre(Mundo,olho,h.Posicao+V.UnitZ*Corpo.Olhos))continue;
            melhor=mira*4-d;
            escolhido=h;
        }
        return escolhido;
    }
}
