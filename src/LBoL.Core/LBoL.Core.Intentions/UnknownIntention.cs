using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.Core.Intentions;

[UsedImplicitly]
public sealed class UnknownIntention : Intention
{
	public override IntentionType Type => IntentionType.Unknown;
}
