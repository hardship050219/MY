# SPC控制限配置功能设计文档

## 概述

本设计文档描述了SPC控制限配置功能的技术实现方案。该功能允许用户在系统配置界面中自定义SPC控制限参数,并在保存后实时刷新图表显示。

## 架构

### 系统架构图

```
┌─────────────────────────────────────────────────────────────┐
│                    用户界面层                                  │
│  ┌──────────────────────────────────────────────────────┐   │
│  │  SystemConfigPage.axaml (新增SPC配置选项卡)            │   │
│  │  - 电阻控制限配置                                       │   │
│  │  - 高度控制限配置                                       │   │
│  │  - 差值控制限配置                                       │   │
│  │  - SPC常数配置                                         │   │
│  └──────────────────────────────────────────────────────┘   │
│                          ↕                                   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │  SystemConfigViewModel                                │   │
│  │  - SPC配置属性绑定                                      │   │
│  │  - 保存配置命令                                         │   │
│  │  - 配置验证逻辑                                         │   │
│  └──────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────┘
                          ↕
┌─────────────────────────────────────────────────────────────┐
│                    配置管理层                                  │
│  ┌──────────────────────────────────────────────────────┐   │
│  │  SystemConfigModel (扩展)                             │   │
│  │  + SPCConfig SPCConfig                                │   │
│  └──────────────────────────────────────────────────────┘   │
│                          ↕                                   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │  SystemConfigManager                                  │   │
│  │  - 保存/加载配置到JSON文件                              │   │
│  └──────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────┘
                          ↕
┌─────────────────────────────────────────────────────────────┐
│                    业务逻辑层                                  │
│  ┌──────────────────────────────────────────────────────┐   │
│  │  TestDataCollectionService                            │   │
│  │  - 使用配置的SPC参数计算控制限                           │   │
│  │  - 触发SPC数据重新计算                                  │   │
│  └──────────────────────────────────────────────────────┘   │
│                          ↕                                   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │  NewMainPageViewModel                                 │   │
│  │  - 监听配置变更事件                                      │   │
│  │  - 重新绘制图表                                         │   │
│  └──────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────┘
```

## 组件和接口

### 1. SPCConfig 配置模型

```csharp
/// <summary>
/// SPC控制限配置
/// </summary>
public class SPCConfig
{
    // SPC常数配置
    public double A2 { get; set; } = 0.577;  // XBar图控制限系数
    public double D3 { get; set; } = 0.0;    // R图下控制限系数
    public double D4 { get; set; } = 2.114;  // R图上控制限系数
    
    // 电阻控制限配置
    public MeasurementLimitsConfig ResistanceLimits { get; set; } = new();
    
    // 高度控制限配置
    public MeasurementLimitsConfig HeightLimits { get; set; } = new();
    
    // 差值控制限配置
    public MeasurementLimitsConfig DifferenceLimits { get; set; } = new();
}

/// <summary>
/// 单个测量类型的控制限配置
/// </summary>
public class MeasurementLimitsConfig
{
    // XBar图配置
    public ControlLimitMode XBarMode { get; set; } = ControlLimitMode.AutoCalculate;
    public double? XBarCL { get; set; }   // 手动设置的中心线
    public double? XBarUCL { get; set; }  // 手动设置的上控制限
    public double? XBarLCL { get; set; }  // 手动设置的下控制限
    
    // R图配置
    public ControlLimitMode RMode { get; set; } = ControlLimitMode.AutoCalculate;
    public double? RCL { get; set; }      // 手动设置的中心线
    public double? RUCL { get; set; }     // 手动设置的上控制限
    public double? RLCL { get; set; }     // 手动设置的下控制限
}

/// <summary>
/// 控制限模式
/// </summary>
public enum ControlLimitMode
{
    AutoCalculate,  // 自动计算
    ManualSet       // 手动设置
}
```

### 2. SystemConfigModel 扩展

```csharp
public class SystemConfigModel
{
    // ... 现有属性 ...
    
    /// <summary>
    /// SPC控制限配置
    /// </summary>
    public SPCConfig SPCConfig { get; set; } = new();
}
```

### 3. TestDataCollectionService 接口扩展

