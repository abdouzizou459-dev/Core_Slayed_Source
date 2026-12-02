using System.Linq;
using System.Runtime.CompilerServices;

namespace PanelLoop.Core.Tac;

public static class TacGraphicsLevels
{
	public static readonly (int Value, string Label)[] Fps = new (int, string)[7]
	{
		(2, _003CModule_003E.smethod_5<string>(-1988719201)),
		(3, _003CModule_003E.smethod_3<string>(-1005770788)),
		(4, _003CModule_003E.smethod_6<string>(227808161)),
		(5, _003CModule_003E.smethod_3<string>(-722465339)),
		(6, _003CModule_003E.smethod_3<string>(2024498308)),
		(7, _003CModule_003E.smethod_3<string>(-788203541)),
		(8, _003CModule_003E.smethod_5<string>(-497211537))
	};

	public static readonly (int Value, string Label)[] Quality = new (int, string)[6]
	{
		(1, _003CModule_003E.smethod_2<string>(-232851350)),
		(2, _003CModule_003E.smethod_6<string>(-1645897798)),
		(3, _003CModule_003E.smethod_6<string>(1307834965)),
		(4, _003CModule_003E.smethod_2<string>(-1725322995)),
		(5, _003CModule_003E.smethod_4<string>(-1232813867)),
		(6, _003CModule_003E.smethod_3<string>(-2073254382))
	};

	public static string FpsName(int v)
	{
		return Name(Fps, v);
	}

	public static string QualityName(int v)
	{
		if (v != 7)
		{
			return Name(Quality, v);
		}
		return _003CModule_003E.smethod_5<string>(241659533);
	}

