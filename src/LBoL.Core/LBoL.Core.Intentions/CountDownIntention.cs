using JetBrains.Annotations;
using LBoL.Core.Helpers;
using LBoL.Core.Units;

namespace LBoL.Core.Intentions;

[UsedImplicitly]
public sealed class CountDownIntention : Intention
{
	public override IntentionType Type => IntentionType.CountDown;

	public override string Description => BaseDescription.RuntimeFormat((string key) => (!(key == "Counter")) ? "<null>" : UiUtils.WrapNormalValue(Counter));

	public int Counter { get; internal set; }
}
