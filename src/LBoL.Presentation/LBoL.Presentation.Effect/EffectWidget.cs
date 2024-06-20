using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LBoL.Presentation.Effect;

public class EffectWidget : MonoBehaviour
{
	public enum DieType
	{
		Inactivate,
		StopEmission,
		DoNothing
	}

	[Serializable]
	public class ParticleSystemElement
	{
		public ParticleSystem particleSystem;

		public bool changeColor;

		public DieType dieType;

		public bool lowPerformance;
	}

	[Serializable]
	public class TrailRendererElement
	{
		public TrailRenderer trailRenderer;

		public bool changeColor;

		public DieType dieType;

		public bool lowPerformance;
	}

	[SerializeField]
	private ParticleSystemElement[] particleSystemElements;

	[SerializeField]
	private TrailRendererElement[] trailRendererElements;

	private ParticleSystem.MinMaxGradient[] _particleSystemRawStartColors;

	private ParticleSystem.MinMaxGradient[] _particleSystemRawLifetimeColors;

	private Gradient[] _trailRenderRawColors;

	private void Awake()
	{
		_particleSystemRawStartColors = new ParticleSystem.MinMaxGradient[particleSystemElements.Length];
		_particleSystemRawLifetimeColors = new ParticleSystem.MinMaxGradient[particleSystemElements.Length];
		for (int i = 0; i < particleSystemElements.Length; i++)
		{
			if (particleSystemElements[i].lowPerformance && EffectManager.IsLowPerformance)
			{
				particleSystemElements[i].particleSystem.gameObject.SetActive(value: false);
			}
			else if (particleSystemElements[i].changeColor)
			{
				_particleSystemRawStartColors[i] = particleSystemElements[i].particleSystem.main.startColor;
				_particleSystemRawLifetimeColors[i] = particleSystemElements[i].particleSystem.colorOverLifetime.color;
			}
		}
		_trailRenderRawColors = new Gradient[trailRendererElements.Length];
		for (int j = 0; j < trailRendererElements.Length; j++)
		{
			if (trailRendererElements[j].lowPerformance && EffectManager.IsLowPerformance)
			{
				trailRendererElements[j].trailRenderer.gameObject.SetActive(value: false);
			}
			else if (trailRendererElements[j].changeColor)
			{
				_trailRenderRawColors[j] = trailRendererElements[j].trailRenderer.colorGradient;
			}
		}
	}

	public void RefindElements()
	{
		List<ParticleSystemElement> list = new List<ParticleSystemElement>();
		ParticleSystem[] componentsInChildren = GetComponentsInChildren<ParticleSystem>();
		foreach (ParticleSystem ps in componentsInChildren)
		{
			ParticleSystemElement particleSystemElement = particleSystemElements.FirstOrDefault((ParticleSystemElement e) => e.particleSystem == ps);
			list.Add(particleSystemElement ?? new ParticleSystemElement
			{
				particleSystem = ps,
				changeColor = false,
				dieType = DieType.DoNothing
			});
		}
		particleSystemElements = list.ToArray();
		List<TrailRendererElement> list2 = new List<TrailRendererElement>();
		TrailRenderer[] componentsInChildren2 = GetComponentsInChildren<TrailRenderer>();
		foreach (TrailRenderer trail in componentsInChildren2)
		{
			TrailRendererElement trailRendererElement = trailRendererElements.FirstOrDefault((TrailRendererElement e) => e.trailRenderer == trail);
			list2.Add(trailRendererElement ?? new TrailRendererElement
			{
				trailRenderer = trail,
				changeColor = false,
				dieType = DieType.DoNothing
			});
		}
		trailRendererElements = list2.ToArray();
	}

	public void CheckColor(string path)
	{
		ParticleSystemElement[] array = particleSystemElements;
		foreach (ParticleSystemElement particleSystemElement in array)
		{
			if (!particleSystemElement.changeColor)
			{
				continue;
			}
			ParticleSystem particleSystem = particleSystemElement.particleSystem;
			ParticleSystem.MainModule main = particleSystem.main;
			switch (main.startColor.mode)
			{
			default:
				Debug.LogWarning(path + " particleSystemElements" + $" Changing color of type {main.startColor.mode} in MainColor not supported");
				break;
			case ParticleSystemGradientMode.Color:
			case ParticleSystemGradientMode.Gradient:
			case ParticleSystemGradientMode.TwoColors:
			case ParticleSystemGradientMode.RandomColor:
				break;
			}
			if (particleSystem.colorOverLifetime.enabled)
			{
				ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particleSystem.colorOverLifetime;
				switch (colorOverLifetime.color.mode)
				{
				case ParticleSystemGradientMode.Color:
				case ParticleSystemGradientMode.Gradient:
				case ParticleSystemGradientMode.TwoColors:
				case ParticleSystemGradientMode.RandomColor:
					continue;
				}
				Debug.LogWarning(path + " particleSystemElements" + $"Changing color of type {colorOverLifetime.color.mode} not in ColorOverLifeTime supported");
			}
		}
	}

