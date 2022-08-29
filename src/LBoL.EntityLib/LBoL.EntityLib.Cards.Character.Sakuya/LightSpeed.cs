using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class LightSpeed : Card
{
	private bool discarded;

	public override bool Triggered => discarded;

	protected override void OnEnterBattle(BattleController battle)
	{
		discarded = false;
		HandleBattleEvent(Battle.Player.TurnStarting, (UnitEventArgs _) =>
		{
			discarded = false;
		});
		HandleBattleEvent(Battle.CardDiscarded, (CardEventArgs _) =>
		{
			discarded = true;
		});
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (PlayInTriggered)
		{
			yield return new GainManaAction(Mana);
		}
	}
}
