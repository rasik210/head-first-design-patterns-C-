using HomeAutomation.Commander.Devices;
using HomeAutomation.Common;

namespace HomeAutomation.Commander.Commands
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