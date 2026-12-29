using GoldenAnvil.Utility.Dice;

namespace GoldenAnvil.Utility.Test.Dice;

[TestFixture]
public sealed class DiceRollerTests
{
	[Test]
	public void RandomRollsCoverEverySideEvenly()
	{
		var roller = new RandomDiceRoller(new Random(1));
		var counts = Enumerable.Range(0, 60000).GroupBy(_ => roller.Roll(6)).ToDictionary(x => x.Key, x => x.Count());

		Assert.That(counts.Keys, Is.EquivalentTo(new[] { 1, 2, 3, 4, 5, 6 }));
		Assert.That(counts.Values, Has.All.InRange(9500, 10500));
	}

	[Test]
	public void UnpredictableRollsStayInRange()
	{
		var roller = new RandomDiceRoller();
		Assert.That(Enumerable.Range(0, 1000).Select(_ => roller.Roll(3)), Has.All.InRange(1, 3));
	}

	[Test]
	public void RollersNeedAtLeastOneSide()
	{
		Assert.Multiple(() =>
		{
			Assert.That(() => new RandomDiceRoller().Roll(0), Throws.InstanceOf<ArgumentOutOfRangeException>());
			Assert.That(() => new ScriptedDiceRoller(1).Roll(0), Throws.InstanceOf<ArgumentOutOfRangeException>());
		});
	}

	[Test]
	public void ScriptedRollsComeInOrder()
	{
		var roller = new ScriptedDiceRoller(3, 20);
		Assert.That(roller.Roll(6), Is.EqualTo(3));
		Assert.That(roller.RemainingCount, Is.EqualTo(1));
		Assert.That(roller.Roll(20), Is.EqualTo(20));
		Assert.That(() => roller.Roll(6), Throws.InvalidOperationException);
	}

	[TestCase(0)]
	[TestCase(7)]
	public void ScriptedRollMustBePossible(int roll)
	{
		Assert.That(() => new ScriptedDiceRoller(roll).Roll(6), Throws.InvalidOperationException);
	}
}
