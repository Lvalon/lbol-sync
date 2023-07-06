using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.Core.Intentions;

[UsedImplicitly]
public sealed class DoNothingIntention : Intention
{
	public override IntentionType Type => IntentionType.DoNothing;
}
