using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno.FairySupport;

[UsedImplicitly]
public sealed class FairySupportLarva : Card
{
	public override bool OnRetainVisual => false;

	public override IEnumerable<BattleAction> OnRetain()
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return new CastBlockShieldAction(Battle.Player, Value1, 0, BlockShieldType.Direct, cast: false);
		}
	}

	public override IEnumerable<BattleAction> OnExile(CardZone srcZone)
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return new CastBlockShieldAction(Battle.Player, Value2, 0, BlockShieldType.Direct, cast: false);
		}
	}
}
