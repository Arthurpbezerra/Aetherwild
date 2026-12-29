using Cubetuzas.Exploracao;
using Cubetuzas.WorldGen;
using Godot;
using System;
using System.Collections.Generic;

public partial class Terreno
{
    private readonly Dictionary<string,ArrayMesh> modelosVox=new();
    private readonly Dictionary<Chunk,(Node3D No,List<ObjetoVox> Itens)> lotes=new();

    private static Fonte? OrigemColeta(ObjetoVox item)
    {
        var p=item.Posicao;
        return item.Tipo switch
        {
            "Bush_Berry"=>new((int)p.X,(int)p.Y,(int)p.Z+1,Recurso.Fruta),
            "Herb_Sprig"=>new((int)p.X,(int)p.Y,(int)p.Z,Recurso.Erva),
            _=>null
        };
    }

    private readonly Dictionary<(string,int,bool),string> caminhosVox=new();

    private string Arquivo(ObjetoVox item)
    {
        bool colhida=OrigemColeta(item) is {} fonte && Bolsa.Colhida(fonte);
        var chave=(item.Tipo,item.Variante,colhida);
        if(caminhosVox.TryGetValue(chave,out var caminho))return caminho;
        string pasta=item.Tipo switch
        {
            "Chair_Wood" or "Table_Wood" or "Bed_Wood" or "Bookshelf_Wood"=>"Furniture",
            "Rock_Field" or "Bush_Berry" or "Flower_Meadow" or "Mushroom_Grove" or "Herb_Sprig"=>"Nature",
            _=>"Architecture"
        };
        return caminhosVox[chave]=$"res://Assets/{pasta}/{item.Tipo}_0{item.Variante}"+(colhida?"_Picked.vox":".vox");
    }

    private void RemoverObjetos(Chunk chave)
    {
        if(!lotes.Remove(chave,out var lote))return;
        foreach(var filho in lote.No.GetChildren())
            if(filho is MultiMeshInstance3D grupo)grupo.Multimesh.Dispose();
        lote.No.GetNodeOrNull<MultiMeshInstance3D>("Apoios/Manchas")?.Multimesh.Dispose();
        lote.No.Free();
    }

    private void AtualizarPlanta(Fonte fonte)
    {
        var chave=new Chunk(fonte.X/Escalas.Secao,fonte.Y/Escalas.Secao);
        if(!lotes.TryGetValue(chave,out var lote))return;
        // Só a variante da planta muda entre os grupos disponível e colhido.
        var planta=lote.Itens.Find(item=>OrigemColeta(item)==fonte);
        if(planta.Tipo==null)return;
        var novo=Arquivo(planta);
        var anterior=novo.Replace("_Picked.vox",".vox",StringComparison.Ordinal);
        foreach(var filho in lote.No.GetChildren())
            if(filho is MultiMeshInstance3D grupo &&
               (grupo.Multimesh.Mesh==modelosVox[anterior] ||
                modelosVox.TryGetValue(novo,out var colhida) && grupo.Multimesh.Mesh==colhida))
            {
                grupo.Multimesh.Dispose();
                grupo.Free();
            }
        Agrupar(lote.No,lote.Itens,planta);
    }

    private void InstalarObjetos(Chunk chave,List<ObjetoVox> itens)
    {
        var raiz=new Node3D();
        Agrupar(raiz,itens,null);
        ApoiarObjetos(raiz,itens);
        lotes.Add(chave,(raiz,itens));
        AddChild(raiz);
    }

    private void Agrupar(Node3D raiz,List<ObjetoVox> itens,ObjetoVox? filtro,bool distante=false)
    {
        var grupos=new Dictionary<string,List<Transform3D>>();
        foreach(var item in itens)
        {
            if(filtro is {} p && (p.Tipo!=item.Tipo || p.Variante!=item.Variante))continue;
            string nome=Arquivo(item);
            if(!grupos.TryGetValue(nome,out var lista))grupos[nome]=lista=new();
            var pos=MalhaGodot.World(item.Posicao);
            var escala=new Vector3(1,Escalas.EscalaVertical(item.Tipo),1)*item.Escala;
            lista.Add(new Transform3D(new Basis(Vector3.Up,item.Giro).Scaled(escala),pos));
            if(!distante && item.Tipo=="Lantern_Amber")
                raiz.AddChild(new OmniLight3D{Position=pos+Vector3.Up*.57f,LightEnergy=1.55f,
                    LightColor=new Color("FFB84E"),OmniRange=3.4f,
                    DistanceFadeEnabled=true,DistanceFadeBegin=26,DistanceFadeLength=14});
        }
        foreach(var (nome,transforms) in grupos)
        {
            if(!modelosVox.TryGetValue(nome,out var malha))
            {
                malha=GD.Load<ArrayMesh>(nome)??throw new InvalidOperationException("Reimporte "+nome);
                modelosVox[nome]=malha;
            }
            var instancias=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,
                Mesh=malha,InstanceCount=transforms.Count};
            for(int i=0;i<transforms.Count;i++)instancias.SetInstanceTransform(i,transforms[i]);
            var no=new MultiMeshInstance3D{Multimesh=instancias};
            if(distante)no.CastShadow=GeometryInstance3D.ShadowCastingSetting.Off;
            if(nome.Contains("Bush_Berry") || nome.Contains("Flower_Meadow") || nome.Contains("Herb_Sprig"))
            {
                no.MaterialOverride=plantas;
                no.ExtraCullMargin=.08f;
            }
            else if(!nome.Contains("Lantern_Amber",StringComparison.Ordinal))no.MaterialOverride=material;
            raiz.AddChild(no);
        }
    }
}
