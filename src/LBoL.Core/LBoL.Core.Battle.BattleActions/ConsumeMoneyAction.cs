namespace LBoL.Core.Battle.BattleActions;

public sealed class ConsumeMoneyAction : SimpleAction
{
	public int Money { get; }

	public ConsumeMoneyAction(int money)
	{
		Money = money;
	}

	protected override void ResolvePhase()
	{
		Battle.GameRun.ConsumeMoney(Money);
	}

	public override string ExportDebugDetails()
	{
		return $"Money = {Money}";
	}
}
