using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver.Commands
{
    internal interface ICommand
    {
        public void Execute(DeviceAction deviceAction);
    }
}