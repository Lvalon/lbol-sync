using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.NoColor;

[UsedImplicitly]
public sealed class OtherSkill : Card
{
	private int Count { get; set; }

	[UsedImplicitly]
	public ManaGroup GainMana => Mana + ManaGroup.Colorlesses(Count);

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		string owner = args.Card.Config.Owner;
		string id = Battle.Player.Id;
		if (owner.Length > 0 && owner != id)
		{
			NotifyActivating();
			Count++;
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new DrawManyCardAction(Value1);
		yield return new GainManaAction(GainMana);
	}
}
