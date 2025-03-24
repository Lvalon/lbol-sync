using System;
using System.Collections.Generic;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.Exhibits.Seija;

namespace LBoL.EntityLib.StatusEffects.Enemy.Seija;

public sealed class InfinityGemsSe : SeijaSe
{
	protected override Type ExhibitType => typeof(InfinityGems);

	protected override void OnAdded(Unit unit)
	{
		base.OnAdded(unit);
		Count = 2;
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
		React(PerformAction.Sfx("GuirenItem"));
		React(PerformAction.EffectMessage(unit, "SeijaExhibitManager", "AddExhibit", this));
		Highlight = true;
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd && !Owner.HasStatusEffect<DragonBallSe>() && Owner.IsAlive && Count != 0)
		{
			int count = Count - 1;
			Count = count;
			if (Count == 0)
			{
				Highlight = false;
			}
			NotifyActivating();
			List<Card> list = new List<Card>();
			list.AddRange(Battle.DrawZone);
			list.AddRange(Battle.DiscardZone);
			list.AddRange(Battle.HandZone);
			Card[] exileCards = list.SampleMany(list.Count / 2, GameRun.EnemyBattleRng);
			yield return PerformAction.Animation(Owner, "skill1", 0.8f);
			yield return new ExileManyCardAction(exileCards);
		}
	}
}
