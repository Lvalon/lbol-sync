using System;
using System.Linq;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage1;

[AdventureInfo(WeighterType = typeof(EternityAscensionWeighter))]
public sealed class EternityAscension : Adventure
{
	private class EternityAscensionWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			if (gameRun.BaseDeck.Count((Card c) => c.CanUpgrade) > 0 && gameRun.BaseDeckWithOutUnremovable.Count((Card c) => c.CardType != CardType.Misfortune && c.CardType != CardType.Status) > 0)
			{
				return 1f;
			}
			return 0f;
		}
	}

	protected override void InitVariables(IVariableStorage storage)
	{
		Card card = GameRun.RollTransformCard(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyUncommon, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot));
		storage.SetValue("$transformCard", card.Id);
	}
}
