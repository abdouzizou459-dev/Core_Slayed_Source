using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace PanelLoop.Core.Tac;

public static class PubgEngineIni
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_1
	{
		public string section;

		internal bool _003CSetFrameRateCaps_003Eb__0(string l)
		{
			return l.Trim().Equals(section, StringComparison.OrdinalIgnoreCase);
		}
	}

	public const string FileName = "Engine.ini";

	public static readonly string[] Sections = new string[2]
	{
		_003CModule_003E.smethod_2<string>(1571132167),
		_003CModule_003E.smethod_4<string>(787180064)
	};

	public static readonly string[] Caps = new string[7]
	{
		_003CModule_003E.smethod_2<string>(-1200600888),
		_003CModule_003E.smethod_3<string>(1457887410),
		_003CModule_003E.smethod_5<string>(-1230287594),
		_003CModule_003E.smethod_6<string>(227808161),
		_003CModule_003E.smethod_5<string>(-490328775),
		_003CModule_003E.smethod_2<string>(1815104998),
		_003CModule_003E.smethod_6<string>(-683820781)
	}.Select((string q) => _003CModule_003E.smethod_5<string>(-670972220) + q).ToArray();

	public static string SetFrameRateCaps(string? existing, int fps)
	{
		List<string> list = default;
		int num3 = default;
		int num10 = default;
		int num18 = default;
		int fps2 = default;
		int num5 = default;
		string[] sections = default;
		_003C_003Ec__DisplayClass3_1 obj = default;
		while (true)
		{
			int num = 1575909806;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7DEF2DFB)) % 27)
				{
				case 26u:
				{
					int num11;
					int num12;
					if (list[num3].TrimStart().StartsWith('['))
					{
						num11 = 1296316442;
						num12 = 1296316442;
					}
					else
					{
						num11 = 602267949;
						num12 = 602267949;
					}
					num = num11 ^ (int)(num2 * 2052552616);
					continue;
				}
				case 25u:
					num3 = num10 + 1;
					num = 2079838957;
					continue;
				case 24u:
					list.RemoveAt(num18);
					num = (int)(num2 * 1480639684) ^ -2072374352;
					continue;
				case 23u:
					list.InsertRange(num10 + 1, Caps.Select((string c) =>
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
						while (true)
						{
							int num23 = 351448821;
							while (true)
							{
								uint num24;
								switch ((num24 = (uint)(num23 ^ 0x778427B4)) % 4)
								{
								case 2u:
									defaultInterpolatedStringHandler.AppendFormatted(fps2);
									num23 = ((int)num24 * -519276194) ^ 0x6912894B;
									continue;
								case 1u:
									defaultInterpolatedStringHandler.AppendFormatted(c);
									defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-236836413));
									num23 = 1402339086;
									continue;
								case 0u:
									break;
								default:
									return defaultInterpolatedStringHandler.ToStringAndClear();
								}
								break;
							}
						}
					}));
					num = 1798151630;
					continue;
				case 22u:
				{
					int num15;
					if (num5 >= sections.Length)
					{
						num = 1248522379;
						num15 = 1248522379;
					}
					else
					{
						num = 640623721;
						num15 = 640623721;
					}
					continue;
				}
				case 21u:
					num10 = list.Count - 1;
					num = (int)(num2 * 1093746062) ^ -866096929;
					continue;
				case 20u:
					list.Add(obj.section);
					num = 261143889;
					continue;
				case 19u:
					fps2 = fps;
					list = (existing ?? "").Replace(_003CModule_003E.smethod_5<string>(1745844972), _003CModule_003E.smethod_4<string>(596128930)).Split('\n').ToList();
					num = 230929874;
					continue;
				case 18u:
				{
					int num22;
					if (!IsCap(list[num18]))
					{
						num = 1900633300;
						num22 = 1900633300;
					}
					else
					{
						num = 1697664722;
						num22 = 1697664722;
					}
					continue;
				}
				case 17u:
					num18--;
					num = 1668569048;
					continue;
				case 16u:
				{
					int num16;
					int num17;
					if (list.Count > 0)
					{
						num16 = -1120893039;
						num17 = -1120893039;
					}
					else
					{
						num16 = -1473504861;
						num17 = -1473504861;
					}
					num = num16 ^ (int)(num2 * 994991122);
					continue;
				}
				case 15u:
				{
					List<string> list2 = list;
					int num6;
					int num7;
					if (list2[list2.Count - 1].Length == 0)
					{
						num6 = 621802976;
						num7 = 621802976;
					}
					else
					{
						num6 = 1105021737;
						num7 = 1105021737;
					}
					num = num6 ^ ((int)num2 * -1809343171);
					continue;
				}
				case 14u:
					sections = Sections;
					num5 = 0;
					num = 639066252;
					continue;
				case 13u:
					num = (int)(num2 * 1564053667) ^ -1980808202;
					continue;
				case 12u:
				{
					int num20;
					int num21;
					if (num10 >= 0)
					{
						num20 = -2055818453;
						num21 = -2055818453;
					}
					else
					{
						num20 = -1355098545;
						num21 = -1355098545;
					}
					num = num20 ^ ((int)num2 * -1263471409);
					continue;
				}
				case 10u:
					list.RemoveAt(list.Count - 1);
					num = (int)((num2 * 1744851832) ^ 0x79EF29A9);
					continue;
				case 9u:
				{
					int num19;
					if (num18 <= num10)
					{
						num = 806579648;
						num19 = 806579648;
					}
					else
					{
						num = 2047627239;
						num19 = 2047627239;
					}
					continue;
				}
				case 7u:
					num3++;
					num = 2079838957;
					continue;
				case 6u:
					obj = new _003C_003Ec__DisplayClass3_1();
					obj.section = sections[num5];
					num10 = list.FindIndex(obj._003CSetFrameRateCaps_003Eb__0);
					num = 1973758771;
					continue;
				case 5u:
					num18 = num3 - 1;
					num = 1668569048;
					continue;
				case 4u:
					num5++;
					num = (int)(num2 * 1879041519) ^ -605492408;
					continue;
				case 3u:
				{
					List<string> list3 = list;
					int num13;
					int num14;
					if (list3[list3.Count - 1].Trim().Length <= 0)
					{
						num13 = 366394120;
						num14 = 366394120;
					}
					else
					{
						num13 = 1203239851;
						num14 = 1203239851;
					}
					num = num13 ^ ((int)num2 * -941695130);
					continue;
				}
				case 2u:
				{
					int num8;
					int num9;
					if (list.Count > 0)
					{
						num8 = -1898966328;
						num9 = -1898966328;
					}
					else
					{
						num8 = -1951639310;
						num9 = -1951639310;
					}
					num = num8 ^ (int)(num2 * 399267634);
					continue;
				}
				case 1u:
				{
					int num4;
					if (num3 >= list.Count)
					{
						num = 1163079722;
						num4 = 1163079722;
					}
					else
					{
						num = 893165781;
						num4 = 893165781;
					}
					continue;
				}
				case 0u:
					list.Add("");
					num = (int)(num2 * 271567348) ^ -1940010494;
					continue;
				case 8u:
					break;
				default:
					return string.Join(_003CModule_003E.smethod_4<string>(596128930), list) + _003CModule_003E.smethod_6<string>(661204541);
				}
				break;
			}
		}
	}

	public static string? RemoveCaps(string text)
	{
		List<string> list = text.Replace(_003CModule_003E.smethod_2<string>(1938155382), _003CModule_003E.smethod_5<string>(-896895598)).Split('\n').ToList();
		int num3 = default;
		string text2 = default;
		List<string> list2 = default;
		int num5 = default;
		while (true)
		{
			int num = -311975422;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -2095235905)) % 19)
				{
				case 18u:
					num3++;
					num = -977016779;
					continue;
				case 17u:
				{
					int num12;
					if (num3 >= list.Count)
					{
						num = -1264538246;
						num12 = -1264538246;
					}
					else
					{
						num = -187364932;
						num12 = -187364932;
					}
					continue;
				}
				case 16u:
				{
					text2 = string.Join(_003CModule_003E.smethod_5<string>(-896895598), list2).Trim('\n');
					int num9;
					if (text2.Trim().Length != 0)
					{
						num = -468302633;
						num9 = -468302633;
					}
					else
					{
						num = -1434739167;
						num9 = -1434739167;
					}
					continue;
				}
				case 15u:
				{
					int num11;
					if (num5 < list.Count)
					{
						num = -1321827078;
						num11 = -1321827078;
					}
					else
					{
						num = -747745221;
						num11 = -747745221;
					}
					continue;
				}
				case 14u:
				{
					int num13;
					int num14;
					if (list[num3].Trim().Length == 0)
					{
						num13 = 828478716;
						num14 = 828478716;
					}
					else
					{
						num13 = 1060212882;
						num14 = 1060212882;
					}
					num = num13 ^ (int)(num2 * 40739320);
					continue;
				}
				case 13u:
					list.RemoveAll(IsCap);
					list2 = new List<string>();
					num = -1174045670;
					continue;
				case 12u:
					num5 = num3 - 1;
					num = -119866744;
					continue;
				case 11u:
					num3 = num5 + 1;
					num = ((int)num2 * -1950847751) ^ -1164580300;
					continue;
				case 10u:
				{
					int num6;
					if (!list[num5].TrimStart().StartsWith('['))
					{
						num = -962659892;
						num6 = -962659892;
					}
					else
					{
						num = -644867082;
						num6 = -644867082;
					}
					continue;
				}
				case 8u:
				{
					int num10;
					if (list.Any(IsCap))
					{
						num = -2126517643;
						num10 = -2126517643;
					}
					else
					{
						num = -664088236;
						num10 = -664088236;
					}
					continue;
				}
				case 7u:
					num5++;
					num = -1898766193;
					continue;
				case 6u:
					num5 = 0;
					num = (int)(num2 * 842343448) ^ -782933001;
					continue;
				case 5u:
					list2.Add(list[num5]);
					num = -119866744;
					continue;
				case 2u:
				{
					int num7;
					int num8;
					if (!list[num3].TrimStart().StartsWith('['))
					{
						num7 = 466493864;
						num8 = 466493864;
					}
					else
					{
						num7 = 1895160855;
						num8 = 1895160855;
					}
					num = num7 ^ ((int)num2 * -220778130);
					continue;
				}
				case 1u:
				{
					int num4;
					if (num3 >= list.Count)
					{
						num = -1381694349;
						num4 = -1381694349;
					}
					else
					{
						num = -879471647;
						num4 = -879471647;
					}
					continue;
				}
				case 4u:
					break;
				default:
					return null;
				case 3u:
					return text2 + _003CModule_003E.smethod_2<string>(-1013342432);
				case 9u:
					return text;
				}
				break;
			}
		}
	}

	private static bool IsCap(string line)
	{
		int num = line.IndexOf('=');
		if (num > 0)
		{
			return Caps.Contains(line.Substring(0, num).Trim(), StringComparer.OrdinalIgnoreCase);
		}
		return false;
	}

	public static Dictionary<string, string> CapsIn(string? text, string section)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		string text2 = default;
		string[] array = default;
		int num4 = default;
		int num3 = default;
		bool flag = default;
		while (true)
		{
			int num = 1609451195;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x258263FD)) % 16)
				{
				case 15u:
					text2 = array[num4].Trim();
					num = 507160650;
					continue;
				case 14u:
				{
					int num11;
					int num12;
					if (num3 > 0)
					{
						num11 = 199360872;
						num12 = 199360872;
					}
					else
					{
						num11 = 821401972;
						num12 = 821401972;
					}
					num = num11 ^ ((int)num2 * -2136197940);
					continue;
				}
				case 13u:
				{
					int num7;
					int num8;
					if (!Caps.Contains(text2.Substring(0, num3).Trim(), StringComparer.OrdinalIgnoreCase))
					{
						num7 = -672033758;
						num8 = -672033758;
					}
					else
					{
						num7 = -1730480321;
						num8 = -1730480321;
					}
					num = num7 ^ ((int)num2 * -1415676522);
					continue;
				}
				case 12u:
					dictionary[text2.Substring(0, num3).Trim()] = text2.Substring(num3 + 1).Trim();
					num = (int)((num2 * 503288779) ^ 0x1982F7C8);
					continue;
				case 11u:
				{
					int num13;
					if (num4 < array.Length)
					{
						num = 18063522;
						num13 = 18063522;
					}
					else
					{
						num = 1615692185;
						num13 = 1615692185;
					}
					continue;
				}
				case 10u:
					array = (text ?? "").Replace(_003CModule_003E.smethod_6<string>(-1738707665), _003CModule_003E.smethod_3<string>(1234436951)).Split('\n');
					num = 1424290965;
					continue;
				case 9u:
				{
					int num9;
					int num10;
					if (flag)
					{
						num9 = -891274022;
						num10 = -891274022;
					}
					else
					{
						num9 = -1972237755;
						num10 = -1972237755;
					}
					num = num9 ^ ((int)num2 * -683586255);
					continue;
				}
				case 8u:
					num4 = 0;
					num = (int)((num2 * 2097778829) ^ 0x329C7D2E);
					continue;
				case 7u:
				{
					int num5;
					int num6;
					if (text2.StartsWith('['))
					{
						num5 = 1952649594;
						num6 = 1952649594;
					}
					else
					{
						num5 = 1307205736;
						num6 = 1307205736;
					}
					num = num5 ^ (int)(num2 * 1786929747);
					continue;
				}
				case 6u:
					flag = false;
					num = ((int)num2 * -997234368) ^ 0x714FD317;
					continue;
				case 3u:
					num = ((int)num2 * -1278207452) ^ 0x1EBB7D30;
					continue;
				case 2u:
					flag = text2.Equals(section, StringComparison.OrdinalIgnoreCase);
					num = (int)((num2 * 942308837) ^ 0x2A141CD4);
					continue;
				case 1u:
					num4++;
					num = 2010093926;
					continue;
				case 0u:
					num3 = text2.IndexOf('=');
					num = 932034900;
					continue;
				case 5u:
					break;
				default:
					return dictionary;
				}
				break;
			}
		}
	}

	public static string Describe(string? text)
	{
		Dictionary<string, string> caps = default;
		while (true)
		{
			int num = -432693206;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1780135675)) % 7)
				{
				case 6u:
					caps = CapsIn(text, Sections[0]);
					num = -1395966715;
					continue;
				case 5u:
				{
					int num5;
					int num6;
					if (text != null)
					{
						num5 = 923386878;
						num6 = 923386878;
					}
					else
					{
						num5 = 133813239;
						num6 = 133813239;
					}
					num = num5 ^ (int)(num2 * 2046058662);
					continue;
				}
				case 4u:
				{
					int num3;
					int num4;
					if (caps.Count == 0)
					{
						num3 = 1974221792;
						num4 = 1974221792;
					}
					else
					{
						num3 = 1039792085;
						num4 = 1039792085;
					}
					num = num3 ^ ((int)num2 * -343777014);
					continue;
				}
				case 0u:
					break;
				default:
					return _003CModule_003E.smethod_4<string>(1472802095);
				case 2u:
					return _003CModule_003E.smethod_2<string>(900738866) + string.Join(_003CModule_003E.smethod_6<string>(-1269293876), Caps.Select((string c) => c.Substring(_003CModule_003E.smethod_4<string>(-126982644).Length) + _003CModule_003E.smethod_3<string>(-654881316) + caps.GetValueOrDefault(c, _003CModule_003E.smethod_6<string>(-1048557458))));
				case 3u:
					return _003CModule_003E.smethod_5<string>(1559406514);
				}
				break;
			}
		}
	}
}
