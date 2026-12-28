using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using Cubetuzas.WorldGen;
using Cubetuzas.Voxels;

public partial class Terreno
{
    private static readonly int[] raiosDetalhe=[64,96,160,224];
    private readonly Dictionary<Chunk,Node3D> visuais=new();
    private readonly Dictionary<Chunk,Task<Resultado>> gerandoVista=new();
    private readonly HashSet<Chunk> alvoVista=new();
    private readonly Queue<Chunk> filaVista=new();
    private bool ensaioSemFaixa;
    private Vector2 focoVista=Vector2.Inf;

    // Ao sair da física, conservar apenas o desenho já pronto. O lote perde
    // imediatamente os itens interativos, luzes locais e sombras de contato.
    private Node3D? TransferirParaVista(Chunk c)
    {
        if(horizonte==null || ensaioSemFaixa || !lotes.Remove(c,out var lote))return null;
        var raiz=lote.No;
        raiz.GetNodeOrNull<MultiMeshInstance3D>("Apoios/Manchas")?.Multimesh.Dispose();
        foreach(var filho in raiz.GetChildren())
        {
            if(filho is MultiMeshInstance3D grupo)
                grupo.CastShadow=GeometryInstance3D.ShadowCastingSetting.Off;
            else filho.Free();
        }
        raiz.Reparent(horizonte,false);
        visuais.Add(c,raiz);
        return raiz;
    }

    // A geração local ainda fornece as grades. A geometria da mesma seed e
    // coordenada é idêntica e pode voltar à simulação sem novo upload.
    private void RecuperarMalhas(Chunk c)
    {
        if(!visuais.TryGetValue(c,out var raiz))return;
        foreach(var filho in raiz.GetChildren())
        {
            if(filho is not MeshInstance3D malha)continue;
            var s=new Secao(c.X,c.Y,Mathf.RoundToInt(malha.Position.Y/Escalas.Secao));
            malha.Reparent(this,false);
            malha.CastShadow=GeometryInstance3D.ShadowCastingSetting.On;
            nos.Add(s,malha);
        }
        RetirarVisual(c);
    }

    private void RetirarVisual(Chunk c)
    {
        if(!visuais.Remove(c,out var raiz))return;
        MarcarJanela(c,false);
        foreach(var filho in raiz.GetChildren())
        {
            if(filho is MultiMeshInstance3D grupo)grupo.Multimesh.Dispose();
            else if(filho is MeshInstance3D no)no.Mesh.Dispose();
        }
        raiz.Free();
    }

    // Só os recursos de desenho sobrevivem à transferência. Grades e marcadores
    // nunca entram em Mundo, nos lotes interativos ou no fluxo de simulação.
    private int enviosVisuais;
    private double tempoVisuais;
    private void DesenharVisual(Resultado r)
    {
        long inicio=System.Diagnostics.Stopwatch.GetTimestamp();
        var raiz=new Node3D();
        foreach(var (s,_,m,l,vento) in r.Partes)
        {
            if(m.Faces+l.Faces==0)continue;
            var no=MalhaSecao(s,m,l,vento);
            no.CastShadow=GeometryInstance3D.ShadowCastingSetting.Off;
            raiz.AddChild(no);
        }
        Agrupar(raiz,r.Modelos,null,true);
        horizonte!.AddChild(raiz);
        visuais.Add(r.Chave,raiz);
        MarcarJanela(r.Chave,true);
        enviosVisuais++;
        tempoVisuais+=System.Diagnostics.Stopwatch.GetElapsedTime(inicio).TotalMilliseconds;
    }

    private int perfilPlanejado=-1;
    private void PlanejarVista(Vector2 centro)
    {
        focoVista=centro;
        alvoVista.Clear();
        filaVista.Clear();
        const int n=Escalas.Secao, lado=Escalas.Mapa*Escalas.BlocosPorCelula/n;
        int raio=raiosDetalhe[vistaAtual];
        var ordem=new List<(float Distancia,Chunk Chave)>();
        // Incluir todo setor tocado pelo disco, mesmo nas diagonais.
        for(int y=Math.Max(0,(int)((centro.Y-raio)/n));y<=Math.Min(lado-1,(int)((centro.Y+raio)/n));y++)
        for(int x=Math.Max(0,(int)((centro.X-raio)/n));x<=Math.Min(lado-1,(int)((centro.X+raio)/n));x++)
        {
            var c=new Chunk(x,y);
            if(lotes.ContainsKey(c))continue;
            var min=new Vector2(x*n,y*n);
            float d=centro.DistanceSquaredTo(centro.Clamp(min,min+Vector2.One*n));
            // Margem de saída para não alternar a mesma borda a cada passo.
            int limite=visuais.ContainsKey(c) && perfilPlanejado==vistaAtual?raio+6:raio;
            if(d>limite*limite)continue;
            alvoVista.Add(c);
            if(!visuais.ContainsKey(c) && !gerandoVista.ContainsKey(c))ordem.Add((d,c));
        }
        perfilPlanejado=vistaAtual;
        ordem.Sort((a,b)=>a.Distancia.CompareTo(b.Distancia));
        foreach(var item in ordem)filaVista.Enqueue(item.Chave);
    }

    private void AtualizarDetalhe()
    {
        if(ensaioSemFaixa)return;
        var centro=new Vector2(camera.Position.X,-camera.Position.Z);
        if(focoVista.DistanceSquaredTo(centro)>=4)PlanejarVista(centro);
        // Liberar em parcelas quando o perfil cai ou a câmera salta.
        int livres=4;
        foreach(var c in visuais.Keys)
        {
            if(alvoVista.Contains(c))continue;
            RetirarVisual(c);
            if(--livres==0)return;
        }
        if(Fluxo.Pendentes!=0)return;
        foreach(var (c,tarefa) in gerandoVista)
        {
            if(!tarefa.IsCompleted)continue;
            gerandoVista.Remove(c);
            var r=tarefa.GetAwaiter().GetResult();
            if(alvoVista.Contains(c) && !lotes.ContainsKey(c) && !visuais.ContainsKey(c))DesenharVisual(r);
            break;
        }
        int seed=Semente;
        var fonte=vila;
        var flora=vegetacao;
        while(gerandoVista.Count<2 && filaVista.TryDequeue(out var chave))
        {
            var c=chave;
            gerandoVista.Add(c,Task.Run(()=>Fluxo.GerarFonte(c,0,seed,Cores,fonte,flora)));
        }
    }
}
