using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.EntityLib.Cards.Other.Adventure;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage1;

public sealed class AssistKagerou : Adventure
{
	protected override void InitVariables(IVariableStorage storage)
	{
		WolfFur wolfFur = LBoL.Core.Library.CreateCard<WolfFur>();
		storage.SetValue("$wolfFur", wolfFur.Id);
		storage.SetValue("$wolfFurName", wolfFur.Name);
	}

	[UsedImplicitly]
	[RuntimeCommand("exhibitReward", "")]
	private void RewardExhibit()
	{
		string id = Stage.GetEliteEnemyExhibit().Config.Id;
		Storage.SetValue("$exhibitReward", id);
	}
}
