using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public readonly record struct FrameGenStop(int Fps, int Multiplier, bool SweetSpot, bool BeyondScreen)
{
	public bool Generates => Multiplier != 1;

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (true)
		{
			int num = -1767267540;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1043356240)) % 7)
				{
				case 5u:
					stringBuilder.Append('}');
					num = -745729801;
					continue;
				case 4u:
					stringBuilder.Append(_003CModule_003E.smethod_4<string>(416730445));
					num = -796718985;
					continue;
				case 3u:
				{
					int num3;
					int num4;
					if (PrintMembers(stringBuilder))
					{
						num3 = 1052365993;
						num4 = 1052365993;
					}
					else
					{
						num3 = 1438111761;
						num4 = 1438111761;
					}
					num = num3 ^ (int)(num2 * 1917015702);
					continue;
				}
				case 2u:
					stringBuilder.Append(_003CModule_003E.smethod_3<string>(514151187));
					num = -427389437;
					continue;
				case 1u:
					stringBuilder.Append(' ');
					num = (int)((num2 * 1595335819) ^ 0x1DBD86AA);
					continue;
				case 6u:
					break;
				default:
					return stringBuilder.ToString();
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append(_003CModule_003E.smethod_4<string>(1778760346));
		while (true)
		{
			int num = -1295706384;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1260704112)) % 7)
				{
				case 6u:
					builder.Append(BeyondScreen.ToString());
					builder.Append(_003CModule_003E.smethod_5<string>(938630147));
					num = -2134395415;
					continue;
				case 5u:
					builder.Append(SweetSpot.ToString());
					builder.Append(_003CModule_003E.smethod_5<string>(6437857));
					num = -2021876732;
					continue;
				case 4u:
					builder.Append(_003CModule_003E.smethod_2<string>(1004036301));
					builder.Append(Multiplier.ToString());
					num = -662224582;
					continue;
				case 3u:
					builder.Append(_003CModule_003E.smethod_2<string>(-488435344));
					num = -1219846080;
					continue;
				case 1u:
					builder.Append(Fps.ToString());
					num = ((int)num2 * -2136852944) ^ -1374851031;
					continue;
				case 0u:
					break;
				default:
					builder.Append(Generates.ToString());
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(FrameGenStop other)
	{
		if (EqualityComparer<int>.Default.Equals(Fps__BackingField, other.Fps__BackingField))
		{
			while (true)
			{
				int num = -1374716383;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -707023957)) % 5)
					{
					case 2u:
					{
						int num5;
						int num6;
						if (EqualityComparer<bool>.Default.Equals(SweetSpot__BackingField, other.SweetSpot__BackingField))
						{
							num5 = 197256927;
							num6 = 197256927;
						}
						else
						{
							num5 = 640645158;
							num6 = 640645158;
						}
						num = num5 ^ ((int)num2 * -1935171626);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if (!EqualityComparer<int>.Default.Equals(Multiplier__BackingField, other.Multiplier__BackingField))
						{
							num3 = -1767030460;
							num4 = -1767030460;
						}
						else
						{
							num3 = -293847778;
							num4 = -293847778;
						}
						num = num3 ^ ((int)num2 * -1513114734);
						continue;
					}
					case 3u:
						break;
					case 4u:
						return EqualityComparer<bool>.Default.Equals(BeyondScreen__BackingField, other.BeyondScreen__BackingField);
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

	[CompilerGenerated]
	public void Deconstruct(out int Fps, out int Multiplier, out bool SweetSpot, out bool BeyondScreen)
	{
		Fps = this.Fps;
		Multiplier = this.Multiplier;
		while (true)
		{
			int num = 1118737090;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x9E16889)) % 3)
				{
				case 2u:
					goto IL_0012;
				default:
					return;
				case 0u:
					break;
				case 1u:
					return;
				}
				break;
				IL_0012:
				SweetSpot = this.SweetSpot;
				BeyondScreen = this.BeyondScreen;
				num = ((int)num2 * -1415908339) ^ -611718290;
			}
		}
	}
}
