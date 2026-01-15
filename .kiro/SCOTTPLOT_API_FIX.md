# ScottPlot API Fix - SetupPlotTitles Method

## Issue
The `SetupPlotTitles()` method in `NewMainPageViewModel.cs` was using incorrect ScottPlot API syntax. The properties were being assigned as if they were settable properties, but they are actually methods.

## Root Cause
- `Plot.Title`, `Plot.XLabel`, and `Plot.YLabel` are **methods**, not properties
- The code was attempting to use property assignment syntax (e.g., `Plot.Title = "value"`)
- This caused compilation errors

## Solution
Updated all plot title and label assignments to use method call syntax:

### Before (Incorrect)
```csharp
ResistanceMeasurementPlot.Plot.Title = "电阻测量值图";
ResistanceMeasurementPlot.Plot.XLabel = "产品计数";
ResistanceMeasurementPlot.Plot.YLabel = "电阻值(MΩ)";
```

### After (Correct)
```csharp
ResistanceMeasurementPlot.Plot.Title("电阻测量值图");
ResistanceMeasurementPlot.Plot.XLabel("产品计数");
ResistanceMeasurementPlot.Plot.YLabel("电阻值(MΩ)");
```

## Changes Made
Updated all 9 plots in `SetupPlotTitles()` method:
- ResistanceMeasurementPlot (Title, XLabel, YLabel)
- ResistanceXBarPlot (Title, XLabel, YLabel)
- ResistanceRPlot (Title, XLabel, YLabel)
- HeightMeasurementPlot (Title, XLabel, YLabel)
- HeightXBarPlot (Title, XLabel, YLabel)
- HeightRPlot (Title, XLabel, YLabel)
- DifferenceMeasurementPlot (Title, XLabel, YLabel)
- DifferenceXBarPlot (Title, XLabel, YLabel)
- DifferenceRPlot (Title, XLabel, YLabel)

## Reference
This fix aligns with the existing project's usage pattern in `PlotHelper.cs`:
```csharp
plt.XLabel("位移/mm");
plt.YLabel("压力/KN");
```

## Verification
✅ All diagnostics passed - no compilation errors
✅ Follows project conventions from PlotHelper.cs
✅ Ready for chart rendering
