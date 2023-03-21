using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno.FairySupport;

[UsedImplicitly]
public sealed class FairySupportDayaojing : Card
{
	public override bool OnRetainVisual => false;

	public override IEnumerable<BattleAction> OnRetain()
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return BuffAction<SynergySe>(Value1);
		}
	}

	public override IEnumerable<BattleAction> OnExile(CardZone srcZone)
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return BuffAction<SynergySe>(Value2);
		}
	}
}
