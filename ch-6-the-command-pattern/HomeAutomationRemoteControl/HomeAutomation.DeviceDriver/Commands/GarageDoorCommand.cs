using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal class GarageDoorCommand : ICommand
    {
        #region inner classes
        //Command pattern: Receiver class for the garage door device.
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

        #region APIs
        public void Execute(DeviceAction deviceAction)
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
        #endregion

        // TODO: undo operation
    }
}