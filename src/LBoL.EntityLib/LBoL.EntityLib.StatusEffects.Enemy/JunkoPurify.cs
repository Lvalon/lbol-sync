using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

public sealed class JunkoPurify : StatusEffect
{
	public override string UnitEffectName => "JunkoPurify";

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (Battle.Player.IsInTurn && Battle.BattleMana.HasTrivial)
		{
			NotifyActivating();
			yield return PerformAction.Gun(Owner, Battle.Player, "Junko3C");
			yield return ConvertManaAction.Purify(Battle.BattleMana, Level);
			JunkoLily statusEffect = Owner.GetStatusEffect<JunkoLily>();
			if (statusEffect != null)
			{
				statusEffect.NotifyActivating();
				yield return new DamageAction(Owner, Battle.Player, DamageInfo.HpLose(statusEffect.Level, dontBreakPerfect: true), "JunkoLilyLaser");
			}
		}
	}
}
