
using NetworSpeedTest.Model;
using System.Collections.Concurrent;
using System.Diagnostics.Metrics;
using System.Threading;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace NetworSpeedTestTool
{
    public partial class FormNetworkSpeedTest : Form
    {
        public FTest FTest { get; set; }
        public ConcurrentQueue<QMS> downloadQ { set; get; }

        public FormNetworkSpeedTest()
        {
            InitializeComponent();
            this.InitChart();
            this.FTest = new FTest();
            this.FTest.OnDownloadProgress += this.Tester_OnDownloadProgress;
            this.FTest.OnUploadProgress += this.Tester_OnUploadProgress;
            this.downloadQ = new ConcurrentQueue<QMS>();
        }

        private void InitChart()
        {
            this.chartdownload.Series.Clear();

            for (int i = 0; i < FTest.DownloadThreadSum; i++)
            {
                var s = new Series($"T{i}")
                {
                    ChartType = SeriesChartType.Point,
                    BorderWidth = 1,
                    Color = FTest.ThreadColors[i % FTest.ThreadColors.Length] // ¡ö ÃöÁä
                };

                this.chartdownload.Series.Add(s);
            }

            //var s = new Series("Speed")
            //{
            //    ChartType = SeriesChartType.Line,
            //    BorderWidth = 3
            //};

            //this.chartdownload.Series.Add(s);
            this.chartdownload.ChartAreas[0].AxisX.Title = "Time (s)";
            this.chartdownload.ChartAreas[0].AxisY.Title = "Mbps";

            var ca = this.chartdownload.ChartAreas[0];

            // X ¶bÁY©ñ
            ca.AxisX.ScaleView.Zoomable = true;
            ca.CursorX.IsUserEnabled = true;
            ca.CursorX.IsUserSelectionEnabled = true;

            // Y ¶bÁY©ñ
            ca.AxisY.ScaleView.Zoomable = true;
            ca.CursorY.IsUserEnabled = true;
            ca.CursorY.IsUserSelectionEnabled = true;

            // ·Æ¹«©ì¦²¼Ò¦¡
            ca.CursorX.Interval = 0;
            ca.CursorY.Interval = 0;

            //
            this.chartupload.Series.Clear();
            var ss = new Series("Speed")
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 3
            };

            this.chartupload.Series.Add(ss);
            this.chartupload.ChartAreas[0].AxisX.Title = "Time (s)";
            this.chartupload.ChartAreas[0].AxisY.Title = "Mbps";

            this.chartdownload.ChartAreas[0].AxisX.LabelStyle.Format = "0.0";
            this.chartupload.ChartAreas[0].AxisX.LabelStyle.Format = "0.0";

            this.chartdownload.ChartAreas[0].AxisX.LabelStyle.IsEndLabelVisible = true;
            this.chartupload.ChartAreas[0].AxisX.LabelStyle.IsEndLabelVisible = true;

            this.chartdownload.ChartAreas[0].AxisX.LabelStyle.TruncatedLabels = false;
            this.chartupload.ChartAreas[0].AxisX.LabelStyle.TruncatedLabels = false;

            //this.chartdownload.AxisViewChanged += this.Chart_AxisFormat;
            //this.chartupload.AxisViewChanged += this.Chart_AxisFormat;

            //this.chartdownload.ChartAreas[0].AxisX.Interval = 0.5;
            //this.chartupload.ChartAreas[0].AxisX.Interval = 0.5;
        }

        private void Chart_AxisFormat(object? sender, ViewEventArgs e)
        {
            var chart = sender as Chart;
            if (chart == null) return;

            var axis = chart.ChartAreas[0].AxisX;

            foreach (var label in axis.CustomLabels)
            {
                if (double.TryParse(label.Text, out double v))
                    label.Text = Math.Ceiling(v).ToString("0");
            }
        }
        private async void btnStart_Click(object sender, EventArgs e)
        {
            this.btnStart.Enabled = false;
            this.InitChart();

            //this.chartupload.Series[0].Points.Clear();
            this.lblDownload.Text = "Testing...";
            this.lblUpload.Text = string.Empty;
            this.lblPing.Text = string.Empty;

            //_cts = new CancellationTokenSource();

            double ping = await this.FTest.TestPing();
            this.lblPing.Text = $"Ping: {ping:F0} ms";

            bool down = await this.FTest.TestDownloadRealtime();
            //this.lblDownload.Text = $"{down:F2} Mbps";

            lblUpload.Text = "Testing...";
            bool up = await this.FTest.TestUpload();
            //this.lblUpload.Text = $"{up:F2} Mbps";

            this.btnStart.Enabled = true;
        }

        private void Tester_OnDownloadProgress(QMS qMS)
        {
            //123
            this.downloadQ.Enqueue(qMS);

            //if (InvokeRequired)
            //{                
            //    Invoke(() => this.Tester_OnDownloadProgress(qMS));
            //    return;
            //}
            //var mbps = FTest.GetMbps(qMS.Bytes, qMS.Seconds);            
            //this.chartdownload.Series[qMS.Index].Points.AddXY(qMS.Seconds, mbps);
            //this.lblDownload.Text = $"{mbps:F2} Mbps";
            //this.richTextBoxLog.Text += $@"{Environment.NewLine}Download:{qMS.Action},{qMS.Seconds},{mbps}";
        }

        private void Tester_OnUploadProgress(QMS qMS)
        {
            if (InvokeRequired)
            {
                Invoke(() => this.Tester_OnUploadProgress(qMS));
                return;
            }
            var mbps = FTest.GetMbps(qMS.Bytes, qMS.Seconds);
            this.chartupload.Series[0].Points.AddXY(qMS.Seconds, mbps);
            this.lblUpload.Text = $"{mbps:F2} Mbps";
            this.richTextBoxLog.Text += $@"{Environment.NewLine}Upload:{qMS.Seconds},{mbps}";
        }

        private void FormNetworkSpeedTest_Load(object sender, EventArgs e)
        {
            this.timerTestDownload.Interval = 100;
            this.timerTestDownload.Start();
        }
        private void timerTestDownload_Tick(object sender, EventArgs e)
        {
            while (this.downloadQ.TryDequeue(out var qMS))
            {
                //var mbps = FTest.GetMbps(qMS.Bytes, qMS.Seconds);

                //chartdownload.Series[qMS.Index]
                //             .Points.AddXY(qMS.Seconds, mbps);

                //lblDownload.Text = $"{mbps:F2} Mbps";

                //if (InvokeRequired)
                //{
                //    Invoke(() => this.Tester_OnDownloadProgress(qMS));
                //    return;
                //}
                var mbps = FTest.GetMbps(qMS.Bytes, qMS.Seconds);
                this.chartdownload.Series[qMS.Index].Points.AddXY(qMS.Seconds, mbps);
                this.lblDownload.Text = $"{mbps:F2} Mbps";
                this.richTextBoxLog.Text += $@"{Environment.NewLine}Download:{qMS.Action},{qMS.Seconds},{mbps}";

            }
        }
    }
}
