using System.Collections.Generic;
using System.Linq;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Colorless.YijiSkills;

public sealed class YijiPurify : OptionCard
{
	public override IEnumerable<BattleAction> TakeEffectActions()
	{
		foreach (Card item in Battle.HandZone.Where((Card card) => !card.IsPurified))
		{
			item.NotifyActivating();
			item.IsPurified = true;
		}
		yield break;
	}
}
