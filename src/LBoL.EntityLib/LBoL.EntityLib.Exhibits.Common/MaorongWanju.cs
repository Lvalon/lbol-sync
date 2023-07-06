using System;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
[ExhibitInfo(WeighterType = typeof(MaorongWanjuWeighter))]
public sealed class MaorongWanju : Exhibit
{
	private class MaorongWanjuWeighter : IExhibitWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return gameRun.BaseDeck.Any((Card card) => card.CardType == CardType.Friend) ? 1 : 0;
		}
	}

	protected override void OnAdded(PlayerUnit player)
	{
		GameRun.ExtraLoyalty += Value1;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.ExtraLoyalty -= Value1;
	}
}
