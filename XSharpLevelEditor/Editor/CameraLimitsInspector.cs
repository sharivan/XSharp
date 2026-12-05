using System.ComponentModel;
using XSharp.LevelEditing;

namespace XSharp.Editor;

[TypeConverter(typeof(ExpandableObjectConverter))]
internal sealed class CameraLimitsInspector(MapDocument document, Guid trigger, CameraPreview preview) : CustomTypeDescriptor
{
    private readonly MapDocument document = document;
    private readonly Guid trigger = trigger;
    private readonly CameraPreview preview = preview;
    public override string ToString() => "Camera world limits (minimum: viewport size)";
    public override object GetPropertyOwner(PropertyDescriptor? pd) => this;
    public override PropertyDescriptorCollection GetProperties() => GetProperties([]);
    public override PropertyDescriptorCollection GetProperties(Attribute[]? attributes) => new(new[] { "X", "Y", "Width", "Height" }.Select(name => (PropertyDescriptor)new Field(this, name)).ToArray());
    private CameraRegion Region => this.preview.SelectedLock(this.document.Project, this.document.Project.Entities.Single(e => e.Id == this.trigger));
    private sealed class Field(CameraLimitsInspector owner, string name) : PropertyDescriptor(name, [new RefreshPropertiesAttribute(RefreshProperties.All), new DescriptionAttribute("Camera world limits. Width and height are clamped to the preview viewport. The trigger activation bounds are independent.")])
    {
        public override Type ComponentType => typeof(CameraLimitsInspector);
        public override Type PropertyType => typeof(double);
        public override bool IsReadOnly => false;
        public override bool CanResetValue(object component) => false;
        public override bool ShouldSerializeValue(object component) => false;
        public override void ResetValue(object component) { }
        public override object GetValue(object? component) => Name switch { "X" => owner.Region.X, "Y" => owner.Region.Y, "Width" => owner.Region.Width, _ => owner.Region.Height };
        public override void SetValue(object? component, object? value)
        {
            double number = Convert.ToDouble(value, System.Globalization.CultureInfo.InvariantCulture);
            if (!double.IsFinite(number)) throw new InvalidDataException("A finite camera limit is required.");
            var region = owner.Region;
            region = Name switch { "X" => region with { X = number }, "Y" => region with { Y = number }, "Width" => region with { Width = number }, _ => region with { Height = number } };
            LevelSettingsEditor.SetCameraLimits(owner.document, owner.trigger, region, owner.preview.Width, owner.preview.Height);
            OnValueChanged(component, EventArgs.Empty);
        }
    }
}
