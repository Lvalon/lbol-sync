using System.Collections.Generic;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

public sealed class InfinityGemsSe : StatusEffect
{
	private bool _done;

	protected override void OnAdded(Unit unit)
	{
		_done = false;
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
		React(FirstGain(unit));
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		if (!_done)
		{
			NotifyActivating();
			List<Card> list = new List<Card>();
			list.AddRange(Battle.DrawZone);
			list.AddRange(Battle.DiscardZone);
			list.AddRange(Battle.HandZone);
			Card[] exileCards = list.SampleMany(list.Count / 2, GameRun.EnemyBattleRng);
			yield return PerformAction.Animation(Owner, "shoot3", 0.5f, "FingerSnap", 0.3f);
			yield return new ExileManyCardAction(exileCards);
			_done = true;
		}
	}

	private IEnumerable<BattleAction> FirstGain(Unit unit)
	{
		yield return PerformAction.EffectMessage(unit, "SeijaExhibitLoop", "OnPropertyChanged", this);
	}
}
