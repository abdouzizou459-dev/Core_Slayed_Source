using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace PanelLoop.Core.Tac;

public static class TacApps
{
	public static readonly HashSet<string> Hidden = new HashSet<string>(StringComparer.Ordinal)
	{
		_003CModule_003E.smethod_2<string>(1095167630),
		_003CModule_003E.smethod_4<string>(-1692356986),
		_003CModule_003E.smethod_3<string>(922835532),
		_003CModule_003E.smethod_2<string>(670875097),
		_003CModule_003E.smethod_4<string>(-1213158542),
		_003CModule_003E.smethod_6<string>(-159099168),
		_003CModule_003E.smethod_4<string>(723907940),
		_003CModule_003E.smethod_3<string>(1980958568),
		_003CModule_003E.smethod_4<string>(-1633992874),
		_003CModule_003E.smethod_6<string>(-1761541430),
		_003CModule_003E.smethod_3<string>(-1813136032),
		_003CModule_003E.smethod_4<string>(-1104417476),
		_003CModule_003E.smethod_3<string>(564431323)
	};

	public static readonly HashSet<string> Protected = new HashSet<string>(StringComparer.Ordinal)
	{
		_003CModule_003E.smethod_4<string>(-839629777),
		_003CModule_003E.smethod_2<string>(1888611315)
	};

