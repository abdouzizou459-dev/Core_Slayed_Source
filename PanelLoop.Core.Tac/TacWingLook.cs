using System;

namespace PanelLoop.Core.Tac;

public static class TacWingLook
{
	public const double Threshold = 0.9;

	private static readonly (double A, double C)[][] On = new (double, double)[2][]
	{
		new (double, double)[26]
		{
			(-0.02, -0.86),
			(0.82, 0.34),
			(-1.46, -0.74),
			(-0.62, 0.34),
			(1.42, -0.62),
			(-0.98, -0.26),
			(1.06, -0.26),
			(-1.34, -0.38),
			(0.7, -0.02),
			(-0.62, -0.02),
			(-0.98, 0.1),
			(0.46, 0.34),
			(1.3, -0.38),
			(0.94, 0.1),
			(-0.02, -0.62),
			(-1.34, -0.62),
			(-1.22, -0.5),
			(-1.22, -0.26),
			(-0.14, -0.74),
			(0.1, -0.74),
			(-1.1, -0.38),
			(-0.86, -0.14),
			(0.82, -0.14),
			(-0.74, 0.1),
			(0.58, 0.1),
			(-0.86, 0.22)
		},
		new (double, double)[26]
		{
			(-1.58, -0.62),
			(1.54, -0.62),
			(-0.02, 0.34),
			(-0.98, 0.22),
			(0.94, 0.22),
			(-0.02, -0.26),
			(-1.22, -0.26),
			(1.18, -0.26),
			(-0.86, -0.14),
			(0.82, -0.14),
			(-0.62, 0.22),
			(0.58, 0.22),
			(-1.34, -0.5),
			(1.3, -0.5),
			(-1.1, -0.02),
			(1.06, -0.02),
			(-0.02, -0.02),
			(-0.98, -0.26),
			(0.94, -0.26),
			(-0.74, -0.02),
			(0.7, -0.02),
			(-0.86, 0.1),
			(0.82, 0.1),
			(-1.46, -0.62),
			(1.42, -0.62),
			(-1.22, -0.02)
		}
	};

	private static readonly (double A, double C)[][] Off = new (double, double)[2][]
	{
		new (double, double)[26]
		{
			(-0.26, -1.1),
			(1.06, 0.58),
			(-0.98, 0.58),
			(0.7, -0.5),
			(-1.22, -0.98),
			(-0.26, -0.14),
			(0.34, 0.7),
			(-0.38, 0.7),
			(0.34, -0.98),
			(-0.74, -0.5),
			(0.22, 0.1),
			(-0.5, -0.86),
			(-0.98, -0.74),
			(1.3, 0.34),
			(-0.5, -0.38),
			(-0.5, -0.62),
			(-0.26, -0.38),
			(-0.26, 0.1),
			(-0.38, -0.98),
			(-1.1, -0.86),
			(0.46, -0.86),
			(-0.86, -0.62),
			(-0.38, -0.26),
			(1.18, 0.46),
			(-0.38, -0.86),
			(-0.5, -0.74)
		},
		new (double, double)[26]
		{
			(-1.34, -0.98),
			(1.42, 0.22),
			(-0.5, 0.58),
			(0.34, -0.38),
			(1.3, -0.98),
			(-1.46, 0.22),
			(0.46, 0.58),
			(-0.62, -0.38),
			(0.82, -0.62),
			(-1.1, 0.58),
			(1.06, 0.58),
			(-0.02, 0.7),
			(-0.98, -0.62),
			(-0.26, -0.5),
			(1.06, -0.74),
			(-0.38, -0.26),
			(0.58, -0.38),
			(-0.26, 0.58),
			(0.22, 0.58),
			(-1.22, -0.86),
			(-1.34, 0.34),
			(1.3, 0.34),
			(-1.22, 0.46),
			(-1.1, -0.74),
			(-0.86, -0.5),
			(0.7, -0.5)
		}
	};

	public const double Reach = 1.7;

	private static readonly double[] Sizes = new double[4] { 0.8, 0.9, 1.0, 1.15 };

	private const int Step = 3;

	private const int Bright = 185;

	private const int Dim = 150;

	public static bool Both(bool ascend, bool descend)
	{
		return ascend & descend;
	}

	public static bool Any(bool ascend, bool descend)
	{
		return ascend | descend;
	}

