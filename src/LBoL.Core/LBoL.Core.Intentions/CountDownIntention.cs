using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.Core.Intentions;

[UsedImplicitly]
public sealed class CountDownIntention : Intention
{
	public override IntentionType Type => IntentionType.CountDown;

	public int Counter { get; internal set; }
}
