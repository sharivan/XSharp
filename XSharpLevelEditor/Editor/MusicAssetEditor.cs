using System.ComponentModel;
using System.Drawing.Design;
using XSharp.LevelEditing;

namespace XSharp.Editor;

/// <summary>The property ellipsis and menu use the same asset picker and undoable command.</summary>
internal sealed class MusicAssetEditor(MapDocument document) : UITypeEditor
{
    public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext? context) => UITypeEditorEditStyle.Modal;
    public override object? EditValue(ITypeDescriptorContext? context, IServiceProvider provider, object? value)
        => Choose(document, Form.ActiveForm) ? document.Project.Metadata["music"]!["file"]!.GetValue<string>() : value;
    internal static bool Choose(MapDocument document, IWin32Window? owner)
    {
        string current = document.Project.Metadata["music"]?["file"]?.GetValue<string>() ?? "";
        using var picker = new MusicPickerForm(MusicPickerForm.SoundRoot(document.FilePath), current);
        if (picker.ShowDialog(owner) != DialogResult.OK || picker.SelectedTrack == null) return false;
        AudioLibrary.ApplyMusic(document, picker.SelectedTrack); return true;
    }
}
