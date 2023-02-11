using System;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Randoms;
using Yarn;

namespace LBoL.EntityLib.Adventures.FirstPlace;

public sealed class MiyoiBartender : Adventure
{
	protected override void InitVariables(IVariableStorage storage)
	{
		string stringValue = new UniqueRandomPool<string>(fallback: true)
		{
			"37",
			"38",
			"39"
		}.Sample(GameRun.AdventureRng) ?? throw new ArgumentNullException();
		storage.SetValue("$randomOpponent", stringValue);
		Exhibit exhibit = Stage.RollExhibitInAdventure(new ExhibitWeightTable(RarityWeightTable.OnlyRare, new AppearanceWeightTable(1f, 0f, 1f, 0f)));
		storage.SetValue("$isSentinel", exhibit.Config.IsSentinel);
		storage.SetValue("$randomExhibit", exhibit.Id);
	}
}
