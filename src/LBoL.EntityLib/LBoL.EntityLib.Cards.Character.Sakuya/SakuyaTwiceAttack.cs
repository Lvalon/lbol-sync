using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class SakuyaTwiceAttack : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		CardGuns = new Guns(GunName, Value1);
		foreach (GunPair gunPair in CardGuns.GunPairs)
		{
			yield return AttackAction(selector, gunPair);
		}
		yield return new AddCardsToDiscardAction(Library.CreateCards<Knife>(Value2));
	}
}
