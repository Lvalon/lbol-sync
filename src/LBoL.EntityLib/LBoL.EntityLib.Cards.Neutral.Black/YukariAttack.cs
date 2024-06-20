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
	private bool TurnEndReturn { get; set; }

	protected override int AdditionalDamage => GrowCount * Value2;

	protected override void SetGuns()
	{
		CardGuns = new Guns(GunName, Value1);
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Player.DamageTaking, OnPlayerDamageTaking);
		HandleBattleEvent(Battle.Player.HealingReceived, OnPlayerHealingReceived);
		ReactBattleEvent(Battle.Player.TurnEnded, OnPlayerTurnEnded);
	}

	private void OnPlayerDamageTaking(DamageEventArgs args)
	{
		if (Battle.Player.IsInTurn && args.DamageInfo.Damage > 0f && !Battle.BattleShouldEnd)
		{
			TurnEndReturn = true;
			if (Zone == CardZone.Hand)
			{
				NotifyActivating();
			}
		}
	}

	private void OnPlayerHealingReceived(HealEventArgs args)
	{
		if (Battle.Player.IsInTurn && !Battle.BattleShouldEnd)
		{
			TurnEndReturn = true;
			if (Zone == CardZone.Hand)
			{
				NotifyActivating();
			}
		}
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnded(UnitEventArgs args)
	{
		if (TurnEndReturn && Zone == CardZone.Discard)
		{
			yield return new MoveCardAction(this, CardZone.Hand);
			SetTurnCost(Mana);
		}
		TurnEndReturn = false;
	}
}
