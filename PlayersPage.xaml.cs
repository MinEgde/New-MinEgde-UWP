using System;
using System.Threading.Tasks;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace New_MinEgde_UWP_RTM
{
    /// <summary>玩家管理：踢出、封禁、解封、白名单、OP。</summary>
    public sealed partial class PlayersPage : Page
    {
        public PlayersPage()
        {
            this.InitializeComponent();
        }

        private async void KickButton_Click(object sender, RoutedEventArgs e)
        {
            await RunPlayerCommandAsync("kick", true, false);
        }

        private async void BanButton_Click(object sender, RoutedEventArgs e)
        {
            await RunPlayerCommandAsync("ban", true, true);
        }

        private async void PardonButton_Click(object sender, RoutedEventArgs e)
        {
            await RunPlayerCommandAsync("pardon", false, false);
        }

        private async void WhitelistAddButton_Click(object sender, RoutedEventArgs e)
        {
            await RunPlayerCommandAsync("whitelist add", false, false);
        }

        private async void WhitelistRemoveButton_Click(object sender, RoutedEventArgs e)
        {
            await RunPlayerCommandAsync("whitelist remove", false, true);
        }

        private async void OpButton_Click(object sender, RoutedEventArgs e)
        {
            await RunPlayerCommandAsync("op", false, true);
        }

        private async void DeopButton_Click(object sender, RoutedEventArgs e)
        {
            await RunPlayerCommandAsync("deop", false, true);
        }

        private async void WhitelistListButton_Click(object sender, RoutedEventArgs e)
        {
            await SendAsync("whitelist list");
        }

        private async void BanListButton_Click(object sender, RoutedEventArgs e)
        {
            await SendAsync("banlist players");
        }

        private async Task RunPlayerCommandAsync(string verb, bool withReason, bool confirm)
        {
            string name = NameInput.Text.Trim();
            if (!MinecraftText.IsValidPlayerName(name))
            {
                ResultText.Text = "玩家名无效：Java 版玩家名只能包含字母、数字和下划线，长度 1–16。";
                return;
            }

            string command = verb + " " + name;
            if (withReason)
            {
                string reason = MinecraftText.CleanText(ReasonInput.Text, 100);
                if (reason.Length > 0)
                {
                    command += " " + reason;
                }
            }

            if (confirm)
            {
                bool ok = await Dialogs.ConfirmAsync("确认操作", "确定要执行这条命令吗？\n" + command);
                if (!ok)
                {
                    return;
                }
            }

            await SendAsync(command);
        }

        private async Task SendAsync(string command)
        {
            Root.IsEnabled = false;
            ResultText.Text = "正在执行：" + command;
            try
            {
                string output = await ServerConnection.ExecuteAsync(command);
                string text = MinecraftText.StripFormatting(output);
                ResultText.Text = text.Length == 0 ? "已执行：" + command + "（服务器没有返回内容）" : text;
            }
            catch (Exception ex)
            {
                ResultText.Text = "失败：" + ex.Message;
            }
            finally
            {
                Root.IsEnabled = true;
            }
        }
    }
}
