namespace HomeAutomationRemoteControl
{
    public partial class FrmRemote : Form
    {
        public FrmRemote()
        {
            InitializeComponent();
        }

        private void btnRow1On_Click(object sender, EventArgs e)
        {
            var deviceOrchestrator = new DeviceOrchestrator();
            deviceOrchestrator.OperateDevice(Common.DeviceType.ApplicationControl, Common.DeviceAction.ON);
        }

        private void btnRow1Off_Click(object sender, EventArgs e)
        {
            var deviceOrchestrator = new DeviceOrchestrator();
            deviceOrchestrator.OperateDevice(Common.DeviceType.ApplicationControl, Common.DeviceAction.OFF);
        }
    }
}