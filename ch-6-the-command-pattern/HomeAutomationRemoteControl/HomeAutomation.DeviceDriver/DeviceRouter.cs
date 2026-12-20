using HomeAutomation.DeviceDriver.Commands;
using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver
{
    public class DeviceRouter
    {
        readonly ApplianceControlCommand applianceControlCommand = new ();
        readonly CeilingFanCommand ceilingFanCommand = new ();
        readonly CeilingLightCommand ceilingLightCommand = new ();
        readonly FaucetControlCommand faucetControlCommand = new ();
        readonly GarageDoorCommand garageDoorCommand = new ();
        readonly GardenLightCommand gardenLightCommand = new ();
        readonly HotTubCommand hotTubCommand = new ();
        public void RouteDeviceCommand(DeviceType deviceType, DeviceAction deviceAction)
        {
            switch (deviceType)
            {
                case DeviceType.ApplianceControl:
                    applianceControlCommand.SendCommand(deviceAction);
                    break;
                case DeviceType.CeilingFan:
                    ceilingFanCommand.SendCommand(deviceAction);
                    break;
                case DeviceType.CeilingLight:
                    ceilingLightCommand.SendCommand(deviceAction);
                    break;
                case DeviceType.FaucetControl:
                    faucetControlCommand.SendCommand(deviceAction);
                    break;
                case DeviceType.GarageDoor:
                    garageDoorCommand.SendCommand(deviceAction);
                    break;
                case DeviceType.GardenLight:
                    gardenLightCommand.SendCommand(deviceAction);
                    break;
                case DeviceType.HotTub:
                    hotTubCommand.SendCommand(deviceAction);
                    break;
            }
        }
    }
}