using HomeAutomation.Orchestrator.Devices;
using HomeAutomation.Common;

namespace HomeAutomation.Orchestrator
{
    public class DeviceOrchestrator
    {
        public void OperateDevice(DeviceType deviceType, DeviceAction deviceAction)
        {
            switch (deviceType)
            {
                case DeviceType.ApplianceControl:
                    var applianceControl = new ApplianceControl();
                    if (deviceAction == DeviceAction.ON)
                    {
                        applianceControl.On();
                    }
                    else
                    {
                        applianceControl.Off();
                    }
                    break;
                case DeviceType.CeilingFan:
                    var ceilingFan = new CeilingFan();
                    if (deviceAction == DeviceAction.ON)
                    {
                        ceilingFan.High();
                    }
                    else
                    {
                        switch (ceilingFan.GetSpeed())
                        {
                            case CeilingFanSpeed.High:
                                ceilingFan.Medium();
                                break;
                            case CeilingFanSpeed.Medium:
                                ceilingFan.Low();
                                break;
                            case CeilingFanSpeed.Low:
                                ceilingFan.Off();
                                break;
                        }
                    }
                    break;
            }
        }
    }
}