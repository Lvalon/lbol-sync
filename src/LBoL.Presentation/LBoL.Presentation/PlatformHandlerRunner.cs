using LBoL.Core;
using UnityEngine;

namespace LBoL.Presentation;

public class PlatformHandlerRunner : MonoBehaviour
{
	public PlatformHandler PlatformHandler { get; set; }

	public static PlatformHandlerRunner Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	private void OnDestroy()
	{
		PlatformHandler?.Shutdown();
	}

	private void Update()
	{
		PlatformHandler?.Update();
	}
}
