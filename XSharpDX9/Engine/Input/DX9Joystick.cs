using SharpDX.DirectInput;

namespace XSharp.Engine.Input;

public class DX9Joystick(Joystick joystick) : IJoystick
{
    private Joystick joystick = joystick;
    private DX9Capabilities capabilities = null;
    private DX9JoystickState state = null;

    public ICapabilities Capabilities => GetCapabilities();

    public void Dispose()
    {
        joystick?.Dispose();
    }

    public IJoystickState GetCurrentState()
    {
        if (state == null)
        {
            state = new DX9JoystickState(joystick.GetCurrentState());
            return state;
        }

        var currState = joystick.GetCurrentState();
        if (state.state != currState)
            state.state = currState;

        return state;
    }

    public void Poll()
    {
        try
        {
            joystick.Poll();
        }
        catch (SharpDX.SharpDXException error) when (error.ResultCode == ResultCode.InputLost || error.ResultCode == ResultCode.NotAcquired)
        {
            joystick.Acquire();
            joystick.Poll();
        }
    }

    private DX9Capabilities GetCapabilities()
    {
        if (capabilities == null)
        {
            capabilities = new DX9Capabilities(joystick.Capabilities);
            return capabilities;
        }

        // Capabilities belong to this device instance; hotplug creates a new wrapper.
        return capabilities;
    }
}
