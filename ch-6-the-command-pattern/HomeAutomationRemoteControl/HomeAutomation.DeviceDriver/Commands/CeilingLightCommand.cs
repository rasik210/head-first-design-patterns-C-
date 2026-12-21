using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal class CeilingLightCommand : ICommand
    {
        #region inner enums
        enum CeilingLightState
        {
            ON,
            DIM,
            OFF
        }
        #endregion

        #region inner classes
        //Command pattern: Receiver class for the ceiling light device.
        class CeilingLight
        {
            public static void On()
            {
                // real hardware command abstraction
            }

            public static void Off()
            {
                // real hardware command abstraction
            }
            public static void Dim()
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
        //Default ceiling light state when system starts
        CeilingLightState ceilingLightState = CeilingLightState.OFF;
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
        private void TurnOff()
        {
            if (ceilingLightState == CeilingLightState.ON)
            {
                CeilingLight.Dim();
                ceilingLightState = CeilingLightState.DIM;
            }
            else
            {
                CeilingLight.Off();
                ceilingLightState = CeilingLightState.OFF;
            }
        }

        private void TurnOn()
        {
            CeilingLight.On();
            ceilingLightState = CeilingLightState.ON;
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