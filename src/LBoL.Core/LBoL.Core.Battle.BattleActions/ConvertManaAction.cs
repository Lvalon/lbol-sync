using LBoL.Base;

namespace LBoL.Core.Battle.BattleActions;

public class ConvertManaAction : SimpleEventBattleAction<ManaConvertingEventArgs>
{
	public ConvertManaAction(ManaGroup input, ManaGroup output, bool allowPartial)
	{
		Args = new ManaConvertingEventArgs
		{
			Input = input,
			Output = output,
			AllowPartial = allowPartial
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.ManaConverting);
	}

	protected override void MainPhase()
	{
		if (!Battle.ConvertMana(Args.Input, Args.Output, Args.AllowPartial, out var resultInput, out var resultOutput))
		{
			Args.ForceCancelBecause(CancelCause.Failure);
			return;
		}
		if (Args.Input != resultInput)
		{
			Args.Input = resultInput;
			Args.IsModified = true;
		}
		if (Args.Output != resultOutput)
		{
			Args.Output = resultOutput;
			Args.IsModified = true;
		}
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.ManaConverted);
	}

	public static ConvertManaAction Purify(ManaGroup mana, int count)
	{
		ManaGroup empty = ManaGroup.Empty;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			ManaColor maxTrivialColor = mana.MaxTrivialColor;
			if (mana[maxTrivialColor] <= 0)
			{
				break;
			}
			num++;
			ManaColor color = maxTrivialColor;
			int value = empty[color] + 1;
			empty[color] = value;
			color = maxTrivialColor;
			value = mana[color] - 1;
			mana[color] = value;
		}
		if (num <= 0)
		{
			return null;
		}
		return new ConvertManaAction(empty, ManaGroup.Colorlesses(num), allowPartial: true);
	}
}