```csharp
public partial class TestDataCollectionService : ObservableObject
{
    private SPCConfig _spcConfig;
    
    /// <summary>
    /// 更新SPC配置并重新计算控制限
    /// </summary>
    public void UpdateSPCConfig(SPCConfig config)
    {
        _spcConfig = config;
        RecalculateAllControlLimits();
    }
    
    /// <summary>
    /// 重新计算所有控制限
    /// </summary>
    private void RecalculateAllControlLimits()
    {
        // 重新计算电阻SPC数据
        CalculateControlLimits(ResistanceSPCData, _spcConfig.ResistanceLimits);
        
        // 重新计算高度SPC数据
        CalculateControlLimits(HeightSPCData, _spcConfig.HeightLimits);
        
        // 重新计算差值SPC数据
        CalculateControlLimits(DifferenceSPCData, _spcConfig.DifferenceLimits);
        
        // 触发属性变更通知
        OnPropertyChanged(nameof(ResistanceSPCData));
        OnPropertyChanged(nameof(HeightSPCData));
        OnPropertyChanged(nameof(DifferenceSPCData));
    }
    
    /// <summary>
    /// 计算控制限(支持配置)
    /// </summary>
    private void CalculateControlLimits(
        ObservableCollection<SPCData> spcDataCollection,
        MeasurementLimitsConfig limitsConfig)
    {
        if (spcDataCollection.Count == 0)
            return;
        
        // 根据配置模式决定使用计算值还是手动值
        double xBarCL, xBarUCL, xBarLCL;
        double rCL, rUCL, rLCL;
        
        if (limitsConfig.XBarMode == ControlLimitMode.ManualSet && 
            limitsConfig.XBarCL.HasValue)
        {
            // 使用手动设置的值
            xBarCL = limitsConfig.XBarCL.Value;
            xBarUCL = limitsConfig.XBarUCL ?? xBarCL;
            xBarLCL = limitsConfig.XBarLCL ?? xBarCL;
        }
        else
        {
            // 自动计算
            xBarCL = spcDataCollection.Average(x => x.XBar);
            double rAvg = spcDataCollection.Average(x => x.Range);
            xBarUCL = xBarCL + _spcConfig.A2 * rAvg;
            xBarLCL = xBarCL - _spcConfig.A2 * rAvg;
        }
        
        if (limitsConfig.RMode == ControlLimitMode.ManualSet && 
            limitsConfig.RCL.HasValue)
        {
            // 使用手动设置的值
            rCL = limitsConfig.RCL.Value;
            rUCL = limitsConfig.RUCL ?? rCL;
            rLCL = limitsConfig.RLCL ?? rCL;
        }
        else
        {
            // 自动计算
            rCL = spcDataCollection.Average(x => x.Range);
            rUCL = _spcConfig.D4 * rCL;
            rLCL = _spcConfig.D3 * rCL;
        }
        
        // 应用控制限到所有数据点
        foreach (var spcData in spcDataCollection)
        {
            spcData.XBarCL = xBarCL;
            spcData.XBarUCL = xBarUCL;
            spcData.XBarLCL = xBarLCL;
            spcData.RCL = rCL;
            spcData.RUCL = rUCL;
            spcData.RLCL = rLCL;
            spcData.IsOutOfControl = spcData.XBar > xBarUCL || spcData.XBar < xBarLCL;
        }
    }
}
```

### 4. SystemConfigViewModel 扩展

