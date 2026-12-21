using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal class CeilingFanCommand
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

        public void Execute(DeviceAction deviceAction)
        {
            if (deviceAction == DeviceAction.ON)
            {
                CeilingFan.High();
            }
            else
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
        }
    }
}