using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.EntityLib.Cards.Other.Misfortune;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage1;

public sealed class TewiThreat : Adventure
{
	protected override void InitVariables(IVariableStorage storage)
	{
		Misfortune misfortune = LBoL.Core.Library.CreateCard<Misfortune>();
		storage.SetValue("$misfortune", misfortune.Id);
		storage.SetValue("$misfortuneName", misfortune.Name);
	}
}
