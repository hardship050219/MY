namespace Curve.Algorithm
{
    public class CurveHelper
    {
        public static bool HasIntersection(double[] x1, double[] y1, double[] x2, double[] y2)
        {
            int n1 = x1.Length;
            int n2 = x2.Length;

            for (int i = 0; i < n1 - 1; i++)
            {
                for (int j = 0; j < n2 - 1; j++)
                {
                    if (DoIntersect(x1[i], y1[i], x1[i + 1], y1[i + 1], x2[j], y2[j], x2[j + 1], y2[j + 1]))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool DoIntersect(double x1, double y1, double x2, double y2,
            double x3, double y3, double x4, double y4)
        {
            double d1 = Direction(x3, y3, x4, y4, x1, y1);
            double d2 = Direction(x3, y3, x4, y4, x2, y2);
            double d3 = Direction(x1, y1, x2, y2, x3, y3);
            double d4 = Direction(x1, y1, x2, y2, x4, y4);

            if (((d1 > 0 && d2 < 0) || (d1 < 0 && d2 > 0)) &&
                ((d3 > 0 && d4 < 0) || (d3 < 0 && d4 > 0)))
            {
                return true;
            }

            return false;
        }

        private static double Direction(double xi, double yi, double xj, double yj, double xk, double yk)
        {
            return (xk - xi) * (yj - yi) - (yk - yi) * (xj - xi);
        }



        public static bool HasIntersection(List<(double X, double Y)> curve1, List<(double X, double Y)> curve2)
        {
            if (curve1==null || curve2==null)
            {
                return false;
            }
            int n1 = curve1.Count;
            int n2 = curve2.Count;

            for (int i = 0; i < n1 - 1; i++)
            {
                for (int j = 0; j < n2 - 1; j++)
                {
                    if (DoIntersect(curve1[i].X, curve1[i].Y, curve1[i + 1].X, curve1[i + 1].Y,
                            curve2[j].X, curve2[j].Y, curve2[j + 1].X, curve2[j + 1].Y))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool SegmentsIntersect((double X, double Y) a, (double X, double Y) b,
            (double X, double Y) c, (double X, double Y) d)
        {
            return CrossProduct(a, b, c) * CrossProduct(a, b, d) < 0 &&
                   CrossProduct(c, d, a) * CrossProduct(c, d, b) < 0;
        }

        private static double CrossProduct((double X, double Y) a, (double X, double Y) b, (double X, double Y) c)
        {
            return (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
        }

        private static double GetIntersectionX((double X, double Y) a, (double X, double Y) b,
            (double X, double Y) c, (double X, double Y) d)
        {
            double slope1 = (b.Y - a.Y) / (b.X - a.X);
            double slope2 = (d.Y - c.Y) / (d.X - c.X);
            return (c.Y - a.Y + slope1 * a.X - slope2 * c.X) / (slope1 - slope2);
        }
    }
}
