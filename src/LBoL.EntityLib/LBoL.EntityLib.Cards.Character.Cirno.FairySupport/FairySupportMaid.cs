using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Character.Cirno.FairySupport;

[UsedImplicitly]
public sealed class FairySupportMaid : Card
{
	public override bool OnRetainVisual => false;

	public override IEnumerable<BattleAction> OnRetain()
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			DeltaValue1 += Value2;
		}
		yield break;
	}

	public override IEnumerable<BattleAction> OnExile(CardZone srcZone)
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			EnemyUnit unit = Battle.EnemyGroup.Alives.MaxBy((EnemyUnit enemyUnit) => enemyUnit.Hp);
			yield return new DamageAction(Battle.Player, unit, DamageInfo.Reaction(Value1));
		}
	}
}
