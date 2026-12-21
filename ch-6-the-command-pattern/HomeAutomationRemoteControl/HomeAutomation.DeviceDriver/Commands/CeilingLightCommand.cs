using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal class CeilingLightCommand : ICommand
    {
        enum CeilingLightState
        {
            ON,
            DIM,
            OFF
        }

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
        //Default ceiling state when system starts
        CeilingLightState ceilingLightState = CeilingLightState.OFF;
        public void Execute(DeviceAction deviceAction)
        {
            /*CeilingLight does not have GetLightState()
                    as a result, we're maintaining it in DeviceOrchestrator itself */
            switch (deviceAction)
            {
                case DeviceAction.ON:
                    CeilingLight.On();
                    ceilingLightState = CeilingLightState.ON;
                    break;
                case DeviceAction.OFF:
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
                    break;
            }
        }
    }
}