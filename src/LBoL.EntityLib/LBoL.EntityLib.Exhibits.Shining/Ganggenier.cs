using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class Ganggenier : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Owner.DamageDealing, OnDamageDealing);
	}

	private void OnDamageDealing(DamageDealingEventArgs args)
	{
		if (args.ActionSource is Card card && card.Config.Type == CardType.Attack)
		{
			DamageInfo damageInfo = args.DamageInfo;
			damageInfo.IsAccuracy = true;
			args.DamageInfo = damageInfo;
			args.AddModifier(this);
		}
	}
}
