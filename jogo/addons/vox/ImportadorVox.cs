#if TOOLS
using Godot;
using Godot.Collections;
using Cubetuzas.Voxels;

[Tool]
public partial class ImportadorVox : EditorImportPlugin
{
    public override string _GetImporterName()=>"aetherwild.vox";
    public override string _GetVisibleName()=>"Aetherwild · VOX";
    public override string[] _GetRecognizedExtensions()=>["vox"];
    public override string _GetSaveExtension()=>"res";
    public override string _GetResourceType()=>"ArrayMesh";
    public override int _GetFormatVersion()=>1;
    public override float _GetPriority()=>1;
    public override int _GetImportOrder()=>0;
    public override int _GetPresetCount()=>1;
    public override string _GetPresetName(int presetIndex)=>"Modelo estático";
    public override Array<Dictionary> _GetImportOptions(string path,int presetIndex)=>new(){
        new Dictionary{{"name","voxels_por_bloco"},{"default_value",16},
            {"property_hint",(int)PropertyHint.Enum},{"hint_string","8:8,16:16"}}};
    public override bool _GetOptionVisibility(string path,StringName optionName,Dictionary options)=>true;
    public override Error _Import(string sourceFile,string savePath,Dictionary options,Array<string> platformVariants,Array<string> genFiles)
    {
        using var f=FileAccess.Open(sourceFile,FileAccess.ModeFlags.Read);
        if(f==null) return FileAccess.GetOpenError();
        try
        {
            if(f.GetLength()>LeitorVox.LimiteBytes) throw new System.IO.InvalidDataException("Arquivo maior que 16 MiB.");
            var dados=LeitorVox.Ler(f.GetBuffer((long)f.GetLength()));
            using var mesh=MalhaVox.Criar(dados,options["voxels_por_bloco"].AsInt32());
            return ResourceSaver.Save(mesh,savePath+".res");
        }
        catch(System.IO.InvalidDataException e)
        {
            GD.PushError($"{sourceFile} — {e.Message}");
            return Error.FileCorrupt;
        }
    }
}
#endif
