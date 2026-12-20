using HomeAutomation.Commander.Devices;
using HomeAutomation.Common;

namespace HomeAutomation.Commander.Commands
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