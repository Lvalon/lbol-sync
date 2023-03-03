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
public sealed class FairySupportSunny : FairySupport
{
	public override IEnumerable<BattleAction> OnExile(CardZone srcZone)
	{
		EnemyUnit unit = Battle.EnemyGroup.Alives.MaxBy((EnemyUnit enemyUnit) => enemyUnit.Hp);
		yield return new DamageAction(Battle.Player, unit, DamageInfo.Reaction(Value1), "gun1");
	}

	protected override IEnumerable<BattleAction> FairySupportActions(int times)
	{
		DeltaValue1 += Value2 * times;
		NotifyChanged();
		yield return null;
	}
}
