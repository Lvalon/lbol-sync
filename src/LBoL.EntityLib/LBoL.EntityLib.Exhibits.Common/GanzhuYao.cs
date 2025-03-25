using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class GanzhuYao : Exhibit
{
	public override string OverrideIconName
	{
		get
		{
			if (Counter != 0)
			{
				return Id + "Inactive";
			}
			return Id;
		}
	}

	public override bool ShowCounter => false;

	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(Owner.Dying, OnDying);
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}

	private void OnDying(DieEventArgs args)
	{
		if (Counter == 0)
		{
			NotifyActivating();
			int num = ((double)(args.Unit.MaxHp * Value1) / 100.0).RoundToInt();
			GameRun.SetHpAndMaxHp(num, num);
			args.CancelBy(this);
			Counter = 1;
			if (GameRun.Battle != null)
			{
				React(new ApplyStatusEffectAction<Firepower>(Owner, Value2));
				Blackout = true;
			}
		}
	}

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		HandleBattleEvent(Battle.Player.TurnEnded, (UnitEventArgs _) =>
		{
			if (Counter == 1)
			{
				Blackout = true;
			}
		});
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		if (Counter == 1)
		{
			NotifyActivating();
			yield return new ApplyStatusEffectAction<Firepower>(Owner, Value2);
			Blackout = true;
		}
	}
}
