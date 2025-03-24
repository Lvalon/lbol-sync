using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Exhibits.Mythic;

[UsedImplicitly]
public sealed class HuoshuPiyi : MythicExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		NotifyActivating();
		yield return new CastBlockShieldAction(Owner, 0, Value1);
		yield return new ApplyStatusEffectAction<Firepower>(Owner, Value2);
	}
}
