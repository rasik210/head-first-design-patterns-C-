using HomeAutomation.DeviceDriver.Devices;
using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal class ApplianceControlCommand
    {
        public static void SendCommand(DeviceAction deviceAction)
        {
            if (deviceAction == DeviceAction.ON)
                ApplianceControl.On();
            else
                ApplianceControl.Off();
        }
    }
}