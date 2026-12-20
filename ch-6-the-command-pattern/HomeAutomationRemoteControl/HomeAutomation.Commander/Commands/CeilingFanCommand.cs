using HomeAutomation.DeviceDriver.Devices;
using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal class CeilingFanCommand
    {
        public static void SendCommand(DeviceAction deviceAction)
        {
            if (deviceAction == DeviceAction.ON)
            {
                CeilingFan.High();
            }
            else
            {
                switch (CeilingFan.GetSpeed())
                {
                    case CeilingFanSpeed.High:
                        CeilingFan.Medium();
                        break;
                    case CeilingFanSpeed.Medium:
                        CeilingFan.Low();
                        break;
                    case CeilingFanSpeed.Low:
                        CeilingFan.Off();
                        break;
                }
            }
        }
    }
}