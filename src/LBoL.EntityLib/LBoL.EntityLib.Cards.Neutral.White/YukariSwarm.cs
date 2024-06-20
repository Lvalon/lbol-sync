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

namespace LBoL.EntityLib.Cards.Neutral.White;

[UsedImplicitly]
public sealed class YukariSwarm : Card
{
	private Guns Guns1 => new Guns(Config.GunName);

	private Guns Guns2 => new Guns(new string[2] { Config.GunName, Config.GunNameBurst });

	public override bool Triggered
	{
		get
		{
			if (Battle != null)
			{
				return Battle.ExileZone.Count >= Value1;
			}
			return false;
		}
	}

	public override Interaction Precondition()
	{
		if (Value2 <= 0)
		{
			return null;
		}
		List<Card> list = Battle.HandZone.Where((Card card) => card != this).ToList();
		if (!list.Empty())
		{
			return new SelectHandInteraction(0, Value2, list);
		}
		return null;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition != null)
		{
			IReadOnlyList<Card> selectedCards = ((SelectHandInteraction)precondition).SelectedCards;
			if (selectedCards.Count > 0)
			{
				yield return new ExileManyCardAction(selectedCards);
			}
		}
		CardGuns = ((Battle.ExileZone.Count >= Value1) ? Guns2 : Guns1);
		foreach (GunPair gunPair in CardGuns.GunPairs)
		{
			yield return AttackAction(selector, gunPair);
		}
	}
}
