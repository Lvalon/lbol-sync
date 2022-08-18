using System.Collections;
using UnityEngine;

namespace LBoL.Presentation.UI;

public abstract class UiDialog<TPayload> : UiDialogBase
{
	public void Show(TPayload payload)
	{
		UiManager.ShowDialogCheck(this);
		KillTransitionOut();
		OnShowing(payload);
		gameObject.SetActive(value: true);
		if (IsVisible)
		{
			OnTransitionInFinished();
			return;
		}
		IsVisible = true;
		DoTransitionIn();
	}

	public IEnumerator ShowAsync(TPayload payload)
	{
		Show(payload);
		yield return new WaitUntil(() => IsVisible = false);
	}

	protected virtual void OnShowing(TPayload payload)
	{
	}

	public void Hide()
	{
		Hide(transition: true);
	}

	public void Hide(bool transition)
	{
		UiManager.HideDialogCheck(this);
		KillTransitionIn();
		IsVisible = false;
		OnHiding();
		if (transition)
		{
			DoTransitionOut();
		}
		else
		{
			OnTransitionOutFinished();
		}
	}
}
