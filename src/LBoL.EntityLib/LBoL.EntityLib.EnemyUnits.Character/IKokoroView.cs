using System.Collections;
using LBoL.Core.Units;

namespace LBoL.EntityLib.EnemyUnits.Character;

public interface IKokoroView : IEnemyUnitView, IUnitView
{
	IEnumerator SwitchToFace(SkirtColor skirtColor);
}
