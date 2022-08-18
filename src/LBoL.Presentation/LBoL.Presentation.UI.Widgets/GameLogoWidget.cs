using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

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
	private List<Sprite> orbSprites;

	[SerializeField]
	private List<Sprite> orbBorderSprites;

	[SerializeField]
	private List<GameObject> orbParticles;

	private readonly List<Transform> _orbTransList = new List<Transform>();

	private float _phase;

	private readonly bool[] _front = new bool[5];

	private readonly List<GameObject> borderList = new List<GameObject>(5);

	private void Start()
	{
		for (int i = 0; i < 5; i++)
		{
			_front[i] = IsFront(i * 72);
			GameObject gameObject = UnityEngine.Object.Instantiate(orbParticles[i], _front[i] ? effectFront : effectBack);
			GameObject gameObject2 = new GameObject("LogoOrb" + i);
			gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
			gameObject2.AddComponent<Image>().sprite = orbSprites[i];
			gameObject2.GetComponent<Image>().SetNativeSize();
			GameObject gameObject3 = new GameObject("LogoOrbBorder" + i);
			gameObject3.transform.SetParent(gameObject.transform, worldPositionStays: false);
			gameObject3.AddComponent<Image>().sprite = orbBorderSprites[i];
			gameObject3.GetComponent<Image>().SetNativeSize();
			gameObject3.transform.DOLocalRotate(new Vector3(0f, 0f, 360f), 2f, RotateMode.FastBeyond360).SetLoops(-1).SetEase(Ease.Linear)
				.SetUpdate(isIndependentUpdate: true);
			borderList.Add(gameObject3);
			Transform transform = gameObject.transform;
			_orbTransList.Add(transform);
			transform.localPosition = GetPosition(i * 72);
		}
	}

	private void OnEnable()
	{
		foreach (GameObject border in borderList)
		{
			border.transform.DOLocalRotate(new Vector3(0f, 0f, 360f), 2f, RotateMode.FastBeyond360).SetLoops(-1).SetEase(Ease.Linear)
				.SetUpdate(isIndependentUpdate: true);
		}
	}

	private void OnDisable()
	{
		foreach (GameObject border in borderList)
		{
			border.transform.DOKill();
		}
	}

	private void Update()
	{
		_phase += speed * Time.unscaledDeltaTime;
		for (int i = 0; i < 5; i++)
		{
			_orbTransList[i].localPosition = GetPosition(_phase + (float)(i * 72));
			bool flag = IsFront(_phase + (float)(i * 72));
			if (flag != _front[i])
			{
				_front[i] = flag;
				_orbTransList[i].SetParent(flag ? effectFront : effectBack);
			}
		}
	}

	private Vector2 GetPosition(float phase)
	{
		float f = phase * ((float)Math.PI / 180f);
		Vector2 vector = new Vector2(Mathf.Cos(f) * size.x, Mathf.Sin(f) * size.y);
		vector = Quaternion.Euler(0f, 0f, tilt) * vector;
		return vector + center;
	}

	private bool IsFront(float phase)
	{
		return phase - (float)(Mathf.FloorToInt(phase / 360f) * 360) > 180f;
	}
}
