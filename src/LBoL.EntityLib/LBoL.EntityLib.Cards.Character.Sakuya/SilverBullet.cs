using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class SilverBullet : Card
{
	[UsedImplicitly]
	public int KnifeCount
	{
		get
		{
			if (Battle != null)
			{
				return Battle.EnumerateAllCardsButExile().Count((Card card) => card is Knife);
			}
			return 0;
		}
	}

	protected override int AdditionalBlock => Value1 * KnifeCount;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		yield return DefenseAction(cast: false);
	}
}
