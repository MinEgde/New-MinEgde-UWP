using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace New_MinEgde_UWP_RTM
{
    internal sealed class RconPacket
    {
        public RconPacket(int id, int type, string body, int bodyLength)
        {
            Id = id;
            Type = type;
            Body = body;
            BodyLength = bodyLength;
        }

        public int Id { get; private set; }
        public int Type { get; private set; }
        public string Body { get; private set; }
        public int BodyLength { get; private set; }
    }

    /// <summary>
    /// Source RCON 协议客户端（Minecraft 服务器使用）。
    /// 注意：RCON 是未加密的明文协议，密码和命令都会明文在网络上传输。
    /// </summary>
    internal sealed class RconClient : IDisposable
    {
        private const int TypeCommand = 2;   // 同时也是 AUTH_RESPONSE 的类型值
        private const int TypeAuth = 3;
        private const int MaxPacketBody = 4096;
        private const int MaxCommandBytes = 1400;
        private const int MaxIncomingLength = 65536;
        private static readonly TimeSpan IoTimeout = TimeSpan.FromSeconds(8);

        private TcpClient _client;
        private NetworkStream _stream;
        private int _nextId = 1;

        public bool IsConnected
        {
            get { return _client != null && _stream != null && _client.Connected; }
        }

        public async Task ConnectAsync(string host, int port, string password)
        {
            Dispose();
            _client = new TcpClient();

            Task connect = _client.ConnectAsync(host, port);
            Task completed = await Task.WhenAny(connect, Task.Delay(IoTimeout));
            if (completed != connect)
            {
                connect.ContinueWith(t => { var ignored = t.Exception; }, TaskContinuationOptions.OnlyOnFaulted);
                Dispose();
                throw new TimeoutException("连接服务器超时，请检查地址、端口和防火墙。");
            }

            try
            {
                await connect;
                _stream = _client.GetStream();

                int id = NextId();
                await WritePacketAsync(id, TypeAuth, password);

                // 服务器可能先发一个空的响应包，再发鉴权结果包
                for (int attempt = 0; attempt < 5; attempt++)
                {
                    RconPacket reply = await ReadPacketAsync();
                    if (reply.Type == TypeCommand)
                    {
                        if (reply.Id == -1)
                        {
                            throw new UnauthorizedAccessException("RCON 密码错误。");
                        }
                        return;
                    }
                }

                throw new InvalidDataException("服务器没有返回有效的鉴权结果。");
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        public async Task<string> ExecuteAsync(string command)
        {
            if (!IsConnected)
            {
                throw new InvalidOperationException("尚未连接到服务器。");
            }

            int id = NextId();
            await WritePacketAsync(id, TypeCommand, command);

            RconPacket packet = await ReadPacketAsync();
            while (packet.Id != id)
            {
                packet = await ReadPacketAsync();
            }

            var sb = new StringBuilder();
            sb.Append(packet.Body);

            // 过长的响应会被拆成多个包：只在确实还有数据可读时继续读
            while (packet.BodyLength >= MaxPacketBody)
            {
                await Task.Delay(300);
                if (!_stream.DataAvailable)
                {
                    break;
                }

                RconPacket next = await ReadPacketAsync();
                if (next.Id != id)
                {
                    break;
                }
                sb.Append(next.Body);
                packet = next;
            }

            return sb.ToString();
        }

        private int NextId()
        {
            _nextId = _nextId == int.MaxValue ? 1 : _nextId + 1;
            return _nextId;
        }

        private async Task WritePacketAsync(int id, int type, string text)
        {
            byte[] body = Encoding.UTF8.GetBytes(text ?? string.Empty);
            if (body.Length > MaxCommandBytes)
            {
                throw new ArgumentException("命令太长（最多约 " + MaxCommandBytes + " 字节）。");
            }

            byte[] data;
            using (var ms = new MemoryStream())
            {
                var writer = new BinaryWriter(ms);
                writer.Write(body.Length + 10);
                writer.Write(id);
                writer.Write(type);
                writer.Write(body);
                writer.Write((byte)0);
                writer.Write((byte)0);
                writer.Flush();
                data = ms.ToArray();
            }

            try
            {
                using (var cts = new CancellationTokenSource(IoTimeout))
                {
                    await _stream.WriteAsync(data, 0, data.Length, cts.Token);
                }
            }
            catch (OperationCanceledException)
            {
                throw new TimeoutException("向服务器发送数据超时。");
            }
        }

        private async Task<RconPacket> ReadPacketAsync()
        {
            byte[] header = await ReadExactAsync(4);
            int length = BitConverter.ToInt32(header, 0);
            if (length < 10 || length > MaxIncomingLength)
            {
                throw new InvalidDataException("收到无效的 RCON 数据包。");
            }

            byte[] payload = await ReadExactAsync(length);
            int id = BitConverter.ToInt32(payload, 0);
            int type = BitConverter.ToInt32(payload, 4);
            int bodyLength = length - 10;
            string body = Encoding.UTF8.GetString(payload, 8, bodyLength);
            return new RconPacket(id, type, body, bodyLength);
        }

        private async Task<byte[]> ReadExactAsync(int count)
        {
            byte[] buffer = new byte[count];
            int offset = 0;

            try
            {
                using (var cts = new CancellationTokenSource(IoTimeout))
                {
                    while (offset < count)
                    {
                        int read = await _stream.ReadAsync(buffer, offset, count - offset, cts.Token);
                        if (read == 0)
                        {
                            throw new IOException("服务器已断开连接。");
                        }
                        offset += read;
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw new TimeoutException("等待服务器响应超时。");
            }

            return buffer;
        }

        public void Dispose()
        {
            if (_stream != null)
            {
                _stream.Dispose();
                _stream = null;
            }

            if (_client != null)
            {
                _client.Dispose();
                _client = null;
            }
        }
    }
}
