# High-Performance Sensitive Word System (Unity)
**高性能加密敏感词过滤系统**

> **Namespace**: `com.flochen.sensitive-filter`  
> **Author**: Flochen  
> **Version**: 1.0.0

专为 Unity 打造的高性能敏感词过滤方案。采用 **DFA 算法** (Trie树) 实现，支持 **0GC (零垃圾回收)** 运行时检测，内置 **XOR 加密** 保护词库安全，并支持 **跳词检测**（忽略空格、标点等干扰字符）。

本项目已完美适配 **VContainer**，支持 `IStartable` 自启动与 `IDisposable` 资源管理。

---

## ✨ 核心特性 (Features)

* **⚡ 极致性能 (0GC)**：
    * 核心算法基于 `Span<char>` 和 `stackalloc` 实现。
    * 使用双缓冲策略：短文本使用**栈内存**，长文本使用 **`ArrayPool`**，避免产生 GC。
* **🛡️ 智能过滤 (Noise Skipping)**：
    * 支持“跳词”检测机制。
    * 自动忽略空格、标点、特殊符号等噪音。
    * *示例*：输入 `"尼 玛 的"` 或 `"尼.玛&的"` 均可被精准识别并屏蔽。
* **⚙️ 灵活配置 (ScriptableObject)**：
    * 使用配置文件管理密钥和路径，无需重新编译代码。
    * 支持自定义分隔符（支持可见字符如 `|`）。
* **🔒 数据安全**：
    * 词库在 Editor 端打包时自动进行 **XOR 加密**。
    * Runtime 端自动解密，防止敏感词库明文暴露。
* **🛠️ 完善的工作流**：
    * 内置 **脏数据清洗工具** (LexiconCleaner)。
    * 内置 **二进制打包工具** (Packer)。

---

## 📂 目录结构

```text
com.flochen.sensitive-filter/
├── package.json                  <-- 包描述文件
├── README.md                     <-- 说明文档
├── Editor/
│   ├── Sensitive.Editor.asmdef   <-- 编辑器程序集
│   ├── SensitivePacker.cs        <-- [工具] 加密打包器 (Tools菜单)
│   ├── LexiconCleaner.cs         <-- [工具] 脏数据清洗器 (右键菜单)
│   └── ConfigCreator.cs          <-- [工具] 配置文件生成器
├── Runtime/
│   ├── Sensitive.Runtime.asmdef  <-- 运行时程序集
│   ├── SensitiveSettings.cs      <-- [配置] ScriptableObject 定义
│   ├── SensitiveConfig.cs        <-- [配置] 静态桥接类
│   └── SensitiveManager.cs       <-- [核心] 实现 IStartable, IDisposable
├── RawData/
│   └── Sensitive-lexicon/        <-- [源文件] 原始 txt 词库 (不进包)
└── Resources/
    ├── SensitiveSettings.asset   <-- [配置] 配置文件
    └── SensitiveData/            <-- [生成物] 加密 bytes 文件

```

---

## ⚙️ 配置指南 (Configuration)

本项目使用 `ScriptableObject` 进行配置。

### 1. 创建配置文件

* **方式 A**: 右键 Project 窗口 -> **Create** -> **敏感词系统** -> **创建配置文件**。
* **方式 B**: 顶部菜单 **Tools** -> **敏感词系统** -> **创建配置文件**。
* **注意**: 文件名必须为 `SensitiveSettings`。

### 2. 参数说明

* **Secret Key String**: 加密密钥（需与打包时一致）。
* **Separator**: 词库分隔符（推荐 `|`，留空代表 `\0`）。

---

## 🛠️ 编辑器工具 (Editor Tools)

### 1. 脏数据清洗工具 (Cleaner)

* **功能**: 清洗乱码、去重、格式化 `.txt` 词库。
* **使用**: Project 窗口选中 txt 文件 -> **右键** -> **敏感词系统 - 清洗选中文件**。

### 2. 加密打包工具 (Packer)

* **功能**: 将 `RawData` 下的词库打包成二进制文件。
* **使用**: 顶部菜单 **Tools** -> **敏感词系统** -> **构建加密词库**。

---

## 🚀 集成指南 (VContainer Integration)

### 1. 注册服务 (LifetimeScope)

`SensitiveManager` 实现了 `IStartable` 和 `IDisposable` 接口。
在 VContainer 中，使用 **`RegisterEntryPoint`** 可以同时完成以下工作：

1. 注册为**单例 (Singleton)**。
2. 在容器启动时自动调用 **`Start()`**（加载并解密词库）。
3. 在容器销毁时自动调用 **`Dispose()`**（清理资源）。
4. 允许其他类通过 `[Inject]` 注入它。

```csharp
using VContainer;
using VContainer.Unity;
using SensitiveWordSystem;

public class GameLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        // ✅ 一行代码完成所有注册
        // 自动调用 Start() 初始化，自动绑定为 SensitiveManager 供注入
        builder.Register<SensitiveManager>(Lifetime.Singleton)
    }
}

```

### 2. 业务调用 (Injection)

在业务逻辑（如 UI 控制器、聊天系统）中，直接注入使用。

```csharp
using UnityEngine;
using VContainer;
using SensitiveWordSystem;

public class ChatController : MonoBehaviour
{
    private readonly SensitiveManager _sensitiveManager;

    // VContainer 构造函数/方法注入
    [Inject]
    public void Construct(SensitiveManager sensitiveManager)
    {
        _sensitiveManager = sensitiveManager;
    }

    public void OnSubmit(string input)
    {
        // 核心功能：过滤敏感词
        // Mask 参数可选，默认为 '*'
        string cleanText = _sensitiveManager.Filter(input, '*');

        // 核心功能：仅检测是否包含 (性能更高)
        bool hasSensitive = _sensitiveManager.Contains(input);

        Debug.Log($"原句: {input}");
        Debug.Log($"过滤: {cleanText}");
    }
}

```

---

## 📝 性能与原理

* **自启动与资源管理**:
* 实现 `IStartable`：游戏启动时自动完成 Trie 树构建。
* 实现 `IDisposable`：场景卸载或游戏退出时自动清理内存引用。


* **双缓冲内存管理**:
* **<= 1024 字符**: 使用 **Stack (栈)** 内存，速度极快，零 GC。
* **> 1024 字符**: 从 **`ArrayPool` (内存池)** 租借数组，用完即还。


* **DFA 算法**: 采用 Trie 树结构，查找速度与词库大小无关，仅与文本长度相关。

---

## 🤝 依赖项

* Unity 2021.3+
* **VContainer** (必须)
* .NET Standard 2.1