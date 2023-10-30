using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class MrBulb : Card
{
	private bool _hasbenwo;

	private bool _haschaowo;

	private bool _hasdunwu;

	public override bool Triggered => IsForceCost;

	public override bool IsForceCost
	{
		get
		{
			if (Battle != null && _hasbenwo && _haschaowo)
			{
				return _hasdunwu;
			}
			return false;
		}
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Player.StatusEffectAdded, OnStatusEffectAdded);
		HandleBattleEvent(Battle.Player.TurnEnded, (UnitEventArgs _) =>
		{
			_hasbenwo = false;
		});
		HandleBattleEvent(Battle.Player.TurnEnded, (UnitEventArgs _) =>
		{
			_haschaowo = false;
		});
		HandleBattleEvent(Battle.Player.TurnEnded, (UnitEventArgs _) =>
		{
			_hasdunwu = false;
		});
	}

	private void OnStatusEffectAdded(StatusEffectApplyEventArgs args)
	{
		if (args.Effect is MindPassion)
		{
			_hasbenwo = true;
		}
		if (args.Effect is MindPeace)
		{
			_haschaowo = true;
		}
		if (args.Effect is MindEnlight)
		{
			_hasdunwu = true;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		yield return new GainManaAction(Mana);
	}
}
