#if TOOLS
using Godot;

[Tool]
public partial class PluginVox : EditorPlugin
{
    private ImportadorVox? importador;
    public override void _EnterTree()
    {
        importador=new();
        AddImportPlugin(importador);
    }
    public override void _ExitTree()
    {
        if(importador!=null) RemoveImportPlugin(importador);
        importador=null;
    }
}
#endif
