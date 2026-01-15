# 条码清空方法 - 快速使用指南

## ✅ 已添加3个线程安全方法

**文件**: `Curve/Views/Curves/CustomCtrl/InputSelectorViewModel.cs`  
**编译状态**: ✅ 通过

---

## 🎯 3个方法

### 1️⃣ ClearBarcode() - 异步清空

```csharp
// 异步清空条码，不阻塞调用线程
inputSelectorViewModel.ClearBarcode();
```

**特点**: 异步、不阻塞、适合后台线程

**使用场景**:
```csharp
// 从后台线程调用
Task.Run(() => 
{
    inputSelectorViewModel.ClearBarcode();
});
```

---

### 2️⃣ ClearBarcodeSync() - 同步清空

```csharp
// 同步清空条码，会等待完成
inputSelectorViewModel.ClearBarcodeSync();
```

**特点**: 同步、阻塞、立即完成、智能检测线程

**使用场景**:
```csharp
// 从UI线程调用
[RelayCommand]
private void ClearBarcodeCommand()
{
    inputSelectorViewModel.ClearBarcodeSync();
}

// 从后台线程调用（会等待完成）
Task.Run(() => 
{
    inputSelectorViewModel.ClearBarcodeSync();
    DoNextOperation();  // 条码已清空
});
```

---

### 3️⃣ SetBarcode() - 设置条码

```csharp
// 异步设置条码值
inputSelectorViewModel.SetBarcode("SN123456");

// 设置为空时自动调用ClearBarcode()
inputSelectorViewModel.SetBarcode(null);
```

**特点**: 异步、支持设置值、自动处理空值

**使用场景**:
```csharp
// 从后台线程设置条码
Task.Run(() => 
{
    string barcodeValue = GetBarcodeFromDevice();
    inputSelectorViewModel.SetBarcode(barcodeValue);
});
```

---

## 📊 方法选择

| 需求 | 使用方法 |
|------|---------|
| 后台线程清空条码 | `ClearBarcode()` |
| UI线程清空条码 | `ClearBarcodeSync()` |
| 需要等待完成 | `ClearBarcodeSync()` |
| 设置条码值 | `SetBarcode()` |
| 异步操作 | `ClearBarcode()` 或 `SetBarcode()` |

---

## 💡 常见用法

### 用法1: 扫码完成后清空

```csharp
[RelayCommand]
private void ConfirmInput()
{
    Barcode = InputText;
    InputText = "";
    
    var barcode = Barcode;
    Err = "NG";
    IsError = true;
    OnInputBarcodeFinish?.Invoke(barcode);
    
    // ✅ 清空条码
    ClearBarcode();
}
```

### 用法2: 打印完成后清空

```csharp
// 打印完成
if (printResult)
{
    _logger.Info("打印成功");
    
    // ✅ 清空条码
    inputSelectorViewModel.ClearBarcodeSync();
}
```

### 用法3: 定时清空

```csharp
// 定时清空条码
Task.Run(async () =>
{
    while (true)
    {
        await Task.Delay(5000);  // 每5秒
        inputSelectorViewModel.ClearBarcode();
    }
});
```

### 用法4: 从设备读取

```csharp
// 从设备读取条码
Task.Run(() => 
{
    string barcodeValue = ReadFromDevice();
    inputSelectorViewModel.SetBarcode(barcodeValue);
});
```

---

## 🔐 线程安全保证

✅ **所有方法都是线程安全的**

- 使用 `Dispatcher.UIThread` 确保在UI线程执行
- 使用 `CheckAccess()` 智能检测当前线程
- 完整的异常处理
- 支持从任何线程调用

---

## ✨ 特点

1. **线程安全** - 可以从任何线程调用
2. **异常处理** - 完整的异常处理机制
3. **智能检测** - 自动检测当前线程
4. **灵活选择** - 异步和同步两种方式
5. **易于使用** - 简单的API

---

## 🚀 立即使用

### 步骤1: 获取ViewModel实例

```csharp
// 通过依赖注入获取
private readonly InputSelectorViewModel _inputSelectorViewModel;

public MyClass(InputSelectorViewModel inputSelectorViewModel)
{
    _inputSelectorViewModel = inputSelectorViewModel;
}
```

### 步骤2: 调用方法

```csharp
// 清空条码
_inputSelectorViewModel.ClearBarcode();

// 或者同步清空
_inputSelectorViewModel.ClearBarcodeSync();

// 或者设置条码
_inputSelectorViewModel.SetBarcode("SN123456");
```

---

## 📝 代码示例

### 完整示例

```csharp
public class MyService
{
    private readonly InputSelectorViewModel _inputSelectorViewModel;
    
    public MyService(InputSelectorViewModel inputSelectorViewModel)
    {
        _inputSelectorViewModel = inputSelectorViewModel;
    }
    
    // 扫码完成
    public void OnBarcodeScanned(string barcode)
    {
        _logger.Info($"扫码完成: {barcode}");
        
        // 验证条码
        if (ValidateBarcode(barcode))
        {
            _logger.Info("条码有效");
            
            // 打印
            PrintBarcode(barcode);
            
            // 清空条码
            _inputSelectorViewModel.ClearBarcodeSync();
        }
        else
        {
            _logger.Error("条码无效");
            
            // 异步清空
            _inputSelectorViewModel.ClearBarcode();
        }
    }
    
    // 从设备读取条码
    public void ReadFromDevice()
    {
        Task.Run(() =>
        {
            string barcodeValue = GetBarcodeFromDevice();
            
            // 设置条码
            _inputSelectorViewModel.SetBarcode(barcodeValue);
        });
    }
}
```

---

## ✅ 验证

### 编译检查

```bash
dotnet build
```

**预期**: ✅ 编译通过，无错误

### 功能测试

1. ✅ 从UI线程调用ClearBarcode()
2. ✅ 从后台线程调用ClearBarcode()
3. ✅ 从后台线程调用ClearBarcodeSync()
4. ✅ 从后台线程调用SetBarcode()

---

## 📞 常见问题

### Q: 应该使用哪个方法？

A: 
- 后台线程: 使用 `ClearBarcode()` 或 `SetBarcode()`
- UI线程: 使用 `ClearBarcodeSync()`
- 需要等待: 使用 `ClearBarcodeSync()`

### Q: 这些方法是线程安全的吗？

A: 是的，所有方法都是线程安全的。使用Dispatcher确保在UI线程执行。

### Q: 可以从后台线程调用吗？

A: 可以，所有方法都支持从任何线程调用。

### Q: 如果异常会怎样？

A: 异常会被捕获并记录到Debug输出，不会导致应用崩溃。

---

## 🎓 最佳实践

1. **选择合适的方法** - 根据场景选择异步或同步
2. **异常处理** - 方法内部已处理异常
3. **日志记录** - 在调用前添加日志
4. **避免频繁调用** - 只在需要时调用

---

**修改完成时间**: 2025年1月12日  
**编译状态**: ✅ 通过  
**可立即使用**: ✅ 是

