using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Stream;

public readonly record struct PxRect(int Left, int Top, int Right, int Bottom)
{
	public int Width => Right - Left;

	public int Height => Bottom - Top;

	public override string ToString()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 4);
		defaultInterpolatedStringHandler.AppendFormatted(Width);
		defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1621835237));
		while (true)
		{
			int num = -485850404;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -686026587)) % 5)
				{
				case 3u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1639643950));
					defaultInterpolatedStringHandler.AppendFormatted(Left);
					num = -1178068907;
					continue;
				case 1u:
					defaultInterpolatedStringHandler.AppendFormatted(Height);
					num = (int)(num2 * 660219348) ^ -1880091976;
					continue;
				case 0u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1317396055));
					num = -707908523;
					continue;
				case 4u:
					break;
				default:
					defaultInterpolatedStringHandler.AppendFormatted(Top);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(779896645));
					return defaultInterpolatedStringHandler.ToStringAndClear();
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append(_003CModule_003E.smethod_2<string>(-1480378686));
		while (true)
		{
			int num = 1550785761;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x2640A00B)) % 7)
				{
				case 5u:
					builder.Append(Left.ToString());
					num = (int)((num2 * 656306929) ^ 0x183A492E);
					continue;
				case 3u:
					builder.Append(_003CModule_003E.smethod_2<string>(-1023195620));
					num = 1425632154;
					continue;
				case 2u:
					builder.Append(Right.ToString());
					builder.Append(_003CModule_003E.smethod_2<string>(682486260));
					builder.Append(Bottom.ToString());
					builder.Append(_003CModule_003E.smethod_6<string>(784924629));
					builder.Append(Width.ToString());
					num = 1930691891;
					continue;
				case 1u:
					builder.Append(Top.ToString());
					builder.Append(_003CModule_003E.smethod_5<string>(-1088405166));
					num = 1807670007;
					continue;
				case 0u:
					builder.Append(_003CModule_003E.smethod_3<string>(-2088712448));
					num = 1192147460;
					continue;
				case 4u:
					break;
				default:
					builder.Append(Height.ToString());
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(PxRect other)
	{
		if (EqualityComparer<int>.Default.Equals(Left__BackingField, other.Left__BackingField))
		{
			while (true)
			{
				int num = -1905945971;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1218554864)) % 5)
					{
					case 4u:
					{
						int num5;
						int num6;
						if (EqualityComparer<int>.Default.Equals(Right__BackingField, other.Right__BackingField))
						{
							num5 = -1953010535;
							num6 = -1953010535;
						}
						else
						{
							num5 = -1724575960;
							num6 = -1724575960;
						}
						num = num5 ^ (int)(num2 * 945527515);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if (!EqualityComparer<int>.Default.Equals(Top__BackingField, other.Top__BackingField))
						{
							num3 = -574059949;
							num4 = -574059949;
						}
						else
						{
							num3 = -26791733;
							num4 = -26791733;
						}
						num = num3 ^ (int)(num2 * 342409607);
						continue;
					}
					case 2u:
						break;
					case 3u:
						return EqualityComparer<int>.Default.Equals(Bottom__BackingField, other.Bottom__BackingField);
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
	public void Deconstruct(out int Left, out int Top, out int Right, out int Bottom)
	{
		Left = this.Left;
		while (true)
		{
			int num = -6267051;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -685808078)) % 5)
				{
				case 4u:
					Bottom = this.Bottom;
					num = ((int)num2 * -1775623442) ^ -1583951281;
					continue;
				case 2u:
					Right = this.Right;
					num = (int)(num2 * 1689768995) ^ -1943959645;
					continue;
				case 1u:
					Top = this.Top;
					num = ((int)num2 * -521562941) ^ 0xE682266;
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
