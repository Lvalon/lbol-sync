using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Character.Cirno.Friend;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class FairyTrick : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return SacrificeAction(Value1);
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		List<Card> cards = new List<Card>
		{
			Library.CreateCard<SunnyFriend>(),
			Library.CreateCard<LunaFriend>(),
			Library.CreateCard<StarFriend>()
		};
		if (IsUpgraded)
		{
			cards.Add(Library.CreateCard<ClownpieceFriend>());
		}
		foreach (Card item in cards)
		{
			item.Summon();
		}
		if (Battle.HandZone.Count < Battle.MaxHand)
		{
			Card card = cards.Sample(BattleRng);
			cards.Remove(card);
			yield return new AddCardsToHandAction(card);
		}
		yield return new AddCardsToDrawZoneAction(cards, DrawZoneTarget.Random);
	}
}
