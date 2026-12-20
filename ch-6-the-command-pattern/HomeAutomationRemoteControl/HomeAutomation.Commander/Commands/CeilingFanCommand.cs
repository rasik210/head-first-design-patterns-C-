using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal class CeilingFanCommand
    {
        #region inner classes
        class CeilingFan
        {
            public static void High()
            {
                //hardware abstraction
            }

            public static void Low()
            {
                //hardware abstraction
            }

            public static void Medium()
            {
                //hardware abstraction
            }

            public static void Off()
            {
                //hardware abstraction
            }

            public static CeilingFanSpeed GetSpeed()
            {
                return CeilingFanSpeed.High;
            }
        }
        #endregion

        public static void SendCommand(DeviceAction deviceAction)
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