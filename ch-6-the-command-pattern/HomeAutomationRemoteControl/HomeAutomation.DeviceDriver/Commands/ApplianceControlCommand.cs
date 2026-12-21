using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal class ApplianceControlCommand
    {
        #region inner classes
        //Command pattern: Receiver class for the appliance control device.
        class ApplianceControl
        {
            public static void On()
            {
                // real hardware command abstraction
            }

            public static void Off()
            {
                // real hardware command abstraction
            }
        }
        #endregion

        public void Execute(DeviceAction deviceAction)
        {
            if (deviceAction == DeviceAction.ON)
                ApplianceControl.On();
            else
                ApplianceControl.Off();
        }
    }
}