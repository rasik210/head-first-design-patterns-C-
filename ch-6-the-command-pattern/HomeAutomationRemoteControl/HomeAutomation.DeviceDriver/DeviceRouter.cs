using HomeAutomation.DeviceDriver.Commands;
using HomeAutomation.Common;

namespace HomeAutomation.DeviceDriver
{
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

        public void UndoLastCommand()
        {
            if (LastDeviceAction == DeviceAction.ON)
                RouteDeviceCommand(LastDeviceType, DeviceAction.OFF);
            else
                RouteDeviceCommand(LastDeviceType, DeviceAction.ON);
        }
    }
}