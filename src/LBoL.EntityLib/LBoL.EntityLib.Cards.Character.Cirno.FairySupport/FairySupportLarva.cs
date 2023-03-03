using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Cards.Character.Cirno.FairySupport;

[UsedImplicitly]
public sealed class FairySupportLarva : FairySupport
{
	protected override IEnumerable<BattleAction> FairySupportActions(int times)
	{
		yield return new CastBlockShieldAction(Battle.Player, Value1 * times, 0, BlockShieldType.Direct, cast: false);
	}
}
