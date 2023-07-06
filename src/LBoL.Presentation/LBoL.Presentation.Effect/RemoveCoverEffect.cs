using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.Effect;

public class RemoveCoverEffect : MonoBehaviour
{
	public Image cover;

	public Image edge;

	private Material _coverMaterial;

	public float growthTime = 0.5f;

	public float fadeTime = 0.5f;

	public float coverOffset = 1.01f;

	public float xRatio;

	public float yRatio;

	public Ease growthEase;

	public Ease fadeEase;

	private Vector2 coverOriginRect;

	private Vector2 edgeOriginRect;

	public ParticleSystem P1;

	public ParticleSystem P2;

	public ParticleSystem P3;

	public ParticleSystem P4;

	private static readonly int DissolveProgress = Shader.PropertyToID("_DissolveProgress");

	private static readonly int Alpha = Shader.PropertyToID("_Alpha");

	private static readonly int DissolveEdge = Shader.PropertyToID("_DissolveEdge");

	public readonly List<GameObject> CloseObjects = new List<GameObject>();

	public GameObject RootObject { get; set; }

	private void Awake()
	{
		coverOriginRect = cover.rectTransform.sizeDelta;
		edgeOriginRect = edge.rectTransform.sizeDelta;
	}

	public void Remove()
	{
		cover.rectTransform.sizeDelta = coverOriginRect;
		edge.rectTransform.sizeDelta = edgeOriginRect;
		_coverMaterial = Object.Instantiate(cover.material);
		cover.material = _coverMaterial;
		_coverMaterial.SetFloat(DissolveProgress, 1f);
		edge.color = new Color(1f, 1f, 1f, 1f);
		cover.material.SetFloat(Alpha, 1f);
		P1.Play();
		P2.Play();
		P3.Play();
		P4.Play();
		DOTween.Sequence("Remove").Append(DOTween.To(ExileGrowth, 0f, 1f, growthTime).SetEase(growthEase)).AppendCallback(() =>
		{
			foreach (GameObject closeObject in CloseObjects)
			{
				closeObject.SetActive(value: false);
			}
		})
			.Append(DOTween.To(ExileFade, 0f, 1f, fadeTime).SetEase(fadeEase))
			.OnComplete(() =>
			{
				Object.Destroy(RootObject, 2f);
			})
			.SetUpdate(isIndependentUpdate: true)
			.SetAutoKill(autoKillOnCompletion: true);
	}

	private void ExileGrowth(float t)
	{
		_coverMaterial.SetFloat(DissolveProgress, 1f - t);
	}

	private void ExileFade(float t)
	{
		_coverMaterial.SetFloat(DissolveEdge, (1f - t) * 0.2f);
		_coverMaterial.SetFloat(DissolveProgress, t);
		edge.color = new Color(1f, 1f, 1f, 1f - t);
	}
}
