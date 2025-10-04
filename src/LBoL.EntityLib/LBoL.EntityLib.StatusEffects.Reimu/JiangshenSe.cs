using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Reimu;

[UsedImplicitly]
public sealed class JiangshenSe : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Mana => ManaGroup.Anys(1);

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.CardsAddedToDiscard, OnAddCard);
		ReactOwnerEvent(Battle.CardsAddedToHand, OnAddCard);
		ReactOwnerEvent(Battle.CardsAddedToExile, OnAddCard);
		ReactOwnerEvent(Battle.CardsAddedToDrawZone, OnCardsAddedToDrawZone);
		BattleController battle = Battle;
		int upgradeTempCardsLevel = battle.UpgradeTempCardsLevel + 1;
		battle.UpgradeTempCardsLevel = upgradeTempCardsLevel;
	}

	protected override void OnRemoved(Unit unit)
	{
		BattleController battle = Battle;
		int upgradeTempCardsLevel = battle.UpgradeTempCardsLevel - 1;
		battle.UpgradeTempCardsLevel = upgradeTempCardsLevel;
	}

	private IEnumerable<BattleAction> OnAddCard(CardsEventArgs args)
	{
		yield return Upgrade(args.Cards);
	}

	private IEnumerable<BattleAction> OnCardsAddedToDrawZone(CardsAddingToDrawZoneEventArgs args)
	{
		yield return Upgrade(args.Cards);
	}

	private BattleAction Upgrade(IEnumerable<Card> cards)
	{
		List<Card> list = cards.Where((Card card) => card.CanUpgradeAndPositive).ToList();
		if (list.Count == 0)
		{
			return null;
		}
		NotifyActivating();
		return new UpgradeCardsAction(list);
	}
}
