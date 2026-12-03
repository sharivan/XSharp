namespace XSharp.Engine.Input;

public interface ICapabilities
{
    public int PointOfViewCount => 0;
    public int ButtonCount
    {
        get;
    }
}
