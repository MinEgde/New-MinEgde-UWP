using System;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Windows.Security.Credentials;
using Windows.Storage;

namespace New_MinEgde_UWP_RTM
{
    /// <summary>
    /// 管理到 Minecraft 服务器的 RCON 连接。
    /// 地址和端口保存在 LocalSettings，RCON 密码保存在 Windows 凭据保险箱（PasswordVault）里，
    /// 不写在代码或仓库中。
    /// </summary>
    internal static class ServerConnection
    {
        public const string DefaultHost = "minegdemcserver.cc.cd";
        public const int DefaultPort = 25575;

        private const string HostKey = "server:host";
        private const string PortKey = "server:port";
        private const string VaultResource = "MinEgdeMcAdmin.Rcon";
        private const string VaultUser = "rcon";

        private static readonly SemaphoreSlim Gate = new SemaphoreSlim(1, 1);
        private static RconClient _client;

        static ServerConnection()
        {
            Host = DefaultHost;
            Port = DefaultPort;

            var values = ApplicationData.Current.LocalSettings.Values;
            object hostValue;
            if (values.TryGetValue(HostKey, out hostValue))
            {
                string host = hostValue as string;
                if (!string.IsNullOrWhiteSpace(host))
                {
                    Host = host;
                }
            }

            object portValue;
            if (values.TryGetValue(PortKey, out portValue) && portValue is int)
            {
                Port = (int)portValue;
            }
        }

        public static string Host { get; private set; }

        public static int Port { get; private set; }

        /// <summary>最近一次命令的往返耗时（毫秒）。</summary>
        public static long LastLatencyMs { get; private set; }

        /// <summary>是否已经保存了 RCON 密码。</summary>
        public static bool IsConfigured
        {
            get { return !string.IsNullOrEmpty(GetPassword()); }
        }

        public static async Task SaveSettingsAsync(string host, int port, string newPassword)
        {
            var values = ApplicationData.Current.LocalSettings.Values;
            values[HostKey] = host;
            values[PortKey] = port;

            if (!string.IsNullOrEmpty(newPassword))
            {
                StorePassword(newPassword);
            }

            Host = host;
            Port = port;
            await DisconnectAsync();
        }

        public static async Task DisconnectAsync()
        {
            await Gate.WaitAsync();
            try
            {
                CloseLocked();
            }
            finally
            {
                Gate.Release();
            }
        }

        /// <summary>在服务器上执行一条命令并返回输出。会自动连接，连接断开时自动重连一次。</summary>
        public static async Task<string> ExecuteAsync(string command)
        {
            await Gate.WaitAsync();
            try
            {
                if (_client == null || !_client.IsConnected)
                {
                    await ConnectLockedAsync();
                }

                var watch = Stopwatch.StartNew();
                string output;
                try
                {
                    output = await _client.ExecuteAsync(command);
                }
                catch (Exception ex) when (ex is IOException || ex is SocketException || ex is ObjectDisposedException)
                {
                    // 连接已经被服务器关闭：重连一次再试
                    CloseLocked();
                    await ConnectLockedAsync();
                    watch.Restart();
                    output = await _client.ExecuteAsync(command);
                }

                watch.Stop();
                LastLatencyMs = watch.ElapsedMilliseconds;
                return output;
            }
            catch (TimeoutException)
            {
                // 超时后连接状态不确定，丢掉连接，下次重新连接
                CloseLocked();
                throw;
            }
            finally
            {
                Gate.Release();
            }
        }

        /// <summary>用给定参数临时连接一次并执行 list，用于「测试连接」。密码留空则使用已保存的密码。</summary>
        public static async Task<string> TestConnectionAsync(string host, int port, string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                password = GetPassword();
            }

            if (string.IsNullOrEmpty(password))
            {
                throw new InvalidOperationException("请先输入 RCON 密码。");
            }

            using (var client = new RconClient())
            {
                await client.ConnectAsync(host, port, password);
                return await client.ExecuteAsync("list");
            }
        }

        private static async Task ConnectLockedAsync()
        {
            string password = GetPassword();
            if (string.IsNullOrEmpty(password))
            {
                throw new InvalidOperationException("还没有设置 RCON 密码，请先到「服务器设置」里填写。");
            }

            CloseLocked();
            var client = new RconClient();
            await client.ConnectAsync(Host, Port, password);
            _client = client;
        }

        private static void CloseLocked()
        {
            if (_client != null)
            {
                _client.Dispose();
                _client = null;
            }
        }

        private static string GetPassword()
        {
            try
            {
                var vault = new PasswordVault();
                PasswordCredential credential = vault.Retrieve(VaultResource, VaultUser);
                credential.RetrievePassword();
                return credential.Password;
            }
            catch (Exception)
            {
                // 找不到已保存的凭据时 Retrieve 会抛异常
                return null;
            }
        }

        private static void StorePassword(string password)
        {
            var vault = new PasswordVault();
            try
            {
                PasswordCredential old = vault.Retrieve(VaultResource, VaultUser);
                vault.Remove(old);
            }
            catch (Exception)
            {
                // 原来没有保存过，忽略
            }

            vault.Add(new PasswordCredential(VaultResource, VaultUser, password));
        }
    }
}
