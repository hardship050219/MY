using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CurveCollect.APP.Models;
using CurveCollect.APP.Views.Curves.IService;
using SqlSugar;
using Ursa.Controls;

namespace CurveCollect.APP.Views.Curves;

/// <summary>
/// 新的数据查询页面ViewModel
/// </summary>
public partial class NewRecordQueryViewModel : ViewModelBase
{
    /// <summary>
    /// 电阻和高度的产品表格数据
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<TestData> resistanceHeightTableData = [];

    /// <summary>
    /// 差值的产品表格数据
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<TestData> differenceTableData = [];

    /// <summary>
    /// 结果类型选项
    /// </summary>
    [ObservableProperty]
    private List<string> resultTypes = ["全部", "OK", "NG"];
    
    /// <summary>
    /// 选中的结果类型
    /// </summary>
    [ObservableProperty]
    private string selectedResultType = "全部";

    /// <summary>
    /// 开始时间
    /// </summary>
    [ObservableProperty]
    private DateTime startTime = DateTime.Now.Date;

    /// <summary>
    /// 结束时间
    /// </summary>
    [ObservableProperty]
    private DateTime endTime = DateTime.Now.AddDays(1).Date;

    /// <summary>
    /// 是否正在查询
    /// </summary>
    [ObservableProperty]
    private bool isQuerying = false;

    /// <summary>
    /// 查询状态文本
    /// </summary>
    [ObservableProperty]
    private string queryStatusText = "准备查询";

    public NewRecordQueryViewModel()
    {
        // 设置默认时间范围为今天
        StartTime = DateTime.Now.Date;
        EndTime = DateTime.Now.AddDays(1).Date;
    }

    /// <summary>
    /// 查询命令
    /// </summary>
    [RelayCommand]
    private async Task QueryAsync()
    {
        try
        {
            IsQuerying = true;
            QueryStatusText = "正在查询...";

            // 获取数据库客户端
            var dbClient = (ISqlSugarClient)App.Core.IOC.Get(typeof(ISqlSugarClient));

            // 查询电阻和高度数据
            var resistanceHeightQuery = dbClient.Queryable<ResistanceHeightRecord>()
                .Where(r => r.TestTime >= StartTime && r.TestTime <= EndTime);

            // 根据结果类型过滤电阻高度数据
            if (!string.IsNullOrWhiteSpace(SelectedResultType) && SelectedResultType != "全部")
            {
                bool isOK = SelectedResultType == "OK";
                short resultValue = (short)(isOK ? 1 : 2);
                resistanceHeightQuery = resistanceHeightQuery.Where(r => r.OverallResult == resultValue);
            }

            var resistanceHeightRecords = await resistanceHeightQuery
                .OrderByDescending(r => r.TestTime)
                .ToListAsync();

            // 查询差值数据
            var differenceQuery = dbClient.Queryable<DifferenceRecord>()
                .Where(r => r.TestTime >= StartTime && r.TestTime <= EndTime);

            // 根据结果类型过滤差值数据
            if (!string.IsNullOrWhiteSpace(SelectedResultType) && SelectedResultType != "全部")
            {
                bool isOK = SelectedResultType == "OK";
                short resultValue = (short)(isOK ? 1 : 2);
                differenceQuery = differenceQuery.Where(r => r.DifferenceResult == resultValue);
            }

            var differenceRecords = await differenceQuery
                .OrderByDescending(r => r.TestTime)
                .ToListAsync();

            // 转换电阻高度数据
            var resistanceHeightData = new List<TestData>();
            foreach (var record in resistanceHeightRecords)
            {
                resistanceHeightData.Add(new TestData
                {
                    ProductNumber = record.ProductNumber,
                    ProductModel = record.ProductModel,
                    ResistanceValue = record.ResistanceValue,
                    ResistanceResult = record.ResistanceResult,
                    HeightValue = record.HeightValue,
                    HeightResult = record.HeightResult,
                    TestTime = record.TestTime,
                    DifferenceValue = 0,
                    DifferenceResult = 0
                });
            }

            // 转换差值数据
            var differenceData = new List<TestData>();
            foreach (var record in differenceRecords)
            {
                differenceData.Add(new TestData
                {
                    ProductNumber = record.ProductNumber,
                    ProductModel = record.ProductModel,
                    DifferenceValue = record.DifferenceValue,
                    DifferenceResult = record.DifferenceResult,
                    TestTime = record.TestTime,
                    ResistanceValue = 0,
                    ResistanceResult = 0,
                    HeightValue = 0,
                    HeightResult = 0
                });
            }

            // 更新UI数据
            ResistanceHeightTableData.Clear();
            foreach (var item in resistanceHeightData)
            {
                ResistanceHeightTableData.Add(item);
            }

            DifferenceTableData.Clear();
            foreach (var item in differenceData)
            {
                DifferenceTableData.Add(item);
            }

            QueryStatusText = $"查询完成 - 电阻高度: {resistanceHeightData.Count} 条, 差值: {differenceData.Count} 条";
        }
        catch (Exception ex)
        {
            QueryStatusText = $"查询失败: {ex.Message}";
            await MessageBox.ShowAsync($"查询失败: {ex.Message}");
        }
        finally
        {
            IsQuerying = false;
        }
    }

    /// <summary>
    /// 清空命令
    /// </summary>
    [RelayCommand]
    private void Clear()
    {
        ResistanceHeightTableData.Clear();
        DifferenceTableData.Clear();
        QueryStatusText = "数据已清空";
    }

    /// <summary>
    /// 导出命令
    /// </summary>
    [RelayCommand]
    private async Task ExportAsync()
    {
        try
        {
            if (ResistanceHeightTableData.Count == 0 && DifferenceTableData.Count == 0)
            {
                await MessageBox.ShowAsync("没有数据可导出！");
                return;
            }

            // 直接创建导出服务实例
            var exportService = new ExcelExportService();
            await exportService.ExportToExcelAsync(ResistanceHeightTableData, DifferenceTableData);
        }
        catch (Exception ex)
        {
            await MessageBox.ShowAsync($"导出失败: {ex.Message}");
        }
    }
}