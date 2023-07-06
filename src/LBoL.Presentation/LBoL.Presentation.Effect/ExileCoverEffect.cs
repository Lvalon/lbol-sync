using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.Effect;

public class ExileCoverEffect : MonoBehaviour
{
	public Image cover;

	public Image edge;

	private Material _coverMaterial;

	public ParticleSystem flare;

	public ParticleSystem particles;

	public float growthTime = 0.5f;

	public float fadeTime = 0.5f;

	public float coverOffset = 1.01f;

	public float xRatio;

	public float yRatio;

	public Ease growthEase;

	public Ease fadeEase;

	private Vector2 coverOriginRect;

	private Vector2 edgeOriginRect;

	private static readonly int DissolveProgress = Shader.PropertyToID("_DissolveProgress");

	private static readonly int Alpha = Shader.PropertyToID("_Alpha");

	public readonly List<GameObject> CloseObjects = new List<GameObject>();

	public GameObject RootObject { get; set; }

	private void Awake()
	{
		coverOriginRect = cover.rectTransform.sizeDelta;
		edgeOriginRect = edge.rectTransform.sizeDelta;
	}

	public void Exile()
	{
		cover.rectTransform.sizeDelta = coverOriginRect;
		edge.rectTransform.sizeDelta = edgeOriginRect;
		_coverMaterial = Object.Instantiate(cover.material);
		cover.material = _coverMaterial;
		_coverMaterial.SetFloat(DissolveProgress, 1f);
		edge.color = new Color(1f, 1f, 1f, 0f);
		cover.material.SetFloat(Alpha, 1f);
		DOTween.Sequence("Exile").Append(DOTween.To(ExileGrowth, 0f, 1f, growthTime).SetEase(growthEase)).AppendCallback(() =>
		{
			foreach (GameObject closeObject in CloseObjects)
			{
				closeObject.SetActive(value: false);
			}
			flare.Play();
			particles.Play();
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
		edge.color = new Color(1f, 1f, 1f, t);
	}

	private void ExileFade(float t)
	{
		cover.rectTransform.sizeDelta = Vector2.Lerp(coverOriginRect, new Vector2(coverOriginRect.x * xRatio, coverOriginRect.y * yRatio), t * coverOffset);
		edge.rectTransform.sizeDelta = Vector2.Lerp(edgeOriginRect, new Vector2(edgeOriginRect.x * xRatio, edgeOriginRect.y * yRatio), t);
	}
}
