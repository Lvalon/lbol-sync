namespace LBoL.Presentation;

public struct FrameSetting(int vsyncCount, int frameRate)
{
	public int VsyncCount = vsyncCount;

	public int FrameRate = frameRate;

	public int FrameRateForSetting
	{
		get
		{
			if (!IsVsync)
			{
				return FrameRate;
			}
			return -1;
		}
	}

	public bool IsVsync => VsyncCount > 0;

	public static bool Equals(FrameSetting left, FrameSetting right)
	{
		if (left.IsVsync && right.IsVsync && left.VsyncCount == right.VsyncCount)
		{
			return true;
		}
		if (!left.IsVsync && !right.IsVsync && left.FrameRate == right.FrameRate)
		{
			return true;
		}
		return false;
	}

	public bool Equals(FrameSetting other)
	{
		return Equals(this, other);
	}
}
