#nullable enable
namespace GoldenAnvil.Utility.Dice;

/// <summary>
/// Rolls dice. Use <see cref="RandomDiceRoller"/> for real rolls, and <see cref="ScriptedDiceRoller"/> for tests.
/// </summary>
public interface IDiceRoller
{
	/// <summary>
	/// Rolls one die, returning a number from 1 to <paramref name="sides"/>.
	/// </summary>
	int Roll(int sides);
}
