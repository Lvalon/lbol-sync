using System;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Uncommon;

[UsedImplicitly]
[ExhibitInfo(WeighterType = typeof(ChaojiMoguWeighter))]
public sealed class ChaojiMogu : Exhibit
{
	private class ChaojiMoguWeighter : IExhibitWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return (gameRun.Player.Power < 100) ? 1 : 0;
		}
	}

	protected override void OnGain(PlayerUnit player)
	{
		GameRun.GainPower(Value1);
	}
}
