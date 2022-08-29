using System;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Randoms;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage2;

public sealed class NazrinDetect : Adventure
{
	protected override void InitVariables(IVariableStorage storage)
	{
		storage.SetValue("$hpReward", GameRun.Player.MaxHp);
	}

	[RuntimeCommand("cardReward", "")]
	[UsedImplicitly]
	public void RewardCard()
	{
		string stringValue = new UniqueRandomPool<string>(fallback: true)
		{
			"XiaosanJingxia",
			"MarisaForget",
			"Yuebiao",
			"BuyPeace",
			"SweetPoison",
			"BefuddledLife",
			"Pressure",
			"Misfortune",
			"Drunk",
			"YuyukoMisfortune"
		}.Sample(GameRun.AdventureRng) ?? throw new ArgumentNullException();
		Storage.SetValue("$cardReward", stringValue);
	}

	[RuntimeCommand("exhibitReward", "")]
	[UsedImplicitly]
	private void RewardExhibit()
	{
		Exhibit eliteEnemyExhibit = Stage.GetEliteEnemyExhibit();
		Storage.SetValue("$isSentinel", eliteEnemyExhibit.Config.IsSentinel);
		Storage.SetValue("$exhibitReward", eliteEnemyExhibit.Config.Id);
	}
}
