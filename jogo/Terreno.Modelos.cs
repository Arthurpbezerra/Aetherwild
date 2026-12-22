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

    private string Arquivo(ObjetoVox item)
    {
        string pasta=item.Tipo switch
        {
            "Chair_Wood" or "Table_Wood" or "Bed_Wood" or "Bookshelf_Wood"=>"Furniture",
            "Rock_Field" or "Bush_Berry" or "Flower_Meadow" or "Mushroom_Grove" or "Herb_Sprig"=>"Nature",
            _=>"Architecture"
        };
        bool colhida=OrigemColeta(item) is {} fonte && Bolsa.Colhida(fonte);
        return $"res://Assets/{pasta}/{item.Tipo}_0{item.Variante}"+(colhida?"_Picked.vox":".vox");
    }

    private void RemoverObjetos(Chunk chave)
    {
        if(lotes.Remove(chave,out var lote))lote.No.Free();
    }

    private void AtualizarPlanta(Fonte fonte)
    {
        var chave=new Chunk(fonte.X/Escalas.Secao,fonte.Y/Escalas.Secao);
        if(!lotes.TryGetValue(chave,out var lote))return;
        RemoverObjetos(chave);
        InstalarObjetos(chave,lote.Itens);
    }

    private void InstalarObjetos(Chunk chave,List<ObjetoVox> itens)
    {
        var raiz=new Node3D();
        var grupos=new Dictionary<string,List<Transform3D>>();
        foreach(var item in itens)
        {
            string nome=Arquivo(item);
            if(!grupos.TryGetValue(nome,out var lista))grupos[nome]=lista=new();
            var pos=MalhaGodot.World(item.Posicao);
            lista.Add(new Transform3D(new Basis(Vector3.Up,item.Giro).Scaled(Vector3.One*item.Escala),pos));
            if(item.Tipo=="Lantern_Amber")
                raiz.AddChild(new OmniLight3D{Position=pos+Vector3.Up*.57f,LightEnergy=1.55f,
                    LightColor=new Color("FFB84E"),OmniRange=3.4f});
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
            if(!nome.Contains("Lantern_Amber",StringComparison.Ordinal))no.MaterialOverride=material;
            raiz.AddChild(no);
        }
        lotes.Add(chave,(raiz,itens));
        AddChild(raiz);
    }
}
