# 开发与构建

使用 Windows PowerShell 7、.NET 9 SDK、Godot 4.5.1 .NET 控制台版，以及包含 `data_sts2_windows_x86_64` 的《杀戮尖塔 2》v0.111.1 安装目录。编译时需要 BaseLib v3.4.8 的 `BaseLib.dll`。

```powershell
.\tools\Build.ps1 -GamePath 'D:\SteamLibrary\steamapps\common\Slay the Spire 2' -GodotPath 'D:\Godot\Godot_v4.5.1-stable_mono_win64_console.exe'
```

脚本默认使用 PATH 中的 .NET 9 和游戏 `mods/BaseLib` 下的库。可以用 `-DotnetPath` 指定 `dotnet.exe`，用 `-BaseLibPath` 指定含 `BaseLib.dll` 的目录。项目本机工具目录存在时，脚本会优先使用该目录中的 SDK、Godot 和库。

编译和资源打包成功后，模组文件位于 `.sts2-tools/builds/1.0.0/RudeusGreyrat/`。安装步骤见 [INSTALL.md](INSTALL.md)。

- `Code/` 包含角色、卡牌、遗物、事件和战斗规则。
- `Resources/` 包含模组原创插画、场景、界面和中英文本。
- `docs/` 是独立的浏览器训练战。打开 `docs/index.html` 即可本地试玩，部署时应保留同目录的脚本、样式和 `art/`。

游戏运行库和 BaseLib 从本机安装目录引用。GitHub 的源代码包包含模组源码、美术和打包工具。
