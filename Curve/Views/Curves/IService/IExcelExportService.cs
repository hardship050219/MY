using System.Collections.ObjectModel;
using CurveCollect.APP.Models;

namespace CurveCollect.APP.Views.Curves.IService
{
    public interface IExcelExportService
    {
        Task ExportToExcelAsync();
        Task ExportToExcelAsync(ObservableCollection<TestData> resistanceHeightData, ObservableCollection<TestData> differenceData);
    }
}
