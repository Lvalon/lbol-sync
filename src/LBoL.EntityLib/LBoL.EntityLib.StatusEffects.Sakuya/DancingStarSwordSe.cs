using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class DancingStarSwordSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(unit.TurnStarted, OnTurnStarted);
	}

	private IEnumerable<BattleAction> OnTurnStarted(UnitEventArgs arg)
	{
		NotifyActivating();
		List<Card> cards = Battle.HandZone.ToList();
		SelectCardInteraction selectHandInteraction = new SelectCardInteraction(0, Level, cards)
		{
			Source = this
		};
		yield return new InteractionAction(selectHandInteraction);
		foreach (Card selectedCard in selectHandInteraction.SelectedCards)
		{
			yield return new MoveCardToDrawZoneAction(selectedCard, DrawZoneTarget.Top);
		}
		if (selectHandInteraction.SelectedCards.Count > 0)
		{
			yield return new DamageAction(Owner, Battle.RandomAliveEnemy, DamageInfo.Attack(Battle.DrawZone.Count), "USakuyaWWW1B");
		}
	}
}
