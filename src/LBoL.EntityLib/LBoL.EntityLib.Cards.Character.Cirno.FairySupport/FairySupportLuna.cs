using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.EntityLib.StatusEffects.Basic;

namespace LBoL.EntityLib.Cards.Character.Cirno.FairySupport;

[UsedImplicitly]
public sealed class FairySupportLuna : FairySupport
{
	protected override IEnumerable<BattleAction> FairySupportActions(int times)
	{
		yield return BuffAction<AmuletForCard>(times);
		if (Battle.Player.HasStatusEffect<AmuletForCard>())
		{
			yield return BuffAction<Reflect>(Battle.Player.GetStatusEffect<AmuletForCard>().Level * times);
		}
	}
}
