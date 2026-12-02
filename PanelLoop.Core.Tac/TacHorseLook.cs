using System;
using System.Collections.Generic;
using System.Linq;

namespace PanelLoop.Core.Tac;

public static class TacHorseLook
{
	public static readonly bool Measured = true;

	public const double Threshold = 0.9;

	public const double HalfLength = 0.0145;

	public static readonly (int X, int Y)[] Pointing = new (int, int)[4]
	{
		(0, -1),
		(0, 1),
		(-1, 0),
		(1, 0)
	};

	private static readonly (double A, double C)[] On;

	private static readonly (double A, double C)[] Off;

	private static readonly double[] Sizes;

	private const int Step = 3;

	private const int Bright = 185;

	private const int Dim = 150;

	public static bool Both(IReadOnlyList<bool> seen)
	{
		if (!seen[0])
		{
			goto IL_0018;
		}
		goto IL_007c;
		IL_0018:
		int num = 305185843;
		goto IL_0047;
		IL_0047:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x7F45397D)) % 6)
			{
			case 5u:
				break;
			case 2u:
			{
				int num3;
				int num4;
				if (!seen[1])
				{
					num3 = -2019944317;
					num4 = -2019944317;
				}
				else
				{
					num3 = -987735406;
					num4 = -987735406;
				}
				num = num3 ^ (int)(num2 * 851018987);
				continue;
			}
			case 1u:
				goto IL_007c;
			case 0u:
				return seen[3];
			case 3u:
				return true;
			default:
				return false;
			}
			break;
		}
		goto IL_0018;
		IL_007c:
		int num5;
		if (!seen[2])
		{
			num = 714957239;
			num5 = 714957239;
		}
		else
		{
			num = 200159056;
			num5 = 200159056;
		}
		goto IL_0047;
	}

	public static bool Any(IReadOnlyList<bool> seen)
	{
		return seen.Any((bool s) => s);
	}

	public static double Length(int width, int height, TacHudFamily family, double hud)
	{
		return 0.0145 * Math.Min(width, (double)height * 16.0 / 9.0) * hud * ((family == TacHudFamily.Standard) ? 1.36875 : 1.0);
	}

	public static int SearchRadius(double length)
	{
		return (int)Math.Ceiling(Math.Max(5.0, length * 1.2));
	}

	public static double Score(ReadOnlySpan<byte> bgra, int stride, int width, int height, double x, double y, double length, (int X, int Y) dir)
	{
		double num = -1.0;
		double num21 = default;
		double num4 = default;
		double num10 = default;
		int num8 = default;
		double num11 = default;
		int num13 = default;
		int num14 = default;
		double num5 = default;
		double[] sizes = default;
		int num22 = default;
		int num6 = default;
		double num12 = default;
		int num9 = default;
		while (true)
		{
			int num2 = -2070825563;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ -45336705)) % 36)
				{
				case 35u:
					num21 = num4;
					num10 = x + (double)num8;
					num2 = (int)((num3 * 112984682) ^ 0x38960163);
					continue;
				case 34u:
					num11 = y;
					num13 = -num14;
					num2 = ((int)num3 * -424283562) ^ 0x41E00710;
					continue;
				case 33u:
				{
					int num20;
					if (num8 <= num14)
					{
						num2 = -415956444;
						num20 = -415956444;
					}
					else
					{
						num2 = -1969081887;
						num20 = -1969081887;
					}
					continue;
				}
				case 32u:
					num21 = num5;
					num2 = (int)((num3 * 1043364383) ^ 0x21113ECE);
					continue;
				case 31u:
					num8 = -num14;
					num2 = -114236762;
					continue;
				case 30u:
					num14 = SearchRadius(length) / 3 * 3;
					sizes = Sizes;
					num22 = 0;
					num2 = ((int)num3 * -1028557843) ^ -342463222;
					continue;
				case 29u:
					num6 = -3;
					num2 = (int)((num3 * 412877435) ^ 0x74EAA0BD);
					continue;
				case 28u:
					num12 = sizes[num22];
					num2 = -797280911;
					continue;
				case 27u:
					num2 = (int)((num3 * 1650169862) ^ 0x219935F0);
					continue;
				case 26u:
					num21 = -1.0;
					num2 = (int)(num3 * 1418757830) ^ -1355854968;
					continue;
				case 25u:
					num6++;
					num2 = (int)((num3 * 1850759844) ^ 0x2AAE2D6E);
					continue;
				case 24u:
				{
					int num24;
					if (num9 <= 3)
					{
						num2 = -1811266703;
						num24 = -1811266703;
					}
					else
					{
						num2 = -190338350;
						num24 = -190338350;
					}
					continue;
				}
				case 23u:
				{
					int num16;
					int num17;
					if (num4 >= 1.0)
					{
						num16 = 1841198094;
						num17 = 1841198094;
					}
					else
					{
						num16 = 1776136872;
						num17 = 1776136872;
					}
					num2 = num16 ^ (int)(num3 * 651152401);
					continue;
				}
				case 22u:
					num2 = ((int)num3 * -892171194) ^ -474708821;
					continue;
				case 21u:
					num9++;
					num2 = -1162866169;
					continue;
				case 20u:
					num8 += 3;
					num2 = -114236762;
					continue;
				case 19u:
					num10 = x;
					num2 = ((int)num3 * -120164296) ^ -1226012887;
					continue;
				case 17u:
				{
					int num28;
					if (num5 > num21)
					{
						num2 = -635537425;
						num28 = -635537425;
					}
					else
					{
						num2 = -777302082;
						num28 = -777302082;
					}
					continue;
				}
				case 16u:
					num = num21;
					num2 = ((int)num3 * -543183341) ^ 0x22F85D43;
					continue;
				case 15u:
					num4 = At(bgra, stride, width, height, x + (double)num8, y + (double)num13, length * num12, dir);
					num2 = -1224346856;
					continue;
				case 14u:
					num13 += 3;
					num2 = ((int)num3 * -697478860) ^ 0x2D64DCB4;
					continue;
				case 12u:
				{
					int num27;
					if (num4 > num21)
					{
						num2 = -1070505112;
						num27 = -1070505112;
					}
					else
					{
						num2 = -1206328913;
						num27 = -1206328913;
					}
					continue;
				}
				case 11u:
					num2 = ((int)num3 * -1821819045) ^ -323045291;
					continue;
				case 10u:
				{
					int num25;
					int num26;
					if (num21 > num)
					{
						num25 = 774123935;
						num26 = 774123935;
					}
					else
					{
						num25 = 837093763;
						num26 = 837093763;
					}
					num2 = num25 ^ ((int)num3 * -1880336328);
					continue;
				}
				case 9u:
				{
					int num23;
					if (num22 < sizes.Length)
					{
						num2 = -1782360141;
						num23 = -1782360141;
					}
					else
					{
						num2 = -1617450810;
						num23 = -1617450810;
					}
					continue;
				}
				case 8u:
					num22++;
					num2 = -192620518;
					continue;
				case 6u:
					num11 = y + (double)num13;
					num2 = ((int)num3 * -1254321642) ^ -743979373;
					continue;
				case 5u:
				{
					int num18;
					int num19;
					if (num5 < 1.0)
					{
						num18 = -1341971495;
						num19 = -1341971495;
					}
					else
					{
						num18 = -819907736;
						num19 = -819907736;
					}
					num2 = num18 ^ (int)(num3 * 1269514403);
					continue;
				}
				case 4u:
					num9 = -3;
					num2 = -1936622899;
					continue;
				case 3u:
				{
					int num15;
					if (num13 <= num14)
					{
						num2 = -1592710408;
						num15 = -1592710408;
					}
					else
					{
						num2 = -1079630694;
						num15 = -1079630694;
					}
					continue;
				}
				case 2u:
					num5 = At(bgra, stride, width, height, num10 + (double)num9, num11 + (double)num6, length * num12, dir);
					num2 = -829717238;
					continue;
				case 1u:
				{
					int num7;
					if (num6 <= 3)
					{
						num2 = -1358559757;
						num7 = -1358559757;
					}
					else
					{
						num2 = -1316487935;
						num7 = -1316487935;
					}
					continue;
				}
				case 7u:
					break;
				case 0u:
					return num5;
				default:
					return num;
				case 18u:
					return num4;
				}
				break;
			}
		}
	}

	private static double At(ReadOnlySpan<byte> bgra, int stride, int w, int h, double cx, double cy, double len, (int X, int Y) dir)
	{
		int num = 0;
		int num10 = default;
		(double, double)[] array = default;
		int num7 = default;
		int num6 = default;
		int num15 = default;
		int num4 = default;
		double item3 = default;
		double item4 = default;
		int num5 = default;
		while (true)
		{
			int num2 = -1698666542;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ -81986455)) % 23)
				{
				case 22u:
					num2 = ((int)num3 * -2008002904) ^ -1079075364;
					continue;
				case 21u:
					num10++;
					num2 = -2009624421;
					continue;
				case 20u:
				{
					(double, double) tuple = array[num10];
					double item = tuple.Item1;
					double item2 = tuple.Item2;
					num7 = Light(bgra, stride, w, h, cx + (item * (double)dir.X - item2 * (double)dir.Y) * len, cy + (item * (double)dir.Y + item2 * (double)dir.X) * len);
					num2 = -1961760791;
					continue;
				}
				case 18u:
					num2 = ((int)num3 * -1660346399) ^ 0x6A5CD0AA;
					continue;
				case 17u:
				{
					num6++;
					int num18;
					int num19;
					if (num15 >= 185)
					{
						num18 = -699669891;
						num19 = -699669891;
					}
					else
					{
						num18 = -115966920;
						num19 = -115966920;
					}
					num2 = num18 ^ ((int)num3 * -1950542522);
					continue;
				}
				case 16u:
					num4++;
					num2 = (int)(num3 * 163961032) ^ -1608887916;
					continue;
				case 15u:
				{
					int num12;
					int num13;
					if (num7 < 150)
					{
						num12 = -765031473;
						num13 = -765031473;
					}
					else
					{
						num12 = -2133435718;
						num13 = -2133435718;
					}
					num2 = num12 ^ ((int)num3 * -1701815574);
					continue;
				}
				case 14u:
					num6 = 0;
					num2 = ((int)num3 * -94998103) ^ 0x137D3426;
					continue;
				case 13u:
					num++;
					num2 = ((int)num3 * -1370798740) ^ -758417897;
					continue;
				case 12u:
				{
					num15 = Light(bgra, stride, w, h, cx + (item3 * (double)dir.X - item4 * (double)dir.Y) * len, cy + (item3 * (double)dir.Y + item4 * (double)dir.X) * len);
					int num16;
					int num17;
					if (num15 >= 150)
					{
						num16 = 1012672099;
						num17 = 1012672099;
					}
					else
					{
						num16 = 930070028;
						num17 = 930070028;
					}
					num2 = num16 ^ ((int)num3 * -139524808);
					continue;
				}
				case 11u:
					num5++;
					num2 = (int)(num3 * 1146297469) ^ -812839412;
					continue;
				case 10u:
				{
					int num14;
					if (num10 >= array.Length)
					{
						num2 = -1498430655;
						num14 = -1498430655;
					}
					else
					{
						num2 = -525126322;
						num14 = -525126322;
					}
					continue;
				}
				case 9u:
					num10 = 0;
					num2 = ((int)num3 * -81516849) ^ -1735272346;
					continue;
				case 8u:
					array = Off;
					num2 = (int)(num3 * 1638888951) ^ -1755363680;
					continue;
				case 7u:
					num5 = 0;
					num2 = ((int)num3 * -2076539843) ^ 0x2A21B8B;
					continue;
				case 6u:
					num4 = 0;
					num2 = (int)(num3 * 1745519026) ^ -902940507;
					continue;
				case 5u:
					num10++;
					num2 = -494400596;
					continue;
				case 3u:
					array = On;
					num10 = 0;
					num2 = (int)(num3 * 733327979) ^ -958860628;
					continue;
				case 2u:
				{
					(double, double) tuple2 = array[num10];
					item3 = tuple2.Item1;
					item4 = tuple2.Item2;
					num2 = -2045867052;
					continue;
				}
				case 1u:
				{
					int num11;
					if (num10 < array.Length)
					{
						num2 = -1018619604;
						num11 = -1018619604;
					}
					else
					{
						num2 = -1754810268;
						num11 = -1754810268;
					}
					continue;
				}
				case 0u:
				{
					int num8;
					int num9;
					if (num7 < 185)
					{
						num8 = -2123836949;
						num9 = -2123836949;
					}
					else
					{
						num8 = -286291377;
						num9 = -286291377;
					}
					num2 = num8 ^ ((int)num3 * -1093020366);
					continue;
				}
				case 19u:
					break;
				default:
					return Math.Max((double)num / (double)On.Length - (double)num4 / (double)Off.Length, (double)num5 / (double)On.Length - (double)num6 / (double)Off.Length);
				}
				break;
			}
		}
	}

	internal static int Light(ReadOnlySpan<byte> bgra, int stride, int w, int h, double x, double y)
	{
		int num = (int)Math.Round(x);
		int num2 = (int)Math.Round(y);
		if (num >= 0)
		{
			int num14 = default;
			int num15 = default;
			int num9 = default;
			int num6 = default;
			int num5 = default;
			while (true)
			{
				int num3 = -567777977;
				while (true)
				{
					uint num4;
					switch ((num4 = (uint)(num3 ^ -828399717)) % 16)
					{
					case 15u:
						num14 = bgra[num15 + 2];
						num3 = (int)((num4 * 1147088308) ^ 0x30A7F24);
						continue;
					case 13u:
					{
						int num22;
						int num23;
						if (num < w)
						{
							num22 = -1741463413;
							num23 = -1741463413;
						}
						else
						{
							num22 = -1266264740;
							num23 = -1266264740;
						}
						num3 = num22 ^ ((int)num4 * -1191883014);
						continue;
					}
					case 12u:
					{
						int num18;
						int num19;
						if (num2 >= 0)
						{
							num18 = 149077330;
							num19 = 149077330;
						}
						else
						{
							num18 = 200732074;
							num19 = 200732074;
						}
						num3 = num18 ^ ((int)num4 * -956945865);
						continue;
					}
					case 11u:
						num9 = bgra[num15 + 1];
						num3 = ((int)num4 * -608644480) ^ -1153152252;
						continue;
					case 8u:
						num15 = num2 * stride + num * 4;
						num6 = bgra[num15];
						num3 = -1282973824;
						continue;
					case 7u:
					{
						int num10;
						int num11;
						if (num9 >= 150)
						{
							num10 = 1367181876;
							num11 = 1367181876;
						}
						else
						{
							num10 = 413849251;
							num11 = 413849251;
						}
						num3 = num10 ^ ((int)num4 * -980636609);
						continue;
					}
					case 6u:
					{
						int num12;
						int num13;
						if (num9 > 225)
						{
							num12 = 732246980;
							num13 = 732246980;
						}
						else
						{
							num12 = 451230245;
							num13 = 451230245;
						}
						num3 = num12 ^ (int)(num4 * 644252557);
						continue;
					}
					case 3u:
					{
						int num20;
						int num21;
						if (num14 < 225)
						{
							num20 = 171668297;
							num21 = 171668297;
						}
						else
						{
							num20 = 666692687;
							num21 = 666692687;
						}
						num3 = num20 ^ (int)(num4 * 28454961);
						continue;
					}
					case 2u:
					{
						int num16;
						int num17;
						if (num2 < h)
						{
							num16 = -1697145079;
							num17 = -1697145079;
						}
						else
						{
							num16 = -1090512284;
							num17 = -1090512284;
						}
						num3 = num16 ^ ((int)num4 * -1690985547);
						continue;
					}
					case 1u:
						break;
					case 0u:
					{
						int num7;
						int num8;
						if (num6 <= 90)
						{
							num7 = 1007197439;
							num8 = 1007197439;
						}
						else
						{
							num7 = 1829538506;
							num8 = 1829538506;
						}
						num3 = num7 ^ (int)(num4 * 1903922408);
						continue;
					}
					case 9u:
						goto end_IL_01e1;
					case 4u:
						return 255;
					case 10u:
						return 0;
					default:
						return num5;
					case 5u:
						goto end_IL_0234;
					}
					num5 = Math.Min(num14, Math.Min(num9, num6));
					int num24;
					if (Math.Max(num14, Math.Max(num9, num6)) - num5 > 55)
					{
						num3 = -1073119999;
						num24 = -1073119999;
					}
					else
					{
						num3 = -1660176363;
						num24 = -1660176363;
					}
					continue;
					end_IL_01e1:
					break;
				}
				continue;
				end_IL_0234:
				break;
			}
		}
		return 0;
	}

	static TacHorseLook()
	{
		while (true)
		{
			int num = 1290998872;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x36D4EB2F)) % 4)
				{
				case 3u:
					On = new (double, double)[17]
					{
						(-0.55, 0.0),
						(-0.3, 0.0),
						(-0.05, 0.0),
						(-0.55, 0.25),
						(-0.55, -0.25),
						(-0.15, 0.25),
						(-0.15, -0.25),
						(0.4, 0.0),
						(0.65, 0.0),
						(0.85, 0.0),
						(0.35, 0.45),
						(0.35, -0.45),
						(0.5, 0.3),
						(0.5, -0.3),
						(-0.965, 0.0),
						(-0.965, 0.25),
						(-0.965, -0.25)
					};
					num = ((int)num2 * -799839391) ^ -1349952927;
					continue;
				case 1u:
					Off = new (double, double)[15]
					{
						(-0.45, 0.75),
						(-0.45, -0.75),
						(-0.05, 0.7),
						(-0.05, -0.7),
						(0.1, 0.65),
						(0.1, -0.65),
						(1.3, 0.0),
						(0.75, 0.55),
						(0.75, -0.55),
						(-0.8, 0.0),
						(-0.8, 0.25),
						(-0.8, -0.25),
						(-1.35, 0.0),
						(0.0, 1.3),
						(0.0, -1.3)
					};
					num = (int)((num2 * 646174624) ^ 0x30D2A025);
					continue;
				case 0u:
					break;
				default:
					Sizes = new double[4] { 0.8, 0.9, 1.0, 1.15 };
					return;
				}
				break;
			}
		}
	}
}
