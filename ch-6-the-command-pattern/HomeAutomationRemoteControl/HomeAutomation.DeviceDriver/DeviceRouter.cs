using HomeAutomation.DeviceDriver.Commands;
using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver
{
    //Command pattern: This class is playing invoker's role.
    public class DeviceRouter
    {
        #region member variables

        #region immutable members
        readonly ApplianceControlCommand applianceControlCommand = new();
        readonly CeilingFanCommand ceilingFanCommand = new();
        readonly CeilingLightCommand ceilingLightCommand = new();
        readonly FaucetControlCommand faucetControlCommand = new();
        readonly GarageDoorCommand garageDoorCommand = new();
        readonly GardenLightCommand gardenLightCommand = new();
        readonly HotTubCommand hotTubCommand = new();
        #endregion

        DeviceAction lastDeviceAction;
        DeviceType lastDeviceType;
        #endregion

        #region class-level state
        DeviceType LastDeviceType { get => lastDeviceType; set => lastDeviceType = value; }
        DeviceAction LastDeviceAction { get => lastDeviceAction; set => lastDeviceAction = value; }
        #endregion

        public void RouteDeviceCommand(DeviceType deviceType, DeviceAction deviceAction)
        {
            LastDeviceAction = deviceAction;
            LastDeviceType = deviceType;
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

        public void UndoLastCommand()
        {
            if (LastDeviceAction == DeviceAction.ON)
                RouteDeviceCommand(LastDeviceType, DeviceAction.OFF);
            else
                RouteDeviceCommand(LastDeviceType, DeviceAction.ON);
        }
    }
}