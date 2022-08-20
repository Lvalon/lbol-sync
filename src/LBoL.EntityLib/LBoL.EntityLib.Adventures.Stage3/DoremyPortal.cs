using System;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Adventures;

namespace LBoL.EntityLib.Adventures.Stage3;

[AdventureInfo(WeighterType = typeof(DoremyPortalWeighter))]
public sealed class DoremyPortal : Adventure
{
	private class DoremyPortalWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return (gameRun.CurrentStage.AdventureHistory.Count < 3) ? 1 : 0;
		}
	}

	private class Overrider : IMapModeOverrider
	{
		private readonly GameRunController _gameRun;

		public GameRunMapMode? MapMode => GameRunMapMode.TeleportBoss;

		public Overrider(GameRunController gameRun)
		{
			_gameRun = gameRun;
		}

		public void OnEnteredWithMode()
		{
			_gameRun.RemoveMapModeOverrider(this);
		}
	}

	[UsedImplicitly]
	[RuntimeCommand("teleportBoss", "")]
	public void TeleportBoss()
	{
		GameRun.AddMapModeOverrider(new Overrider(GameRun));
	}
}
