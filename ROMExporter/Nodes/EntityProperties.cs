namespace XSharp.Exporter.Map;

internal class EntityProperties(string className, dynamic properties)
{
    public string ClassName
    {
        get;
    } = className;

    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public object[] Outputs { get; set; }

    public dynamic Properties
    {
        get;
    } = properties;
}