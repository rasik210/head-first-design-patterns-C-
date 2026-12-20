using HomeAutomation.Commander.Devices;
using HomeAutomation.Common;

namespace HomeAutomation.Commander
{
    public class DeviceCommander
    {
        enum CeilingLightState
        {
            ON,
            DIM,
            OFF
        }
        //Default ceiling state when system starts
        CeilingLightState ceilingLightState = CeilingLightState.OFF;
        public void SendCommand(DeviceType deviceType, DeviceAction deviceAction)
        {
            //command translation for hetrogeneous devices
            switch (deviceType)
            {
                case DeviceType.ApplianceControl:
                    if (deviceAction == DeviceAction.ON)
                    {
                        ApplianceControl.On();
                    }
                    else
                    {
                        ApplianceControl.Off();
                    }
                    break;
                case DeviceType.CeilingFan:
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
                    break;
                case DeviceType.CeilingLight:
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
                    break;
                case DeviceType.FaucetControl:
                    if (deviceAction == DeviceAction.ON)
                    {
                        FaucetControl.OpenValve(); 
                    }
                    else
                    {
                        FaucetControl.CloseValve();
                    }
                    break;
                case DeviceType.GarageDoor:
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
                    break;
            }
        }
    }
}