# 项目编码规范和标准

**项目**: 压机曲线数据采集与分析系统  
**更新日期**: 2025年1月12日  
**维护者**: Kiro AI Assistant

---

## 📋 重要编码规范

### 1. Result 对象使用规范 ⭐ **重要**

#### ❌ 错误写法
```csharp
// 不要使用方法调用
return Result.Ok();
return Result.Err("错误信息");
```

#### ✅ 正确写法
```csharp
// 使用静态属性
return Result.OK;
return Result.Err("错误信息");
```

#### 说明
- `Result.OK` 是一个**静态属性**，不是方法
- 不能使用 `Result.Ok()` 的方式调用
- `Result.Err()` 仍然是方法，需要传入错误信息

#### 示例
```csharp
public Result Delete(string formulaName)
{
    try
    {
        // ... 删除逻辑 ...
        return Result.OK;  // ✅ 正确
    }
    catch (Exception ex)
    {
        return Result.Err($"删除失败: {ex.Message}");  // ✅ 正确
    }
}

public Result Rename(string oldName, string newName)
{
    if (string.IsNullOrWhiteSpace(newName))
    {
        return Result.Err("新名称不能为空");  // ✅ 正确
    }
    
    // ... 重命名逻辑 ...
    return Result.OK;  // ✅ 正确
}
```

---

## 🔍 Result 对象详解

### Result 类型

| 类型 | 用途 | 示例 |
|------|------|------|
| `Result` | 表示操作成功或失败 | `return Result.OK;` |
| `Result<T>` | 表示操作成功或失败，并返回值 | `return new Result<Formula>(formula);` |

### Result 属性和方法

| 成员 | 类型 | 说明 | 示例 |
|------|------|------|------|
| `OK` | 静态属性 | 表示操作成功 | `return Result.OK;` |
| `Err(string)` | 静态方法 | 表示操作失败 | `return Result.Err("错误信息");` |
| `IsOk()` | 实例方法 | 检查是否成功 | `if (result.IsOk()) { }` |
| `IsError()` | 实例方法 | 检查是否失败 | `if (result.IsError()) { }` |
| `Message` | 属性 | 获取错误信息 | `string msg = result.Message;` |
| `Value` | 属性 | 获取返回值（Result<T>） | `var value = result.Value;` |

### 使用模式

#### 模式1：简单成功/失败
```csharp
public Result Delete(string name)
{
    try
    {
        // 执行删除操作
        File.Delete(path);
        return Result.OK;  // ✅ 成功
    }
    catch (Exception ex)
    {
        return Result.Err($"删除失败: {ex.Message}");  // ❌ 失败
    }
}
```

#### 模式2：检查结果
```csharp
var result = _service.Delete("formula");
if (result.IsError())
{
    await MessageBox.ShowAsync(result.Message);
    return;
}
// 继续处理成功情况
```

#### 模式3：返回值
```csharp
public Result<Formula> Get(string name)
{
    try
    {
        var formula = LoadFormula(name);
        return formula;  // 隐式转换为 Result<Formula>
    }
    catch (Exception ex)
    {
        return Result.Err($"加载失败: {ex.Message}");
    }
}

// 使用
var result = _service.Get("formula");
if (result.IsOk())
{
    var formula = result.Value;
    // 使用formula
}
```

---

## 📝 其他编码规范

### 命名规范

#### 类名
```csharp
// ✅ 正确：PascalCase
public class FormulaService { }
public class PrintConfigViewModel { }
public class RenameFormulaDialog { }
```

#### 方法名
```csharp
// ✅ 正确：PascalCase
public Result Delete(string name) { }
public async Task RenameFormula() { }
public void SyncNames(string newName) { }
```

#### 属性名
```csharp
// ✅ 正确：PascalCase
public string Name { get; set; }
public bool CanDeleteFormula { get; set; }

// ✅ 正确：ObservableProperty使用_前缀
[ObservableProperty] private string _name;
[ObservableProperty] private bool _canDeleteFormula;
```

#### 局部变量
```csharp
// ✅ 正确：camelCase
var formulaName = "MyFormula";
var result = _service.Delete(formulaName);
```

