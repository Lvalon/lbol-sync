using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Cards.Character.Cirno.FairySupport;

[UsedImplicitly]
public sealed class FairySupportLily : FairySupport
{
	protected override IEnumerable<BattleAction> FairySupportActions(int times)
	{
		yield return new GainManaAction(Mana * times);
	}
}
