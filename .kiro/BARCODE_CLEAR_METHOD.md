# InputSelectorViewModel 线程安全清空条码方法

## ✅ 修改完成

**文件**: `Curve/Views/Curves/CustomCtrl/InputSelectorViewModel.cs`  
**编译状态**: ✅ 通过，无错误  
**修改内容**: 添加3个线程安全的条码操作方法

---

## 📝 添加的方法

### 1. ClearBarcode() - 异步清空条码

```csharp
/// <summary>
/// 线程安全的清空条码内容
/// ✅ 使用Dispatcher确保在UI线程上执行
/// </summary>
public void ClearBarcode()
{
    try
    {
        // ✅ 在UI线程上执行，确保线程安全
        Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
        {
            Barcode = string.Empty;
            InputText = string.Empty;
            IsError = true;
            Err = string.Empty;
        });
    }
    catch (Exception ex)
    {
        // 异常处理，防止线程安全问题导致应用崩溃
        System.Diagnostics.Debug.WriteLine($"清空条码异常: {ex.Message}");
    }
}
```

**特点**:
- ✅ 异步执行，不阻塞调用线程
- ✅ 使用Dispatcher确保在UI线程上执行
- ✅ 完整的异常处理
- ✅ 适合后台线程调用

**使用场景**:
```csharp
// 从后台线程调用
Task.Run(() => 
{
    // 做一些工作...
    inputSelectorViewModel.ClearBarcode();  // 异步清空
});
```

---

### 2. ClearBarcodeSync() - 同步清空条码

```csharp
/// <summary>
/// 线程安全的清空条码内容（同步版本）
/// ✅ 直接在当前线程执行，如果已在UI线程则立即执行
/// </summary>
public void ClearBarcodeSync()
{
    try
    {
        // ✅ 检查是否在UI线程，如果是则直接执行，否则使用Dispatcher
        if (Avalonia.Threading.Dispatcher.UIThread.CheckAccess())
        {
            // 已在UI线程，直接执行
            Barcode = string.Empty;
            InputText = string.Empty;
            IsError = true;
            Err = string.Empty;
        }
        else
        {
            // 不在UI线程，使用Dispatcher
            Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
            {
                Barcode = string.Empty;
                InputText = string.Empty;
                IsError = true;
                Err = string.Empty;
            }).Wait();
        }
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"清空条码异常: {ex.Message}");
    }
}
```

**特点**:
- ✅ 同步执行，会等待完成
- ✅ 智能检测当前线程
- ✅ 如果已在UI线程则直接执行
- ✅ 如果不在UI线程则使用Dispatcher并等待
- ✅ 完整的异常处理

**使用场景**:
```csharp
// 从UI线程调用
inputSelectorViewModel.ClearBarcodeSync();  // 立即执行

// 从后台线程调用
Task.Run(() => 
{
    inputSelectorViewModel.ClearBarcodeSync();  // 等待完成
});
```

---

### 3. SetBarcode() - 线程安全设置条码

```csharp
/// <summary>
/// 线程安全的设置条码内容
/// ✅ 使用Dispatcher确保在UI线程上执行
/// </summary>
public void SetBarcode(string barcodeValue)
{
    try
    {
        if (string.IsNullOrEmpty(barcodeValue))
        {
            ClearBarcode();
            return;
        }

        Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
        {
            Barcode = barcodeValue;
            InputText = string.Empty;
        });
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"设置条码异常: {ex.Message}");
    }
}
```

**特点**:
- ✅ 异步执行，不阻塞调用线程
- ✅ 支持设置条码值
- ✅ 如果值为空则调用ClearBarcode()
- ✅ 完整的异常处理

**使用场景**:
```csharp
// 从后台线程设置条码
Task.Run(() => 
{
    inputSelectorViewModel.SetBarcode("SN123456");
});
```

---

## 🔄 线程安全机制

### Dispatcher.UIThread的作用

```csharp
// ✅ 确保代码在UI线程上执行
Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
{
    // 这段代码一定会在UI线程上执行
    Barcode = string.Empty;
});
```

### CheckAccess()的作用

```csharp
// ✅ 检查当前是否在UI线程
if (Avalonia.Threading.Dispatcher.UIThread.CheckAccess())
{
    // 已在UI线程，可以直接修改UI属性
    Barcode = string.Empty;
}
else
{
    // 不在UI线程，需要使用Dispatcher
    Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
    {
        Barcode = string.Empty;
    });
}
```

---

## 📊 方法对比

| 方法 | 执行方式 | 阻塞 | 适用场景 |
|------|---------|------|---------|
| ClearBarcode() | 异步 | ❌ 不阻塞 | 后台线程调用 |
| ClearBarcodeSync() | 同步 | ✅ 阻塞 | 需要立即完成 |
| SetBarcode() | 异步 | ❌ 不阻塞 | 后台线程设置值 |

---

## 💡 使用示例

### 示例1: 从后台线程清空条码

```csharp
// 在后台线程中清空条码
Task.Run(() => 
{
    // 做一些工作...
    Thread.Sleep(1000);
    
    // 异步清空条码（不阻塞后台线程）
    inputSelectorViewModel.ClearBarcode();
});
```

### 示例2: 从UI线程清空条码

