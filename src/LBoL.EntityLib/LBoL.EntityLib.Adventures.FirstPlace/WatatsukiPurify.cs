using System;
using LBoL.Core;
using LBoL.Core.Adventures;
using Yarn;

namespace LBoL.EntityLib.Adventures.FirstPlace;

[AdventureInfo(WeighterType = typeof(WatatsukiPurifyForgeWeighter))]
public sealed class WatatsukiPurify : Adventure
{
	private class WatatsukiPurifyForgeWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			if (gameRun.Player.MaxHp < 10)
			{
				return 0f;
			}
			return 1f;
		}
	}

	protected override void InitVariables(IVariableStorage storage)
	{
		storage.SetValue("$eatPeach", 16f);
		int num = GameRun.Player.MaxHp / 10;
		storage.SetValue("$loseMax", num);
	}
}
