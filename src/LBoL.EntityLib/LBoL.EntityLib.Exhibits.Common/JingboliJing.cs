using System;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
[ExhibitInfo(WeighterType = typeof(JingboliJingWeighter))]
public sealed class JingboliJing : Exhibit
{
	private class JingboliJingWeighter : IExhibitWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return gameRun.BaseDeck.Any((Card card) => card.ConfigRelativeKeywords.HasFlag(Keyword.Scry)) ? 1 : 0;
		}
	}

	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Battle.Scrying, (ScryEventArgs args) =>
		{
			args.ScryInfo = args.ScryInfo.IncreasedBy(Value1);
			args.AddModifier(this);
		});
	}
}
