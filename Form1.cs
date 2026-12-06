using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace frmboottosafemode
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer? timer;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Kiểm tra xem máy tính có đang ở chế độ Safe Mode hay không
            if (SystemInformation.BootMode == BootMode.Normal)
            {
                lblinfo.Text = "Máy tính đang ở chế độ bình thường.";  // ✅ ĐÚNG
                btnboot.Text = "Boot to Safe Mode";
            }
            else
            {
                lblinfo.Text = "Máy tính đang ở chế độ Safe Mode.";    // ✅ ĐÚNG
                btnboot.Text = "Boot to Normal Mode";
            }

            // Khởi tạo Timer để cập nhật thời gian
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;  // Cập nhật mỗi 1 giây
            timer.Tick += Timer_Tick;
            timer.Start();

            // Cập nhật thời gian lần đầu
            UpdateTimeDisplay();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            UpdateTimeDisplay();
        }

        private void UpdateTimeDisplay()
        {
            this.Text = $"Boot to Safe Mode - {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timer?.Stop();
            timer?.Dispose();
            base.OnFormClosed(e);
        }

        private void btnboot_Click(object sender, EventArgs e)
        {
            try
            {
                bool success;
                
                if (SystemInformation.BootMode == BootMode.Normal)
                {
                    // enable Safe Mode (minimal)
                    success = RunElevated("bcdedit", "/set {current} safeboot minimal");
                }
                else
                {
                    // disable Safe Mode
                    success = RunElevated("bcdedit", "/deletevalue {current} safeboot");
                }

                // Chỉ thực hiện shutdown nếu bcdedit thành công
                if (success)
                {
                    RunElevated("shutdown", "/r /t 0");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể thay đổi chế độ boot: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static bool RunElevated(string fileName, string arguments)
        {
            var psi = new ProcessStartInfo(fileName, arguments)
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true
            };

            try
            {
                using (var process = Process.Start(psi))
                {
                    if (process != null)
                    {
                        string error = process.StandardError.ReadToEnd().Trim();
                        process.WaitForExit();
                        if (process.ExitCode == 0)
                        {
                            return true;
                        }

                        string detail = string.IsNullOrEmpty(error)
                            ? $"Mã lỗi: {process.ExitCode}"
                            : error;
                        MessageBox.Show($"Lệnh '{fileName}' thất bại: {detail}",
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không thể chạy lệnh: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }

    }
}