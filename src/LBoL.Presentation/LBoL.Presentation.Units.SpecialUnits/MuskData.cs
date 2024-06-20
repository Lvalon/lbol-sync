using LBoL.Presentation.Effect;
using Spine.Unity;
using UnityEngine;

namespace LBoL.Presentation.Units.SpecialUnits;

public class MuskData
{
	public int Index { get; set; }

	public SkeletonAnimation Skeleton { get; set; }

	public Transform EffectPoint { get; set; }

	public EffectWidget EffectWidget { get; set; }

	public bool Front { get; set; }

	public MuskData(SkeletonAnimation skeleton, Transform point, int index)
	{
		Index = index;
		Skeleton = skeleton;
		EffectPoint = point;
		Front = index < 2;
	}
}
