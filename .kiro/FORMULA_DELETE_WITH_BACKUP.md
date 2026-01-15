# 配方删除功能增强 - 密码验证和备份

## 功能说明

在删除配方时添加了两层保护：
1. **管理员密码验证** - 防止误删
2. **自动备份** - 删除前备份到Deleted文件夹

## 实现细节

### 1. 密码验证对话框

**文件**: `Curve/Views/Config/AdminPasswordDialog.axaml`

```xaml
<UserControl>
    <StackPanel Spacing="20" Padding="20">
        <TextBlock Text="请输入管理员密码" FontSize="16" FontWeight="Bold" />
        <TextBox x:Name="PasswordBox" PasswordChar="●" Watermark="输入密码" />
        <StackPanel Orientation="Horizontal" Spacing="10">
            <Button Content="确定" Click="OnConfirmClick" />
            <Button Content="取消" Click="OnCancelClick" />
        </StackPanel>
    </StackPanel>
</UserControl>
```

### 2. 删除流程

```
用户点击删除按钮
  ↓
显示确认对话框 ("确定要删除吗？")
  ↓
用户点击"是"
  ↓
显示密码验证对话框
  ↓
用户输入密码
  ↓
验证密码 (admin123)
  ↓
密码正确 → 备份配方到Deleted文件夹
  ↓
执行删除操作
  ↓
显示成功提示
```

### 3. 备份机制

**备份位置**: `{程序根目录}/Deleted/`

**备份文件名格式**: `{配方名}_{时间戳}.json`

例如: `BEV_20250112_131200.json`

**备份流程**:
```csharp
private async Task<bool> BackupFormulaBeforeDelete(string formulaName)
{
    // 1. 创建Deleted文件夹（如果不存在）
    string deletedPath = Path.Combine(Environment.CurrentDirectory, "Deleted");
    Directory.CreateDirectory(deletedPath);
    
    // 2. 生成带时间戳的备份文件名
    string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
    string backupFileName = $"{formulaName}_{timestamp}.json";
    
    // 3. 复制原配方文件到Deleted文件夹
    File.Copy(sourceFilePath, backupFilePath, overwrite: true);
}
```

## 代码修改

### PrintConfigViewModel.cs

#### 新增方法1: ShowAdminPasswordDialog()
```csharp
private async Task<string?> ShowAdminPasswordDialog()
{
    var options = new DialogOptions
    {
        Title = "管理员密码验证",
        ShowInTaskBar = true,
        IsCloseButtonVisible = false,
        StartupLocation = WindowStartupLocation.CenterScreen,
        CanDragMove = true,
        CanResize = false,
    };

    var result = await Dialog.ShowCustomModal<AdminPasswordDialog, object>(
        options: options);

    return result as string;
}
```

#### 新增方法2: BackupFormulaBeforeDelete()
```csharp
private async Task<bool> BackupFormulaBeforeDelete(string formulaName)
{
    try
    {
        // 创建Deleted文件夹
        string deletedPath = Path.Combine(Environment.CurrentDirectory, "Deleted");
        if (!Directory.Exists(deletedPath))
        {
            Directory.CreateDirectory(deletedPath);
        }

        // 生成带时间戳的备份文件名
        string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string backupFileName = $"{formulaName}_{timestamp}.json";
        string backupFilePath = Path.Combine(deletedPath, backupFileName);

        // 获取原配方文件路径
        string sourceFilePath = Path.Combine(FormulasPath, $"{formulaName}.json");

        // 复制到Deleted文件夹
        if (File.Exists(sourceFilePath))
        {
            File.Copy(sourceFilePath, backupFilePath, overwrite: true);
            _logger.Info($"配方已备份: {backupFilePath}");
            return true;
        }

        return true;
    }
    catch (Exception ex)
    {
        _logger.Error(ex, $"备份配方失败: {ex.Message}");
        return false;
    }
}
```

#### 修改方法: DeleteFormula()
```csharp
[RelayCommand]
public async Task DeleteFormula()
{
    // 1. 显示确认对话框
    var result = await MessageBox.ShowAsync(
        $"确定要删除配方 '{SelectedFormulaName}' 吗？此操作不可撤销。",
        "删除确认", button: MessageBoxButton.YesNo);

    if (result != MessageBoxResult.Yes)
        return;

    try
    {
        // 2. 显示密码验证对话框
        var passwordResult = await ShowAdminPasswordDialog();
        if (string.IsNullOrEmpty(passwordResult))
        {
            MainWindow.ShowNotification("密码验证已取消", NotificationType.Warning);
            return;
        }

        // 3. 验证密码
        const string AdminPassword = "admin123";
        if (passwordResult != AdminPassword)
        {
            MainWindow.ShowNotification("密码错误，删除失败", NotificationType.Error);
            return;
        }

        // 4. 备份配方
        var backupResult = await BackupFormulaBeforeDelete(SelectedFormulaName);
        if (!backupResult)
        {
            MainWindow.ShowNotification("备份配方失败，删除已取消", NotificationType.Error);
            return;
        }

        // 5. 执行删除
        var deleteResult = _formulaService.Delete(SelectedFormulaName);
        if (deleteResult.IsError())
        {
            await MessageBox.ShowAsync(deleteResult.Message ?? "删除失败", "错误");
            return;
        }

        // 6. 更新UI
        if (FormulaNames.Count > 0)
        {
            SelectedFormulaName = FormulaNames[0];
        }
        else
        {
            // 创建默认配方
            FormulaNames.Add("0");
            // ...
        }

        MainWindow.ShowNotification($"配方 '{SelectedFormulaName}' 已删除", NotificationType.Success);
    }
    catch (Exception ex)
    {
        MainWindow.ShowNotification("删除配方异常", NotificationType.Error);
        _logger.Error(ex, $"删除配方异常: {ex.Message}");
    }
}
```

## 文件列表

### 新增文件
- `Curve/Views/Config/AdminPasswordDialog.axaml` - 密码验证对话框UI
- `Curve/Views/Config/AdminPasswordDialog.axaml.cs` - 密码验证对话框逻辑

### 修改文件
- `Curve/Views/Printer/PrintConfigViewModel.cs` - 添加删除流程和备份逻辑

## 使用说明

### 用户操作流程
1. 在打印配置界面选择要删除的配方
2. 点击"删除配方"按钮
3. 确认删除对话框中点击"是"
4. 输入管理员密码（默认: admin123）
5. 点击"确定"
6. 系统自动备份配方到Deleted文件夹
7. 删除配方
8. 显示成功提示

### 密码修改
如需修改管理员密码，编辑 `PrintConfigViewModel.cs` 中的：
```csharp
const string AdminPassword = "admin123";  // ← 修改这里
```

### 备份恢复
如需恢复已删除的配方：
1. 打开 `{程序根目录}/Deleted/` 文件夹
2. 找到要恢复的配方文件（格式: `配方名_时间戳.json`）
3. 复制到 `Assets/Formulas/` 文件夹
4. 重启程序

## 日志记录

删除操作会记录以下日志：
```
配方已备份: {程序根目录}/Deleted/{配方名}_{时间戳}.json
删除配方异常: {错误信息}
```

## 安全性考虑

1. **密码验证** - 防止误删
2. **备份保留** - 可恢复已删除的配方
3. **时间戳** - 多次删除同名配方时不会覆盖
4. **日志记录** - 追踪删除操作

## 状态
✅ **IMPLEMENTED** - 配方删除功能已增强