	public void ResetColors()
	{
		for (int i = 0; i < particleSystemElements.Length; i++)
		{
			if (particleSystemElements[i].changeColor)
			{
				ParticleSystem.MainModule main = particleSystemElements[i].particleSystem.main;
				main.startColor = _particleSystemRawStartColors[i];
				ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particleSystemElements[i].particleSystem.colorOverLifetime;
				colorOverLifetime.color = _particleSystemRawLifetimeColors[i];
			}
		}
		for (int j = 0; j < trailRendererElements.Length; j++)
		{
			if (trailRendererElements[j].changeColor)
			{
				trailRendererElements[j].trailRenderer.colorGradient = _trailRenderRawColors[j];
			}
		}
	}

	public void Modify(float hue, bool isDecolor)
	{
		ParticleSystemElement[] array = particleSystemElements;
		foreach (ParticleSystemElement particleSystemElement in array)
		{
			if (!particleSystemElement.changeColor)
			{
				continue;
			}
			ParticleSystem particleSystem = particleSystemElement.particleSystem;
			ParticleSystem.MainModule main = particleSystem.main;
			switch (main.startColor.mode)
			{
			case ParticleSystemGradientMode.Color:
				main.startColor = ReplaceHue(main.startColor.color, hue, isDecolor);
				break;
			case ParticleSystemGradientMode.Gradient:
				main.startColor = ReplaceHue(main.startColor.gradient, hue, isDecolor);
				break;
			case ParticleSystemGradientMode.RandomColor:
				main.startColor = ReplaceHue(main.startColor.gradient, hue, isDecolor);
				break;
			case ParticleSystemGradientMode.TwoColors:
			{
				ParticleSystem.MinMaxGradient startColor = main.startColor;
				startColor.colorMin = ReplaceHue(startColor.colorMin, hue, isDecolor);
				startColor.colorMax = ReplaceHue(startColor.colorMax, hue, isDecolor);
				main.startColor = startColor;
				break;
			}
			default:
				Debug.LogWarning($"Changing color of type {main.startColor.mode} in MainColor not supported");
				break;
			}
			if (particleSystem.colorOverLifetime.enabled)
			{
				ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particleSystem.colorOverLifetime;
				switch (colorOverLifetime.color.mode)
				{
				case ParticleSystemGradientMode.Color:
					colorOverLifetime.color = ReplaceHue(colorOverLifetime.color.color, hue, isDecolor);
					break;
				case ParticleSystemGradientMode.Gradient:
					colorOverLifetime.color = ReplaceHue(colorOverLifetime.color.gradient, hue, isDecolor);
					break;
				case ParticleSystemGradientMode.RandomColor:
					colorOverLifetime.color = ReplaceHue(colorOverLifetime.color.gradient, hue, isDecolor);
					break;
				case ParticleSystemGradientMode.TwoColors:
				{
					ParticleSystem.MinMaxGradient startColor2 = main.startColor;
					startColor2.colorMin = ReplaceHue(startColor2.colorMin, hue, isDecolor);
					startColor2.colorMax = ReplaceHue(startColor2.colorMax, hue, isDecolor);
					main.startColor = startColor2;
					break;
				}
				default:
					Debug.LogWarning("particleSystemElements" + $"Changing color of type {colorOverLifetime.color.mode} not in ColorOverLifeTime supported");
					break;
				}
			}
		}
		TrailRendererElement[] array2 = trailRendererElements;
		foreach (TrailRendererElement trailRendererElement in array2)
		{
			if (trailRendererElement.changeColor)
			{
				TrailRenderer trailRenderer = trailRendererElement.trailRenderer;
				trailRenderer.colorGradient = ReplaceHue(trailRenderer.colorGradient, hue, isDecolor);
			}
		}
	}

	private static Color ReplaceHue(Color color, float hue, bool decolor)
	{
		float a = color.a;
		Color.RGBToHSV(color, out var _, out var S, out var V);
		color = Color.HSVToRGB(hue, decolor ? 0f : S, decolor ? (0.8f * V) : V);
		color.a = a;
		return color;
	}

	private static Gradient ReplaceHue(Gradient g, float hue, bool decolor)
	{
		GradientColorKey[] colorKeys = g.colorKeys;
		for (int i = 0; i < g.colorKeys.Length; i++)
		{
			colorKeys[i].color = ReplaceHue(g.colorKeys[i].color, hue, decolor);
		}
		g.colorKeys = colorKeys;
		return g;
	}

	public void DieOut()
	{
		ParticleSystemElement[] array = particleSystemElements;
		foreach (ParticleSystemElement particleSystemElement in array)
		{
			if (particleSystemElement.dieType == DieType.Inactivate)
			{
				particleSystemElement.particleSystem.gameObject.SetActive(value: false);
			}
			else if (particleSystemElement.dieType == DieType.StopEmission)
			{
				ParticleSystem.EmissionModule emission = particleSystemElement.particleSystem.emission;
				emission.enabled = false;
			}
		}
		TrailRendererElement[] array2 = trailRendererElements;
		foreach (TrailRendererElement trailRendererElement in array2)
		{
			if (trailRendererElement.dieType == DieType.Inactivate)
			{
				trailRendererElement.trailRenderer.gameObject.SetActive(value: false);
			}
			else if (trailRendererElement.dieType == DieType.StopEmission)
			{
				trailRendererElement.trailRenderer.emitting = false;
			}
		}
		UnityEngine.Object.Destroy(gameObject, 3f);
	}

	public void SetSortingOrder(int order)
	{
		ParticleSystemElement[] array = particleSystemElements;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].particleSystem.GetComponent<Renderer>().sortingOrder = order;
		}
	}
}
