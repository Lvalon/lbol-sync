using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class IceWing : Card
{
	[UsedImplicitly]
	public int BlueCount
	{
		get
		{
			if (Battle == null)
			{
				return 0;
			}
			return Battle.DrawZone.Count((Card card) => card.Config.Colors.Contains(ManaColor.Blue));
		}
	}

	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	protected override string GetBaseDescription()
	{
		if (Battle == null || BlueCount >= Value1)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription1;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new GainManaAction(Mana);
		List<Card> list = Battle.DrawZone.Where((Card card2) => card2.Config.Colors.Contains(ManaColor.Blue)).ToList();
		if (list.Count <= 0)
		{
			yield break;
		}
		List<Card> cards = list.SampleManyOrAll(Value1, GameRun.BattleRng).ToList();
		if (cards.Count <= 0)
		{
			yield break;
		}
		MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(cards)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		Card card = interaction.SelectedCard;
		yield return new MoveCardAction(card, CardZone.Hand);
		cards.Remove(card);
		if (cards.Count <= 0)
		{
			yield break;
		}
		foreach (Card item in cards)
		{
			yield return new MoveCardToDrawZoneAction(item, DrawZoneTarget.Bottom);
		}
	}
}
