using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class UfoSet : Exhibit
{
	private List<Card> _cards;

	public override bool CanLoseInBattle => false;

	private static string StickerName => "UfoSet";

	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		HandleBattleEvent(Battle.CardUsed, OnCardUsed);
		HandleBattleEvent(Battle.CardPlayed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		NotifyActivating();
		_cards = new List<Card>
		{
			Battle.RollCard(new CardWeightTable(RarityWeightTable.OnlyCommon, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot)),
			Battle.RollCard(new CardWeightTable(RarityWeightTable.OnlyUncommon, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot)),
			Battle.RollCard(new CardWeightTable(RarityWeightTable.OnlyRare, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot))
		};
		foreach (Card card in _cards)
		{
			SetCardSticker(card);
		}
		yield return new AddCardsToDrawZoneAction(_cards, DrawZoneTarget.Random);
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			Card card = args.Card;
			if (_cards.Contains(card))
			{
				RemoveCardSticker(card);
			}
		}
	}

	private static void SetCardSticker(Card card)
	{
		card.IsEthereal = true;
		card.IsReplenish = true;
		card.SetEnchantmentId(StickerName);
	}

	private static void RemoveCardSticker(Card card)
	{
		card.IsEthereal = (card.IsUpgraded ? ((card.Config.UpgradedKeywords & Keyword.Ethereal) != 0) : ((card.Config.Keywords & Keyword.Ethereal) != 0));
		card.IsReplenish = (card.IsUpgraded ? ((card.Config.UpgradedKeywords & Keyword.Replenish) != 0) : ((card.Config.Keywords & Keyword.Replenish) != 0));
		card.ClearEnchantmentStickerId();
	}
}
