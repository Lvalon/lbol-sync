using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class Wanbaochui : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Battle.Player.DamageDealing, (DamageDealingEventArgs args) =>
		{
			if (args.ActionSource is Card { IsBasic: not false })
			{
				args.DamageInfo = args.DamageInfo.IncreaseBy(Value1);
				args.AddModifier(this);
			}
		});
		HandleBattleEvent(Battle.Player.BlockShieldGaining, (BlockShieldEventArgs args) =>
		{
			if (args.ActionSource is Card { IsBasic: not false })
			{
				args.Block += Value1;
				args.AddModifier(this);
			}
		});
	}
}
