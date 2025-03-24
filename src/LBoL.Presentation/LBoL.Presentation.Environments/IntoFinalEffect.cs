using Cysharp.Threading.Tasks;
using UnityEngine;

namespace LBoL.Presentation.Environments;

public class IntoFinalEffect : MonoBehaviour
{
	[SerializeField]
	private ParticleSystem intro;

	public async UniTask PlayTask()
	{
		intro.gameObject.SetActive(value: true);
		intro.Play();
		await UniTask.WaitForSeconds(0.25f, ignoreTimeScale: true);
		AudioManager.PlaySfx("扫描1");
		await UniTask.WaitForSeconds(1.75f, ignoreTimeScale: true);
		AudioManager.PlaySfx("目标点激活2");
		await UniTask.WaitForSeconds(1f, ignoreTimeScale: true);
		AudioManager.PlaySfx("目标点激活2");
		await UniTask.WaitForSeconds(1, ignoreTimeScale: true);
	}
}
