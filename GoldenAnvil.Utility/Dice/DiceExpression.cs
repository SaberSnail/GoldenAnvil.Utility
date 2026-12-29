#nullable enable
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;

namespace GoldenAnvil.Utility.Dice;

/// <summary>
/// A number of dice of one kind, and a number to add to them, such as 2d6+1.
/// </summary>
public sealed partial record DiceExpression
{
	/// <summary>
	/// The most dice that an expression can have.
	/// </summary>
	public const int MaxCount = 1000;

	public DiceExpression(int count, int sides, int modifier = 0)
	{
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
		ArgumentOutOfRangeException.ThrowIfGreaterThan(count, MaxCount);
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sides);
		Count = count;
		Sides = sides;
		Modifier = modifier;
	}

	public int Count { get; }

	public int Sides { get; }

	public int Modifier { get; }

	/// <summary>
	/// Reads an expression such as 2d6+1. The number of dice can be left out when it's 1, and the number of sides when
	/// there's a default.
	/// </summary>
	/// <exception cref="FormatException">The text isn't a dice expression.</exception>
	public static DiceExpression Parse(string text, int? defaultSides = null)
	{
		ArgumentNullException.ThrowIfNull(text);
		return TryParse(text, defaultSides, out var expression) ?
			expression :
			throw new FormatException($"\"{text}\" isn't a dice expression.");
	}

	/// <summary>
	/// Reads an expression such as 2d6+1, returning false if the text isn't one.
	/// </summary>
	public static bool TryParse(string? text, int? defaultSides, [NotNullWhen(true)] out DiceExpression? expression)
	{
		if (defaultSides is <= 0)
			throw new ArgumentOutOfRangeException(nameof(defaultSides));

		expression = null;
		var match = ExpressionRegex().Match(text ?? "");
		if (!match.Success)
			return false;

		var count = 1;
		if (match.Groups["count"].Success && !TryParseNumber(match.Groups["count"].Value, out count))
			return false;

		var sides = defaultSides ?? 0;
		if (match.Groups["sides"].Success && !TryParseNumber(match.Groups["sides"].Value, out sides))
			return false;

		var modifier = 0;
		if (match.Groups["modifier"].Success)
		{
			if (!TryParseNumber(match.Groups["modifier"].Value, out modifier))
				return false;
			if (match.Groups["sign"].Value == "-")
				modifier = -modifier;
		}

		if (count is < 1 or > MaxCount || sides < 1)
			return false;

		expression = new DiceExpression(count, sides, modifier);
		return true;
	}

	/// <summary>
	/// Rolls the dice.
	/// </summary>
	public DiceRoll Roll(IDiceRoller roller)
	{
		ArgumentNullException.ThrowIfNull(roller);
		var dice = new int[Count];
		for (var index = 0; index < Count; index++)
			dice[index] = roller.Roll(Sides);
		return new DiceRoll(dice, Modifier);
	}

	public override string ToString() => ToString(null);

	/// <summary>
	/// Writes the expression, leaving out the number of sides if it's the default.
	/// </summary>
	public string ToString(int? defaultSides)
	{
		var sides = Sides == defaultSides ? "" : Sides.ToString(CultureInfo.InvariantCulture);
		var modifier = Modifier == 0 ? "" : Modifier.ToString("+0;-0", CultureInfo.InvariantCulture);
		return string.Create(CultureInfo.InvariantCulture, $"{Count}d{sides}{modifier}");
	}

	private static bool TryParseNumber(string text, out int value) =>
		int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value);

	[GeneratedRegex(@"^\s*(?<count>[0-9]+)?d(?<sides>[0-9]+)?\s*((?<sign>[-+])\s*(?<modifier>[0-9]+))?\s*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
	private static partial Regex ExpressionRegex();
}
