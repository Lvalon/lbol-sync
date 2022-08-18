using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace LBoL.Presentation.UI.Transitions;

[RequireComponent(typeof(Animator))]
public class AnimationTransition : UiTransition, IAnimationClipSource
{
	[SerializeField]
	private AnimationClip clip;

	private PlayableGraph _graph;

	public override void Animate(Transform target, bool isOut, Action onComplete)
	{
		if (isOut)
		{
			throw new InvalidOperationException("Cannot play animation backwards");
		}
		StopAllCoroutines();
		if ((bool)clip)
		{
			if (_graph.IsValid())
			{
				_graph.Destroy();
			}
			AnimationClipPlayable playable = AnimationPlayableUtilities.PlayClip(GetComponent<Animator>(), clip, out _graph);
			playable.SetApplyFootIK(value: false);
			playable.SetApplyPlayableIK(value: false);
			StartCoroutine(WaitForPlayable(playable, clip.length, onComplete));
		}
		else
		{
			onComplete();
		}
	}

	private IEnumerator WaitForPlayable(AnimationClipPlayable playable, float length, Action onComplete)
	{
		while (playable.GetTime() < (double)length)
		{
			yield return null;
		}
		onComplete();
		_graph.Destroy();
	}

	public override void Kill(Transform target)
	{
		StopAllCoroutines();
		if (_graph.IsValid())
		{
			_graph.Stop();
			_graph.Destroy();
		}
	}

	public void GetAnimationClips(List<AnimationClip> results)
	{
		results.Add(clip);
	}

	private void OnDestroy()
	{
		StopAllCoroutines();
		if (_graph.IsValid())
		{
			_graph.Destroy();
		}
	}
}
