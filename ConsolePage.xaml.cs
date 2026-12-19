using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Navigation;

namespace New_MinEgde_UWP_RTM
{
    /// <summary>控制台：直接给服务器发命令，查看输出。切换页面后记录会保留。</summary>
    public sealed partial class ConsolePage : Page
    {
        private const int MaxLogLength = 100000;
        private static readonly StringBuilder Log = new StringBuilder();
        private static readonly List<string> History = new List<string>();

        private int _historyIndex = History.Count;
        private bool _busy;

        public ConsolePage()
        {
            this.InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            OutputText.Text = Log.ToString();
            ScrollToEnd();
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            await SendAsync();
        }

        private async void CommandInput_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == Windows.System.VirtualKey.Enter)
            {
                e.Handled = true;
                await SendAsync();
            }
            else if (e.Key == Windows.System.VirtualKey.Up)
            {
                e.Handled = true;
                if (_historyIndex > 0)
                {
                    _historyIndex--;
                    SetInput(History[_historyIndex]);
                }
            }
            else if (e.Key == Windows.System.VirtualKey.Down)
            {
                e.Handled = true;
                if (_historyIndex < History.Count - 1)
                {
                    _historyIndex++;
                    SetInput(History[_historyIndex]);
                }
                else
                {
                    _historyIndex = History.Count;
                    SetInput(string.Empty);
                }
            }
        }

        private void SetInput(string text)
        {
            CommandInput.Text = text;
            CommandInput.SelectionStart = text.Length;
        }

        private async Task SendAsync()
        {
            if (_busy)
            {
                return;
            }

            string command = CommandInput.Text.Trim();
            if (command.StartsWith("/"))
            {
                command = command.Substring(1).TrimStart();
            }

            if (command.Length == 0)
            {
                return;
            }

            foreach (char c in command)
            {
                if (char.IsControl(c))
                {
                    Append("命令里不能包含换行或控制字符。");
                    return;
                }
            }

            if (IsDangerous(command))
            {
                bool ok = await Dialogs.ConfirmAsync("确认执行", "这是一条敏感命令，确定要执行吗？\n" + command);
                if (!ok)
                {
                    return;
                }
            }

            _busy = true;
            CommandInput.IsEnabled = false;
            History.Add(command);
            _historyIndex = History.Count;
            Append("> " + command);

            try
            {
                string output = await ServerConnection.ExecuteAsync(command);
                string text = MinecraftText.StripFormatting(output);
                Append(text.Length == 0 ? "（无输出）" : text);
                CommandInput.Text = string.Empty;
            }
            catch (Exception ex)
            {
                Append("错误：" + ex.Message);
            }
            finally
            {
                _busy = false;
                CommandInput.IsEnabled = true;
                CommandInput.Focus(FocusState.Programmatic);
            }
        }

        private static bool IsDangerous(string command)
        {
            string first = command.Split(' ')[0].ToLowerInvariant();
            return first == "stop" || first == "op" || first == "deop" || first == "ban" || first == "ban-ip";
        }

        private void Append(string line)
        {
            Log.AppendLine(line);
            if (Log.Length > MaxLogLength)
            {
                Log.Remove(0, Log.Length - (MaxLogLength * 8 / 10));
            }

            OutputText.Text = Log.ToString();
            ScrollToEnd();
        }

        private void ScrollToEnd()
        {
            OutputScroller.UpdateLayout();
            OutputScroller.ChangeView(null, OutputScroller.ScrollableHeight, null);
        }
    }
}
