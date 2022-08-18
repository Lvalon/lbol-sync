using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class CardPackWidget : MonoBehaviour
{
	[SerializeField]
	private Image lockMask;

	[SerializeField]
	private ParticleSystem unlockParticle;

	[SerializeField]
	private Button button;

	private bool _isLock = true;

	public bool IsLock => _isLock;

	public Button Button => button;

	public void Unlock(bool instant = true)
	{
		_isLock = false;
		if (instant)
		{
			lockMask.gameObject.SetActive(value: false);
			return;
		}
		lockMask.DOFade(0f, 0.6f).From(1f).OnComplete(() =>
		{
			lockMask.gameObject.SetActive(value: false);
		});
	}
}
