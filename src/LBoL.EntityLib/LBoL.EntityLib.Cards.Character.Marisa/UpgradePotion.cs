using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Marisa;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class UpgradePotion : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new AddCardsToDrawZoneAction(Library.CreateCards<Potion>(Value2), DrawZoneTarget.Random);
		yield return BuffAction<PotionBaseDamageSe>(Value1);
		if (IsUpgraded)
		{
			yield return BuffAction<UpgradePotionSe>(Value1);
		}
	}
}
