using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class IdolTshirt : Exhibit
{
	public override string Name
	{
		get
		{
			if (Counter != 3)
			{
				return base.Name;
			}
			return ExtraDescription;
		}
	}

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		HandleBattleEvent(Battle.Player.TurnEnded, OnPlayerTurnEnded);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		NotifyActivating();
		GameRun.GainMaxHp(Counter);
		yield return new ApplyStatusEffectAction<LockedOn>(Battle.Player, Counter, null, null, null, 0f, startAutoDecreasing: false);
	}

	private void OnPlayerTurnEnded(GameEventArgs args)
	{
		Blackout = true;
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}

	[UsedImplicitly]
	public void SetToLarge()
	{
		Counter = 3;
	}
}
