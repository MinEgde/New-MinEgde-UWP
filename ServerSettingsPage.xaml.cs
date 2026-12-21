using System;
using System.Text.RegularExpressions;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;

namespace New_MinEgde_UWP_RTM
{
    /// <summary>服务器设置：地址、RCON 端口、RCON 密码（保存在凭据保险箱里）。</summary>
    public sealed partial class ServerSettingsPage : Page
    {
        private static readonly Regex HostPattern = new Regex("^[A-Za-z0-9.:\\-]{1,253}$");

        public ServerSettingsPage()
        {
            this.InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            HostInput.Text = ServerConnection.Host;
            PortInput.Text = ServerConnection.Port.ToString();
            RefreshHint();
        }

        private void RefreshHint()
        {
            PasswordHint.Text = ServerConnection.IsConfigured
                ? "已保存密码；留空表示不修改。"
                : "还没有保存密码。";
        }

        private bool TryReadInputs(out string host, out int port)
        {
            host = HostInput.Text.Trim();
            port = 0;

            // 允许把地址写成「地址:端口」。只有一个冒号时按端口拆开；
            // IPv6 地址含多个冒号，不做拆分。
            int colon = host.IndexOf(':');
            if (colon > 0 && colon == host.LastIndexOf(':'))
            {
                PortInput.Text = host.Substring(colon + 1);
                host = host.Substring(0, colon);
                HostInput.Text = host;
            }

            if (!HostPattern.IsMatch(host))
            {
                StatusText.Text = "服务器地址无效（只允许字母、数字、点、减号和冒号）。";
                return false;
            }

            if (!int.TryParse(PortInput.Text.Trim(), out port) || port < 1 || port > 65535)
            {
                StatusText.Text = "端口必须是 1–65535 之间的数字。";
                return false;
            }

            return true;
        }

        private async void TestButton_Click(object sender, RoutedEventArgs e)
        {
            string host;
            int port;
            if (!TryReadInputs(out host, out port))
            {
                return;
            }

            Root.IsEnabled = false;
            StatusText.Text = "正在测试连接：" + host + ":" + port + " ...";
            try
            {
                string output = await ServerConnection.TestConnectionAsync(host, port, PasswordInput.Password);
                StatusText.Text = "连接成功。服务器返回：" + MinecraftText.StripFormatting(output);
            }
            catch (Exception ex)
            {
                StatusText.Text = "连接失败（" + host + ":" + port + "）：" + ex.Message;
            }
            finally
            {
                Root.IsEnabled = true;
            }
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string host;
            int port;
            if (!TryReadInputs(out host, out port))
            {
                return;
            }

            if (!ServerConnection.IsConfigured && string.IsNullOrEmpty(PasswordInput.Password))
            {
                StatusText.Text = "请输入 RCON 密码。";
                return;
            }

            Root.IsEnabled = false;
            try
            {
                await ServerConnection.SaveSettingsAsync(host, port, PasswordInput.Password);
                PasswordInput.Password = string.Empty;
                RefreshHint();
                StatusText.Text = "已保存：" + host + ":" + port;
            }
            catch (Exception ex)
            {
                StatusText.Text = "保存失败：" + ex.Message;
            }
            finally
            {
                Root.IsEnabled = true;
            }
        }
    }
}
