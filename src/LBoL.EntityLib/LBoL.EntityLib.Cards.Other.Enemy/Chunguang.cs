using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Other.Enemy;

[UsedImplicitly]
public sealed class Chunguang : Card
{
	public override IEnumerable<BattleAction> OnDraw()
	{
		if (Battle.BattleMana.HasTrivial)
		{
			yield return ConvertManaAction.Purify(Battle.BattleMana, Value1);
		}
	}
}
