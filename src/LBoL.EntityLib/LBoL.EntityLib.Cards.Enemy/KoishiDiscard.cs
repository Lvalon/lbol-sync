using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Enemy;

public sealed class KoishiDiscard : Card
{
	[UsedImplicitly]
	public string CardName
	{
		get
		{
			if (DiscardedCard == null)
			{
				return "Game.UnknownCard".Localize();
			}
			return DiscardedCard.Name;
		}
	}

	public Card DiscardedCard { get; set; }

	protected override string GetBaseDescription()
	{
		if (DiscardedCard == null)
		{
			return base.GetBaseDescription();
		}
		return GetExtraDescription1;
	}

	public override IEnumerable<BattleAction> OnDraw()
	{
		if (!Battle.HandZone.Any((Card card) => card != this))
		{
			yield break;
		}
		Card discard = Battle.HandZone.Where((Card card) => card != this).Sample(BattleRng);
		if (discard != null)
		{
			DiscardedCard = discard;
			yield return new DiscardAction(discard);
			if (discard is KoishiDiscard)
			{
				yield return new ExileCardAction(discard);
			}
			if (Battle.DrawAfterDiscard > 0)
			{
				int drawAfterDiscard = Battle.DrawAfterDiscard;
				Battle.DrawAfterDiscard = 0;
				yield return new DrawManyCardAction(drawAfterDiscard);
			}
		}
	}
}
