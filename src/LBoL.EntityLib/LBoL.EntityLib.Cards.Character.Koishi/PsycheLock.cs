using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class PsycheLock : Card
{
	private List<Type> _moods = new List<Type>();

	[UsedImplicitly]
	public int Count => 3 - _moods.Count;

	public override bool CanUse => Count == 0;

	public override bool Triggered => Count == 0;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		CardGuns = new Guns(GunName, Value1);
		foreach (GunPair gunPair in CardGuns.GunPairs)
		{
			yield return AttackAction(selector, gunPair);
		}
		if (!Battle.BattleShouldEnd)
		{
			yield return new GainManaAction(Mana);
		}
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Player.StatusEffectAdded, OnPlayerSeAdded);
	}

	private void OnPlayerSeAdded(StatusEffectApplyEventArgs args)
	{
		if (Zone == CardZone.Hand && args.Effect is Mood mood && !_moods.Contains(mood.GetType()))
		{
			_moods.Add(mood.GetType());
			NotifyChanged();
		}
	}

	public override void OnLeaveHand()
	{
		base.OnLeaveHand();
		_moods.Clear();
	}
}
