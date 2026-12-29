#nullable enable
using System;

namespace GoldenAnvil.Utility.Dice;

/// <summary>
/// Rolls random dice.
/// </summary>
public sealed class RandomDiceRoller : IDiceRoller
{
	/// <summary>
	/// Creates a roller whose rolls can't be predicted.
	/// </summary>
	public RandomDiceRoller()
		: this(new CryptoRandom())
	{
	}

	/// <summary>
	/// Creates a roller that uses the given source of random numbers.
	/// </summary>
	public RandomDiceRoller(Random random)
	{
		ArgumentNullException.ThrowIfNull(random);
		m_random = random;
	}

	public int Roll(int sides)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sides);
		return m_random.Next(sides) + 1;
	}

	private readonly Random m_random;
}
