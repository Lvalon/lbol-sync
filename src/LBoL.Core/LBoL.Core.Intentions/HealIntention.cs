using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.Core.Intentions;

[UsedImplicitly]
public sealed class HealIntention : Intention
{
	public override IntentionType Type => IntentionType.Heal;
}
