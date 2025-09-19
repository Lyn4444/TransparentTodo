# 打包与安装说明（TransparentTodo）

本文档说明如何在本机构建发布产物、使用 Inno Setup 生成安装包、以及安装与验证桌面快捷方式等行为。

## 1. 目录概览
- 解决方案根目录：C:\Users\30770\Desktop\MYTODO
- 发布产物目录：bin\Release\net6.0-windows\win-x64\publish\
- 安装脚本：<installer.iss>
- 安装包输出：installer\TransparentTodo-Setup.exe
- 程序图标：Assets\AppIcon.ico（EXE 内嵌与安装器 UI 共用）

关联文件：
- 安装脚本：<installer.iss>
- 项目图标配置：<TransparentTodo.csproj>
- 图标文件：Assets\AppIcon.ico（源矢量：Assets\AppIcon.svg）

## 2. 先决条件
- .NET SDK（已在项目中使用）
- Inno Setup 6（提供 iscc/ISCC.exe 编译器）。可通过 Microsoft Store/winget 安装。

## 3. 打包流程
1) 生成发布产物（自包含、单文件）：
   PowerShell 执行（根目录）：
   dotnet publish -c Release -r win-x64 -p:PublishSingleFile=true -p:SelfContained=true -p:IncludeNativeLibrariesForSelfExtract=true

2) 生成安装包：
   - 若 iscc 在 PATH 中：
     iscc installer.iss
   - 或使用编译器绝对路径（示例）：
     "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" installer.iss

完成后，安装包位于：installer\TransparentTodo-Setup.exe

说明：installer.iss 已使用官方建议的架构标识 x64compatible，避免过时警告。

## 4. 安装与验证
- 默认安装路径：C:\Program Files\TransparentTodo
- 安装完成：
  - 自动创建桌面快捷方式：所有用户桌面 {commondesktop}
  - 在开始菜单程序组创建快捷方式
  - 可选择安装后立即运行应用
- 验证图标：
  - 桌面和开始菜单快捷方式图标来自 EXE 内嵌图标（Assets\AppIcon.ico）
  - 运行后任务栏与窗口图标一致（绿色圆+白色对勾）

## 5. 自定义项
- 安装脚本：<installer.iss>
  - AppVersion：修改版本号
  - AppPublisher/AppPublisherURL：发布者信息
  - SetupIconFile：安装器 UI 图标（当前：Assets\AppIcon.ico）
  - DefaultDirName：默认安装路径（当前：{autopf}\TransparentTodo）
  - ArchitecturesInstallIn64BitMode：当前为 x64compatible
- 应用图标：<TransparentTodo.csproj>
  - <ApplicationIcon>Assets\AppIcon.ico</ApplicationIcon>
  - 替换 Assets\AppIcon.ico 后，重新发布并打包即可生效

## 6. 静默安装与自定义目录
- 静默安装（不显示 UI）：
  TransparentTodo-Setup.exe /VERYSILENT /NORESTART
- 指定安装目录：
  TransparentTodo-Setup.exe /DIR="D:\Apps\TransparentTodo"
- 常用开关（可组合）：
  - /SILENT 或 /VERYSILENT：静默级别
  - /NORESTART：禁止安装程序自动重启
  - /LOG=log.txt：输出安装日志

## 7. 卸载
- 方式一：Windows 设置 -> 应用 -> 已安装的应用（或控制面板 -> 程序与功能）
- 方式二：开始菜单程序组中的卸载快捷方式（若存在）

## 8. 常见问题
- 提示缺少 iscc/iscc.exe：未安装 Inno Setup 或未加入 PATH。可通过 Microsoft Store 或 winget 安装，或用绝对路径执行 ISCC.exe。
- 桌面快捷方式图标没有更新：确认已替换 Assets\AppIcon.ico，并重新执行“发布 + 打包”。
- 安装后找不到程序：检查是否改动了 DefaultDirName 或指定了 /DIR 自定义安装目录。

## 9. 版本与签名（可选）
- 版本号：在 installer.iss 的 AppVersion 中维护；若需要，也可在应用内反映版本号。
- 代码签名：为 Setup.exe 和程序 EXE 签名可降低 SmartScreen 警告。需要有效证书与签名工具（如 signtool）。

——
如需我进一步自动化上述流程（新增打包脚本、自动增量版本、签名流程等），请告诉我你的偏好与证书情况。