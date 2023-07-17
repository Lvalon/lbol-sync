using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Reimu;

namespace LBoL.EntityLib.StatusEffects.Reimu;

[UsedImplicitly]
public sealed class BoliPhantomSe : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Mana => ManaGroup.Empty;

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.CardExiled, OnCardExiled);
	}

	private IEnumerable<BattleAction> OnCardExiled(CardEventArgs args)
	{
		if (args.Cause != ActionCause.AutoExile && !(args.Card is Fengmozhen))
		{
			List<Card> list = new List<Card>();
			for (int i = 0; i < Level; i++)
			{
				Fengmozhen fengmozhen = Library.CreateCard<Fengmozhen>();
				fengmozhen.IsPhantom = true;
				fengmozhen.SetTurnCost(Mana);
				list.Add(fengmozhen);
			}
			NotifyActivating();
			yield return new AddCardsToHandAction(list);
		}
	}
}
