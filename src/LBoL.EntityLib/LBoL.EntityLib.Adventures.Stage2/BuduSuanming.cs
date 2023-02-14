using System;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Adventures;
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

	protected override void InitVariables(IVariableStorage storage)
	{
		Stage stage = GameRun.Stages.TryGetValue(2);
		if (stage == null)
		{
			stage = GameRun.CurrentStage;
		}
		string id = stage.Boss.Id;
		string stringValue = LBoL.Core.Library.CreateEnemyUnit(id).GetName().ToString(colored: true);
		string text = "DoremyPortal";
		if (stage.DebutAdventureType != null)
		{
			text = "DebutAdventureType";
		}
		string hostId = (AdventureConfig.FromId(text) ?? throw new InvalidOperationException("lack of Adventure config of " + text)).HostId;
		Adventure adventure = LBoL.Core.Library.CreateAdventure(text);
		string hostName = adventure.HostName;
		string title = adventure.Title;
		storage.SetValue("$money", 30f);
		storage.SetValue("$bossId", id);
		storage.SetValue("$bossName", stringValue);
		storage.SetValue("$hostId", hostId);
		storage.SetValue("$hostName", hostName);
		storage.SetValue("$debutName", title);
	}
}
