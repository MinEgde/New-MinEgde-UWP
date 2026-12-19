using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

namespace New_MinEgde_UWP_RTM
{
    /// <summary>公告广播：用 say（聊天栏）或 title（屏幕中央）向全服发消息。</summary>
    public sealed partial class BroadcastPage : Page
    {
        private const int MaxLength = 200;

        public BroadcastPage()
        {
            this.InitializeComponent();
        }

        private void MessageInput_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (CountText == null)
            {
                return;
            }

            CountText.Text = MessageInput.Text.Length + " / " + MaxLength;
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string message = MinecraftText.CleanText(MessageInput.Text, MaxLength);
            if (message.Length == 0)
            {
                ResultText.Text = "请输入公告内容。";
                return;
            }

            string command;
            if (TitleRadio.IsChecked == true)
            {
                string escaped = message.Replace("\\", "\\\\").Replace("\"", "\\\"");
                command = "title @a title {\"text\":\"" + escaped + "\"}";
            }
            else
            {
                command = "say " + message;
            }

            bool ok = await Dialogs.ConfirmAsync("确认发送", "将向全服玩家发送：\n" + message);
            if (!ok)
            {
                return;
            }

            Root.IsEnabled = false;
            ResultText.Text = "正在发送...";
            try
            {
                string output = await ServerConnection.ExecuteAsync(command);
                string text = MinecraftText.StripFormatting(output);
                ResultText.Text = text.Length == 0 ? "已发送。" : "已发送。服务器返回：" + text;
            }
            catch (Exception ex)
            {
                ResultText.Text = "发送失败：" + ex.Message;
            }
            finally
            {
                Root.IsEnabled = true;
            }
        }
    }
}
