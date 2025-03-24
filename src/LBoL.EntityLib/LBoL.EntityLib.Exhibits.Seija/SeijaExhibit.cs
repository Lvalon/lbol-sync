using System;
using LBoL.Core;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Exhibits.Seija;

public class SeijaExhibit : Exhibit
{
	protected StatusEffect _effect;

	protected virtual Type SeType => null;

	protected StatusEffect Effect
	{
		get
		{
			if (_effect != null)
			{
				return _effect;
			}
			if (SeType != null)
			{
				GenerateEffect();
				return _effect;
			}
			return null;
		}
	}

	public override string Description => Effect?.Description;

	protected virtual void GenerateEffect()
	{
		_effect = Library.CreateStatusEffect(SeType);
	}
}
