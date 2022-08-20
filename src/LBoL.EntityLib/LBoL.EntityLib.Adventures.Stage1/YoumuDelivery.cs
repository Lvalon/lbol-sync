using System;
using JetBrains.Annotations;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Cards.Other.Misfortune;
using LBoL.EntityLib.Exhibits.Adventure;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage1;

[AdventureInfo(WeighterType = typeof(YoumuDeliveryWeighter))]
public sealed class YoumuDelivery : Adventure
{
	private class YoumuDeliveryWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			if (gameRun.BaseDeck.Count > 0)
			{
				return 1f;
			}
			return 0f;
		}
	}

	protected override void InitVariables(IVariableStorage storage)
	{
		YuyukoMisfortune yuyukoMisfortune = LBoL.Core.Library.CreateCard<YuyukoMisfortune>();
		storage.SetValue("$hunger", yuyukoMisfortune.Id);
		storage.SetValue("$hungerName", yuyukoMisfortune.Name);
		SadinYuebing sadinYuebing = LBoL.Core.Library.CreateExhibit<SadinYuebing>();
		storage.SetValue("$bing", sadinYuebing.Id);
		storage.SetValue("$bingName", sadinYuebing.Name);
	}

	[RuntimeCommand("morphCards", "")]
	[UsedImplicitly]
	public void MorphCards()
	{
		Card[] array = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(new RarityWeightTable(1f, 0.6f, 0.06f, 0f), OwnerWeightTable.Valid, CardTypeWeightTable.NormalLoot), 1, applyFactors: true, (CardConfig config) => config.Colors.Count > 1);
		array[0].Upgrade();
		GameRun.AddDeckCards(array, triggerVisual: true);
	}
}
