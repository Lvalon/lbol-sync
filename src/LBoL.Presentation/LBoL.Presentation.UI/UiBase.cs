using Cysharp.Threading.Tasks;
using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using UnityEngine;

namespace LBoL.Presentation.UI;

public abstract class UiBase : MonoBehaviour
{
	[SerializeField]
	private UiTransition transitionIn;

	[SerializeField]
	private UiTransition transitionOut;

	[SerializeField]
	private bool dontReverseOut;

	[SerializeField]
	protected bool enableGamepadInputInTransitionIn;

	private bool _isTransitionIn;

	private bool _isTransitionOut;

	public bool IsVisible { get; protected set; }

	public virtual UniTask InitializeAsync()
	{
		return UniTask.CompletedTask;
	}

	public virtual UniTask CustomLocalizationAsync()
	{
		OnLocaleChanged();
		GamepadInputFormatter.RefreshIn(gameObject);
		return UniTask.CompletedTask;
	}

	public virtual void OnLocaleChanged()
	{
	}

	protected virtual void OnShown()
	{
	}

	protected virtual void OnHiding()
	{
	}

	protected virtual void OnHided()
	{
	}

	protected void DoTransitionIn()
	{
		if ((bool)transitionIn)
		{
			_isTransitionIn = true;
			transitionIn.Animate(transform, isOut: false, OnTransitionInFinished);
		}
		else
		{
			OnTransitionInFinished();
		}
	}

	protected void KillTransitionIn()
	{
		if (_isTransitionIn && (bool)transitionIn)
		{
			transitionIn.Kill(transform);
			_isTransitionIn = false;
		}
	}

	protected void DoTransitionOut()
	{
		if ((bool)transitionOut)
		{
			_isTransitionOut = true;
			transitionOut.Animate(transform, !dontReverseOut, OnTransitionOutFinished);
		}
		else
		{
			OnTransitionOutFinished();
		}
	}

	protected void KillTransitionOut()
	{
		if (_isTransitionOut && (bool)transitionOut)
		{
			transitionOut.Kill(transform);
			_isTransitionOut = false;
		}
	}

	protected virtual void OnTransitionInFinished()
	{
		_isTransitionIn = false;
		OnShown();
		Singleton<InputDeviceManager>.Instance.onInputDeviceChanged.AddListener(OnInputDeviceChanged);
		OnInputDeviceChanged(Singleton<InputDeviceManager>.Instance.CurrentInputDevice);
	}

	protected virtual void OnTransitionOutFinished()
	{
		_isTransitionOut = false;
		if ((bool)gameObject)
		{
			gameObject.SetActive(value: false);
		}
		OnHided();
		Singleton<InputDeviceManager>.Instance?.onInputDeviceChanged.RemoveListener(OnInputDeviceChanged);
	}

	public virtual void OnInputDeviceChanged(InputDeviceType inputDevice)
	{
	}
}
