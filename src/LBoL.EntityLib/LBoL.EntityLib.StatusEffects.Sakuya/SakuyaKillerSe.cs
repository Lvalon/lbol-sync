using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Sakuya;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class SakuyaKillerSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnEnding, OnPlayerTurnEnding);
		ReactOwnerEvent(Battle.EnemyDied, OnEnemyDied);
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnding(GameEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return new AddCardsToDiscardAction(Library.CreateCards<Knife>(Level));
		}
	}

	private IEnumerable<BattleAction> OnEnemyDied(DieEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return new AddCardsToDiscardAction(Library.CreateCards<Knife>(Level));
		}
	}
}
