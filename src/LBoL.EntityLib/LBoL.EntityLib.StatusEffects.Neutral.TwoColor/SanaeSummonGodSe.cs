using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

[UsedImplicitly]
public sealed class SanaeSummonGodSe : StatusEffect
{
	private string ExtraDescription => LocalizeProperty("ExtraDescription", decorated: true);

	protected override string GetBaseDescription()
	{
		if (Count != 1)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription;
	}

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			int count = Count - 1;
			Count = count;
			if (Count <= 0)
			{
				NotifyActivating();
				yield return new ApplyStatusEffectAction<Firepower>(Battle.Player, Level);
				yield return new ApplyStatusEffectAction<Spirit>(Battle.Player, Level);
				yield return new RemoveStatusEffectAction(this);
			}
		}
	}
}
