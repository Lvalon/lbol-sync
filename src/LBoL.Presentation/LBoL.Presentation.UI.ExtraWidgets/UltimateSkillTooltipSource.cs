using LBoL.Core;
using LBoL.Core.Units;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;

namespace LBoL.Presentation.UI.ExtraWidgets;

[RequireComponent(typeof(RectTransform))]
public class UltimateSkillTooltipSource : TooltipSource
{
	private static readonly TooltipPosition[] DefaultTooltipPositions = new TooltipPosition[4]
	{
		new TooltipPosition(TooltipDirection.Right, TooltipAlignment.Max),
		new TooltipPosition(TooltipDirection.Bottom, TooltipAlignment.Center),
		new TooltipPosition(TooltipDirection.Top, TooltipAlignment.Center),
		new TooltipPosition(TooltipDirection.Left, TooltipAlignment.Max)
	};

	private UltimateSkill skill;

	public UltimateSkill Skill
	{
		get
		{
			return skill;
		}
		set
		{
			skill = value;
		}
	}

	public override RectTransform TargetRectTransform => (RectTransform)transform;

	public override TooltipPosition[] TooltipPositions => DefaultTooltipPositions;

	public override string Title => "Tooltip.UsTitle".LocalizeFormat(skill.Title, skill.Content);

	public override string Description => skill.Description;

	protected override void Show()
	{
		_visible = true;
		_id = TooltipsLayer.ShowUltimateSkill(this);
	}

	protected override void Hide()
	{
		_visible = false;
		if (_id != 0)
		{
			TooltipsLayer.Hide(_id);
			_id = 0;
		}
	}

	private void OnDisable()
	{
		Hide();
	}
}
