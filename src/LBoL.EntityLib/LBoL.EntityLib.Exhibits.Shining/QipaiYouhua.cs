using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class QipaiYouhua : ShiningExhibit
{
	protected override void OnGain(PlayerUnit player)
	{
		GameRun.GainMoney(Value1, triggerVisual: true, new VisualSourceData
		{
			SourceType = VisualSourceType.Entity,
			Source = this
		});
		GameRun.UpgradeRandomCards(Value2);
		GameRun.GainMaxHp(Value3);
	}

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Owner.TurnStarted, OnOwnerTurnStarted);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		NotifyActivating();
		ManaGroup value = ManaGroup.Single(ManaColors.Colors.Sample(GameRun.BattleRng));
		yield return new GainManaAction(value);
	}
}
