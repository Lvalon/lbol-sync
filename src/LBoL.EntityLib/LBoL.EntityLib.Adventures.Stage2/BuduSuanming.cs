using System;
using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.EntityLib.Exhibits.Seija;
using LBoL.EntityLib.Stages.NormalStages;
using UnityEngine;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage2;

[AdventureInfo(WeighterType = typeof(BuduSuanmingWeighter))]
public sealed class BuduSuanming : Adventure
{
	private class BuduSuanmingWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return (gameRun.Money >= 30) ? 1 : 0;
		}
	}

	private const int CostMoney = 30;

	private readonly List<Type> _pool = new List<Type>
	{
		typeof(Shendeng),
		typeof(HolyGrail),
		typeof(SihunYu)
	};

	protected override void InitVariables(IVariableStorage storage)
	{
		Stage stage = GameRun.Stages.FirstOrDefault((Stage stage2) => stage2.Level == 3);
		if (stage == null)
		{
			Debug.LogWarning("布都算命无法找到第三幕");
			stage = GameRun.CurrentStage;
		}
		string id = stage.Boss.Id;
		string stringValue = LBoL.Core.Library.CreateEnemyUnit(id).GetName().ToString(colored: true);
		storage.SetValue("$money", 30f);
		storage.SetValue("$bossId", id);
		storage.SetValue("$bossName", stringValue);
		if (stage.FirstAdventure != null)
		{
			Adventure adventure = LBoL.Core.Library.CreateAdventure(stage.FirstAdventure);
			string hostName = adventure.HostName;
			string title = adventure.Title;
			string hostId = (AdventureConfig.FromId(adventure.Id) ?? throw new InvalidOperationException("Lack of adventure config for " + adventure.Id)).HostId;
			storage.SetValue("$firstFlag", boolValue: true);
			storage.SetValue("$hostId", hostId);
			storage.SetValue("$hostName", hostName);
			storage.SetValue("$firstName", title);
		}
		FinalStage finalStage = null;
		foreach (Stage stage2 in GameRun.Stages)
		{
			if (stage2 is FinalStage finalStage2)
			{
				finalStage = finalStage2;
				break;
			}
		}
		if (finalStage != null)
		{
			RandomGen rand = new RandomGen(GameRun.FinalBossSeed);
			Exhibit exhibit = LBoL.Core.Library.CreateExhibit(_pool.Sample(rand));
			storage.SetValue("$seijaFlag", boolValue: true);
			storage.SetValue("$seijaItem", exhibit.Id);
			storage.SetValue("$seijaItemName", exhibit.Name);
		}
	}
}
