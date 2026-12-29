using GoldenAnvil.Utility.Dice;

namespace GoldenAnvil.Utility.Test.Dice;

[TestFixture]
public sealed class DiceExpressionTests
{
	[TestCase("2d6", 2, 6, 0)]
	[TestCase("d20", 1, 20, 0)]
	[TestCase("1D8-2", 1, 8, -2)]
	[TestCase(" 3d10 + 4 ", 3, 10, 4)]
	public void ParsesNotation(string text, int count, int sides, int modifier)
	{
		Assert.That(DiceExpression.Parse(text), Is.EqualTo(new DiceExpression(count, sides, modifier)));
	}

	[Test]
	public void UsesDefaultSidesOnlyWhenTheyAreLeftOut()
	{
		Assert.Multiple(() =>
		{
			Assert.That(DiceExpression.Parse("2d-1", 6), Is.EqualTo(new DiceExpression(2, 6, -1)));
			Assert.That(DiceExpression.Parse("2d8-1", 6), Is.EqualTo(new DiceExpression(2, 8, -1)));
		});
	}

	[TestCase("")]
	[TestCase(null)]
	[TestCase("2d")]
	[TestCase("6")]
	[TestCase("0d6")]
	[TestCase("2d0")]
	[TestCase("-2d6")]
	[TestCase("2d6+")]
	[TestCase("2d6+1+1")]
	[TestCase("1/2d6")]
	[TestCase("1001d6")]
	[TestCase("99999999999d6")]
	[TestCase("1d6+99999999999")]
	public void RejectsOtherText(string? text)
	{
		Assert.That(DiceExpression.TryParse(text, null, out var expression), Is.False);
		Assert.That(expression, Is.Null);
	}

	[Test]
	public void ParseThrowsForBadText()
	{
		Assert.That(() => DiceExpression.Parse("two dice"), Throws.TypeOf<FormatException>());
	}

	[TestCase("2d6")]
	[TestCase("1d8-2")]
	[TestCase("3d10+4")]
	public void WritesTheTextItReads(string text)
	{
		Assert.That(DiceExpression.Parse(text).ToString(), Is.EqualTo(text));
	}

	[Test]
	public void LeavesOutDefaultSides()
	{
		var expression = new DiceExpression(2, 6, 1);
		Assert.Multiple(() =>
		{
			Assert.That(expression.ToString(6), Is.EqualTo("2d+1"));
			Assert.That(expression.ToString(8), Is.EqualTo("2d6+1"));
		});
	}

	[Test]
	public void RollKeepsEachDie()
	{
		var roll = new DiceExpression(3, 6, -4).Roll(new ScriptedDiceRoller(1, 1, 1));
		Assert.Multiple(() =>
		{
			Assert.That(roll.Dice, Is.EqualTo(new[] { 1, 1, 1 }));
			Assert.That(roll.Modifier, Is.EqualTo(-4));
			Assert.That(roll.Total, Is.EqualTo(-1));
		});
	}
}
