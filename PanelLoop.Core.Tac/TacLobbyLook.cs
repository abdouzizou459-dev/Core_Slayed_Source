using System;

namespace PanelLoop.Core.Tac;

public static class TacLobbyLook
{
	public const double RegionWidth = 0.36;

	public const double RegionHeight = 0.42;

	public static (int X, int Y, int W, int H) Region(int left, int top, int width, int height)
	{
		double num = Math.Min(width, (double)height * 16.0 / 9.0);
		double num2 = Math.Min(height, (double)width * 9.0 / 16.0);
		int item = Math.Min(width, (int)Math.Ceiling(num * 0.36));
		int num3 = Math.Min(height, (int)Math.Ceiling(num2 * 0.42));
		return (X: left, Y: top + height - num3, W: item, H: num3);
	}

	private static bool Yellow(int r, int g, int b)
	{
		if (r >= 225)
		{
			while (true)
			{
				int num = 584012667;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x7863061E)) % 5)
					{
					case 3u:
					{
						int num5;
						int num6;
						if (g >= 150)
						{
							num5 = -942790258;
							num6 = -942790258;
						}
						else
						{
							num5 = -389098093;
							num6 = -389098093;
						}
						num = num5 ^ ((int)num2 * -1812947892);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if (b > 110)
						{
							num3 = -417252753;
							num4 = -417252753;
						}
						else
						{
							num3 = -444127430;
							num4 = -444127430;
						}
						num = num3 ^ (int)(num2 * 502706048);
						continue;
					}
					case 0u:
						break;
					case 2u:
						return r - b >= 140;
					default:
						goto end_IL_007f;
					}
					break;
				}
				continue;
				end_IL_007f:
				break;
			}
		}
		return false;
	}

	public static bool Start(ReadOnlySpan<byte> bgra, int stride, int w, int h, int viewWidth, int viewHeight)
	{
		if (w > 0)
		{
			int num7 = default;
			int num6 = default;
			int[] right = default;
			int num5 = default;
			(int, int, int) tuple = default;
			int gap = default;
			ref int reference = default;
			int num17 = default;
			int[] left = default;
			double num4 = default;
			double num16 = default;
			double minH = default;
			double maxH = default;
			double[] fill = default;
			double minW = default;
			double maxW = default;
			int num18 = default;
			int item = default;
			int num3 = default;
			while (true)
			{
				int num = -111972534;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1798975936)) % 36)
					{
					case 35u:
						num = (int)((num2 * 515507427) ^ 0x109340DF);
						continue;
					case 34u:
						num7++;
						num = -90194220;
						continue;
					case 33u:
						num7 = num6 - 1;
						num = -1663488918;
						continue;
					case 32u:
					{
						int num10;
						int num11;
						if (bgra.Length >= (h - 1) * stride + w * 4)
						{
							num10 = -58915570;
							num11 = -58915570;
						}
						else
						{
							num10 = -1002386441;
							num11 = -1002386441;
						}
						num = num10 ^ (int)(num2 * 1643627906);
						continue;
					}
					case 31u:
					{
						ref int reference2 = ref right[num5];
						tuple = Longest(bgra, stride, w, num5 * 2, gap, 2);
						reference = tuple.Item1;
						reference2 = tuple.Item2;
						num = ((int)num2 * -849713067) ^ -266753303;
						continue;
					}
					case 30u:
						num = ((int)num2 * -713563454) ^ 0x520F7F38;
						continue;
					case 27u:
						num17 = (h + 2 - 1) / 2;
						left = new int[num17];
						num = ((int)num2 * -1825495650) ^ -1981792642;
						continue;
					case 26u:
						num4 = Math.Min(viewWidth, (double)viewHeight * 16.0 / 9.0);
						num16 = Math.Min(viewHeight, (double)viewWidth * 9.0 / 16.0);
						num = -2130643091;
						continue;
					case 25u:
					{
						int num19;
						int num20;
						if (stride >= w * 4)
						{
							num19 = -580720453;
							num20 = -580720453;
						}
						else
						{
							num19 = -538340108;
							num20 = -538340108;
						}
						num = num19 ^ ((int)num2 * -2023002697);
						continue;
					}
					case 24u:
						right = new int[num17];
						num = ((int)num2 * -880858929) ^ 0x52C822A5;
						continue;
					case 23u:
						minH = 0.06 * num16;
						maxH = 0.2 * num16;
						gap = Math.Max(4, (int)(0.03 * num4));
						num = (int)((num2 * 1032094905) ^ 0x7C03FA6F);
						continue;
					case 22u:
					{
						int num12;
						int num13;
						if (h <= 0)
						{
							num12 = 1276384579;
							num13 = 1276384579;
						}
						else
						{
							num12 = 631295457;
							num13 = 631295457;
						}
						num = num12 ^ (int)(num2 * 774851018);
						continue;
					}
					case 21u:
						fill = new double[num17];
						num5 = 0;
						num = (int)(num2 * 1753106791) ^ -2105559483;
						continue;
					case 20u:
					{
						int num21;
						int num22;
						if (smethod_0(num6))
						{
							num21 = -58227047;
							num22 = -58227047;
						}
						else
						{
							num21 = -708880561;
							num22 = -708880561;
						}
						num = num21 ^ (int)(num2 * 1469398697);
						continue;
					}
					case 18u:
						break;
					case 17u:
						minW = 0.1 * num4;
						num = (int)(num2 * 424865249) ^ -747296920;
						continue;
					case 16u:
						num5++;
						num = (int)(num2 * 1264090465) ^ -1790593754;
						continue;
					case 15u:
						num7 = 0;
						num = ((int)num2 * -2022254962) ^ 0x87D03F4;
						continue;
					case 14u:
						num6++;
						num = -1482508166;
						continue;
					case 13u:
						num18 = right[num5] - left[num5];
						num = ((int)num2 * -505181516) ^ -425847348;
						continue;
					case 12u:
						fill[num5] = ((num18 > 0) ? Math.Min(1.0, (double)(item * 2) / (double)num18) : 0.0);
						num = -972124164;
						continue;
					case 11u:
						goto IL_0331;
					case 10u:
						item = tuple.Item3;
						num = (int)(num2 * 1723648664) ^ -1782112343;
						continue;
					case 9u:
						num6 = num7 + 1;
						num = ((int)num2 * -1614451143) ^ 0x20919A9E;
						continue;
					case 8u:
					{
						int num14;
						int num15;
						if (Math.Abs(right[num6] - right[num7]) <= num3)
						{
							num14 = 1905796122;
							num15 = 1905796122;
						}
						else
						{
							num14 = 234424295;
							num15 = 234424295;
						}
						num = num14 ^ (int)(num2 * 1663991715);
						continue;
					}
					case 6u:
						goto IL_03ee;
					case 5u:
					{
						int num8;
						int num9;
						if (Math.Abs(left[num6] - left[num7]) > num3)
						{
							num8 = -352587065;
							num9 = -352587065;
						}
						else
						{
							num8 = -1364235968;
							num9 = -1364235968;
						}
						num = num8 ^ (int)(num2 * 944860400);
						continue;
					}
					case 4u:
						goto IL_0451;
					case 3u:
						goto IL_0470;
					case 2u:
						reference = ref left[num5];
						num = -521255865;
						continue;
					case 1u:
						maxW = 0.3 * num4;
						num = ((int)num2 * -1593493971) ^ 0x7F4BEE02;
						continue;
					case 0u:
						num3 = Math.Max(3, (int)(0.015 * num4));
						num = ((int)num2 * -271393864) ^ 0x1A625B3B;
						continue;
					case 29u:
						goto end_IL_04ee;
					case 19u:
						return true;
					default:
						return false;
					case 7u:
						goto end_IL_0591;
					}
					int num23;
					if (num5 >= num17)
					{
						num = -1589513545;
						num23 = -1589513545;
					}
					else
					{
						num = -1356258554;
						num23 = -1356258554;
					}
					continue;
					IL_0470:
					int num24;
					if (!smethod_0(num7))
					{
						num = -1663488918;
						num24 = -1663488918;
					}
					else
					{
						num = -2077712367;
						num24 = -2077712367;
					}
					continue;
					IL_03ee:
					int num25;
					if (num6 >= num17)
					{
						num = -988061641;
						num25 = -988061641;
					}
					else
					{
						num = -175263496;
						num25 = -175263496;
					}
					continue;
					IL_0331:
					int num26;
					if (Button(bgra, stride, w, h, num7, num6, left[num7], right[num7], fill, 2, minH, maxH))
					{
						num = -234551257;
						num26 = -234551257;
					}
					else
					{
						num = -1889771883;
						num26 = -1889771883;
					}
					continue;
					IL_0451:
					int num27;
					if (num7 < num17)
					{
						num = -1221562365;
						num27 = -1221562365;
					}
					else
					{
						num = -577199816;
						num27 = -577199816;
					}
					continue;
					end_IL_04ee:
					break;
				}
				continue;
				end_IL_0591:
				break;
			}
		}
		return false;
	}

	private static bool Button(ReadOnlySpan<byte> bgra, int stride, int w, int h, int top, int end, int l, int r, double[] fill, int s, double minH, double maxH)
	{
		int num = (end - top) * s;
		int num8 = default;
		int num14 = default;
		int num9 = default;
		double num4 = default;
		int num17 = default;
		int num24 = default;
		double num16 = default;
		int num13 = default;
		while (true)
		{
			int num2 = 994145965;
			while (true)
			{
				uint num3;
				double num25;
				switch ((num3 = (uint)(num2 ^ 0x3AF81F50)) % 39)
				{
				case 37u:
					num8 = 0;
					num2 = 203724536;
					continue;
				case 36u:
				{
					int num19;
					int num20;
					if ((end + 2) * s < h)
					{
						num19 = -1869944360;
						num20 = -1869944360;
					}
					else
					{
						num19 = -683050492;
						num20 = -683050492;
					}
					num2 = num19 ^ (int)(num3 * 751198161);
					continue;
				}
				case 34u:
				{
					int num32;
					if (num14 < r - num9 / 10)
					{
						num2 = 64973976;
						num32 = 64973976;
					}
					else
					{
						num2 = 1701308499;
						num32 = 1701308499;
					}
					continue;
				}
				case 33u:
				{
					int num6;
					int num7;
					if (end * s < h)
					{
						num6 = 45258840;
						num7 = 45258840;
					}
					else
					{
						num6 = 1314564230;
						num7 = 1314564230;
					}
					num2 = num6 ^ (int)(num3 * 1156250075);
					continue;
				}
				case 31u:
				{
					int num21;
					int num22;
					if (num4 >= 0.06)
					{
						num21 = 1130972299;
						num22 = 1130972299;
					}
					else
					{
						num21 = 406160720;
						num22 = 406160720;
					}
					num2 = num21 ^ ((int)num3 * -2003970948);
					continue;
				}
				case 30u:
				{
					int num33;
					if (num17 >= end)
					{
						num2 = 1956376584;
						num33 = 1956376584;
					}
					else
					{
						num2 = 219039095;
						num33 = 219039095;
					}
					continue;
				}
				case 29u:
					if (num24 <= 0)
					{
						num2 = (int)((num3 * 590721829) ^ 0x3229BCCE);
						continue;
					}
					num25 = (double)num8 / (double)num24;
					goto IL_010f;
				case 27u:
				{
					num16 /= (double)(end - top);
					int num37;
					int num38;
					if (!(num16 < 0.6))
					{
						num37 = 305881240;
						num38 = 305881240;
					}
					else
					{
						num37 = 190740240;
						num38 = 190740240;
					}
					num2 = num37 ^ ((int)num3 * -686422869);
					continue;
				}
				case 26u:
					num8++;
					num2 = ((int)num3 * -415101077) ^ 0x2D855CBF;
					continue;
				case 25u:
					num9 = r - l;
					num2 = ((int)num3 * -406054297) ^ 0x12611EB1;
					continue;
				case 24u:
					num16 = 0.0;
					num17 = top;
					num2 = 153207595;
					continue;
				case 23u:
					num2 = (int)(num3 * 129973246) ^ -381562869;
					continue;
				case 22u:
					num17++;
					num2 = (int)(num3 * 1089758767) ^ -555440893;
					continue;
				case 21u:
					num13 = top * s + num / 4;
					num2 = (int)(num3 * 1781795827) ^ -1256136317;
					continue;
				case 20u:
				{
					int num28;
					int num29;
					if ((double)num9 > 4.5 * (double)num)
					{
						num28 = -1968617939;
						num29 = -1968617939;
					}
					else
					{
						num28 = -64010388;
						num29 = -64010388;
					}
					num2 = num28 ^ (int)(num3 * 1029677485);
					continue;
				}
				case 19u:
				{
					int num23;
					if (num13 >= top * s + num * 3 / 4)
					{
						num2 = 338271893;
						num23 = 338271893;
					}
					else
					{
						num2 = 783200206;
						num23 = 783200206;
					}
					continue;
				}
				case 18u:
				{
					int num12 = num13 * stride + num14 * 4;
					int num15;
					if (Math.Max(bgra[num12], Math.Max(bgra[num12 + 1], bgra[num12 + 2])) < 90)
					{
						num2 = 1829637815;
						num15 = 1829637815;
					}
					else
					{
						num2 = 284252210;
						num15 = 284252210;
					}
					continue;
				}
				case 17u:
					num2 = ((int)num3 * -1458562082) ^ 0x24AAA3DF;
					continue;
				case 16u:
					num2 = ((int)num3 * -335091610) ^ 0x3F6B82FB;
					continue;
				case 14u:
				{
					int num35;
					int num36;
					if (!((double)num >= minH))
					{
						num35 = 851228528;
						num36 = 851228528;
					}
					else
					{
						num35 = 998254533;
						num36 = 998254533;
					}
					num2 = num35 ^ (int)(num3 * 1850029082);
					continue;
				}
				case 13u:
					num24++;
					num14 += s;
					num2 = 165944721;
					continue;
				case 12u:
					num25 = 0.0;
					goto IL_010f;
				case 11u:
				{
					int num34;
					if (Share(bgra, stride, (end + 2) * s, l, r, Yellow) <= 0.3)
					{
						num2 = 931409738;
						num34 = 931409738;
					}
					else
					{
						num2 = 889289323;
						num34 = 889289323;
					}
					continue;
				}
				case 10u:
				{
					int num30;
					int num31;
					if (!((double)num <= maxH))
					{
						num30 = -125683150;
						num31 = -125683150;
					}
					else
					{
						num30 = -753527628;
						num31 = -753527628;
					}
					num2 = num30 ^ (int)(num3 * 1070085158);
					continue;
				}
				case 9u:
					num24 = 0;
					num2 = (int)((num3 * 1861629627) ^ 0x5A305F63);
					continue;
				case 8u:
				{
					int num26;
					int num27;
					if (num16 > 0.97)
					{
						num26 = 1330399448;
						num27 = 1330399448;
					}
					else
					{
						num26 = 526785221;
						num27 = 526785221;
					}
					num2 = num26 ^ ((int)num3 * -1913715536);
					continue;
				}
				case 6u:
				{
					int num18;
					if (!(Share(bgra, stride, (top - 2) * s, l, r, Yellow) > 0.3))
					{
						num2 = 1006464702;
						num18 = 1006464702;
					}
					else
					{
						num2 = 889289323;
						num18 = 889289323;
					}
					continue;
				}
				case 5u:
					num14 = l + num9 / 10;
					num2 = 810294055;
					continue;
				case 4u:
					num16 += fill[num17];
					num2 = 1537158350;
					continue;
				case 3u:
					num13 += s;
					num2 = (int)((num3 * 1770957844) ^ 0x2082A9F);
					continue;
				case 2u:
				{
					int num10;
					int num11;
					if (!((double)num9 >= 1.8 * (double)num))
					{
						num10 = 1493095864;
						num11 = 1493095864;
					}
					else
					{
						num10 = 1799258945;
						num11 = 1799258945;
					}
					num2 = num10 ^ ((int)num3 * -157058138);
					continue;
				}
				case 0u:
				{
					int num5;
					if (top == 0)
					{
						num2 = 275983656;
						num5 = 275983656;
					}
					else
					{
						num2 = 956406842;
						num5 = 956406842;
					}
					continue;
				}
				case 7u:
					break;
				case 1u:
					return false;
				case 15u:
					return false;
				case 28u:
					return false;
				case 32u:
					return false;
				case 35u:
					return num4 <= 0.6;
				default:
					{
						return false;
					}
					IL_010f:
					num4 = num25;
					num2 = 388875168;
					continue;
				}
				break;
			}
		}
	}

	private static double Share(ReadOnlySpan<byte> bgra, int stride, int y, int l, int r, Func<int, int, int, bool> test)
	{
		if (y >= 0)
		{
			int num4 = default;
			int num3 = default;
			int num5 = default;
			while (true)
			{
				int num = -1079583395;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1620831784)) % 13)
					{
					case 12u:
					{
						int num8;
						int num9;
						if (num4 > 0)
						{
							num8 = -633156547;
							num9 = -633156547;
						}
						else
						{
							num8 = -1186260764;
							num9 = -1186260764;
						}
						num = num8 ^ (int)(num2 * 2039262562);
						continue;
					}
					case 11u:
						break;
					case 10u:
						num3++;
						num = (int)((num2 * 149938887) ^ 0x1D297C92);
						continue;
					case 9u:
					{
						int num6;
						int num7;
						if (r > l)
						{
							num6 = -1691935262;
							num7 = -1691935262;
						}
						else
						{
							num6 = -533877021;
							num7 = -533877021;
						}
						num = num6 ^ (int)(num2 * 1797793269);
						continue;
					}
					case 5u:
						num3 = 0;
						num4 = 0;
						num = -225509287;
						continue;
					case 4u:
						num5 = l;
						num = ((int)num2 * -466455535) ^ -750696517;
						continue;
					case 3u:
						goto IL_00b4;
					case 2u:
						num5 += 2;
						num = (int)((num2 * 922135363) ^ 0x2AD11DDE);
						continue;
					case 1u:
						num4++;
						num = -1899038940;
						continue;
					case 6u:
						goto end_IL_011a;
					case 7u:
						return 0.0;
					default:
						return (double)num3 / (double)num4;
					case 0u:
						goto end_IL_0161;
					}
					int num10;
					if (num5 < r)
					{
						num = -437325309;
						num10 = -437325309;
					}
					else
					{
						num = -619833426;
						num10 = -619833426;
					}
					continue;
					IL_00b4:
					int num11 = y * stride + num5 * 4;
					int num12;
					if (test(bgra[num11 + 2], bgra[num11 + 1], bgra[num11]))
					{
						num = -1987593653;
						num12 = -1987593653;
					}
					else
					{
						num = -1819911721;
						num12 = -1819911721;
					}
					continue;
					end_IL_011a:
					break;
				}
				continue;
				end_IL_0161:
				break;
			}
		}
		return 0.0;
	}

	private static (int L, int R, int Count) Longest(ReadOnlySpan<byte> bgra, int stride, int w, int y, int gap, int s)
	{
		int num = 0;
		int num9 = default;
		int num12 = default;
		int num6 = default;
		int num5 = default;
		int num4 = default;
		int num14 = default;
		int item = default;
		int num13 = default;
		while (true)
		{
			int num2 = -867041289;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ -539331896)) % 17)
				{
				case 16u:
				{
					int num10;
					int num11;
					if (num9 < 0)
					{
						num10 = 1152105722;
						num11 = 1152105722;
					}
					else
					{
						num10 = 84209355;
						num11 = 84209355;
					}
					num2 = num10 ^ ((int)num3 * -241203093);
					continue;
				}
				case 15u:
					num12++;
					num2 = ((int)num3 * -565540221) ^ 0x47075637;
					continue;
				case 14u:
					num6 = 0;
					num2 = (int)(num3 * 2006488915) ^ -369392767;
					continue;
				case 13u:
					num9 = num6;
					num2 = -968083540;
					continue;
				case 12u:
				{
					int num16;
					int num17;
					if (num5 - num9 <= num4 - num)
					{
						num16 = 453133688;
						num17 = 453133688;
					}
					else
					{
						num16 = 177730454;
						num17 = 177730454;
					}
					num2 = num16 ^ (int)(num3 * 605937680);
					continue;
				}
				case 11u:
				{
					int num18;
					int num19;
					if (Yellow(bgra[num14 + 2], bgra[num14 + 1], bgra[num14]))
					{
						num18 = -56280423;
						num19 = -56280423;
					}
					else
					{
						num18 = -945578390;
						num19 = -945578390;
					}
					num2 = num18 ^ ((int)num3 * -1209588011);
					continue;
				}
				case 10u:
				{
					int num15;
					if (num6 >= w)
					{
						num2 = -1068731482;
						num15 = -1068731482;
					}
					else
					{
						num2 = -1600154102;
						num15 = -1600154102;
					}
					continue;
				}
				case 9u:
					num = num9;
					num4 = num5;
					num2 = (int)(num3 * 1849649187) ^ -1100805356;
					continue;
				case 8u:
					item = num12;
					num2 = ((int)num3 * -1451443465) ^ -958671182;
					continue;
				case 6u:
					num14 = num13 + num6 * 4;
					num2 = -410459086;
					continue;
				case 5u:
					num4 = 0;
					item = 0;
					num9 = -1;
					num5 = -1;
					num12 = 0;
					num13 = y * stride;
					num2 = (int)(num3 * 1710738625) ^ -990824398;
					continue;
				case 4u:
					num12 = 0;
					num2 = (int)(num3 * 78333832) ^ -643922848;
					continue;
				case 2u:
					num6 += s;
					num2 = -1664536674;
					continue;
				case 1u:
				{
					int num7;
					int num8;
					if (num6 - num5 <= gap)
					{
						num7 = -1536941140;
						num8 = -1536941140;
					}
					else
					{
						num7 = -2059410777;
						num8 = -2059410777;
					}
					num2 = num7 ^ (int)(num3 * 1086621798);
					continue;
				}
				case 0u:
					num5 = num6;
					num2 = -675839694;
					continue;
				case 7u:
					break;
				default:
					return (L: num, R: num4, Count: item);
				}
				break;
			}
		}
	}
}
