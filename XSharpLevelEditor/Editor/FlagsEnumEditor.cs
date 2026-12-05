using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.Windows.Forms.Design;

namespace XSharp.Editor;

/// <summary>Edits named flags without discarding unknown imported bits.</summary>
internal sealed class FlagsEnumEditor(Type enumType) : UITypeEditor
{
    public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext? context) => UITypeEditorEditStyle.DropDown;
    public override object? EditValue(ITypeDescriptorContext? context, IServiceProvider provider, object? value)
    {
        if (provider.GetService(typeof(IWindowsFormsEditorService)) is not IWindowsFormsEditorService editor) return value;
        using var choices = new FlagChoices(enumType, value);
        bool canceled = false;
        choices.KeyDown += (_, e) =>
        {
            if (e.KeyCode is not (Keys.Escape or Keys.Enter)) return;
            canceled = e.KeyCode == Keys.Escape;
            e.Handled = e.SuppressKeyPress = true;
            editor.CloseDropDown();
        };
        editor.DropDownControl(choices);
        return canceled || !choices.HasChanges ? value : choices.Value;
    }

    internal sealed class FlagChoices : CheckedListBox
    {
        private readonly Type type;
        private readonly ulong[] options;
        private ulong bits;
        private readonly ulong initialBits;
        private bool updating;
        internal object Value => Enum.ToObject(type, bits);
        internal bool HasChanges => bits != initialBits;
        protected override bool IsInputKey(Keys keyData)
            => (keyData & Keys.KeyCode) is Keys.Escape or Keys.Enter || base.IsInputKey(keyData);
        internal FlagChoices(Type type, object? value)
        {
            this.type = type;
            bits = value == null ? 0 : Bits(value);
            initialBits = bits;
            string[] names = Enum.GetNames(type);
            options = names.Select(name => Bits(Enum.Parse(type, name))).ToArray();
            CheckOnClick = true;
            BorderStyle = BorderStyle.None;
            HorizontalScrollbar = true;
            Size = new(DropDownSizing.Width(Font, names, 38), System.Math.Min(240, System.Math.Max(ItemHeight, names.Length * ItemHeight + 4)));
            HorizontalExtent = names.Select(name => TextRenderer.MeasureText(name, Font).Width + 28).DefaultIfEmpty(80).Max();
            for (int i = 0; i < names.Length; i++) Items.Add(names[i], Matches(options[i]));
            ItemCheck += ChangeFlag;
        }
        private bool Matches(ulong option) => option == 0 ? bits == 0 : (bits & option) == option;
        private static ulong Bits(object value)
        {
            Type underlying = Enum.GetUnderlyingType(value.GetType());
            return underlying == typeof(sbyte) || underlying == typeof(short) || underlying == typeof(int) || underlying == typeof(long)
                ? unchecked((ulong)Convert.ToInt64(value, CultureInfo.InvariantCulture)) : Convert.ToUInt64(value, CultureInfo.InvariantCulture);
        }
        private void ChangeFlag(object? sender, ItemCheckEventArgs e)
        {
            if (updating) return;
            ulong option = options[e.Index];
            if (option == 0 && e.NewValue == CheckState.Checked) bits = 0;
            else if (option != 0) bits = e.NewValue == CheckState.Checked ? bits | option : bits & ~option;
            updating = true;
            try
            {
                for (int i = 0; i < options.Length; i++)
                    if (i != e.Index) SetItemChecked(i, Matches(options[i]));
                e.NewValue = Matches(option) ? CheckState.Checked : CheckState.Unchecked;
            }
            finally { updating = false; }
        }
    }
}
