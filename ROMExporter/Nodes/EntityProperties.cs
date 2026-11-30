namespace XSharp.Exporter.Map;

internal class EntityProperties(string className, dynamic properties)
{
    public string ClassName
    {
        get;
    } = className;

    public dynamic Properties
    {
        get;
    } = properties;
}