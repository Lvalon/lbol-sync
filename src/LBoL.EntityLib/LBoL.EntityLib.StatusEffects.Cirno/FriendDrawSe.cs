using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class FriendDrawSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		Card card = args.Card;
		if (card.CardType != CardType.Friend || card.Summoning)
		{
			yield break;
		}
		NotifyActivating();
		yield return new DrawManyCardAction(Level);
		if (card.UltimateUsed)
		{
			ManaGroup empty = ManaGroup.Empty;
			for (int i = 0; i < Level; i++)
			{
				empty += ManaGroup.Single(ManaColors.Colors.Sample(GameRun.BattleRng));
			}
			yield return new GainManaAction(empty);
		}
	}
}
