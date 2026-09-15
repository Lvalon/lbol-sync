using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Normal;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class FoxCharm : StatusEffect
{
	public override string PreventCardUsageMessage => "ErrorChat.CardCharm".LocalizeWithChar(GameRun);

	protected override void OnAdded(Unit unit)
	{
		Count = Limit;
		HandleOwnerEvent(Battle.Player.TurnStarting, (UnitEventArgs _) =>
		{
			Count = Limit;
			Highlight = false;
		});
		ReactOwnerEvent(Battle.EnemyDied, OnEnemyDied);
		HandleOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		Count = Limit - Battle.TurnCardUsageHistory.Count;
		if (Count <= 1)
		{
			Highlight = true;
		}
	}

	private IEnumerable<BattleAction> OnEnemyDied(DieEventArgs args)
	{
		if (!Battle.BattleShouldEnd && args.Unit is Fox)
		{
			yield return new RemoveStatusEffectAction(this);
		}
	}

	public override bool ShouldPreventCardUsage(Card card)
	{
		return Count <= 0;
	}
}
