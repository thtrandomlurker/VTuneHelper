using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VTuneHelper.Paths
{
    public enum CurveShape
    {
        Linear,
        EaseIn,
        EaseOut,
        EaseInOut,
        Smoothstep
    } 
    public struct PathPoint
    {
        public CurveShape Shape = CurveShape.Linear;
        public int X = 0;
        public int Y = 0;

        public PathPoint()
        {

        }
    }
    public class Path
    {
        public List<PathPoint> Points { get; }

        public Path()
        {
            Points = new List<PathPoint>();
        }
    }
}
