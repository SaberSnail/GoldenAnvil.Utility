using System.Windows;
using System.Windows.Media;

namespace GoldenAnvil.Utility.Windows.Test;

[TestFixture]
public sealed class PointUtilityTests
{
	/// <summary>
	/// WPF's own matrix is the check, because it doesn't share any code with the method.
	/// </summary>
	[Test]
	public void RotatesLikeAMatrix(
		[Values(-200, -45, 0, 15, 30, 37.5, 90, 135, 180, 270, 359)] double degrees,
		[Values(0, 3.5)] double centerX,
		[Values(0, -2)] double centerY)
	{
		var center = new Point(centerX, centerY);
		var matrix = Matrix.Identity;
		matrix.RotateAt(degrees, centerX, centerY);
		foreach (var point in s_points)
			AssertNear(point.RotateAround(center, degrees * Math.PI / 180), matrix.Transform(point));
	}

	[TestCaseSource(nameof(s_lines))]
	public void NearestPointIsAProjection(Point start, Point end)
	{
		foreach (var point in s_points)
		{
			var line = end - start;
			AssertNear(point.NearestPointOnLine(start, end), start + (line * ((point - start) * line / line.LengthSquared)));
		}
	}

	[TestCaseSource(nameof(s_lines))]
	public void NoOtherPointOnTheLineIsNearer(Point start, Point end)
	{
		foreach (var point in s_points)
		{
			var distance = (point.NearestPointOnLine(start, end) - point).Length;
			var shortest = Enumerable.Range(-20000, 40001).Min(x => (start + ((end - start) * (x / 1000.0)) - point).Length);
			Assert.That(distance, Is.EqualTo(shortest).Within(0.001));
		}
	}

	[Test]
	public void NearestPointWhenTheLineIsAPoint()
	{
		var target = new Point(2, 3);
		foreach (var point in s_points)
			Assert.That(point.NearestPointOnLine(target, target), Is.EqualTo(target));
	}

	private static void AssertNear(Point actual, Point expected) => Assert.That((actual - expected).Length, Is.LessThan(1e-9), $"{actual} should be {expected}.");

	private static readonly Point[] s_points = [new(0, 0), new(1, 0), new(0, 1), new(4, 7), new(-3, 2.5)];

	private static readonly TestCaseData[] s_lines =
	[
		new(new Point(0, 0), new Point(1, 1)),
		new(new Point(0, 2), new Point(5, 2)),
		new(new Point(3, 0), new Point(3, 4)),
		new(new Point(0, 1), new Point(2, 5)),
		new(new Point(-1, 4), new Point(3, 1)),
		new(new Point(2, -3), new Point(2.001, 1)),
	];
}
