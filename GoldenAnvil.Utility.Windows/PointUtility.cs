using System;
using System.Windows;

namespace GoldenAnvil.Utility.Windows
{
	public static class PointUtility
	{
		public static Point WithOffset(this Point point, Point that)
		{
			return new Point(point.X + that.X, point.Y + that.Y);
		}

		public static Point WithOffset(this Point point, double x, double y) => new Point(point.X + x, point.Y + y);

		public static double DistanceTo(this Point point, Point target)
		{
			var dx = point.X - target.X;
			var dy = point.Y - target.Y;
			return Math.Sqrt((dx * dx) + (dy * dy));
		}

		public static double SlopeTo(this Point point, Point target)
		{
			return (target.Y - point.Y) / (target.X - point.X);
		}

		public static double AngleTo(this Point point, Point target)
		{
			return Math.Atan2(target.Y - point.Y, target.X - point.X);
		}

		public static Vector VectorTo(this Point point, Point target)
		{
			return new Vector(target.X - point.X, target.Y - point.Y);
		}

		public static Point NearestPointOnLine(this Point point, Point target1, Point target2)
		{
			var line = target2 - target1;
			if (line.LengthSquared == 0)
				return target1;

			return target1 + (line * ((point - target1) * line / line.LengthSquared));
		}

		public static Point RotateAround(this Point point, Point center, double angleInRadians)
		{
			var cosA = Math.Cos(angleInRadians);
			var sinA = Math.Sin(angleInRadians);

			var x = point.X - center.X;
			var y = point.Y - center.Y;

			return new Point((x * cosA) - (y * sinA) + center.X, (x * sinA) + (y * cosA) + center.Y);
		}
	}
}
