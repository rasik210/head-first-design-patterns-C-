using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal class HotTubCommand
    {
        #region inner classes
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

        public void SendCommand(DeviceAction deviceAction)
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
    }
}