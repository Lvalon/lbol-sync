using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Black;

[UsedImplicitly]
public sealed class YukariAttack : Card
{
	protected override int AdditionalDamage => LocalAdditionalDamage;

	private int LocalAdditionalDamage { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.DamageTaking, OnPlayerDamageTaking);
		ReactBattleEvent(Battle.Player.HealingReceived, OnPlayerHealingReceived);
		HandleBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerDamageTaking(DamageEventArgs args)
	{
		if (Battle.Player.IsInTurn && args.DamageInfo.Damage > 0f && !Battle.BattleShouldEnd)
		{
			yield return TryToMove();
		}
	}

	private IEnumerable<BattleAction> OnPlayerHealingReceived(HealEventArgs args)
	{
		if (Battle.Player.IsInTurn && !Battle.BattleShouldEnd)
		{
			yield return TryToMove();
		}
	}

	private BattleAction TryToMove()
	{
		if (Zone == CardZone.Discard)
		{
			LocalAdditionalDamage += Value1;
			return new MoveCardAction(this, CardZone.Hand);
		}
		return null;
	}

	private void OnPlayerTurnStarted(UnitEventArgs args)
	{
		LocalAdditionalDamage = 0;
	}
}
