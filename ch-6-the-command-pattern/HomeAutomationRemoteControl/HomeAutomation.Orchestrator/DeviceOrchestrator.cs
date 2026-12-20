using HomeAutomation.Common;
using HomeAutomation.DeviceDriver;

namespace HomeAutomation.Orchestrator
{
    public class DeviceOrchestrator
    {
        readonly DeviceRouter deviceRouter = new();
        public void OperateDevice(DeviceType deviceType, DeviceAction deviceAction)
        {
            deviceRouter.RouteDeviceCommand(deviceType, deviceAction);
        }

        public void UndoLastOperation()
        {
            deviceRouter.UndoLastCommand();
        }
    }
}