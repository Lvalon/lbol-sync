namespace LBoL.Core.Battle.BattleActions;

public sealed class LoseMoneyAction : SimpleAction
{
	public int Money { get; }

	public LoseMoneyAction(int money)
	{
		Money = money;
	}

	protected override void ResolvePhase()
	{
		Battle.GameRun.LoseMoney(Money);
	}
}
