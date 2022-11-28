using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class FairyTreeSe : StatusEffect
{
	private bool isActived { get; set; }

	public ManaGroup Mana => ManaGroup.Philosophies(Level);

	protected override void OnAdded(Unit unit)
	{
		isActived = true;
		HandleOwnerEvent(Battle.Player.TurnStarted, (UnitEventArgs _) =>
		{
			isActived = true;
		});
		ReactOwnerEvent(Battle.CardsAddedToHand, OnCardsAddedToHand);
	}

	private IEnumerable<BattleAction> OnCardsAddedToHand(CardsEventArgs args)
	{
		if (args.Cards.Any((Card c) => c.CardType == CardType.Skill) && isActived)
		{
			NotifyActivating();
			yield return new GainManaAction(Mana);
			yield return new DrawManyCardAction(Level);
			isActived = false;
		}
	}
}
