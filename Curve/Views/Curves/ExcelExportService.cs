using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using ClosedXML.Excel;
using CurveCollect.APP.Models;
using CurveCollect.APP.Views.Curves.IService;
using Ursa.Controls;
using ZC.IOC;

namespace CurveCollect.APP.Views.Curves;

/// <summary>
/// Excel导出服务实现
/// </summary>
public class ExcelExportService : IExcelExportService
{
    /// <summary>
    /// 导出到Excel（原有方法，保持兼容性）
    /// </summary>
    public async Task ExportToExcelAsync()
    {
        await MessageBox.ShowAsync("请使用带参数的导出方法");
    }

    /// <summary>
    /// 导出测试数据到Excel
    /// </summary>
    /// <param name="resistanceHeightData">电阻高度数据</param>
    /// <param name="differenceData">差值数据</param>
    public async Task ExportToExcelAsync(ObservableCollection<TestData> resistanceHeightData, ObservableCollection<TestData> differenceData)
    {
        try
        {
            // 获取主窗口 - 尝试多种方式
            Window? mainWindow = null;
            
            try
            {
                mainWindow = App.Core.IOC.Get<MainWindow>();
            }
            catch
            {
                // 如果IOC获取失败，尝试从Application获取
                if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
                {
                    mainWindow = desktop.MainWindow;
                }
            }
            
            if (mainWindow == null)
            {
                await MessageBox.ShowAsync("无法获取主窗口");
                return;
            }

            // 生成默认文件名
            string dateStr = DateTime.Now.ToString("yyyy_MMdd_HHmmss");
            
            // 使用文件保存对话框
            var storageProvider = mainWindow.StorageProvider;
            var file = await storageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "导出测试数据到Excel",
                SuggestedFileName = $"测试数据_{dateStr}.xlsx",
                FileTypeChoices = new[]
                {
                    new FilePickerFileType("Excel文件")
                    {
                        Patterns = new[] { "*.xlsx" }
                    }
                }
            });

            if (file == null)
                return; // 用户取消了保存

            // 创建Excel工作簿
            using var workbook = new XLWorkbook();
            
            // 导出电阻和高度数据
            if (resistanceHeightData.Count > 0)
            {
                var sheet1 = workbook.Worksheets.Add("电阻和高度测试结果");
                
                // 设置表头
                sheet1.Cell(1, 1).Value = "序号";
                sheet1.Cell(1, 2).Value = "型号";
                sheet1.Cell(1, 3).Value = "电阻(MΩ)";
                sheet1.Cell(1, 4).Value = "高度(mm)";
                sheet1.Cell(1, 5).Value = "测试结果";
                sheet1.Cell(1, 6).Value = "测试时间";

                // 设置表头样式
                var headerRange = sheet1.Range(1, 1, 1, 6);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // 添加数据
                int row = 2;
                foreach (var item in resistanceHeightData)
                {
                    sheet1.Cell(row, 1).Value = item.ProductNumber;
                    sheet1.Cell(row, 2).Value = item.ProductModel;
                    sheet1.Cell(row, 3).Value = item.ResistanceValue;
                    sheet1.Cell(row, 4).Value = item.HeightValue;
                    sheet1.Cell(row, 5).Value = item.ResultText;
                    sheet1.Cell(row, 6).Value = item.TestTime.ToString("yyyy-MM-dd HH:mm:ss");
                    
                    // 根据测试结果设置行颜色
                    if (item.ResultText == "NG")
                    {
                        sheet1.Range(row, 1, row, 6).Style.Fill.BackgroundColor = XLColor.LightPink;
                    }
                    else if (item.ResultText == "OK")
                    {
                        sheet1.Range(row, 1, row, 6).Style.Fill.BackgroundColor = XLColor.LightGreen;
                    }
                    
                    row++;
                }

                // 自动调整列宽
                sheet1.Columns().AdjustToContents();
            }

            // 导出差值数据
            if (differenceData.Count > 0)
            {
                var sheet2 = workbook.Worksheets.Add("差值测试结果");
                
                // 设置表头
                sheet2.Cell(1, 1).Value = "序号";
                sheet2.Cell(1, 2).Value = "型号";
                sheet2.Cell(1, 3).Value = "差值(mm)";
                sheet2.Cell(1, 4).Value = "测试结果";
                sheet2.Cell(1, 5).Value = "测试时间";

                // 设置表头样式
                var headerRange = sheet2.Range(1, 1, 1, 5);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // 添加数据
                int row = 2;
                foreach (var item in differenceData)
                {
                    sheet2.Cell(row, 1).Value = item.ProductNumber;
                    sheet2.Cell(row, 2).Value = item.ProductModel;
                    sheet2.Cell(row, 3).Value = item.DifferenceValue;
                    sheet2.Cell(row, 4).Value = item.ResultText;
                    sheet2.Cell(row, 5).Value = item.TestTime.ToString("yyyy-MM-dd HH:mm:ss");
                    
                    // 根据测试结果设置行颜色
                    if (item.ResultText == "NG")
                    {
                        sheet2.Range(row, 1, row, 5).Style.Fill.BackgroundColor = XLColor.LightPink;
                    }
                    else if (item.ResultText == "OK")
                    {
                        sheet2.Range(row, 1, row, 5).Style.Fill.BackgroundColor = XLColor.LightGreen;
                    }
                    
                    row++;
                }

                // 自动调整列宽
                sheet2.Columns().AdjustToContents();
            }

            // 如果没有数据，创建一个空的工作表
            if (resistanceHeightData.Count == 0 && differenceData.Count == 0)
            {
                var emptySheet = workbook.Worksheets.Add("无数据");
                emptySheet.Cell(1, 1).Value = "没有可导出的数据";
            }

            // 保存文件
            await using var stream = await file.OpenWriteAsync();
            workbook.SaveAs(stream);
            
            // 显示成功消息
            MainWindow.ShowNotification($"数据导出成功！\n电阻高度数据: {resistanceHeightData.Count} 条\n差值数据: {differenceData.Count} 条");
        }
        catch (Exception ex)
        {
            await MessageBox.ShowAsync($"导出失败: {ex.Message}");
        }
    }
}