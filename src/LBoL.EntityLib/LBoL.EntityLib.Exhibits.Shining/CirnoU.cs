using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class CirnoU : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.StatisticalTotalDamageDealt, OnStatisticalDamageDealt);
	}

	private IEnumerable<BattleAction> OnStatisticalDamageDealt(StatisticalDamageEventArgs args)
	{
		if (!(args.ActionSource is Card card) || !card.Config.Colors.Contains(ManaColor.Blue))
		{
			yield break;
		}
		bool activated = false;
		foreach (var (unit2, source) in args.ArgsTable)
		{
			if (unit2.IsAlive && source.Count((DamageEventArgs damageAgs) =>
			{
				DamageInfo damageInfo = damageAgs.DamageInfo;
				return damageInfo.DamageType == DamageType.Attack && damageInfo.Amount > 0f;
			}) > 0)
			{
				if (!activated)
				{
					NotifyActivating();
					activated = true;
				}
				yield return new ApplyStatusEffectAction<Cold>(unit2);
			}
		}
	}
}
