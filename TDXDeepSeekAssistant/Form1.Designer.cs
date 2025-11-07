namespace TDXDeepSeekAssistant
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelTop = new Panel();
            lblStockInfo = new Label();
            txtHistory = new TextBox();
            panelBottom = new Panel();
            btnClear = new Button();
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            btnSettings = new Button();
            btnDeepAnalysis = new Button();
            btnQuickAnalysis = new Button();
            btnSend = new Button();
            txtInput = new TextBox();
            panelTop.SuspendLayout();
            panelBottom.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(lblStockInfo);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(778, 50);
            panelTop.TabIndex = 0;
            panelTop.Paint += panel1_Paint;
            // 
            // lblStockInfo
            // 
            lblStockInfo.AutoSize = true;
            lblStockInfo.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblStockInfo.ForeColor = SystemColors.Desktop;
            lblStockInfo.Location = new Point(10, 10);
            lblStockInfo.Name = "lblStockInfo";
            lblStockInfo.Size = new Size(227, 31);
            lblStockInfo.TabIndex = 0;
            lblStockInfo.Text = "当前股票：检测中...";
            // 
            // txtHistory
            // 
            txtHistory.BackColor = SystemColors.Control;
            txtHistory.Dock = DockStyle.Fill;
            txtHistory.Font = new Font("Microsoft YaHei UI", 10F);
            txtHistory.Location = new Point(0, 50);
            txtHistory.Multiline = true;
            txtHistory.Name = "txtHistory";
            txtHistory.ReadOnly = true;
            txtHistory.ScrollBars = ScrollBars.Vertical;
            txtHistory.Size = new Size(778, 494);
            txtHistory.TabIndex = 1;
            // 
            // panelBottom
            // 
            panelBottom.Controls.Add(btnClear);
            panelBottom.Controls.Add(statusStrip);
            panelBottom.Controls.Add(btnSettings);
            panelBottom.Controls.Add(btnDeepAnalysis);
            panelBottom.Controls.Add(btnQuickAnalysis);
            panelBottom.Controls.Add(btnSend);
            panelBottom.Controls.Add(txtInput);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 434);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(778, 110);
            panelBottom.TabIndex = 2;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(270, 50);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 35);
            btnClear.TabIndex = 6;
            btnClear.Text = "清空";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(24, 24);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip.Location = new Point(0, 79);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(778, 31);
            statusStrip.TabIndex = 5;
            statusStrip.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(46, 24);
            lblStatus.Text = "就绪";
            // 
            // btnSettings
            // 
            btnSettings.Location = new Point(670, 50);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(100, 35);
            btnSettings.TabIndex = 4;
            btnSettings.Text = "设置";
            btnSettings.UseVisualStyleBackColor = true;
            btnSettings.Click += btnSettings_Click;
            // 
            // btnDeepAnalysis
            // 
            btnDeepAnalysis.Location = new Point(140, 50);
            btnDeepAnalysis.Name = "btnDeepAnalysis";
            btnDeepAnalysis.Size = new Size(120, 35);
            btnDeepAnalysis.TabIndex = 3;
            btnDeepAnalysis.Text = "深度分析";
            btnDeepAnalysis.UseVisualStyleBackColor = true;
            // 
            // btnQuickAnalysis
            // 
            btnQuickAnalysis.Location = new Point(10, 50);
            btnQuickAnalysis.Name = "btnQuickAnalysis";
            btnQuickAnalysis.Size = new Size(120, 35);
            btnQuickAnalysis.TabIndex = 2;
            btnQuickAnalysis.Text = "快速分析";
            btnQuickAnalysis.UseVisualStyleBackColor = true;
            btnQuickAnalysis.Click += btnQuickAnalysis_Click;
            // 
            // btnSend
            // 
            btnSend.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 134);
            btnSend.Location = new Point(620, 8);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(150, 35);
            btnSend.TabIndex = 1;
            btnSend.Text = "发送";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // txtInput
            // 
            txtInput.Font = new Font("Microsoft YaHei UI", 10F);
            txtInput.Location = new Point(10, 10);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(600, 33);
            txtInput.TabIndex = 0;
            txtInput.Text = "请输入您的问题...";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(778, 544);
            Controls.Add(panelBottom);
            Controls.Add(txtHistory);
            Controls.Add(panelTop);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DeepSeek 股票分析助手";
            TopMost = true;
            Load += Form1_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelBottom.ResumeLayout(false);
            panelBottom.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelTop;
        private Label lblStockInfo;
        private TextBox txtHistory;
        private Panel panelBottom;
        private Button btnSend;
        private TextBox txtInput;
        private StatusStrip statusStrip;
        private Button btnSettings;
        private Button btnDeepAnalysis;
        private Button btnQuickAnalysis;
        private ToolStripStatusLabel lblStatus;
        private Button btnClear;
    }
}