	public static double Score(ReadOnlySpan<byte> bgra, int stride, int width, int height, double x, double y, double length, int which)
	{
		double num = -1.0;
		int num2 = TacHorseLook.SearchRadius(length) / 3 * 3;
		int num18 = default;
		double num16 = default;
		double[] sizes = default;
		int num17 = default;
		double num10 = default;
		double num13 = default;
		double num14 = default;
		double num6 = default;
		double num5 = default;
		int num8 = default;
		int num7 = default;
		int num22 = default;
		while (true)
		{
			int num3 = 47726336;
			while (true)
			{
				uint num4;
				switch ((num4 = (uint)(num3 ^ 0x6919DC36)) % 32)
				{
				case 30u:
				{
					int num25;
					if (num18 <= 3)
					{
						num3 = 98483270;
						num25 = 98483270;
					}
					else
					{
						num3 = 909092027;
						num25 = 909092027;
					}
					continue;
				}
				case 29u:
					num16 = sizes[num17];
					num10 = -1.0;
					num13 = x;
					num14 = y;
					num3 = 268332119;
					continue;
				case 28u:
					num3 = (int)(num4 * 1195073521) ^ -54940812;
					continue;
				case 27u:
				{
					int num12;
					if (num6 <= num10)
					{
						num3 = 806993153;
						num12 = 806993153;
					}
					else
					{
						num3 = 1236286005;
						num12 = 1236286005;
					}
					continue;
				}
				case 26u:
					num18 = -3;
					num3 = 1865918794;
					continue;
				case 25u:
					num17 = 0;
					num3 = (int)((num4 * 113024646) ^ 0x6B593733);
					continue;
				case 24u:
					num10 = num5;
					num3 = ((int)num4 * -1795320560) ^ -1960891004;
					continue;
				case 23u:
					num8 += 3;
					num3 = 1778183540;
					continue;
				case 22u:
					sizes = Sizes;
					num3 = ((int)num4 * -1645142487) ^ -261779351;
					continue;
				case 21u:
				{
					num6 = At(bgra, stride, width, height, x + (double)num8, y + (double)num7, length * num16, which);
					int num21;
					if (num6 >= 1.0)
					{
						num3 = 1308150911;
						num21 = 1308150911;
					}
					else
					{
						num3 = 1160505581;
						num21 = 1160505581;
					}
					continue;
				}
				case 20u:
					num7 += 3;
					num3 = (int)((num4 * 1932839896) ^ 0x7EB094D2);
					continue;
				case 19u:
					num3 = (int)(num4 * 49171680) ^ -1911275303;
					continue;
				case 18u:
					num18++;
					num3 = 2052077256;
					continue;
				case 17u:
				{
					int num11;
					if (num5 <= num10)
					{
						num3 = 1865107972;
						num11 = 1865107972;
					}
					else
					{
						num3 = 355802318;
						num11 = 355802318;
					}
					continue;
				}
				case 16u:
					num5 = At(bgra, stride, width, height, num13 + (double)num18, num14 + (double)num22, length * num16, which);
					num3 = 2120279408;
					continue;
				case 15u:
				{
					int num27;
					if (num17 < sizes.Length)
					{
						num3 = 2108111179;
						num27 = 2108111179;
					}
					else
					{
						num3 = 1115481398;
						num27 = 1115481398;
					}
					continue;
				}
				case 14u:
				{
					int num26;
					if (num22 <= 3)
					{
						num3 = 1298344940;
						num26 = 1298344940;
					}
					else
					{
						num3 = 1320106650;
						num26 = 1320106650;
					}
					continue;
				}
				case 13u:
					num22++;
					num3 = ((int)num4 * -1529516622) ^ 0x3D43DCF2;
					continue;
				case 12u:
				{
					int num23;
					int num24;
					if (num10 <= num)
					{
						num23 = 1728921951;
						num24 = 1728921951;
					}
					else
					{
						num23 = 526750866;
						num24 = 526750866;
					}
					num3 = num23 ^ ((int)num4 * -1997402607);
					continue;
				}
				case 11u:
					num22 = -3;
					num3 = (int)((num4 * 1162945139) ^ 0x2761D729);
					continue;
				case 8u:
					num = num10;
					num3 = ((int)num4 * -893696962) ^ 0x73E85643;
					continue;
				case 7u:
					num8 = -num2;
					num3 = 1778183540;
					continue;
				case 6u:
				{
					int num19;
					int num20;
					if (num5 < 1.0)
					{
						num19 = 11870485;
						num20 = 11870485;
					}
					else
					{
						num19 = 904241838;
						num20 = 904241838;
					}
					num3 = num19 ^ ((int)num4 * -1811841949);
					continue;
				}
				case 5u:
					num17++;
					num3 = 1156353145;
					continue;
				case 4u:
				{
					int num15;
					if (num7 > num2)
					{
						num3 = 727164573;
						num15 = 727164573;
					}
					else
					{
						num3 = 641199089;
						num15 = 641199089;
					}
					continue;
				}
				case 3u:
					num10 = num6;
					num13 = x + (double)num8;
					num14 = y + (double)num7;
					num3 = (int)(num4 * 963377624) ^ -1370865527;
					continue;
				case 2u:
				{
					int num9;
					if (num8 > num2)
					{
						num3 = 340131970;
						num9 = 340131970;
					}
					else
					{
						num3 = 1600393859;
						num9 = 1600393859;
					}
					continue;
				}
				case 1u:
					num7 = -num2;
					num3 = (int)(num4 * 1714385427) ^ -733467135;
					continue;
				case 31u:
					break;
				default:
					return num;
				case 9u:
					return num6;
				case 10u:
					return num5;
				}
				break;
			}
		}
	}

