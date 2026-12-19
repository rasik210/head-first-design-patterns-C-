using HomeAutomation.Common;

namespace HomeAutomation.Orchestrator
{
    public class DeviceOrchestrator
    {
        public static void OperateDevice(DeviceType deviceType, DeviceAction deviceAction)
        {
            DeviceCommander.SendCommand(deviceType, deviceAction);
        }
    }
}