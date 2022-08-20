using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Units;
using LBoL.EntityLib.Exhibits.Adventure;
using UnityEngine;
using Yarn;

namespace LBoL.EntityLib.Adventures;

public sealed class RinnosukeTrade : Adventure
{
	private const float SellPricePercentage = 60f;

	protected override void InitVariables(IVariableStorage storage)
	{
		PlayerUnit player = GameRun.Player;
		storage.SetValue("$hasGlasses", GameRun.Player.HasExhibit<WaijieYanjing>());
		WaijieYanjing waijieYanjing = LBoL.Core.Library.CreateExhibit<WaijieYanjing>();
		storage.SetValue("$glasses", waijieYanjing.Id);
		storage.SetValue("$glassesName", waijieYanjing.Name);
		WaijieYouxiji waijieYouxiji = LBoL.Core.Library.CreateExhibit<WaijieYouxiji>();
		storage.SetValue("$ns", waijieYouxiji.Id);
		storage.SetValue("$nsName", waijieYouxiji.Name);
		List<Exhibit> list = player.Exhibits.Where((Exhibit e) => e.LosableType == ExhibitLosableType.Losable).SampleManyOrAll(2, GameRun.AdventureRng).ToList();
		if (list.Count >= 2)
		{
			storage.SetValue("$canSell1", boolValue: true);
			storage.SetValue("$exhibit1", list[0].Id);
			storage.SetValue("$exhibit1Name", list[0].Name);
			storage.SetValue("$exhibit1Price", GetExhibitPrice(list[0]));
			storage.SetValue("$canSell2", boolValue: true);
			storage.SetValue("$exhibit2", list[1].Id);
			storage.SetValue("$exhibit2Name", list[1].Name);
			storage.SetValue("$exhibit2Price", GetExhibitPrice(list[1]));
		}
		else if (list.Count >= 1)
		{
			storage.SetValue("$canSell1", boolValue: true);
			storage.SetValue("$exhibit1", list[0].Id);
			storage.SetValue("$exhibit1Name", list[0].Name);
			storage.SetValue("$exhibit1Price", GetExhibitPrice(list[0]));
			storage.SetValue("$canSell2", boolValue: false);
		}
		else
		{
			storage.SetValue("$canSell1", boolValue: false);
			storage.SetValue("$canSell2", boolValue: false);
		}
	}

	private int GetExhibitPrice(Exhibit exhibit)
	{
		int num = exhibit.Config.Rarity switch
		{
			Rarity.Common => GlobalConfig.ExhibitPrices[0], 
			Rarity.Uncommon => GlobalConfig.ExhibitPrices[1], 
			Rarity.Rare => GlobalConfig.ExhibitPrices[2], 
			_ => throw new InvalidOperationException("exhibit rarity out of range."), 
		};
		float num2 = GameRun.ShopRng.NextFloat(-0.05f, 0.05f) + 1f;
		return Mathf.RoundToInt((float)Mathf.RoundToInt((float)num * num2) * 60f / 100f);
	}

	[RuntimeCommand("trade", "")]
	[UsedImplicitly]
	public IEnumerator Trade(int index)
	{
		LoseExhibit("WaijieYanjing");
		yield return GameRun.GainExhibitRunner(LBoL.Core.Library.CreateExhibit<WaijieYouxiji>(), triggerVisual: true, new VisualSourceData
		{
			SourceType = VisualSourceType.Vn,
			Index = index
		});
	}
}
