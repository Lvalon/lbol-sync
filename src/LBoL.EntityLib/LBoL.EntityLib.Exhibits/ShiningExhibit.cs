using LBoL.Core;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.EntityLib.Exhibits;

public abstract class ShiningExhibit : Exhibit
{
	protected override void OnGain(PlayerUnit player)
	{
		player.GameRun.GainBaseMana(BaseMana);
	}

	protected override void OnLose(PlayerUnit player)
	{
		if (!player.GameRun.TryLoseBaseMana(BaseMana))
		{
			Debug.LogError($"Failed to lose base mana {BaseMana}");
		}
	}
}
