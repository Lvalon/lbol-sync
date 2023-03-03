using System;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using Yarn;

namespace LBoL.EntityLib.Adventures.Shared23;

[AdventureInfo(WeighterType = typeof(NazrinDetectWeighter))]
public sealed class NazrinDetect : Adventure
{
	private class NazrinDetectWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return (gameRun.Money >= 50) ? 1 : 0;
		}
	}

	protected override void InitVariables(IVariableStorage storage)
	{
		storage.SetValue("$hpReward", GameRun.Player.MaxHp);
	}

	[RuntimeCommand("cardReward", "")]
	[UsedImplicitly]
	public void RewardCard()
	{
		Card randomCurseCard = GameRun.GetRandomCurseCard(GameRun.AdventureRng);
		Storage.SetValue("$cardReward", randomCurseCard.ToString());
	}

	[RuntimeCommand("exhibitReward", "")]
	[UsedImplicitly]
	private void RewardExhibit()
	{
		Exhibit eliteEnemyExhibit = Stage.GetEliteEnemyExhibit();
		Storage.SetValue("$exhibitReward", eliteEnemyExhibit.Id);
		Storage.SetValue("$isSentinel", eliteEnemyExhibit.Config.IsSentinel);
	}
}
