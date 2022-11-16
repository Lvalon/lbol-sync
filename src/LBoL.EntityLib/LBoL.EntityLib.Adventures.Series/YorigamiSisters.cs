using System;
using LBoL.Core;
using LBoL.Core.Adventures;

namespace LBoL.EntityLib.Adventures.Series;

[AdventureInfo(WeighterType = typeof(YorigamiSistersWeighter))]
public sealed class YorigamiSisters : Adventure
{
	private class YorigamiSistersWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return (gameRun.Money >= 200) ? 1 : 0;
		}
	}
}
