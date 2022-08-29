using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Attributes;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Neutral.NoColor;

namespace LBoL.EntityLib.Cards.Neutral.Blue;

[UsedImplicitly]
public sealed class WaterPrincess : Card
{
	protected override int AdditionalShield => Value1 * Battle.HandZone.Count((Card card) => card != this);

	[UsedImplicitly]
	[LocalizeProperty(IsDecorated = true)]
	private string ExtraDescription1 { get; set; }

	protected override string GetBaseDescription()
	{
		if (!DebutActive)
		{
			return ExtraDescription1;
		}
		return base.GetBaseDescription();
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		if (DebutActive)
		{
			yield return new AddCardsToHandAction(Library.CreateCard<UManaCard>());
		}
	}
}
