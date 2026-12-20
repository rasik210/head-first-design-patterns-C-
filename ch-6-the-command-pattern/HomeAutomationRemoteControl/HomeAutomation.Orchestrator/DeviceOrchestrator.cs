using HomeAutomation.Common;
using HomeAutomation.DeviceDriver;

namespace HomeAutomation.Orchestrator
{
    public class DeviceOrchestrator
    {
        readonly DeviceRouter deviceCommander = new();
        public void OperateDevice(DeviceType deviceType, DeviceAction deviceAction)
        {
            deviceCommander.Execute(deviceType, deviceAction);
        }
    }
}