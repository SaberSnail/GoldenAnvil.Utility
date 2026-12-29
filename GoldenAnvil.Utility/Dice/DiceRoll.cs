#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace GoldenAnvil.Utility.Dice;

/// <summary>
/// The result of rolling a <see cref="DiceExpression"/>.
/// </summary>
public sealed class DiceRoll
{
	public DiceRoll(IEnumerable<int> dice, int modifier)
	{
		ArgumentNullException.ThrowIfNull(dice);
		Dice = Array.AsReadOnly(dice.ToArray());
		Modifier = modifier;
		Total = Dice.Sum() + modifier;
	}

	/// <summary>
	/// The number rolled on each die, in order.
	/// </summary>
	public IReadOnlyList<int> Dice { get; }

	/// <summary>
	/// The number added to the dice.
	/// </summary>
	public int Modifier { get; }

	/// <summary>
	/// The sum of the dice and the modifier. It can be less than zero.
	/// </summary>
	public int Total { get; }
}
