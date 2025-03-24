using System.Linq;
using Cysharp.Threading.Tasks;
using Spine;
using Spine.Unity;
using UnityEngine;

namespace LBoL.Presentation.Environments;

public class FinalStageEnvironment : MonoBehaviour
{
	[SerializeField]
	private ParticleSystem introVFX;

	[SerializeField]
	private GameObject loopVFX;

	private void Awake()
	{
		introVFX.gameObject.SetActive(value: false);
		loopVFX.SetActive(value: false);
	}

	public void PlayEffect()
	{
		introVFX.gameObject.SetActive(value: true);
		introVFX.Play();
		DelayPlayLoop();
	}

	private async UniTask DelayPlayLoop()
	{
		await UniTask.WaitForSeconds(3, ignoreTimeScale: true);
		loopVFX.SetActive(value: true);
		SkeletonAnimation skeletonAnimation = GetComponent<EnvironmentObject>()?.skeletonAnimation;
		if (!(skeletonAnimation != null))
		{
			return;
		}
		Spine.AnimationState state = skeletonAnimation.state;
		ExposedList<Spine.Animation> animations = state.Data.SkeletonData.Animations;
		int num = 1;
		foreach (Spine.Animation item in animations.Where((Spine.Animation anime) => anime.Name.Contains("vfxloop")))
		{
			state.SetAnimation(num, item, loop: true);
			num++;
		}
	}
}
