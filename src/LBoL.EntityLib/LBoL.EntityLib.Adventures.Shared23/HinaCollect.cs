using System;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Adventures.Shared23;

[AdventureInfo(WeighterType = typeof(HinaCollectWeighter))]
public sealed class HinaCollect : Adventure
{
	private class HinaCollectWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return gameRun.BaseDeckWithOutUnremovable.Any((Card c) => c.CardType == CardType.Misfortune) ? 1 : 0;
		}
	}

	[UsedImplicitly]
	[RuntimeCommand("yes", "")]
	public void Yes()
	{
		GameRun.RemoveDeckCards(GameRun.BaseDeckWithOutUnremovable.Where((Card c) => c.CardType == CardType.Misfortune), triggerVisual: true);
	}
}
