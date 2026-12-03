using System.Collections.Generic;

namespace XSharp.Engine.Input;

/// <summary>Host device identity. It is not part of a simulation save or movie.</summary>
public sealed record JoystickDevice(string Id, string Name, ushort VendorId = 0, ushort ProductId = 0);

/// <summary>Enumerates attached controllers without acquiring every device.</summary>
public interface IJoystickProvider
{
    IReadOnlyList<JoystickDevice> GetDevices();
    IJoystick Open(JoystickDevice device);
}
