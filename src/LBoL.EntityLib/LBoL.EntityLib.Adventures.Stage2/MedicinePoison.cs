using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.EntityLib.Cards.Other.Adventure;
using LBoL.EntityLib.Cards.Other.Misfortune;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage2;

public sealed class MedicinePoison : Adventure
{
	protected override void InitVariables(IVariableStorage storage)
	{
		SweetPoison sweetPoison = LBoL.Core.Library.CreateCard<SweetPoison>();
		storage.SetValue("$sweetPoison", sweetPoison.Id);
		storage.SetValue("$sweetPoisonName", sweetPoison.Name);
		LilyoftheValley lilyoftheValley = LBoL.Core.Library.CreateCard<LilyoftheValley>();
		storage.SetValue("$lily", lilyoftheValley.Id);
		storage.SetValue("$lilyName", lilyoftheValley.Name);
	}
}
