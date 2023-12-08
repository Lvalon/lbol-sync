using System.Collections;
using System.Collections.Generic;
using LBoL.Core.GapOptions;
using LBoL.Core.SaveData;
using UnityEngine;

namespace LBoL.Core.Stations;

public sealed class GapStation : Station
{
	public override StationType Type => StationType.Gap;

	public List<GapOption> GapOptions { get; } = new List<GapOption>();

	protected internal override void OnEnter()
	{
		Status = StationStatus.Rest;
		DrinkTea drinkTea = Library.CreateGapOption<DrinkTea>();
		drinkTea.Rate = GameRun.DrinkTeaHealRate;
		drinkTea.Value = GameRun.DrinkTeaHealValue;
		drinkTea.AdditionalHeal = GameRun.DrinkTeaAdditionalHeal;
		drinkTea.AdditionalPower = GameRun.DrinkTeaAdditionalEnergy;
		drinkTea.AdditionalCardReward = GameRun.DrinkTeaCardRewardFlag;
		GapOptions.Add(drinkTea);
		UpgradeCard upgradeCard = Library.CreateGapOption<UpgradeCard>();
		if (GameRun.Puzzles.HasFlag(PuzzleFlag.PayForUpgrade))
		{
			upgradeCard.Price = 25;
		}
		GapOptions.Add(upgradeCard);
		GameRun.GapOptionsGenerating.Execute(new StationEventArgs
		{
			Station = this,
			CanCancel = false
		});
	}

	public void DrinkTea(DrinkTea drinkTea)
	{
		GameRun.Heal(drinkTea.Value + drinkTea.AdditionalHeal);
		if (drinkTea.AdditionalPower > 0)
		{
			GameRun.GainPower(drinkTea.AdditionalPower);
		}
		if (drinkTea.AdditionalCardReward > 0)
		{
			List<StationReward> rewards = Rewards;
			if (rewards != null && rewards.Count > 0)
			{
				Debug.LogError("DrinkTea invoked while already has rewards");
			}
			AddReward(Stage.GetDrinkTeaCardReward(drinkTea));
		}
	}

	public IEnumerator FindExhibitRunner()
	{
		int num = GapOptions.FindIndex((GapOption o) => o is FindExhibit);
		if (num >= 0)
		{
			yield return GameRun.GainExhibitRunner(GameRun.CurrentStage.GetEliteEnemyExhibit(), triggerVisual: true, new VisualSourceData
			{
				SourceType = VisualSourceType.Gap,
				Index = num
			});
		}
		else
		{
			Debug.LogError("[GapStation] Cannot FindExhibit without a FindExhibit gap option");
		}
	}

	internal override StationRecord GenerateRecord()
	{
		return new StationRecord
		{
			Type = Type
		};
	}
}
