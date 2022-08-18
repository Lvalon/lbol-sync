using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Cards.Other.Misfortune;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage2;

public sealed class YachieOppression : Adventure
{
	protected override void InitVariables(IVariableStorage storage)
	{
		string stringValue = new UniqueRandomPool<string>(fallback: true) { "YachieBattle" }.Sample(GameRun.AdventureRng);
		storage.SetValue("$randomElite", stringValue);
		Exhibit exhibit = Stage.RollExhibitInAdventure(new ExhibitWeightTable(RarityWeightTable.OnlyRare, new AppearanceWeightTable(1f, 0f, 1f, 0f)));
		storage.SetValue("$enemyExhibit", exhibit.Id);
		storage.SetValue("$enemyExhibitName", exhibit.Name);
		Pressure pressure = LBoL.Core.Library.CreateCard<Pressure>();
		storage.SetValue("$pressure", pressure.Id);
		storage.SetValue("$pressureName", pressure.Name);
	}
}
