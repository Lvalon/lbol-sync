using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.Core.Stations;
using LBoL.EntityLib.Cards.Other.Adventure;
using LBoL.EntityLib.Cards.Other.Misfortune;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage2;

public sealed class RingoEmp : Adventure
{
	protected override void InitVariables(IVariableStorage storage)
	{
		EmpCard empCard = LBoL.Core.Library.CreateCard<EmpCard>();
		storage.SetValue("$emp", empCard.Id);
		storage.SetValue("$empName", empCard.Name);
		MarisaForget marisaForget = LBoL.Core.Library.CreateCard<MarisaForget>();
		storage.SetValue("$forget", marisaForget.Id);
		storage.SetValue("$forgetName", marisaForget.Name);
		Card[] shopToolCards = Stage.GetShopToolCards(3);
		storage.SetValue("$tool1", shopToolCards[0].Id);
		storage.SetValue("$tool2", shopToolCards[1].Id);
		storage.SetValue("$tool3", shopToolCards[2].Id);
	}

	[UsedImplicitly]
	[RuntimeCommand("dropTools", "")]
	public void DropTools()
	{
		Card[] shopToolCards = Stage.GetShopToolCards(3);
		foreach (Card card in shopToolCards)
		{
			Station.Rewards.Add(StationReward.CreateToolCard(card));
		}
	}
}
