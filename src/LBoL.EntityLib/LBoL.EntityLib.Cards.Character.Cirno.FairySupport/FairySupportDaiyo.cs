using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno.FairySupport;

[UsedImplicitly]
public sealed class FairySupportDaiyo : FairySupport
{
	protected override IEnumerable<BattleAction> FairySupportActions(int times)
	{
		Card card = (from c in Battle.DrawZone
			where c.HasKeyword(Keyword.Basic)
			where c.CardType == CardType.Attack
			select c).Sample(Battle.GameRun.BattleRng);
		if (card != null)
		{
			card.DeltaDamage += Value1;
		}
		else
		{
			IEnumerable<Card> first = from c in Battle.HandZone
				where c.HasKeyword(Keyword.Basic)
				where c.CardType == CardType.Attack
				select c;
			IEnumerable<Card> second = from c in Battle.DiscardZone
				where c.HasKeyword(Keyword.Basic)
				where c.CardType == CardType.Attack
				select c;
			IEnumerable<Card> source = first.Concat(second);
			if (source.FirstOrDefault() != null)
			{
				source.Sample(Battle.GameRun.BattleRng).DeltaDamage += Value1;
			}
		}
		yield return null;
	}
}