### 注释规范

#### XML文档注释
```csharp
/// <summary>
/// 删除配方文件
/// </summary>
/// <param name="formulaName">配方名称</param>
/// <returns>操作结果</returns>
public Result Delete(string formulaName)
{
    // ...
}
```

#### 行内注释
```csharp
// 删除文件
fileInfo.Delete();

// 清除缓存
if (Caches.ContainsKey(fullPath))
{
    Caches.Remove(fullPath);
}
```

### 异常处理规范

#### ✅ 正确做法
```csharp
try
{
    // 执行操作
    File.Delete(path);
    return Result.OK;
}
catch (Exception ex)
{
    // 记录异常
    _logger.Error(ex, "删除文件失败: {}", path);
    // 返回错误结果
    return Result.Err($"删除失败: {ex.Message}");
}
```

#### ❌ 错误做法
```csharp
// 不要吞掉异常
try
{
    File.Delete(path);
}
catch { }

// 不要直接抛出异常
throw new Exception("删除失败");
```

### 验证规范

#### ✅ 正确做法
```csharp
public Result Rename(string oldName, string newName)
{
    // 验证输入
    if (string.IsNullOrWhiteSpace(newName))
    {
        return Result.Err("新名称不能为空");
    }
    
    if (Exists(newName))
    {
        return Result.Err("名称已存在");
    }
    
    // 执行操作
    // ...
    return Result.OK;
}
```

#### ❌ 错误做法
```csharp
// 不要使用异常进行流程控制
try
{
    if (string.IsNullOrWhiteSpace(newName))
        throw new ArgumentException("新名称不能为空");
}
catch (ArgumentException ex)
{
    return Result.Err(ex.Message);
}
```

---

## 🎯 MVVM 规范

### ViewModel 属性

#### ✅ 正确做法
```csharp
[ObservableProperty]
private bool canDeleteFormula = false;

[ObservableProperty]
private string selectedFormulaName = "";
```

#### 属性变化通知
```csharp
[ObservableProperty]
[NotifyPropertyChangedFor(nameof(PrintDisplayMode))]
private bool isTestPrint = false;

public string PrintDisplayMode => IsTestPrint ? "标签重打" : "测试打印";
```

### 命令

#### ✅ 正确做法
```csharp
[RelayCommand]
public async Task DeleteFormula()
{
    // 异步操作
    await MessageBox.ShowAsync("确定删除吗？");
}

[RelayCommand]
public void PrintTest()
{
    // 同步操作
    _printService.Print(Formula.PrintFormula);
}
```

---

## 🔄 代码审查检查清单

在提交代码前，检查以下项目：

- [ ] 所有 `Result.Ok()` 都改为 `Result.OK`
- [ ] 所有异常都被正确处理
- [ ] 所有输入都被验证
- [ ] 所有方法都有XML文档注释
- [ ] 所有类名都是PascalCase
- [ ] 所有方法名都是PascalCase
- [ ] 所有属性都是PascalCase
- [ ] 所有局部变量都是camelCase
- [ ] 没有硬编码的魔法数字
- [ ] 没有TODO注释未完成
- [ ] 代码能够编译通过
- [ ] 没有编译警告

---

## 📚 参考资源

### 相关文件

- FormulaService: `Curve/Serives/FormulaService.cs`
- PrintConfigViewModel: `Curve/Views/Printer/PrintConfigViewModel.cs`
- Formula: `Curve/Models/Formula.cs`

### 相关文档

- 项目分析: `.kiro/project-analysis.md`
- 配方管理完成报告: `.kiro/FORMULA_MANAGEMENT_COMPLETE.md`

---

## 🔔 重要提醒

### Result.OK vs Result.Ok()

这是一个**常见的错误**，需要特别注意：

```csharp
// ❌ 错误 - 会导致编译错误
return Result.Ok();

// ✅ 正确 - 使用静态属性
return Result.OK;
```

**记住**: `Result.OK` 是**属性**，不是**方法**！

---

**最后更新**: 2025年1月12日  
**维护者**: Kiro AI Assistant  
**版本**: 1.0
