using HomeAutomationRemoteControl.Devices;

namespace HomeAutomationRemoteControl
{
    internal class DeviceOrchestrator
    {
        internal void OperateDevice(Common.DeviceType deviceType, Common.DeviceAction deviceAction)
        {
            switch (deviceType)
            {
                case Common.DeviceType.ApplianceControl:
                    var applianceControl = new ApplianceControl();
                    if (deviceAction == Common.DeviceAction.ON)
                    {
                        applianceControl.On();
                    }
                    else
                    {
                        applianceControl.Off();
                    }
                    break;
            }
        }
    }
}