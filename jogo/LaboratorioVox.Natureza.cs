using Godot;
using Cubetuzas.Exploracao;
using System;
using System.IO;

public partial class LaboratorioVox
{
    private readonly HBoxContainer natureza=new();
    private readonly Label especie=new(){Modulate=new("A9EBB8")};
    private readonly Button coleta=new(){FocusMode=Control.FocusModeEnum.None};
    private readonly CheckButton alcance=new(){Text=$"A {Interacao.Alcance} blocos  [V]",FocusMode=Control.FocusModeEnum.None};
    private ArrayMesh? disponivel,alternativo;
    private string tipo="";

    private void PainelNatureza(VBoxContainer painel)
    {
        painel.AddChild(natureza);
        natureza.AddThemeConstantOverride("separation",16);
        natureza.AddChild(especie);
        natureza.AddChild(coleta);
        natureza.AddChild(alcance);
        coleta.Pressed+=AlternarColeta;
        alcance.Toggled+=_=>{arrastando=false;Posicionar();};
        alcance.TooltipText="Vista frontal fixa no alcance de coleta. Desative para girar e comparar.";
    }

    private void PrepararNatureza(string caminho,ArrayMesh principal)
    {
        if(!caminho.StartsWith("res://Assets/Nature/",StringComparison.Ordinal))return;
        tipo=Path.GetFileNameWithoutExtension(caminho).Split('_')[0] switch
        {
            "Bush"=>"Arbusto · Fruta",
            "Herb"=>"Tufo · Erva",
            "Flower"=>"Flores · Decoração",
            "Mushroom"=>"Cogumelos · Decoração",
            "Rock"=>"Pedra · Cenário",
            _=>"Natureza"
        };
        string par=caminho[..^4]+"_Picked.vox";
        if(ResourceLoader.Exists(par))
        {
            var outro=ResourceLoader.Load<ArrayMesh>(par,"ArrayMesh",ResourceLoader.CacheMode.Ignore);
            if(outro==null || outro.GetMeta("grade").AsVector3I()!=principal.GetMeta("grade").AsVector3I() ||
                outro.GetMeta("escala").AsInt32()!=principal.GetMeta("escala").AsInt32())
                throw new InvalidDataException("O estado colhido exige a mesma grade e escala.");
            alternativo=outro;
        }
        disponivel=principal;
        natureza.Visible=true;
        coleta.Visible=alternativo!=null;
    }

    private void AlternarColeta()
    {
        if(alternativo==null)return;
        // Manter o pivô, os limites de referência e a câmera da versão cheia.
        modelo.Mesh=modelo.Mesh==disponivel?alternativo:disponivel;
        DescreverEstado();
    }

    private void DescreverEstado()
    {
        if(disponivel!=null)
        {
            bool cheia=modelo.Mesh==disponivel;
            especie.Text=tipo+(alternativo==null?"":cheia?" disponível":" colhida");
            coleta.Text=cheia?"Simular coleta  [F]":"Restaurar  [F]";
        }
        var m=modelo.Mesh!;
        var g=m.GetMeta("grade").AsVector3I();
        dados.Text=$"{g.X} × {g.Y} × {g.Z} voxels     /     {m.GetMeta("escala")} por bloco     /     {m.GetMeta("ocupados")} ocupados     /     {m.GetMeta("faces")} faces";
        var b=m.GetAabb().Size;
        medida.Text=$"Volume visível    {b.X:0.###} × {b.Z:0.###} × {b.Y:0.###} blocos     ·     largura × profundidade × altura";
    }

    private void VistaColeta()
    {
        figura.Raiz.Visible=false;
        camera.Projection=Camera3D.ProjectionType.Perspective;
        camera.Fov=75;
        var direcao=new Vector3(0,.16f,1).Normalized();
        camera.Position=alvo+direcao*Interacao.Alcance;
        camera.LookAt(alvo);
    }
}
