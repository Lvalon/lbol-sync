using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class GameLogoWidget : MonoBehaviour
{
	[SerializeField]
	private Transform effectBack;

	[SerializeField]
	private Transform effectFront;

	[SerializeField]
	private Vector2 center;

	[SerializeField]
	private Vector2 size;

	[SerializeField]
	private float tilt;

	[SerializeField]
	private float speed;

	[SerializeField]
	private LogoOrbWidget orbTemplate;

	[SerializeField]
	private List<Sprite> orbSprites;

	[SerializeField]
	private List<Sprite> orbBorderSprites;

	[SerializeField]
	private List<GameObject> orbParticles;

	private float _phase;

	private readonly bool[] _front = new bool[5];

	private readonly List<Transform> orbImageTransList = new List<Transform>();

	private readonly List<Transform> borderTransList = new List<Transform>();

	private bool Updating { get; set; }

	private void Start()
	{
		for (int i = 0; i < 5; i++)
		{
			_front[i] = IsFront(i * 72);
			LogoOrbWidget logoOrbWidget = UnityEngine.Object.Instantiate(orbTemplate, _front[i] ? effectFront : effectBack);
			logoOrbWidget.name = "Orb" + i;
			logoOrbWidget.gameObject.SetActive(value: true);
			Transform transform = logoOrbWidget.transform;
			transform.localPosition = GetPosition(i * 72);
			orbImageTransList.Add(transform);
			logoOrbWidget.orbImage.sprite = orbSprites[4 - i];
			logoOrbWidget.borderImage.sprite = orbBorderSprites[4 - i];
			Transform item = logoOrbWidget.borderImage.transform;
			borderTransList.Add(item);
			UnityEngine.Object.Instantiate(orbParticles[4 - i], logoOrbWidget.trailParent);
		}
	}

	private void OnEnable()
	{
		Updating = true;
		foreach (Transform borderTrans in borderTransList)
		{
			borderTrans.DOLocalRotate(new Vector3(0f, 0f, 360f), 2f, RotateMode.FastBeyond360).SetLoops(-1).SetEase(Ease.Linear)
				.SetUpdate(isIndependentUpdate: true);
		}
	}

	private void OnDisable()
	{
		Updating = false;
		foreach (Transform borderTrans in borderTransList)
		{
			borderTrans.DOKill();
		}
	}

	private void Update()
	{
		if (!Updating)
		{
			return;
		}
		_phase += speed * Time.unscaledDeltaTime;
		for (int i = 0; i < 5; i++)
		{
			orbImageTransList[i].localPosition = GetPosition(_phase + (float)(i * 72));
			bool flag = IsFront(_phase + (float)(i * 72));
			if (flag != _front[i])
			{
				_front[i] = flag;
				orbImageTransList[i].SetParent(flag ? effectFront : effectBack);
			}
		}
	}

	private Vector2 GetPosition(float phase)
	{
		float f = phase * (MathF.PI / 180f);
		Vector2 vector = new Vector2(Mathf.Cos(f) * size.x, Mathf.Sin(f) * size.y);
		vector = Quaternion.Euler(0f, 0f, tilt) * vector;
		return vector + center;
	}

	private static bool IsFront(float phase)
	{
		return phase - (float)(Mathf.FloorToInt(phase / 360f) * 360) > 180f;
	}
}
