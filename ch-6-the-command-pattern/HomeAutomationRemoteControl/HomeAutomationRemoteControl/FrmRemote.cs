using HomeAutomation.Orchestrator;

namespace HomeAutomation.RemoteControl
{
    public partial class FrmRemote : Form
    {
        public FrmRemote()
        {
            InitializeComponent();
        }

        private void BtnRow1On_Click(object sender, EventArgs e)
        {
            var deviceOrchestrator = new DeviceOrchestrator();
            deviceOrchestrator.OperateDevice(Common.DeviceType.ApplianceControl, Common.DeviceAction.ON);
        }

        private void BtnRow1Off_Click(object sender, EventArgs e)
        {
            var deviceOrchestrator = new DeviceOrchestrator();
            deviceOrchestrator.OperateDevice(Common.DeviceType.ApplianceControl, Common.DeviceAction.OFF);
        }

        private void BtnRow2On_Click(object sender, EventArgs e)
        {
            var deviceOrchestrator = new DeviceOrchestrator();
            deviceOrchestrator.OperateDevice(Common.DeviceType.CeilingFan, Common.DeviceAction.ON);
        }

        private void BtnRow2Off_Click(object sender, EventArgs e)
        {
            var deviceOrchestrator = new DeviceOrchestrator();
            deviceOrchestrator.OperateDevice(Common.DeviceType.CeilingFan, Common.DeviceAction.OFF);
        }
    }
}