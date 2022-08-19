using System;
using LBoL.Core;
using LBoL.Core.Adventures;

namespace LBoL.EntityLib.Adventures.Stage1;

[AdventureInfo(WeighterType = typeof(RumiaDrivingWeighter))]
public sealed class RumiaDriving : Adventure
{
	private class RumiaDrivingWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return (gameRun.Player.Power >= 40) ? 1 : 0;
		}
	}
}
