using HomeAutomation.Commander.Commands;
using HomeAutomation.Common;

namespace HomeAutomation.Commander
{
    public class DeviceCommander
    {
        readonly CeilingLightCommand ceilingLightCommand = new ();
        public void Execute(DeviceType deviceType, DeviceAction deviceAction)
        {
            //command translation for heterogeneous devices
            switch (deviceType)
            {
                case DeviceType.ApplianceControl:
                    ApplianceControlCommand.SendCommand(deviceAction);
                    break;
                case DeviceType.CeilingFan:
                    CeilingFanCommand.SendCommand(deviceAction);
                    break;
                case DeviceType.CeilingLight:
                    ceilingLightCommand.SendCommand(deviceAction);
                    break;
                case DeviceType.FaucetControl:
                    FaucetControlCommand.SendCommand(deviceAction);
                    break;
                case DeviceType.GarageDoor:
                    GarageDoorCommand.SendCommand(deviceAction);
                    break;
            }
        }
    }
}