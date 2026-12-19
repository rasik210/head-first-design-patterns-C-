using HomeAutomation.Common;
using HomeAutomation.Orchestrator.Devices;

namespace HomeAutomation.Orchestrator
{
    internal class DeviceCommander
    {
        public static void SendCommand(DeviceType deviceType, DeviceAction deviceAction)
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
            }
        }
    }
}