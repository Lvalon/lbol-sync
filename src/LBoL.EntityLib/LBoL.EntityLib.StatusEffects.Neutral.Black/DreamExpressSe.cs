using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.Black;

[UsedImplicitly]
public sealed class DreamExpressSe : StatusEffect
{
	private string GunName => "CSweet020";

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnEnding, OnPlayerTurnEnding);
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnding(UnitEventArgs args)
	{
		if (Battle.BattleShouldEnd || Battle.DrawZone.Count == 0)
		{
			yield break;
		}
		NotifyActivating();
		DreamCardsAction action = new DreamCardsAction(Level);
		yield return action;
		IReadOnlyList<Card> cards = action.Cards;
		if (cards.Count > 0)
		{
			int num = cards.Sum((Card card) => card.Config.Cost.Amount);
			if (num > 0)
			{
				yield return new DamageAction(Battle.Player, Battle.AllAliveEnemies, DamageInfo.Reaction(num * 2), GunName);
			}
		}
	}
}
