using System;
using LBoL.Core;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace LBoL.Presentation;

public class CameraController : MonoBehaviour
{
	[SerializeField]
	private Camera mainCamera;

	[SerializeField]
	private Camera uiCamera;

	[SerializeField]
	private Canvas uiCanvas;

	[SerializeField]
	private RectTransform root;

	[SerializeField]
	private Volume mainVolume;

	private static CameraController _instance;

	private Camera _currentCamera;

	public const string SwitchResolutionModeKey = "SwitchResolutionMode";

	private static int _switchResolutionMode = -1;

	public static Camera MainCamera => GetInstance().mainCamera;

	public static Camera UiCamera => GetInstance().uiCamera;

	public static Canvas UiCanvas => GetInstance().uiCanvas;

	public static RectTransform UiRoot => GetInstance().root;

	public static Volume MainVolume => GetInstance().mainVolume;

	public static int SwitchResolutionMode
	{
		get
		{
			if (_switchResolutionMode < 0)
			{
				_switchResolutionMode = PlayerPrefs.GetInt("SwitchResolutionMode", 0);
			}
			return _switchResolutionMode;
		}
		set
		{
			_switchResolutionMode = value;
			RefreshRenderScale();
		}
	}

	private void Awake()
	{
		if ((bool)_instance)
		{
			Debug.LogError("Multiple CameraController exists");
			UnityEngine.Object.Destroy(gameObject);
			return;
		}
		_instance = this;
		UnityEngine.Object.DontDestroyOnLoad(this);
		UnityEngine.Object.DontDestroyOnLoad(mainCamera.gameObject);
		UnityEngine.Object.DontDestroyOnLoad(uiCamera.gameObject);
		UnityEngine.Object.DontDestroyOnLoad(mainVolume.gameObject);
		RefreshRenderScale();
	}

	private static CameraController GetInstance()
	{
		if (!_instance)
		{
			throw new InvalidOperationException("CameraController is not initialized");
		}
		return _instance;
	}

	public static void RefreshRenderScale()
	{
		GetInstance().RefreshRenderScaleImpl();
	}

	private void RefreshRenderScaleImpl()
	{
		UniversalRenderPipelineAsset asset = UniversalRenderPipeline.asset;
		if (!(asset == null))
		{
			asset.renderScale = 1f;
		}
	}

	public static Camera DuplicateSceneCamera(string name)
	{
		CameraController instance = GetInstance();
		Camera camera = Utils.CreateGameObject(instance.transform, name).AddComponent<Camera>();
		camera.CopyFrom(instance.mainCamera);
		return camera;
	}

	public static Camera SplitSceneCameraByLayer(string name, int splitedMask)
	{
		CameraController instance = GetInstance();
		Camera camera = instance.mainCamera;
		Camera camera2 = Utils.CreateGameObject(instance.transform, "Additional Scene Camera").AddComponent<Camera>();
		camera2.CopyFrom(camera);
		int cullingMask = camera2.cullingMask & ~splitedMask;
		camera.cullingMask = cullingMask;
		camera2.cullingMask = splitedMask;
		UniversalAdditionalCameraData universalAdditionalCameraData = instance.mainCamera.GetUniversalAdditionalCameraData();
		camera2.GetUniversalAdditionalCameraData().renderType = CameraRenderType.Overlay;
		int index = universalAdditionalCameraData.cameraStack.IndexOf(UiCamera);
		universalAdditionalCameraData.cameraStack.Insert(index, camera2);
		return camera2;
	}

	public static void DestroySceneSubCamera(Camera subCamera)
	{
		CameraController instance = GetInstance();
		if (subCamera == instance.mainCamera || subCamera == instance.uiCamera)
		{
			Debug.LogError("Cannot destroy main camera or UI camera");
			return;
		}
		UniversalAdditionalCameraData universalAdditionalCameraData = instance.mainCamera.GetUniversalAdditionalCameraData();
		int num = universalAdditionalCameraData.cameraStack.IndexOf(subCamera);
		if (num >= 0)
		{
			universalAdditionalCameraData.cameraStack.RemoveAt(num);
			instance.mainCamera.cullingMask |= subCamera.cullingMask;
			UnityEngine.Object.Destroy(subCamera.gameObject);
		}
		else
		{
			Debug.LogError("Destroy scene camera " + subCamera.name + " is not in camera stack");
		}
	}

	public static Vector3 ScenePositionToLocalPositionInRectTransform(Vector3 worldPosition, RectTransform parent)
	{
		return parent.InverseTransformPoint(ScenePositionToWorldPositionInUI(worldPosition));
	}

	public static Vector3 ScenePositionToWorldPositionInUI(Vector3 worldPosition)
	{
		CameraController instance = GetInstance();
		Vector2 vector = instance.mainCamera.WorldToScreenPoint(worldPosition);
		Ray ray = RectTransformUtility.ScreenPointToRay(instance.uiCamera, vector);
		RectTransform rectTransform = (RectTransform)instance.uiCanvas.transform;
		if (new Plane(rectTransform.rotation * Vector3.back, rectTransform.position).Raycast(ray, out var enter))
		{
			return ray.GetPoint(enter);
		}
		Debug.Log($"[CameraController] Cannot get UI position from screen position {vector}");
		return Vector3.zero;
	}
}