```csharp
public partial class SystemConfigViewModel : ViewModelBase
{
    // SPC常数配置
    [ObservableProperty] private double spcA2 = 0.577;
    [ObservableProperty] private double spcD3 = 0.0;
    [ObservableProperty] private double spcD4 = 2.114;
    
    // 电阻控制限配置
    [ObservableProperty] private ControlLimitMode resistanceXBarMode = ControlLimitMode.AutoCalculate;
    [ObservableProperty] private double? resistanceXBarCL;
    [ObservableProperty] private double? resistanceXBarUCL;
    [ObservableProperty] private double? resistanceXBarLCL;
    [ObservableProperty] private ControlLimitMode resistanceRMode = ControlLimitMode.AutoCalculate;
    [ObservableProperty] private double? resistanceRCL;
    [ObservableProperty] private double? resistanceRUCL;
    [ObservableProperty] private double? resistanceRLCL;
    
    // 高度控制限配置(类似结构)
    // ... 省略 ...
    
    // 差值控制限配置(类似结构)
    // ... 省略 ...
    
    // 计算属性:是否启用手动输入
    public bool IsResistanceXBarManual => ResistanceXBarMode == ControlLimitMode.ManualSet;
    public bool IsResistanceRManual => ResistanceRMode == ControlLimitMode.ManualSet;
    
    [RelayCommand]
    private void SaveConfig()
    {
        var config = new SystemConfigModel
        {
            // ... 现有配置 ...
            
            SPCConfig = new SPCConfig
            {
                A2 = SpcA2,
                D3 = SpcD3,
                D4 = SpcD4,
                ResistanceLimits = new MeasurementLimitsConfig
                {
                    XBarMode = ResistanceXBarMode,
                    XBarCL = ResistanceXBarCL,
                    XBarUCL = ResistanceXBarUCL,
                    XBarLCL = ResistanceXBarLCL,
                    RMode = ResistanceRMode,
                    RCL = ResistanceRCL,
                    RUCL = ResistanceRUCL,
                    RLCL = ResistanceRLCL
                },
                // ... 高度和差值配置 ...
            }
        };
        
        Global.CurSystemConfig = config;
        SystemConfigManager.Save(config);
        
        // 通知TestDataCollectionService更新配置
        NotifySPCConfigChanged(config.SPCConfig);
        
        MainWindow.ShowToast("系统配置保存成功!!!");
    }
    
    private void NotifySPCConfigChanged(SPCConfig config)
    {
        // 通过消息机制通知TestDataCollectionService
        WeakReferenceMessenger.Default.Send(new SPCConfigChangedMessage(config));
    }
    
    [RelayCommand]
    private void ResetSPCConfig()
    {
        // 重置为默认值
        SpcA2 = 0.577;
        SpcD3 = 0.0;
        SpcD4 = 2.114;
        
        ResistanceXBarMode = ControlLimitMode.AutoCalculate;
        ResistanceRMode = ControlLimitMode.AutoCalculate;
        // ... 重置其他配置 ...
    }
}
```

### 5. 消息传递机制

```csharp
/// <summary>
/// SPC配置变更消息
/// </summary>
public class SPCConfigChangedMessage
{
    public SPCConfig Config { get; }
    
    public SPCConfigChangedMessage(SPCConfig config)
    {
        Config = config;
    }
}
```

### 6. NewMainPageViewModel 监听配置变更

```csharp
public partial class NewMainPageViewModel : ViewModelBase
{
    public NewMainPageViewModel(...)
    {
        // ... 现有初始化 ...
        
        // 注册SPC配置变更消息
        WeakReferenceMessenger.Default.Register<SPCConfigChangedMessage>(this, OnSPCConfigChanged);
    }
    
    private void OnSPCConfigChanged(object recipient, SPCConfigChangedMessage message)
    {
        _logger?.Info("收到SPC配置变更通知,刷新图表");
        
        // 通知TestDataCollectionService更新配置
        _testDataService.UpdateSPCConfig(message.Config);
        
        // 图表会通过PropertyChanged事件自动刷新
    }
}
```

## 数据模型

### SPCConfig 数据结构

```json
{
  "SPCConfig": {
    "A2": 0.577,
    "D3": 0.0,
    "D4": 2.114,
    "ResistanceLimits": {
      "XBarMode": "AutoCalculate",
      "XBarCL": null,
      "XBarUCL": null,
      "XBarLCL": null,
      "RMode": "AutoCalculate",
      "RCL": null,
      "RUCL": null,
      "RLCL": null
    },
    "HeightLimits": {
      "XBarMode": "AutoCalculate",
      "XBarCL": null,
      "XBarUCL": null,
      "XBarLCL": null,
      "RMode": "AutoCalculate",
      "RCL": null,
      "RUCL": null,
      "RLCL": null
    },
    "DifferenceLimits": {
      "XBarMode": "AutoCalculate",
      "XBarCL": null,
      "XBarUCL": null,
      "XBarLCL": null,
      "RMode": "AutoCalculate",
      "RCL": null,
      "RUCL": null,
      "RLCL": null
    }
  }
}
```

## 正确性属性

*属性是一个特征或行为,应该在系统的所有有效执行中保持为真。属性作为人类可读规范和机器可验证正确性保证之间的桥梁。*

