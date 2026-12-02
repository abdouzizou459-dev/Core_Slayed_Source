using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace PanelLoop.Core.Tac;

public static class TacAppList
{
	private const string MainList = "/system/packages.xml";

	private const string BackupList = "/system/packages-backup.xml";

	private const string ProblemLog = "/system/uiderrors.txt";

	public static string CopyDir => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_2<string>(1051637412), _003CModule_003E.smethod_5<string>(1110699197));

	public static string EvidenceDir => Path.Combine(TacEnvironment.BackupRoot, _003CModule_003E.smethod_3<string>(-1426650149));

	private static string Vhd(TacEnvironment env)
	{
		return Path.Combine(env.Root, _003CModule_003E.smethod_3<string>(121353500), _003CModule_003E.smethod_5<string>(-1226664290));
	}

	public static Dictionary<string, string?> Packages(byte[] data)
	{
		string key = default;
		List<string> interned = default;
		List<(string, Dictionary<string, string>)> list = default;
		Dictionary<string, string> dictionary = default;
		string value = default;
		Dictionary<string, string> item2 = default;
		bool flag = default;
		int pos = default;
		bool flag2 = default;
		int num8 = default;
		string value2 = default;
		int kind = default;
		string item = default;
		string text = default;
		while (true)
		{
			int num = 101009606;
			while (true)
			{
				uint num2;
				int num13;
				switch ((num2 = (uint)(num ^ 0x14F4AF3B)) % 44)
				{
				case 43u:
					num = ((int)num2 * -152696182) ^ -1542698066;
					continue;
				case 42u:
					key = smethod_3();
					num = 1635599790;
					continue;
				case 41u:
					smethod_3();
					num = 671917710;
					continue;
				case 40u:
				{
					int num28;
					int num29;
					if (list.Count == 1)
					{
						num28 = -225477396;
						num29 = -225477396;
					}
					else
					{
						num28 = -175789483;
						num29 = -175789483;
					}
					num = num28 ^ (int)(num2 * 1816396033);
					continue;
				}
				case 39u:
					dictionary[value] = item2.GetValueOrDefault(_003CModule_003E.smethod_3<string>(-30475545));
					num = 1363382389;
					continue;
				case 38u:
				{
					int num26;
					int num27;
					if (value.Length > 0)
					{
						num26 = -1703137592;
						num27 = -1703137592;
					}
					else
					{
						num26 = -2113583631;
						num27 = -2113583631;
					}
					num = num26 ^ ((int)num2 * -510596482);
					continue;
				}
				case 37u:
				{
					int num19;
					int num20;
					if (data.Length < 4)
					{
						num19 = -1910003707;
						num20 = -1910003707;
					}
					else
					{
						num19 = -77198908;
						num20 = -77198908;
					}
					num = num19 ^ (int)(num2 * 289367042);
					continue;
				}
				case 36u:
					dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
					num = 2093926604;
					continue;
				case 35u:
					goto IL_010a;
				case 34u:
					flag = true;
					num = 1203600857;
					continue;
				case 33u:
					pos = 4;
					flag = false;
					num = ((int)num2 * -1813179575) ^ -306243984;
					continue;
				case 32u:
				{
					int num22;
					int num23;
					if (flag2)
					{
						num22 = -1152896359;
						num23 = -1152896359;
					}
					else
					{
						num22 = -2048896705;
						num23 = -2048896705;
					}
					num = num22 ^ ((int)num2 * -262045764);
					continue;
				}
				case 31u:
				{
					int num16;
					int num17;
					if (list.Count > 0)
					{
						num16 = 173460195;
						num17 = 173460195;
					}
					else
					{
						num16 = 1151847200;
						num17 = 1151847200;
					}
					num = num16 ^ (int)(num2 * 1283083264);
					continue;
				}
				case 30u:
					switch (num8)
					{
					case 3:
						break;
					case 0:
					case 1:
						goto IL_010a;
					default:
						goto IL_01cd;
					case 2:
						goto IL_01e0;
					}
					goto case 41u;
				case 15u:
					goto IL_01e0;
				case 29u:
					value2 = smethod_4(kind);
					num = (int)((num2 * 365880976) ^ 0x8E3F240);
					continue;
				case 28u:
					flag2 = true;
					num = (int)((num2 * 1659566851) ^ 0x1D30251A);
					continue;
				case 27u:
				{
					int num9;
					int num10;
					if (num8 == 15)
					{
						num9 = -862329323;
						num10 = -862329323;
					}
					else
					{
						num9 = -1408956189;
						num10 = -1408956189;
					}
					num = num9 ^ (int)(num2 * 354736888);
					continue;
				}
				case 26u:
				{
					int num5;
					if (list.Count != 0)
					{
						num = 1139216160;
						num5 = 1139216160;
					}
					else
					{
						num = 1944533659;
						num5 = 1944533659;
					}
					continue;
				}
				case 23u:
				{
					int num24;
					int num25;
					if (list.Count != 0)
					{
						num24 = -1976940521;
						num25 = -1976940521;
					}
					else
					{
						num24 = -1211443408;
						num25 = -1211443408;
					}
					num = num24 ^ (int)(num2 * 564816274);
					continue;
				}
				case 21u:
					num = ((int)num2 * -1262269193) ^ 0x64448317;
					continue;
				case 20u:
				{
					List<(string, Dictionary<string, string>)> list3 = list;
					list3[list3.Count - 1].Item2[key] = value2;
					num = ((int)num2 * -1616241662) ^ -1902488625;
					continue;
				}
				case 19u:
				{
					List<(string, Dictionary<string, string>)> list2 = list;
					(string, Dictionary<string, string>) tuple = list2[list2.Count - 1];
					item = tuple.Item1;
					item2 = tuple.Item2;
					num = 893375502;
					continue;
				}
				case 17u:
				{
					byte b = smethod_0(1)[0];
					num8 = b & 0xF;
					kind = b & 0xF0;
					num = 1513548137;
					continue;
				}
				case 16u:
					smethod_2();
					num = 1139216160;
					continue;
				case 14u:
					list.Add((text, new Dictionary<string, string>()));
					num = 180857632;
					continue;
				case 13u:
				{
					int num21;
					if (text != _003CModule_003E.smethod_3<string>(-860039251))
					{
						num = 560687590;
						num21 = 560687590;
					}
					else
					{
						num = 2107682113;
						num21 = 2107682113;
					}
					continue;
				}
				case 12u:
					num = (int)((num2 * 888046729) ^ 0x36FAC444);
					continue;
				case 11u:
				{
					int num18;
					if (item2.TryGetValue(_003CModule_003E.smethod_4<string>(1132456724), out value))
					{
						num = 1860303621;
						num18 = 1860303621;
					}
					else
					{
						num = 1363382389;
						num18 = 1363382389;
					}
					continue;
				}
				case 9u:
				{
					int num15;
					if (!(Encoding.ASCII.GetString(data, 0, 3) != _003CModule_003E.smethod_2<string>(-906529047)))
					{
						num = 400596515;
						num15 = 400596515;
					}
					else
					{
						num = 115477503;
						num15 = 115477503;
					}
					continue;
				}
				case 7u:
				{
					int num14;
					if (item == _003CModule_003E.smethod_3<string>(-1578479194))
					{
						num = 1662610412;
						num14 = 1662610412;
					}
					else
					{
						num = 1363382389;
						num14 = 1363382389;
					}
					continue;
				}
				case 6u:
					flag2 = false;
					num = (int)(num2 * 1438579329) ^ -1018262542;
					continue;
				case 5u:
					list.RemoveAt(list.Count - 1);
					num = ((int)num2 * -1721852353) ^ -850608880;
					continue;
				case 4u:
				{
					int num11;
					int num12;
					if (flag)
					{
						num11 = 1617097911;
						num12 = 1617097911;
					}
					else
					{
						num11 = 1220388443;
						num12 = 1220388443;
					}
					num = num11 ^ ((int)num2 * -1044294789);
					continue;
				}
				case 3u:
					interned = new List<string>();
					list = new List<(string, Dictionary<string, string>)>();
					num = (int)(num2 * 1893281037) ^ -1124819615;
					continue;
				case 2u:
				{
					int num6;
					int num7;
					if (value != null)
					{
						num6 = 358610251;
						num7 = 358610251;
					}
					else
					{
						num6 = 1994707131;
						num7 = 1994707131;
					}
					num = num6 ^ (int)(num2 * 426463417);
					continue;
				}
				case 1u:
				{
					int num3;
					int num4;
					if (list.Count == 0)
					{
						num3 = 143516823;
						num4 = 143516823;
					}
					else
					{
						num3 = 322574806;
						num4 = 322574806;
					}
					num = num3 ^ ((int)num2 * -1370293266);
					continue;
				}
				case 0u:
					num = (int)(num2 * 240199510) ^ -588311933;
					continue;
				case 10u:
					break;
				case 8u:
					throw new InvalidDataException(_003CModule_003E.smethod_3<string>(-1143344700));
				case 18u:
					throw new InvalidDataException(_003CModule_003E.smethod_3<string>(-597086443));
				case 24u:
					throw new InvalidDataException(_003CModule_003E.smethod_5<string>(178506907));
				case 25u:
					throw new InvalidDataException(_003CModule_003E.smethod_4<string>(867669025));
				default:
					{
						return dictionary;
					}
					IL_010a:
					if (pos < data.Length)
					{
						num = 2016026938;
						num13 = 2016026938;
					}
					else
					{
						num = 1877495159;
						num13 = 1877495159;
					}
					continue;
					IL_01e0:
					text = smethod_3();
					num = 1531065620;
					continue;
					IL_01cd:
					num = ((int)num2 * -1645966830) ^ 0x7A66CFD8;
					continue;
				}
				break;
			}
		}
		ReadOnlySpan<byte> smethod_0(int n)
		{
			if (n >= 0)
			{
				while (true)
				{
					int num30 = 198197899;
					while (true)
					{
						uint num31;
						switch ((num31 = (uint)(num30 ^ 0x75A915FC)) % 4)
						{
						case 3u:
						{
							int num32;
							int num33;
							if (pos + n <= data.Length)
							{
								num32 = 259355848;
								num33 = 259355848;
							}
							else
							{
								num32 = 1298357085;
								num33 = 1298357085;
							}
							num30 = num32 ^ ((int)num31 * -1634235821);
							continue;
						}
						case 2u:
							break;
						case 0u:
							goto end_IL_0058;
						default:
						{
							Span<byte> span = data.AsSpan(pos, n);
							pos += n;
							return span;
						}
						}
						break;
					}
					continue;
					end_IL_0058:
					break;
				}
			}
			throw new EndOfStreamException(_003CModule_003E.smethod_3<string>(1451789902));
		}
		ushort smethod_1()
		{
			return BinaryPrimitives.ReadUInt16BigEndian(smethod_0(2));
		}
		string smethod_2()
		{
			return Encoding.UTF8.GetString(smethod_0(smethod_1()));
		}
		string smethod_3()
		{
			ushort num30 = smethod_1();
			while (true)
			{
				int num31 = 1915149695;
				while (true)
				{
					uint num32;
					switch ((num32 = (uint)(num31 ^ 0x55074B4E)) % 6)
					{
					case 5u:
					{
						int num35;
						int num36;
						if (num30 < interned.Count)
						{
							num35 = 1381733213;
							num36 = 1381733213;
						}
						else
						{
							num35 = 1360271587;
							num36 = 1360271587;
						}
						num31 = num35 ^ ((int)num32 * -439349823);
						continue;
					}
					case 1u:
					{
						int num33;
						int num34;
						if (num30 != ushort.MaxValue)
						{
							num33 = 2070930351;
							num34 = 2070930351;
						}
						else
						{
							num33 = 990575363;
							num34 = 990575363;
						}
						num31 = num33 ^ ((int)num32 * -169455232);
						continue;
					}
					case 2u:
						break;
					case 0u:
						return interned[num30];
					case 4u:
						throw new InvalidDataException(_003CModule_003E.smethod_5<string>(1973459983));
					default:
					{
						string text2 = smethod_2();
						interned.Add(text2);
						return text2;
					}
					}
					break;
				}
			}
		}
		string? smethod_4(int num30)
		{
			if (num30 <= 96)
			{
				goto IL_00ff;
			}
			goto IL_04d0;
			IL_00ff:
			int num31 = 344382121;
			goto IL_0416;
			IL_0416:
			string result = default;
			int num33 = default;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
			while (true)
			{
				uint num32;
				switch ((num32 = (uint)(num31 ^ 0x408260AE)) % 38)
				{
				case 37u:
				{
					int num38;
					int num39;
					if (num30 != 160)
					{
						num38 = -1744604603;
						num39 = -1744604603;
					}
					else
					{
						num38 = -1955448868;
						num39 = -1955448868;
					}
					num31 = num38 ^ (int)(num32 * 332686701);
					continue;
				}
				case 36u:
					result = num33.ToString();
					num31 = ((int)num32 * -1551122098) ^ -1700606616;
					continue;
				case 35u:
				{
					int num50;
					int num51;
					if (num30 != 32)
					{
						num50 = -2027683441;
						num51 = -2027683441;
					}
					else
					{
						num50 = -1887963119;
						num51 = -1887963119;
					}
					num31 = num50 ^ (int)(num32 * 2044862814);
					continue;
				}
				case 34u:
				{
					int num56;
					int num57;
					if (num30 == 80)
					{
						num56 = 776609412;
						num57 = 776609412;
					}
					else
					{
						num56 = 1972102448;
						num57 = 1972102448;
					}
					num31 = num56 ^ (int)(num32 * 1412498251);
					continue;
				}
				case 33u:
					result = smethod_5(4);
					num31 = 878662606;
					continue;
				case 32u:
					break;
				case 31u:
					num31 = ((int)num32 * -158619609) ^ 0x3FD53BAA;
					continue;
				case 30u:
					goto end_IL_0416;
				case 29u:
					num31 = (int)((num32 * 1912481368) ^ 0x15B70DD5);
					continue;
				case 28u:
				{
					int num36;
					int num37;
					if (num30 != 96)
					{
						num36 = 802402767;
						num37 = 802402767;
					}
					else
					{
						num36 = 1531638092;
						num37 = 1531638092;
					}
					num31 = num36 ^ ((int)num32 * -398562165);
					continue;
				}
				case 27u:
					result = smethod_5(8);
					num31 = 1355095054;
					continue;
				case 26u:
				{
					int num52;
					int num53;
					if (num30 != 176)
					{
						num52 = -1835844627;
						num53 = -1835844627;
					}
					else
					{
						num52 = -887310983;
						num53 = -887310983;
					}
					num31 = num52 ^ (int)(num32 * 1129252804);
					continue;
				}
				case 25u:
				{
					int num46;
					int num47;
					if (num30 != 48)
					{
						num46 = -1112126497;
						num47 = -1112126497;
					}
					else
					{
						num46 = -1920331846;
						num47 = -1920331846;
					}
					num31 = num46 ^ ((int)num32 * -177484586);
					continue;
				}
				case 24u:
					num31 = (int)(num32 * 62070566) ^ -1088101424;
					continue;
				case 23u:
					result = null;
					num31 = 887793640;
					continue;
				case 22u:
					result = smethod_5(smethod_1());
					num31 = 2025107034;
					continue;
				case 21u:
				{
					int num40;
					int num41;
					if (num30 != 112)
					{
						num40 = 185046288;
						num41 = 185046288;
					}
					else
					{
						num40 = 1941612449;
						num41 = 1941612449;
					}
					num31 = num40 ^ ((int)num32 * -1713262899);
					continue;
				}
				case 17u:
					num31 = (int)((num32 * 898214355) ^ 0x331FC043);
					continue;
				case 16u:
				{
					int num54;
					int num55;
					if (num30 != 16)
					{
						num54 = 942645551;
						num55 = 942645551;
					}
					else
					{
						num54 = 2136806845;
						num55 = 2136806845;
					}
					num31 = num54 ^ ((int)num32 * -1436686694);
					continue;
				}
				case 15u:
					goto IL_024c;
				case 14u:
					num31 = ((int)num32 * -1933317017) ^ -714341496;
					continue;
				case 13u:
					result = smethod_2();
					num31 = 851667815;
					continue;
				case 12u:
					result = BinaryPrimitives.ReadInt64BigEndian(smethod_0(8)).ToString();
					num31 = 887793640;
					continue;
				case 11u:
				{
					int num48;
					int num49;
					if (num30 == 208)
					{
						num48 = -707058444;
						num49 = -707058444;
					}
					else
					{
						num48 = -1160763348;
						num49 = -1160763348;
					}
					num31 = num48 ^ (int)(num32 * 2090113419);
					continue;
				}
				case 10u:
					result = smethod_3();
					num31 = 887793640;
					continue;
				case 9u:
				{
					int num44;
					int num45;
					if (num30 <= 48)
					{
						num44 = -300295578;
						num45 = -300295578;
					}
					else
					{
						num44 = -252159716;
						num45 = -252159716;
					}
					num31 = num44 ^ (int)(num32 * 111046332);
					continue;
				}
				case 8u:
					goto IL_031b;
				case 7u:
				{
					int num42;
					int num43;
					if (num30 != 128)
					{
						num42 = -1343262315;
						num43 = -1343262315;
					}
					else
					{
						num42 = -1649113212;
						num43 = -1649113212;
					}
					num31 = num42 ^ ((int)num32 * -267185120);
					continue;
				}
				case 6u:
					num31 = ((int)num32 * -1616317974) ^ -1478429979;
					continue;
				case 5u:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1793104520));
					num31 = 372312342;
					continue;
				case 4u:
					defaultInterpolatedStringHandler.AppendFormatted(num30, _003CModule_003E.smethod_5<string>(2073561974));
					num31 = 56766631;
					continue;
				case 3u:
				{
					int num34;
					int num35;
					if (num30 == 144)
					{
						num34 = 828362520;
						num35 = 828362520;
					}
					else
					{
						num34 = 45269918;
						num35 = 45269918;
					}
					num31 = num34 ^ ((int)num32 * -887673932);
					continue;
				}
				case 2u:
					num31 = ((int)num32 * -270863504) ^ 0x4CA03DE8;
					continue;
				case 1u:
					num31 = (int)((num32 * 1098228508) ^ 0x416F84E9);
					continue;
				case 0u:
					num33 = BinaryPrimitives.ReadInt32BigEndian(smethod_0(4));
					num31 = 577235054;
					continue;
				case 18u:
					goto IL_04d0;
				case 19u:
					throw new InvalidDataException(defaultInterpolatedStringHandler.ToStringAndClear());
				default:
					return result;
				}
				int num58;
				if (num30 == 64)
				{
					num31 = 1796041258;
					num58 = 1796041258;
				}
				else
				{
					num31 = 728859620;
					num58 = 728859620;
				}
				continue;
				IL_031b:
				int num59;
				if (num30 > 176)
				{
					num31 = 189406023;
					num59 = 189406023;
				}
				else
				{
					num31 = 639954911;
					num59 = 639954911;
				}
				continue;
				IL_024c:
				int num60;
				if (num30 != 192)
				{
					num31 = 1404342429;
					num60 = 1404342429;
				}
				else
				{
					num31 = 377413;
					num60 = 377413;
				}
				continue;
				end_IL_0416:
				break;
			}
			goto IL_00ff;
			IL_04d0:
			int num61;
			if (num30 <= 144)
			{
				num31 = 2000636255;
				num61 = 2000636255;
			}
			else
			{
				num31 = 110353910;
				num61 = 110353910;
			}
			goto IL_0416;
		}
		string? smethod_5(int n)
		{
			smethod_0(n);
			return null;
		}
	}

	public static AppListReport Check(TacEnvironment env)
	{
		DateTime? lastGoodCopy = LastCopy()?.Saved;
		if (env.IsVmRunning())
		{
			uint num = 1666487707u;
			return new AppListReport(AppListHealth.Unknown, _003CModule_003E.smethod_6<string>(418129236), PubgListed: false, PubgFilesPresent: false, lastGoodCopy);
		}
		AppListReport result = default;
		try
		{
			DynamicVhd dynamicVhd = new DynamicVhd(Vhd(env));
			try
			{
				Ext4Filesystem ext4Filesystem = new Ext4Filesystem(dynamicVhd);
				Ext4Inode ext4Inode3 = default;
				Ext4Inode ext4Inode = default;
				Ext4Inode ext4Inode2 = default;
				bool flag = default;
				while (true)
				{
					IL_011c:
					int num2 = 1068845449;
					while (true)
					{
						bool flag2;
						int num6;
						int num7;
						uint num;
						switch ((num = (uint)(num2 ^ 0x579BA3B3)) % 8)
						{
						case 6u:
							ext4Inode3 = ext4Filesystem.TryResolve(_003CModule_003E.smethod_3<string>(1998048159));
							num2 = 1093873602;
							continue;
						case 5u:
						{
							int num4;
							int num5;
							if (ext4Inode != null)
							{
								num4 = 322444911;
								num5 = 322444911;
							}
							else
							{
								num4 = 9400936;
								num5 = 9400936;
							}
							num2 = num4 ^ (int)(num * 832059972);
							continue;
						}
						case 4u:
							ext4Inode2 = ext4Filesystem.TryResolve(_003CModule_003E.smethod_4<string>(1168703746));
							num2 = 1559123397;
							continue;
						case 2u:
							flag = PubgCodeDir(ext4Filesystem) != null;
							num2 = (int)((num * 1053821735) ^ 0x77B77079);
							continue;
						case 1u:
							ext4Inode = ext4Inode2 ?? ext4Inode3;
							num2 = 1317117382;
							continue;
						case 3u:
							break;
						default:
						{
							Dictionary<string, string> dictionary;
							try
							{
								dictionary = Packages(ext4Filesystem.ReadFile(ext4Inode));
							}
							catch (Exception ex) when ((ex is InvalidDataException || ex is EndOfStreamException) ? true : false)
							{
								int health;
								if (ext4Filesystem.NeedsRecovery)
								{
									health = 1;
									goto IL_0174;
								}
								goto IL_01ac;
								IL_01ac:
								int num3 = 330669665;
								goto IL_018e;
								IL_0174:
								result = new AppListReport((AppListHealth)health, _003CModule_003E.smethod_4<string>(-1925196053), PubgListed: false, flag, lastGoodCopy);
								num3 = 1651136102;
								goto IL_018e;
								IL_018e:
								switch ((num = (uint)(num3 ^ 0x579BA3B3)) % 3)
								{
								case 1u:
									break;
								default:
									goto end_IL_00ea;
								case 0u:
									goto IL_01ac;
								case 2u:
									goto end_IL_00ea;
								}
								health = 2;
								goto IL_0174;
							}
							if (!(flag2 = dictionary.ContainsKey(_003CModule_003E.smethod_3<string>(2129524563))) & flag)
							{
								goto IL_027b;
							}
							goto IL_02ce;
						}
						case 7u:
							{
								result = new AppListReport(AppListHealth.Damaged, _003CModule_003E.smethod_5<string>(465047356), PubgListed: false, flag, lastGoodCopy);
								goto end_IL_00ea;
							}
							IL_02ce:
							if (!ext4Filesystem.NeedsRecovery)
							{
								num6 = 1347697184;
								num7 = 1347697184;
							}
							else
							{
								num6 = 1307003379;
								num7 = 1307003379;
							}
							goto IL_0280;
							IL_0280:
							while (true)
							{
								int health2;
								switch ((num = (uint)(num6 ^ 0x579BA3B3)) % 11)
								{
								case 10u:
									result = new AppListReport(AppListHealth.AbruptEnd, _003CModule_003E.smethod_4<string>(1491855557), flag2, flag, lastGoodCopy);
									num6 = 1736446248;
									continue;
								case 9u:
								{
									AppListCopy? appListCopy = LastCopy();
									if ((object)appListCopy != null && appListCopy.HasPubg)
									{
										num6 = 721212992;
										continue;
									}
									goto default;
								}
								case 7u:
									break;
								case 4u:
									if (!ext4Filesystem.NeedsRecovery)
									{
										num6 = ((int)num * -788134126) ^ 0x6443B322;
										continue;
									}
									health2 = 1;
									goto IL_02e9;
								case 1u:
									result = new AppListReport(AppListHealth.PubgGone, _003CModule_003E.smethod_2<string>(557307939), PubgListed: false, PubgFilesPresent: false, lastGoodCopy);
									num6 = 1967110767;
									continue;
								case 0u:
									goto end_IL_0280;
								case 2u:
									goto IL_02ce;
								case 5u:
									goto end_IL_00ea;
								case 6u:
									goto end_IL_00ea;
								case 8u:
									health2 = 2;
									goto IL_02e9;
								default:
									{
										result = new AppListReport(AppListHealth.Healthy, flag2 ? _003CModule_003E.smethod_2<string>(801280770) : _003CModule_003E.smethod_6<string>(-1777120260), flag2, flag, lastGoodCopy);
										goto end_IL_00ea;
									}
									IL_02e9:
									result = new AppListReport((AppListHealth)health2, _003CModule_003E.smethod_2<string>(1563961859), PubgListed: false, PubgFilesPresent: true, lastGoodCopy);
									goto end_IL_00ea;
								}
								int num8;
								if (!flag2)
								{
									num6 = 1615201994;
									num8 = 1615201994;
								}
								else
								{
									num6 = 573778136;
									num8 = 573778136;
								}
								continue;
								end_IL_0280:
								break;
							}
							goto IL_027b;
							IL_027b:
							num6 = 643953818;
							goto IL_0280;
						}
						goto IL_011c;
						continue;
						end_IL_00ea:
						break;
					}
					break;
				}
			}
			finally
			{
				if (dynamicVhd != null)
				{
					while (true)
					{
						IL_0380:
						int num9 = 113267587;
						while (true)
						{
							uint num;
							switch ((num = (uint)(num9 ^ 0x579BA3B3)) % 3)
							{
							case 1u:
								goto IL_034e;
							default:
								goto end_IL_0362;
							case 0u:
								break;
							case 2u:
								goto end_IL_0362;
							}
							goto IL_0380;
							IL_034e:
							((IDisposable)dynamicVhd).Dispose();
							num9 = (int)((num * 419104933) ^ 0x78E09704);
							continue;
							end_IL_0362:
							break;
						}
						break;
					}
				}
			}
		}
		catch (Exception ex2) when ((ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is TacException) ? true : false)
		{
			while (true)
			{
				IL_0407:
				int num10 = 1399642516;
				while (true)
				{
					uint num;
					switch ((num = (uint)(num10 ^ 0x579BA3B3)) % 3)
					{
					case 1u:
						goto IL_03c3;
					default:
						goto end_IL_03e9;
					case 0u:
						break;
					case 2u:
						goto end_IL_03e9;
					}
					goto IL_0407;
					IL_03c3:
					result = new AppListReport(AppListHealth.Unknown, _003CModule_003E.smethod_2<string>(-691190875) + ex2.Message, PubgListed: false, PubgFilesPresent: false, lastGoodCopy);
					num10 = 1678787224;
					continue;
					end_IL_03e9:
					break;
				}
				break;
			}
		}
		return result;
	}

	public static AppListCopy? KeepCopy(TacEnvironment env, Action<string>? log = null)
	{
		if (env.IsVmRunning())
		{
			uint num = 698106097u;
			return null;
		}
		DynamicVhd dynamicVhd = new DynamicVhd(Vhd(env));
		AppListCopy result = default;
		try
		{
			Ext4Filesystem ext4Filesystem = new Ext4Filesystem(dynamicVhd);
			if (ext4Filesystem.NeedsRecovery)
			{
				goto IL_0129;
			}
			goto IL_0188;
			IL_0129:
			int num2 = 429069118;
			goto IL_012e;
			IL_012e:
			Ext4Inode ext4Inode = default;
			AppListCopy appListCopy2 = default;
			string text3 = default;
			string text2 = default;
			AppListCopy appListCopy = default;
			while (true)
			{
				uint num;
				switch ((num = (uint)(num2 ^ 0x533FAFB8)) % 14)
				{
				case 13u:
					ext4Inode = ext4Filesystem.TryResolve(_003CModule_003E.smethod_5<string>(-467144934));
					num2 = 631118397;
					continue;
				case 12u:
					log(_003CModule_003E.smethod_2<string>(1502436667));
					num2 = 1700978805;
					continue;
				case 11u:
					log(_003CModule_003E.smethod_6<string>(1714111913));
					num2 = 553487553;
					continue;
				case 10u:
					result = null;
					num2 = ((int)num * -1910989473) ^ -269303048;
					continue;
				case 9u:
				{
					int num15;
					int num16;
					if (ext4Inode == null)
					{
						num15 = -151742527;
						num16 = -151742527;
					}
					else
					{
						num15 = -1037842633;
						num16 = -1037842633;
					}
					num2 = num15 ^ ((int)num * -504241191);
					continue;
				}
				case 5u:
					result = null;
					num2 = 1111421065;
					continue;
				case 3u:
				{
					int num17;
					int num18;
					if (log != null)
					{
						num17 = 1092142061;
						num18 = 1092142061;
					}
					else
					{
						num17 = 1740720640;
						num18 = 1740720640;
					}
					num2 = num17 ^ (int)(num * 833359321);
					continue;
				}
				case 2u:
				{
					int num13;
					int num14;
					if (log == null)
					{
						num13 = -1110790869;
						num14 = -1110790869;
					}
					else
					{
						num13 = -1277022693;
						num14 = -1277022693;
					}
					num2 = num13 ^ (int)(num * 302353511);
					continue;
				}
				case 0u:
					break;
				case 4u:
					goto IL_0188;
				case 1u:
					result = null;
					goto end_IL_001e;
				case 6u:
					goto end_IL_001e;
				case 7u:
					goto end_IL_001e;
				default:
				{
					byte[] array = ext4Filesystem.ReadFile(ext4Inode);
					Dictionary<string, string> dictionary;
					try
					{
						dictionary = Packages(array);
					}
					catch (Exception ex) when ((ex is InvalidDataException || ex is EndOfStreamException) ? true : false)
					{
						while (true)
						{
							IL_0254:
							int num3 = 2033879593;
							while (true)
							{
								switch ((num = (uint)(num3 ^ 0x533FAFB8)) % 4)
								{
								case 3u:
									log(_003CModule_003E.smethod_2<string>(1580985355));
									num3 = 1681654904;
									continue;
								case 1u:
								{
									int num4;
									int num5;
									if (log == null)
									{
										num4 = -684810651;
										num5 = -684810651;
									}
									else
									{
										num4 = -516805062;
										num5 = -516805062;
									}
									num3 = num4 ^ ((int)num * -1859865139);
									continue;
								}
								case 2u:
									break;
								default:
									result = null;
									goto end_IL_0232;
								}
								goto IL_0254;
								continue;
								end_IL_0232:
								break;
							}
							break;
						}
						goto end_IL_001e;
					}
					string text = Convert.ToHexString(SHA256.HashData(array));
					while (true)
					{
						IL_04bb:
						int num6 = 948427156;
						while (true)
						{
							switch ((num = (uint)(num6 ^ 0x533FAFB8)) % 14)
							{
							case 13u:
								result = appListCopy2;
								num6 = 987087587;
								continue;
							case 12u:
								appListCopy2 = new AppListCopy(DateTime.Now, dictionary.Count, dictionary.ContainsKey(_003CModule_003E.smethod_4<string>(-1660408354)), text, text3);
								num6 = 1195447594;
								continue;
							case 10u:
								Directory.CreateDirectory(CopyDir);
								text2 = DateTime.Now.ToString(_003CModule_003E.smethod_2<string>(-2043588640));
								text3 = Path.Combine(CopyDir, _003CModule_003E.smethod_2<string>(1611747951) + text2 + _003CModule_003E.smethod_5<string>(1220823389));
								num6 = 146286780;
								continue;
							case 8u:
							{
								int num9;
								int num10;
								if (log != null)
								{
									num9 = 309920715;
									num10 = 309920715;
								}
								else
								{
									num9 = 128990627;
									num10 = 128990627;
								}
								num6 = num9 ^ ((int)num * -1796261791);
								continue;
							}
							case 7u:
							{
								int num11;
								int num12;
								if (appListCopy.Sha256 == text)
								{
									num11 = 72648233;
									num12 = 72648233;
								}
								else
								{
									num11 = 861734174;
									num12 = 861734174;
								}
								num6 = num11 ^ (int)(num * 1341666794);
								continue;
							}
							case 6u:
								TacEnvironment.Prune(CopyDir, _003CModule_003E.smethod_5<string>(-1023320869), 5);
								num6 = 496884692;
								continue;
							case 5u:
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 1);
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(1429300312));
								defaultInterpolatedStringHandler.AppendFormatted(dictionary.Count);
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1813457161));
								log(defaultInterpolatedStringHandler.ToStringAndClear());
								num6 = 1919517007;
								continue;
							}
							case 4u:
							{
								appListCopy = LastCopy();
								int num7;
								int num8;
								if ((object)appListCopy != null)
								{
									num7 = 2075299873;
									num8 = 2075299873;
								}
								else
								{
									num7 = 836608432;
									num8 = 836608432;
								}
								num6 = num7 ^ ((int)num * -1477387171);
								continue;
							}
							case 3u:
								TacEnvironment.Prune(CopyDir, _003CModule_003E.smethod_2<string>(-733564634), 5);
								num6 = 1126041032;
								continue;
							case 2u:
								File.WriteAllBytes(text3, array);
								num6 = (int)((num * 352842685) ^ 0x19798208);
								continue;
							case 0u:
								File.WriteAllText(Path.Combine(CopyDir, _003CModule_003E.smethod_5<string>(1593700305) + text2 + _003CModule_003E.smethod_3<string>(700588006)), JsonSerializer.Serialize(appListCopy2));
								num6 = 176356771;
								continue;
							default:
								goto end_IL_0470;
							case 11u:
								break;
							case 1u:
								goto end_IL_0470;
							case 9u:
								result = appListCopy;
								goto end_IL_0470;
							}
							goto IL_04bb;
							continue;
							end_IL_0470:
							break;
						}
						break;
					}
					goto end_IL_001e;
				}
				}
				break;
			}
			goto IL_0129;
			IL_0188:
			int num19;
			if (ext4Filesystem.TryResolve(_003CModule_003E.smethod_4<string>(1168703746)) == null)
			{
				num2 = 507260835;
				num19 = 507260835;
			}
			else
			{
				num2 = 818043973;
				num19 = 818043973;
			}
			goto IL_012e;
			end_IL_001e:;
		}
		finally
		{
			if (dynamicVhd != null)
			{
				while (true)
				{
					IL_0501:
					int num20 = 1523023224;
					while (true)
					{
						uint num;
						switch ((num = (uint)(num20 ^ 0x533FAFB8)) % 3)
						{
						case 2u:
							goto IL_04cf;
						default:
							goto end_IL_04e3;
						case 0u:
							break;
						case 1u:
							goto end_IL_04e3;
						}
						goto IL_0501;
						IL_04cf:
						((IDisposable)dynamicVhd).Dispose();
						num20 = ((int)num * -1468750922) ^ 0x48E4A3D;
						continue;
						end_IL_04e3:
						break;
					}
					break;
				}
			}
		}
		return result;
	}

	public static AppListCopy? LastCopy()
	{
		AppListCopy result = default;
		try
		{
			FileInfo fileInfo = (from f in new DirectoryInfo(CopyDir).GetFiles(_003CModule_003E.smethod_2<string>(-1373195339))
				orderby f.Name descending
				select f).FirstOrDefault();
			while (true)
			{
				IL_0094:
				int num = 347037209;
				while (true)
				{
					uint num2;
					object obj;
					switch ((num2 = (uint)(num ^ 0x5355F702)) % 4)
					{
					case 3u:
						if (fileInfo != null)
						{
							num = (int)((num2 * 1979891451) ^ 0x54A1693E);
							continue;
						}
						obj = null;
						goto IL_0058;
					case 1u:
						obj = JsonSerializer.Deserialize<AppListCopy>(File.ReadAllText(fileInfo.FullName));
						goto IL_0058;
					default:
						goto end_IL_0073;
					case 0u:
						break;
					case 2u:
						goto end_IL_0073;
						IL_0058:
						result = (AppListCopy)obj;
						num = 953742484;
						continue;
					}
					goto IL_0094;
					continue;
					end_IL_0073:
					break;
				}
				break;
			}
		}
		catch
		{
			while (true)
			{
				IL_00cc:
				int num3 = 1609945039;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num3 ^ 0x5355F702)) % 3)
					{
					case 1u:
						goto IL_00a0;
					default:
						goto end_IL_00af;
					case 0u:
						break;
					case 2u:
						goto end_IL_00af;
					}
					goto IL_00cc;
					IL_00a0:
					result = null;
					num3 = ((int)num2 * -1715693706) ^ -1607385467;
					continue;
					end_IL_00af:
					break;
				}
				break;
			}
		}
		return result;
	}

	public static string? KeepEvidence(TacEnvironment env)
	{
		string result = default;
		try
		{
			DynamicVhd dynamicVhd = new DynamicVhd(Vhd(env));
			try
			{
				Ext4Filesystem ext4Filesystem = new Ext4Filesystem(dynamicVhd);
				int num3 = default;
				string text = default;
				Ext4Inode ext4Inode = default;
				string path = default;
				string[] array = default;
				while (true)
				{
					IL_021b:
					int num = -1349022825;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -1753842405)) % 11)
						{
						case 10u:
							num3++;
							num = -1952682488;
							continue;
						case 9u:
						{
							string path2 = Path.Combine(text, _003CModule_003E.smethod_4<string>(-1282581199));
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(53, 2);
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1115369859));
							defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, _003CModule_003E.smethod_5<string>(941165702));
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(549104259));
							defaultInterpolatedStringHandler.AppendFormatted(ext4Filesystem.NeedsRecovery);
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1661628116));
							File.WriteAllText(path2, defaultInterpolatedStringHandler.ToStringAndClear());
							num = -48013904;
							continue;
						}
						case 8u:
							ext4Inode = ext4Filesystem.TryResolve(path);
							num = ((int)num2 * -1072992326) ^ 0x697CA7FC;
							continue;
						case 7u:
						{
							int num5;
							int num6;
							if (ext4Inode == null)
							{
								num5 = 1673792177;
								num6 = 1673792177;
							}
							else
							{
								num5 = 576249823;
								num6 = 576249823;
							}
							num = num5 ^ ((int)num2 * -418840448);
							continue;
						}
						case 6u:
							File.WriteAllBytes(Path.Combine(text, Path.GetFileName(path)), ext4Filesystem.ReadFile(ext4Inode));
							num = (int)(num2 * 341605207) ^ -242132179;
							continue;
						case 5u:
							num3 = 0;
							num = (int)((num2 * 241026073) ^ 0x110DCC0A);
							continue;
						case 4u:
							text = Path.Combine(EvidenceDir, _003CModule_003E.smethod_2<string>(605094031) + DateTime.Now.ToString(_003CModule_003E.smethod_4<string>(-1619862942)));
							Directory.CreateDirectory(text);
							array = new string[3]
							{
								_003CModule_003E.smethod_3<string>(1998048159),
								_003CModule_003E.smethod_2<string>(-1484634560),
								_003CModule_003E.smethod_2<string>(-887377614)
							};
							num = -1284513975;
							continue;
						case 2u:
							path = array[num3];
							num = -1365285786;
							continue;
						case 1u:
						{
							int num4;
							if (num3 >= array.Length)
							{
								num = -988550666;
								num4 = -988550666;
							}
							else
							{
								num = -1728429813;
								num4 = -1728429813;
							}
							continue;
						}
						case 3u:
							break;
						default:
							result = text;
							goto end_IL_01dc;
						}
						goto IL_021b;
						continue;
						end_IL_01dc:
						break;
					}
					break;
				}
			}
			finally
			{
				if (dynamicVhd != null)
				{
					while (true)
					{
						IL_025e:
						int num7 = -1102277318;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num7 ^ -1753842405)) % 3)
							{
							case 1u:
								goto IL_022c;
							default:
								goto end_IL_0240;
							case 0u:
								break;
							case 2u:
								goto end_IL_0240;
							}
							goto IL_025e;
							IL_022c:
							((IDisposable)dynamicVhd).Dispose();
							num7 = (int)(num2 * 2116662275) ^ -124175730;
							continue;
							end_IL_0240:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
			while (true)
			{
				IL_0298:
				int num8 = -1394647729;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num8 ^ -1753842405)) % 3)
					{
					case 2u:
						goto IL_0269;
					default:
						goto end_IL_027a;
					case 0u:
						break;
					case 1u:
						goto end_IL_027a;
					}
					goto IL_0298;
					IL_0269:
					result = null;
					num8 = ((int)num2 * -1268767951) ^ 0x5EED5F3F;
					continue;
					end_IL_027a:
					break;
				}
				break;
			}
		}
		return result;
	}

	private static string? PubgCodeDir(Ext4Filesystem fs)
	{
		Ext4Inode ext4Inode = fs.TryResolve(_003CModule_003E.smethod_6<string>(815339972));
		if (ext4Inode == null)
		{
			uint num = 1678432096u;
			return null;
		}
		string text = default;
		using (List<(string, uint, byte)>.Enumerator enumerator = fs.ListDirectory(ext4Inode).GetEnumerator())
		{
			bool flag = default;
			Ext4Inode ext4Inode2 = default;
			(string, uint, byte) current2 = default;
			while (enumerator.MoveNext())
			{
				while (true)
				{
					(string, uint, byte) current = enumerator.Current;
					int num2 = 1763305678;
					while (true)
					{
						uint num;
						switch ((num = (uint)(num2 ^ 0x397360D3)) % 14)
						{
						case 13u:
							break;
						case 11u:
							text = current.Item1;
							num2 = ((int)num * -1185751736) ^ 0x656041E0;
							continue;
						case 10u:
							num2 = 1983224463;
							continue;
						case 9u:
							flag = false;
							num2 = 517547543;
							continue;
						case 8u:
							goto IL_0091;
						case 7u:
							goto IL_00a2;
						case 5u:
							goto IL_00d1;
						case 4u:
							ext4Inode2 = fs.Inode(current.Item2);
							num2 = 699146428;
							continue;
						case 3u:
							goto IL_0116;
						case 1u:
							flag = true;
							num2 = 517547543;
							continue;
						case 0u:
							text = _003CModule_003E.smethod_6<string>(1629131063) + current.Item1;
							num2 = 1837085993;
							continue;
						case 2u:
							goto end_IL_0157;
						default:
							goto IL_01b1;
						case 6u:
							goto end_IL_01a2;
						}
						int num3;
						if (text == _003CModule_003E.smethod_4<string>(1641142035))
						{
							num2 = 979367530;
							num3 = 979367530;
						}
						else
						{
							num2 = 891597338;
							num3 = 891597338;
						}
						continue;
						IL_01b1:
						using (List<(string, uint, byte)>.Enumerator enumerator2 = fs.ListDirectory(ext4Inode2).GetEnumerator())
						{
							while (true)
							{
								IL_0315:
								int num4;
								int num5;
								if (!enumerator2.MoveNext())
								{
									num4 = 250025466;
									num5 = 250025466;
								}
								else
								{
									num4 = 1833962039;
									num5 = 1833962039;
								}
								while (true)
								{
									switch ((num = (uint)(num4 ^ 0x397360D3)) % 8)
									{
									case 7u:
										text = _003CModule_003E.smethod_4<string>(462191628) + current.Item1 + _003CModule_003E.smethod_5<string>(1041267693) + current2.Item1;
										num4 = 19770382;
										continue;
									case 6u:
										num4 = 1833962039;
										continue;
									case 4u:
										current2 = enumerator2.Current;
										num4 = 994812968;
										continue;
									case 3u:
									{
										int num7;
										if (current2.Item1.StartsWith(_003CModule_003E.smethod_5<string>(295513861), StringComparison.Ordinal))
										{
											num4 = 21634843;
											num7 = 21634843;
										}
										else
										{
											num4 = 731209633;
											num7 = 731209633;
										}
										continue;
									}
									case 0u:
									{
										DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
										defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(462191628));
										defaultInterpolatedStringHandler.AppendFormatted(current.Item1);
										defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1184060681));
										defaultInterpolatedStringHandler.AppendFormatted(current2.Item1);
										defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(1976643229));
										int num6;
										if (fs.TryResolve(defaultInterpolatedStringHandler.ToStringAndClear()) != null)
										{
											num4 = 1913327492;
											num6 = 1913327492;
										}
										else
										{
											num4 = 731209633;
											num6 = 731209633;
										}
										continue;
									}
									default:
										goto end_IL_02d4;
									case 2u:
										break;
									case 1u:
										goto end_IL_02d4;
									case 5u:
										goto end_IL_01a2;
									}
									goto IL_0315;
									continue;
									end_IL_02d4:
									break;
								}
								break;
							}
						}
						goto IL_0335;
						IL_0116:
						if (ext4Inode2.IsDirectory)
						{
							num2 = (int)(num * 1954185373) ^ -1352837982;
							continue;
						}
						goto IL_0335;
						IL_00a2:
						int num8;
						if (text == _003CModule_003E.smethod_5<string>(668390777))
						{
							num2 = 979367530;
							num8 = 979367530;
						}
						else
						{
							num2 = 2001644900;
							num8 = 2001644900;
						}
						continue;
						IL_00d1:
						int num9;
						if (current.Item1.StartsWith(_003CModule_003E.smethod_6<string>(1352839382), StringComparison.Ordinal))
						{
							num2 = 683581601;
							num9 = 683581601;
						}
						else
						{
							num2 = 1311043099;
							num9 = 1311043099;
						}
						continue;
						IL_0091:
						if (!flag)
						{
							num2 = 1503875720;
							continue;
						}
						goto IL_0335;
						continue;
						end_IL_0157:
						break;
					}
					continue;
					end_IL_01a2:
					break;
				}
				goto IL_0355;
				IL_0335:;
			}
		}
		return null;
		IL_0355:
		return text;
	}
}
