using System.Collections.Generic;
using System.Linq;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public sealed class CreateDollAction : EventBattleAction<DollEventArgs>
{
	public CreateDollAction(Doll doll)
	{
		Args = new DollEventArgs
		{
			Doll = doll
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreateEventPhase("DollAdding", Args, Battle.DollAdding);
		PlayerUnit player = Battle.Player;
		if (player.DollSlotCount == 0)
		{
			Battle.NotifyMessage(BattleMessage.DollSlotEmpty);
			Args.ForceCancelBecause(CancelCause.DollSlotEmpty);
			yield break;
		}
		int retryCount = 0;
		while (player.Dolls.Count >= player.DollSlotCount)
		{
			yield return CreatePhase("TriggerFirst", () =>
			{
				Battle.React(new TriggerDollActiveAction(player.Dolls.First()), null, ActionCause.None);
			});
			int num = retryCount + 1;
			retryCount = num;
			if (retryCount > 4)
			{
				Args.ForceCancelBecause(CancelCause.DollSlotFull);
				yield break;
			}
		}
		yield return CreatePhase("Main", () =>
		{
			if (!Args.IsCanceled)
			{
				player.AddDoll(Args.Doll);
			}
		}, hasViewer: true);
		yield return CreateEventPhase("DollAdded", Args, Battle.DollAdded);
	}
}
