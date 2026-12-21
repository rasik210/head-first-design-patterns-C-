using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal class CeilingFanCommand : ICommand
    {
        #region inner classes
        //Command pattern: Receiver class for the ceiling fan device.
        class CeilingFan
        {
            public static void High()
            {
                // real hardware command abstraction
            }

            public static void Low()
            {
                // real hardware abstraction
            }

            public static void Medium()
            {
                // real hardware abstraction
            }

            public static void Off()
            {
                //real hardware abstraction
            }

            public static CeilingFanSpeed GetSpeed()
            {
                return CeilingFanSpeed.High;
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

        private static void TurnOn()
        {
            CeilingFan.High();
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