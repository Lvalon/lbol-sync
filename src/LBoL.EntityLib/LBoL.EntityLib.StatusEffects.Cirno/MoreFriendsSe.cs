using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class MoreFriendsSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		NotifyActivating();
		List<Card> list = Battle.RollCards(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.Valid, CardTypeWeightTable.OnlyFriend), Level, (CardConfig config) => config.Cost.Amount < 5).ToList();
		if (list.Count <= 0)
		{
			yield break;
		}
		foreach (Card item in list)
		{
			item.IsEthereal = true;
		}
		yield return new AddCardsToHandAction(list);
	}
}
