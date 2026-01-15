# 缓存导致的数据丢失 - 快速修复

## 问题
产品A有数据 → 切换到B → 切换回A → A的数据消失

## 根本原因
`FormulaService` 的缓存机制导致加载的是旧数据，而不是磁盘上的新数据。

## 修复内容

### 修复1：FormulaService.cs - Save方法
```csharp
public Result Save(TFormula formula, string filePath = "")
{
    // ... 保存逻辑 ...
    var result = _configManager.SaveConfig(formula);
    
    // ✅ 新增：保存后清除缓存
    if (result.IsOk() && context.SavePath != null)
    {
        var fullPath = context.SavePath;
        if (Caches.ContainsKey(fullPath))
        {
            Caches.Remove(fullPath);  // 清除缓存
        }
    }
    
    return result;
}
```

### 修复2：FormulaService.cs - SaveAs和SaveAsName方法
```csharp
public Result SaveAs(TFormula formula, string path)
{
    var result = _configManager.SaveConfig(formula, path);
    
    // ✅ 新增：保存后清除缓存
    if (result.IsOk() && Caches.ContainsKey(path))
    {
        Caches.Remove(path);
    }
    
    return result;
}

public Result SaveAsName(TFormula formula, string key)
{
    var fileName = key.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
        ? key
        : $"{key}.json";
    var fullPath = $"{BasePath}/{fileName}";
    var result = _configManager.SaveConfig(formula, fullPath);
    
    // ✅ 新增：保存后清除缓存
    if (result.IsOk() && Caches.ContainsKey(fullPath))
    {
        Caches.Remove(fullPath);
    }
    
    return result;
}
```

### 修复3：CurveJudgeViewModel.cs - OnSelectedFormulaNameChanged
```csharp
// ❌ 旧代码
_logger.Info($"清空所有包络线数据...");
ClearAllEnvelopeData();  // 这行要删除！

// ✅ 新代码
// 不需要在这里清空，ApplyPressHeadRecipe会处理
```

## 工作原理

### 缓存问题
```
保存A的数据到磁盘
  ↓
缓存中的A对象仍然是旧的
  ↓
切换到B再切换回A
  ↓
FormulaService.Get("A") 返回缓存中的旧对象
  ↓
数据丢失！❌
```

### 修复后
```
保存A的数据到磁盘
  ↓
清除缓存中的A对象 ✓
  ↓
切换到B再切换回A
  ↓
FormulaService.Get("A") 从磁盘重新加载 ✓
  ↓
数据正确显示！✓
```

## 测试验证

```
1. 产品A → 添加包络线 → 保存
2. 切换到产品B
3. 切换回产品A
4. ✓ 验证：包络线数据应该显示出来
```

## 已应用的修改

✅ `Curve/Serives/FormulaService.cs` - 所有Save方法
✅ `Curve/Views/Curves/CurveJudgeViewModel.cs` - OnSelectedFormulaNameChanged

## 关键点

1. **缓存清除**：保存后必须清除缓存
2. **从磁盘加载**：下次加载时会从磁盘重新读取
3. **数据一致性**：确保内存和磁盘的数据同步
