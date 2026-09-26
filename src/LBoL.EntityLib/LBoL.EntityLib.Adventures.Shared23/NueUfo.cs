using System;
using LBoL.Core;
using LBoL.Core.Adventures;
using UnityEngine;
using Yarn;

namespace LBoL.EntityLib.Adventures.Shared23;

[AdventureInfo(WeighterType = typeof(NueUfoWeighter))]
public sealed class NueUfo : Adventure
{
	private class NueUfoWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			if (gameRun.Player.Power < 40 || gameRun.Player.MaxHp < 10)
			{
				return 0f;
			}
			return 1f;
		}
	}

	private const float LoseRatioMin = 0.15f;

	private const float LoseRatioMax = 0.2f;

	protected override void InitVariables(IVariableStorage storage)
	{
		float num = GameRun.AdventureRng.NextFloat(0.15f, 0.2f);
		int num2 = Mathf.FloorToInt((float)GameRun.Player.MaxHp * num);
		storage.SetValue("$loseMax", num2);
	}
}
