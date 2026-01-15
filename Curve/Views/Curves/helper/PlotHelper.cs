using AppZC.MgnDu.Core.Models.Enums;
using CurveCollect.APP.Views.Curves.Model;
using CurveCollect.APP.Views.SystemConfig;
using INET.Tools;
using ScottPlot;
using ScottPlot.Plottables;
using SkiaSharp;
namespace CurveCollect.APP.Views.Curves.helper
{
    public class PlotHelper
    {
        /// <summary>
        /// 过滤数据，只保留最大压力之前的部分（包含最大压力点）
        /// </summary>
        private static (float[] x, float[] y) FilterToMaxPressure(float[] x, float[] y)
        {
            if (x == null || y == null || x.Length == 0 || y.Length == 0 || x.Length != y.Length)
                return (x, y);

            // 找到最大压力值的索引
            int maxIndex = 0;
            float maxPressure = y[0];
            for (int i = 1; i < y.Length; i++)
            {
                if (y[i] > maxPressure)
                {
                    maxPressure = y[i];
                    maxIndex = i;
                }
            }

            // 如果最大值不在最后，则截取数组
            if (maxIndex < y.Length - 1)
            {
                float[] newX = new float[maxIndex + 1];
                float[] newY = new float[maxIndex + 1];
                Array.Copy(x, newX, maxIndex + 1);
                Array.Copy(y, newY, maxIndex + 1);
                return (newX, newY);
            }

            return (x, y);
        }

        public static List<Coordinates> GeneratePressureDisplacementCurve(int pointCount = 100)
        {
            var list = new List<Coordinates>();
            double maxDisplacement = 10.0;
            double step = maxDisplacement / pointCount;
            for (int i = 0; i < pointCount; i++)
            {
                double x = i * step;
                double y;
                if (x <= 3) // 线性弹性阶段
                {
                    y = 10 * x; // 斜率为10 MPa/mm
                }
                else if (x <= 7) // 屈服平台
                {
                    y = 30 + 5 * Math.Sin((x - 3) * Math.PI / 4); // 平缓波动
                }
                else // 极限后下降
                {
                    y = 35 - 5 * (x - 7); // 快速下降
                    y = Math.Max(y, 0); // 不允许负压
                }
                list.Add(new Coordinates { X = Math.Round(x, 2), Y = Math.Round(y, 2) });
            }
            return list;
        }


        public static string GetName(int HeadID)
        {
            string name = HeadID.ToString();
            if (Global.Mode==DeviceMode.四头)
            {
                if (HeadID==1)
                {
                    name = "L1";
                }

                if (HeadID==2)
                {
                    name = "L2";
                }

                if (HeadID == 3)
                {
                    name = "R1";
                }

                if (HeadID == 4)
                {
                    name = "R2";
                }
            }

            if (Global.Mode == DeviceMode.三头)
            {
                if (HeadID==1)
                {
                    name = "L";
                }

                if (HeadID==2)
                {
                    name = "M";
                }

                if (HeadID == 3)
                {
                    name = "R";
                }
            }
            if (Global.Mode == DeviceMode.双头)
            {
                if (HeadID==1)
                {
                    name = "L";
                }

                if (HeadID==2)
                {
                    name = "R";
                }
            }
            
            if (Global.Mode == DeviceMode.单头)
            {
                if (HeadID==1)
                {
                    name = "1";
                }
            }
            
            return name;
        }
        
