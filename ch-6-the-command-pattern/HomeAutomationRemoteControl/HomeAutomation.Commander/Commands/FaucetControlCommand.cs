using HomeAutomation.DeviceDriver.Devices;
using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal class FaucetControlCommand
    {
        public static void SendCommand(DeviceAction deviceAction)
        {
            if (deviceAction == DeviceAction.ON)
                FaucetControl.OpenValve();
            else
                FaucetControl.CloseValve();
        }
    }
}