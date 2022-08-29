using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Basic;

[UsedImplicitly]
public sealed class Reflect : StatusEffect
{
	public string Gun { get; set; } = "Empty";

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.DamageReceived, OnDamageReceived);
	}

	private IEnumerable<BattleAction> OnDamageReceived(DamageEventArgs args)
	{
		if (args.Source != Owner && args.Source.IsAlive && args.DamageInfo.DamageType == DamageType.Attack && args.DamageInfo.Amount > 0f)
		{
			NotifyActivating();
			yield return new DamageAction(Owner, args.Source, DamageInfo.Reaction(Level), Gun);
			yield return new RemoveStatusEffectAction(this);
		}
	}
}