	public static int FramesOf(int fpsLevel)
	{
		int num;
		int result = default;
		switch (fpsLevel)
		{
		default:
			num = 578380671;
			goto IL_00ce;
		case 4:
			goto IL_004f;
		case 3:
			goto IL_0059;
		case 6:
			goto IL_007b;
		case 7:
			goto IL_0085;
		case 2:
			goto IL_00bc;
		case 5:
			goto IL_00c6;
		case 8:
			goto IL_0120;
			IL_00ce:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x271F3A6)) % 16)
				{
				case 15u:
					break;
				case 14u:
					num = ((int)num2 * -1418006268) ^ -383487162;
					continue;
				case 13u:
					num = (int)(num2 * 1919836061) ^ -1885512713;
					continue;
				case 12u:
					goto IL_004f;
				case 11u:
					goto IL_0059;
				case 10u:
					result = 0;
					num = 657512638;
					continue;
				case 9u:
					num = ((int)num2 * -1156805919) ^ 0x242A8715;
					continue;
				case 7u:
					goto IL_007b;
				case 6u:
					goto IL_0085;
				case 5u:
					num = ((int)num2 * -195798066) ^ -1099125608;
					continue;
				case 3u:
					num = ((int)num2 * -1580071570) ^ 0x771914B4;
					continue;
				case 2u:
					num = (int)(num2 * 1276703093) ^ -1226410188;
					continue;
				case 1u:
					goto IL_00bc;
				case 0u:
					goto IL_00c6;
				case 4u:
					goto IL_0120;
				default:
					return result;
				}
				break;
			}
			goto default;
			IL_0120:
			result = 120;
			num = 2127442136;
			goto IL_00ce;
			IL_00c6:
			result = 40;
			num = 657512638;
			goto IL_00ce;
			IL_00bc:
			result = 20;
			num = 1283598163;
			goto IL_00ce;
			IL_0085:
			result = 90;
			num = 657512638;
			goto IL_00ce;
			IL_007b:
			result = 60;
			num = 45847940;
			goto IL_00ce;
			IL_0059:
			result = 25;
			num = 1434161979;
			goto IL_00ce;
			IL_004f:
			result = 30;
			num = 840843909;
			goto IL_00ce;
		}
	}

	public static int LimitSince47(int quality)
	{
		int result = default;
		int num;
		switch (quality)
		{
		case 6:
			result = 60;
			num = 512385851;
			goto IL_002a;
		case 1:
		case 2:
			goto IL_0064;
		default:
			goto IL_008c;
		case 3:
		case 4:
		case 5:
			goto IL_00c0;
			IL_002a:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x46006826)) % 10)
				{
				case 9u:
					break;
				case 6u:
					goto IL_0064;
				case 5u:
					num = ((int)num2 * -177044100) ^ -314812830;
					continue;
				case 4u:
					num = (int)(num2 * 7596202) ^ -550406451;
					continue;
				case 3u:
					goto IL_008c;
				case 2u:
					num = (int)((num2 * 845238607) ^ 0x66A168AD);
					continue;
				case 1u:
					num = ((int)num2 * -849646031) ^ 0x359D5374;
					continue;
				case 0u:
					result = 0;
					num = 1511835129;
					continue;
				case 8u:
					goto IL_00c0;
				default:
					return result;
				}
				break;
			}
			goto case 6;
			IL_00c0:
			result = 90;
			num = 1136838730;
			goto IL_002a;
			IL_008c:
			num = 1510635515;
			goto IL_002a;
			IL_0064:
			result = 120;
			num = 1773794580;
			goto IL_002a;
		}
	}

	public static string? LimitLine(int fpsLevel, int quality, bool ownFrameGen)
	{
		int num = FramesOf(fpsLevel);
		int num2 = LimitSince47(quality);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		while (true)
		{
			int num3 = -1889835086;
			while (true)
			{
				uint num4;
				switch ((num4 = (uint)(num3 ^ -1370178931)) % 15)
				{
				case 14u:
					defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(57, 2);
					num3 = (int)(num4 * 19921526) ^ -41787603;
					continue;
				case 13u:
				{
					int num10;
					int num11;
					if (num > num2)
					{
						num10 = 1222388812;
						num11 = 1222388812;
					}
					else
					{
						num10 = 490944449;
						num11 = 490944449;
					}
					num3 = num10 ^ ((int)num4 * -2101707397);
					continue;
				}
				case 12u:
				{
					int num7;
					if (!ownFrameGen)
					{
						num3 = -1455069561;
						num7 = -1455069561;
					}
					else
					{
						num3 = -2057849331;
						num7 = -2057849331;
					}
					continue;
				}
				case 11u:
					defaultInterpolatedStringHandler2.AppendFormatted(num2);
					num3 = (int)((num4 * 1247433552) ^ 0x7742BFBF);
					continue;
				case 10u:
				{
					int num8;
					int num9;
					if (num2 > 0)
					{
						num8 = 1453976000;
						num9 = 1453976000;
					}
					else
					{
						num8 = 944525048;
						num9 = 944525048;
					}
					num3 = num8 ^ ((int)num4 * -1045010703);
					continue;
				}
				case 9u:
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(410756457));
					num3 = -736152420;
					continue;
				case 6u:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(122, 3);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1030475813));
					defaultInterpolatedStringHandler.AppendFormatted(QualityName(quality));
					num3 = -61228931;
					continue;
				case 5u:
					defaultInterpolatedStringHandler2.AppendFormatted(QualityName(quality));
					num3 = (int)(num4 * 1558018920) ^ -744662606;
					continue;
				case 4u:
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_4<string>(-148474594));
					num3 = -625328235;
					continue;
				case 3u:
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(1360290281));
					num3 = -2077196582;
					continue;
				case 2u:
				{
					int num5;
					int num6;
					if (num <= 0)
					{
						num5 = 667238914;
						num6 = 667238914;
					}
					else
					{
						num5 = 859596103;
						num6 = 859596103;
					}
					num3 = num5 ^ (int)(num4 * 542204459);
					continue;
				}
				case 0u:
					break;
				case 1u:
					return defaultInterpolatedStringHandler2.ToStringAndClear();
				default:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(410756457));
					defaultInterpolatedStringHandler.AppendFormatted(num2);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-296504479));
					defaultInterpolatedStringHandler.AppendFormatted(num);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1840151950));
					return defaultInterpolatedStringHandler.ToStringAndClear();
				case 8u:
					return null;
				}
				break;
			}
		}
	}

	private static string Name((int Value, string Label)[] levels, int v)
	{
		int v2 = default;
		while (true)
		{
			int num = 657912325;
			while (true)
			{
				uint num2;
				string text;
				switch ((num2 = (uint)(num ^ 0x5CEDDCEC)) % 4)
				{
				case 3u:
					if (v2 >= 0)
					{
						num = ((int)num2 * -164461960) ^ 0x725E576;
						continue;
					}
					text = _003CModule_003E.smethod_5<string>(-293264232);
					goto IL_00b3;
				case 1u:
					v2 = v;
					num = (int)(num2 * 1203811476) ^ -1997138469;
					continue;
				case 0u:
					break;
				default:
					{
						text = levels.FirstOrDefault(((int Value, string Label) l) => l.Value == v2).Label;
						if (text == null)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-583438858));
							defaultInterpolatedStringHandler.AppendFormatted(v2);
							return defaultInterpolatedStringHandler.ToStringAndClear();
						}
						goto IL_00b3;
					}
					IL_00b3:
					return text;
				}
				break;
			}
		}
	}
}
