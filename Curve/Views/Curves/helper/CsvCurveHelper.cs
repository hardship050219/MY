using CurveCollect.APP.Views.Curves.Model;

namespace CurveCollect.APP.Views.Curves.helper;

public class CsvCurveHelper
{

    public static string DataDir = "D:\\Data\\CurvaData";
    public static List<BindablePoint> LoadPointsFromCsv(string csvFilePath)
    {
        var lines = File.ReadAllLines(csvFilePath);
        var points = new List<BindablePoint>();

        foreach (var line in lines.Skip(1))
        {
            var parts = line.Split(',');
            if (parts.Length >= 2 &&
                double.TryParse(parts[0], out double x) &&
                double.TryParse(parts[1], out double y))
            {
                points.Add(new BindablePoint(x, y));
            }
        }
        return points;
    }

    public static bool SavePointsToCsv( string csvFileName,float[] xValues, float[] yValues,bool result)
    {
        var now = DateTime.Now;
        string resultDir = "Default";
        if (result)
        {
            resultDir = "OK";
        }
        else
        {
            resultDir = "NG";
        }
        string fullDir= Path.Combine(
            DataDir,
            $"{now.Year}",
            $"{now.Month:D2}",
            $"{now.Day:D2}",
            $"{resultDir}"
        );
        string filePath = $"{fullDir}\\{csvFileName}.csv";
        if (!Directory.Exists(fullDir))
        {
            Directory.CreateDirectory(fullDir);
        }
        // 保存 x,y 数据成CSV
        // 检查数组长度是否匹配
        if (xValues.Length ==0 ||  yValues.Length==0)
        {
            return false;
        }
        var csvLines = new List<string>();
        csvLines.Add("X,Y"); // 添加表头

        for (int i = 0; i < xValues.Length; i++)
        {
            csvLines.Add($"{xValues[i]},{yValues[i]}");
        }
        try
        {
            File.WriteAllLines(filePath, csvLines);
            return true;
        }
        catch (Exception ex)
        {
            // 可以根据需要记录异常或返回 false
            Console.WriteLine($"保存CSV文件时出错: {ex.Message}");
            return false;
        }
    }
}