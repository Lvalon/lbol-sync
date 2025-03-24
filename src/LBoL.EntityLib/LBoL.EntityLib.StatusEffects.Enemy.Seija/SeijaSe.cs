using System;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy.Seija;

[UsedImplicitly]
public class SeijaSe : StatusEffect
{
	protected virtual Type ExhibitType => null;

	protected override void OnAdded(Unit unit)
	{
		if (ExhibitType != null)
		{
			Exhibit exhibit = Library.CreateExhibit(ExhibitType);
			GameRun.RevealExhibit(exhibit);
		}
	}
}
