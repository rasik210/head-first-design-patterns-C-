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

        #region member variables

        DeviceAction lastDeviceAction;
        #endregion

        #region class-level state
        DeviceAction LastDeviceAction { get => lastDeviceAction; set => lastDeviceAction = value; }
        #endregion

        #region APIs

        public void Execute(DeviceAction deviceAction)
        {
            if (deviceAction != DeviceAction.UNDO)
                lastDeviceAction = deviceAction; // save last action state

            switch (deviceAction)
            {
                case DeviceAction.ON:
                    ApplianceControl.On();
                    break;
                case DeviceAction.OFF:
                    ApplianceControl.Off();
                    break;
                case DeviceAction.UNDO:
                    Undo();
                    break;
            }
        }
        #endregion

        #region private methods

        private void Undo()
        {
            if (LastDeviceAction == DeviceAction.ON)
                ApplianceControl.Off();
            else
                ApplianceControl.On();
        }
        #endregion
    }
}