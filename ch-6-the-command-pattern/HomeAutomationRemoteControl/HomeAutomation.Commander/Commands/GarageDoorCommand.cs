using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal class GarageDoorCommand
    {
        #region inner classes
        class GarageDoor
        {
            public static void Up()
            {
                // real hardware command abstraction
            }

            public static void Down()
            {
                // real hardware command abstraction
            }

            public static void Stop()
            {
                // real hardware command abstraction
            }

            public static void LightOn()
            {
                // real hardware command abstraction
            }

            public static void LightOff()
            {

            }
        }
        #endregion

        public void SendCommand(DeviceAction deviceAction)
        {
            if (deviceAction == DeviceAction.ON)
            {
                for (int i = 0; i < 3; i++)
                {
                    GarageDoor.Up();
                }
                GarageDoor.Stop();
                GarageDoor.LightOn();
            }
            else
            {
                GarageDoor.LightOff();
                for (int i = 0; i < 3; i++)
                {
                    GarageDoor.Down();
                }
                GarageDoor.Stop();
            }
        }
    }
}