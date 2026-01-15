using AppZC.MgnDu.Core.Models;
using CurveCollect.APP.Models;
using CurveCollect.APP.Views.Curves.Model;
using CurveCollect.APP.Views.SystemConfig;
using PrintRecipe = CurveCollect.APP.Models.PrintRecipe;

namespace CurveCollect.APP;

public class Global
{
    public static CurveRecipe CurCurveRecipe { get; set; }
    
    public static PrintRecipe CurPrintRecipe { get; set; }
    
    public static Formula CurFormula { get; set; }
    
    public static SystemConfigModel  CurSystemConfig { get; set; }

    public static DeviceMode Mode
    {
        get { return CurSystemConfig.WorkMode; }
    }
}