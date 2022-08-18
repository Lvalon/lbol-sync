using JetBrains.Annotations;
using LBoL.Core.Helpers;
using LBoL.Core.Units;

namespace LBoL.Core.Intentions;

[UsedImplicitly]
public sealed class ExplodeIntention : Intention
{
	public override IntentionType Type => IntentionType.Explode;

	public int Damage { get; internal set; }

	public string DamageText => CalculateDamage(Damage).ToString();

	public override string Description => BaseDescription.RuntimeFormat((string key) => (key == "Damage") ? UiUtils.WrapNormalValue(CalculateDamage(Damage)) : "<null>");
}
