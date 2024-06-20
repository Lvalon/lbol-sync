using System;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Stages.NormalStages;
using Yarn;

namespace LBoL.EntityLib.Adventures.FirstPlace;

public sealed class MiyoiBartender : Adventure
{
	protected override void InitVariables(IVariableStorage storage)
	{
		UniqueRandomPool<string> uniqueRandomPool = new UniqueRandomPool<string>(fallback: true)
		{
			"37",
			"38",
			"39"
		};
		if (Stage is WindGodLake)
		{
			uniqueRandomPool = Stage.EnemyPoolAct3;
		}
		string stringValue = uniqueRandomPool.Sample(GameRun.StationRng) ?? throw new ArgumentNullException();
		storage.SetValue("$randomOpponent", stringValue);
		Exhibit exhibit = Stage.RollExhibitInAdventure(new ExhibitWeightTable(RarityWeightTable.OnlyRare, new AppearanceWeightTable(1f, 0f, 1f, 0f)));
		storage.SetValue("$isSentinel", exhibit.Config.IsSentinel);
		storage.SetValue("$randomExhibit", exhibit.Id);
	}
}
