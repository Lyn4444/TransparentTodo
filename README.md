# 透明桌面TODO应用

这是一个使用WPF(.NET)开发的透明桌面TODO应用程序。

## 功能特点

- ✅ 透明无边框窗口设计
- ✅ 固定宽度400px，最小高度400px，可根据内容自动调整高度
- ✅ 美观的阴影效果
- ✅ 支持添加、删除TODO项目
- ✅ 复选框标记完成状态
- ✅ 中文使用宋体，英文使用Times New Roman字体
- ✅ 窗口置顶显示
- ✅ 可拖拽移动窗口

## 运行要求

- Windows操作系统
- .NET 6.0 或更高版本

## 安装.NET SDK

如果您的系统没有安装.NET SDK，请访问以下链接下载安装：
https://dotnet.microsoft.com/download

## 运行应用

1. 确保已安装.NET 6.0 SDK
2. 在项目目录中打开命令提示符或PowerShell
3. 运行以下命令：

```bash
dotnet run
```

或者先构建项目：

```bash
dotnet build
dotnet run
```

## 使用说明

1. 应用启动后会显示一个透明的TODO窗口
2. 在输入框中输入新的TODO项目，点击"添加"按钮或按Enter键添加
3. 点击复选框可以标记任务为完成状态
4. 点击"删除"按钮可以删除对应的TODO项目
5. 拖拽标题栏可以移动窗口位置
6. 点击右上角的"×"按钮关闭应用

## 项目结构

- `TransparentTodo.csproj` - 项目文件
- `App.xaml` / `App.xaml.cs` - 应用程序入口
- `MainWindow.xaml` / `MainWindow.xaml.cs` - 主窗口界面和逻辑
- `README.md` - 说明文档