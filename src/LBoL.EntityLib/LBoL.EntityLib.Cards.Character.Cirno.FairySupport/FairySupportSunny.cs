using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.EntityLib.StatusEffects.Basic;

namespace LBoL.EntityLib.Cards.Character.Cirno.FairySupport;

[UsedImplicitly]
public sealed class FairySupportSunny : FairySupport
{
	protected override IEnumerable<BattleAction> FairySupportActions(int times)
	{
		yield return BuffAction<AmuletForCard>(times);
		if (Battle.Player.HasStatusEffect<AmuletForCard>())
		{
			yield return new CastBlockShieldAction(Battle.Player, Battle.Player.GetStatusEffect<AmuletForCard>().Level * times, 0);
		}
	}
}
