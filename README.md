# New-MinEgde-UWP

MinEgde MC 管理后台：一个用来管理 Minecraft 服务器（默认地址 `minegdemcserver.cc.cd`）的 UWP 应用，通过 RCON 连接服务器。

哔哩哔哩帐号：https://b23.tv/CZeExf3

## 功能

- 概览：服务器状态、延迟、在线玩家（15 秒自动刷新）
- 玩家管理：踢出、封禁、解封、白名单、OP
- 控制台：直接执行服务器命令，支持历史记录
- 公告广播：聊天栏公告或屏幕中央标题
- 服务器设置：地址、端口、RCON 密码

## 服务器端准备

在服务器的 `server.properties` 里设置并重启：

```
enable-rcon=true
rcon.port=25575
rcon.password=你的密码
```

## 安全说明

- **RCON 是未加密的明文协议**，密码和命令都会明文经过网络。不建议把 RCON 端口直接开放到公网：请在防火墙里只允许你自己的 IP 访问，或通过 VPN / SSH 隧道连接。
- RCON 密码只保存在本机的 Windows 凭据保险箱（PasswordVault）里，不会写进代码或仓库。
- 应用启动时的登录只是一个本机应用锁（密码以 PBKDF2 哈希形式保存在本机），不是服务器登录。
- 玩家名、原因、公告内容都会先校验再拼进命令，封禁 / OP 等敏感操作会先弹窗确认。

## 编译

1. 安装 Visual Studio 2019 / 2022，并勾选「通用 Windows 平台开发」工作负载。
2. 用 Visual Studio 打开 `New-MinEgde-UWP-RTM.sln`。
3. 首次编译前，在解决方案上右键选择「还原 NuGet 包」（需要联网）。
4. 平台选 x64 或 x86，按 F5 运行。

`bin` / `obj` 目录由 Visual Studio 编译时自动生成。生成应用包时需要你自己的签名证书（换电脑后可在 `Package.appxmanifest` 的「打包」页重新选择或创建测试证书），证书文件（`*.pfx`）不要提交到仓库。
