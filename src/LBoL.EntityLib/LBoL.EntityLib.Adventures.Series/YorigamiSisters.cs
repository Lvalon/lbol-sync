using System;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.EntityLib.Cards.Other.Adventure;
using LBoL.EntityLib.Cards.Other.Misfortune;
using Yarn;

namespace LBoL.EntityLib.Adventures.Series;

[AdventureInfo(WeighterType = typeof(YorigamiSistersWeighter))]
public sealed class YorigamiSisters : Adventure
{
	private class YorigamiSistersWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return (gameRun.Money >= 200) ? 1 : 0;
		}
	}

	protected override void InitVariables(IVariableStorage storage)
	{
		ArtificialJewellery artificialJewellery = LBoL.Core.Library.CreateCard<ArtificialJewellery>();
		storage.SetValue("$aJewellery", artificialJewellery.Id);
		storage.SetValue("$aJewelleryName", artificialJewellery.Name);
		BuyPeace buyPeace = LBoL.Core.Library.CreateCard<BuyPeace>();
		storage.SetValue("$buyPeace", buyPeace.Id);
		storage.SetValue("$buyPeaceName", buyPeace.Name);
	}
}
