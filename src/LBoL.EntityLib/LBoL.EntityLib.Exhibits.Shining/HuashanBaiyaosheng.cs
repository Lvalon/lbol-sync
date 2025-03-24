using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class HuashanBaiyaosheng : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(GameEventArgs args)
	{
		switch (Battle.Player.TurnCounter)
		{
		case 1:
			NotifyActivating();
			yield return new GainManaAction(Mana);
			break;
		case 2:
			NotifyActivating();
			yield return new HealAction(Battle.Player, Battle.Player, Value1);
			break;
		case 3:
			NotifyActivating();
			yield return new ApplyStatusEffectAction<TempFirepower>(Battle.Player, Value2);
			Blackout = true;
			break;
		}
	}
}
