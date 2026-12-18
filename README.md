# New-MinEgde-UWP
New-MinEgde-UWP是我顺手做出来的一个UWP软件,
也不算好用吧,
虽然也没功能,
如果你们有想法可以提交在问题,
哔哩哔哩帐号：https://b23.tv/CZeExf3

## 编译

1. 安装 Visual Studio 2019 / 2022，并勾选「通用 Windows 平台开发」工作负载。
2. 用 Visual Studio 打开 `New-MinEgde-UWP-RTM.sln`。
3. 首次编译前，在解决方案上右键选择「还原 NuGet 包」（需要联网）。
4. 平台选 x64 或 x86，按 F5 运行。

`bin` / `obj` 目录由 Visual Studio 编译时自动生成，不再需要手动解压。如果首次编译提示找不到包或 `project.assets.json`，请先执行第 3 步。

## 说明

- 账号只保存在本机应用的 LocalSettings 里，密码以 PBKDF2 哈希形式保存，不存明文。
- 生成应用包时需要你自己的签名证书。换电脑后若提示找不到证书，在 `Package.appxmanifest` 的「打包」页重新选择或创建一个测试证书即可。证书文件（`*.pfx`）不要提交到仓库。
