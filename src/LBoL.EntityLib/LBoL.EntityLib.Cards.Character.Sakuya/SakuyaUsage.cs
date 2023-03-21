using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class SakuyaUsage : Card
{
	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	public override bool Triggered => PlayCount + 1 >= Value2;

	protected override string GetBaseDescription()
	{
		if (PlayCount <= 0)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription1;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new DrawManyCardAction(Value1);
		if (PlayInTriggered)
		{
			yield return new RemoveCardAction(this);
			yield return new AddCardsToDrawZoneAction(Library.CreateCards<SakuyaUsage2>(1), DrawZoneTarget.Top);
		}
	}
}
