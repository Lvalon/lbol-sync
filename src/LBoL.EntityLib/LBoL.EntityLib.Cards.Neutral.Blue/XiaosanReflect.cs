using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Basic;

namespace LBoL.EntityLib.Cards.Neutral.Blue;

[UsedImplicitly]
public sealed class XiaosanReflect : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		yield return BuffAction<Reflect>(Value1);
		if (Battle.Player.HasStatusEffect<Reflect>())
		{
			Battle.Player.GetStatusEffect<Reflect>().Gun = (IsUpgraded ? Config.GunNameBurst : Config.GunName);
		}
	}
}
