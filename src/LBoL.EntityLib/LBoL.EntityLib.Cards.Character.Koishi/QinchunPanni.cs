using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class QinchunPanni : Card
{
	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	private string ExtraDescription2 => LocalizeProperty("ExtraDescription1", decorated: true);

	protected override string GetBaseDescription()
	{
		if (Battle == null)
		{
			return base.GetBaseDescription();
		}
		if (!Battle.Player.HasStatusEffect<Benwo>())
		{
			return ExtraDescription2;
		}
		return ExtraDescription1;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (!Battle.Player.HasStatusEffect<Benwo>())
		{
			EnemyUnit target = Battle.EnemyGroup.Alives.MinBy((EnemyUnit unit) => unit.Hp);
			yield return AttackAction(target, Damage, GunName);
		}
		else
		{
			yield return DefenseAction();
		}
	}
}
