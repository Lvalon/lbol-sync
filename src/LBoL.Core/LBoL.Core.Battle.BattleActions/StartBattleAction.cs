using System.Collections.Generic;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public sealed class StartBattleAction : SimpleAction
{
	private readonly GameEventArgs _args;

	internal StartBattleAction()
	{
		_args = new GameEventArgs
		{
			CanCancel = false
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreateEventPhase("BattleStarting", _args, Battle.BattleStarting);
		yield return CreatePhase("Main", Battle.StartBattle, hasViewer: true);
		yield return CreatePhase("Puzzle", () =>
		{
			if (Battle.GameRun.Puzzles.HasFlag(PuzzleFlag.NightMana))
			{
				Card card = Battle.GameRun.CurrentStage.Level switch
				{
					2 => (Card)Library.CreateCard<NightMana2>(), 
					3 => Library.CreateCard<NightMana3>(), 
					4 => Library.CreateCard<NightMana4>(), 
					_ => Library.CreateCard<NightMana1>(), 
				};
				React(new AddCardsToHandAction(card));
			}
		});
		yield return CreateEventPhase("BattleStarted", _args, Battle.BattleStarted);
	}
}
