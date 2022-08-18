using LBoL.Base;

namespace LBoL.Core.Battle.BattleActions;

public class LoseManaAction : SimpleEventBattleAction<ManaEventArgs>
{
	public LoseManaAction(ManaGroup value)
	{
		Args = new ManaEventArgs
		{
			Value = value
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.ManaLosing);
	}

	protected override void MainPhase()
	{
		ManaGroup manaGroup = Battle.LoseMana(Args.Value);
		if (manaGroup != Args.Value)
		{
			Args.Value = manaGroup;
			Args.IsModified = true;
		}
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.ManaLost);
	}
}
