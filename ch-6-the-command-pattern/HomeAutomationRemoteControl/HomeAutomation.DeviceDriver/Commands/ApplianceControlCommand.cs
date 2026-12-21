using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal class ApplianceControlCommand : ICommand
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
                    TurnOn();
                    break;
                case DeviceAction.OFF:
                    TurnOff();
                    break;
                case DeviceAction.UNDO:
                    Undo();
                    break;
            }
        }
        #endregion

        #region private methods
        private static void TurnOff()
        {
            ApplianceControl.Off();
        }

        private static void TurnOn()
        {
            ApplianceControl.On();
        }

        private void Undo()
        {
            if (LastDeviceAction == DeviceAction.ON)
                TurnOff();
            else
                TurnOn();
        }
        #endregion
    }
}