### 属性 1: 配置持久化一致性

*对于任何* 有效的SPC配置,保存后重新加载应该得到相同的配置值
**验证: 需求 1.1, 1.2**

### 属性 2: 控制限顺序约束

*对于任何* 控制限配置,必须满足 UCL >= CL >= LCL
**验证: 需求 6.2**

### 属性 3: SPC常数正数约束

*对于任何* SPC常数配置,A2、D3、D4必须为正数
**验证: 需求 6.1**

### 属性 4: 模式切换一致性

*对于任何* 测量类型,当模式从"手动设置"切换到"自动计算"时,控制限应该重新计算
**验证: 需求 5.2, 5.3**

### 属性 5: 配置变更传播

*对于任何* SPC配置变更,TestDataCollectionService应该收到通知并重新计算控制限
**验证: 需求 4.1, 4.2**

### 属性 6: 图表刷新同步

*对于任何* 控制限重新计算,所有相关图表应该在UI线程中刷新
**验证: 需求 4.3, 4.4, 4.5**

### 属性 7: 默认值有效性

*对于任何* 新安装或配置重置,系统应该使用SPC标准默认值(A2=0.577, D3=0.0, D4=2.114)
**验证: 需求 1.3, 7.3**

### 属性 8: 配置验证完整性

*对于任何* 无效的配置输入,系统应该阻止保存并显示错误提示
**验证: 需求 6.3, 6.4**

## 错误处理

### 配置加载错误
- 配置文件损坏: 使用默认配置并记录错误日志
- 配置文件缺失: 创建默认配置文件
- 配置格式错误: 使用默认配置并提示用户

### 配置保存错误
- 文件写入失败: 显示错误提示,保留旧配置
- 磁盘空间不足: 显示错误提示

### 配置验证错误
- 控制限顺序错误: 显示"UCL必须大于等于CL,CL必须大于等于LCL"
- SPC常数为负: 显示"SPC常数必须为正数"
- 必填字段为空: 显示"请填写所有必填字段"

### 图表刷新错误
- 数据为空: 跳过刷新,记录日志
- UI线程异常: 捕获异常,记录日志,不影响其他功能

## 测试策略

### 单元测试

1. **SPCConfig模型测试**
   - 测试默认值是否正确
   - 测试序列化和反序列化

2. **配置验证测试**
   - 测试控制限顺序验证
   - 测试SPC常数正数验证
   - 测试边界值

3. **控制限计算测试**
   - 测试自动计算模式
   - 测试手动设置模式
   - 测试模式切换

### 集成测试

1. **配置保存和加载测试**
   - 测试配置保存到文件
   - 测试配置从文件加载
   - 测试配置文件不存在的情况

2. **配置变更传播测试**
   - 测试配置变更消息发送
   - 测试TestDataCollectionService接收消息
   - 测试图表刷新

3. **UI交互测试**
   - 测试模式切换时输入框启用/禁用
   - 测试保存按钮在验证错误时禁用
   - 测试重置功能

### 属性测试

1. **配置持久化属性测试**
   - 生成随机有效配置
   - 保存并重新加载
   - 验证配置一致性

2. **控制限约束属性测试**
   - 生成随机控制限值
   - 验证UCL >= CL >= LCL约束

3. **配置变更传播属性测试**
   - 生成随机配置变更
   - 验证所有订阅者都收到通知

## 性能考虑

1. **配置加载**: 在应用启动时一次性加载,缓存在内存中
2. **配置保存**: 异步保存到文件,不阻塞UI线程
3. **控制限计算**: 仅在配置变更或新数据到达时计算,避免重复计算
4. **图表刷新**: 使用Dispatcher.UIThread.Post确保在UI线程执行,批量刷新避免频繁重绘

## 安全考虑

1. **配置文件权限**: 确保配置文件只能被应用程序读写
2. **输入验证**: 严格验证用户输入,防止注入攻击
3. **默认值安全**: 使用SPC标准默认值,确保系统在任何情况下都能正常工作

## 部署考虑

1. **向后兼容**: 旧版本配置文件应该能够正常加载,缺失的字段使用默认值
2. **配置迁移**: 提供配置迁移工具,将旧格式转换为新格式
3. **文档更新**: 更新用户手册,说明SPC配置功能的使用方法
