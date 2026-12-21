namespace XSharp.Engine.Entities.Objects;

/// <summary>Optional vehicle support for lifts that resolve the pilot and vehicle separately.</summary>
public interface ILiftVehicle : IPlayerVehicle
{
    bool AcceptsLiftContact { get; }
    void OnLiftContact(VerticalLift lift);
}