	public static List<TacAppInfo> Query(TacAdb adb)
	{
		TacAdb.Result result = adb.Shell(_003CModule_003E.smethod_5<string>(-909453354), _003CModule_003E.smethod_2<string>(-875766451), _003CModule_003E.smethod_2<string>(2040296358), _003CModule_003E.smethod_4<string>(785343439), _003CModule_003E.smethod_3<string>(-2087080923), _003CModule_003E.smethod_5<string>(-536576438), _003CModule_003E.smethod_6<string>(-1078477923), _003CModule_003E.smethod_3<string>(573791881));
		string[] array = default;
		int num6 = default;
		List<TacAppInfo> list = default;
		Match match = default;
		Dictionary<string, string> dictionary = default;
		HashSet<string> hashSet = default;
		string text4 = default;
		HashSet<string> hashSet2 = default;
		string value3 = default;
		string text3 = default;
		string text2 = default;
		string value2 = default;
		string activity = default;
		string value = default;
		string text = default;
		while (true)
		{
			int num = -343779449;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1157924079)) % 29)
				{
				case 28u:
					array = result.Output.Split('\n');
					num6 = 0;
					num = (int)(num2 * 1863153161) ^ -1655103333;
					continue;
				case 27u:
					num = ((int)num2 * -1495557775) ^ 0x4CB427DB;
					continue;
				case 26u:
					num6++;
					num = -1957873675;
					continue;
				case 25u:
					result = adb.Shell(_003CModule_003E.smethod_4<string>(135968430), _003CModule_003E.smethod_3<string>(-1323255419), _003CModule_003E.smethod_4<string>(145799972), _003CModule_003E.smethod_3<string>(508053679));
					num = -252927739;
					continue;
				case 24u:
					list = new List<TacAppInfo>();
					num = ((int)num2 * -316355282) ^ 0x63A55AB5;
					continue;
				case 23u:
				{
					match = Regex.Match(array[num6].Trim(), _003CModule_003E.smethod_5<string>(495717843));
					int num15;
					if (match.Success)
					{
						num = -374605710;
						num15 = -374605710;
					}
					else
					{
						num = -1334018872;
						num15 = -1334018872;
					}
					continue;
				}
				case 22u:
				{
					string output2 = result.Output;
					dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
					array = output2.Split('\n');
					num6 = 0;
					num = (int)(num2 * 254166436) ^ -1017620404;
					continue;
				}
				case 21u:
					num6++;
					num = -2113211003;
					continue;
				case 20u:
					num = (int)(num2 * 1398086069) ^ -1107447047;
					continue;
				case 19u:
					hashSet.Add(text4.Substring(_003CModule_003E.smethod_2<string>(-1524880382).Length));
					num = -945182169;
					continue;
				case 18u:
					num = (int)(num2 * 1554997289) ^ -1766607835;
					continue;
				case 17u:
					hashSet = new HashSet<string>(StringComparer.Ordinal);
					num = ((int)num2 * -1816352849) ^ 0x369C254B;
					continue;
				case 16u:
					num6++;
					num = -1762073560;
					continue;
				case 15u:
					hashSet2 = new HashSet<string>(StringComparer.Ordinal);
					num = (int)(num2 * 1389701362) ^ -1739198748;
					continue;
				case 14u:
				{
					int num7;
					if (num6 >= array.Length)
					{
						num = -1500762348;
						num7 = -1500762348;
					}
					else
					{
						num = -1977315940;
						num7 = -1977315940;
					}
					continue;
				}
				case 13u:
				{
					int num16;
					if (num6 >= array.Length)
					{
						num = -1780316969;
						num16 = -1780316969;
					}
					else
					{
						num = -25987632;
						num16 = -25987632;
					}
					continue;
				}
				case 12u:
					dictionary[value3] = match.Groups[2].Value;
					num = ((int)num2 * -929285085) ^ 0x1D81D93E;
					continue;
				case 11u:
				{
					text3 = array[num6].Trim();
					int num14;
					if (text3.Length > 0)
					{
						num = -1037584084;
						num14 = -1037584084;
					}
					else
					{
						num = -1768115292;
						num14 = -1768115292;
					}
					continue;
				}
				case 10u:
					text4 = array[num6].Trim();
					num = -750453964;
					continue;
				case 9u:
					array = result.Output.Split('\n');
					num6 = 0;
					num = ((int)num2 * -1237638227) ^ -1865648830;
					continue;
				case 8u:
				{
					int num13;
					if (text4.StartsWith(_003CModule_003E.smethod_3<string>(1074664577), StringComparison.Ordinal))
					{
						num = -1909045581;
						num13 = -1909045581;
					}
					else
					{
						num = -945182169;
						num13 = -945182169;
					}
					continue;
				}
				case 7u:
				{
					int num11;
					int num12;
					if (!Hidden.Contains(value3))
					{
						num11 = -1361312392;
						num12 = -1361312392;
					}
					else
					{
						num11 = -1731096387;
						num12 = -1731096387;
					}
					num = num11 ^ (int)(num2 * 248610537);
					continue;
				}
				case 5u:
					result = adb.Shell(_003CModule_003E.smethod_4<string>(-1993391707), _003CModule_003E.smethod_2<string>(2130456209), _003CModule_003E.smethod_3<string>(159010028), _003CModule_003E.smethod_4<string>(-549653601));
					num = -1485982918;
					continue;
				case 4u:
				{
					int num9;
					int num10;
					if (dictionary.ContainsKey(value3))
					{
						num9 = -1792753392;
						num10 = -1792753392;
					}
					else
					{
						num9 = -633595813;
						num10 = -633595813;
					}
					num = num9 ^ (int)(num2 * 788719706);
					continue;
				}
				case 2u:
					hashSet2.Add(text3.Split(':')[0]);
					num = (int)(num2 * 822255055) ^ -645477385;
					continue;
				case 1u:
					value3 = match.Groups[1].Value;
					num = (int)((num2 * 1020987434) ^ 0x68689C82);
					continue;
				case 0u:
				{
					int num8;
					if (num6 >= array.Length)
					{
						num = -1838596568;
						num8 = -1838596568;
					}
					else
					{
						num = -1739675941;
						num8 = -1739675941;
					}
					continue;
				}
				case 3u:
					break;
				default:
				{
					using (Dictionary<string, string>.Enumerator enumerator = dictionary.GetEnumerator())
					{
						while (true)
						{
							IL_0691:
							int num3;
							int num4;
							if (!enumerator.MoveNext())
							{
								num3 = -244924649;
								num4 = -244924649;
							}
							else
							{
								num3 = -2044981958;
								num4 = -2044981958;
							}
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ -1157924079)) % 9)
								{
								case 7u:
									num3 = -2044981958;
									continue;
								case 6u:
									result = adb.Shell(_003CModule_003E.smethod_6<string>(-1907352966), _003CModule_003E.smethod_5<string>(-567246925), text2);
									num3 = -1459946455;
									continue;
								case 5u:
								{
									enumerator.Current.Deconstruct(out var key, out value2);
									text2 = key;
									num3 = -289002281;
									continue;
								}
								case 4u:
									activity = value2;
									num3 = (int)(num2 * 409501104) ^ -98390357;
									continue;
								case 3u:
									list.Add(new TacAppInfo(text2, activity, value, text, hashSet.Contains(text2), hashSet2.Contains(text2)));
									num3 = -1300666629;
									continue;
								case 1u:
									text = "";
									num3 = ((int)num2 * -975501288) ^ -1920487962;
									continue;
								case 0u:
								{
									string output = result.Output;
									value = Regex.Match(output, _003CModule_003E.smethod_5<string>(595819834)).Groups[1].Value;
									text = Regex.Match(output, _003CModule_003E.smethod_4<string>(665543828)).Groups[1].Value;
									int num5;
									if (!(text == _003CModule_003E.smethod_3<string>(639530083)))
									{
										num3 = -1462421738;
										num5 = -1462421738;
									}
									else
									{
										num3 = -1023699237;
										num5 = -1023699237;
									}
									continue;
								}
								default:
									goto end_IL_064b;
								case 8u:
									break;
								case 2u:
									goto end_IL_064b;
								}
								goto IL_0691;
								continue;
								end_IL_064b:
								break;
							}
							break;
						}
					}
					return list;
				}
				}
				break;
			}
		}
	}

	public static bool CanUninstall(string package, bool isThirdParty)
	{
		if (isThirdParty)
		{
			while (true)
			{
				int num = -1255027960;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -178584071)) % 4)
					{
					case 1u:
					{
						int num3;
						int num4;
						if (!Protected.Contains(package))
						{
							num3 = -1674061724;
							num4 = -1674061724;
						}
						else
						{
							num3 = -1240674363;
							num4 = -1240674363;
						}
						num = num3 ^ (int)(num2 * 1640920291);
						continue;
					}
					case 0u:
						break;
					case 2u:
						return !Hidden.Contains(package);
					default:
						goto end_IL_0052;
					}
					break;
				}
				continue;
				end_IL_0052:
				break;
			}
		}
		return false;
	}
}
