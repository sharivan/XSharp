namespace XSharp.Editor;

/// <summary>Text-backed cell with a genuine editable drop-down; unknown names remain valid authored text.</summary>
internal sealed class InputChoiceCell : DataGridViewTextBoxCell
{
    public override Type EditType => typeof(InputChoiceControl);
    public override Type ValueType => typeof(string);
    public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle style)
    {
        base.InitializeEditingControl(rowIndex, initialFormattedValue, style);
        ((InputChoiceControl) DataGridView!.EditingControl).SetText(initialFormattedValue?.ToString() ?? "");
    }
}

internal sealed class InputChoiceControl : ComboBox, IDataGridViewEditingControl
{
    private DataGridView? grid;
    private int row;
    private bool changed, loading;
    public InputChoiceControl()
    {
        DropDownStyle = ComboBoxStyle.DropDown;
        AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        AutoCompleteSource = AutoCompleteSource.ListItems;
    }
    internal void SetText(string text)
    {
        loading = true;
        Text = text;
        loading = false;
    }
    internal void SetChoices(IEnumerable<string> values)
    {
        string text = Text;
        loading = true;
        Items.Clear();
        Items.AddRange(values.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(v => v).Cast<object>().ToArray());
        DropDownWidth = DropDownSizing.Width(Font, Items.Cast<string>());
        Text = text;
        loading = false;
    }
    object IDataGridViewEditingControl.EditingControlFormattedValue
    {
        get => Text; set => SetText(value?.ToString() ?? "");
    }
    int IDataGridViewEditingControl.EditingControlRowIndex
    {
        get => row; set => row = value;
    }
    bool IDataGridViewEditingControl.EditingControlValueChanged
    {
        get => changed; set => changed = value;
    }
    DataGridView? IDataGridViewEditingControl.EditingControlDataGridView
    {
        get => grid; set => grid = value;
    }
    bool IDataGridViewEditingControl.RepositionEditingControlOnValueChange => false;
    Cursor IDataGridViewEditingControl.EditingPanelCursor => Cursors.Default;
    object IDataGridViewEditingControl.GetEditingControlFormattedValue(DataGridViewDataErrorContexts context)
    {
        return Text;
    }

    void IDataGridViewEditingControl.ApplyCellStyleToEditingControl(DataGridViewCellStyle style)
    {
        Font = style.Font;
        ForeColor = style.ForeColor;
        BackColor = style.BackColor;
    }
    bool IDataGridViewEditingControl.EditingControlWantsInputKey(Keys key, bool gridWantsKey)
    {
        return (key & Keys.KeyCode) switch
        {
            Keys.Left or Keys.Right or Keys.Up or Keys.Down or Keys.Home or Keys.End or Keys.PageUp or Keys.PageDown => true,
            Keys.Enter when DroppedDown => true,
            _ => !gridWantsKey
        };
    }

    void IDataGridViewEditingControl.PrepareEditingControlForEdit(bool selectAll)
    {
        if (selectAll)
            SelectAll();
    }
    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        if (!loading && grid != null)
        {
            changed = true;
            grid.NotifyCurrentCellDirty(true);
        }
    }
}
