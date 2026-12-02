namespace PanelLoop.Core.Tac;

public sealed class TacDisplayState
{
	public int Width { get; set; } = -1;

	public int Height { get; set; } = -1;

	public int Dpi { get; set; } = -1;

	public int FrameRate { get; set; } = -1;

	public int DefaultFrameRate { get; set; } = -1;

	public int MaxFrameRate { get; set; } = -1;

	public bool VulkanPreferred { get; set; }

	public int RenderMode { get; set; }

	public bool AutoSize { get; set; }

	public bool Pinned
	{
		get
		{
			if (Width > 0)
			{
				while (true)
				{
					int num = 772428509;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x53A00CF)) % 6)
						{
						case 4u:
						{
							int num7;
							int num8;
							if (!AutoSize)
							{
								num7 = -732490651;
								num8 = -732490651;
							}
							else
							{
								num7 = -1860262004;
								num8 = -1860262004;
							}
							num = num7 ^ ((int)num2 * -1103779905);
							continue;
						}
						case 2u:
						{
							int num5;
							int num6;
							if (Height <= 0)
							{
								num5 = -429223080;
								num6 = -429223080;
							}
							else
							{
								num5 = -1106431156;
								num6 = -1106431156;
							}
							num = num5 ^ ((int)num2 * -870127950);
							continue;
						}
						case 1u:
						{
							int num3;
							int num4;
							if (Dpi > 0)
							{
								num3 = 180558003;
								num4 = 180558003;
							}
							else
							{
								num3 = 759249936;
								num4 = 759249936;
							}
							num = num3 ^ (int)(num2 * 643190484);
							continue;
						}
						case 3u:
							break;
						case 0u:
							return MaxFrameRate >= 240;
						default:
							goto end_IL_00b5;
						}
						break;
					}
					continue;
					end_IL_00b5:
					break;
				}
			}
			return false;
		}
	}
}
