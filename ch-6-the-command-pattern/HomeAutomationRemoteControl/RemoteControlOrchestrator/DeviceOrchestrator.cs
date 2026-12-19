using HomeAutomation.Common;
using HomeAutomation.Commander;

namespace HomeAutomation.Orchestrator
{
    public class DeviceOrchestrator
    {
        readonly DeviceCommander deviceCommander = new();
        public void OperateDevice(DeviceType deviceType, DeviceAction deviceAction)
        {
            deviceCommander.SendCommand(deviceType, deviceAction);
        }
    }
}