using JetBrains.Annotations;
using LBoL.Core.Attributes;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

public abstract class UnlockableCard : Card
{
	private bool _unlock;

	public bool Unlock
	{
		get
		{
			return _unlock;
		}
		set
		{
			_unlock = value;
			IsForbidden = !value;
			NotifyChanged();
		}
	}

	public override bool CanUse => _unlock;

	[UsedImplicitly]
	[LocalizeProperty(IsDecorated = true)]
	protected string ExtraDescription1 { get; set; }

	protected override string GetBaseDescription()
	{
		if (!_unlock)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription1 ?? base.GetBaseDescription();
	}
}
