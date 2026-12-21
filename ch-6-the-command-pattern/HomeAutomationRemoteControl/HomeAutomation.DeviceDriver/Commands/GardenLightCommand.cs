using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal class GardenLightCommand : ICommand
    {
        #region inner classes
        //Command pattern: Receiver class for the garden light device.
        internal class GardenLight
        {
            public static void SetDuskTime()
            {
                // real hardware command abstraction
            }

            public static void SetDawnTime()
            {
                // real hardware command abstraction
            }

            public static void ManualOn()
            {
                // real hardware command abstraction
            }

            public static void ManualOff()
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
                GardenLight.ManualOn();
            }
            else
            {
                GardenLight.ManualOff();
            }
        }
        #endregion

        // TODO: undo operation
    }
}