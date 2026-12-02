using System.ComponentModel;
using System.Drawing.Design;
using XSharp.LevelEditing;

namespace XSharp.Editor;

/// <summary>The property ellipsis and menu use the same asset picker and undoable command.</summary>
internal sealed class MusicAssetEditor(MapDocument document) : UITypeEditor
{
    public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext? context)
    {
        return UITypeEditorEditStyle.Modal;
    }

    public override object? EditValue(ITypeDescriptorContext? context, IServiceProvider provider, object? value)
    {
        return Choose(document, Form.ActiveForm) ? document.Project.Metadata["music"]!["file"]!.GetValue<string>() : value;
    }

    internal static bool Choose(MapDocument document, IWin32Window? owner)
    {
        string current = document.Project.Metadata["music"]?["file"]?.GetValue<string>() ?? "";
        var selected = AudioAssetPicker.Choose(document, current, owner, "Choose level music");
        if (selected == null)
            return false;
        AudioLibrary.ApplyMusic(document, selected);
        return true;
    }
}

internal static class AudioAssetPicker
{
    internal static AudioLibraryEntry? Choose(MapDocument document, string current, IWin32Window? owner, string title, string? category = null)
    {
        using var picker = new MusicPickerForm(MusicPickerForm.SoundRoot(document.FilePath), current, category) { Text = title };
        return picker.ShowDialog(owner) == DialogResult.OK ? picker.SelectedTrack : null;
    }
}

internal sealed class EntityAudioAssetEditor(MapDocument document) : UITypeEditor
{
    public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext? context)
    {
        return UITypeEditorEditStyle.Modal;
    }

    public override object? EditValue(ITypeDescriptorContext? context, IServiceProvider provider, object? value)
    {
        return AudioAssetPicker.Choose(document, value?.ToString() ?? "", Form.ActiveForm, "Choose entity audio asset", "All audio")?.RelativePath ?? value;
    }
}
