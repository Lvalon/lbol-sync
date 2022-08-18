using UnityEngine;

namespace LBoL.Presentation;

public class OutlineCameraController : MonoBehaviour
{
	public Shader drawSimple;

	public Shader postOutline;

	public RenderTexture renderTexture;

	private Material outlineMat;

	public Camera tmpCam;

	private void Start()
	{
		outlineMat = new Material(postOutline);
		tmpCam.backgroundColor = Color.clear;
		tmpCam.clearFlags = CameraClearFlags.Color;
		tmpCam.cullingMask = 1 << LayerMask.NameToLayer("Outline");
		RenderTexture.GetTemporary(Screen.width, Screen.height, 0, RenderTextureFormat.R8);
		tmpCam.targetTexture = renderTexture;
		tmpCam.RenderWithShader(drawSimple, "");
	}
}
