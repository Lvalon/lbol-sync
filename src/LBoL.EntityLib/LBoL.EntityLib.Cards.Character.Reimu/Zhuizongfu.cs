using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class Zhuizongfu : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		CardGuns = new Guns(GunName, Value1);
		foreach (GunPair gunPair in CardGuns.GunPairs)
		{
			yield return AttackAction(selector, gunPair);
		}
		if (Battle.Player.HasStatusEffect<TempFirepower>())
		{
			yield return new GainManaAction(Mana);
		}
	}
}
