using Avalonia.Animation;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

namespace CurveCollect.APP.Views.Curves;

public class HeartShape: Control
{
    private ScaleTransform _scale = new ScaleTransform(1,1);

   public HeartShape()
    {
        //this.RenderTransform = _scale;
        //this.RenderTransformOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative);
       AnimateBeat();
    }

    public void AnimateBeat()
    {
        var anim = new Animation()
        {
            Duration = TimeSpan.FromSeconds(0.6),
            IterationCount = IterationCount.Infinite,
            Easing = new SineEaseInOut(),
            Children =
            {
                new KeyFrame()
                {
                    Cue = new Cue(0d),
                    Setters =
                    {
                        new Setter(ScaleTransform.ScaleXProperty, 1.0),
                        new Setter(ScaleTransform.ScaleYProperty, 1.0),
                    }
                },
                new KeyFrame()
                {
                    Cue = new Cue(0.5),
                    Setters =
                    {
                        new Setter(ScaleTransform.ScaleXProperty, 1.2),
                        new Setter(ScaleTransform.ScaleYProperty, 1.2),
                    }
                },
                new KeyFrame()
                {
                    Cue = new Cue(1d),
                    Setters =
                    {
                        new Setter(ScaleTransform.ScaleXProperty, 1.0),
                        new Setter(ScaleTransform.ScaleYProperty, 1.0),
                    }
                },
            }
        };
        anim.RunAsync(this, CancellationToken.None);
    }
}