using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace PanelLoop.Core.Tac;

public static class TacKnockLook
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_1
	{
		public double s;

		internal bool _003CSizes_003Eb__1(double k)
		{
			return Math.Abs(k - s) > 0.01;
		}
	}

	public const double CentreX = 0.4975;

	public const double CentreY = 0.7205;

	public const double Reach = 0.0084;

	public const double StandardToSharp = 1.36875;

	public const double Threshold = 0.7;

	public const double Gap = 0.45;

	private static readonly (double X, double Y)[] OnX;

	private static readonly (double X, double Y)[] OffX;

	private static readonly (double X, double Y)[] BesideX;

	public const double SmallestFourK = 0.8;

	static TacKnockLook()
	{
		OffX = new (double, double)[8]
		{
			(0.6, 0.0),
			(-0.6, 0.0),
			(0.0, 0.6),
			(0.0, -0.6),
			(0.9, 0.0),
			(-0.9, 0.0),
			(0.0, 0.9),
			(0.0, -0.9)
		};
		while (true)
		{
			int num = 2135292833;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x3BCEA66)) % 3)
				{
				case 1u:
					goto IL_00fd;
				default:
					return;
				case 0u:
					break;
				case 2u:
					return;
				}
				break;
				IL_00fd:
				OnX = Strokes(out BesideX);
				num = ((int)num2 * -787560161) ^ 0x44BFA60E;
			}
		}
	}

	private static (double, double)[] Strokes(out (double, double)[] beside)
	{
		List<(double, double)> pts = new List<(double, double)>();
		List<(double, double)> side = default;
		while (true)
		{
			int num = 970179280;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x23BFFB3B)) % 4)
				{
				case 3u:
					side = new List<(double, double)>();
					num = ((int)num2 * -1091084720) ^ 0x3F00448F;
					continue;
				case 0u:
					smethod_0((X: -0.907, Y: -0.884), (X: 0.884, Y: 1.0), new double[6] { 0.08, 0.2, 0.32, 0.68, 0.8, 0.92 });
					smethod_0((X: 0.93, Y: -0.907), (X: 0.0, Y: 0.0), new double[4] { 0.1, 0.3, 0.5, 0.7 });
					smethod_0((X: -0.372, Y: 0.349), (X: -0.93, Y: 1.0), new double[4] { 0.1, 0.4, 0.7, 0.95 });
					beside = side.ToArray();
					num = (int)(num2 * 1337211156) ^ -13863606;
					continue;
				case 2u:
					break;
				default:
					return pts.ToArray();
				}
				break;
			}
		}
		void smethod_0((double X, double Y) a, (double X, double Y) b, params double[] at)
		{
			double num3 = b.X - a.X;
			double num10 = default;
			double num15 = default;
			double num11 = default;
			double num6 = default;
			double num8 = default;
			double num14 = default;
			int num9 = default;
			double num7 = default;
			double[] array = default;
			while (true)
			{
				int num4 = 1591894667;
				while (true)
				{
					uint num5;
					switch ((num5 = (uint)(num4 ^ 0x7E9D9A9B)) % 14)
					{
					case 13u:
						side.Add((num10 + num15, num11 + num6));
						side.Add((num10 - num15, num11 - num6));
						num4 = (int)((num5 * 961587406) ^ 0x75586A55);
						continue;
					case 10u:
						num10 = a.X + num3 * num8;
						num11 = a.Y + num14 * num8;
						num4 = (int)(num5 * 2069799496) ^ -179090909;
						continue;
					case 9u:
						num4 = (int)((num5 * 271518715) ^ 0x135F42AB);
						continue;
					case 8u:
						num9 = 0;
						num4 = (int)((num5 * 1617870214) ^ 0x220E6EF0);
						continue;
					case 7u:
						num7 = Math.Sqrt(num3 * num3 + num14 * num14);
						num15 = (0.0 - num14) / num7 * 0.45;
						num4 = ((int)num5 * -347591281) ^ -273029774;
						continue;
					case 6u:
						num14 = b.Y - a.Y;
						num4 = ((int)num5 * -1666474561) ^ 0x716D6338;
						continue;
					case 5u:
						array = at;
						num4 = ((int)num5 * -95291843) ^ 0x142A9AF4;
						continue;
					case 4u:
						num9++;
						num4 = 1946840078;
						continue;
					case 3u:
					{
						int num16;
						if (num9 < array.Length)
						{
							num4 = 1242764204;
							num16 = 1242764204;
						}
						else
						{
							num4 = 1867691922;
							num16 = 1867691922;
						}
						continue;
					}
					case 2u:
					{
						pts.Add((num10, num11));
						int num12;
						int num13;
						if (!(num10 * num10 + num11 * num11 >= 0.2025))
						{
							num12 = 321229535;
							num13 = 321229535;
						}
						else
						{
							num12 = 144054060;
							num13 = 144054060;
						}
						num4 = num12 ^ (int)(num5 * 1099567589);
						continue;
					}
					case 1u:
						num8 = array[num9];
						num4 = 372217811;
						continue;
					case 0u:
						num6 = num3 / num7 * 0.45;
						num4 = ((int)num5 * -1406049355) ^ -836977254;
						continue;
					default:
						return;
					case 12u:
						break;
					case 11u:
						return;
					}
					break;
				}
			}
		}
	}

	public static (double X, double Y, double Reach) Expected(int width, int height, TacHudFamily family, double hud)
	{
		double num = hud * ((family == TacHudFamily.Standard) ? 1.36875 : 1.0);
		double num4 = default;
		double num5 = default;
		while (true)
		{
			int num2 = -1506976390;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ -795785232)) % 4)
				{
				case 2u:
					num4 = Math.Min(width, (double)height * 16.0 / 9.0);
					num2 = ((int)num3 * -429764878) ^ 0x8776F85;
					continue;
				case 1u:
					num5 = num4 * 9.0 / 16.0;
					num2 = (int)(num3 * 1511443981) ^ -1645910527;
					continue;
				case 3u:
					break;
				default:
					return (X: (double)width / 2.0 + -0.0025000000000000022 * num4 * num, Y: (double)height - 0.27949999999999997 * num5 * num, Reach: 0.0084 * num4 * num);
				}
				break;
			}
		}
	}

	public static int SearchRadius(double reach)
	{
		return (int)Math.Ceiling(Math.Max(4.0, reach * 0.6));
	}

	public static double[] Sizes(TacScalePreset picture, double hud)
	{
		List<double> list = default;
		_003C_003Ec__DisplayClass14_1 obj = default;
		int num3 = default;
		while (true)
		{
			int num = 169323939;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7A6FE820)) % 11)
				{
				case 9u:
				{
					int num6;
					int num7;
					if (picture != TacScalePreset.P4K)
					{
						num6 = 1221443157;
						num7 = 1221443157;
					}
					else
					{
						num6 = 2074596593;
						num7 = 2074596593;
					}
					num = num6 ^ (int)(num2 * 943083325);
					continue;
				}
				case 8u:
					list.Add(obj.s);
					num = ((int)num2 * -1460776080) ^ 0x576E716D;
					continue;
				case 7u:
					list = new List<double> { hud };
					num3 = 0;
					num = 1114676818;
					continue;
				case 6u:
					num = ((int)num2 * -1629444635) ^ -1834410551;
					continue;
				case 5u:
				{
					obj.s = Math.Round(1.0 - 0.025 * (double)num3, 3);
					int num8;
					int num9;
					if (!(obj.s >= 0.7999999990000001))
					{
						num8 = -1258706198;
						num9 = -1258706198;
					}
					else
					{
						num8 = -1884475353;
						num9 = -1884475353;
					}
					num = num8 ^ (int)(num2 * 1444774707);
					continue;
				}
				case 4u:
					obj = new _003C_003Ec__DisplayClass14_1();
					num = 962925821;
					continue;
				case 2u:
				{
					int num4;
					int num5;
					if (!list.All(obj._003CSizes_003Eb__1))
					{
						num4 = 1029217085;
						num5 = 1029217085;
					}
					else
					{
						num4 = 218971491;
						num5 = 218971491;
					}
					num = num4 ^ (int)(num2 * 598176916);
					continue;
				}
				case 0u:
					num3++;
					num = 1655243615;
					continue;
				case 10u:
					break;
				case 1u:
					return new double[1] { hud };
				default:
					return list.OrderBy((double s) => Math.Abs(s - hud)).ToArray();
				}
				break;
			}
		}
	}

	public static double Score(ReadOnlySpan<byte> bgra, int stride, int width, int height, double x, double y, double reach)
	{
		double num = -1.0;
		int num2 = SearchRadius(reach);
		double[] array = new double[3] { 0.9, 1.0, 1.1 };
		double num5 = default;
		int num10 = default;
		int num6 = default;
		int num7 = default;
		double num9 = default;
		while (true)
		{
			int num3 = -675360361;
			while (true)
			{
				uint num4;
				switch ((num4 = (uint)(num3 ^ -2037028151)) % 17)
				{
				case 15u:
				{
					int num13;
					int num14;
					if (num5 > num)
					{
						num13 = -843079533;
						num14 = -843079533;
					}
					else
					{
						num13 = -1472766839;
						num14 = -1472766839;
					}
					num3 = num13 ^ (int)(num4 * 274433613);
					continue;
				}
				case 14u:
					num10 = 0;
					num3 = ((int)num4 * -1584679503) ^ 0x82AF7C2;
					continue;
				case 13u:
					num3 = ((int)num4 * -999505427) ^ 0x2E9CDB7D;
					continue;
				case 12u:
					num6 = -num2;
					num3 = (int)((num4 * 1690248324) ^ 0x2E2B27CA);
					continue;
				case 11u:
					num5 = At(bgra, stride, width, height, x + (double)num7, y + (double)num6, reach * num9);
					num3 = -1074028825;
					continue;
				case 10u:
					num9 = array[num10];
					num3 = -1263881136;
					continue;
				case 8u:
					num10++;
					num3 = ((int)num4 * -1463751219) ^ 0x5720F4EC;
					continue;
				case 7u:
				{
					int num12;
					if (num10 < array.Length)
					{
						num3 = -875065868;
						num12 = -875065868;
					}
					else
					{
						num3 = -179031224;
						num12 = -179031224;
					}
					continue;
				}
				case 6u:
				{
					int num11;
					if (num7 <= num2)
					{
						num3 = -1781179883;
						num11 = -1781179883;
					}
					else
					{
						num3 = -1066914852;
						num11 = -1066914852;
					}
					continue;
				}
				case 5u:
					num3 = (int)((num4 * 494724378) ^ 0x4616B55A);
					continue;
				case 4u:
					num7++;
					num3 = -165638958;
					continue;
				case 3u:
				{
					int num8;
					if (num6 > num2)
					{
						num3 = -979406995;
						num8 = -979406995;
					}
					else
					{
						num3 = -655203681;
						num8 = -655203681;
					}
					continue;
				}
				case 2u:
					num7 = -num2;
					num3 = -1926441406;
					continue;
				case 1u:
					num6++;
					num3 = (int)((num4 * 862533667) ^ 0x693110F1);
					continue;
				case 0u:
					num = num5;
					num3 = ((int)num4 * -298862300) ^ 0x1C9982EF;
					continue;
				case 9u:
					break;
				default:
					return num;
				}
				break;
			}
		}
	}

	private static double At(ReadOnlySpan<byte> bgra, int stride, int w, int h, double cx, double cy, double reach)
	{
		int num = 0;
		int num6 = default;
		(double, double)[] array = default;
		int num4 = default;
		int num5 = default;
		double item5 = default;
		double item6 = default;
		double item = default;
		double item2 = default;
		double item3 = default;
		double item4 = default;
		while (true)
		{
			int num2 = -540562113;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ -418822019)) % 27)
				{
				case 25u:
					num2 = ((int)num3 * -491035341) ^ -10996045;
					continue;
				case 24u:
				{
					int num10;
					if (num6 < array.Length)
					{
						num2 = -117910549;
						num10 = -117910549;
					}
					else
					{
						num2 = -1977470989;
						num10 = -1977470989;
					}
					continue;
				}
				case 23u:
					num4 = 0;
					num5 = 0;
					array = OnX;
					num6 = 0;
					num2 = ((int)num3 * -1143319461) ^ 0x41E17D4F;
					continue;
				case 22u:
					array = BesideX;
					num2 = (int)((num3 * 1330749116) ^ 0x6990CCC7);
					continue;
				case 21u:
					num6++;
					num2 = -63771633;
					continue;
				case 20u:
				{
					(double, double) tuple3 = array[num6];
					item5 = tuple3.Item1;
					item6 = tuple3.Item2;
					num2 = -1978514969;
					continue;
				}
				case 18u:
					num2 = ((int)num3 * -850555645) ^ -1918127928;
					continue;
				case 17u:
					num6 = 0;
					num2 = (int)((num3 * 599003243) ^ 0x6E223674);
					continue;
				case 16u:
					num6++;
					num2 = -737306730;
					continue;
				case 15u:
					num2 = (int)((num3 * 335650220) ^ 0x5504A19E);
					continue;
				case 14u:
					num4++;
					num2 = ((int)num3 * -1416641119) ^ 0x24184153;
					continue;
				case 13u:
				{
					int num11;
					if (num6 < array.Length)
					{
						num2 = -923913618;
						num11 = -923913618;
					}
					else
					{
						num2 = -333381662;
						num11 = -333381662;
					}
					continue;
				}
				case 12u:
				{
					int num16;
					int num17;
					if (!White(bgra, stride, w, h, cx + item * reach, cy + item2 * reach))
					{
						num16 = 528465099;
						num17 = 528465099;
					}
					else
					{
						num16 = 1953962981;
						num17 = 1953962981;
					}
					num2 = num16 ^ (int)(num3 * 819352726);
					continue;
				}
				case 11u:
				{
					int num14;
					int num15;
					if (White(bgra, stride, w, h, cx + item5 * reach, cy + item6 * reach))
					{
						num14 = -1430295684;
						num15 = -1430295684;
					}
					else
					{
						num14 = -1765759749;
						num15 = -1765759749;
					}
					num2 = num14 ^ (int)(num3 * 864148439);
					continue;
				}
				case 10u:
				{
					int num12;
					int num13;
					if (num < OnX.Length * 3 / 4)
					{
						num12 = -575798588;
						num13 = -575798588;
					}
					else
					{
						num12 = -1440587258;
						num13 = -1440587258;
					}
					num2 = num12 ^ (int)(num3 * 1961693686);
					continue;
				}
				case 9u:
					array = OffX;
					num2 = -1823541616;
					continue;
				case 8u:
				{
					int num8;
					int num9;
					if (White(bgra, stride, w, h, cx + item3 * reach, cy + item4 * reach))
					{
						num8 = 1819430056;
						num9 = 1819430056;
					}
					else
					{
						num8 = 947360538;
						num9 = 947360538;
					}
					num2 = num8 ^ (int)(num3 * 180801889);
					continue;
				}
				case 7u:
					num5++;
					num2 = (int)((num3 * 1331118338) ^ 0x147E9B03);
					continue;
				case 5u:
					num++;
					num2 = ((int)num3 * -208007261) ^ -236175641;
					continue;
				case 4u:
				{
					(double, double) tuple2 = array[num6];
					item3 = tuple2.Item1;
					item4 = tuple2.Item2;
					num2 = -1063985564;
					continue;
				}
				case 3u:
					num6 = 0;
					num2 = (int)((num3 * 433385900) ^ 0x44ACA51);
					continue;
				case 2u:
					num6++;
					num2 = -2132271868;
					continue;
				case 1u:
				{
					(double, double) tuple = array[num6];
					item = tuple.Item1;
					item2 = tuple.Item2;
					num2 = -625550415;
					continue;
				}
				case 0u:
				{
					int num7;
					if (num6 < array.Length)
					{
						num2 = -799349089;
						num7 = -799349089;
					}
					else
					{
						num2 = -784429355;
						num7 = -784429355;
					}
					continue;
				}
				case 26u:
					break;
				case 6u:
					return (double)num / (double)OnX.Length - 1.0;
				default:
					return (double)num / (double)OnX.Length - Math.Max((double)num4 / (double)OffX.Length, (double)num5 / (double)BesideX.Length);
				}
				break;
			}
		}
	}

	private static bool White(ReadOnlySpan<byte> bgra, int stride, int w, int h, double fx, double fy)
	{
		int num = (int)Math.Round(fx);
		int num2 = (int)Math.Round(fy);
		int num3 = num2 - 1;
		int num6 = default;
		int num10 = default;
		int num11 = default;
		int val2 = default;
		int val3 = default;
		int num12 = default;
		while (true)
		{
			int num4 = 1086449707;
			while (true)
			{
				uint num5;
				switch ((num5 = (uint)(num4 ^ 0x48EC78DA)) % 18)
				{
				case 17u:
					num6 = num - 1;
					num4 = (int)((num5 * 1269627161) ^ 0x6B284D9F);
					continue;
				case 16u:
					num4 = ((int)num5 * -1175195815) ^ -2102042144;
					continue;
				case 15u:
					num4 = ((int)num5 * -1167652555) ^ -1050767657;
					continue;
				case 14u:
				{
					int num20;
					if (num6 < 0)
					{
						num4 = 308588758;
						num20 = 308588758;
					}
					else
					{
						num4 = 2111080875;
						num20 = 2111080875;
					}
					continue;
				}
				case 11u:
					num10 = num3 * stride + num6 * 4;
					num4 = ((int)num5 * -424116797) ^ -744111519;
					continue;
				case 10u:
				{
					byte val = bgra[num10 + 2];
					num11 = Math.Min(val, Math.Min(val2, val3));
					num12 = Math.Max(val, Math.Max(val2, val3));
					int num13;
					int num14;
					if (num11 >= 185)
					{
						num13 = 1450402672;
						num14 = 1450402672;
					}
					else
					{
						num13 = 135589408;
						num14 = 135589408;
					}
					num4 = num13 ^ ((int)num5 * -1957501385);
					continue;
				}
				case 8u:
					val3 = bgra[num10];
					val2 = bgra[num10 + 1];
					num4 = (int)(num5 * 86151977) ^ -370756556;
					continue;
				case 7u:
				{
					int num17;
					int num18;
					if (num3 >= h)
					{
						num17 = -1916360511;
						num18 = -1916360511;
					}
					else
					{
						num17 = -1610132437;
						num18 = -1610132437;
					}
					num4 = num17 ^ ((int)num5 * -1508768806);
					continue;
				}
				case 6u:
				{
					int num9;
					if (num3 <= num2 + 1)
					{
						num4 = 304691501;
						num9 = 304691501;
					}
					else
					{
						num4 = 253248926;
						num9 = 253248926;
					}
					continue;
				}
				case 5u:
				{
					int num21;
					if (num3 >= 0)
					{
						num4 = 435403257;
						num21 = 435403257;
					}
					else
					{
						num4 = 923093007;
						num21 = 923093007;
					}
					continue;
				}
				case 4u:
				{
					int num19;
					if (num6 <= num + 1)
					{
						num4 = 417174444;
						num19 = 417174444;
					}
					else
					{
						num4 = 923093007;
						num19 = 923093007;
					}
					continue;
				}
				case 3u:
					num3++;
					num4 = 1998648370;
					continue;
				case 2u:
				{
					int num15;
					int num16;
					if (num12 - num11 > 55)
					{
						num15 = 1315706478;
						num16 = 1315706478;
					}
					else
					{
						num15 = 1896303509;
						num16 = 1896303509;
					}
					num4 = num15 ^ (int)(num5 * 1549947138);
					continue;
				}
				case 1u:
				{
					int num7;
					int num8;
					if (num6 >= w)
					{
						num7 = -1431887156;
						num8 = -1431887156;
					}
					else
					{
						num7 = -2113719163;
						num8 = -2113719163;
					}
					num4 = num7 ^ ((int)num5 * -1112308038);
					continue;
				}
				case 0u:
					num6++;
					num4 = 1685827058;
					continue;
				case 9u:
					break;
				default:
					return false;
				case 13u:
					return true;
				}
				break;
			}
		}
	}
}
