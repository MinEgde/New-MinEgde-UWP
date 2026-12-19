using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

namespace New_MinEgde_UWP_RTM
{
    /// <summary>概览：服务器状态、延迟、在线玩家（通过 RCON 的 list 命令）。</summary>
    public sealed partial class DashboardPage : Page
    {
        private readonly DispatcherTimer _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(15) };
        private bool _refreshing;

        public DashboardPage()
        {
            this.InitializeComponent();
            _timer.Tick += Timer_Tick;
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            _timer.Start();
            await RefreshAsync();
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            _timer.Stop();
        }

        private async void Timer_Tick(object sender, object e)
        {
            if (AutoRefreshSwitch.IsOn)
            {
                await RefreshAsync();
            }
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            await RefreshAsync();
        }

        private async Task RefreshAsync()
        {
            if (_refreshing)
            {
                return;
            }

            _refreshing = true;
            try
            {
                ServerText.Text = "服务器：" + ServerConnection.Host + ":" + ServerConnection.Port;

                if (!ServerConnection.IsConfigured)
                {
                    SetStatus(Colors.Gray, "未配置", "请先到「服务器设置」填写 RCON 密码。");
                    LatencyText.Text = string.Empty;
                    PlayerList.ItemsSource = null;
                    return;
                }

                string output = await ServerConnection.ExecuteAsync("list");

                int online;
                int max;
                List<string> players;
                if (MinecraftText.TryParsePlayerList(output, out online, out max, out players))
                {
                    SetStatus(Colors.LimeGreen, "在线", "玩家 " + online + " / " + max);
                    PlayerList.ItemsSource = players;
                }
                else
                {
                    SetStatus(Colors.LimeGreen, "在线", MinecraftText.StripFormatting(output));
                    PlayerList.ItemsSource = null;
                }

                LatencyText.Text = "延迟：" + ServerConnection.LastLatencyMs + " ms";
            }
            catch (Exception ex)
            {
                SetStatus(Colors.IndianRed, "无法连接", ex.Message);
                LatencyText.Text = string.Empty;
                PlayerList.ItemsSource = null;
            }
            finally
            {
                _refreshing = false;
            }
        }

        private void SetStatus(Color color, string title, string detail)
        {
            StatusDot.Fill = new SolidColorBrush(color);
            StatusText.Text = title;
            DetailText.Text = detail;
        }
    }
}
