using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.EntityLib.Exhibits.Adventure;
using LBoL.EntityLib.Exhibits.Common;
using UnityEngine;
using Yarn;

namespace LBoL.EntityLib.Adventures;

public sealed class RinnosukeTrade : Adventure
{
	private const float SellPricePercentage = 60f;

	protected override void InitVariables(IVariableStorage storage)
	{
		List<Exhibit> list = GameRun.Player.Exhibits.Where((Exhibit e) => e.LosableType == ExhibitLosableType.Losable).SampleManyOrAll(2, GameRun.AdventureRng).ToList();
		if (list.Count >= 2)
		{
			storage.SetValue("$canSell1", boolValue: true);
			storage.SetValue("$exhibit1", list[0].Id);
			storage.SetValue("$exhibit1Price", GetExhibitPrice(list[0]));
			storage.SetValue("$canSell2", boolValue: true);
			storage.SetValue("$exhibit2", list[1].Id);
			storage.SetValue("$exhibit2Price", GetExhibitPrice(list[1]));
		}
		else if (list.Count >= 1)
		{
			storage.SetValue("$canSell1", boolValue: true);
			storage.SetValue("$exhibit1", list[0].Id);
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
		float num2 = GameRun.ShopRng.NextFloat(-0.08f, 0f) + 1f;
		return Mathf.RoundToInt((float)Mathf.RoundToInt((float)num * num2) * 60f / 100f);
	}

	[RuntimeCommand("sellExhibit", "")]
	[UsedImplicitly]
	public void SellExhibit(string id)
	{
		Exhibit exhibit = GameRun.Player.GetExhibit(id);
		if (exhibit != null)
		{
			GameRun.LoseExhibit(exhibit, triggerVisual: true, removeFromRecord: true);
		}
		if ((exhibit is ZhangchibangQiu || exhibit is Zijing || exhibit is Taozi) && GameRun.IsAutoSeed && GameRun.JadeBoxes.Empty())
		{
			GameRun.AchievementHandler.UnlockAchievement(AchievementKey.RinnosukeAdventure);
		}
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
