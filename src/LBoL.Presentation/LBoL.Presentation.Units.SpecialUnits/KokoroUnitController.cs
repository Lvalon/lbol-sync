using System.Collections.Generic;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.EntityLib.EnemyUnits.Character;
using LBoL.Presentation.Effect;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace LBoL.Presentation.Units.SpecialUnits;

public class KokoroUnitController : MonoBehaviour
{
	[SerializeField]
	private AssociationList<SkeletonAnimation, Transform> musks;

	[SerializeField]
	private SkeletonAnimation topMusk;

	[SerializeField]
	private Transform topEffectPoint;

	private readonly List<MuskData> _muskData = new List<MuskData>();

	private MuskData _topMuskData;

	public List<Spine.AnimationState> AllMuskStates = new List<Spine.AnimationState>();

	public Spine.AnimationState TopMuskState => topMusk.state;

	private void ClearEffect()
	{
		foreach (MuskData muskDatum in _muskData)
		{
			if (muskDatum.EffectWidget != null)
			{
				muskDatum.EffectWidget.DieOut();
				muskDatum.EffectWidget = null;
			}
		}
		if (_topMuskData.EffectWidget != null)
		{
			_topMuskData.EffectWidget.DieOut();
			_topMuskData.EffectWidget = null;
		}
	}

	public void SwitchToColor(SkirtColor skirtColor)
	{
		ClearEffect();
		foreach (MuskData muskDatum in _muskData)
		{
			muskDatum.EffectWidget = EffectManager.CreateEffect("Qin" + skirtColor, muskDatum.EffectPoint, local: true);
			muskDatum.EffectWidget.SetSortingOrder(muskDatum.Front ? 1 : (-1));
		}
		_topMuskData.EffectWidget = EffectManager.CreateEffect("Qin" + skirtColor, topEffectPoint, local: true);
		_topMuskData.EffectWidget.SetSortingOrder(1);
	}

	private void Start()
	{
		foreach (SkeletonAnimation key2 in musks.Keys)
		{
			key2.state.Event += OnEvent;
		}
		foreach (var item3 in musks.WithIndices())
		{
			KeyValuePair<SkeletonAnimation, Transform> item = item3.elem;
			item.Deconstruct(out var key, out var value);
			int item2 = item3.index;
			SkeletonAnimation skeleton = key;
			Transform point = value;
			_muskData.Add(new MuskData(skeleton, point, item2));
		}
		foreach (MuskData muskDatum in _muskData)
		{
			muskDatum.Skeleton.GetComponent<Renderer>().sortingOrder = (muskDatum.Front ? 2 : (-2));
		}
		_topMuskData = new MuskData(topMusk, topEffectPoint, 0);
		_topMuskData.Skeleton.GetComponent<Renderer>().sortingOrder = 2;
		foreach (MuskData muskDatum2 in _muskData)
		{
			AllMuskStates.Add(muskDatum2.Skeleton.state);
		}
	}

	private void OnEvent(TrackEntry trackEntry, Spine.Event e)
	{
		string text = e.Data.Name;
		if (!(text == "Front"))
		{
			if (!(text == "Back"))
			{
				return;
			}
			{
				foreach (MuskData muskDatum in _muskData)
				{
					if (muskDatum.Skeleton.state.GetCurrent(0) == trackEntry)
					{
						muskDatum.Skeleton.GetComponent<Renderer>().sortingOrder = -2;
						if (muskDatum.EffectWidget != null)
						{
							muskDatum.EffectWidget.SetSortingOrder(-1);
						}
						break;
					}
				}
				return;
			}
		}
		foreach (MuskData muskDatum2 in _muskData)
		{
			if (muskDatum2.Skeleton.state.GetCurrent(0) == trackEntry)
			{
				muskDatum2.Skeleton.GetComponent<Renderer>().sortingOrder = 2;
				if (muskDatum2.EffectWidget != null)
				{
					muskDatum2.EffectWidget.SetSortingOrder(1);
				}
				break;
			}
		}
	}
}
