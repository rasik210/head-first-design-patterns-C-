using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal class HotTubCommand : ICommand
    {
        #region inner classes
        //Command pattern: Receiver class for the hot tub device.
        internal class HotTub
        {
            public static void JetOn()
            {
                // real hardware command abstraction
            }

            public static void JetOff()
            {
                // real hardware command abstraction
            }

            public static void Circulate()
            {
                // real hardware command abstraction
            }

            public static void SetTemperature()
            {
                // real hardware command abstraction
            }
        }
        #endregion

        #region APIs
        public void Execute(DeviceAction deviceAction)
        {
            if (deviceAction == DeviceAction.ON)
            {
                HotTub.JetOn();
                HotTub.SetTemperature();
            }
            else
            {
                HotTub.Circulate();
                HotTub.JetOff();
            }
        }
        #endregion

        // TODO: undo operation
    }
}