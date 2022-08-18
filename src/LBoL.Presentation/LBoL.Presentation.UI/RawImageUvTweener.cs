using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI;

[RequireComponent(typeof(RawImage))]
public sealed class RawImageUvTweener : MonoBehaviour
{
	[SerializeField]
	private Vector2 speed;

	[SerializeField]
	private bool timeScaleIndependent;

	private RawImage _rawImage;

	private void Awake()
	{
		_rawImage = GetComponent<RawImage>();
	}

	private void Update()
	{
		Rect uvRect = _rawImage.uvRect;
		uvRect.position += (timeScaleIndependent ? Time.unscaledDeltaTime : Time.deltaTime) * speed;
		_rawImage.uvRect = uvRect;
	}
}
