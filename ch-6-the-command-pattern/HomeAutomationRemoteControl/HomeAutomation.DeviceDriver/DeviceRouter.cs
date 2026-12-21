using HomeAutomation.DeviceDriver.Commands;
using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver
{
    //Command pattern: This class is playing invoker's role.
    public class DeviceRouter
    {
        #region member variables

        #region immutable members
        // TODO: Move command instantiation to a factory or a dependency injection (DI) container.
        readonly ICommand applianceControlCommand = new ApplianceControlCommand();
        readonly ICommand ceilingFanCommand = new CeilingFanCommand();
        readonly ICommand ceilingLightCommand = new CeilingLightCommand();
        readonly ICommand faucetControlCommand = new FaucetControlCommand();
        readonly ICommand garageDoorCommand = new GarageDoorCommand();
        readonly ICommand gardenLightCommand = new GardenLightCommand();
        readonly ICommand hotTubCommand = new HotTubCommand();
        #endregion

        #endregion

        public void RouteDeviceCommand(DeviceType deviceType, DeviceAction deviceAction)
        {
            switch (deviceType)
            {
                case DeviceType.ApplianceControl:
                    applianceControlCommand.Execute(deviceAction);
                    break;
                case DeviceType.CeilingFan:
                    ceilingFanCommand.Execute(deviceAction);
                    break;
                case DeviceType.CeilingLight:
                    ceilingLightCommand.Execute(deviceAction);
                    break;
                case DeviceType.FaucetControl:
                    faucetControlCommand.Execute(deviceAction);
                    break;
                case DeviceType.GarageDoor:
                    garageDoorCommand.Execute(deviceAction);
                    break;
                case DeviceType.GardenLight:
                    gardenLightCommand.Execute(deviceAction);
                    break;
                case DeviceType.HotTub:
                    hotTubCommand.Execute(deviceAction);
                    break;
            }
        }
    }
}