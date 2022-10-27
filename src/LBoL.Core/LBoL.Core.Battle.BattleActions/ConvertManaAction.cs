using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Base.Extensions;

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

	public static ConvertManaAction PhilosophyRandomMana(ManaGroup mana, int count, RandomGen rng)
	{
		List<ManaColor> list = mana.EnumerateComponents().ToList();
		list.RemoveAll((ManaColor m) => m == ManaColor.Philosophy);
		ManaColor[] array = list.SampleManyOrAll(count, rng);
		if (array.Length != 0)
		{
			return new ConvertManaAction(ManaGroup.FromComponents(array), ManaGroup.Philosophies(array.Length), allowPartial: true);
		}
		return null;
	}
}
