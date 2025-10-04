using DG.Tweening;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.ExtraWidgets;

public class DamagePopup : MonoBehaviour
{
	public TextMeshProUGUI tmp;

	public Rigidbody2D rb;

	public void Show()
	{
		gameObject.SetActive(value: true);
		rb.linearVelocity = new Vector2(Random.Range(-1f, 1f), Random.Range(4f, 6f));
		rb.gravityScale = 2f;
		transform.DOScale(new Vector3(0.3f, 0.3f, 1f), 1f).From(Vector3.one).SetEase(Ease.InSine);
		Object.Destroy(gameObject, 3f);
	}
}
