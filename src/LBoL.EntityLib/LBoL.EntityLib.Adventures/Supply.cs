using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.EntityLib.Exhibits.Adventure;
using LBoL.EntityLib.Exhibits.Rare;
using Yarn;

namespace LBoL.EntityLib.Adventures;

public sealed class Supply : Adventure
{
	protected override void InitVariables(IVariableStorage storage)
	{
		int num = GameRun.CurrentStage.Level switch
		{
			1 => 1, 
			2 => 2, 
			3 => 3, 
			_ => 1, 
		};
		Exhibit exhibit = ((num == 1) ? LBoL.Core.Library.CreateExhibit<WaijieYanjing>() : Stage.GetSupplyExhibit());
		Exhibit supplyExhibit = Stage.GetSupplyExhibit();
		if (exhibit.Config.Keywords.HasFlag(Keyword.Power) || supplyExhibit.Config.Keywords.HasFlag(Keyword.Power))
		{
			storage.SetValue("$hasPowerExhibit", boolValue: true);
		}
		storage.SetValue("$FlagA", !exhibit.Config.IsSentinel);
		storage.SetValue("$FlagB", !supplyExhibit.Config.IsSentinel);
		storage.SetValue("$stageNo", num);
		storage.SetValue("$exhibitA", exhibit.Id);
		storage.SetValue("$exhibitAName", exhibit.Name);
		storage.SetValue("$exhibitB", supplyExhibit.Id);
		storage.SetValue("$exhibitBName", supplyExhibit.Name);
		bool boolValue = GameRun.Player.HasExhibit<GaodangShoubao>();
		if (exhibit.Config.IsSentinel || supplyExhibit.Config.IsSentinel)
		{
			boolValue = false;
		}
		storage.SetValue("$bothFlag", boolValue);
	}

	[RuntimeCommand("getDialogues", "")]
	[UsedImplicitly]
	public void GetDialogues()
	{
		List<int> list = new List<int>();
		for (int i = 1; i <= 5; i++)
		{
			if (!GameRun.ExtraFlags.Contains("SupplyYes" + i))
			{
				list.Add(i);
			}
		}
		int num = ((list.Count > 0) ? list.Sample(GameRun.AdventureRng) : Enumerable.Range(1, 5).Sample(GameRun.AdventureRng));
		List<int> list2 = new List<int>();
		for (int j = 1; j <= 5; j++)
		{
			if (!GameRun.ExtraFlags.Contains("SupplyNo" + j))
			{
				list2.Add(j);
			}
		}
		int num2 = ((list2.Count > 0) ? list2.Sample(GameRun.AdventureRng) : Enumerable.Range(1, 5).Sample(GameRun.AdventureRng));
		GameRun.ExtraFlags.Add("SupplyYes" + num);
		GameRun.ExtraFlags.Add("SupplyNo" + num2);
		string value = Storage.GetValue<string>($"$Yes{num}Dialogue");
		string value2 = Storage.GetValue<string>($"$No{num2}Dialogue");
		Storage.SetValue("$YesDialogue", value);
		Storage.SetValue("$NoDialogue", value2);
	}
}
