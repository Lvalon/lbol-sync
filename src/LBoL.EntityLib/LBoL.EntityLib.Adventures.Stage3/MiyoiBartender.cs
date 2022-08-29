using System;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Cards.Other.Misfortune;
using LBoL.EntityLib.Exhibits.Adventure;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage3;

public sealed class MiyoiBartender : Adventure
{
	protected override void InitVariables(IVariableStorage storage)
	{
		JingQiXi jingQiXi = LBoL.Core.Library.CreateExhibit<JingQiXi>();
		storage.SetValue("$jingQiXi", jingQiXi.Id);
		storage.SetValue("$jingQiXiName", jingQiXi.Name);
		Drunk drunk = LBoL.Core.Library.CreateCard<Drunk>();
		storage.SetValue("$drunk", drunk.Id);
		storage.SetValue("$drunkName", drunk.Name);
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
		storage.SetValue("$randomExhibitName", exhibit.Name);
	}
}
