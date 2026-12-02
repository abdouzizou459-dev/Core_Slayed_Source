using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public static class TacGameView
{
	public readonly record struct Area(int Left, int Top, int Width, int Height)
	{
		public int Right => Left + Width;

		public int Bottom => Top + Height;

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			while (true)
			{
				int num = -1252569884;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1567286049)) % 5)
					{
					case 4u:
						stringBuilder.Append('}');
						num = -1238859541;
						continue;
					case 3u:
						stringBuilder.Append(' ');
						num = ((int)num2 * -738164418) ^ 0x264A457;
						continue;
					case 1u:
					{
						stringBuilder.Append(_003CModule_003E.smethod_3<string>(70001884));
						stringBuilder.Append(_003CModule_003E.smethod_5<string>(-242549343));
						int num3;
						if (!PrintMembers(stringBuilder))
						{
							num = -1462158429;
							num3 = -1462158429;
						}
						else
						{
							num = -212920551;
							num3 = -212920551;
						}
						continue;
					}
					case 0u:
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
			builder.Append(_003CModule_003E.smethod_4<string>(-1785123736));
			while (true)
			{
				int num = 214838894;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x28525B40)) % 9)
					{
					case 8u:
						builder.Append(_003CModule_003E.smethod_2<string>(1535327200));
						num = 1132750141;
						continue;
					case 7u:
						builder.Append(Right.ToString());
						num = (int)(num2 * 1847678239) ^ -167878529;
						continue;
					case 6u:
						builder.Append(Height.ToString());
						num = ((int)num2 * -933926244) ^ -449497179;
						continue;
					case 4u:
						builder.Append(Left.ToString());
						builder.Append(_003CModule_003E.smethod_4<string>(-1063254683));
						builder.Append(Top.ToString());
						builder.Append(_003CModule_003E.smethod_4<string>(151942746));
						num = 277958279;
						continue;
					case 3u:
						builder.Append(Width.ToString());
						builder.Append(_003CModule_003E.smethod_2<string>(-1023195620));
						num = 1249516498;
						continue;
					case 1u:
						builder.Append(Bottom.ToString());
						num = (int)(num2 * 1155311534) ^ -1196323646;
						continue;
					case 0u:
						builder.Append(_003CModule_003E.smethod_5<string>(-1640837778));
						num = 179700389;
						continue;
					case 2u:
						break;
					default:
						return true;
					}
					break;
				}
			}
		}

		[CompilerGenerated]
		public bool Equals(Area other)
		{
			if (EqualityComparer<int>.Default.Equals(Left__BackingField, other.Left__BackingField))
			{
				while (true)
				{
					int num = -1150148482;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -731749992)) % 5)
						{
						case 2u:
						{
							int num5;
							int num6;
							if (!EqualityComparer<int>.Default.Equals(Top__BackingField, other.Top__BackingField))
							{
								num5 = 1588356706;
								num6 = 1588356706;
							}
							else
							{
								num5 = 627045080;
								num6 = 627045080;
							}
							num = num5 ^ (int)(num2 * 504832832);
							continue;
						}
						case 1u:
						{
							int num3;
							int num4;
							if (EqualityComparer<int>.Default.Equals(Width__BackingField, other.Width__BackingField))
							{
								num3 = 1925191660;
								num4 = 1925191660;
							}
							else
							{
								num3 = 1151461090;
								num4 = 1151461090;
							}
							num = num3 ^ ((int)num2 * -1441860764);
							continue;
						}
						case 4u:
							break;
						case 0u:
							return EqualityComparer<int>.Default.Equals(Height__BackingField, other.Height__BackingField);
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
		public void Deconstruct(out int Left, out int Top, out int Width, out int Height)
		{
			Left = this.Left;
			while (true)
			{
				int num = 1140203711;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x11DC461D)) % 3)
					{
					case 1u:
						goto IL_000a;
					case 2u:
						break;
					default:
						Width = this.Width;
						Height = this.Height;
						return;
					}
					break;
					IL_000a:
					Top = this.Top;
					num = (int)(num2 * 702999659) ^ -1378900036;
				}
			}
		}
	}

	public enum Picture
	{
		Nothing,
		Placeholder,
		Pubg
	}

	private delegate bool EnumProc(nint hwnd, nint lParam);

	private struct Point
	{
		public int X;

		public int Y;
	}

	private struct Rect
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;
	}

	private struct MonitorInfo
	{
		public int Size;

		public Rect Monitor;

		public Rect Work;

		public uint Flags;
	}

	private struct BitmapInfoHeader
	{
		public uint Size;

		public int Width;

		public int Height;

		public ushort Planes;

		public ushort BitCount;

		public uint Compression;

		public uint SizeImage;

		public int XPelsPerMeter;

		public int YPelsPerMeter;

		public uint ClrUsed;

		public uint ClrImportant;
	}

	public const int SampleW = 64;

	public const int SampleH = 36;

	private static HashSet<uint> _pids = new HashSet<uint>();

	private static long _pidsAt;

	public static Area Fit(Area box, int gameW, int gameH)
	{
		if (gameW > 0)
		{
			double num7 = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				int num = -782125548;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1858375809)) % 8)
					{
					case 6u:
					{
						int num8;
						int num9;
						if (box.Height > 0)
						{
							num8 = 2031940811;
							num9 = 2031940811;
						}
						else
						{
							num8 = 972596496;
							num9 = 972596496;
						}
						num = num8 ^ (int)(num2 * 1758164500);
						continue;
					}
					case 4u:
						num7 = Math.Min((double)box.Width / (double)gameW, (double)box.Height / (double)gameH);
						num = -1665893594;
						continue;
					case 3u:
					{
						int num10;
						int num11;
						if (gameH > 0)
						{
							num10 = -1616876540;
							num11 = -1616876540;
						}
						else
						{
							num10 = -1033074085;
							num11 = -1033074085;
						}
						num = num10 ^ ((int)num2 * -746554215);
						continue;
					}
					case 1u:
						num3 = (int)Math.Round((double)gameW * num7);
						num4 = (int)Math.Round((double)gameH * num7);
						num = ((int)num2 * -1638675935) ^ -1524209805;
						continue;
					case 0u:
					{
						int num5;
						int num6;
						if (box.Width > 0)
						{
							num5 = -1926789647;
							num6 = -1926789647;
						}
						else
						{
							num5 = -1388148816;
							num6 = -1388148816;
						}
						num = num5 ^ (int)(num2 * 1684067155);
						continue;
					}
					case 2u:
						break;
					default:
						return new Area(box.Left + (box.Width - num3) / 2, box.Top + (box.Height - num4) / 2, num3, num4);
					case 7u:
						goto end_IL_0101;
					}
					break;
				}
				continue;
				end_IL_0101:
				break;
			}
		}
		return box;
	}

	public static Area? FindPubg(int gameW, int gameH)
	{
		nint num = PubgWindow();
		Area? result = default;
		Area box = default;
		Rect r = default;
		nint num6 = default;
		while (true)
		{
			int num2 = 1534768407;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x20381534)) % 15)
				{
				case 14u:
					result = null;
					num2 = 1471586103;
					continue;
				case 11u:
					box = new Area(r.Left, r.Top, r.Right - r.Left, r.Bottom - r.Top);
					num2 = 46703625;
					continue;
				case 9u:
				{
					int num10;
					int num11;
					if (num == IntPtr.Zero)
					{
						num10 = -66742730;
						num11 = -66742730;
					}
					else
					{
						num10 = -817367490;
						num11 = -817367490;
					}
					num2 = num10 ^ (int)(num3 * 1161397986);
					continue;
				}
				case 8u:
				{
					num6 = Surface(num);
					int num7;
					if (num6 == IntPtr.Zero)
					{
						num2 = 1096243531;
						num7 = 1096243531;
					}
					else
					{
						num2 = 1068466419;
						num7 = 1068466419;
					}
					continue;
				}
				case 6u:
					result = null;
					num2 = 1681558695;
					continue;
				case 5u:
				{
					int num12;
					int num13;
					if (GetWindowRect(num6, out r))
					{
						num12 = -932275632;
						num13 = -932275632;
					}
					else
					{
						num12 = -988051928;
						num13 = -988051928;
					}
					num2 = num12 ^ ((int)num3 * -2127070843);
					continue;
				}
				case 3u:
				{
					int num14;
					int num15;
					if (box.Height < 150)
					{
						num14 = 1506112740;
						num15 = 1506112740;
					}
					else
					{
						num14 = 200757851;
						num15 = 200757851;
					}
					num2 = num14 ^ (int)(num3 * 1956924617);
					continue;
				}
				case 2u:
				{
					int num8;
					int num9;
					if (box.Width < 200)
					{
						num8 = 1148423189;
						num9 = 1148423189;
					}
					else
					{
						num8 = 1584230829;
						num9 = 1584230829;
					}
					num2 = num8 ^ ((int)num3 * -1619389350);
					continue;
				}
				case 1u:
				{
					int num4;
					int num5;
					if (!IsIconic(num))
					{
						num4 = 52600366;
						num5 = 52600366;
					}
					else
					{
						num4 = 1967849736;
						num5 = 1967849736;
					}
					num2 = num4 ^ (int)(num3 * 1218453506);
					continue;
				}
				case 0u:
					result = null;
					num2 = 1917183847;
					continue;
				case 4u:
					break;
				case 7u:
					return result;
				case 10u:
					return result;
				case 12u:
					return result;
				default:
					return Fit(box, gameW, gameH);
				}
				break;
			}
		}
	}

	public static bool PubgOpen()
	{
		return PubgWindow() != IntPtr.Zero;
	}

	public static nint PubgSurface()
	{
		nint num = PubgWindow();
		if (num != IntPtr.Zero)
		{
			nint num4 = default;
			while (true)
			{
				int num2 = 928187803;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num2 ^ 0x12A086A1)) % 6)
					{
					case 4u:
					{
						int num5;
						int num6;
						if (IsIconic(num))
						{
							num5 = -1941923454;
							num6 = -1941923454;
						}
						else
						{
							num5 = -917306171;
							num6 = -917306171;
						}
						num2 = num5 ^ (int)(num3 * 2094442039);
						continue;
					}
					case 0u:
						break;
					case 2u:
						goto end_IL_0062;
					default:
						return num4;
					case 5u:
						return num;
					case 3u:
						goto end_IL_008b;
					}
					num4 = Surface(num);
					int num7;
					if (num4 != IntPtr.Zero)
					{
						num2 = 142880248;
						num7 = 142880248;
					}
					else
					{
						num2 = 1782158684;
						num7 = 1782158684;
					}
					continue;
					end_IL_0062:
					break;
				}
				continue;
				end_IL_008b:
				break;
			}
		}
		return IntPtr.Zero;
	}

	public static Area Where(nint window)
	{
		if (!GetWindowRect(window, out var r))
		{
			Area result = default;
			while (true)
			{
				int num = 1004491279;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x165E8EDA)) % 4)
					{
					case 1u:
						result = default;
						num = (int)(num2 * 947562898) ^ -214983302;
						continue;
					case 0u:
						break;
					case 2u:
						return result;
					default:
						goto end_IL_0042;
					}
					break;
				}
				continue;
				end_IL_0042:
				break;
			}
		}
		return new Area(r.Left, r.Top, r.Right - r.Left, r.Bottom - r.Top);
	}

	public static Picture Classify(byte[] bgra, int w, int h)
	{
		if (bgra.Length >= w * h * 4)
		{
			int num12 = default;
			int num13 = default;
			int num8 = default;
			int num11 = default;
			int num7 = default;
			long num14 = default;
			int num3 = default;
			int num17 = default;
			int num4 = default;
			while (true)
			{
				int num = 1153046588;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x1D19A9DE)) % 31)
					{
					case 30u:
						num12 = bgra[num13 + 1];
						num8 = bgra[num13 + 2];
						num = ((int)num2 * -948196258) ^ 0x1D8754B1;
						continue;
					case 29u:
						num11 = 0;
						num = 858599920;
						continue;
					case 28u:
					{
						int num26;
						int num27;
						if (num7 >= h / 4)
						{
							num26 = 1705613741;
							num27 = 1705613741;
						}
						else
						{
							num26 = 515467830;
							num27 = 515467830;
						}
						num = num26 ^ ((int)num2 * -1382903783);
						continue;
					}
					case 27u:
						num14 = 0L;
						num = 518840766;
						continue;
					case 26u:
						num11++;
						num = 1963435987;
						continue;
					case 25u:
						num = ((int)num2 * -58166925) ^ 0x6C3B0D79;
						continue;
					case 24u:
						num7++;
						num = ((int)num2 * -463283921) ^ 0x467BA610;
						continue;
					case 22u:
						num = (int)(num2 * 1368417208) ^ -1401520695;
						continue;
					case 21u:
					{
						int num22;
						int num23;
						if (num11 < w - w / 4)
						{
							num22 = 836237686;
							num23 = 836237686;
						}
						else
						{
							num22 = 1538373758;
							num23 = 1538373758;
						}
						num = num22 ^ ((int)num2 * -1662764161);
						continue;
					}
					case 20u:
						break;
					case 18u:
						num7 = 0;
						num = (int)(num2 * 1237750538) ^ -1410293812;
						continue;
					case 17u:
						num3++;
						num = (int)((num2 * 1372891869) ^ 0x57A24B2E);
						continue;
					case 16u:
					{
						int num30;
						int num31;
						if (Math.Abs(num17 - 102) <= 8)
						{
							num30 = -1847855196;
							num31 = -1847855196;
						}
						else
						{
							num30 = -277465500;
							num31 = -277465500;
						}
						num = num30 ^ ((int)num2 * -1315474005);
						continue;
					}
					case 15u:
						goto IL_017b;
					case 14u:
						num13 = (num7 * w + num11) * 4;
						num = 594368105;
						continue;
					case 13u:
					{
						int num20;
						int num21;
						if (w > 0)
						{
							num20 = 1354987889;
							num21 = 1354987889;
						}
						else
						{
							num20 = 1863944039;
							num21 = 1863944039;
						}
						num = num20 ^ ((int)num2 * -1530420211);
						continue;
					}
					case 12u:
					{
						int num15;
						int num16;
						if (num14 / (w * h) < 16L)
						{
							num15 = -864451355;
							num16 = -864451355;
						}
						else
						{
							num15 = -315764100;
							num16 = -315764100;
						}
						num = num15 ^ (int)(num2 * 654134576);
						continue;
					}
					case 11u:
					{
						num14 += num8 * 77 + num12 * 150 + num17 * 29 >> 8;
						int num32;
						int num33;
						if (num11 >= w / 4)
						{
							num32 = -1707979696;
							num33 = -1707979696;
						}
						else
						{
							num32 = -38685688;
							num33 = -38685688;
						}
						num = num32 ^ ((int)num2 * -1002114642);
						continue;
					}
					case 9u:
					{
						int num28;
						int num29;
						if (h <= 0)
						{
							num28 = -426274669;
							num29 = -426274669;
						}
						else
						{
							num28 = -1464378885;
							num29 = -1464378885;
						}
						num = num28 ^ ((int)num2 * -2128969642);
						continue;
					}
					case 8u:
					{
						int num24;
						int num25;
						if (Math.Abs(num12 - 102) > 8)
						{
							num24 = -2051834358;
							num25 = -2051834358;
						}
						else
						{
							num24 = -214179868;
							num25 = -214179868;
						}
						num = num24 ^ ((int)num2 * -810979478);
						continue;
					}
					case 7u:
					{
						int num18;
						int num19;
						if (num7 >= h - h / 4)
						{
							num18 = 1827364228;
							num19 = 1827364228;
						}
						else
						{
							num18 = 1212273373;
							num19 = 1212273373;
						}
						num = num18 ^ ((int)num2 * -1786819446);
						continue;
					}
					case 6u:
						num17 = bgra[num13];
						num = (int)(num2 * 87425386) ^ -271309502;
						continue;
					case 5u:
						goto IL_02f5;
					case 2u:
					{
						num4++;
						int num9;
						int num10;
						if (Math.Abs(num8 - 102) > 8)
						{
							num9 = -72501760;
							num10 = -72501760;
						}
						else
						{
							num9 = -799070840;
							num10 = -799070840;
						}
						num = num9 ^ (int)(num2 * 1494258522);
						continue;
					}
					case 1u:
						num3 = 0;
						num4 = 0;
						num = ((int)num2 * -403014541) ^ -225268026;
						continue;
					case 0u:
					{
						int num5;
						int num6;
						if (num3 * 10 < num4 * 6)
						{
							num5 = 1690795706;
							num6 = 1690795706;
						}
						else
						{
							num5 = 1840626463;
							num6 = 1840626463;
						}
						num = num5 ^ ((int)num2 * -1456196615);
						continue;
					}
					case 23u:
						goto end_IL_0382;
					default:
						return Picture.Pubg;
					case 10u:
						return Picture.Placeholder;
					case 19u:
						return Picture.Nothing;
					case 4u:
						goto end_IL_0411;
					}
					int num34;
					if (num11 >= w)
					{
						num = 1709949305;
						num34 = 1709949305;
					}
					else
					{
						num = 592206243;
						num34 = 592206243;
					}
					continue;
					IL_02f5:
					int num35;
					if (num4 <= 0)
					{
						num = 1008603861;
						num35 = 1008603861;
					}
					else
					{
						num = 226968697;
						num35 = 226968697;
					}
					continue;
					IL_017b:
					int num36;
					if (num7 < h)
					{
						num = 1420056189;
						num36 = 1420056189;
					}
					else
					{
						num = 681557650;
						num36 = 681557650;
					}
					continue;
					end_IL_0382:
					break;
				}
				continue;
				end_IL_0411:
				break;
			}
		}
		return Picture.Nothing;
	}

	public static Picture LookPubg(Area a)
	{
		nint num = PubgWindow();
		if (num == IntPtr.Zero)
		{
			goto IL_000e;
		}
		goto IL_0060;
		IL_000e:
		int num2 = -1936740655;
		goto IL_0037;
		IL_0037:
		byte[] array = default;
		while (true)
		{
			uint num3;
			switch ((num3 = (uint)(num2 ^ -1632818648)) % 6)
			{
			case 5u:
				break;
			case 3u:
			{
				int num4;
				int num5;
				if (array == null)
				{
					num4 = 358481840;
					num5 = 358481840;
				}
				else
				{
					num4 = 1362369762;
					num5 = 1362369762;
				}
				num2 = num4 ^ ((int)num3 * -656393574);
				continue;
			}
			case 0u:
				goto IL_0060;
			case 1u:
				return Picture.Nothing;
			default:
				return Classify(array, 64, 36);
			case 4u:
				return Picture.Nothing;
			}
			break;
		}
		goto IL_000e;
		IL_0060:
		array = SampleWindow(num, a);
		num2 = -1811936721;
		goto IL_0037;
	}

	public static byte[]? SampleWindow(nint window, Area a)
	{
		if (!GetWindowRect(window, out var r))
		{
			goto IL_0074;
		}
		goto IL_02bf;
		IL_0074:
		int num = 760141248;
		goto IL_0249;
		IL_0249:
		BitmapInfoHeader bitmapInfoHeader = default;
		nint num5 = default;
		nint dC = default;
		BitmapInfoHeader bmi2 = default;
		nint num4 = default;
		BitmapInfoHeader bmi = default;
		nint bits = default;
		nint obj2 = default;
		nint num9 = default;
		int num15 = default;
		int num18 = default;
		nint num3 = default;
		byte[] result = default;
		byte[] array = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x3413359)) % 21)
			{
			case 18u:
				bitmapInfoHeader.Height = -36;
				num = (int)(num2 * 102653430) ^ -1424520597;
				continue;
			case 17u:
			{
				num5 = CreateDIBSection(dC, ref bmi2, 0u, out var _, IntPtr.Zero, 0u);
				num4 = CreateDIBSection(dC, ref bmi, 0u, out bits, IntPtr.Zero, 0u);
				num = (int)((num2 * 410812951) ^ 0x50196558);
				continue;
			}
			case 16u:
				break;
			case 14u:
				obj2 = SelectObject(num9, num5);
				num = ((int)num2 * -963810030) ^ 0x3FF82048;
				continue;
			case 13u:
				dC = GetDC(IntPtr.Zero);
				num = 1625551799;
				continue;
			case 11u:
				bitmapInfoHeader.Height = -num15;
				bitmapInfoHeader.Planes = 1;
				bitmapInfoHeader.BitCount = 32;
				bmi2 = bitmapInfoHeader;
				num = (int)((num2 * 1438231890) ^ 0x4881717C);
				continue;
			case 10u:
			{
				int num21;
				int num22;
				if (a.Height > 0)
				{
					num21 = -216451670;
					num22 = -216451670;
				}
				else
				{
					num21 = -1051980088;
					num22 = -1051980088;
				}
				num = num21 ^ (int)(num2 * 1051409386);
				continue;
			}
			case 9u:
				bitmapInfoHeader.Planes = 1;
				bitmapInfoHeader.BitCount = 32;
				bmi = bitmapInfoHeader;
				num = (int)(num2 * 1398742630) ^ -2006244480;
				continue;
			case 8u:
				bitmapInfoHeader.Size = 40u;
				bitmapInfoHeader.Width = num18;
				num = (int)((num2 * 134034373) ^ 0x17E67D55);
				continue;
			case 7u:
				bitmapInfoHeader.Width = 64;
				num = ((int)num2 * -1815562209) ^ 0x16A700C;
				continue;
			case 6u:
				bitmapInfoHeader = default;
				num = (int)(num2 * 2036465729) ^ -2120614239;
				continue;
			case 5u:
			{
				int num23;
				int num24;
				if (a.Width <= 0)
				{
					num23 = 1773962334;
					num24 = 1773962334;
				}
				else
				{
					num23 = 1585022022;
					num24 = 1585022022;
				}
				num = num23 ^ (int)(num2 * 1311296184);
				continue;
			}
			case 4u:
				num9 = CreateCompatibleDC(dC);
				num3 = CreateCompatibleDC(dC);
				num = 1407848454;
				continue;
			case 3u:
				bitmapInfoHeader = new BitmapInfoHeader
				{
					Size = 40u
				};
				num = (int)((num2 * 1246012471) ^ 0x97C9116);
				continue;
			case 1u:
			{
				int num19;
				int num20;
				if (dC != IntPtr.Zero)
				{
					num19 = -1143765804;
					num20 = -1143765804;
				}
				else
				{
					num19 = -723454998;
					num20 = -723454998;
				}
				num = num19 ^ ((int)num2 * -1304069340);
				continue;
			}
			case 0u:
			{
				int num16;
				int num17;
				if (num15 > 0)
				{
					num16 = -1170731515;
					num17 = -1170731515;
				}
				else
				{
					num16 = -254839846;
					num17 = -254839846;
				}
				num = num16 ^ ((int)num2 * -1046601855);
				continue;
			}
			case 19u:
				goto IL_02bf;
			default:
			{
				nint obj = SelectObject(num3, num4);
				try
				{
					if (num5 != IntPtr.Zero)
					{
						goto IL_0392;
					}
					goto IL_0432;
					IL_0392:
					int num6 = 1650637367;
					goto IL_03f7;
					IL_03f7:
					while (true)
					{
						switch ((num2 = (uint)(num6 ^ 0x3413359)) % 10)
						{
						case 9u:
						{
							int num10;
							int num11;
							if (!PrintWindow(window, num9, 2u))
							{
								num10 = 2104941299;
								num11 = 2104941299;
							}
							else
							{
								num10 = 1481668318;
								num11 = 1481668318;
							}
							num6 = num10 ^ ((int)num2 * -1978587425);
							continue;
						}
						case 8u:
							break;
						case 7u:
							goto end_IL_03f7;
						case 6u:
							result = array;
							num6 = (int)((num2 * 898198512) ^ 0x14AC4F8B);
							continue;
						case 4u:
						{
							int num7;
							int num8;
							if (num4 == IntPtr.Zero)
							{
								num7 = -1976467820;
								num8 = -1976467820;
							}
							else
							{
								num7 = -802905952;
								num8 = -802905952;
							}
							num6 = num7 ^ (int)(num2 * 389542112);
							continue;
						}
						case 3u:
							array = new byte[9216];
							Marshal.Copy(bits, array, 0, array.Length);
							num6 = 359646111;
							continue;
						default:
							goto end_IL_02ef;
						case 5u:
							goto IL_0432;
						case 0u:
							goto end_IL_02ef;
						case 1u:
							goto end_IL_02ef;
						case 2u:
							result = null;
							goto end_IL_02ef;
						}
						SetStretchBltMode(num3, 3);
						int num12;
						if (!StretchBlt(num3, 0, 0, 64, 36, num9, a.Left - r.Left, a.Top - r.Top, a.Width, a.Height, 13369376u))
						{
							num6 = 1962747879;
							num12 = 1962747879;
						}
						else
						{
							num6 = 118564276;
							num12 = 118564276;
						}
						continue;
						end_IL_03f7:
						break;
					}
					goto IL_0392;
					IL_0432:
					result = null;
					num6 = 720423006;
					goto IL_03f7;
					end_IL_02ef:;
				}
				finally
				{
					SelectObject(num9, obj2);
					SelectObject(num3, obj);
					if (num5 != IntPtr.Zero)
					{
						goto IL_04ad;
					}
					goto IL_0516;
					IL_04ad:
					int num13 = 965921564;
					goto IL_04d9;
					IL_04d9:
					while (true)
					{
						switch ((num2 = (uint)(num13 ^ 0x3413359)) % 7)
						{
						case 6u:
							DeleteObject(num4);
							num13 = (int)((num2 * 1072774410) ^ 0x3BBA67D6);
							continue;
						case 5u:
							DeleteDC(num3);
							num13 = ((int)num2 * -85215189) ^ -667132121;
							continue;
						case 4u:
							break;
						case 3u:
							DeleteDC(num9);
							num13 = 874174360;
							continue;
						case 1u:
							DeleteObject(num5);
							num13 = (int)(num2 * 772664518) ^ -1398055677;
							continue;
						case 2u:
							goto IL_0516;
						default:
							ReleaseDC(IntPtr.Zero, dC);
							goto end_IL_044e;
						}
						break;
					}
					goto IL_04ad;
					IL_0516:
					int num14;
					if (num4 != IntPtr.Zero)
					{
						num13 = 872139067;
						num14 = 872139067;
					}
					else
					{
						num13 = 1921205762;
						num14 = 1921205762;
					}
					goto IL_04d9;
					end_IL_044e:;
				}
				return result;
			}
			case 12u:
				return null;
			case 15u:
				return null;
			case 20u:
				return null;
			}
			break;
		}
		goto IL_0074;
		IL_02bf:
		num18 = r.Right - r.Left;
		num15 = r.Bottom - r.Top;
		int num25;
		if (num18 <= 0)
		{
			num = 675717406;
			num25 = 675717406;
		}
		else
		{
			num = 1972537245;
			num25 = 1972537245;
		}
		goto IL_0249;
	}

	public static byte[]? Sample(Area a)
	{
		if (a.Width > 0)
		{
			BitmapInfoHeader bitmapInfoHeader = default;
			nint num4 = default;
			nint dC = default;
			nint bits = default;
			nint num3 = default;
			byte[] array = default;
			byte[] result = default;
			while (true)
			{
				int num = -717456673;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -2142149205)) % 11)
					{
					case 10u:
					{
						bitmapInfoHeader.BitCount = 32;
						BitmapInfoHeader bmi = bitmapInfoHeader;
						num4 = CreateDIBSection(dC, ref bmi, 0u, out bits, IntPtr.Zero, 0u);
						num = ((int)num2 * -513342336) ^ 0x1E573F4F;
						continue;
					}
					case 9u:
					{
						int num11;
						int num12;
						if (a.Height <= 0)
						{
							num11 = -2042981527;
							num12 = -2042981527;
						}
						else
						{
							num11 = -1035753161;
							num12 = -1035753161;
						}
						num = num11 ^ ((int)num2 * -1635971966);
						continue;
					}
					case 7u:
						bitmapInfoHeader.Width = 64;
						bitmapInfoHeader.Height = -36;
						num = ((int)num2 * -869253313) ^ 0x36B8B465;
						continue;
					case 5u:
						bitmapInfoHeader.Planes = 1;
						num = ((int)num2 * -444503389) ^ 0x62CBA0FB;
						continue;
					case 2u:
						num3 = CreateCompatibleDC(dC);
						num = -810496511;
						continue;
					case 1u:
						bitmapInfoHeader = new BitmapInfoHeader
						{
							Size = 40u
						};
						num = ((int)num2 * -1893212130) ^ 0x5595B5BC;
						continue;
					case 0u:
						break;
					case 4u:
						goto end_IL_0105;
					case 3u:
						return null;
					default:
					{
						nint obj = SelectObject(num3, num4);
						try
						{
							SetStretchBltMode(num3, 3);
							if (num4 != IntPtr.Zero)
							{
								goto IL_01de;
							}
							goto IL_020d;
							IL_01de:
							int num5 = -1570617638;
							goto IL_01e3;
							IL_01e3:
							while (true)
							{
								switch ((num2 = (uint)(num5 ^ -2142149205)) % 6)
								{
								case 5u:
								{
									int num6;
									int num7;
									if (StretchBlt(num3, 0, 0, 64, 36, dC, a.Left, a.Top, a.Width, a.Height, 13369376u))
									{
										num6 = -782979626;
										num7 = -782979626;
									}
									else
									{
										num6 = -1003945404;
										num7 = -1003945404;
									}
									num5 = num6 ^ (int)(num2 * 1947613895);
									continue;
								}
								case 4u:
									array = new byte[9216];
									Marshal.Copy(bits, array, 0, array.Length);
									num5 = -1683650798;
									continue;
								case 3u:
									break;
								case 0u:
									goto IL_020d;
								default:
									result = array;
									goto end_IL_0156;
								case 2u:
									goto end_IL_0156;
								}
								break;
							}
							goto IL_01de;
							IL_020d:
							result = null;
							num5 = -89502405;
							goto IL_01e3;
							end_IL_0156:;
						}
						finally
						{
							SelectObject(num3, obj);
							while (true)
							{
								IL_02af:
								int num8 = -1615633780;
								while (true)
								{
									switch ((num2 = (uint)(num8 ^ -2142149205)) % 5)
									{
									case 3u:
									{
										int num9;
										int num10;
										if (num4 == IntPtr.Zero)
										{
											num9 = -775566764;
											num10 = -775566764;
										}
										else
										{
											num9 = -383799852;
											num10 = -383799852;
										}
										num8 = num9 ^ ((int)num2 * -1468706498);
										continue;
									}
									case 2u:
										DeleteObject(num4);
										num8 = (int)((num2 * 1612994324) ^ 0x3E16AC22);
										continue;
									case 1u:
										DeleteDC(num3);
										ReleaseDC(IntPtr.Zero, dC);
										num8 = -645188309;
										continue;
									default:
										goto end_IL_0289;
									case 4u:
										break;
									case 0u:
										goto end_IL_0289;
									}
									goto IL_02af;
									continue;
									end_IL_0289:
									break;
								}
								break;
							}
						}
						return result;
					}
					case 8u:
						goto end_IL_0144;
					}
					dC = GetDC(IntPtr.Zero);
					int num13;
					if (dC != IntPtr.Zero)
					{
						num = -1613794805;
						num13 = -1613794805;
					}
					else
					{
						num = -1082780247;
						num13 = -1082780247;
					}
					continue;
					end_IL_0105:
					break;
				}
				continue;
				end_IL_0144:
				break;
			}
		}
		return null;
	}

	public static Area WholeMonitor(Area? near)
	{
		if (near.HasValue)
		{
			goto IL_0064;
		}
		goto IL_0100;
		IL_0064:
		int num = -623490702;
		goto IL_0069;
		IL_0069:
		nint num3 = default;
		MonitorInfo mi = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1404500779)) % 7)
			{
			case 6u:
			{
				int num6;
				int num7;
				if (num3 != IntPtr.Zero)
				{
					num6 = -1230856491;
					num7 = -1230856491;
				}
				else
				{
					num6 = -1143520214;
					num7 = -1143520214;
				}
				num = num6 ^ (int)(num2 * 2118855705);
				continue;
			}
			case 5u:
			{
				int num4;
				int num5;
				if (GetMonitorInfo(num3, ref mi))
				{
					num4 = 1823762447;
					num5 = 1823762447;
				}
				else
				{
					num4 = 1600669005;
					num5 = 1600669005;
				}
				num = num4 ^ ((int)num2 * -1485934962);
				continue;
			}
			case 4u:
				break;
			case 1u:
				goto IL_0097;
			case 3u:
				goto IL_0100;
			default:
				return new Area(0, 0, 1920, 1080);
			case 2u:
				return new Area(mi.Monitor.Left, mi.Monitor.Top, mi.Monitor.Right - mi.Monitor.Left, mi.Monitor.Bottom - mi.Monitor.Top);
			}
			break;
		}
		goto IL_0064;
		IL_0097:
		Area valueOrDefault = near.GetValueOrDefault();
		Point p = new Point
		{
			X = valueOrDefault.Left + valueOrDefault.Width / 2,
			Y = valueOrDefault.Top + valueOrDefault.Height / 2
		};
		goto IL_00d8;
		IL_00d8:
		mi = new MonitorInfo
		{
			Size = Marshal.SizeOf<MonitorInfo>()
		};
		num3 = MonitorFromPoint(p, 1u);
		num = -1933032524;
		goto IL_0069;
		IL_0100:
		p = default;
		goto IL_00d8;
	}

	private static HashSet<uint> TacPids()
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - _pidsAt < 2000L)
		{
			goto IL_008f;
		}
		goto IL_0145;
		IL_008f:
		int num = -1018152829;
		goto IL_010b;
		IL_010b:
		int num4 = default;
		Process process2 = default;
		Process[] processesByName = default;
		HashSet<uint> hashSet = default;
		while (true)
		{
			int num5;
			uint num2;
			switch ((num2 = (uint)(num ^ -56933867)) % 9)
			{
			case 6u:
				num4 = 0;
				num = (int)((num2 * 790839022) ^ 0x4B30F5A1);
				continue;
			case 5u:
				process2 = processesByName[num4];
				num = -1540589936;
				continue;
			case 4u:
				hashSet = new HashSet<uint>();
				num = ((int)num2 * -1335547527) ^ 0x3318FFCC;
				continue;
			case 3u:
				goto IL_0087;
			case 2u:
				break;
			case 1u:
				processesByName = Process.GetProcessesByName(_003CModule_003E.smethod_2<string>(1471859052));
				num = -649946415;
				continue;
			default:
			{
				Process process = process2;
				try
				{
					hashSet.Add((uint)process2.Id);
				}
				finally
				{
					if (process != null)
					{
						while (true)
						{
							IL_00fa:
							int num3 = -870178684;
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ -56933867)) % 3)
								{
								case 2u:
									goto IL_00c7;
								default:
									goto end_IL_00dc;
								case 0u:
									break;
								case 1u:
									goto end_IL_00dc;
								}
								goto IL_00fa;
								IL_00c7:
								((IDisposable)process).Dispose();
								num3 = (int)(num2 * 1601230869) ^ -367667602;
								continue;
								end_IL_00dc:
								break;
							}
							break;
						}
					}
				}
				num4++;
				goto IL_0061;
			}
			case 8u:
				goto IL_0145;
			case 7u:
				{
					return _pids;
				}
				IL_0087:
				if (num4 < processesByName.Length)
				{
					goto case 5u;
				}
				num5 = -176256286;
				goto IL_0066;
				IL_0066:
				switch ((num2 = (uint)(num5 ^ -56933867)) % 3)
				{
				case 0u:
					break;
				case 2u:
					goto IL_0087;
				default:
					return _pids = hashSet;
				}
				goto IL_0061;
				IL_0061:
				num5 = -1530193713;
				goto IL_0066;
			}
			break;
		}
		goto IL_008f;
		IL_0145:
		_pidsAt = tickCount;
		num = -973081063;
		goto IL_010b;
	}

	private static nint PubgWindow()
	{
		nint found = default;
		HashSet<uint> pids = default;
		while (true)
		{
			int num = -2127939829;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1465596358)) % 7)
				{
				case 6u:
					found = IntPtr.Zero;
					num = -1276168896;
					continue;
				case 5u:
				{
					int num3;
					int num4;
					if (pids.Count == 0)
					{
						num3 = -1503656676;
						num4 = -1503656676;
					}
					else
					{
						num3 = -791936533;
						num4 = -791936533;
					}
					num = num3 ^ (int)(num2 * 220253749);
					continue;
				}
				case 4u:
					EnumWindows((nint h, nint _) =>
					{
						if (!IsWindowVisible(h))
						{
							goto IL_001a;
						}
						goto IL_00c0;
						IL_001a:
						int num5 = -1910945669;
						goto IL_007d;
						IL_007d:
						StringBuilder stringBuilder = default;
						while (true)
						{
							switch ((uint)(num5 ^ -640258946) % 9u)
							{
							case 8u:
								break;
							case 7u:
								goto IL_0021;
							case 5u:
								stringBuilder = new StringBuilder(256);
								num5 = -1776048155;
								continue;
							case 0u:
								found = h;
								num5 = -1215786316;
								continue;
							case 1u:
								goto IL_00c0;
							case 2u:
								return true;
							case 3u:
								return true;
							case 4u:
								return true;
							default:
								return false;
							}
							break;
							IL_0021:
							GetWindowText(h, stringBuilder, 256);
							int num6;
							if (stringBuilder.ToString().StartsWith(_003CModule_003E.smethod_5<string>(-2119731717), StringComparison.Ordinal))
							{
								num5 = -1098150568;
								num6 = -1098150568;
							}
							else
							{
								num5 = -1819635567;
								num6 = -1819635567;
							}
						}
						goto IL_001a;
						IL_00c0:
						GetWindowThreadProcessId(h, out var pid);
						int num7;
						if (!pids.Contains(pid))
						{
							num5 = -1870610958;
							num7 = -1870610958;
						}
						else
						{
							num5 = -2015594240;
							num7 = -2015594240;
						}
						goto IL_007d;
					}, IntPtr.Zero);
					num = ((int)num2 * -1943220886) ^ 0x1FE672A3;
					continue;
				case 1u:
					pids = TacPids();
					num = (int)((num2 * 446962070) ^ 0x287BC6F7);
					continue;
				case 2u:
					break;
				case 0u:
					return IntPtr.Zero;
				default:
					return found;
				}
				break;
			}
		}
	}

	private static nint Surface(nint top)
	{
		nint found = default;
		while (true)
		{
			int num = 42644756;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x16233303)) % 3)
				{
				case 1u:
					goto IL_0008;
				case 2u:
					break;
				default:
					return found;
				}
				break;
				IL_0008:
				found = IntPtr.Zero;
				EnumChildWindows(top, (nint h, nint _) =>
				{
					if (!IsWindowVisible(h))
					{
						goto IL_0064;
					}
					goto IL_009a;
					IL_0064:
					int num3 = -1834620477;
					goto IL_0069;
					IL_0069:
					StringBuilder stringBuilder = default;
					while (true)
					{
						uint num4;
						switch ((num4 = (uint)(num3 ^ -1035271121)) % 8)
						{
						case 7u:
							break;
						case 6u:
							GetClassName(h, stringBuilder, 64);
							num3 = (int)(num4 * 2093897533) ^ -1864051306;
							continue;
						case 1u:
							found = h;
							num3 = -808522524;
							continue;
						case 0u:
							goto end_IL_0069;
						case 5u:
							goto IL_009a;
						case 2u:
							return true;
						default:
							return false;
						case 4u:
							return true;
						}
						int num5;
						if (stringBuilder.ToString() != _003CModule_003E.smethod_6<string>(252126560))
						{
							num3 = -460114251;
							num5 = -460114251;
						}
						else
						{
							num3 = -765724346;
							num5 = -765724346;
						}
						continue;
						end_IL_0069:
						break;
					}
					goto IL_0064;
					IL_009a:
					stringBuilder = new StringBuilder(64);
					num3 = -24251727;
					goto IL_0069;
				}, IntPtr.Zero);
				num = (int)(num2 * 1648092309) ^ -2009153037;
			}
		}
	}

	[DllImport("user32.dll")]
	private static extern bool EnumWindows(EnumProc proc, nint lParam);

	[DllImport("user32.dll")]
	private static extern bool EnumChildWindows(nint parent, EnumProc proc, nint lParam);

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(nint h, out uint pid);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern int GetWindowText(nint h, StringBuilder s, int n);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern int GetClassName(nint h, StringBuilder s, int n);

	[DllImport("user32.dll")]
	private static extern bool IsWindowVisible(nint h);

	[DllImport("user32.dll")]
	private static extern bool IsIconic(nint h);

	[DllImport("user32.dll")]
	private static extern bool GetWindowRect(nint h, out Rect r);

	[DllImport("user32.dll")]
	private static extern nint MonitorFromPoint(Point p, uint flags);

	[DllImport("user32.dll")]
	private static extern bool GetMonitorInfo(nint m, ref MonitorInfo mi);

	[DllImport("user32.dll")]
	private static extern nint GetDC(nint hwnd);

	[DllImport("user32.dll")]
	private static extern int ReleaseDC(nint hwnd, nint dc);

	[DllImport("gdi32.dll")]
	private static extern nint CreateCompatibleDC(nint dc);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteDC(nint dc);

	[DllImport("gdi32.dll")]
	private static extern nint CreateDIBSection(nint dc, ref BitmapInfoHeader bmi, uint usage, out nint bits, nint section, uint offset);

	[DllImport("gdi32.dll")]
	private static extern nint SelectObject(nint dc, nint obj);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteObject(nint obj);

	[DllImport("user32.dll")]
	private static extern bool PrintWindow(nint h, nint dc, uint flags);

	[DllImport("gdi32.dll")]
	private static extern int SetStretchBltMode(nint dc, int mode);

	[DllImport("gdi32.dll")]
	private static extern bool StretchBlt(nint dest, int x, int y, int w, int h, nint src, int sx, int sy, int sw, int sh, uint rop);

	static TacGameView()
	{
		while (true)
		{
			int num = 1693390764;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7FE4A0E1)) % 3)
				{
				case 1u:
					goto IL_000c;
				default:
					return;
				case 0u:
					break;
				case 2u:
					return;
				}
				break;
				IL_000c:
				_pidsAt = -4611686018427387904L;
				num = ((int)num2 * -2025216270) ^ 0x4FC92507;
			}
		}
	}
}
