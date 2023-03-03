using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno.FairySupport;

[UsedImplicitly]
public sealed class FairySupportDaiyo : FairySupport
{
	protected override IEnumerable<BattleAction> FairySupportActions(int times)
	{
		yield return BuffAction<DaiyoSe>(Value1 * times);
	}
}
