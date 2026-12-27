using System.ComponentModel;
using XSharp.LevelEditing;

namespace XSharp.Editor;

internal partial class RenameEntityForm : Form
{
    public RenameEntityForm()
    {
        InitializeComponent();
    }

    internal RenameEntityForm(EntityRenamePlan plan) : this()
    {
        oldName.Text = plan.CurrentName.Length == 0 ? "(unnamed)" : plan.CurrentName;
        var rows = plan.References;
        references.CellValueNeeded += (_, e) =>
        {
            if (e.RowIndex < 0 || e.RowIndex >= rows.Count) return;
            var row = rows[e.RowIndex];
            e.Value = e.ColumnIndex switch
            {
                0 => row.Source,
                1 => Description(row.Kind),
                2 => row.Member,
                _ => row.Value
            };
        };
        references.RowCount = rows.Count;
        summary.Text = rows.Count == 0 ? "No exact references to update." :
            string.Join("    ·    ", rows.GroupBy(r => r.Kind).OrderBy(g => g.Key)
                .Select(g => Count(g.Count(), Description(g.Key).ToLowerInvariant())));
        details.Text = "Scripts, free text and wildcard expressions stay unchanged.";
        if (plan.WildcardCount != 0) details.Text += $" Checked {Count(plan.WildcardCount, "wildcard")}.";
        if (plan.UnverifiedParameterCount != 0)
            details.Text += $" Review {Count(plan.UnverifiedParameterCount, "matching text parameter")} separately.";

        void PreviewName()
        {
            string? reason = plan.Validate(NewName);
            accept.Enabled = reason == null;
            status.ForeColor = reason == null || NewName == plan.CurrentName || SystemInformation.HighContrast
                ? SystemColors.ControlText : Color.Firebrick;
            status.Text = reason ?? "The rename and all listed references can be undone together.";
        }
        newName.TextChanged += (_, _) => PreviewName();
        NewName = plan.CurrentName;
        PreviewName();
        Shown += (_, _) => { newName.Focus(); newName.SelectAll(); };
    }

    private static string Description(EntityReferenceKind kind) => kind switch
    {
        EntityReferenceKind.OutputTarget => "Output target",
        EntityReferenceKind.InputParameter => "Input parameter",
        EntityReferenceKind.Parent => "Parent link",
        EntityReferenceKind.MemberList => "Camera group",
        _ => "Entity property"
    };

    private static string Count(int count, string label) =>
        $"{count} {(count == 1 ? label : label == "entity property" ? "entity properties" : label + "s")}";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal string NewName { get => newName.Text; set => newName.Text = value; }
    internal bool CanRename => accept.Enabled;
    internal int ReferenceCount => references.RowCount;
}
