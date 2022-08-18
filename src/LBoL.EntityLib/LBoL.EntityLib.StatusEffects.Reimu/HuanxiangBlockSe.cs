using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Reimu;

[UsedImplicitly]
public sealed class HuanxiangBlockSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.CardExiled, OnCardExiled);
	}

	private IEnumerable<BattleAction> OnCardExiled(CardEventArgs args)
	{
		NotifyActivating();
		yield return new CastBlockShieldAction(Battle.Player, Level, 0, BlockShieldType.Direct, cast: false);
	}
}
