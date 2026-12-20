using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal class ApplianceControlCommand
    {
        #region inner classes
        class ApplianceControl
        {
            public static void On()
            {
                //hardware abstraction
            }

            public static void Off()
            {
                //hardware abstraction
            }
        }
        #endregion

        public static void SendCommand(DeviceAction deviceAction)
        {
            if (deviceAction == DeviceAction.ON)
                ApplianceControl.On();
            else
                ApplianceControl.Off();
        }
    }
}