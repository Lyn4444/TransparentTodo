; Inno Setup Script for TransparentTodo
; 要求：
; - 安装到规范默认路径（C:\Program Files\TransparentTodo）
; - 安装完成自动创建桌面快捷方式
; - 使用已发布的自包含 EXE（publish 目录）

[Setup]
AppId={{9B8BEA41-0B92-4C86-9DA5-9A53B2C43A57}}
AppName=TransparentTodo
AppVersion=1.0.0
AppPublisher=TransparentTodo
AppCopyright=© TransparentTodo
AppPublisherURL=https://example.com/
DefaultDirName={autopf}\TransparentTodo
DefaultGroupName=TransparentTodo
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\TransparentTodo.exe
OutputDir=installer
OutputBaseFilename=TransparentTodo-Setup
Compression=lzma
SolidCompression=yes
PrivilegesRequired=admin
ArchitecturesInstallIn64BitMode=x64compatible
SetupIconFile=Assets\AppIcon.ico
WizardStyle=modern

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
; 将发布目录中的所有文件复制到安装目录
Source: "bin\Release\net6.0-windows\win-x64\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
; 开始菜单快捷方式
Name: "{group}\TransparentTodo"; Filename: "{app}\TransparentTodo.exe"
; 桌面快捷方式（自动创建，无需勾选项）
Name: "{commondesktop}\TransparentTodo"; Filename: "{app}\TransparentTodo.exe"

[Run]
; 安装完成后提示运行（不阻塞卸载器，不在静默安装时显示）
Filename: "{app}\TransparentTodo.exe"; Description: "启动 TransparentTodo"; Flags: nowait postinstall skipifsilent