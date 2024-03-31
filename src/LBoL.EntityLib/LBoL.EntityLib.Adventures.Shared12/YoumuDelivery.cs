using System;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using Yarn;

namespace LBoL.EntityLib.Adventures.Shared12;

[AdventureInfo(WeighterType = typeof(YoumuDeliveryWeighter))]
public sealed class YoumuDelivery : Adventure
{
	private class YoumuDeliveryWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			if (gameRun.BaseDeckWithOutUnremovable.Count((Card c) => c.CardType != CardType.Misfortune && c.CardType != CardType.Status) > 0)
			{
				return 1f;
			}
			return 0f;
		}
	}

	protected override void InitVariables(IVariableStorage storage)
	{
		Card card = GameRun.RollTransformCard(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.EliteCard, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), applyFactors: false, battleRolling: false, (CardConfig config) => config.Colors.Count > 1);
		storage.SetValue("$transformCard", card.Id);
	}

	[RuntimeCommand("gainTuanzi", "")]
	[UsedImplicitly]
	public void GainTuanzi()
	{
		GameRun.ExtraFlags.Add("YoumuTuanzi");
	}

	[RuntimeCommand("tagYoumuMooncake", "")]
	[UsedImplicitly]
	public void TagYoumuMooncake()
	{
		GameRun.ExtraFlags.Add("YoumuMooncake");
	}
}
