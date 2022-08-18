using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class CardFlyBrief : MonoBehaviour
{
	public GameObject card;

	private bool Updating { get; set; }

	private Vector2 LastPosition { get; set; }

	private void Start()
	{
		LastPosition = transform.position;
		Updating = true;
	}

	private void Update()
	{
		if (Updating)
		{
			Vector2 to = (Vector2)transform.position - LastPosition;
			float z = Vector2.SignedAngle(Vector2.up, to);
			card.transform.localRotation = Quaternion.Euler(0f, 0f, z);
		}
	}

	public void CloseCard()
	{
		Updating = false;
		card.SetActive(value: false);
	}
}
