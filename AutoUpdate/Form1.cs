using System;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using Velopack;
using Velopack.Sources;

namespace AutoUpdate
{
    public partial class MainForm : Form
    {
        // ĐỔI thành repo của bạn
        private const string RepoUrl = "https://github.com/TeikTruong/AutoUpdate";

        public MainForm()
        {
            InitializeComponent();

            var version = Assembly.GetExecutingAssembly().GetName().Version.ToString(4);
            Text = "AutoUpdateSample v" + version;
            //Shown += async (s, e) => await CheckUpdateAsync();
        }

        private async void btnCheck_Click(object sender, EventArgs e)
        {
            await CheckUpdateAsync();
        }

        private async Task CheckUpdateAsync()
        {
            btnCheck.Enabled = false;
            try
            {
                lblStatus.Text = "Đang kiểm tra....";
                await Task.Delay(1000); // Giả lập chờ 1 giây để thấy status
                var mgr = new UpdateManager(new GithubSource(RepoUrl, null, false));
                if (!mgr.IsInstalled)
                {
                    lblStatus.Text = "Chưa cài bằng Setup.exe nên không cập nhật.";
                    return;
                }

                lblStatus.Text = "Đang kiểm tra...";
                var update = await mgr.CheckForUpdatesAsync();
                if (update == null)
                {
                    lblStatus.Text = "Bạn đang dùng bản mới nhất.";
                    return;
                }

                await mgr.DownloadUpdatesAsync(update,
                    p => BeginInvoke((Action)(() => lblStatus.Text = "Đang tải... " + p + "%")));

                lblStatus.Text = "Đã tải bản " + update.TargetFullRelease.Version;
                if (MessageBox.Show(this, "Cập nhật và khởi động lại ngay?", "Có bản mới",
                        MessageBoxButtons.YesNo) == DialogResult.Yes)
                    mgr.ApplyUpdatesAndRestart(update);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Lỗi cập nhật: " + ex.Message;
            }
            finally
            {
                btnCheck.Enabled = true;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            label1.Text = "Monify - AutoUpdateSample";
        }
    }
}
