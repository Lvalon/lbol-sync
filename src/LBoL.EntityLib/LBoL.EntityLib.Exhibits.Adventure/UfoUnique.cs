using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class UfoUnique : Exhibit
{
	private List<Card> _cards;

	public override bool CanLoseInBattle => false;

	private static string StickerName => "UfoUnique";

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		ReactBattleEvent(Battle.CardRetained, OnCardRetained);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		NotifyActivating();
		Card card = Battle.RollTransformCard(new CardWeightTable(RarityWeightTable.OnlyRare, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot));
		_cards = new List<Card> { card };
		SetCardSticker(card);
		yield return new AddCardsToHandAction(card);
	}

	private IEnumerable<BattleAction> OnCardRetained(CardEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			Card card = args.Card;
			if (_cards.Contains(card))
			{
				NotifyActivating();
				Card desCard = card.Config.Rarity switch
				{
					Rarity.Common => Battle.RollTransformCard(new CardWeightTable(RarityWeightTable.OnlyCommon, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), (CardConfig config) => config.Id != card.Id), 
					Rarity.Uncommon => Battle.RollTransformCard(new CardWeightTable(RarityWeightTable.OnlyUncommon, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), (CardConfig config) => config.Id != card.Id), 
					Rarity.Rare => Battle.RollTransformCard(new CardWeightTable(RarityWeightTable.OnlyRare, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), (CardConfig config) => config.Id != card.Id), 
					_ => Battle.RollTransformCard(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), (CardConfig config) => config.Id != card.Id), 
				};
				yield return new TransformCardAction(card, desCard, TransformCardType.Ufo);
				_cards.Remove(card);
				_cards.Add(desCard);
				RemoveCardSticker(card);
				SetCardSticker(desCard);
			}
		}
	}

	private static void SetCardSticker(Card card)
	{
		card.IsRetain = true;
		card.IsEthereal = false;
		card.SetEnchantmentId(StickerName);
	}

	private static void RemoveCardSticker(Card card)
	{
		card.IsRetain = (card.IsUpgraded ? ((card.Config.UpgradedKeywords & Keyword.Retain) != 0) : ((card.Config.Keywords & Keyword.Retain) != 0));
		card.IsEthereal = (card.IsUpgraded ? ((card.Config.UpgradedKeywords & Keyword.Ethereal) != 0) : ((card.Config.Keywords & Keyword.Ethereal) != 0));
		card.ClearEnchantmentStickerId();
	}
}