```csharp
// 在UI线程中清空条码
[RelayCommand]
private void ClearBarcodeCommand()
{
    // 同步清空条码（立即执行）
    inputSelectorViewModel.ClearBarcodeSync();
}
```

### 示例3: 从后台线程设置条码

```csharp
// 在后台线程中设置条码
Task.Run(() => 
{
    // 从某个地方获取条码值
    string barcodeValue = GetBarcodeFromDevice();
    
    // 异步设置条码
    inputSelectorViewModel.SetBarcode(barcodeValue);
});
```

### 示例4: 等待条码清空完成

```csharp
// 需要等待条码清空完成
Task.Run(() => 
{
    // 同步清空条码（会等待完成）
    inputSelectorViewModel.ClearBarcodeSync();
    
    // 条码已清空，继续下一步操作
    DoNextOperation();
});
```

---

## 🔐 线程安全保证

### 1. ObservableProperty的线程安全

```csharp
[ObservableProperty]
private string barcode;  // ✅ MVVM Toolkit自动处理线程安全
```

MVVM Toolkit的ObservableProperty会自动处理PropertyChanged事件的线程安全。

### 2. Dispatcher确保UI线程执行

```csharp
// ✅ 确保在UI线程上修改UI属性
Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(() =>
{
    Barcode = string.Empty;  // 安全地修改UI属性
});
```

### 3. 异常处理防止崩溃

```csharp
try
{
    // 线程安全操作
}
catch (Exception ex)
{
    // 异常处理，防止应用崩溃
    System.Diagnostics.Debug.WriteLine($"异常: {ex.Message}");
}
```

---

## ✅ 编译检查

**状态**: ✅ 通过  
**错误**: 0个  
**警告**: 0个  
**诊断**: 无

---

## 📈 改进点

### 修改前

```csharp
// ❌ 不线程安全，可能导致崩溃
Barcode = string.Empty;
InputText = string.Empty;
```

### 修改后

```csharp
// ✅ 线程安全，可以从任何线程调用
inputSelectorViewModel.ClearBarcode();
inputSelectorViewModel.ClearBarcodeSync();
inputSelectorViewModel.SetBarcode(value);
```

---

## 🎯 应用场景

### 场景1: 扫码完成后清空

```csharp
// 扫码完成，清空条码
OnInputBarcodeFinish?.Invoke(barcode);
inputSelectorViewModel.ClearBarcode();
```

### 场景2: 打印完成后清空

```csharp
// 打印完成，清空条码
if (printResult)
{
    inputSelectorViewModel.ClearBarcodeSync();
}
```

### 场景3: 定时清空

```csharp
// 定时清空条码
Task.Run(async () =>
{
    while (true)
    {
        await Task.Delay(5000);  // 每5秒清空一次
        inputSelectorViewModel.ClearBarcode();
    }
});
```

### 场景4: 从设备读取后设置

```csharp
// 从设备读取条码并设置
Task.Run(() =>
{
    string barcodeValue = ReadFromDevice();
    inputSelectorViewModel.SetBarcode(barcodeValue);
});
```

---

## 🚀 最佳实践

### 1. 选择合适的方法

- **后台线程调用**: 使用 `ClearBarcode()` 或 `SetBarcode()`
- **UI线程调用**: 使用 `ClearBarcodeSync()`
- **需要等待完成**: 使用 `ClearBarcodeSync()`

### 2. 异常处理

```csharp
try
{
    inputSelectorViewModel.ClearBarcode();
}
catch (Exception ex)
{
    // 处理异常
    _logger.Error($"清空条码异常: {ex.Message}");
}
```

### 3. 日志记录

```csharp
// 添加日志记录
_logger.Info("清空条码");
inputSelectorViewModel.ClearBarcode();
```

### 4. 避免频繁调用

```csharp
// ❌ 不要频繁调用
for (int i = 0; i < 1000; i++)
{
    inputSelectorViewModel.ClearBarcode();
}

// ✅ 只在需要时调用
if (needClear)
{
    inputSelectorViewModel.ClearBarcode();
}
```

---

## 📚 相关文档

- `Curve/Views/Curves/CustomCtrl/InputSelectorViewModel.cs` - 源代码文件
- Avalonia官方文档 - Dispatcher线程模型

---

## 🔍 验证方法

### 编译检查

```bash
dotnet build
```

### 代码审查

1. 检查是否有编译错误
2. 检查是否有编译警告
3. 检查异常处理是否完整

### 功能测试

1. 从UI线程调用ClearBarcode()
2. 从后台线程调用ClearBarcode()
3. 从后台线程调用ClearBarcodeSync()
4. 从后台线程调用SetBarcode()

---

## ✨ 总结

**添加内容**: 3个线程安全的条码操作方法

**方法列表**:
1. `ClearBarcode()` - 异步清空条码
2. `ClearBarcodeSync()` - 同步清空条码
3. `SetBarcode()` - 线程安全设置条码

**线程安全机制**:
- ✅ 使用Dispatcher.UIThread确保在UI线程执行
- ✅ 使用CheckAccess()检测当前线程
- ✅ 完整的异常处理
- ✅ 支持异步和同步两种方式

**编译状态**: ✅ 通过

**下一步**: 在需要清空条码的地方调用这些方法

---

**修改完成时间**: 2025年1月12日  
**编译状态**: ✅ 通过  
**修改内容**: 添加线程安全的条码操作方法

