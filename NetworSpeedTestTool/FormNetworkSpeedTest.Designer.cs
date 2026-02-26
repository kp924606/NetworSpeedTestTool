namespace NetworSpeedTestTool
{
    partial class FormNetworkSpeedTest
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Button btnStart;
        private Label lblDownload;
        private Label lblUpload;
        private Label lblPing;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartdownload;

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
            components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            chartdownload = new System.Windows.Forms.DataVisualization.Charting.Chart();
            btnStart = new Button();
            lblDownload = new Label();
            lblUpload = new Label();
            lblPing = new Label();
            chartupload = new System.Windows.Forms.DataVisualization.Charting.Chart();
            labelDownloadTitle = new Label();
            labelUploadTitle = new Label();
            richTextBoxLog = new RichTextBox();
            timerTestDownload = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)chartdownload).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartupload).BeginInit();
            SuspendLayout();
            // 
            // chartdownload
            // 
            chartdownload.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            chartArea1.Name = "ChartArea1";
            chartdownload.ChartAreas.Add(chartArea1);
            chartdownload.Location = new Point(12, 44);
            chartdownload.Name = "chartdownload";
            chartdownload.Size = new Size(624, 150);
            chartdownload.TabIndex = 0;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(12, 403);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(120, 41);
            btnStart.TabIndex = 1;
            btnStart.Text = "Start Test";
            btnStart.Click += btnStart_Click;
            // 
            // lblDownload
            // 
            lblDownload.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblDownload.Font = new Font("Segoe UI", 12F);
            lblDownload.Location = new Point(120, 9);
            lblDownload.Name = "lblDownload";
            lblDownload.Size = new Size(516, 30);
            lblDownload.TabIndex = 3;
            // 
            // lblUpload
            // 
            lblUpload.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblUpload.Font = new Font("Segoe UI", 12F);
            lblUpload.Location = new Point(95, 207);
            lblUpload.Name = "lblUpload";
            lblUpload.Size = new Size(541, 30);
            lblUpload.TabIndex = 4;
            // 
            // lblPing
            // 
            lblPing.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblPing.Font = new Font("Segoe UI", 12F);
            lblPing.Location = new Point(138, 406);
            lblPing.Name = "lblPing";
            lblPing.Size = new Size(498, 38);
            lblPing.TabIndex = 2;
            // 
            // chartupload
            // 
            chartupload.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            chartArea2.Name = "ChartArea1";
            chartupload.ChartAreas.Add(chartArea2);
            chartupload.Location = new Point(12, 247);
            chartupload.Name = "chartupload";
            chartupload.Size = new Size(624, 150);
            chartupload.TabIndex = 5;
            // 
            // labelDownloadTitle
            // 
            labelDownloadTitle.AutoSize = true;
            labelDownloadTitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDownloadTitle.Location = new Point(12, 9);
            labelDownloadTitle.Name = "labelDownloadTitle";
            labelDownloadTitle.Size = new Size(102, 28);
            labelDownloadTitle.TabIndex = 6;
            labelDownloadTitle.Text = "Download";
            // 
            // labelUploadTitle
            // 
            labelUploadTitle.AutoSize = true;
            labelUploadTitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelUploadTitle.Location = new Point(12, 207);
            labelUploadTitle.Name = "labelUploadTitle";
            labelUploadTitle.Size = new Size(77, 28);
            labelUploadTitle.TabIndex = 7;
            labelUploadTitle.Text = "Upload";
            // 
            // richTextBoxLog
            // 
            richTextBoxLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            richTextBoxLog.Location = new Point(12, 450);
            richTextBoxLog.Name = "richTextBoxLog";
            richTextBoxLog.ReadOnly = true;
            richTextBoxLog.Size = new Size(624, 95);
            richTextBoxLog.TabIndex = 8;
            richTextBoxLog.Text = "";
            // 
            // timerTestDownload
            // 
            timerTestDownload.Tick += timerTestDownload_Tick;
            // 
            // FormNetworkSpeedTest
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(648, 557);
            Controls.Add(richTextBoxLog);
            Controls.Add(labelUploadTitle);
            Controls.Add(labelDownloadTitle);
            Controls.Add(chartupload);
            Controls.Add(chartdownload);
            Controls.Add(btnStart);
            Controls.Add(lblPing);
            Controls.Add(lblDownload);
            Controls.Add(lblUpload);
            MaximizeBox = false;
            MinimumSize = new Size(666, 604);
            Name = "FormNetworkSpeedTest";
            Text = "NetworkSpeedTest";
            Load += FormNetworkSpeedTest_Load;
            ((System.ComponentModel.ISupportInitialize)chartdownload).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartupload).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartupload;
        private Label labelDownloadTitle;
        private Label labelUploadTitle;
        private RichTextBox richTextBoxLog;
        private System.Windows.Forms.Timer timerTestDownload;
    }
}
