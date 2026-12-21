using HomeAutomation.Common;
using HomeAutomation.Orchestrator;

namespace HomeAutomation.RemoteControl
{
    public partial class FrmRemote : Form
    {
        #region member variables
        #region immutable members
        readonly DeviceOrchestrator deviceOrchestrator = new();
        #endregion
        DeviceType lastDeviceType;
        #endregion

        #region class-level state
        DeviceType LastDeviceType { get => lastDeviceType; set => lastDeviceType = value; }
        #endregion


        #region constructor
        public FrmRemote()
        {
            InitializeComponent();
        }
        #endregion

        private void BtnRow1On_Click(object sender, EventArgs e)
        {
            LastDeviceType = DeviceType.ApplianceControl;
            deviceOrchestrator.OperateDevice(Common.DeviceType.ApplianceControl, Common.DeviceAction.ON);
        }

        private void BtnRow1Off_Click(object sender, EventArgs e)
        {
            LastDeviceType = DeviceType.ApplianceControl;
            deviceOrchestrator.OperateDevice(Common.DeviceType.ApplianceControl, Common.DeviceAction.OFF);
        }

        private void BtnRow2On_Click(object sender, EventArgs e)
        {
            LastDeviceType = DeviceType.CeilingFan;
            deviceOrchestrator.OperateDevice(Common.DeviceType.CeilingFan, Common.DeviceAction.ON);
        }

        private void BtnRow2Off_Click(object sender, EventArgs e)
        {
            LastDeviceType = DeviceType.CeilingFan;
            deviceOrchestrator.OperateDevice(Common.DeviceType.CeilingFan, Common.DeviceAction.OFF);
        }

        private void BtnRow3On_Click(object sender, EventArgs e)
        {
            LastDeviceType = DeviceType.CeilingLight;
            deviceOrchestrator.OperateDevice(Common.DeviceType.CeilingLight, Common.DeviceAction.ON);
        }

        private void BtnRow3Off_Click(object sender, EventArgs e)
        {
            LastDeviceType = DeviceType.CeilingLight;
            deviceOrchestrator.OperateDevice(Common.DeviceType.CeilingLight, Common.DeviceAction.OFF);
        }

        private void BtnRow4On_Click(object sender, EventArgs e)
        {
            LastDeviceType = DeviceType.FaucetControl;
            deviceOrchestrator.OperateDevice(Common.DeviceType.FaucetControl, Common.DeviceAction.ON);
        }

        private void BtnRow4Off_Click(object sender, EventArgs e)
        {
            LastDeviceType = DeviceType.FaucetControl;
            deviceOrchestrator.OperateDevice(Common.DeviceType.FaucetControl, Common.DeviceAction.OFF);
        }

        private void BtnRow5On_Click(object sender, EventArgs e)
        {
            LastDeviceType = DeviceType.GarageDoor;
            deviceOrchestrator.OperateDevice(Common.DeviceType.GarageDoor, Common.DeviceAction.ON);
        }

        private void BtnRow5Off_Click(object sender, EventArgs e)
        {
            LastDeviceType = DeviceType.GarageDoor;
            deviceOrchestrator.OperateDevice(Common.DeviceType.GarageDoor, Common.DeviceAction.OFF);
        }

        private void BtnRow6On_Click(object sender, EventArgs e)
        {
            LastDeviceType = DeviceType.GardenLight;
            deviceOrchestrator.OperateDevice(Common.DeviceType.GardenLight, Common.DeviceAction.ON);
        }

        private void BtnRow6Off_Click(object sender, EventArgs e)
        {
            LastDeviceType = DeviceType.GardenLight;
            deviceOrchestrator.OperateDevice(Common.DeviceType.GardenLight, Common.DeviceAction.OFF);
        }

        private void BtnRow7On_Click(object sender, EventArgs e)
        {
            LastDeviceType = DeviceType.HotTub;
            deviceOrchestrator.OperateDevice(Common.DeviceType.HotTub, Common.DeviceAction.ON);
        }

        private void BtnRow7Off_Click(object sender, EventArgs e)
        {
            LastDeviceType = DeviceType.HotTub;
            deviceOrchestrator.OperateDevice(Common.DeviceType.HotTub, Common.DeviceAction.OFF);
        }

        private void BtnUndo_Click(object sender, EventArgs e)
        {
            deviceOrchestrator.OperateDevice(lastDeviceType, DeviceAction.UNDO);
        }
    }
}