	private static double At(ReadOnlySpan<byte> bgra, int stride, int w, int h, double cx, double cy, double len, int which)
	{
		int num = 0;
		(double, double)[] array = default;
		int num7 = default;
		int num5 = default;
		int num9 = default;
		int num13 = default;
		int num6 = default;
		int num4 = default;
		while (true)
		{
			int num2 = -650395548;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ -1247052927)) % 21)
				{
				case 20u:
					num2 = (int)(num3 * 702937526) ^ -1917278284;
					continue;
				case 19u:
					array = On[which];
					num7 = 0;
					num2 = (int)((num3 * 844035628) ^ 0xD440D6);
					continue;
				case 18u:
				{
					num5++;
					int num17;
					int num18;
					if (num9 >= 185)
					{
						num17 = -289567508;
						num18 = -289567508;
					}
					else
					{
						num17 = -256108100;
						num18 = -256108100;
					}
					num2 = num17 ^ (int)(num3 * 846123625);
					continue;
				}
				case 17u:
				{
					(double, double) tuple2 = array[num7];
					double item3 = tuple2.Item1;
					double item4 = tuple2.Item2;
					num13 = TacHorseLook.Light(bgra, stride, w, h, cx + item3 * len, cy + item4 * len);
					int num14;
					if (num13 >= 150)
					{
						num2 = -747332837;
						num14 = -747332837;
					}
					else
					{
						num2 = -1977361854;
						num14 = -1977361854;
					}
					continue;
				}
				case 16u:
					num6++;
					num2 = ((int)num3 * -1414105484) ^ -2031630997;
					continue;
				case 14u:
					num7 = 0;
					num2 = (int)((num3 * 810193863) ^ 0x1F2F2F8C);
					continue;
				case 13u:
					num4++;
					num2 = ((int)num3 * -2100503496) ^ -2024572414;
					continue;
				case 12u:
					num7++;
					num2 = -2066223880;
					continue;
				case 11u:
				{
					(double, double) tuple = array[num7];
					double item = tuple.Item1;
					double item2 = tuple.Item2;
					num9 = TacHorseLook.Light(bgra, stride, w, h, cx + item * len, cy + item2 * len);
					num2 = -102379938;
					continue;
				}
				case 10u:
				{
					int num15;
					int num16;
					if (num13 < 185)
					{
						num15 = 1725432602;
						num16 = 1725432602;
					}
					else
					{
						num15 = 860405601;
						num16 = 860405601;
					}
					num2 = num15 ^ ((int)num3 * -1856330772);
					continue;
				}
				case 9u:
					num6 = 0;
					num2 = ((int)num3 * -556493506) ^ -196318896;
					continue;
				case 8u:
					num5 = 0;
					num2 = ((int)num3 * -1070437500) ^ 0x475D8845;
					continue;
				case 7u:
				{
					int num12;
					if (num7 < array.Length)
					{
						num2 = -427391722;
						num12 = -427391722;
					}
					else
					{
						num2 = -1923158390;
						num12 = -1923158390;
					}
					continue;
				}
				case 6u:
					num4 = 0;
					num2 = (int)(num3 * 1918402491) ^ -452483330;
					continue;
				case 4u:
					array = Off[which];
					num2 = (int)((num3 * 932582571) ^ 0x3709963C);
					continue;
				case 3u:
				{
					int num10;
					int num11;
					if (num9 < 150)
					{
						num10 = -656012743;
						num11 = -656012743;
					}
					else
					{
						num10 = -1075565892;
						num11 = -1075565892;
					}
					num2 = num10 ^ (int)(num3 * 1513430518);
					continue;
				}
				case 2u:
				{
					int num8;
					if (num7 >= array.Length)
					{
						num2 = -1941468355;
						num8 = -1941468355;
					}
					else
					{
						num2 = -388957835;
						num8 = -388957835;
					}
					continue;
				}
				case 1u:
					num++;
					num2 = ((int)num3 * -1435474746) ^ -1814209985;
					continue;
				case 0u:
					num7++;
					num2 = -1344689902;
					continue;
				case 15u:
					break;
				default:
					return Math.Max((double)num / (double)On[which].Length - (double)num4 / (double)Off[which].Length, (double)num5 / (double)On[which].Length - (double)num6 / (double)Off[which].Length);
				}
				break;
			}
		}
	}
}
