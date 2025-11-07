namespace TDXDeepSeekAssistant
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }



        private async void btnSend_Click(object sender, EventArgs e)
        {
            await SendMessage();
        }

        private async void btnQuickAnalysis_Click(object sender, EventArgs e)
        {
            // 1. 检查是否检测到股票
            if (_currentStock == null || !_currentStock.IsValid)
            {
                MessageBox.Show("未检测到股票...");
                return;
            }

            // 2. 生成快速分析提示词
            string prompt = _deepSeekClient.GetQuickAnalysisPrompt(...);

            // 3. 发送分析请求
            await SendMessage(prompt, true);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // 弹出确认对话框
            var result = MessageBox.Show(
                "确定要清空所有对话历史吗？",
                "确认清空",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                txtHistory.Clear();
                _deepSeekClient?.ClearHistory();
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            // 创建设置窗口
            var settingsForm = new SettingsForm(_config);

            // 显示为模态对话框
            if (settingsForm.ShowDialog() == DialogResult.OK)
            {
                // 用户点击了保存
                _config = settingsForm.UpdatedConfig;
                ConfigManager.SaveConfig(_config);
                _deepSeekClient = new DeepSeekClient(_config);
            }
        }
    }
}
