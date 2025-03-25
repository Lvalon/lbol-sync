using System;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
[ExhibitInfo(WeighterType = typeof(ChaojiMoguWeighter))]
public sealed class ChaojiMogu : Exhibit
{
	private class ChaojiMoguWeighter : IExhibitWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return (gameRun.Player.Power <= gameRun.Player.MaxPower / 2) ? 1 : 0;
		}
	}

	protected override void OnGain(PlayerUnit player)
	{
		GameRun.GainPower(Value1);
	}

	protected override void OnEnterBattle()
	{
		Blackout = true;
	}
}
