using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class QinaKapian : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.UsUsed, OnUsUsed);
	}

	private IEnumerable<BattleAction> OnUsUsed(UsUsingEventArgs args)
	{
		NotifyActivating();
		yield return new DamageAction(Owner, Owner, DamageInfo.HpLose(Value1));
		yield return new DrawManyCardAction(Value2);
	}
}
