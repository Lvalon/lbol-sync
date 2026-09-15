using System;
using UnityEngine;

namespace LBoL.Presentation;

public static class TimeScaleController
{
	public const string ShaderPropertyName = "_LBOL_TimeScale";

	public const string UnscaledTimePropertyName = "_unscaledtime";

	internal static readonly int UnscaledTimePropertyId = Shader.PropertyToID("_unscaledtime");

	private static readonly int PropertyId = Shader.PropertyToID("_LBOL_TimeScale");

	private static float _lastPositiveValue = 1f;

	private static float _lastSyncedValue = 1f;

	private static bool _syncedOnce;

	public static float ShaderAndAnimationTimeScale => Mathf.Sqrt(Mathf.Max(Time.timeScale, 0f));

	public static float IdleAnimationSpeed
	{
		get
		{
			float shaderAndAnimationTimeScale = ShaderAndAnimationTimeScale;
			if (!(shaderAndAnimationTimeScale > 0f))
			{
				return 0f;
			}
			return 1f / shaderAndAnimationTimeScale;
		}
	}

	public static event Action<float> TimeScaleChanged;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
	private static void Initialize()
	{
		Sync();
		TimeScaleDriver.EnsureExists();
	}

	public static void Set(float value)
	{
		Time.timeScale = value;
		Sync();
	}

	public static void Sync()
	{
		float timeScale = Time.timeScale;
		if (!_syncedOnce || !Mathf.Approximately(timeScale, _lastSyncedValue))
		{
			_syncedOnce = true;
			_lastSyncedValue = timeScale;
			Apply(timeScale);
		}
	}

	private static void Apply(float value)
	{
		float shaderAndAnimationTimeScale = ShaderAndAnimationTimeScale;
		if (shaderAndAnimationTimeScale > 0f)
		{
			_lastPositiveValue = shaderAndAnimationTimeScale;
		}
		Shader.SetGlobalFloat(PropertyId, _lastPositiveValue - 1f);
		TimeScaleChanged?.Invoke(value);
	}
}
