using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace LBoL.Presentation.Animations;

[RequireComponent(typeof(Animator))]
public class SingleAnimationClipPlayer : MonoBehaviour, IAnimationClipSource
{
	[SerializeField]
	private AnimationClip clip;

	private bool _initialized;

	private Animator _animator;

	private PlayableGraph _graph;

	private AnimationClipPlayable _playable;

	private void Initialize()
	{
		if (!_initialized)
		{
			_animator = GetComponent<Animator>();
			if (!_animator)
			{
				_animator = gameObject.AddComponent<Animator>();
			}
			_graph = PlayableGraph.Create();
			AnimationPlayableOutput output = AnimationPlayableOutput.Create(_graph, "AnimationClip", _animator);
			_playable = AnimationClipPlayable.Create(_graph, clip);
			output.SetSourcePlayable(_playable);
			_initialized = true;
		}
	}

	private void Awake()
	{
		Initialize();
	}

	private void OnDestroy()
	{
		if (_graph.IsValid())
		{
			_graph.Destroy();
		}
	}

	public void Play()
	{
		Initialize();
		_graph.Play();
	}

	public void Rewind()
	{
		_playable.SetTime(0.0);
		_playable.SetTime(0.0);
	}

	public void Stop()
	{
		_playable.SetDone(value: false);
	}

	public void GetAnimationClips(List<AnimationClip> results)
	{
		results.Add(clip);
	}
}
