using SharpDX.DirectInput;

namespace XSharp.Engine.Input;

/// <summary>Shared by the DX9 and SDL hosts. Installed-but-absent devices are excluded.</summary>
public sealed class DirectInputJoystickProvider(DirectInput directInput) : IJoystickProvider
{
    public IReadOnlyList<JoystickDevice> GetDevices()
    {
        return directInput
        .GetDevices(DeviceClass.GameControl, DeviceEnumerationFlags.AttachedOnly)
        .OrderBy(device => device.Type == DeviceType.Gamepad ? 0 : 1)
        .ThenBy(device => device.InstanceName, StringComparer.Ordinal)
        .ThenBy(device => device.InstanceGuid)
        .Select(device =>
        {
            // DirectInput encodes the HID VID/PID in the first DWORD of ProductGuid.
            byte[] product = device.ProductGuid.ToByteArray();
            return new JoystickDevice(device.InstanceGuid.ToString("N"), device.InstanceName,
                BitConverter.ToUInt16(product, 0), BitConverter.ToUInt16(product, 2));
        }).ToArray();
    }

    public IJoystick Open(JoystickDevice device)
    {
        var joystick = new Joystick(directInput, Guid.Parse(device.Id));
        try
        {
            joystick.Properties.BufferSize = 2048;
            joystick.Acquire();
            return new DX9Joystick(joystick);
        }
        catch { joystick.Dispose(); throw; }
    }
}
