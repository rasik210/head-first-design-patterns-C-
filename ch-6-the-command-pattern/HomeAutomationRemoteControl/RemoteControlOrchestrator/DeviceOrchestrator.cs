using HomeAutomation.Common;

namespace HomeAutomation.Orchestrator
{
    public class DeviceOrchestrator
    {
        readonly DeviceCommander deviceCommander = new DeviceCommander();
        public void OperateDevice(DeviceType deviceType, DeviceAction deviceAction)
        {
            deviceCommander.SendCommand(deviceType, deviceAction);
        }
    }
}