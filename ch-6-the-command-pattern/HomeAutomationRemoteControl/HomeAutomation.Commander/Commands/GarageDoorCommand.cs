using HomeAutomation.DeviceDriver.Devices;
using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal class GarageDoorCommand
    {
        public static void SendCommand(DeviceAction deviceAction)
        {
            if (deviceAction == DeviceAction.ON)
            {
                for (int i = 0; i < 3; i++)
                {
                    GarageDoor.Up();
                }
                GarageDoor.Stop();
                GarageDoor.LightOn();
            }
            else
            {
                GarageDoor.LightOff();
                for (int i = 0; i < 3; i++)
                {
                    GarageDoor.Down();
                }
                GarageDoor.Stop();
            }
        }
    }
}