        public static SingleHeadViewModel InitPlot(SingleHeadViewModel model,List<Coordinates> list=null)
        {
            list ??= new List<Coordinates>();
            list.Add(new Coordinates { X = 0, Y = 0 });
            /*if (list.Count<=0)
            {
                list = GeneratePressureDisplacementCurve();
            }*/
            var avaPlot = model.AvaPlot;
            var plt = avaPlot.Plot;

            string  name= GetName(model.HeadID);
          
            string title = $"{name}压力-位移曲线";
            model.Title = title;
            /*plt.Title(title);
            // 自定义标题样式
            plt.Axes.Title.Label.FontName = "Microsoft YaHei"; // 字体
            plt.Axes.Title.Label.FontSize = 24;                // 字号
            plt.Axes.Title.Label.Bold = true;                  // 加粗
            plt.Axes.Title.Label.ForeColor = Colors.DarkBlue;  // 颜色
            plt.Axes.Title.Label.Rotation = 0;*/

            plt.XLabel("位移/mm");
            plt.Axes.Bottom.Label.FontName = "SimSun";
            plt.Axes.Bottom.Label.FontSize = 15;
            plt.Axes.Bottom.Label.Italic = true;
            plt.Axes.Bottom.Label.ForeColor = Colors.DarkGreen;

            plt.YLabel("压力/KN");
            plt.Axes.Left.Label.FontName = "SimSun";
            plt.Axes.Left.Label.FontSize = 15;
            plt.Axes.Left.Label.Bold = true;
            plt.Axes.Left.Label.ForeColor = Colors.IndianRed;

           var maxDisplacement  = list.Max(r=>r.X);
           var maxPressure = list.Max(r=>r.Y);
           Coordinates maxPressurePoint = list.OrderByDescending(p => p.Y).First();
           // 自动匹配支持中文的字体
           string chineseFont = SKFontManager.Default.MatchCharacter('汉').FamilyName;
            avaPlot.Plot.Font.Automatic(); //这里面要小写  不能用属性！！！
            // 添加最大压力点的标注
            var marker = plt.Add.Marker(maxPressurePoint.X, maxPressurePoint.Y, color: Colors.Red, size: 10);
            // 添加固定在右上角的注释（像素坐标）
            /*var annotation = plt.Add.Annotation(
                    $"最大压力:{maxPressure:F2}KN\n最大位移:{maxDisplacement:F2}mm"
            );
            
            double plotWidth = avaPlot.Bounds.Width;
            double plotHeight = avaPlot.Bounds.Height;
// 设置注释位置为右上角（以像素为单位）
            annotation.OffsetX = (float)(plotWidth-50);
            annotation.OffsetY = 10;
            annotation.Alignment = Alignment.UpperLeft;

// 设置字体样式
            annotation.LabelFontSize = 12;
            annotation.LabelFontColor = Colors.Green;
            annotation.LabelFontName = chineseFont;
// 设置背景样式（可选）
            annotation.LabelBackgroundColor = Colors.White.WithOpacity(0.7);
            annotation.LabelBorderColor = Colors.Green;
            model.Annotation=annotation;
            // 在控件尺寸变化时更新注释位置
            avaPlot.SizeChanged += (_, __) =>
            {
                double width = avaPlot.Bounds.Width;
                double height = avaPlot.Bounds.Height;
                if (width > 0 && height > 0)
                {
                    annotation.LabelOffsetX = (float)(width - 140);
                    annotation.LabelOffsetY = 10;
                    avaPlot.Refresh();
                }
            };*/
            /*var scatter = plt.Add.Scatter(list);
            scatter.MarkerShape = MarkerShape.None;
            scatter.LegendText = "压力-位移曲线";*/
            avaPlot.Refresh();
            return model;
        }
        
        
           public static SingleHeadViewModel DrawPlot( SingleHeadViewModel model,float[] x, float[] y,string name="压力-位移曲线")
        {
            var list = new List<Coordinates>();
            for (int i = 0; i < x.Length; i++)
            {
                list.Add(new Coordinates { X = x[i], Y = y[i] });
            }
            //var avaPlot = new AvaPlot();;
            var plt = model.AvaPlot.Plot;
            // 👉 清除所有曲线（仅保留注释）
            plt.PlottableList.RemoveAll(p => p is Scatter || p is Marker);
            //plt.Clear();
            name= GetName(model.HeadID);
      
            string title = $"{name}压力-位移曲线";
            model.Title = title;
            /*// 自定义标题样式
            plt.Axes.Title.Label.FontName = "Microsoft YaHei"; // 字体
            plt.Axes.Title.Label.FontSize = 24;                // 字号
            plt.Axes.Title.Label.Bold = true;                  // 加粗
            plt.Axes.Title.Label.ForeColor = Colors.DarkBlue;  // 颜色
            plt.Axes.Title.Label.Rotation = 0;*/

            plt.XLabel("位移/mm");
            plt.Axes.Bottom.Label.FontName = "SimSun";
            plt.Axes.Bottom.Label.FontSize = 15;
            plt.Axes.Bottom.Label.Italic = true;
            plt.Axes.Bottom.Label.ForeColor = Colors.DarkGreen;

            plt.YLabel("压力/KN");
            plt.Axes.Left.Label.FontName = "SimSun";
            plt.Axes.Left.Label.FontSize = 15;
            plt.Axes.Left.Label.Bold = true;
            plt.Axes.Left.Label.ForeColor = Colors.IndianRed;

            var maxDisplacement =0F;
            var maxPressure = 0F;
            Coordinates maxPressurePoint = new Coordinates(0,0);
            if (list.Count > 0)
            {
                 maxDisplacement  = (float)list.Max(r=>r.X);
                 maxPressure = (float)list.Max(r=>r.Y);
                 maxPressurePoint = list.OrderByDescending(p => p.Y).First();
            }
            model.MaxPress = maxPressure;
            
            model.MaxDis = maxDisplacement;
            // 自动匹配支持中文的字体
            string chineseFont = SKFontManager.Default.MatchCharacter('汉').FamilyName;
            model.AvaPlot.Plot.Font.Automatic(); //这里面要小写  不能用属性！！！
            // 添加最大压力点的标注
            var marker = plt.Add.Marker(maxPressurePoint.X, maxPressurePoint.Y, color: Colors.Red, size: 10);
            // 添加固定在右上角的注释（像素坐标）
            // 更新注释内容
            /*if (model.Annotation != null)
            {
                model.Annotation .Text = $"最大压力:{maxPressure:F2}KN\n最大位移:{maxDisplacement:F2}mm";
            }*/
            var scatter = plt.Add.Scatter(list);
            scatter.LegendText = name;
            scatter.MarkerShape = MarkerShape.None;
           // model.AvaPlot.Refresh();
            return model;
        }
        //添加判定曲线
        
