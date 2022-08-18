using System.Text;
using LBoL.Core.Battle;
using LBoL.Core.Units;

namespace LBoL.Core;

public class DieEventArgs : GameEventArgs
{
	public Unit Source { get; set; }

	public Unit Unit { get; set; }

	public DieCause DieCause { get; set; }

	public GameEntity DieSource { get; set; }

	public int Power { get; set; }

	public int BluePoint { get; set; }

	public int Money { get; set; }

	protected override string GetBaseDebugString()
	{
		StringBuilder stringBuilder = new StringBuilder().Append(GameEventArgs.DebugString(Unit)).Append(" (by ").Append(GameEventArgs.DebugString(Source))
			.Append(", ")
			.Append(DieCause)
			.Append(", with ")
			.Append(GameEventArgs.DebugString(DieSource));
		if (Power > 0)
		{
			stringBuilder.Append(", P: ").Append(Power);
		}
		if (BluePoint > 0)
		{
			stringBuilder.Append(", B: ").Append(BluePoint);
		}
		if (Money > 0)
		{
			stringBuilder.Append(", M: ").Append(Money);
		}
		stringBuilder.Append(")");
		return stringBuilder.ToString();
	}
}
