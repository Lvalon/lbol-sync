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
	private Card[] tools;

	protected override void InitVariables(IVariableStorage storage)
	{
		EmpCard empCard = LBoL.Core.Library.CreateCard<EmpCard>();
		storage.SetValue("$emp", empCard.Id);
		storage.SetValue("$empName", empCard.Name);
		MarisaForget marisaForget = LBoL.Core.Library.CreateCard<MarisaForget>();
		storage.SetValue("$forget", marisaForget.Id);
		storage.SetValue("$forgetName", marisaForget.Name);
		tools = Stage.GetShopToolCards(3);
		storage.SetValue("$tool1", tools[0].Id);
		storage.SetValue("$tool2", tools[1].Id);
		storage.SetValue("$tool3", tools[2].Id);
	}

	[RuntimeCommand("dropTools", "")]
	[UsedImplicitly]
	public void DropTools()
	{
		Card[] array = tools;
		foreach (Card card in array)
		{
			Station.Rewards.Add(StationReward.CreateToolCard(card));
		}
	}
}
