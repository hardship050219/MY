using System.Collections.ObjectModel;
using AppZC.MgnDu.Core.Models;
using AppZC.MgnDu.Core.Services;
using Avalonia.Controls.Notifications;
using CommunityToolkit.Mvvm.ComponentModel;
using CurveCollect.APP.Models;
using CurveCollect.APP.Serives;
using CurveCollect.APP.Views.Curves.Model;
using INET.Tools;
using Ursa.Controls;
using ZC;
using ZC.IOC;
using PrintRecipe = CurveCollect.APP.Models.PrintRecipe;

namespace CurveCollect.APP.Views.Curves.CustomCtrl;

public partial class ModelSelectorViewModel:ViewModelBase
{
    [ObservableProperty] private ObservableCollection<string> _formulaNames = [];
    [ObservableProperty] private string? _selectedFormulaName;
    private static readonly string FormulasPath = Environment.CurrentDirectory + "/Assets/Formulas";

    [ObservableProperty]
    private CurveRecipe selectedcurveRecipe;

    public short ProdId { get; set; } = -1;
    
    [ObservableProperty]
    private PrintRecipe selectedPrintRecipe;
    
    [ObservableProperty]
    private Formula selectedformula;
    
    public required FormulaService<Formula> FormulaService { get; init; }

    public event Action<Formula>? ModelChanged;

    public bool ChangeProduct(short formulaId)
    {
        // 通过ID获取配方名称
        var formulaName = FormulaService.GetFormulaNameById(formulaId);
        
        if (formulaName == null)
        {
            _logger.Error("当前型号:[{0}] 上位机未配置！！！", formulaId);
            return false;
        }

        // 如果已经是当前配方，则不需要切换
        if (SelectedFormulaName == formulaName)
        {
            ProdId=formulaId;
            return false;
        }

        // 切换到新配方
        SelectedFormulaName = formulaName;
        return true;
        
    }

   async partial void OnSelectedFormulaNameChanged(string? formulaName)
    {
        try
        {
            if (string.IsNullOrEmpty(formulaName))
            {
                return;
            }
            var result = FormulaService.Get(formulaName);
            if (result.IsError())
            {
                await MessageBox.ShowAsync(result.Message ?? "", "错误！");
                return;
            }
            result.Value!.Name = formulaName;
            result.Value!.PrintFormula ??= new PrintRecipe();
            var formula = result.Value;
            if (string.IsNullOrEmpty(formula.PrintFormula.Name))
            {
                formula.PrintFormula.Name =formulaName;
            }
            _logger.Info($"切换型号:{formulaName}");
            Selectedformula = result.Value!;
            SelectedcurveRecipe = Selectedformula.CurveFormula;
            SelectedPrintRecipe = Selectedformula.PrintFormula;
            Global.CurCurveRecipe = Selectedformula.CurveFormula;
            Global.CurPrintRecipe = Selectedformula.PrintFormula;
            Global.CurFormula = Selectedformula;
            short.TryParse(formulaName,out var formulaId);
            if (formulaId != 0)
            {
                ProdId =formulaId;
                _logger.Info($"型号:[{ProdId}]切换成功");
            }
            ModelChanged?.Invoke(Selectedformula); // ✅ 外部响应
        }
        catch (Exception e)
        {
            _logger.Error(e);
           MainWindow.ShowNotification($"型号切换异常:[{e.Message}]", NotificationType.Error);
        }
    }
    
    [ObservableProperty]
    private string title="型号选择";
    
    
    private readonly AppLogger _logger;
    public ModelSelectorViewModel(
        [Inject(Name = "型号选择服务")]AppLogger logger,
        FormulaService<Formula> formulaService)
    {
        
        _logger = logger;
        FormulaService = formulaService;
        /*FormulaNames = (Directory.Exists(FormulasPath)
            ? new ObservableCollection<string>(Directory.GetFiles(FormulasPath).Select(Path.GetFileNameWithoutExtension)!)
            : [])!;*/
        FormulaNames =formulaService.FormulaNames;
        if (FormulaNames.Count>0)
        {
            SelectedFormulaName = FormulaNames[0];
        }
    }
    
    public ModelSelectorViewModel()
    {
        FormulaNames = (Directory.Exists(FormulasPath)
            ? new ObservableCollection<string>(Directory.GetFiles(FormulasPath).Select(Path.GetFileNameWithoutExtension)!)
            : [])!;
        if (FormulaNames.Count>0)
        {
            SelectedFormulaName = FormulaNames[0];
        }
        else
        {
            
        }
      
    }
    
}