        public static SingleHeadViewModel DrawCurve(CurveRecipe recipe,HeadType type,  SingleHeadViewModel headViewModel,float[] x, float[] y,AppLogger logger=null)
        {
            // 过滤数据：只保留最大压力之前的部分
            //(x, y) = FilterToMaxPressure(x, y);
            
            headViewModel.CurvePoints = new List<Coordinates>();
            List<(double ,double)> curvePoints = new List<(double,double)>();
            for (int i = 0; i < x.Length; i++)
            {
                headViewModel.CurvePoints.Add(new Coordinates { X = x[i], Y = y[i] });
                curvePoints.Add((x[i],y[i]));
            }
            string head = "";
            int id = 1;
            switch (type)
            {
                case HeadType.L1:
                    id = 1;
                    head = "L1";
                    break;
                case HeadType.L2:
                    id = 2;
                    head = "L2";
                    break;
                case HeadType.R1:
                    id = 3;
                    head = "R1";
                    break;
                case HeadType.R2:
                    id = 4;
                    head = "R2";
                    break;
            }

            head = GetName(id);
            string showHead = head;
            if (Global.Mode==DeviceMode.单头)
            {
                showHead = "单头";
            }
            string title = $"{showHead}压力-位移曲线";
            if (logger!=null)
            {
                logger.Debug($"点位数量:[{x.Length}]");
            }
            headViewModel = PlotHelper.DrawPlot(headViewModel,x, y,title);
            //绘制包络线
            // 获取当前配方的头部对应的包络线组（假设 recipe 内部按 HeadType 分组）
            var pressHead = recipe.PressHeads.FirstOrDefault(r=>r.HeadID==head);
            if (pressHead != null)
            {

                bool isShowEnve = false;
                if (isShowEnve)
                {
                    foreach (var envelopeVM in pressHead.EnvelopeGroups)
                    {
                        DrawEnvelopeGroup(headViewModel, envelopeVM);
                    }
                }
                var (isOk, log) = CurveJudgeHelper.JudgeCurveWithRecipe(curvePoints,pressHead,title);
                headViewModel.JudgeResult = isOk;
                if (isOk)
                {
                    headViewModel.Result = "OK";
                }
                else
                {
                    headViewModel.Result = "NG";
                }
                //1.显示模式，自适应 还是 固定X Y
                //2. 曲线判定逻辑
                headViewModel = RefreshPlotMode(pressHead, headViewModel);
            }
            else
            {
                headViewModel.JudgeResult = true;
                headViewModel.Result = "NG";
                headViewModel.AvaPlot.Refresh();
            }
          
            return headViewModel;
        }
        
        public static SingleHeadViewModel RefreshPlotMode( PressHead  headRecipe, SingleHeadViewModel headViewModel)
        {
           var  avaPlot = headViewModel.AvaPlot;
            if (headRecipe.DisplayMode == "手动")
            {
                avaPlot.Plot.Axes.SetLimits(left: headRecipe.XAxisMin, right: headRecipe.XAxisMax, bottom: headRecipe.YAxisMin, top: headRecipe.YAxisMax);
            }
            else
            {
                avaPlot.Plot.Axes.AutoScale();
            }
            avaPlot.Refresh();
           // plotModel.AvaPlot = avaPlot;
           return headViewModel;
        }
        
        
        private static void DrawEnvelopeGroup(SingleHeadViewModel model, EnvelopeGroup envelopeVM)
        {
            if (!envelopeVM.IsEnabled || envelopeVM.Points.Count < 2)
                return;

            var plt = model.AvaPlot.Plot;
            List<Coordinates> pts = envelopeVM.Points.Select(p => new Coordinates(p.X, p.Y)).ToList();
            var line = plt.Add.Scatter(pts);
            line.Color = Colors.Red;
            line.LineWidth = 1;
            line.LegendText = $"包络线{envelopeVM.GroupID}";
            line.MarkerShape = MarkerShape.None;
            // 设置线型
            if (envelopeVM.LineStyle == "虚线")
            {
                line.LinePattern = LinePattern.Dashed;
            }
            else
            {
                line.LinePattern = LinePattern.Solid;//实线
            }
        }

    }
}
