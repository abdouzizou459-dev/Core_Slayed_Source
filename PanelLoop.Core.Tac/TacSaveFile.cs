using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public static class TacSaveFile
{
	public const int MinFps = 2;

	public const int MaxFps = 8;

	public const int MinQuality = 1;

	public const int MaxQuality = 6;

	private static readonly byte[] ClassMarker = Encoding.ASCII.GetBytes(_003CModule_003E.smethod_3<string>(-1376238560));

	private static readonly string[] ReadKeys;

	public static readonly string[] SensitivityKeys;

	public const string FpsFineTune = "FPSFineTuneSwitch";

	public static void Validate(byte[] bytes)
	{
		if (bytes.Length >= 1024)
		{
			while (true)
			{
				int num = 1081372139;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x61EF3569)) % 4)
					{
					case 2u:
					{
						int num3;
						int num4;
						if (bytes.AsSpan().IndexOf(ClassMarker) < 0)
						{
							num3 = 124053742;
							num4 = 124053742;
						}
						else
						{
							num3 = 1064951724;
							num4 = 1064951724;
						}
						num = num3 ^ ((int)num2 * -1007150959);
						continue;
					}
					default:
						return;
					case 0u:
						break;
					case 1u:
						goto end_IL_0064;
					case 3u:
						return;
					}
					break;
				}
				continue;
				end_IL_0064:
				break;
			}
		}
		throw new TacException(_003CModule_003E.smethod_2<string>(253197929));
	}

	public static TacGraphicsValues Read(byte[] bytes)
	{
		TacGraphicsValues tacGraphicsValues = new TacGraphicsValues();
		int num3 = default;
		string[] readKeys = default;
		string text = default;
		int valueOffset = default;
		string type = default;
		while (true)
		{
			int num = -708221025;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1173094602)) % 9)
				{
				case 7u:
				{
					int num5;
					if (num3 >= readKeys.Length)
					{
						num = -972236502;
						num5 = -972236502;
					}
					else
					{
						num = -967144748;
						num5 = -967144748;
					}
					continue;
				}
				case 6u:
				{
					text = readKeys[num3];
					int num4;
					if (TryFind(bytes, text, out valueOffset, out type))
					{
						num = -707507309;
						num4 = -707507309;
					}
					else
					{
						num = -154236045;
						num4 = -154236045;
					}
					continue;
				}
				case 5u:
					num3++;
					num = -1913718737;
					continue;
				case 4u:
					tacGraphicsValues.Values[text] = ((type == _003CModule_003E.smethod_5<string>(1163589584)) ? bytes[valueOffset] : BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(valueOffset, 4)));
					num = -154236045;
					continue;
				case 2u:
					readKeys = ReadKeys;
					num = (int)(num2 * 444720113) ^ -1201377222;
					continue;
				case 1u:
					num3 = 0;
					num = (int)((num2 * 149292753) ^ 0x381C225B);
					continue;
				case 0u:
					num = (int)(num2 * 1108541471) ^ -678314089;
					continue;
				case 3u:
					break;
				default:
					return tacGraphicsValues;
				}
				break;
			}
		}
	}

	public static Version? GameVersion(byte[] bytes)
	{
		byte[] bytes2 = Encoding.ASCII.GetBytes(_003CModule_003E.smethod_4<string>(-1331746668));
		int num4 = default;
		int num3 = default;
		int num10 = default;
		int num5 = default;
		Version result = default;
		bool flag = default;
		while (true)
		{
			int num = 1702275821;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x68BD78A2)) % 27)
				{
				case 26u:
				{
					int num8;
					int num9;
					if (num4 <= bytes.Length - num3)
					{
						num8 = 996940504;
						num9 = 996940504;
					}
					else
					{
						num8 = 693668453;
						num9 = 693668453;
					}
					num = num8 ^ ((int)num2 * -1356308015);
					continue;
				}
				case 24u:
					num10++;
					num = 1297579433;
					continue;
				case 22u:
				{
					int num21;
					int num22;
					if (num4 > bytes.Length - 4)
					{
						num21 = -1508099446;
						num22 = -1508099446;
					}
					else
					{
						num21 = -339036179;
						num22 = -339036179;
					}
					num = num21 ^ (int)(num2 * 963309110);
					continue;
				}
				case 21u:
				{
					int num15;
					int num16;
					if (!Version.TryParse(Encoding.ASCII.GetString(bytes, num4, num5 - 1), out result))
					{
						num15 = -265147067;
						num16 = -265147067;
					}
					else
					{
						num15 = -2027134559;
						num16 = -2027134559;
					}
					num = num15 ^ ((int)num2 * -1216979906);
					continue;
				}
				case 20u:
				{
					int num27;
					if (num3 == _003CModule_003E.smethod_5<string>(1909343416).Length + 1)
					{
						num = 1816306241;
						num27 = 1816306241;
					}
					else
					{
						num = 1309752374;
						num27 = 1309752374;
					}
					continue;
				}
				case 19u:
					num4 = num10 + bytes2.Length + 1;
					num = ((int)num2 * -642460750) ^ 0x5CBA2138;
					continue;
				case 18u:
					flag = false;
					num = 1401985303;
					continue;
				case 17u:
				{
					num4 += num3 + 8 + 1;
					int num12;
					int num13;
					if (num4 <= bytes.Length - 4)
					{
						num12 = -1152365393;
						num13 = -1152365393;
					}
					else
					{
						num12 = -1092002860;
						num13 = -1092002860;
					}
					num = num12 ^ (int)(num2 * 1462478182);
					continue;
				}
				case 16u:
				{
					int num25;
					int num26;
					if (bytes[num10 + bytes2.Length] != 0)
					{
						num25 = -1008306525;
						num26 = -1008306525;
					}
					else
					{
						num25 = -928118393;
						num26 = -928118393;
					}
					num = num25 ^ ((int)num2 * -1214480397);
					continue;
				}
				case 15u:
				{
					int num20;
					if (!flag)
					{
						num = 1954608002;
						num20 = 1954608002;
					}
					else
					{
						num = 1309752374;
						num20 = 1309752374;
					}
					continue;
				}
				case 14u:
					num = (int)(num2 * 686833894) ^ -368541439;
					continue;
				case 13u:
					num10 = 4;
					num = (int)((num2 * 1982068174) ^ 0xAD6B96C);
					continue;
				case 12u:
					flag = true;
					num = 1401985303;
					continue;
				case 11u:
				{
					int num11;
					if (BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(num10 - 4, 4)) != bytes2.Length + 1)
					{
						num = 1309752374;
						num11 = 1309752374;
					}
					else
					{
						num = 780766581;
						num11 = 780766581;
					}
					continue;
				}
				case 10u:
				{
					int num28;
					int num29;
					if (num5 > 32)
					{
						num28 = -120920888;
						num29 = -120920888;
					}
					else
					{
						num28 = -1884286022;
						num29 = -1884286022;
					}
					num = num28 ^ (int)(num2 * 2076255037);
					continue;
				}
				case 9u:
				{
					int num23;
					int num24;
					if (!bytes.AsSpan(num10, bytes2.Length).SequenceEqual(bytes2))
					{
						num23 = 1169169936;
						num24 = 1169169936;
					}
					else
					{
						num23 = 767029203;
						num24 = 767029203;
					}
					num = num23 ^ ((int)num2 * -797426102);
					continue;
				}
				case 8u:
				{
					int num18;
					int num19;
					if (num4 > bytes.Length - num5)
					{
						num18 = 175072310;
						num19 = 175072310;
					}
					else
					{
						num18 = 639938006;
						num19 = 639938006;
					}
					num = num18 ^ ((int)num2 * -1154338624);
					continue;
				}
				case 7u:
				{
					int num17;
					if (Encoding.ASCII.GetString(bytes, num4, num3 - 1) != _003CModule_003E.smethod_2<string>(-1634931590))
					{
						num = 1309752374;
						num17 = 1309752374;
					}
					else
					{
						num = 1905530985;
						num17 = 1905530985;
					}
					continue;
				}
				case 6u:
					num5 = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(num4, 4));
					num = ((int)num2 * -510255057) ^ 0x5DD74B44;
					continue;
				case 5u:
				{
					int num14;
					if (num10 > bytes.Length - bytes2.Length - 1)
					{
						num = 1592999393;
						num14 = 1592999393;
					}
					else
					{
						num = 87035815;
						num14 = 87035815;
					}
					continue;
				}
				case 3u:
				{
					int num6;
					int num7;
					if (num5 >= 2)
					{
						num6 = 1224838879;
						num7 = 1224838879;
					}
					else
					{
						num6 = 648218009;
						num7 = 648218009;
					}
					num = num6 ^ (int)(num2 * 1914078468);
					continue;
				}
				case 2u:
					num4 += 4;
					num = (int)(num2 * 1362578122) ^ -1266323495;
					continue;
				case 1u:
					num3 = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(num4, 4));
					num4 += 4;
					num = (int)((num2 * 750476502) ^ 0x45CB0152);
					continue;
				case 0u:
					break;
				case 4u:
					return result;
				case 23u:
					return null;
				default:
					return null;
				}
				break;
			}
		}
	}

	public static bool OwnPages(byte[] bytes)
	{
		Version version = GameVersion(bytes);
		if ((object)version != null)
		{
			return version >= new Version(4, 7);
		}
		return false;
	}

	public static int Patch(byte[] bytes, TacGraphicsChoice choice)
	{
		TacGraphicsChoice tacGraphicsChoice = choice.Clamped();
		bool flag = OwnPages(bytes);
		int num = 0;
		num = 0 + SetInt(bytes, _003CModule_003E.smethod_2<string>(1807194766), tacGraphicsChoice.BattleFps);
		if (!flag)
		{
			num += SetInt(bytes, _003CModule_003E.smethod_6<string>(-1104191925), tacGraphicsChoice.BattleFps);
		}
		num += SetInt(bytes, _003CModule_003E.smethod_2<string>(741143591), tacGraphicsChoice.LobbyFps);
		if (!flag)
		{
			num += SetInt(bytes, _003CModule_003E.smethod_4<string>(-1295499646), tacGraphicsChoice.LobbyFps);
		}
		num += SetInt(bytes, _003CModule_003E.smethod_2<string>(1596112468), tacGraphicsChoice.BattleQuality);
		if (!flag)
		{
			num += SetInt(bytes, _003CModule_003E.smethod_5<string>(-1335820752), tacGraphicsChoice.BattleQuality);
		}
		num += SetInt(bytes, _003CModule_003E.smethod_3<string>(1957688626), tacGraphicsChoice.LobbyQuality);
		num += SetInt(bytes, _003CModule_003E.smethod_6<string>(-1239700054), tacGraphicsChoice.LobbyQuality);
		if (!flag)
		{
			num += SetInt(bytes, _003CModule_003E.smethod_3<string>(-288402325), tacGraphicsChoice.LobbyQuality);
		}
		num += SetInt(bytes, _003CModule_003E.smethod_4<string>(2071175010), tacGraphicsChoice.LobbyQuality);
		if (!flag)
		{
			while (true)
			{
				int num2 = -1749194780;
				while (true)
				{
					switch ((uint)(num2 ^ -232822182) % 3u)
					{
					case 1u:
						SetBool(bytes, _003CModule_003E.smethod_2<string>(-1358068226), tacGraphicsChoice.BattleFps != tacGraphicsChoice.LobbyFps || tacGraphicsChoice.BattleQuality != tacGraphicsChoice.LobbyQuality);
						num2 = -720271866;
						continue;
					case 2u:
						break;
					default:
						goto end_IL_016b;
					}
					break;
				}
				continue;
				end_IL_016b:
				break;
			}
		}
		SetBool(bytes, _003CModule_003E.smethod_6<string>(106562463), value: true);
		return num;
	}

	public static string Describe(byte[] bytes)
	{
		TacGraphicsValues v = Read(bytes);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		while (true)
		{
			int num = 1524892916;
			while (true)
			{
				object obj;
				switch ((uint)(num ^ 0x148845AB) % 16u)
				{
				case 15u:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(46, 8);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1145836910));
					num = 164454023;
					continue;
				case 13u:
					defaultInterpolatedStringHandler.AppendFormatted(smethod_1(_003CModule_003E.smethod_4<string>(-1802957954)));
					num = 488960472;
					continue;
				case 12u:
				{
					Version? version = GameVersion(bytes);
					if ((object)version == null)
					{
						obj = null;
					}
					else
					{
						obj = version.ToString();
						if (obj != null)
						{
							goto IL_007b;
						}
					}
					obj = _003CModule_003E.smethod_5<string>(535446590);
					goto IL_007b;
				}
				case 11u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1654030536));
					defaultInterpolatedStringHandler.AppendFormatted(smethod_1(_003CModule_003E.smethod_3<string>(343946775)));
					num = 613030636;
					continue;
				case 10u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(410756457));
					num = 413061782;
					continue;
				case 9u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1151393379));
					defaultInterpolatedStringHandler.AppendFormatted(smethod_0(_003CModule_003E.smethod_6<string>(-566692515)));
					num = 1666561726;
					continue;
				case 8u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(801935136));
					num = 1466293423;
					continue;
				case 6u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-1767143496));
					defaultInterpolatedStringHandler.AppendFormatted(smethod_0(_003CModule_003E.smethod_4<string>(-2017368699)));
					num = 1513879795;
					continue;
				case 5u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(2048808106));
					num = 811966939;
					continue;
				case 4u:
					defaultInterpolatedStringHandler.AppendFormatted(smethod_1(_003CModule_003E.smethod_5<string>(-1801916897)));
					num = 785922274;
					continue;
				case 3u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-1090015810));
					num = 14572109;
					continue;
				case 2u:
					defaultInterpolatedStringHandler.AppendFormatted(smethod_0(_003CModule_003E.smethod_4<string>(-838418292)));
					num = 609798209;
					continue;
				case 1u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1650340678));
					num = 617821337;
					continue;
				case 0u:
					defaultInterpolatedStringHandler.AppendFormatted(smethod_1(_003CModule_003E.smethod_2<string>(-1602041057)));
					num = 1070180096;
					continue;
				case 14u:
					break;
				default:
					{
						return defaultInterpolatedStringHandler.ToStringAndClear();
					}
					IL_007b:
					defaultInterpolatedStringHandler.AppendFormatted((string?)obj);
					num = 1696496234;
					continue;
				}
				break;
			}
		}
		string smethod_0(string key)
		{
			int num2 = v.Get(key);
			while (true)
			{
				int num3 = -489119220;
				while (true)
				{
					uint num4;
					int num5;
					switch ((num4 = (uint)(num3 ^ -377562685)) % 4)
					{
					case 3u:
					{
						int num6;
						if (num2 >= 0)
						{
							num5 = -105217129;
							num6 = -105217129;
						}
						else
						{
							num5 = -1674868732;
							num6 = -1674868732;
						}
						goto IL_0029;
					}
					case 0u:
						break;
					case 1u:
						return _003CModule_003E.smethod_5<string>(-1128734008);
					default:
						return TacGraphicsLevels.FpsName(num2);
					}
					break;
					IL_0029:
					num3 = num5 ^ ((int)num4 * -1462582330);
				}
			}
		}
		string smethod_1(string key)
		{
			int num2 = v.Get(key);
			while (true)
			{
				int num3 = 550796550;
				while (true)
				{
					uint num4;
					int num5;
					switch ((num4 = (uint)(num3 ^ 0x93919CB)) % 4)
					{
					case 1u:
					{
						int num6;
						if (num2 >= 0)
						{
							num5 = -2123507242;
							num6 = -2123507242;
						}
						else
						{
							num5 = -1179725599;
							num6 = -1179725599;
						}
						goto IL_0029;
					}
					case 2u:
						break;
					case 0u:
						return _003CModule_003E.smethod_2<string>(501426634);
					default:
						return TacGraphicsLevels.QualityName(num2);
					}
					break;
					IL_0029:
					num3 = num5 ^ ((int)num4 * -155408170);
				}
			}
		}
	}

	private static string[] BuildSensitivityKeys()
	{
		List<string> list = new List<string>();
		int num6 = default;
		string text = default;
		string text3 = default;
		string text2 = default;
		string[] array3 = default;
		int num5 = default;
		string[] array2 = default;
		int num3 = default;
		string[] array = default;
		while (true)
		{
			int num = 1920271968;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x57338EED)) % 20)
				{
				case 19u:
					num6++;
					num = (int)(num2 * 2005475396) ^ -1990699608;
					continue;
				case 18u:
					list.Add(text + text3 + text2);
					num = (int)((num2 * 1760378825) ^ 0x26720BE8);
					continue;
				case 17u:
					text2 = array3[num6];
					num = 1236653427;
					continue;
				case 16u:
					num5++;
					num = (int)((num2 * 2055988280) ^ 0x18625689);
					continue;
				case 14u:
					num = ((int)num2 * -195844655) ^ -651839350;
					continue;
				case 13u:
					num5 = 0;
					num = (int)(num2 * 531262262) ^ -282215213;
					continue;
				case 12u:
				{
					int num8;
					if (num5 < array2.Length)
					{
						num = 30565759;
						num8 = 30565759;
					}
					else
					{
						num = 1823394086;
						num8 = 1823394086;
					}
					continue;
				}
				case 11u:
					num3 = 0;
					num = (int)(num2 * 1200290228) ^ -1971949138;
					continue;
				case 10u:
					array = new string[8]
					{
						_003CModule_003E.smethod_6<string>(1955128502),
						_003CModule_003E.smethod_4<string>(507637293),
						_003CModule_003E.smethod_5<string>(1381302413),
						_003CModule_003E.smethod_5<string>(-1795034135),
						_003CModule_003E.smethod_4<string>(1722834722),
						_003CModule_003E.smethod_3<string>(586546942),
						_003CModule_003E.smethod_4<string>(-1128394468),
						_003CModule_003E.smethod_2<string>(-810725309)
					};
					num = 1081037534;
					continue;
				case 9u:
					array2 = new string[2]
					{
						_003CModule_003E.smethod_2<string>(1503824680),
						_003CModule_003E.smethod_6<string>(-1536103671)
					};
					num = 345858696;
					continue;
				case 8u:
					array3 = new string[2]
					{
						"",
						_003CModule_003E.smethod_5<string>(-1881370602)
					};
					num6 = 0;
					num = 2019012227;
					continue;
				case 7u:
					num = ((int)num2 * -422461072) ^ -1284074824;
					continue;
				case 6u:
					text3 = array[num3];
					num = 850393349;
					continue;
				case 5u:
				{
					int num7;
					if (num6 < array3.Length)
					{
						num = 1363320812;
						num7 = 1363320812;
					}
					else
					{
						num = 748618090;
						num7 = 748618090;
					}
					continue;
				}
				case 4u:
					num = ((int)num2 * -623667389) ^ 0x418B56F9;
					continue;
				case 3u:
					num3++;
					num = ((int)num2 * -1153690496) ^ -311211608;
					continue;
				case 2u:
					text = array2[num5];
					num = 1491933171;
					continue;
				case 1u:
				{
					int num4;
					if (num3 >= array.Length)
					{
						num = 16938769;
						num4 = 16938769;
					}
					else
					{
						num = 135617883;
						num4 = 135617883;
					}
					continue;
				}
				case 0u:
					break;
				default:
					return list.ToArray();
				}
				break;
			}
		}
	}

	public static Dictionary<string, float> ReadSensitivity(byte[] bytes)
	{
		Dictionary<string, float> dictionary = new Dictionary<string, float>(StringComparer.Ordinal);
		string[] sensitivityKeys = SensitivityKeys;
		string type = default;
		int num3 = default;
		string text = default;
		int valueOffset = default;
		while (true)
		{
			int num = 173188350;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x1978EF48)) % 9)
				{
				case 8u:
				{
					int num5;
					if (!(type == _003CModule_003E.smethod_4<string>(-635066092)))
					{
						num = 900900057;
						num5 = 900900057;
					}
					else
					{
						num = 1656813979;
						num5 = 1656813979;
					}
					continue;
				}
				case 7u:
					num = (int)(num2 * 2080219640) ^ -476699460;
					continue;
				case 6u:
				{
					int num6;
					if (num3 >= sensitivityKeys.Length)
					{
						num = 1422867784;
						num6 = 1422867784;
					}
					else
					{
						num = 1704256000;
						num6 = 1704256000;
					}
					continue;
				}
				case 4u:
					num3++;
					num = 1488883972;
					continue;
				case 3u:
					num3 = 0;
					num = ((int)num2 * -1752729550) ^ -1786451635;
					continue;
				case 1u:
				{
					text = sensitivityKeys[num3];
					int num4;
					if (TryFind(bytes, text, out valueOffset, out type))
					{
						num = 1636460323;
						num4 = 1636460323;
					}
					else
					{
						num = 900900057;
						num4 = 900900057;
					}
					continue;
				}
				case 0u:
					dictionary[text] = BinaryPrimitives.ReadSingleLittleEndian(bytes.AsSpan(valueOffset, 4));
					num = ((int)num2 * -996061095) ^ 0x45667B82;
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

	public static int PatchSensitivity(byte[] bytes, Func<string, float, float> map)
	{
		int num = 0;
		int num8 = default;
		string[] sensitivityKeys = default;
		float num5 = default;
		string text = default;
		float num4 = default;
		string type = default;
		int valueOffset = default;
		while (true)
		{
			int num2 = 1488919444;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x26BB8EDA)) % 16)
				{
				case 15u:
				{
					int num18;
					if (num8 >= sensitivityKeys.Length)
					{
						num2 = 1877924982;
						num18 = 1877924982;
					}
					else
					{
						num2 = 330541267;
						num18 = 330541267;
					}
					continue;
				}
				case 14u:
					sensitivityKeys = SensitivityKeys;
					num8 = 0;
					num2 = (int)(num3 * 1827733047) ^ -1721449105;
					continue;
				case 13u:
				{
					num5 = map(text, num4);
					int num16;
					int num17;
					if (float.IsNaN(num5))
					{
						num16 = 2096241673;
						num17 = 2096241673;
					}
					else
					{
						num16 = 2014266150;
						num17 = 2014266150;
					}
					num2 = num16 ^ ((int)num3 * -467730547);
					continue;
				}
				case 11u:
				{
					int num9;
					int num10;
					if (!(num5 < 0f))
					{
						num9 = -56375963;
						num10 = -56375963;
					}
					else
					{
						num9 = -2147367363;
						num10 = -2147367363;
					}
					num2 = num9 ^ ((int)num3 * -1556806473);
					continue;
				}
				case 10u:
					num8++;
					num2 = 1604556229;
					continue;
				case 9u:
					text = sensitivityKeys[num8];
					num2 = 1043463550;
					continue;
				case 8u:
				{
					int num13;
					if (type != _003CModule_003E.smethod_2<string>(1991770342))
					{
						num2 = 729084672;
						num13 = 729084672;
					}
					else
					{
						num2 = 2099669803;
						num13 = 2099669803;
					}
					continue;
				}
				case 7u:
					num2 = ((int)num3 * -1946548065) ^ 0x8FCD02C;
					continue;
				case 6u:
					BinaryPrimitives.WriteSingleLittleEndian(bytes.AsSpan(valueOffset, 4), num5);
					num++;
					num2 = (int)((num3 * 1651814455) ^ 0x178384A);
					continue;
				case 5u:
				{
					int num19;
					int num20;
					if (float.IsInfinity(num5))
					{
						num19 = -662049467;
						num20 = -662049467;
					}
					else
					{
						num19 = -1048381132;
						num20 = -1048381132;
					}
					num2 = num19 ^ (int)(num3 * 46013457);
					continue;
				}
				case 4u:
				{
					int num14;
					int num15;
					if (!TryFind(bytes, text, out valueOffset, out type))
					{
						num14 = 1419174080;
						num15 = 1419174080;
					}
					else
					{
						num14 = 250649154;
						num15 = 250649154;
					}
					num2 = num14 ^ (int)(num3 * 1313703792);
					continue;
				}
				case 3u:
				{
					int num11;
					int num12;
					if (num5 == num4)
					{
						num11 = 2122341564;
						num12 = 2122341564;
					}
					else
					{
						num11 = 1838450528;
						num12 = 1838450528;
					}
					num2 = num11 ^ ((int)num3 * -1500733804);
					continue;
				}
				case 2u:
				{
					int num6;
					int num7;
					if (!(num5 <= 10f))
					{
						num6 = -1649403812;
						num7 = -1649403812;
					}
					else
					{
						num6 = -1442728827;
						num7 = -1442728827;
					}
					num2 = num6 ^ ((int)num3 * -551675858);
					continue;
				}
				case 1u:
					num4 = BinaryPrimitives.ReadSingleLittleEndian(bytes.AsSpan(valueOffset, 4));
					num2 = (int)(num3 * 2067678796) ^ -1314322629;
					continue;
				case 0u:
					break;
				default:
					return num;
				}
				break;
			}
		}
	}

	private static int SetInt(byte[] bytes, string name, int value)
	{
		if (TryFind(bytes, name, out int valueOffset, out string type))
		{
			while (true)
			{
				int num = -1849894894;
				while (true)
				{
					switch ((uint)(num ^ -367242999) % 5u)
					{
					case 2u:
						break;
					case 1u:
						BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(valueOffset, 4), value);
						num = -454593182;
						continue;
					case 0u:
						goto end_IL_004d;
					default:
						return 1;
					case 4u:
						goto end_IL_0070;
					}
					int num2;
					if (!(type != _003CModule_003E.smethod_2<string>(1352139637)))
					{
						num = -1748036053;
						num2 = -1748036053;
					}
					else
					{
						num = -2026413566;
						num2 = -2026413566;
					}
					continue;
					end_IL_004d:
					break;
				}
				continue;
				end_IL_0070:
				break;
			}
		}
		return 0;
	}

	public static bool? FpsFineTuneOn(byte[] bytes)
	{
		if (TryFind(bytes, _003CModule_003E.smethod_3<string>(-1310500358), out int valueOffset, out string type))
		{
			goto IL_0016;
		}
		goto IL_0069;
		IL_0016:
		int num = 1327424314;
		goto IL_0046;
		IL_0046:
		bool? result = default;
		while (true)
		{
			switch ((uint)(num ^ 0x6A1ABF84) % 5u)
			{
			case 4u:
				break;
			case 3u:
				goto IL_001d;
			case 2u:
				goto IL_0069;
			default:
				return bytes[valueOffset] != 0;
			case 1u:
				return result;
			}
			break;
			IL_001d:
			int num2;
			if (type == _003CModule_003E.smethod_4<string>(569072792))
			{
				num = 1746494241;
				num2 = 1746494241;
			}
			else
			{
				num = 1198232063;
				num2 = 1198232063;
			}
		}
		goto IL_0016;
		IL_0069:
		result = null;
		num = 1604087777;
		goto IL_0046;
	}

	public static bool SetFpsFineTune(byte[] bytes, bool on)
	{
		bool? flag = FpsFineTuneOn(bytes);
		while (true)
		{
			int num = 1500456150;
			while (true)
			{
				uint num2;
				int num3;
				switch ((num2 = (uint)(num ^ 0x69EC82EF)) % 4)
				{
				case 1u:
				{
					int num4;
					if (!flag.HasValue)
					{
						num3 = 1412364054;
						num4 = 1412364054;
					}
					else
					{
						num3 = 564333393;
						num4 = 564333393;
					}
					goto IL_0028;
				}
				case 2u:
					break;
				default:
					SetBool(bytes, _003CModule_003E.smethod_5<string>(-1415274457), on);
					return true;
				case 3u:
					return false;
				}
				break;
				IL_0028:
				num = num3 ^ ((int)num2 * -581063778);
			}
		}
	}

	public static int SetRawFps(byte[] bytes, int? battle, int? lobby)
	{
		int num;
		if (battle.HasValue)
		{
			int valueOrDefault = battle.GetValueOrDefault();
			num = SetInt(bytes, _003CModule_003E.smethod_2<string>(1807194766), valueOrDefault);
		}
		else
		{
			num = 0;
		}
		return num + (lobby.HasValue ? SetInt(value: lobby.GetValueOrDefault(), bytes: bytes, name: _003CModule_003E.smethod_4<string>(-2017368699)) : 0);
	}

	private static void SetBool(byte[] bytes, string name, bool value)
	{
		if (!TryFind(bytes, name, out int valueOffset, out string type))
		{
			return;
		}
		while (true)
		{
			int num = -41311892;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -2062372845)) % 4)
				{
				case 3u:
				{
					int num3;
					if (type == _003CModule_003E.smethod_3<string>(-1017834351))
					{
						num = -641100333;
						num3 = -641100333;
					}
					else
					{
						num = -1255706666;
						num3 = -1255706666;
					}
					continue;
				}
				case 0u:
					bytes[valueOffset] = (value ? ((byte)1) : ((byte)0));
					num = ((int)num2 * -1048322864) ^ 0x6298C3D6;
					continue;
				default:
					return;
				case 2u:
					break;
				case 1u:
					return;
				}
				break;
			}
		}
	}

	private static bool TryFind(byte[] bytes, string name, out int valueOffset, out string type)
	{
		valueOffset = -1;
		byte[] bytes2 = default;
		int num3 = default;
		string text = default;
		int num8 = default;
		int num10 = default;
		bool flag = default;
		while (true)
		{
			int num = 1589660099;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7FA83F7F)) % 36)
				{
				case 35u:
					bytes2 = Encoding.ASCII.GetBytes(name);
					num3 = 4;
					num = ((int)num2 * -1363397370) ^ 0xA167D30;
					continue;
				case 34u:
					type = text;
					num = (int)((num2 * 1403955457) ^ 0x353DC3A7);
					continue;
				case 33u:
				{
					int num20;
					int num21;
					if (num8 <= bytes.Length - num10)
					{
						num20 = -1377531055;
						num21 = -1377531055;
					}
					else
					{
						num20 = -2008553083;
						num21 = -2008553083;
					}
					num = num20 ^ ((int)num2 * -248010279);
					continue;
				}
				case 32u:
				{
					int num9;
					if (num8 <= bytes.Length - ((text == _003CModule_003E.smethod_4<string>(569072792)) ? 1 : 4))
					{
						num = 55196525;
						num9 = 55196525;
					}
					else
					{
						num = 451035756;
						num9 = 451035756;
					}
					continue;
				}
				case 31u:
					num3++;
					num = 719837450;
					continue;
				case 30u:
					valueOffset = num8;
					num = (int)((num2 * 868067612) ^ 0x57A445B5);
					continue;
				case 29u:
					num10 = BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(num8, 4));
					num = (int)(num2 * 86539336) ^ -2039885736;
					continue;
				case 28u:
				{
					int num15;
					if (!flag)
					{
						num = 451035756;
						num15 = 451035756;
					}
					else
					{
						num = 963868050;
						num15 = 963868050;
					}
					continue;
				}
				case 27u:
					num = ((int)num2 * -1710558861) ^ -83384988;
					continue;
				case 26u:
				{
					num8 = num3 + bytes2.Length + 1;
					int num27;
					int num28;
					if (num8 > bytes.Length - 4)
					{
						num27 = -62847346;
						num28 = -62847346;
					}
					else
					{
						num27 = -1917296056;
						num28 = -1917296056;
					}
					num = num27 ^ (int)(num2 * 427616787);
					continue;
				}
				case 25u:
					flag = false;
					num = 2141422539;
					continue;
				case 24u:
				{
					int num25;
					if (text != _003CModule_003E.smethod_3<string>(-1017834351))
					{
						num = 684236513;
						num25 = 684236513;
					}
					else
					{
						num = 1745993039;
						num25 = 1745993039;
					}
					continue;
				}
				case 23u:
				{
					int num22;
					if (BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(num3 - 4, 4)) != name.Length + 1)
					{
						num = 451035756;
						num22 = 451035756;
					}
					else
					{
						num = 1221825235;
						num22 = 1221825235;
					}
					continue;
				}
				case 22u:
					num8++;
					num = (int)((num2 * 340671227) ^ 0x4E91FCA5);
					continue;
				case 21u:
					num8 += num10 + 8;
					num = ((int)num2 * -317587966) ^ -1583052407;
					continue;
				case 20u:
					flag = true;
					num = 1079858556;
					continue;
				case 19u:
				{
					int num13;
					if (!(text == _003CModule_003E.smethod_5<string>(-1042397541)))
					{
						num = 1292939480;
						num13 = 1292939480;
					}
					else
					{
						num = 42362749;
						num13 = 42362749;
					}
					continue;
				}
				case 18u:
					flag = true;
					num = 1559762090;
					continue;
				case 17u:
					num = (int)((num2 * 2132276159) ^ 0x722D6120);
					continue;
				case 16u:
				{
					int num5;
					int num6;
					if (!bytes.AsSpan(num3, bytes2.Length).SequenceEqual(bytes2))
					{
						num5 = 399347068;
						num6 = 399347068;
					}
					else
					{
						num5 = 799863231;
						num6 = 799863231;
					}
					num = num5 ^ (int)(num2 * 1399730252);
					continue;
				}
				case 15u:
					flag = false;
					num = 1294915389;
					continue;
				case 14u:
				{
					int num26;
					if (!(text == _003CModule_003E.smethod_4<string>(-635066092)))
					{
						num = 1745882730;
						num26 = 1745882730;
					}
					else
					{
						num = 42362749;
						num26 = 42362749;
					}
					continue;
				}
				case 13u:
					num = ((int)num2 * -1093796096) ^ -1963433462;
					continue;
				case 12u:
				{
					int num23;
					int num24;
					if (bytes[num3 + bytes2.Length] != 0)
					{
						num23 = -94396116;
						num24 = -94396116;
					}
					else
					{
						num23 = -1629945879;
						num24 = -1629945879;
					}
					num = num23 ^ ((int)num2 * -441276220);
					continue;
				}
				case 11u:
				{
					int num18;
					int num19;
					if (bytes[num8 + num10 - 1] != 0)
					{
						num18 = -529945090;
						num19 = -529945090;
					}
					else
					{
						num18 = -28780384;
						num19 = -28780384;
					}
					num = num18 ^ (int)(num2 * 1681692638);
					continue;
				}
				case 10u:
				{
					int num16;
					int num17;
					if (num10 <= 64)
					{
						num16 = 188461974;
						num17 = 188461974;
					}
					else
					{
						num16 = 2116644393;
						num17 = 2116644393;
					}
					num = num16 ^ ((int)num2 * -1359379379);
					continue;
				}
				case 9u:
					text = Encoding.ASCII.GetString(bytes, num8, num10 - 1);
					num = (int)((num2 * 395022049) ^ 0x17299BD);
					continue;
				case 8u:
					type = "";
					num = (int)((num2 * 1979219670) ^ 0x5F19EC80);
					continue;
				case 7u:
				{
					int num14;
					if (!(text == _003CModule_003E.smethod_6<string>(-1109219909)))
					{
						num = 1233641685;
						num14 = 1233641685;
					}
					else
					{
						num = 42362749;
						num14 = 42362749;
					}
					continue;
				}
				case 5u:
				{
					int num11;
					int num12;
					if (num10 < 2)
					{
						num11 = -426880449;
						num12 = -426880449;
					}
					else
					{
						num11 = -1791290511;
						num12 = -1791290511;
					}
					num = num11 ^ (int)(num2 * 1498436944);
					continue;
				}
				case 3u:
					num8 += 4;
					num = (int)(num2 * 380025942) ^ -202535244;
					continue;
				case 2u:
				{
					int num7;
					if (!flag)
					{
						num = 753338350;
						num7 = 753338350;
					}
					else
					{
						num = 451035756;
						num7 = 451035756;
					}
					continue;
				}
				case 1u:
				{
					int num4;
					if (num3 > bytes.Length - bytes2.Length - 1)
					{
						num = 1018882099;
						num4 = 1018882099;
					}
					else
					{
						num = 981549844;
						num4 = 981549844;
					}
					continue;
				}
				case 0u:
					break;
				default:
					return false;
				case 6u:
					return true;
				}
				break;
			}
		}
	}

	static TacSaveFile()
	{
		while (true)
		{
			int num = -593517558;
			while (true)
			{
				switch ((uint)(num ^ -1642579079) % 3u)
				{
				case 1u:
					goto IL_001e;
				case 0u:
					break;
				default:
					SensitivityKeys = BuildSensitivityKeys();
					return;
				}
				break;
				IL_001e:
				ReadKeys = new string[11]
				{
					_003CModule_003E.smethod_6<string>(-1104191925),
					_003CModule_003E.smethod_3<string>(-1650183451),
					_003CModule_003E.smethod_4<string>(-2017368699),
					_003CModule_003E.smethod_5<string>(2095781874),
					_003CModule_003E.smethod_6<string>(634005905),
					_003CModule_003E.smethod_5<string>(-1801916897),
					_003CModule_003E.smethod_3<string>(1891950424),
					_003CModule_003E.smethod_5<string>(-1335820752),
					_003CModule_003E.smethod_2<string>(774034124),
					_003CModule_003E.smethod_2<string>(-78806816),
					_003CModule_003E.smethod_5<string>(-1142499532)
				};
				num = -2031200903;
			}
		}
	}
}
