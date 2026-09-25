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
			if (gameRun.Player.Power < 50 || gameRun.Player.MaxHp < 10)
			{
				return 0f;
			}
			return 1f;
		}
	}

	private const float LoseRatio = 0.25f;

	protected override void InitVariables(IVariableStorage storage)
	{
		int num = Mathf.FloorToInt((float)GameRun.Player.MaxHp * 0.25f);
		storage.SetValue("$loseMax", num);
	}
}
