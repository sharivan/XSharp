using System;
using System.Collections.Generic;
using System.Linq;
using SharpDX.DirectInput;

namespace XSharp.Engine.Input;

/// <summary>Shared by the DX9 and SDL hosts. Installed-but-absent devices are excluded.</summary>
public sealed class DirectInputJoystickProvider(DirectInput directInput) : IJoystickProvider
{
    public IReadOnlyList<JoystickDevice> GetDevices() => directInput
        .GetDevices(DeviceClass.GameControl, DeviceEnumerationFlags.AttachedOnly)
        .OrderBy(device => device.Type == DeviceType.Gamepad ? 0 : 1)
        .ThenBy(device => device.InstanceName, StringComparer.Ordinal)
        .ThenBy(device => device.InstanceGuid)
        .Select(device => new JoystickDevice(device.InstanceGuid.ToString("N"), device.InstanceName)).ToArray();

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
