using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal class FaucetControlCommand
    {
        #region inner clases
        class FaucetControl
        {
            public static void OpenValve()
            {
                //real hardware abstraction
            }

            public static void CloseValve()
            {
                //real hardware abstraction
            }
        }
        #endregion
        public static void SendCommand(DeviceAction deviceAction)
        {
            if (deviceAction == DeviceAction.ON)
                FaucetControl.OpenValve();
            else
                FaucetControl.CloseValve();
        }
    }
}