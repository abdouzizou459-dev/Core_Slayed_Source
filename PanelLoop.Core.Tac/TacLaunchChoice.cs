using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record TacLaunchChoice(TacScalePreset Picture, TacRenderDetail Detail)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (true)
		{
			int num = 1712460441;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x3DFCD54C)) % 5)
				{
				case 4u:
				{
					stringBuilder.Append(_003CModule_003E.smethod_3<string>(-60188744));
					int num3;
					if (!PrintMembers(stringBuilder))
					{
						num = 1426168513;
						num3 = 1426168513;
					}
					else
					{
						num = 1873493084;
						num3 = 1873493084;
					}
					continue;
				}
				case 3u:
					stringBuilder.Append(' ');
					num = ((int)num2 * -876394513) ^ 0x2DE79F31;
					continue;
				case 1u:
					stringBuilder.Append(_003CModule_003E.smethod_4<string>(1072255987));
					num = 1833210380;
					continue;
				case 0u:
					break;
				default:
					stringBuilder.Append('}');
					return stringBuilder.ToString();
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append(_003CModule_003E.smethod_4<string>(843715310));
		builder.Append(Picture.ToString());
		while (true)
		{
			int num = 1646559278;
			while (true)
			{
				switch ((uint)(num ^ 0x2A4EAC05) % 3u)
				{
				case 1u:
					goto IL_0033;
				case 0u:
					break;
				default:
					builder.Append(Detail.ToString());
					return true;
				}
				break;
				IL_0033:
				builder.Append(_003CModule_003E.smethod_4<string>(1715480463));
				num = 308578831;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(TacLaunchChoice? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = -1715660262;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -232201398)) % 7)
					{
					case 4u:
					{
						int num7;
						int num8;
						if ((object)other == null)
						{
							num7 = -2016435845;
							num8 = -2016435845;
						}
						else
						{
							num7 = -304477176;
							num8 = -304477176;
						}
						num = num7 ^ (int)(num2 * 1715256607);
						continue;
					}
					case 3u:
					{
						int num5;
						int num6;
						if (!EqualityComparer<TacScalePreset>.Default.Equals(Picture__BackingField, other.Picture__BackingField))
						{
							num5 = 450168203;
							num6 = 450168203;
						}
						else
						{
							num5 = 1070787890;
							num6 = 1070787890;
						}
						num = num5 ^ ((int)num2 * -565630656);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if (!(EqualityContract == other.EqualityContract))
						{
							num3 = -218968625;
							num4 = -218968625;
						}
						else
						{
							num3 = -1117011917;
							num4 = -1117011917;
						}
						num = num3 ^ (int)(num2 * 338868882);
						continue;
					}
					case 0u:
						break;
					case 2u:
						return EqualityComparer<TacRenderDetail>.Default.Equals(Detail__BackingField, other.Detail__BackingField);
					case 5u:
						return false;
					default:
						goto end_IL_00c8;
					}
					break;
				}
				continue;
				end_IL_00c8:
				break;
			}
		}
		return true;
	}

	[CompilerGenerated]
	private TacLaunchChoice(TacLaunchChoice original)
	{
		while (true)
		{
			int num = 351657383;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x75BAD816)) % 4)
				{
				case 2u:
					Detail__BackingField = original.Detail__BackingField;
					num = (int)(num2 * 184079053) ^ -1621236456;
					continue;
				case 1u:
					Picture__BackingField = original.Picture__BackingField;
					num = (int)(num2 * 2129832574) ^ -678126830;
					continue;
				default:
					return;
				case 3u:
					break;
				case 0u:
					return;
				}
				break;
			}
		}
	}
}
