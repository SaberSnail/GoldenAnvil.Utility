#nullable enable
using System;
using System.Collections.Generic;

namespace GoldenAnvil.Utility.Dice;

/// <summary>
/// Supplies fixed rolls in order, for tests. Asking for a roll that isn't there, or that the die couldn't make, is an error.
/// </summary>
public sealed class ScriptedDiceRoller : IDiceRoller
{
	public ScriptedDiceRoller(params IEnumerable<int> rolls)
	{
		ArgumentNullException.ThrowIfNull(rolls);
		m_rolls = new Queue<int>(rolls);
	}

	/// <summary>
	/// The number of rolls that haven't been used.
	/// </summary>
	public int RemainingCount => m_rolls.Count;

	public int Roll(int sides)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sides);
		if (!m_rolls.TryPeek(out var roll))
			throw new InvalidOperationException($"There are no scripted rolls left for a {sides}-sided die.");
		if (roll < 1 || roll > sides)
			throw new InvalidOperationException($"The next scripted roll is {roll}, which isn't possible on a {sides}-sided die.");
		return m_rolls.Dequeue();
	}

	private readonly Queue<int> m_rolls;
}
