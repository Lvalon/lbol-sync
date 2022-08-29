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
		Exhibit eliteEnemyExhibit = Stage.GetEliteEnemyExhibit();
		storage.SetValue("$isSentinel", eliteEnemyExhibit.Config.IsSentinel);
		Storage.SetValue("$exhibitReward", eliteEnemyExhibit.Config.Id);
	}
}
