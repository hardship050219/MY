using System.Collections.ObjectModel;
using System.Linq.Expressions;
using AppZC.MgnDu.Core.Extensions;
using AppZC.MgnDu.Core.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CurveCollect.APP.Models;
using CurveCollect.APP.Serives;
using CurveCollect.APP.Views.Curves.IService;
using CurveCollect.APP.Views.Curves.Model;

namespace CurveCollect.APP.Views.Curves
{
    public partial class CurveRecordViewModel : ViewModelBase
    {
        private CurveRecordQueryPage? _view;
        public void AttachView(CurveRecordQueryPage view) => _view = view;

        private readonly ProductService _productService;

        public CurveRecordViewModel()
        {
            
        }
        
        public CurveRecordViewModel(
            ProductService productService,
            FormulaService<Formula> formulaService
        )
        {
            _productService = productService;
            ProductTypes = formulaService.FormulaNames;
            // 初始化分页设置
            CurrentPage = 1;
        }
        
        #region 依赖服务
        private IExcelExportService? _excelExportService;
        #endregion

        #region 属性
        [ObservableProperty] private List<CurveRecord> allRecords = []; // 所有记录
        [ObservableProperty] private ObservableCollection<CurveRecord> records = []; // 当前页记录

        [ObservableProperty] private ObservableCollection<string> productTypes;

        [ObservableProperty] private List<string> resultTypes = ["OK", "NG", "全部"];
        
        [ObservableProperty] private string selectedProductType;

        [ObservableProperty] private string selectedResultType;

        [ObservableProperty] private DateTime startTime = DateTime.Now.Date;

        [ObservableProperty] private DateTime endTime = DateTime.Now.AddDays(+1).Date;

        [ObservableProperty] private string barcode;

        // 分页相关属性
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(PageInfo))]
        private int currentPage = 1;
        [ObservableProperty] private int pageSize = 15;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(PageInfo))]
        private int totalCount = 0;
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(PageInfo))]
        private int totalPages = 0;
        [ObservableProperty] private bool hasPreviousPage = false;
        [ObservableProperty] private bool hasNextPage = false;

        // 页面大小选项
        public List<int> PageSizeOptions { get; } = [10,15, 20, 50, 100, 200];
        #endregion

        #region 计算属性
        public string PageInfo => $"第 {CurrentPage} 页，共 {TotalPages} 页，总计 {TotalCount} 条记录";
        #endregion

        #region 命令Command
        [RelayCommand]
        private async void QueryAsync()
        {
            try
            {
                Expression<Func<CurveRecord, bool>> predicate = r =>
                    r.Time >= StartTime && r.Time <= EndTime;
                if (!string.IsNullOrWhiteSpace(SelectedProductType))
                {
                    predicate = predicate.AndAlso(r => r.ProductName == SelectedProductType);
                }

                if (!string.IsNullOrWhiteSpace(SelectedResultType) && SelectedResultType != "全部")
                {
                    bool res = SelectedResultType == "OK";
                    predicate = predicate.AndAlso(r => r.Result == res);
                }

                if (!string.IsNullOrWhiteSpace(Barcode))
                {
                    predicate = predicate.AndAlso(r => r.Barcode.Contains(Barcode));
                }

                var result = await _productService.GetRecordsAsync(predicate);

                // 更新所有记录和分页信息
                AllRecords = result;
                TotalCount = AllRecords.Count;
                TotalPages = (int)Math.Ceiling((double)TotalCount / PageSize);
                
                // 重置到第一页
                CurrentPage = 1;
                UpdatePagedRecords();
            }
            catch (Exception e)
            {
                throw; // TODO 处理异常
            }
        }

        [RelayCommand]
        private void Clear()
        {
            AllRecords.Clear();
            Records.Clear();
            TotalCount = 0;
            TotalPages = 0;
            CurrentPage = 1;
        }

        [RelayCommand]
        private void ExportExcel()
        {
            _view?.ExportToExcelAsync();
        }

        // 分页命令
        [RelayCommand]
        private void GoToFirstPage()
        {
            if (CurrentPage != 1)
            {
                CurrentPage = 1;
                UpdatePagedRecords();
            }
        }

        [RelayCommand]
        private void GoToPreviousPage()
        {
            if (HasPreviousPage)
            {
                CurrentPage--;
                UpdatePagedRecords();
            }
        }

        [RelayCommand]
        private void GoToNextPage()
        {
            if (HasNextPage)
            {
                CurrentPage++;
                UpdatePagedRecords();
            }
        }

        [RelayCommand]
        private void GoToLastPage()
        {
            if (CurrentPage != TotalPages)
            {
                CurrentPage = TotalPages;
                UpdatePagedRecords();
            }
        }

        [RelayCommand]
        private void GoToPage()
        {
            if (CurrentPage >= 1 && CurrentPage <= TotalPages)
            {
                UpdatePagedRecords();
            }
        }

        // 更新页面大小
        partial void OnPageSizeChanged(int value)
        {
            if (value > 0)
            {
                TotalPages = (int)Math.Ceiling((double)TotalCount / value);
                if (CurrentPage > TotalPages)
                {
                    CurrentPage = TotalPages > 0 ? TotalPages : 1;
                }
                UpdatePagedRecords();
            }
        }

        // 更新当前页
        partial void OnCurrentPageChanged(int value)
        {
            HasPreviousPage = value > 1;
            HasNextPage = value < TotalPages;
        }

        // 更新分页记录
        private void UpdatePagedRecords()
        {
            if (AllRecords == null || AllRecords.Count == 0)
            {
                Records.Clear();
                return;
            }

            var startIndex = (CurrentPage - 1) * PageSize;
            var endIndex = Math.Min(startIndex + PageSize, AllRecords.Count);
            var pagedRecords = AllRecords.Skip(startIndex).Take(PageSize).ToList();
            
            Records.Clear();
            foreach (var record in pagedRecords)
            {
                Records.Add(record);
            }

            // 更新分页状态
            HasPreviousPage = CurrentPage > 1;
            HasNextPage = CurrentPage < TotalPages;
        }
        #endregion
    }
} 