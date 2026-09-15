using UnityEngine;

namespace LBoL.Presentation;

internal sealed class TimeScaleDriver : MonoBehaviour
{
	public static TimeScaleDriver Instance { get; private set; }

	public static void EnsureExists()
	{
		if (!(Instance != null))
		{
			GameObject gameObject = new GameObject("TimeScaleDriver (don't destroy)");
			Object.DontDestroyOnLoad(gameObject);
			Instance = gameObject.AddComponent<TimeScaleDriver>();
		}
	}

	private void Update()
	{
		Shader.SetGlobalFloat(TimeScaleController.UnscaledTimePropertyId, Time.unscaledTime);
	}
}
