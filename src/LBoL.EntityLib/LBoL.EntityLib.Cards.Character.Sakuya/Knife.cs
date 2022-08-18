using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class Knife : Card
{
	[UsedImplicitly]
	public DamageInfo DropDamage => DamageInfo.Attack(Value1);

	public override bool OnDiscardVisual => false;

	public override bool OnExileVisual => false;

	public override bool OnMoveVisual => false;

	public override IEnumerable<BattleAction> OnDiscard(CardZone srcZone)
	{
		if (Battle.BattleShouldEnd || srcZone != CardZone.Hand)
		{
			return null;
		}
		return LeaveHandReactor();
	}

	public override IEnumerable<BattleAction> OnExile(CardZone srcZone)
	{
		if (Battle.BattleShouldEnd || srcZone != CardZone.Hand)
		{
			return null;
		}
		return LeaveHandReactor();
	}

	public override IEnumerable<BattleAction> OnMove(CardZone srcZone, CardZone dstZone)
	{
		if (Battle.BattleShouldEnd || srcZone != CardZone.Hand || dstZone == CardZone.Hand)
		{
			return null;
		}
		return LeaveHandReactor();
	}

	private IEnumerable<BattleAction> LeaveHandReactor()
	{
		EnemyUnit unit = Battle.EnemyGroup.Alives.MinBy((EnemyUnit enemyUnit) => enemyUnit.Hp);
		yield return new DamageAction(Battle.Player, unit, DropDamage, IsUpgraded ? "TSakuyaKnifeAutoB" : "TSakuyaKnifeAuto");
	}
}
