using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.EntityLib.Exhibits.Adventure;
using Yarn;

namespace LBoL.EntityLib.Adventures.FirstPlace;

public sealed class DoremyPortal : Adventure
{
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

	protected override void InitVariables(IVariableStorage storage)
	{
		Exhibit eliteEnemyExhibit = Stage.GetEliteEnemyExhibit();
		storage.SetValue("$randomExhibit", eliteEnemyExhibit.Id);
		storage.SetValue("$isSentinel", eliteEnemyExhibit.Config.IsSentinel);
		storage.SetValue("$hasGanzhiyi", GameRun.Player.HasExhibit<JingjieGanzhiyi>());
	}

	[RuntimeCommand("teleportBoss", "")]
	[UsedImplicitly]
	public void TeleportBoss()
	{
		GameRun.AddMapModeOverrider(new Overrider(GameRun));
	}
}
