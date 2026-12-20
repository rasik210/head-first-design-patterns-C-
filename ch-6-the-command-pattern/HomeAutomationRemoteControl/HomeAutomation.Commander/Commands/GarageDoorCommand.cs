using HomeAutomation.Commander.Devices;
using HomeAutomation.Common;

namespace HomeAutomation.Commander.Commands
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