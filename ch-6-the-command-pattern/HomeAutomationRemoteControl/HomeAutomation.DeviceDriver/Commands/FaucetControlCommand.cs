using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal class FaucetControlCommand : ICommand
    {
        #region inner clases
        //Command pattern: Receiver class for the faucet control device.
        class FaucetControl
        {
            public static void OpenValve()
            {
                // real hardware command abstraction
            }

            public static void CloseValve()
            {
                // real hardware command abstraction
            }
        }
        #endregion

        #region APIs
        public void Execute(DeviceAction deviceAction)
        {
            if (deviceAction == DeviceAction.ON)
                FaucetControl.OpenValve();
            else
                FaucetControl.CloseValve();
        }
        #endregion

        // TODO: undo operation
    }
}