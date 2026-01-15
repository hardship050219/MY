using System.Text;
using Curve.Algorithm;
using CurveCollect.APP.Views.Curves.Model;

namespace CurveCollect.APP.Views.Curves.helper;

public class CurveJudgeHelper
{
    public static (bool isOK, string log) JudgeCurveWithRecipe(
        List<(double X, double Y)> curvePoints,
        PressHead recipe,
        string curveName = "待测曲线")
    {
        bool curveResult = true;
        StringBuilder sb = new StringBuilder();

        sb.AppendLine($"▶ 曲线【{curveName}】判定开始");
        // 遍历所有包络线组
        for (int i = 0; i < recipe.EnvelopeGroups.Count; i++)
        {
            var envelopeVM = recipe.EnvelopeGroups[i];

            if (!envelopeVM.IsEnabled || envelopeVM.Points.Count < 2)
                continue;

            List<(double X, double Y)> envelopePoints =
                envelopeVM.Points.Select(p => (p.X, p.Y)).ToList();

            bool hasIntersection = CurveHelper.HasIntersection(curvePoints, envelopePoints);
            bool isValid = true;

            if (envelopeVM.LineStyle == "虚线")
            {
                if (!hasIntersection)
                {
                    isValid = false;
                    sb.AppendLine($"❌ 包络线【组{i + 1}】为虚线但无交点");
                }
            }
            else // 实线：不能有交点
            {
                if (hasIntersection)
                {
                    isValid = false;
                    sb.AppendLine($"❌ 包络线【组{i + 1}】为实线但有交点");
                }
            }

            curveResult = curveResult && isValid;
        }

        if (curveResult)
            sb.AppendLine($"✅ 曲线【{curveName}】判定通过");
        else
            sb.AppendLine($"❌ 曲线【{curveName}】判定失败");

        return (curveResult, sb.ToString());
    }
}