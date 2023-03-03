using System;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using Yarn;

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

	protected override void InitVariables(IVariableStorage storage)
	{
		Card randomCurseCard = GameRun.GetRandomCurseCard(GameRun.AdventureRng);
		storage.SetValue("$card", randomCurseCard.Id);
	}

	[RuntimeCommand("yes", "")]
	[UsedImplicitly]
	public void Yes()
	{
		GameRun.RemoveDeckCards(GameRun.BaseDeckWithOutUnremovable.Where((Card c) => c.CardType == CardType.Misfortune), triggerVisual: true);
	}
}
