namespace HomeAutomationRemoteControl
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
    }
}