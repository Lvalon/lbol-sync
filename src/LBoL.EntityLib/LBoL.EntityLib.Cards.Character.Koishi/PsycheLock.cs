using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.StatusEffects.ExtraTurn.Partners;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class PsycheLock : Card
{
	private readonly List<Type> _moods = new List<Type>();

	[UsedImplicitly]
	public int Count => 3 - _moods.Count;

	public override bool CanUse => Count == 0;

	public override bool Triggered => Count == 0;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return PerformAction.Effect(Battle.Player, "ExtraTime");
		yield return PerformAction.Sfx("ExtraTurnLaunch");
		yield return PerformAction.Animation(Battle.Player, "spell", 1.6f);
		yield return BuffAction<ExtraTurn>(1);
		if (IsUpgraded)
		{
			yield return BuffAction<UpgradeAllHandSe>();
		}
		yield return new RequestEndPlayerTurnAction();
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Player.StatusEffectAdded, OnPlayerSeAdded);
		if (Zone == CardZone.Hand)
		{
			EnterHand();
		}
	}

	private void OnPlayerSeAdded(StatusEffectApplyEventArgs args)
	{
		if (Zone == CardZone.Hand && args.Effect is Mood mood && !_moods.Contains(mood.GetType()))
		{
			_moods.Add(mood.GetType());
			NotifyChanged();
		}
	}

	public override IEnumerable<BattleAction> OnDraw()
	{
		EnterHand();
		return null;
	}

	public override IEnumerable<BattleAction> OnMove(CardZone srcZone, CardZone dstZone)
	{
		if (dstZone == CardZone.Hand)
		{
			EnterHand();
		}
		return null;
	}

	private void EnterHand()
	{
		StatusEffect statusEffect = Battle.Player.StatusEffects.FirstOrDefault((StatusEffect se) => se is Mood && !_moods.Contains(se.GetType()));
		if (statusEffect != null)
		{
			_moods.Add(statusEffect.GetType());
		}
	}

	public override void OnLeaveHand()
	{
		base.OnLeaveHand();
		_moods.Clear();
	}
}
