using System;
using UnityEngine;

namespace LBoL.Core;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
	private static bool _quitting;

	private static readonly Lazy<T> LazyInstance;

	public static T Instance
	{
		get
		{
			if (!_quitting)
			{
				return LazyInstance.Value;
			}
			return null;
		}
	}

	private static T Create()
	{
		T val = (T)UnityEngine.Object.FindFirstObjectByType(typeof(T));
		if (val != null)
		{
			return val;
		}
		GameObject gameObject = new GameObject("[" + typeof(T).Name + "] (Singleton)");
		val = gameObject.AddComponent<T>();
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		return val;
	}

	static Singleton()
	{
		LazyInstance = new Lazy<T>(Create);
		Application.quitting += () =>
		{
			_quitting = true;
		};
	}

	private void OnDestroy()
	{
		_quitting = true;
	}
}
