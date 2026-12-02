using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;

namespace PanelLoop.Core.Tac;

public sealed class TacPubgRecovery
{
	public enum ReinstallOutcome
	{
		Done,
		NeedsStorageRepair
	}

	public const string Pkg = "com.tencent.ig";

	public const string DataDir = "/sdcard/Android/data/com.tencent.ig";

	public const string ObbDir = "/sdcard/Android/obb/com.tencent.ig";

	public const long Meaningful = 52428800L;

	private static readonly JsonSerializerOptions Json = new JsonSerializerOptions
	{
		WriteIndented = true
	};

	private readonly TacEnvironment _env;

	private readonly TacController _ctl;

	private readonly TacGameInstaller _installer;

	public static readonly string[] ReinstallSteps;

	public static readonly string[] StorageRepairSteps;

	public static string VaultRoot => Path.Combine(TacEnvironment.BackupRoot, _003CModule_003E.smethod_5<string>(1585609775));

	public static string ApkDir => Path.Combine(VaultRoot, _003CModule_003E.smethod_3<string>(-950596077));

	public static string PointsDir => Path.Combine(VaultRoot, _003CModule_003E.smethod_3<string>(2145411221));

	public static string StagingDir => Path.Combine(VaultRoot, _003CModule_003E.smethod_6<string>(1017943966));

	public TacPubgRecovery(TacEnvironment env, TacController ctl, TacGameInstaller installer)
	{
		_env = env;
		_ctl = ctl;
		_installer = installer;
	}

	public PubgRecoveryReport Inspect(Action<string> log)
	{
		if (!_env.IsVmRunning())
		{
			return InspectOffline();
		}
		TacAdb tacAdb = new TacAdb(_env);
		try
		{
			tacAdb.ConnectVerified(log);
		}
		catch (TacException ex)
		{
			return new PubgRecoveryReport
			{
				State = PubgHealth.Unavailable,
				Headline = _003CModule_003E.smethod_4<string>(581998998),
				Evidence = { ex.Message }
			};
		}
		return InspectLive(tacAdb);
	}

	public PubgRecoveryReport InspectLive(TacAdb adb)
	{
		TacAdb.Result result = adb.Shell(_003CModule_003E.smethod_2<string>(-245618972), _003CModule_003E.smethod_2<string>(-672039442), _003CModule_003E.smethod_5<string>(-667348916), _003CModule_003E.smethod_5<string>(1217683950));
		bool flag = default;
		string text = default;
		int result2 = default;
		int? owner = default;
		int? recorded = default;
		int? uid = default;
		string version = default;
		long obb = default;
		long num3 = default;
		while (true)
		{
			int num = 858367309;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x6FCE5A4D)) % 13)
				{
				case 12u:
					flag = Regex.IsMatch(result.Output, _003CModule_003E.smethod_2<string>(-156245618) + Regex.Escape(_003CModule_003E.smethod_3<string>(2129524563)) + _003CModule_003E.smethod_3<string>(-1365377930));
					num = 225629407;
					continue;
				case 11u:
				{
					result = adb.Shell(_003CModule_003E.smethod_6<string>(410547658) + text + _003CModule_003E.smethod_4<string>(1172994377));
					int num7;
					if (!int.TryParse(result.Output.Trim(), out result2))
					{
						num = 2123535998;
						num7 = 2123535998;
					}
					else
					{
						num = 808697779;
						num7 = 808697779;
					}
					continue;
				}
				case 10u:
					owner = result2;
					num = ((int)num2 * -785664483) ^ 0x1E7D37B8;
					continue;
				case 9u:
					recorded = LatestPoint()?.Uid;
					num = 503433756;
					continue;
				case 8u:
				{
					string output = result.Output;
					uid = ParseUid(output);
					version = Regex.Match(output, _003CModule_003E.smethod_6<string>(1046379797)).Groups[1].Value;
					num = 1389703446;
					continue;
				}
				case 7u:
					obb = DuBytes(adb, _003CModule_003E.smethod_6<string>(1470462526));
					uid = null;
					owner = null;
					num = 1442135538;
					continue;
				case 6u:
					num3 = DuBytes(adb, _003CModule_003E.smethod_2<string>(-1648717263));
					num = 85285560;
					continue;
				case 4u:
					result = adb.Shell(_003CModule_003E.smethod_3<string>(-210386264), _003CModule_003E.smethod_3<string>(-1578479194), _003CModule_003E.smethod_2<string>(-2091374732));
					num = 740149755;
					continue;
				case 2u:
				{
					int num5;
					int num6;
					if (flag)
					{
						num5 = 411030028;
						num6 = 411030028;
					}
					else
					{
						num5 = 1216913814;
						num6 = 1216913814;
					}
					num = num5 ^ ((int)num2 * -1085295884);
					continue;
				}
				case 1u:
					version = "";
					num = ((int)num2 * -184086005) ^ 0xB3CBFD8;
					continue;
				case 0u:
				{
					text = string.Join(_003CModule_003E.smethod_6<string>(1403119222), new string[4]
					{
						_003CModule_003E.smethod_3<string>(-389522642),
						_003CModule_003E.smethod_5<string>(-695363829),
						_003CModule_003E.smethod_3<string>(-824657136),
						_003CModule_003E.smethod_3<string>(-541351687)
					}.Select((string p) => _003CModule_003E.smethod_6<string>(1068471245) + p + _003CModule_003E.smethod_5<string>(-812490802)));
					int num4;
					if (num3 > 0L)
					{
						num = 1687219007;
						num4 = 1687219007;
					}
					else
					{
						num = 2123535998;
						num4 = 2123535998;
					}
					continue;
				}
				case 3u:
					break;
				default:
					return Classify(flag, num3, obb, uid, owner, recorded, version, live: true);
				}
				break;
			}
		}
	}

	public static PubgRecoveryReport Classify(bool installed, long data, long obb, int? uid, int? owner, int? recorded, string version, bool live)
	{
		bool flag = data + obb >= 52428800L;
		string headline = default;
		PubgRecoveryReport pubgRecoveryReport = default;
		bool flag3 = default;
		PubgRecoveryReport pubgRecoveryReport2 = default;
		int? num3 = default;
		int? num6 = default;
		PubgHealth pubgHealth = default;
		bool flag2 = default;
		PubgRecoveryReport pubgRecoveryReport3 = default;
		while (true)
		{
			int num = 364658411;
			while (true)
			{
				uint num2;
				int num7;
				int num5;
				int num11;
				switch ((num2 = (uint)(num ^ 0x38C1C2E7)) % 44)
				{
				case 43u:
					headline = _003CModule_003E.smethod_4<string>(66538014);
					num = 1505250466;
					continue;
				case 42u:
					pubgRecoveryReport.Evidence.Add(_003CModule_003E.smethod_2<string>(-566382516));
					num = 2074057008;
					continue;
				case 41u:
					if (owner.HasValue)
					{
						num = ((int)num2 * -1354627591) ^ 0x7676D63B;
						continue;
					}
					goto IL_0069;
				case 40u:
				{
					int num9;
					int num10;
					if (flag3 & flag)
					{
						num9 = -161554130;
						num10 = -161554130;
					}
					else
					{
						num9 = -639715654;
						num10 = -639715654;
					}
					num = num9 ^ ((int)num2 * -275880296);
					continue;
				}
				case 39u:
					num = (int)(num2 * 660095016) ^ -1248737840;
					continue;
				case 38u:
					pubgRecoveryReport2.Uid = uid;
					num = (int)(num2 * 1441986258) ^ -935295201;
					continue;
				case 37u:
					num7 = ((num3 != num6) ? 1 : 0);
					goto IL_00f1;
				case 36u:
					goto IL_00fc;
				case 35u:
					goto IL_0129;
				case 34u:
					switch (pubgHealth)
					{
					case PubgHealth.StorageSuspect:
						break;
					case PubgHealth.ApkMissingDataFound:
						goto IL_00fc;
					case PubgHealth.FullyMissing:
						goto IL_0129;
					default:
						goto IL_0157;
					case PubgHealth.Healthy:
						goto IL_016a;
					}
					goto case 43u;
				case 30u:
					goto IL_016a;
				case 33u:
					num5 = 1;
					goto IL_006a;
				case 32u:
					headline = _003CModule_003E.smethod_5<string>(-961255992);
					num = 1630595240;
					continue;
				case 31u:
				{
					pubgRecoveryReport.Evidence.Add(_003CModule_003E.smethod_3<string>(202121176) + TacCleaner.Human(data + obb));
					int num4;
					if (flag2 | flag3)
					{
						num = 2000931257;
						num4 = 2000931257;
					}
					else
					{
						num = 2074057008;
						num4 = 2074057008;
					}
					continue;
				}
				case 29u:
					num6 = owner;
					num3 = uid;
					num = ((int)num2 * -1535655121) ^ 0x1C96B36B;
					continue;
				case 28u:
					if (installed)
					{
						num = ((int)num2 * -1867909318) ^ 0x58E490F2;
						continue;
					}
					goto IL_0210;
				case 27u:
					num11 = ((num6 != num3) ? 1 : 0);
					goto IL_0211;
				case 26u:
					num = (int)((num2 * 1874661360) ^ 0xFC39108);
					continue;
				case 25u:
					if (uid.HasValue)
					{
						num = (int)((num2 * 1635964613) ^ 0x3A0841BA);
						continue;
					}
					goto IL_0210;
				case 24u:
					pubgRecoveryReport2.State = pubgHealth;
					pubgRecoveryReport2.Live = live;
					pubgRecoveryReport2.Installed = installed;
					num = (int)(num2 * 1684094115) ^ -456666691;
					continue;
				case 23u:
					num6 = uid;
					num = (int)(num2 * 1062353010) ^ -1182613084;
					continue;
				case 20u:
					if (owner.HasValue)
					{
						num = ((int)num2 * -230352871) ^ -942513454;
						continue;
					}
					goto IL_0210;
				case 19u:
				{
					int num8;
					if (!live)
					{
						num = 1645994024;
						num8 = 1645994024;
					}
					else
					{
						num = 628002102;
						num8 = 628002102;
					}
					continue;
				}
				case 18u:
					pubgRecoveryReport2.RecordedUid = recorded;
					num = ((int)num2 * -1249096) ^ 0x46C4F206;
					continue;
				case 17u:
					pubgRecoveryReport2.Version = version;
					num = ((int)num2 * -869181434) ^ -925264969;
					continue;
				case 16u:
					pubgRecoveryReport2 = new PubgRecoveryReport();
					num = ((int)num2 * -2092910991) ^ 0xCDDC8DB;
					continue;
				case 15u:
					pubgRecoveryReport.Evidence.Add(_003CModule_003E.smethod_3<string>(1031684882));
					num = 628002102;
					continue;
				case 14u:
					if (uid.HasValue)
					{
						num = ((int)num2 * -2034956774) ^ -1194005334;
						continue;
					}
					goto IL_0385;
				case 13u:
					if (recorded.HasValue)
					{
						num = ((int)num2 * -1028900522) ^ 0x51500CA3;
						continue;
					}
					goto IL_0385;
				case 12u:
					pubgRecoveryReport2.ObbBytes = obb;
					num = (int)(num2 * 450692401) ^ -582732059;
					continue;
				case 11u:
					if (installed)
					{
						num = ((int)num2 * -1901107328) ^ -104043356;
						continue;
					}
					num5 = (flag ? 2 : 4);
					goto IL_006a;
				case 10u:
					pubgRecoveryReport3 = pubgRecoveryReport2;
					num = (int)((num2 * 964001877) ^ 0x71E7D597);
					continue;
				case 9u:
					if (installed)
					{
						num = (int)((num2 * 1195388007) ^ 0x715A2E5E);
						continue;
					}
					goto IL_0385;
				case 8u:
					num = (int)(num2 * 2072190058) ^ -1910849465;
					continue;
				case 7u:
					if (!flag2)
					{
						num = ((int)num2 * -1386968897) ^ 0x71DAFFD6;
						continue;
					}
					goto IL_0069;
				case 6u:
					pubgRecoveryReport2.DataBytes = data;
					num = ((int)num2 * -1026504405) ^ -1915268527;
					continue;
				case 5u:
					num = ((int)num2 * -258973187) ^ 0x2F7C7785;
					continue;
				case 4u:
					pubgRecoveryReport.Evidence.Add(installed ? (_003CModule_003E.smethod_3<string>(-364489722) + ((version.Length > 0) ? (_003CModule_003E.smethod_6<string>(-719758986) + version + _003CModule_003E.smethod_2<string>(-1053958216)) : "")) : _003CModule_003E.smethod_4<string>(810524157));
					num = 1172165364;
					continue;
				case 3u:
					pubgRecoveryReport3.Headline = headline;
					pubgRecoveryReport = pubgRecoveryReport2;
					num = 1950522923;
					continue;
				case 2u:
					num3 = recorded;
					num = ((int)num2 * -413581525) ^ 0x7B88BF3A;
					continue;
				case 1u:
					num = (int)((num2 * 221865731) ^ 0x5A378567);
					continue;
				case 0u:
					pubgRecoveryReport2.DataOwner = owner;
					num = ((int)num2 * -1019659582) ^ -1176793039;
					continue;
				case 22u:
					break;
				default:
					{
						return pubgRecoveryReport;
					}
					IL_016a:
					headline = _003CModule_003E.smethod_6<string>(1987850000);
					num = 668869142;
					continue;
					IL_0157:
					num = ((int)num2 * -152772194) ^ 0x1325EBF7;
					continue;
					IL_0129:
					headline = _003CModule_003E.smethod_5<string>(-874919525);
					num = 571853953;
					continue;
					IL_00fc:
					headline = _003CModule_003E.smethod_4<string>(1702569775) + TacCleaner.Human(data + obb) + _003CModule_003E.smethod_4<string>(-2099069145);
					num = 281652164;
					continue;
					IL_00f1:
					flag3 = (byte)num7 != 0;
					num = 792465260;
					continue;
					IL_0385:
					num7 = 0;
					goto IL_00f1;
					IL_006a:
					pubgHealth = (PubgHealth)num5;
					num = 84834367;
					continue;
					IL_0069:
					num5 = 3;
					goto IL_006a;
					IL_0210:
					num11 = 0;
					goto IL_0211;
					IL_0211:
					flag2 = (byte)num11 != 0;
					num = 1376214614;
					continue;
				}
				break;
			}
		}
	}

	public static int? ParseUid(string dumpsys)
	{
		Match match = Regex.Match(dumpsys, _003CModule_003E.smethod_2<string>(1655879685));
		if (!match.Success)
		{
			int? result = default;
			while (true)
			{
				int num = 1809668118;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x2262557B)) % 4)
					{
					case 1u:
						result = null;
						num = ((int)num2 * -1652307154) ^ 0x735CF06E;
						continue;
					case 2u:
						break;
					case 3u:
						return result;
					default:
						goto end_IL_0051;
					}
					break;
				}
				continue;
				end_IL_0051:
				break;
			}
		}
		return int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
	}

	private static long DuBytes(TacAdb adb, string dir)
	{
		TacAdb.Result result = adb.Run(120000, _003CModule_003E.smethod_6<string>(-676734081), adb.Serial, _003CModule_003E.smethod_4<string>(180202610), _003CModule_003E.smethod_3<string>(247506737) + dir + _003CModule_003E.smethod_5<string>(2128744089));
		Match match = default;
		while (true)
		{
			int num = -1120964847;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -252345772)) % 5)
				{
				case 1u:
					match = Regex.Match(result.Output, _003CModule_003E.smethod_2<string>(-1968694310), RegexOptions.Multiline);
					num = -1538457927;
					continue;
				case 0u:
				{
					int num3;
					int num4;
					if (match.Success)
					{
						num3 = 1549363557;
						num4 = 1549363557;
					}
					else
					{
						num3 = 1164351025;
						num4 = 1164351025;
					}
					num = num3 ^ (int)(num2 * 741575582);
					continue;
				}
				case 4u:
					break;
				default:
					return long.Parse(match.Groups[1].Value) * 1024L;
				case 3u:
					return 0L;
				}
				break;
			}
		}
	}

	public PubgRecoveryReport InspectOffline()
	{
		string path = Path.Combine(_env.Root, _003CModule_003E.smethod_3<string>(121353500), _003CModule_003E.smethod_3<string>(1603618947));
		Ext4Inode ext4Inode = default;
		bool installed = default;
		bool flag = default;
		(string, uint, byte) current = default;
		string item = default;
		PubgRecoveryReport result = default;
		while (true)
		{
			int num = -413804773;
			while (true)
			{
				int num14;
				uint num2;
				switch ((num2 = (uint)(num ^ -32705500)) % 4)
				{
				case 3u:
				{
					int num15;
					if (!File.Exists(path))
					{
						num14 = 438664220;
						num15 = 438664220;
					}
					else
					{
						num14 = 1935156643;
						num15 = 1935156643;
					}
					goto IL_0045;
				}
				case 0u:
					break;
				default:
					try
					{
						DynamicVhd dynamicVhd = new DynamicVhd(path);
						try
						{
							Ext4Filesystem ext4Filesystem = new Ext4Filesystem(dynamicVhd);
							while (true)
							{
								IL_00f9:
								int num3 = -1949322888;
								while (true)
								{
									Stopwatch budget;
									long data;
									long obb;
									switch ((num2 = (uint)(num3 ^ -32705500)) % 5)
									{
									case 4u:
										ext4Inode = ext4Filesystem.TryResolve(_003CModule_003E.smethod_2<string>(1093039693));
										num3 = -921000647;
										continue;
									case 3u:
										installed = false;
										num3 = (int)((num2 * 1835718258) ^ 0x4595DBE0);
										continue;
									case 2u:
										if (ext4Inode != null)
										{
											num3 = ((int)num2 * -1201261286) ^ -1126291367;
											continue;
										}
										goto IL_0327;
									case 0u:
										break;
									default:
										{
											using (List<(string, uint, byte)>.Enumerator enumerator = ext4Filesystem.ListDirectory(ext4Inode).GetEnumerator())
											{
												while (true)
												{
													IL_0309:
													int num4;
													int num5;
													if (enumerator.MoveNext())
													{
														num4 = -411039005;
														num5 = -411039005;
													}
													else
													{
														num4 = -353558510;
														num5 = -353558510;
													}
													while (true)
													{
														switch ((num2 = (uint)(num4 ^ -32705500)) % 15)
														{
														case 13u:
															flag = false;
															num4 = -590324941;
															continue;
														case 12u:
														{
															int num7;
															int num8;
															if (!ext4Filesystem.Inode(current.Item2).IsDirectory)
															{
																num7 = -2042216361;
																num8 = -2042216361;
															}
															else
															{
																num7 = -699788630;
																num8 = -699788630;
															}
															num4 = num7 ^ (int)(num2 * 965604285);
															continue;
														}
														case 11u:
														{
															int num10;
															if (!ext4Filesystem.ListDirectory(ext4Filesystem.Inode(current.Item2)).Any(((string Name, uint Inode, byte Type) p) => p.Name.StartsWith(_003CModule_003E.smethod_3<string>(396929916), StringComparison.Ordinal)))
															{
																num4 = -1485573163;
																num10 = -1485573163;
															}
															else
															{
																num4 = -420122178;
																num10 = -420122178;
															}
															continue;
														}
														case 10u:
															flag = true;
															num4 = -1507254834;
															continue;
														case 9u:
														{
															int num11;
															if (!(item == _003CModule_003E.smethod_6<string>(1890338792)))
															{
																num4 = -415606349;
																num11 = -415606349;
															}
															else
															{
																num4 = -1505681910;
																num11 = -1505681910;
															}
															continue;
														}
														case 8u:
															num4 = -411039005;
															continue;
														case 7u:
															num4 = ((int)num2 * -1870981413) ^ 0x71276C1D;
															continue;
														case 6u:
														{
															int num9;
															if (item == _003CModule_003E.smethod_2<string>(666619223))
															{
																num4 = -1505681910;
																num9 = -1505681910;
															}
															else
															{
																num4 = -1443586904;
																num9 = -1443586904;
															}
															continue;
														}
														case 5u:
															installed = true;
															num4 = (int)(num2 * 1322038643) ^ -955588810;
															continue;
														case 4u:
															num4 = ((int)num2 * -1123235762) ^ -1955837862;
															continue;
														case 3u:
															current = enumerator.Current;
															num4 = -796400232;
															continue;
														case 2u:
														{
															int num6;
															if (!flag)
															{
																num4 = -1645851506;
																num6 = -1645851506;
															}
															else
															{
																num4 = -1485573163;
																num6 = -1485573163;
															}
															continue;
														}
														case 0u:
															item = current.Item1;
															num4 = (int)((num2 * 2108096613) ^ 0x57982CDC);
															continue;
														default:
															goto end_IL_02ab;
														case 14u:
															break;
														case 1u:
															goto end_IL_02ab;
														}
														goto IL_0309;
														continue;
														end_IL_02ab:
														break;
													}
													break;
												}
											}
											goto IL_0327;
										}
										IL_0327:
										budget = Stopwatch.StartNew();
										data = TreeBytes(ext4Filesystem, _003CModule_003E.smethod_4<string>(1942168997), budget);
										obb = TreeBytes(ext4Filesystem, _003CModule_003E.smethod_3<string>(-470933206), budget);
										while (true)
										{
											IL_03b4:
											int num12 = -1364648125;
											while (true)
											{
												switch ((num2 = (uint)(num12 ^ -32705500)) % 3)
												{
												case 1u:
													goto IL_0358;
												default:
													goto end_IL_0396;
												case 2u:
													break;
												case 0u:
													goto end_IL_0396;
												}
												goto IL_03b4;
												IL_0358:
												result = Classify(installed, data, obb, null, null, null, "", live: false);
												num12 = ((int)num2 * -1864248887) ^ 0x4F9F0B79;
												continue;
												end_IL_0396:
												break;
											}
											break;
										}
										goto end_IL_00d3;
									}
									goto IL_00f9;
									continue;
									end_IL_00d3:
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
									IL_03f4:
									int num13 = -613170376;
									while (true)
									{
										switch ((num2 = (uint)(num13 ^ -32705500)) % 3)
										{
										case 1u:
											goto IL_03c2;
										default:
											goto end_IL_03d6;
										case 0u:
											break;
										case 2u:
											goto end_IL_03d6;
										}
										goto IL_03f4;
										IL_03c2:
										((IDisposable)dynamicVhd).Dispose();
										num13 = ((int)num2 * -265599907) ^ 0x488A4CE7;
										continue;
										end_IL_03d6:
										break;
									}
									break;
								}
							}
						}
					}
					catch (Exception ex)
					{
						result = new PubgRecoveryReport
						{
							State = PubgHealth.Unavailable,
							Headline = _003CModule_003E.smethod_3<string>(95677692),
							Evidence = { ex.Message }
						};
					}
					return result;
				case 2u:
					return new PubgRecoveryReport
					{
						State = PubgHealth.Unavailable,
						Headline = _003CModule_003E.smethod_5<string>(-1420469375)
					};
				}
				break;
				IL_0045:
				num = num14 ^ ((int)num2 * -532947062);
			}
		}
	}

	private static long TreeBytes(Ext4Filesystem fs, string path, Stopwatch budget)
	{
		Ext4Inode ext4Inode = fs.TryResolve(path);
		if (ext4Inode == null)
		{
			goto IL_000b;
		}
		goto IL_0053;
		IL_000b:
		int num = -573648702;
		goto IL_0026;
		IL_0026:
		Stack<Ext4Inode> stack = default;
		long num4 = default;
		Ext4Inode ext4Inode2 = default;
		bool flag = default;
		(string, uint, byte) current = default;
		string text = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -2133701873)) % 6)
			{
			case 5u:
				break;
			case 0u:
				stack = new Stack<Ext4Inode>();
				num = (int)((num2 * 166753995) ^ 0x14F3D290);
				continue;
			case 2u:
				goto IL_0053;
			case 1u:
				return 0L;
			case 3u:
				stack.Push(ext4Inode);
				goto IL_0247;
			default:
				{
					Ext4Inode inode = stack.Pop();
					using (List<(string, uint, byte)>.Enumerator enumerator = fs.ListDirectory(inode).GetEnumerator())
					{
						while (true)
						{
							IL_0229:
							int num5;
							int num6;
							if (enumerator.MoveNext())
							{
								num5 = -1976394886;
								num6 = -1976394886;
							}
							else
							{
								num5 = -1490461770;
								num6 = -1490461770;
							}
							while (true)
							{
								switch ((num2 = (uint)(num5 ^ -2133701873)) % 14)
								{
								case 12u:
									num4 += ext4Inode2.Size;
									num5 = -958378619;
									continue;
								case 11u:
									flag = false;
									num5 = -591029643;
									continue;
								case 9u:
									stack.Push(ext4Inode2);
									num5 = ((int)num2 * -1341511885) ^ 0x26D26B6C;
									continue;
								case 8u:
									num5 = ((int)num2 * -116512015) ^ -15073389;
									continue;
								case 7u:
									current = enumerator.Current;
									num5 = -775399231;
									continue;
								case 6u:
									num5 = (int)((num2 * 49545609) ^ 0x1E760EAF);
									continue;
								case 5u:
								{
									ext4Inode2 = fs.Inode(current.Item2);
									int num10;
									int num11;
									if (ext4Inode2.IsDirectory)
									{
										num10 = 1730578035;
										num11 = 1730578035;
									}
									else
									{
										num10 = 10926988;
										num11 = 10926988;
									}
									num5 = num10 ^ ((int)num2 * -1155508161);
									continue;
								}
								case 4u:
								{
									int num9;
									if (flag)
									{
										num5 = -958378619;
										num9 = -958378619;
									}
									else
									{
										num5 = -128627538;
										num9 = -128627538;
									}
									continue;
								}
								case 3u:
								{
									int num8;
									if (text == _003CModule_003E.smethod_4<string>(1641142035))
									{
										num5 = -224111398;
										num8 = -224111398;
									}
									else
									{
										num5 = -1600966084;
										num8 = -1600966084;
									}
									continue;
								}
								case 2u:
								{
									(text, _, _) = current;
									int num7;
									if (text == _003CModule_003E.smethod_4<string>(-1703415531))
									{
										num5 = -224111398;
										num7 = -224111398;
									}
									else
									{
										num5 = -2078255990;
										num7 = -2078255990;
									}
									continue;
								}
								case 1u:
									flag = true;
									num5 = -1318755511;
									continue;
								case 0u:
									num5 = -1976394886;
									continue;
								default:
									goto end_IL_01cf;
								case 10u:
									break;
								case 13u:
									goto end_IL_01cf;
								}
								goto IL_0229;
								continue;
								end_IL_01cf:
								break;
							}
							break;
						}
					}
					goto IL_0247;
				}
				IL_0247:
				if (stack.Count > 0)
				{
					while (true)
					{
						int num3 = -1071212665;
						while (true)
						{
							switch ((num2 = (uint)(num3 ^ -2133701873)) % 3)
							{
							case 1u:
								break;
							case 0u:
								goto end_IL_0271;
							default:
								goto end_IL_028f;
							}
							if (budget.ElapsedMilliseconds >= 20000L)
							{
								num3 = ((int)num2 * -1715878138) ^ 0x592AE5F9;
								continue;
							}
							goto default;
							continue;
							end_IL_0271:
							break;
						}
						continue;
						end_IL_028f:
						break;
					}
				}
				return num4;
			}
			break;
		}
		goto IL_000b;
		IL_0053:
		num4 = 0L;
		num = -1810428007;
		goto IL_0026;
	}

	public static VaultApk? KeptApk()
	{
		string path = Path.Combine(ApkDir, _003CModule_003E.smethod_3<string>(-1169020508));
		VaultApk result = default;
		try
		{
			object obj;
			if (File.Exists(path))
			{
				obj = JsonSerializer.Deserialize<VaultApk>(File.ReadAllText(path));
				goto IL_002f;
			}
			goto IL_00aa;
			IL_00aa:
			int num = 1415470178;
			goto IL_0081;
			IL_002f:
			VaultApk vaultApk = (VaultApk)obj;
			num = 906989031;
			goto IL_0081;
			IL_0081:
			while (true)
			{
				uint num2;
				object obj2;
				switch ((num2 = (uint)(num ^ 0x37276D0B)) % 6)
				{
				case 5u:
					break;
				case 3u:
					obj2 = null;
					goto IL_0038;
				case 2u:
					if (!File.Exists(vaultApk.File))
					{
						num = (int)((num2 * 32127787) ^ 0x43159788);
						continue;
					}
					obj2 = vaultApk;
					goto IL_0038;
				case 0u:
				{
					int num3;
					int num4;
					if (vaultApk != null)
					{
						num3 = 1680670645;
						num4 = 1680670645;
					}
					else
					{
						num3 = 1872261282;
						num4 = 1872261282;
					}
					num = num3 ^ (int)(num2 * 1839895973);
					continue;
				}
				default:
					goto end_IL_0015;
				case 4u:
					goto IL_00aa;
				case 1u:
					goto end_IL_0015;
					IL_0038:
					result = (VaultApk)obj2;
					num = 1049707024;
					continue;
				}
				break;
			}
			obj = null;
			goto IL_002f;
			end_IL_0015:;
		}
		catch
		{
			result = null;
		}
		return result;
	}

	public static VaultApk KeepApk(string apkPath, string version, Action<string> log)
	{
		ApkInfo apkInfo = TacGameInstaller.Inspect(apkPath);
		string text3 = default;
		string text = default;
		string text2 = default;
		while (true)
		{
			int num = 1135243335;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x3C74C73B)) % 14)
				{
				case 10u:
				{
					text3 = text + _003CModule_003E.smethod_3<string>(1806502469);
					File.Copy(apkPath, text3, overwrite: true);
					int num14;
					if (!(FileSha(text3) != text2))
					{
						num = 881143771;
						num14 = 881143771;
					}
					else
					{
						num = 667085546;
						num14 = 667085546;
					}
					continue;
				}
				case 9u:
				{
					int num8;
					int num9;
					if (!(FileSha(text) != text2))
					{
						num8 = 1749318613;
						num9 = 1749318613;
					}
					else
					{
						num8 = 777297678;
						num9 = 777297678;
					}
					num = num8 ^ (int)(num2 * 1746099259);
					continue;
				}
				case 8u:
				{
					int num12;
					int num13;
					if (File.Exists(text))
					{
						num12 = -1214983600;
						num13 = -1214983600;
					}
					else
					{
						num12 = -1967260969;
						num13 = -1967260969;
					}
					num = num12 ^ (int)(num2 * 677759348);
					continue;
				}
				case 7u:
				{
					string apkDir = ApkDir;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(257823765));
					defaultInterpolatedStringHandler.AppendFormatted(Safe(version));
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(658107475));
					defaultInterpolatedStringHandler.AppendFormatted(text2.Substring(0, 8));
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1469206705));
					text = Path.Combine(apkDir, defaultInterpolatedStringHandler.ToStringAndClear());
					num = 52263993;
					continue;
				}
				case 6u:
				{
					int num6;
					int num7;
					if (apkInfo.Has32)
					{
						num6 = -1082112297;
						num7 = -1082112297;
					}
					else
					{
						num6 = -1218114190;
						num7 = -1218114190;
					}
					num = num6 ^ (int)(num2 * 284394700);
					continue;
				}
				case 5u:
				{
					int num10;
					int num11;
					if (apkInfo.Has64)
					{
						num10 = -885029307;
						num11 = -885029307;
					}
					else
					{
						num10 = -480737355;
						num11 = -480737355;
					}
					num = num10 ^ ((int)num2 * -653521006);
					continue;
				}
				case 4u:
					File.Move(text3, text, overwrite: true);
					num = 455758052;
					continue;
				case 3u:
					File.Delete(text3);
					num = (int)(num2 * 339280798) ^ -337576719;
					continue;
				case 1u:
					text2 = FileSha(apkPath);
					num = ((int)num2 * -959807219) ^ 0x31B1B20B;
					continue;
				case 0u:
					Directory.CreateDirectory(ApkDir);
					EnsureSpace(ApkDir, apkInfo.Bytes + 268435456L, _003CModule_003E.smethod_6<string>(-61587960));
					num = 1008505262;
					continue;
				case 13u:
					break;
				case 2u:
					throw new TacException(_003CModule_003E.smethod_4<string>(-2051763578));
				default:
				{
					IEnumerator<string> enumerator = Directory.EnumerateFiles(ApkDir, _003CModule_003E.smethod_2<string>(-351044344)).GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							string current;
							while (true)
							{
								current = enumerator.Current;
								int num3 = 37833311;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ 0x3C74C73B)) % 3)
									{
									case 0u:
										num3 = 1254255899;
										continue;
									case 1u:
										break;
									default:
										goto end_IL_0293;
									}
									break;
								}
								continue;
								end_IL_0293:
								break;
							}
							if (!current.Equals(text, StringComparison.OrdinalIgnoreCase))
							{
								try
								{
									File.Delete(current);
								}
								catch
								{
								}
							}
						}
					}
					finally
					{
						if (enumerator != null)
						{
							while (true)
							{
								IL_02fe:
								int num4 = 791053146;
								while (true)
								{
									switch ((num2 = (uint)(num4 ^ 0x3C74C73B)) % 3)
									{
									case 2u:
										goto IL_02cb;
									default:
										goto end_IL_02e0;
									case 0u:
										break;
									case 1u:
										goto end_IL_02e0;
									}
									goto IL_02fe;
									IL_02cb:
									enumerator.Dispose();
									num4 = (int)((num2 * 1040490113) ^ 0x378C8218);
									continue;
									end_IL_02e0:
									break;
								}
								break;
							}
						}
					}
					VaultApk vaultApk = new VaultApk
					{
						File = text,
						Sha256 = text2,
						Version = version,
						Abis = apkInfo.Abis,
						Bytes = apkInfo.Bytes,
						OriginalPath = apkPath,
						Saved = DateTime.Now
					};
					while (true)
					{
						int num5 = 516896748;
						while (true)
						{
							switch ((num2 = (uint)(num5 ^ 0x3C74C73B)) % 3)
							{
							case 1u:
								goto IL_034d;
							case 2u:
								break;
							default:
								log(_003CModule_003E.smethod_2<string>(-1203885284));
								return vaultApk;
							}
							break;
							IL_034d:
							File.WriteAllText(Path.Combine(ApkDir, _003CModule_003E.smethod_4<string>(1521334665)), JsonSerializer.Serialize(vaultApk, Json));
							num5 = 1301407358;
						}
					}
				}
				case 12u:
					throw new TacException(_003CModule_003E.smethod_2<string>(-1021437645));
				}
				break;
			}
		}
	}

	public static RecoveryPoint? LatestPoint()
	{
		RecoveryPoint result = default;
		try
		{
			object obj;
			if (Directory.Exists(PointsDir))
			{
				obj = Directory.EnumerateFiles(PointsDir, _003CModule_003E.smethod_2<string>(1172189897), SearchOption.AllDirectories).OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault();
				goto IL_0075;
			}
			goto IL_00a0;
			IL_0075:
			string text = (string)obj;
			int num = 146386880;
			goto IL_007b;
			IL_00a0:
			num = 276869000;
			goto IL_007b;
			IL_007b:
			while (true)
			{
				uint num2;
				object obj2;
				switch ((num2 = (uint)(num ^ 0x631D7C18)) % 5)
				{
				case 4u:
					obj2 = JsonSerializer.Deserialize<RecoveryPoint>(File.ReadAllText(text));
					goto IL_0057;
				case 3u:
					if (text != null)
					{
						num = (int)(num2 * 808722) ^ -1063434143;
						continue;
					}
					obj2 = null;
					goto IL_0057;
				case 2u:
					break;
				default:
					goto end_IL_0000;
				case 0u:
					goto IL_00a0;
				case 1u:
					goto end_IL_0000;
					IL_0057:
					result = (RecoveryPoint)obj2;
					num = 1222402537;
					continue;
				}
				break;
			}
			obj = null;
			goto IL_0075;
			end_IL_0000:;
		}
		catch
		{
			while (true)
			{
				IL_00d8:
				int num3 = 762024520;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num3 ^ 0x631D7C18)) % 3)
					{
					case 1u:
						goto IL_00ac;
					default:
						goto end_IL_00bb;
					case 2u:
						break;
					case 0u:
						goto end_IL_00bb;
					}
					goto IL_00d8;
					IL_00ac:
					result = null;
					num3 = ((int)num2 * -2042520635) ^ -1799518952;
					continue;
					end_IL_00bb:
					break;
				}
				break;
			}
		}
		return result;
	}

	public RecoveryPoint CreatePoint(Action<string> log)
	{
		TacAdb tacAdb = new TacAdb(_env);
		tacAdb.ConnectVerified(log);
		TacAdb.Result result = default;
		string text2 = default;
		string output = default;
		RecoveryPoint recoveryPoint3 = default;
		int count2 = default;
		RecoveryPoint recoveryPoint4 = default;
		long obbBytes = default;
		while (true)
		{
			int num = -196777725;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -937046116)) % 7)
				{
				case 4u:
					tacAdb.Sync();
					num = ((int)num2 * -1009167388) ^ -970930807;
					continue;
				case 3u:
					result = tacAdb.Shell(_003CModule_003E.smethod_4<string>(-1500063331), _003CModule_003E.smethod_4<string>(410587671), _003CModule_003E.smethod_4<string>(-1660408354));
					num = -476942364;
					continue;
				case 2u:
					text2 = Path.Combine(PointsDir, DateTime.Now.ToString(_003CModule_003E.smethod_2<string>(-2043588640)));
					num = -1469913348;
					continue;
				case 1u:
					Directory.CreateDirectory(text2);
					num = ((int)num2 * -1129966634) ^ -1624790091;
					continue;
				case 0u:
					output = result.Output;
					num = (int)(num2 * 1259739839) ^ -1291951492;
					continue;
				case 5u:
					break;
				default:
				{
					RecoveryPoint recoveryPoint = new RecoveryPoint
					{
						Created = DateTime.Now,
						Uid = ParseUid(output),
						Version = Regex.Match(output, _003CModule_003E.smethod_4<string>(-778194278)).Groups[1].Value,
						KeymapProfile = null
					};
					try
					{
						string text = Path.Combine(text2, _003CModule_003E.smethod_5<string>(-363783485));
						while (true)
						{
							IL_01c2:
							int num3 = -852269297;
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ -937046116)) % 4)
								{
								case 3u:
								{
									int num4;
									int num5;
									if (_ctl.CopyActiveSav(tacAdb, text, log) == null)
									{
										num4 = -2031143187;
										num5 = -2031143187;
									}
									else
									{
										num4 = -1680627744;
										num5 = -1680627744;
									}
									num3 = num4 ^ (int)(num2 * 1099854748);
									continue;
								}
								case 0u:
									recoveryPoint.ActiveSav = text;
									num3 = (int)(num2 * 2073759120) ^ -449306887;
									continue;
								default:
									goto end_IL_01a0;
								case 2u:
									break;
								case 1u:
									goto end_IL_01a0;
								}
								goto IL_01c2;
								continue;
								end_IL_01a0:
								break;
							}
							break;
						}
					}
					catch (TacException ex)
					{
						while (true)
						{
							IL_020e:
							int num6 = -598335406;
							while (true)
							{
								switch ((num2 = (uint)(num6 ^ -937046116)) % 3)
								{
								case 1u:
									goto IL_01cf;
								default:
									goto end_IL_01f0;
								case 0u:
									break;
								case 2u:
									goto end_IL_01f0;
								}
								goto IL_020e;
								IL_01cf:
								log(_003CModule_003E.smethod_2<string>(-533491983) + ex.Message);
								num6 = -1723257924;
								continue;
								end_IL_01f0:
								break;
							}
							break;
						}
					}
					List<ManifestEntry> list = Manifest(tacAdb, _003CModule_003E.smethod_5<string>(-1397405553));
					while (true)
					{
						int num7 = -908196304;
						while (true)
						{
							switch ((num2 = (uint)(num7 ^ -937046116)) % 6)
							{
							case 5u:
								recoveryPoint3.ObbFiles = count2;
								num7 = ((int)num2 * -2017404337) ^ 0x5F9193A9;
								continue;
							case 4u:
							{
								List<ManifestEntry> list2 = Manifest(tacAdb, _003CModule_003E.smethod_3<string>(308564660));
								WriteManifest(Path.Combine(text2, _003CModule_003E.smethod_2<string>(-1144488029)), list);
								WriteManifest(Path.Combine(text2, _003CModule_003E.smethod_3<string>(1219538930)), list2);
								RecoveryPoint recoveryPoint2 = recoveryPoint;
								recoveryPoint3 = recoveryPoint;
								recoveryPoint4 = recoveryPoint;
								int count = list.Count;
								long dataBytes = list.Sum((ManifestEntry e) => e.Size);
								count2 = list2.Count;
								obbBytes = list2.Sum((ManifestEntry e) => e.Size);
								recoveryPoint.DataFiles = count;
								recoveryPoint2.DataBytes = dataBytes;
								num7 = -1923804849;
								continue;
							}
							case 2u:
								recoveryPoint4.ObbBytes = obbBytes;
								File.WriteAllText(Path.Combine(text2, _003CModule_003E.smethod_2<string>(1172189897)), JsonSerializer.Serialize(recoveryPoint, Json));
								PrunePoints(8);
								num7 = -268707753;
								continue;
							case 1u:
								log(_003CModule_003E.smethod_4<string>(473242414) + recoveryPoint.Version + _003CModule_003E.smethod_6<string>(779896645) + ((recoveryPoint.ActiveSav == null) ? _003CModule_003E.smethod_5<string>(668390777) : _003CModule_003E.smethod_4<string>(966570790)));
								num7 = -1895870851;
								continue;
							case 0u:
								break;
							default:
								return recoveryPoint;
							}
							break;
						}
					}
				}
				}
				break;
			}
		}
	}

	private static void PrunePoints(int keep)
	{
		try
		{
			IEnumerator<DirectoryInfo> enumerator = (from d in new DirectoryInfo(PointsDir).GetDirectories()
				orderby d.Name descending
				select d).Skip(keep).GetEnumerator();
			try
			{
				while (true)
				{
					int num;
					int num2;
					if (enumerator.MoveNext())
					{
						num = 1272098571;
						num2 = 1272098571;
					}
					else
					{
						num = 1454418082;
						num2 = 1454418082;
					}
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num ^ 0x3FBA01E1)) % 4)
						{
						case 2u:
							enumerator.Current.Delete(recursive: true);
							num = 1882474472;
							continue;
						case 0u:
							num = 1272098571;
							continue;
						default:
							return;
						case 1u:
							break;
						case 3u:
							return;
						}
						break;
					}
				}
			}
			finally
			{
				if (enumerator != null)
				{
					while (true)
					{
						IL_00d5:
						int num4 = 1768092331;
						while (true)
						{
							uint num3;
							switch ((num3 = (uint)(num4 ^ 0x3FBA01E1)) % 3)
							{
							case 1u:
								goto IL_00a5;
							default:
								goto end_IL_00b8;
							case 2u:
								break;
							case 0u:
								goto end_IL_00b8;
							}
							goto IL_00d5;
							IL_00a5:
							enumerator.Dispose();
							num4 = (int)((num3 * 1065731015) ^ 0x6C922A6C);
							continue;
							end_IL_00b8:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
		}
	}

	public static List<ManifestEntry> Manifest(TacAdb adb, string dir)
	{
		return ParseManifest(adb.Run(300000, _003CModule_003E.smethod_3<string>(-1010236771), adb.Serial, _003CModule_003E.smethod_6<string>(-1214233491), ManifestCommand(dir)).Output);
	}

	internal static string ManifestCommand(string dir)
	{
		return _003CModule_003E.smethod_3<string>(-1679253762) + dir + _003CModule_003E.smethod_4<string>(509489436);
	}

	internal static string OpenUpCommand(string remote)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(153, 2);
		while (true)
		{
			int num = 1562488582;
			while (true)
			{
				switch ((uint)(num ^ 0x55B7FFAB) % 5u)
				{
				case 4u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(1932743049));
					num = 1194407737;
					continue;
				case 3u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-1679253762));
					num = 1447693882;
					continue;
				case 1u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1003354892));
					defaultInterpolatedStringHandler.AppendFormatted(remote);
					num = 1190516270;
					continue;
				case 0u:
					break;
				default:
					defaultInterpolatedStringHandler.AppendFormatted(remote);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(229189106));
					return defaultInterpolatedStringHandler.ToStringAndClear();
				}
				break;
			}
		}
	}

	public static List<ManifestEntry> ParseManifest(string output)
	{
		List<ManifestEntry> list = new List<ManifestEntry>();
		int num4 = default;
		string[] array = default;
		string text = default;
		int num3 = default;
		long result = default;
		while (true)
		{
			int num = 1233475217;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0xFC4E1E9)) % 11)
				{
				case 10u:
				{
					int num7;
					int num8;
					if (num4 <= 0)
					{
						num7 = -873830989;
						num8 = -873830989;
					}
					else
					{
						num7 = -1480433591;
						num8 = -1480433591;
					}
					num = num7 ^ (int)(num2 * 926347115);
					continue;
				}
				case 9u:
					array = output.Split('\n');
					num = (int)((num2 * 527188347) ^ 0x2259607E);
					continue;
				case 8u:
					num4 = text.IndexOf(' ');
					num = ((int)num2 * -1892544870) ^ -1990216493;
					continue;
				case 7u:
				{
					int num9;
					if (num3 >= array.Length)
					{
						num = 376943110;
						num9 = 376943110;
					}
					else
					{
						num = 1972130902;
						num9 = 1972130902;
					}
					continue;
				}
				case 6u:
					num3 = 0;
					num = (int)((num2 * 793026699) ^ 0x44370E5A);
					continue;
				case 5u:
				{
					int num5;
					int num6;
					if (!long.TryParse(text.Substring(0, num4), out result))
					{
						num5 = -612520887;
						num6 = -612520887;
					}
					else
					{
						num5 = -2067454179;
						num6 = -2067454179;
					}
					num = num5 ^ ((int)num2 * -1607990202);
					continue;
				}
				case 3u:
					list.Add(new ManifestEntry(text.Substring(num4 + 1), result));
					num = (int)(num2 * 1371919486) ^ -1526320803;
					continue;
				case 1u:
					text = array[num3].TrimEnd('\r');
					num = 1127622289;
					continue;
				case 0u:
					num3++;
					num = 1632393583;
					continue;
				case 4u:
					break;
				default:
					return list;
				}
				break;
			}
		}
	}

	private static void WriteManifest(string file, List<ManifestEntry> entries)
	{
		File.WriteAllLines(file, entries.Select((ManifestEntry e) =>
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
			defaultInterpolatedStringHandler.AppendFormatted(e.Size);
			defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(1312633739));
			defaultInterpolatedStringHandler.AppendFormatted(e.Path);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}), Encoding.UTF8);
	}

	public static (int Missing, int SizeMismatch) Verify(List<ManifestEntry> device, string deviceRoot, string hostRoot)
	{
		int num = 0;
		int num2 = 0;
		using (List<ManifestEntry>.Enumerator enumerator = device.GetEnumerator())
		{
			ManifestEntry current = default;
			FileInfo fileInfo = default;
			string path = default;
			while (true)
			{
				IL_019d:
				int num3;
				int num4;
				if (!enumerator.MoveNext())
				{
					num3 = 23027642;
					num4 = 23027642;
				}
				else
				{
					num3 = 897749058;
					num4 = 897749058;
				}
				while (true)
				{
					uint num5;
					switch ((num5 = (uint)(num3 ^ 0x6A6B04D7)) % 12)
					{
					case 11u:
						num++;
						num3 = (int)((num5 * 536509550) ^ 0x3118819C);
						continue;
					case 10u:
					{
						int num8;
						if (!current.Path.StartsWith(deviceRoot + _003CModule_003E.smethod_4<string>(1184060681), StringComparison.Ordinal))
						{
							num3 = 1842127335;
							num8 = 1842127335;
						}
						else
						{
							num3 = 1358707465;
							num8 = 1358707465;
						}
						continue;
					}
					case 8u:
					{
						int num9;
						if (fileInfo.Length == current.Size)
						{
							num3 = 1009633598;
							num9 = 1009633598;
						}
						else
						{
							num3 = 1811444471;
							num9 = 1811444471;
						}
						continue;
					}
					case 7u:
					{
						fileInfo = new FileInfo(Path.Combine(hostRoot, path));
						int num6;
						int num7;
						if (fileInfo.Exists)
						{
							num6 = -1914366100;
							num7 = -1914366100;
						}
						else
						{
							num6 = -442062881;
							num7 = -442062881;
						}
						num3 = num6 ^ (int)(num5 * 214005749);
						continue;
					}
					case 6u:
						num3 = 897749058;
						continue;
					case 4u:
						num2++;
						num3 = (int)(num5 * 1129410440) ^ -1165793218;
						continue;
					case 3u:
						num3 = (int)((num5 * 304620402) ^ 0x6BF9F8A0);
						continue;
					case 2u:
						path = current.Path.Substring(deviceRoot.Length + 1).Replace('/', Path.DirectorySeparatorChar);
						num3 = 2044861364;
						continue;
					case 1u:
						current = enumerator.Current;
						num3 = 1257021201;
						continue;
					case 0u:
						num++;
						num3 = (int)((num5 * 2129898336) ^ 0x582DE410);
						continue;
					default:
						goto end_IL_014b;
					case 9u:
						break;
					case 5u:
						goto end_IL_014b;
					}
					goto IL_019d;
					continue;
					end_IL_014b:
					break;
				}
				break;
			}
		}
		return (Missing: num, SizeMismatch: num2);
	}

	public static StagingState? PendingStaging()
	{
		StagingState result = default;
		try
		{
			string path = Path.Combine(StagingDir, _003CModule_003E.smethod_3<string>(1416753536));
			while (true)
			{
				IL_0066:
				int num = 563099240;
				while (true)
				{
					uint num2;
					object obj;
					switch ((num2 = (uint)(num ^ 0x573DA589)) % 4)
					{
					case 2u:
						obj = null;
						goto IL_0018;
					case 1u:
						if (!File.Exists(path))
						{
							num = ((int)num2 * -814616131) ^ 0xFCE2FE;
							continue;
						}
						obj = JsonSerializer.Deserialize<StagingState>(File.ReadAllText(path));
						goto IL_0018;
					default:
						goto end_IL_0045;
					case 3u:
						break;
					case 0u:
						goto end_IL_0045;
						IL_0018:
						result = (StagingState)obj;
						num = 438882217;
						continue;
					}
					goto IL_0066;
					continue;
					end_IL_0045:
					break;
				}
				break;
			}
		}
		catch
		{
			while (true)
			{
				IL_009e:
				int num3 = 733896565;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num3 ^ 0x573DA589)) % 3)
					{
					case 1u:
						goto IL_0072;
					default:
						goto end_IL_0081;
					case 0u:
						break;
					case 2u:
						goto end_IL_0081;
					}
					goto IL_009e;
					IL_0072:
					result = null;
					num3 = ((int)num2 * -1868919373) ^ 0x7CEEEA3E;
					continue;
					end_IL_0081:
					break;
				}
				break;
			}
		}
		return result;
	}

	public static StagingState? UsableStaging()
	{
		StagingState stagingState = PendingStaging();
		while (true)
		{
			int num = -487118190;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -59317852)) % 7)
				{
				case 6u:
				{
					int num7;
					int num8;
					if (stagingState != null)
					{
						num7 = 2044132187;
						num8 = 2044132187;
					}
					else
					{
						num7 = 1305163225;
						num8 = 1305163225;
					}
					num = num7 ^ ((int)num2 * -2045819291);
					continue;
				}
				case 4u:
				{
					int num5;
					int num6;
					if (!Directory.Exists(stagingState.Folder))
					{
						num5 = -674718706;
						num6 = -674718706;
					}
					else
					{
						num5 = -643684666;
						num6 = -643684666;
					}
					num = num5 ^ (int)(num2 * 1133238175);
					continue;
				}
				case 3u:
				{
					int num9;
					int num10;
					if (stagingState.Verified)
					{
						num9 = 1026467073;
						num10 = 1026467073;
					}
					else
					{
						num9 = 207594229;
						num10 = 207594229;
					}
					num = num9 ^ (int)(num2 * 1351954946);
					continue;
				}
				case 0u:
				{
					int num3;
					int num4;
					if (IsStale(stagingState))
					{
						num3 = 689690895;
						num4 = 689690895;
					}
					else
					{
						num3 = 983061340;
						num4 = 983061340;
					}
					num = num3 ^ ((int)num2 * -44936632);
					continue;
				}
				case 2u:
					break;
				default:
					return stagingState;
				case 5u:
					return null;
				}
				break;
			}
		}
	}

	public static bool IsStale(StagingState s)
	{
		return IsStale(s, TacAppList.LastCopy(), DateTime.Now);
	}

	public static bool IsStale(StagingState s, AppListCopy? lastList, DateTime now)
	{
		if ((object)lastList != null)
		{
			while (true)
			{
				int num = -874540870;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1768086655)) % 7)
					{
					case 6u:
					{
						int num5;
						int num6;
						if (!lastList.HasPubg)
						{
							num5 = -1056699878;
							num6 = -1056699878;
						}
						else
						{
							num5 = -1790892277;
							num6 = -1790892277;
						}
						num = num5 ^ (int)(num2 * 537264325);
						continue;
					}
					case 4u:
						break;
					case 3u:
					{
						int num3;
						int num4;
						if (!(lastList.Saved > s.Created))
						{
							num3 = -1970516043;
							num4 = -1970516043;
						}
						else
						{
							num3 = -1776295153;
							num4 = -1776295153;
						}
						num = num3 ^ (int)(num2 * 451510248);
						continue;
					}
					case 5u:
						goto end_IL_0096;
					case 0u:
						return true;
					case 2u:
						return now - s.Created > TimeSpan.FromDays(2.0);
					default:
						goto end_IL_00c3;
					}
					int num7;
					if (!(s.Stage == _003CModule_003E.smethod_2<string>(813261895)))
					{
						num = -1663283782;
						num7 = -1663283782;
					}
					else
					{
						num = -842068809;
						num7 = -842068809;
					}
					continue;
					end_IL_0096:
					break;
				}
				continue;
				end_IL_00c3:
				break;
			}
		}
		return false;
	}

	private static StagingState? ReuseStaging(Action<string> log)
	{
		StagingState stagingState = UsableStaging();
		StagingState stagingState2 = default;
		while (true)
		{
			int num = -1262916902;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -429491747)) % 10)
				{
				case 9u:
				{
					int num9;
					int num10;
					if (stagingState2 == null)
					{
						num9 = -1571082072;
						num10 = -1571082072;
					}
					else
					{
						num9 = -459649625;
						num10 = -459649625;
					}
					num = num9 ^ (int)(num2 * 696650359);
					continue;
				}
				case 8u:
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(29, 2);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(46741467));
					defaultInterpolatedStringHandler2.AppendFormatted(stagingState.Created, _003CModule_003E.smethod_5<string>(679620746));
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(-951030743));
					defaultInterpolatedStringHandler2.AppendFormatted(TacCleaner.Human(stagingState.Bytes));
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(-1010451067));
					log(defaultInterpolatedStringHandler2.ToStringAndClear());
					num = -928558091;
					continue;
				}
				case 7u:
				{
					int num5;
					int num6;
					if (stagingState2.Verified)
					{
						num5 = -435018867;
						num6 = -435018867;
					}
					else
					{
						num5 = -2097295114;
						num6 = -2097295114;
					}
					num = num5 ^ (int)(num2 * 2035652069);
					continue;
				}
				case 5u:
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(112, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-2018587943));
					defaultInterpolatedStringHandler.AppendFormatted(stagingState2.Created, _003CModule_003E.smethod_6<string>(-91755864));
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(698313593));
					log(defaultInterpolatedStringHandler.ToStringAndClear());
					num = -1327047363;
					continue;
				}
				case 4u:
					stagingState2 = PendingStaging();
					num = -463305074;
					continue;
				case 3u:
				{
					int num7;
					int num8;
					if (IsStale(stagingState2))
					{
						num7 = 669122529;
						num8 = 669122529;
					}
					else
					{
						num7 = 2018589830;
						num8 = 2018589830;
					}
					num = num7 ^ (int)(num2 * 285872225);
					continue;
				}
				case 1u:
				{
					int num3;
					int num4;
					if (stagingState != null)
					{
						num3 = -1018216445;
						num4 = -1018216445;
					}
					else
					{
						num3 = -696536547;
						num4 = -696536547;
					}
					num = num3 ^ ((int)num2 * -428034606);
					continue;
				}
				case 0u:
					break;
				default:
					return null;
				case 6u:
					return stagingState;
				}
				break;
			}
		}
	}

	private static void SaveStaging(StagingState s)
	{
		Directory.CreateDirectory(StagingDir);
		while (true)
		{
			int num = -1007517160;
			while (true)
			{
				switch ((uint)(num ^ -463270037) % 3u)
				{
				case 2u:
					goto IL_000d;
				default:
					return;
				case 0u:
					break;
				case 1u:
					return;
				}
				break;
				IL_000d:
				File.WriteAllText(Path.Combine(StagingDir, _003CModule_003E.smethod_3<string>(1416753536)), JsonSerializer.Serialize(s, Json));
				num = -283495070;
			}
		}
	}

	public static long SpaceNeeded(long survivingBytes)
	{
		return (long)((double)survivingBytes * 1.05) + 1073741824L;
	}

	public static long FreeSpace(string folder)
	{
		return new DriveInfo(Path.GetPathRoot(Path.GetFullPath(folder))).AvailableFreeSpace;
	}

	private static void EnsureSpace(string folder, long needed, string what)
	{
		long num = FreeSpace(folder);
		if (num >= needed)
		{
			return;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		while (true)
		{
			int num2 = -1243658715;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ -1982052111)) % 8)
				{
				case 6u:
					defaultInterpolatedStringHandler.AppendFormatted(TacCleaner.Human(needed));
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1155255227));
					defaultInterpolatedStringHandler.AppendFormatted(TacCleaner.Human(num));
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1891792043));
					num2 = -1550781796;
					continue;
				case 4u:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(63, 3);
					num2 = ((int)num3 * -396916426) ^ -1009426893;
					continue;
				case 3u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1379730799));
					num2 = -1942616041;
					continue;
				case 2u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-995684169));
					num2 = -1259736688;
					continue;
				case 1u:
					defaultInterpolatedStringHandler.AppendFormatted(what);
					num2 = (int)((num3 * 1752497940) ^ 0x4D2695AE);
					continue;
				default:
					return;
				case 0u:
					break;
				case 5u:
					throw new TacException(defaultInterpolatedStringHandler.ToStringAndClear());
				case 7u:
					return;
				}
				break;
			}
		}
	}

	public StagingState Stage(TacAdb adb, Action<string> log, CancellationToken cancel)
	{
		StagingState stagingState = ReuseStaging(log);
		if (stagingState != null)
		{
			goto IL_0178;
		}
		goto IL_04e8;
		IL_0178:
		int num = -1407514749;
		goto IL_0465;
		IL_0465:
		StagingState stagingState2 = default;
		List<ManifestEntry> item2 = default;
		string text = default;
		(string, string, List<ManifestEntry>)[] array = default;
		int num8 = default;
		string item5 = default;
		string item = default;
		long num5 = default;
		List<ManifestEntry> list = default;
		List<ManifestEntry> list2 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		int item3 = default;
		int item4 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -195042409)) % 28)
			{
			case 27u:
				Directory.CreateDirectory(stagingState2.Folder);
				num = (int)((num2 * 1012864624) ^ 0x5D406915);
				continue;
			case 26u:
				num = ((int)num2 * -484424782) ^ -712829270;
				continue;
			case 25u:
			{
				int num3;
				int num4;
				if (item2.Count == 0)
				{
					num3 = -528784168;
					num4 = -528784168;
				}
				else
				{
					num3 = -1465277710;
					num4 = -1465277710;
				}
				num = num3 ^ (int)(num2 * 1672518938);
				continue;
			}
			case 24u:
				Directory.CreateDirectory(text);
				num = (int)(num2 * 1003410899) ^ -2039529381;
				continue;
			case 23u:
			{
				(string, string, List<ManifestEntry>) tuple = array[num8];
				item5 = tuple.Item1;
				item = tuple.Item2;
				item2 = tuple.Item3;
				num = -1983689702;
				continue;
			}
			case 22u:
				stagingState2.Verified = true;
				num = ((int)num2 * -225885790) ^ -1629054739;
				continue;
			case 21u:
				num8++;
				num = -1506365890;
				continue;
			case 20u:
				num5 = list.Sum((ManifestEntry e) => e.Size) + list2.Sum((ManifestEntry e) => e.Size);
				num = -1859235750;
				continue;
			case 19u:
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(75, 2);
				defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_6<string>(696895307));
				num = -56284284;
				continue;
			case 18u:
				SaveStaging(stagingState2);
				num = (int)((num2 * 1778689004) ^ 0x44F356);
				continue;
			case 16u:
				break;
			case 15u:
				cancel.ThrowIfCancellationRequested();
				num = ((int)num2 * -1765541551) ^ 0x2C032AF8;
				continue;
			case 14u:
				array = new (string, string, List<ManifestEntry>)[2]
				{
					(_003CModule_003E.smethod_4<string>(-2004442493), _003CModule_003E.smethod_5<string>(602822615), list),
					(_003CModule_003E.smethod_5<string>(1728336125), _003CModule_003E.smethod_3<string>(-455260844), list2)
				};
				num = -835666935;
				continue;
			case 13u:
				goto IL_01f0;
			case 12u:
			{
				adb.Run(21600000, _003CModule_003E.smethod_5<string>(450677948), adb.Serial, _003CModule_003E.smethod_6<string>(-910574939), item5, text);
				(int Missing, int SizeMismatch) tuple2 = Verify(item2, item5, Path.Combine(text, _003CModule_003E.smethod_6<string>(-410745807)));
				item3 = tuple2.Missing;
				item4 = tuple2.SizeMismatch;
				num = -694027446;
				continue;
			}
			case 11u:
				defaultInterpolatedStringHandler2.AppendFormatted(item3);
				defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(1337950362));
				defaultInterpolatedStringHandler2.AppendFormatted(item4);
				num = -500881958;
				continue;
			case 9u:
				Directory.CreateDirectory(StagingDir);
				EnsureSpace(StagingDir, SpaceNeeded(num5), _003CModule_003E.smethod_5<string>(1528132143));
				stagingState2 = new StagingState
				{
					Folder = Path.Combine(StagingDir, DateTime.Now.ToString(_003CModule_003E.smethod_5<string>(-2055615150))),
					Created = DateTime.Now,
					Files = list.Count + list2.Count,
					Bytes = num5
				};
				num = -2058731632;
				continue;
			case 7u:
			{
				int num9;
				int num10;
				if (item4 > 0)
				{
					num9 = 706728983;
					num10 = 706728983;
				}
				else
				{
					num9 = 1263702573;
					num10 = 1263702573;
				}
				num = num9 ^ (int)(num2 * 1680867913);
				continue;
			}
			case 6u:
				num8 = 0;
				num = (int)((num2 * 981361127) ^ 0x1E17205F);
				continue;
			case 5u:
			{
				int num6;
				int num7;
				if (item3 <= 0)
				{
					num6 = 1173899080;
					num7 = 1173899080;
				}
				else
				{
					num6 = 922289408;
					num7 = 922289408;
				}
				num = num6 ^ (int)(num2 * 399118960);
				continue;
			}
			case 4u:
				log(_003CModule_003E.smethod_3<string>(111350054) + TacCleaner.Human(item2.Sum((ManifestEntry e) => e.Size)) + _003CModule_003E.smethod_4<string>(-2102140532));
				num = -1424617893;
				continue;
			case 3u:
				SaveStaging(stagingState2);
				num = (int)(num2 * 1797897586) ^ -17459669;
				continue;
			case 2u:
				WriteManifest(Path.Combine(stagingState2.Folder, _003CModule_003E.smethod_4<string>(-741955015)), list);
				WriteManifest(Path.Combine(stagingState2.Folder, _003CModule_003E.smethod_6<string>(-81699896)), list2);
				num = -1579624156;
				continue;
			case 0u:
				text = Path.Combine(stagingState2.Folder, item);
				num = (int)((num2 * 1440000542) ^ 0x20940263);
				continue;
			case 10u:
				goto IL_04e8;
			case 1u:
				defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(1860578172));
				throw new TacException(defaultInterpolatedStringHandler2.ToStringAndClear() + _003CModule_003E.smethod_5<string>(1990484965));
			case 8u:
				return stagingState;
			default:
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 2);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-1550448044));
				defaultInterpolatedStringHandler.AppendFormatted(stagingState2.Files);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(219319614));
				defaultInterpolatedStringHandler.AppendFormatted(TacCleaner.Human(stagingState2.Bytes));
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(668390777));
				log(defaultInterpolatedStringHandler.ToStringAndClear());
				return stagingState2;
			}
			}
			break;
			IL_01f0:
			int num11;
			if (num8 >= array.Length)
			{
				num = -1871799967;
				num11 = -1871799967;
			}
			else
			{
				num = -691125328;
				num11 = -691125328;
			}
		}
		goto IL_0178;
		IL_04e8:
		adb.Sync();
		list = Manifest(adb, _003CModule_003E.smethod_5<string>(-1397405553));
		list2 = Manifest(adb, _003CModule_003E.smethod_4<string>(-1786975879));
		num = -1790503741;
		goto IL_0465;
	}

	public StagingState StageOffline(Action<string> log, CancellationToken cancel)
	{
		StagingState stagingState = ReuseStaging(log);
		if (stagingState != null)
		{
			goto IL_0019;
		}
		goto IL_004d;
		IL_0019:
		int num = -2062980111;
		goto IL_001e;
		IL_001e:
		switch ((uint)(num ^ -1125295351) % 5u)
		{
		case 3u:
			break;
		case 2u:
			goto IL_004d;
		default:
			goto IL_005c;
		case 4u:
			throw new TacException(_003CModule_003E.smethod_6<string>(1862150400));
		case 1u:
			return stagingState;
		}
		goto IL_0019;
		IL_005c:
		string text = Path.Combine(_env.Root, _003CModule_003E.smethod_4<string>(-118987727), _003CModule_003E.smethod_3<string>(1603618947));
		if (!File.Exists(text))
		{
			throw new TacException(_003CModule_003E.smethod_4<string>(1601815867));
		}
		return StageFromDisk(text, log, cancel);
		IL_004d:
		int num2;
		if (_env.IsVmRunning())
		{
			num = -858072788;
			num2 = -858072788;
		}
		else
		{
			num = -297788534;
			num2 = -297788534;
		}
		goto IL_001e;
	}

	internal static StagingState StageFromDisk(string vhd, Action<string> log, CancellationToken cancel)
	{
		DynamicVhd dynamicVhd = new DynamicVhd(vhd);
		StagingState result = default;
		try
		{
			Ext4Filesystem ext4Filesystem = new Ext4Filesystem(dynamicVhd);
			List<(string, Ext4Inode)> list3 = default;
			Ext4Inode ext4Inode2 = default;
			string item6 = default;
			long num9 = default;
			List<(string, string, List<(string, Ext4Inode)>)> list = default;
			StagingState stagingState = default;
			int num23 = default;
			List<List<ManifestEntry>> list2 = default;
			int num19 = default;
			(string, string, string)[] array = default;
			string item4 = default;
			string item5 = default;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
			int item2 = default;
			int item3 = default;
			while (true)
			{
				IL_0418:
				int num = -647123317;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1648581273)) % 22)
					{
					case 19u:
						list3 = new List<(string, Ext4Inode)>();
						num = (int)((num2 * 1336741753) ^ 0x72FABAB3);
						continue;
					case 18u:
					{
						int num17;
						int num18;
						if (ext4Inode2 == null)
						{
							num17 = 1239641014;
							num18 = 1239641014;
						}
						else
						{
							num17 = 173068686;
							num18 = 173068686;
						}
						num = num17 ^ ((int)num2 * -1590785866);
						continue;
					}
					case 17u:
						ext4Inode2 = ext4Filesystem.TryResolve(item6);
						num = (int)(num2 * 589576654) ^ -368152263;
						continue;
					case 16u:
						num9 = list.Sum(((string Remote, string Name, List<(string Rel, Ext4Inode Node)> Files) p) => p.Files.Sum(((string Rel, Ext4Inode Node) f) => f.Node.Size));
						Directory.CreateDirectory(StagingDir);
						num = -1685546865;
						continue;
					case 15u:
						WriteManifest(Path.Combine(stagingState.Folder, list[num23].Item2 + _003CModule_003E.smethod_5<string>(505860063)), list2[num23]);
						num23++;
						num = -728390423;
						continue;
					case 14u:
						CollectFiles(ext4Filesystem, ext4Inode2, "", list3, 0);
						num = ((int)num2 * -1754612425) ^ -860852938;
						continue;
					case 13u:
						num23 = 0;
						num = ((int)num2 * -359559111) ^ 0x686E6A6A;
						continue;
					case 12u:
						SaveStaging(stagingState);
						log(_003CModule_003E.smethod_4<string>(977629335) + TacCleaner.Human(num9) + _003CModule_003E.smethod_6<string>(-373075529));
						num = -1062549721;
						continue;
					case 11u:
					{
						int num20;
						if (num19 >= array.Length)
						{
							num = -564189107;
							num20 = -564189107;
						}
						else
						{
							num = -1452618390;
							num20 = -1452618390;
						}
						continue;
					}
					case 10u:
					{
						int num24;
						if (num23 < list.Count)
						{
							num = -1518138722;
							num24 = -1518138722;
						}
						else
						{
							num = -182761015;
							num24 = -182761015;
						}
						continue;
					}
					case 9u:
						num19 = 0;
						num = (int)((num2 * 942767041) ^ 0x690A47BB);
						continue;
					case 8u:
						list2 = list.Select(((string Remote, string Name, List<(string Rel, Ext4Inode Node)> Files) p) => p.Files.Select(((string Rel, Ext4Inode Node) f) => new ManifestEntry(p.Remote + _003CModule_003E.smethod_5<string>(1041267693) + f.Rel, f.Node.Size)).ToList()).ToList();
						num = -393086468;
						continue;
					case 7u:
						list.Add((item4, item5, list3));
						num19++;
						num = -1333611426;
						continue;
					case 6u:
						array = new (string, string, string)[2]
						{
							(_003CModule_003E.smethod_4<string>(-2004442493), _003CModule_003E.smethod_4<string>(-1416518501), _003CModule_003E.smethod_3<string>(465073984)),
							(_003CModule_003E.smethod_3<string>(308564660), _003CModule_003E.smethod_5<string>(416384157), _003CModule_003E.smethod_2<string>(-1724721479))
						};
						num = -1257835454;
						continue;
					case 5u:
					{
						int num21;
						int num22;
						if (ext4Inode2.IsDirectory)
						{
							num21 = 972457189;
							num22 = 972457189;
						}
						else
						{
							num21 = 1300255748;
							num22 = 1300255748;
						}
						num = num21 ^ (int)(num2 * 300602058);
						continue;
					}
					case 4u:
						list = new List<(string, string, List<(string, Ext4Inode)>)>();
						num = (int)((num2 * 1702650021) ^ 0x4B69EA6F);
						continue;
					case 3u:
					{
						(string, string, string) tuple3 = array[num19];
						item4 = tuple3.Item1;
						item5 = tuple3.Item2;
						item6 = tuple3.Item3;
						num = -295786368;
						continue;
					}
					case 2u:
						Directory.CreateDirectory(stagingState.Folder);
						num = (int)(num2 * 153144000) ^ -866059811;
						continue;
					case 1u:
						stagingState = new StagingState
						{
							Folder = Path.Combine(StagingDir, DateTime.Now.ToString(_003CModule_003E.smethod_6<string>(-1048310019))),
							Created = DateTime.Now,
							Files = list.Sum(((string Remote, string Name, List<(string Rel, Ext4Inode Node)> Files) p) => p.Files.Count),
							Bytes = num9
						};
						num = -1692354157;
						continue;
					case 0u:
						EnsureSpace(StagingDir, SpaceNeeded(num9), _003CModule_003E.smethod_2<string>(1233715089));
						num = -2130298776;
						continue;
					case 21u:
						break;
					default:
					{
						long num3 = 0L;
						Stopwatch stopwatch = Stopwatch.StartNew();
						foreach (var item7 in list)
						{
							string item = item7.Item2;
							using List<(string, Ext4Inode)>.Enumerator enumerator2 = item7.Item3.GetEnumerator();
							while (true)
							{
								IL_062d:
								if (enumerator2.MoveNext())
								{
									string text;
									Ext4Inode ext4Inode;
									while (true)
									{
										(text, ext4Inode) = enumerator2.Current;
										cancel.ThrowIfCancellationRequested();
										int num4 = -531041570;
										while (true)
										{
											switch ((num2 = (uint)(num4 ^ -1648581273)) % 3)
											{
											case 0u:
												num4 = -1023823194;
												continue;
											case 2u:
												break;
											default:
												goto end_IL_0483;
											}
											break;
										}
										continue;
										end_IL_0483:
										break;
									}
									string path = Path.Combine(stagingState.Folder, item, _003CModule_003E.smethod_5<string>(1217683950), text.Replace('/', Path.DirectorySeparatorChar));
									Directory.CreateDirectory(Path.GetDirectoryName(path));
									FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 1048576);
									try
									{
										ext4Filesystem.CopyFile(ext4Inode, fileStream);
									}
									finally
									{
										if (fileStream != null)
										{
											while (true)
											{
												IL_052d:
												int num5 = -1440797568;
												while (true)
												{
													switch ((num2 = (uint)(num5 ^ -1648581273)) % 3)
													{
													case 1u:
														goto IL_04fa;
													default:
														goto end_IL_050f;
													case 0u:
														break;
													case 2u:
														goto end_IL_050f;
													}
													goto IL_052d;
													IL_04fa:
													((IDisposable)fileStream).Dispose();
													num5 = (int)(num2 * 440960660) ^ -215517621;
													continue;
													end_IL_050f:
													break;
												}
												break;
											}
										}
									}
									num3 += ext4Inode.Size;
									goto IL_061f;
								}
								int num6 = -2003085169;
								goto IL_05f5;
								IL_061f:
								num6 = -138722228;
								goto IL_05f5;
								IL_05f5:
								while (true)
								{
									switch ((num2 = (uint)(num6 ^ -1648581273)) % 6)
									{
									case 5u:
										stopwatch.Restart();
										num6 = (int)((num2 * 966024759) ^ 0x3BCB1D9D);
										continue;
									case 4u:
									{
										DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 1);
										defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1390089091));
										defaultInterpolatedStringHandler.AppendFormatted(num3 * 100L / Math.Max(1L, num9));
										defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1860913205));
										log(defaultInterpolatedStringHandler.ToStringAndClear());
										num6 = -2098104868;
										continue;
									}
									case 3u:
									{
										int num7;
										int num8;
										if (stopwatch.ElapsedMilliseconds >= 5000L)
										{
											num7 = -973581920;
											num8 = -973581920;
										}
										else
										{
											num7 = -1020317027;
											num8 = -1020317027;
										}
										num6 = num7 ^ ((int)num2 * -207876345);
										continue;
									}
									case 0u:
										goto IL_061f;
									case 1u:
										goto IL_062d;
									case 2u:
										break;
									}
									break;
								}
								break;
							}
						}
						int num10 = 0;
						while (true)
						{
							IL_08ab:
							int num11;
							int num12;
							if (num10 >= list.Count)
							{
								num11 = -1304960815;
								num12 = -1304960815;
							}
							else
							{
								num11 = -182917511;
								num12 = -182917511;
							}
							while (true)
							{
								switch ((num2 = (uint)(num11 ^ -1648581273)) % 15)
								{
								case 14u:
									defaultInterpolatedStringHandler2.AppendFormatted(item2);
									num11 = ((int)num2 * -2080376134) ^ -1750070650;
									continue;
								case 12u:
									num11 = -182917511;
									continue;
								case 10u:
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(1337950362));
									num11 = -531021803;
									continue;
								case 8u:
								{
									int num15;
									int num16;
									if (item3 > 0)
									{
										num15 = 1067913969;
										num16 = 1067913969;
									}
									else
									{
										num15 = 619134184;
										num16 = 619134184;
									}
									num11 = num15 ^ (int)(num2 * 852431020);
									continue;
								}
								case 7u:
									defaultInterpolatedStringHandler2.AppendFormatted(item3);
									num11 = ((int)num2 * -526840210) ^ 0x74339831;
									continue;
								case 6u:
								{
									SaveStaging(stagingState);
									DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(28, 2);
									defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_2<string>(-1093602522));
									defaultInterpolatedStringHandler3.AppendFormatted(stagingState.Files);
									defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_3<string>(626263587));
									defaultInterpolatedStringHandler3.AppendFormatted(TacCleaner.Human(stagingState.Bytes));
									defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_4<string>(-1703415531));
									log(defaultInterpolatedStringHandler3.ToStringAndClear());
									result = stagingState;
									num11 = -782772321;
									continue;
								}
								case 5u:
								{
									(int Missing, int SizeMismatch) tuple2 = Verify(list2[num10], list[num10].Item1, Path.Combine(stagingState.Folder, list[num10].Item2, _003CModule_003E.smethod_3<string>(2129524563)));
									item2 = tuple2.Missing;
									item3 = tuple2.SizeMismatch;
									num11 = -108083785;
									continue;
								}
								case 4u:
								{
									int num13;
									int num14;
									if (item2 > 0)
									{
										num13 = -1697281923;
										num14 = -1697281923;
									}
									else
									{
										num13 = -804614646;
										num14 = -804614646;
									}
									num11 = num13 ^ (int)(num2 * 1348468859);
									continue;
								}
								case 3u:
									defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(75, 2);
									num11 = -743814241;
									continue;
								case 2u:
									stagingState.Verified = true;
									num11 = (int)(num2 * 1512641694) ^ -855182747;
									continue;
								case 1u:
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(961266401));
									num11 = -2119221046;
									continue;
								case 0u:
									num10++;
									num11 = -1861458119;
									continue;
								default:
									goto end_IL_084d;
								case 11u:
									break;
								case 9u:
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(-1838386186));
									throw new TacException(defaultInterpolatedStringHandler2.ToStringAndClear() + _003CModule_003E.smethod_2<string>(-790232436));
								case 13u:
									goto end_IL_084d;
								}
								goto IL_08ab;
								continue;
								end_IL_084d:
								break;
							}
							break;
						}
						goto end_IL_03ad;
					}
					}
					goto IL_0418;
					continue;
					end_IL_03ad:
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
					IL_0920:
					int num25 = -815143570;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num25 ^ -1648581273)) % 3)
						{
						case 2u:
							goto IL_08ee;
						default:
							goto end_IL_0902;
						case 0u:
							break;
						case 1u:
							goto end_IL_0902;
						}
						goto IL_0920;
						IL_08ee:
						((IDisposable)dynamicVhd).Dispose();
						num25 = (int)((num2 * 1703393886) ^ 0x623351AC);
						continue;
						end_IL_0902:
						break;
					}
					break;
				}
			}
		}
		return result;
	}

	private static void CollectFiles(Ext4Filesystem fs, Ext4Inode dir, string prefix, List<(string, Ext4Inode)> into, int depth)
	{
		if (depth > 64)
		{
			uint num = 1915157984u;
			return;
		}
		using List<(string, uint, byte)>.Enumerator enumerator = fs.ListDirectory(dir).GetEnumerator();
		Ext4Inode ext4Inode = default;
		(string, uint, byte) current = default;
		string item = default;
		bool flag = default;
		string text2 = default;
		while (true)
		{
			int num2;
			int num3;
			if (!enumerator.MoveNext())
			{
				num2 = -760398106;
				num3 = -760398106;
			}
			else
			{
				num2 = -1956256843;
				num3 = -1956256843;
			}
			while (true)
			{
				uint num;
				string text;
				switch ((num = (uint)(num2 ^ -78021013)) % 17)
				{
				case 16u:
					ext4Inode = fs.Inode(current.Item2);
					if (prefix.Length != 0)
					{
						num2 = (int)(num * 2014414724) ^ -846016320;
						continue;
					}
					(text, _, _) = current;
					goto IL_005f;
				case 15u:
					item = current.Item1;
					num2 = ((int)num * -242131549) ^ 0x2456CBEF;
					continue;
				case 13u:
					flag = true;
					num2 = -715439249;
					continue;
				case 12u:
				{
					int num7;
					int num8;
					if (!ext4Inode.IsDirectory)
					{
						num7 = -1823089485;
						num8 = -1823089485;
					}
					else
					{
						num7 = -1012852575;
						num8 = -1012852575;
					}
					num2 = num7 ^ (int)(num * 14090690);
					continue;
				}
				case 11u:
				{
					int num5;
					if (flag)
					{
						num2 = -801826332;
						num5 = -801826332;
					}
					else
					{
						num2 = -925240351;
						num5 = -925240351;
					}
					continue;
				}
				case 10u:
					num2 = ((int)num * -289848482) ^ 0x4C997B66;
					continue;
				case 9u:
					flag = false;
					num2 = -715439249;
					continue;
				case 8u:
					text = prefix + _003CModule_003E.smethod_6<string>(-787102290) + current.Item1;
					goto IL_005f;
				case 7u:
					current = enumerator.Current;
					num2 = -1467947138;
					continue;
				case 5u:
					into.Add((text2, ext4Inode));
					num2 = ((int)num * -847509179) ^ 0x7A382D6C;
					continue;
				case 4u:
					CollectFiles(fs, ext4Inode, text2, into, depth + 1);
					num2 = ((int)num * -1733692668) ^ -1270620308;
					continue;
				case 3u:
				{
					int num9;
					if (item == _003CModule_003E.smethod_4<string>(-1703415531))
					{
						num2 = -1704190521;
						num9 = -1704190521;
					}
					else
					{
						num2 = -1908624225;
						num9 = -1908624225;
					}
					continue;
				}
				case 2u:
					num2 = -1956256843;
					continue;
				case 1u:
				{
					int num6;
					if (item == _003CModule_003E.smethod_5<string>(481952319))
					{
						num2 = -1704190521;
						num6 = -1704190521;
					}
					else
					{
						num2 = -1314357865;
						num6 = -1314357865;
					}
					continue;
				}
				case 0u:
				{
					int num4;
					if ((ext4Inode.Mode & 0xF000) != 32768)
					{
						num2 = -801826332;
						num4 = -801826332;
					}
					else
					{
						num2 = -1895167869;
						num4 = -1895167869;
					}
					continue;
				}
				default:
					return;
				case 6u:
					break;
				case 14u:
					return;
					IL_005f:
					text2 = text;
					num2 = -109323793;
					continue;
				}
				break;
			}
		}
	}

	public ReinstallOutcome Reinstall(string apkPath, bool prefer32, Action<string> log, Action<int, StageStatus, string> step, CancellationToken cancel)
	{
		ApkInfo apkInfo = TacGameInstaller.Inspect(apkPath);
		TacAdb tacAdb = default;
		RecoveryPoint recoveryPoint = default;
		StagingState stagingState2 = default;
		int num3 = default;
		PubgRecoveryReport pubgRecoveryReport = default;
		StagingState stagingState = default;
		TacAdb.Result result = default;
		int? value = default;
		while (true)
		{
			int num = -52536322;
			while (true)
			{
				bool flag;
				StagingState stagingState3;
				uint num2;
				switch ((num2 = (uint)(num ^ -610888733)) % 34)
				{
				case 33u:
					step(1, StageStatus.Skipped, _003CModule_003E.smethod_3<string>(1020692799));
					num = -1308363357;
					continue;
				case 32u:
					step(6, StageStatus.Running, "");
					tacAdb.Sync();
					recoveryPoint = CreatePoint(log);
					num = (int)(num2 * 216180612) ^ -434102749;
					continue;
				case 31u:
					stagingState2.Stage = _003CModule_003E.smethod_3<string>(-2075314499);
					num = -2057058282;
					continue;
				case 30u:
					stagingState2 = PendingStaging();
					num = ((int)num2 * -146277995) ^ 0x4985FAD1;
					continue;
				case 29u:
					SaveStaging(stagingState2);
					num = ((int)num2 * -1004849772) ^ 0x4B75740;
					continue;
				case 28u:
				{
					int num7;
					int num8;
					if (stagingState2 == null)
					{
						num7 = 1341771348;
						num8 = 1341771348;
					}
					else
					{
						num7 = 1367891302;
						num8 = 1367891302;
					}
					num = num7 ^ ((int)num2 * -580319656);
					continue;
				}
				case 27u:
					step(5, StageStatus.Running, "");
					num = (int)(num2 * 841634638) ^ -542869160;
					continue;
				case 26u:
					Thread.Sleep(2000);
					num = -343612556;
					continue;
				case 25u:
					num = (int)((num2 * 690297410) ^ 0x7C4F4801);
					continue;
				case 24u:
					if (!prefer32)
					{
						num = (int)((num2 * 461159119) ^ 0x14637B56);
						continue;
					}
					flag = apkInfo.Has32;
					goto IL_059d;
				case 23u:
					num3++;
					num = (int)((num2 * 501366078) ^ 0x2C6D3763);
					continue;
				case 22u:
					tacAdb.Sync();
					num = (int)(num2 * 348139704) ^ -19057524;
					continue;
				case 21u:
					step(4, StageStatus.Done, _003CModule_003E.smethod_5<string>(100984873));
					num = -488264076;
					continue;
				case 20u:
					tacAdb.Sync();
					num = (int)(num2 * 319061280) ^ -371772370;
					continue;
				case 19u:
				{
					pubgRecoveryReport = InspectLive(tacAdb);
					int num5;
					int num6;
					if (pubgRecoveryReport.State != PubgHealth.StorageSuspect)
					{
						num5 = -170569493;
						num6 = -170569493;
					}
					else
					{
						num5 = -560600446;
						num6 = -560600446;
					}
					num = num5 ^ ((int)num2 * -398696812);
					continue;
				}
				case 18u:
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
					defaultInterpolatedStringHandler.AppendFormatted(stagingState.Files);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1351715886));
					defaultInterpolatedStringHandler.AppendFormatted(TacCleaner.Human(stagingState.Bytes));
					step(1, StageStatus.Done, defaultInterpolatedStringHandler.ToStringAndClear());
					num = -1753155502;
					continue;
				}
				case 17u:
					step(0, StageStatus.Running, "");
					num = ((int)num2 * -1343308486) ^ 0x1E4F336E;
					continue;
				case 16u:
				{
					step(1, StageStatus.Running, "");
					int num13;
					int num14;
					if (InspectLive(tacAdb).SurvivingBytes < 52428800L)
					{
						num13 = 2074738816;
						num14 = 2074738816;
					}
					else
					{
						num13 = 1372451709;
						num14 = 1372451709;
					}
					num = num13 ^ (int)(num2 * 852098818);
					continue;
				}
				case 15u:
					step(2, StageStatus.Done, "");
					step(3, StageStatus.Running, "");
					num = -1661075110;
					continue;
				case 14u:
				{
					int num9;
					if (!tacAdb.IsRunning(_003CModule_003E.smethod_2<string>(-2091374732)))
					{
						num = -1605750257;
						num9 = -1605750257;
					}
					else
					{
						num = -152818725;
						num9 = -152818725;
					}
					continue;
				}
				case 13u:
					result = tacAdb.Shell(_003CModule_003E.smethod_3<string>(-210386264), _003CModule_003E.smethod_6<string>(413101252), _003CModule_003E.smethod_2<string>(-2091374732));
					num = -1034833846;
					continue;
				case 12u:
					cancel.ThrowIfCancellationRequested();
					step(2, StageStatus.Running, prefer32 ? _003CModule_003E.smethod_2<string>(91798106) : _003CModule_003E.smethod_5<string>(-801260833));
					_installer.InstallPackage(apkInfo, prefer32, log);
					num = -297353805;
					continue;
				case 10u:
					step(5, StageStatus.Done, _003CModule_003E.smethod_2<string>(-1610182843));
					num = -1582870803;
					continue;
				case 9u:
				{
					int arg = ((!value.HasValue) ? 4 : 2);
					string arg2;
					if (value.HasValue)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(8, 1);
						defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_4<string>(495359504));
						defaultInterpolatedStringHandler2.AppendFormatted(value);
						arg2 = defaultInterpolatedStringHandler2.ToStringAndClear();
					}
					else
					{
						arg2 = _003CModule_003E.smethod_5<string>(-1544962975);
					}
					step(3, (StageStatus)arg, arg2);
					step(4, StageStatus.Running, "");
					_ctl.LaunchPackage(_003CModule_003E.smethod_4<string>(-1660408354));
					num3 = 0;
					num = -1510733583;
					continue;
				}
				case 8u:
					Thread.Sleep(8000);
					num = -1967671113;
					continue;
				case 7u:
					tacAdb = _ctl.OpenAnchor(log);
					num = ((int)num2 * -245883849) ^ -1719883168;
					continue;
				case 6u:
				{
					int num4;
					if (num3 < 60)
					{
						num = -395017479;
						num4 = -395017479;
					}
					else
					{
						num = -152818725;
						num4 = -152818725;
					}
					continue;
				}
				case 4u:
					step(0, StageStatus.Done, _003CModule_003E.smethod_2<string>(-2106085310));
					num = -197328721;
					continue;
				case 3u:
					value = ParseUid(result.Output);
					num = (int)(num2 * 635137107) ^ -1423578287;
					continue;
				case 2u:
					stagingState = Stage(tacAdb, log, cancel);
					num = ((int)num2 * -1577799902) ^ -1074281585;
					continue;
				case 1u:
					tacAdb.ForceStop(_003CModule_003E.smethod_5<string>(1217683950));
					num = -347836427;
					continue;
				case 0u:
					break;
				default:
					flag = apkInfo.Has64;
					goto IL_059d;
				case 11u:
					{
						step(5, StageStatus.Failed, pubgRecoveryReport.Evidence.LastOrDefault() ?? _003CModule_003E.smethod_5<string>(-519551456));
						return ReinstallOutcome.NeedsStorageRepair;
					}
					IL_059d:
					if (flag)
					{
						try
						{
							KeepApk(apkPath, recoveryPoint.Version, log);
						}
						catch (Exception ex) when ((ex is TacException || ex is IOException) ? true : false)
						{
							log(_003CModule_003E.smethod_6<string>(-76919351) + ex.Message);
						}
					}
					stagingState3 = PendingStaging();
					while (true)
					{
						int num10 = -265712137;
						while (true)
						{
							switch ((num2 = (uint)(num10 ^ -610888733)) % 5)
							{
							case 4u:
							{
								int num11;
								int num12;
								if (stagingState3 == null)
								{
									num11 = -1855225216;
									num12 = -1855225216;
								}
								else
								{
									num11 = -1246932624;
									num12 = -1246932624;
								}
								num10 = num11 ^ ((int)num2 * -472311959);
								continue;
							}
							case 3u:
								stagingState3.Stage = _003CModule_003E.smethod_3<string>(1229756672);
								num10 = -1726682292;
								continue;
							case 1u:
								SaveStaging(stagingState3);
								num10 = ((int)num2 * -1179209116) ^ 0x3F2A72E8;
								continue;
							case 0u:
								break;
							default:
								step(6, StageStatus.Done, _003CModule_003E.smethod_4<string>(1239345647));
								return ReinstallOutcome.Done;
							}
							break;
						}
					}
				}
				break;
			}
		}
	}

	public void RepairStorage(Action<string> log, Action<int, StageStatus, string> step, CancellationToken cancel)
	{
		step(0, StageStatus.Running, "");
		StagingState stagingState = UsableStaging() ?? throw new TacException(_003CModule_003E.smethod_5<string>(139865909));
		List<ManifestEntry> list = ParseManifest(File.ReadAllText(Path.Combine(stagingState.Folder, _003CModule_003E.smethod_4<string>(-741955015))));
		List<ManifestEntry> list2 = ParseManifest(File.ReadAllText(Path.Combine(stagingState.Folder, _003CModule_003E.smethod_5<string>(-916216097))));
		var (num, num2) = Verify(list, _003CModule_003E.smethod_5<string>(-1397405553), Path.Combine(stagingState.Folder, _003CModule_003E.smethod_6<string>(2038129840), _003CModule_003E.smethod_4<string>(-1660408354)));
		var (num3, num4) = Verify(list2, _003CModule_003E.smethod_5<string>(1728336125), Path.Combine(stagingState.Folder, _003CModule_003E.smethod_4<string>(1928039065), _003CModule_003E.smethod_2<string>(-2091374732)));
		(string, string)[] array = default;
		int num15 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		TacAdb tacAdb = default;
		int num7 = default;
		List<ManifestEntry> backData = default;
		List<ManifestEntry> backObb = default;
		TacAdb.Result result2 = default;
		string item2 = default;
		TacAdb.Result result = default;
		string text3 = default;
		string value = default;
		int num10 = default;
		string item = default;
		while (true)
		{
			int num5 = -1590102405;
			while (true)
			{
				uint num6;
				switch ((num6 = (uint)(num5 ^ -685430243)) % 43)
				{
				case 42u:
					SaveStaging(stagingState);
					array = new (string, string)[2]
					{
						(_003CModule_003E.smethod_6<string>(-589526280), _003CModule_003E.smethod_2<string>(-471966791)),
						(_003CModule_003E.smethod_4<string>(-1786975879), _003CModule_003E.smethod_2<string>(-898387261))
					};
					num15 = 0;
					num5 = -190939690;
					continue;
				case 41u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-1834981678));
					num5 = -148098968;
					continue;
				case 38u:
				{
					int num13;
					int num14;
					if (num + num2 + num3 + num4 <= 0)
					{
						num13 = -1843113320;
						num14 = -1843113320;
					}
					else
					{
						num13 = -663137047;
						num14 = -663137047;
					}
					num5 = num13 ^ ((int)num6 * -1118800930);
					continue;
				}
				case 37u:
					tacAdb = _ctl.OpenAnchor(log);
					num5 = ((int)num6 * -1044221040) ^ 0x308EAE0F;
					continue;
				case 36u:
					defaultInterpolatedStringHandler.AppendFormatted(num7);
					num5 = (int)((num6 * 791760564) ^ 0x18984975);
					continue;
				case 35u:
					step(1, StageStatus.Running, "");
					num5 = (int)(num6 * 636480622) ^ -1205829323;
					continue;
				case 34u:
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(9, 2);
					defaultInterpolatedStringHandler2.AppendFormatted(stagingState.Files);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_6<string>(2103246193));
					defaultInterpolatedStringHandler2.AppendFormatted(TacCleaner.Human(stagingState.Bytes));
					step(0, StageStatus.Done, defaultInterpolatedStringHandler2.ToStringAndClear());
					cancel.ThrowIfCancellationRequested();
					num5 = -2006880628;
					continue;
				}
				case 33u:
					num7 = Enumerable.Count(list, (ManifestEntry e) => !backData.Any((ManifestEntry b) => b.Path == e.Path && b.Size == e.Size)) + Enumerable.Count(list2, (ManifestEntry e) => !backObb.Any((ManifestEntry b) => b.Path == e.Path && b.Size == e.Size));
					num5 = ((int)num6 * -1802947415) ^ -325796041;
					continue;
				case 32u:
				{
					bool flag = result2.Output.Contains(_003CModule_003E.smethod_3<string>(773412353), StringComparison.Ordinal);
					step(5, flag ? StageStatus.Done : StageStatus.Failed, flag ? "" : _003CModule_003E.smethod_3<string>(-774591296));
					num5 = -661566686;
					continue;
				}
				case 30u:
				{
					string remoteParent = item2.Substring(0, item2.LastIndexOf('/'));
					tacAdb.Shell(_003CModule_003E.smethod_3<string>(579889389), _003CModule_003E.smethod_4<string>(-1800480671), item2);
					tacAdb.Shell(_003CModule_003E.smethod_6<string>(1003354892) + item2 + _003CModule_003E.smethod_4<string>(-1695436132));
					result = tacAdb.StreamFolder(text3, remoteParent, 21600000);
					int num18;
					if (result.Exit == 0)
					{
						num5 = -1589054833;
						num18 = -1589054833;
					}
					else
					{
						num5 = -619285250;
						num18 = -619285250;
					}
					continue;
				}
				case 29u:
					tacAdb.Sync();
					step(2, StageStatus.Done, "");
					num5 = ((int)num6 * -1791957175) ^ 0x3A3C56C0;
					continue;
				case 28u:
					tacAdb.Sync();
					num5 = -910547220;
					continue;
				case 27u:
					tacAdb.Sync();
					num5 = (int)((num6 * 1704938668) ^ 0xC8A957);
					continue;
				case 26u:
				{
					int num8;
					int num9;
					if (num7 > 0)
					{
						num8 = 666550841;
						num9 = 666550841;
					}
					else
					{
						num8 = 2126120458;
						num9 = 2126120458;
					}
					num5 = num8 ^ (int)(num6 * 1265265663);
					continue;
				}
				case 25u:
					step(3, StageStatus.Running, _003CModule_003E.smethod_6<string>(445496107));
					num5 = -595308931;
					continue;
				case 24u:
				{
					int num21;
					if (num15 >= array.Length)
					{
						num5 = -457394244;
						num21 = -457394244;
					}
					else
					{
						num5 = -1361626069;
						num21 = -1361626069;
					}
					continue;
				}
				case 23u:
					tacAdb.Shell(OpenUpCommand(item2));
					num5 = -63862820;
					continue;
				case 22u:
					stagingState.Stage = _003CModule_003E.smethod_2<string>(704367146);
					num5 = -2112779273;
					continue;
				case 21u:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(84, 1);
					num5 = ((int)num6 * -1082465044) ^ -308044105;
					continue;
				case 19u:
				{
					result2 = tacAdb.Shell(_003CModule_003E.smethod_2<string>(-245618972), _003CModule_003E.smethod_4<string>(-1996470853), _003CModule_003E.smethod_2<string>(-2091374732));
					int num20;
					if (!result2.Output.Contains(_003CModule_003E.smethod_5<string>(441259631), StringComparison.Ordinal))
					{
						num5 = -1668946751;
						num20 = -1668946751;
					}
					else
					{
						num5 = -687097314;
						num20 = -687097314;
					}
					continue;
				}
				case 16u:
				{
					TacAdb tacAdb2 = tacAdb;
					string[] array2 = new string[1];
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(68, 2);
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_4<string>(-349380547));
					defaultInterpolatedStringHandler3.AppendFormatted(value);
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_5<string>(2056173146));
					defaultInterpolatedStringHandler3.AppendFormatted(value);
					defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_6<string>(1098639149));
					array2[0] = defaultInterpolatedStringHandler3.ToStringAndClear();
					result2 = tacAdb2.Shell(array2);
					num5 = -568464594;
					continue;
				}
				case 15u:
					step(2, StageStatus.Running, "");
					num5 = ((int)num6 * -290776850) ^ 0x42E1CE58;
					continue;
				case 14u:
				{
					int num19;
					if (tacAdb.IsRunning(_003CModule_003E.smethod_2<string>(-2091374732)))
					{
						num5 = -496456629;
						num19 = -496456629;
					}
					else
					{
						num5 = -1789845943;
						num19 = -1789845943;
					}
					continue;
				}
				case 13u:
					num15++;
					num5 = -190939690;
					continue;
				case 12u:
					_ctl.LaunchPackage(_003CModule_003E.smethod_4<string>(-1660408354));
					num10 = 0;
					num5 = -816174621;
					continue;
				case 11u:
					step(1, StageStatus.Done, "");
					num5 = ((int)num6 * -1931410120) ^ 0x6D4EA8C6;
					continue;
				case 10u:
				{
					(string, string) tuple3 = array[num15];
					item2 = tuple3.Item1;
					item = tuple3.Item2;
					num5 = -1283698262;
					continue;
				}
				case 9u:
				{
					text3 = Path.Combine(stagingState.Folder, item, _003CModule_003E.smethod_2<string>(-2091374732));
					int num17;
					if (!Directory.Exists(text3))
					{
						num5 = -63862820;
						num17 = -63862820;
					}
					else
					{
						num5 = -54530869;
						num17 = -54530869;
					}
					continue;
				}
				case 8u:
					step(3, StageStatus.Done, "");
					step(4, StageStatus.Running, "");
					num5 = ((int)num6 * -1078482211) ^ -1252301594;
					continue;
				case 7u:
					step(4, StageStatus.Done, _003CModule_003E.smethod_3<string>(1340023251));
					step(5, StageStatus.Running, "");
					value = _003CModule_003E.smethod_6<string>(591307643);
					num5 = -116877972;
					continue;
				case 6u:
					backData = Manifest(tacAdb, _003CModule_003E.smethod_4<string>(-2004442493));
					backObb = Manifest(tacAdb, _003CModule_003E.smethod_2<string>(1137171427));
					num5 = -26549898;
					continue;
				case 5u:
				{
					int num16;
					if (num10 >= 60)
					{
						num5 = -496456629;
						num16 = -496456629;
					}
					else
					{
						num5 = -1822170306;
						num16 = -1822170306;
					}
					continue;
				}
				case 4u:
				{
					int num11;
					int num12;
					if (Directory.EnumerateFileSystemEntries(text3).Any())
					{
						num11 = 60962728;
						num12 = 60962728;
					}
					else
					{
						num11 = 1946259364;
						num12 = 1946259364;
					}
					num5 = num11 ^ (int)(num6 * 1251907508);
					continue;
				}
				case 3u:
					Thread.Sleep(8000);
					num5 = -1862149555;
					continue;
				case 2u:
					Thread.Sleep(2000);
					num10++;
					num5 = -816174621;
					continue;
				case 1u:
					tacAdb.ForceStop(_003CModule_003E.smethod_3<string>(2129524563));
					num5 = -1186621900;
					continue;
				case 0u:
					tacAdb.Sync();
					num5 = ((int)num6 * -436224986) ^ 0x5B6CCBA;
					continue;
				case 31u:
					break;
				case 17u:
					throw new TacException(defaultInterpolatedStringHandler.ToStringAndClear());
				case 18u:
				{
					string text = _003CModule_003E.smethod_3<string>(1895642066);
					string text2;
					if (result.Output.Length <= 400)
					{
						text2 = result.Output;
					}
					else
					{
						string output = result.Output;
						text2 = output.Substring(output.Length - 400);
					}
					log(text + text2);
					throw new TacException(_003CModule_003E.smethod_2<string>(948339977));
				}
				case 20u:
					throw new TacException(_003CModule_003E.smethod_2<string>(1526445490));
				case 40u:
					throw new TacException(_003CModule_003E.smethod_5<string>(892502503));
				default:
					stagingState.Stage = _003CModule_003E.smethod_5<string>(100984873);
					SaveStaging(stagingState);
					CreatePoint(log);
					return;
				}
				break;
			}
		}
	}

	public static void RemoveStaging(Action<string> log)
	{
		StagingState stagingState = PendingStaging() ?? throw new TacException(_003CModule_003E.smethod_3<string>(-2059642137));
		string fullPath = default;
		while (true)
		{
			int num = -118853344;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -133728073)) % 7)
				{
				case 6u:
				{
					int num4;
					int num5;
					if (!fullPath.StartsWith(Path.GetFullPath(StagingDir) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
					{
						num4 = 244261645;
						num5 = 244261645;
					}
					else
					{
						num4 = 378725263;
						num5 = 378725263;
					}
					num = num4 ^ (int)(num2 * 1834654705);
					continue;
				}
				case 3u:
					fullPath = Path.GetFullPath(stagingState.Folder);
					num = (int)((num2 * 1139265798) ^ 0x61FCE655);
					continue;
				case 2u:
				{
					int num3;
					if (Directory.Exists(fullPath))
					{
						num = -1563267049;
						num3 = -1563267049;
					}
					else
					{
						num = -1827059248;
						num3 = -1827059248;
					}
					continue;
				}
				case 1u:
					Directory.Delete(fullPath, recursive: true);
					num = ((int)num2 * -1516007557) ^ -787100368;
					continue;
				case 0u:
					break;
				case 5u:
					throw new TacException(_003CModule_003E.smethod_3<string>(54972410));
				default:
					File.Delete(Path.Combine(StagingDir, _003CModule_003E.smethod_5<string>(-909333335)));
					log(_003CModule_003E.smethod_4<string>(-1205179143) + TacCleaner.Human(stagingState.Bytes) + _003CModule_003E.smethod_2<string>(44012014));
					return;
				}
				break;
			}
		}
	}

	public static string FileSha(string path)
	{
		FileStream fileStream = File.OpenRead(path);
		try
		{
			return Convert.ToHexString(SHA256.HashData(fileStream));
		}
		finally
		{
			if (fileStream != null)
			{
				while (true)
				{
					IL_004a:
					int num = -2033558311;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -884912939)) % 3)
						{
						case 1u:
							goto IL_001a;
						default:
							goto end_IL_002d;
						case 2u:
							break;
						case 0u:
							goto end_IL_002d;
						}
						goto IL_004a;
						IL_001a:
						((IDisposable)fileStream).Dispose();
						num = ((int)num2 * -409518234) ^ -683327645;
						continue;
						end_IL_002d:
						break;
					}
					break;
				}
			}
		}
	}

	private static string Safe(string s)
	{
		if (s.Length != 0)
		{
			return Regex.Replace(s, _003CModule_003E.smethod_4<string>(1682297069), _003CModule_003E.smethod_2<string>(-966296264));
		}
		return _003CModule_003E.smethod_5<string>(-293264232);
	}

	static TacPubgRecovery()
	{
		while (true)
		{
			int num = 236765142;
			while (true)
			{
				switch ((uint)(num ^ 0x7018576) % 3u)
				{
				case 1u:
					goto IL_0016;
				case 2u:
					break;
				default:
					StorageRepairSteps = new string[6]
					{
						_003CModule_003E.smethod_6<string>(-1624053789),
						_003CModule_003E.smethod_2<string>(-1942187588),
						_003CModule_003E.smethod_5<string>(-1665713252),
						_003CModule_003E.smethod_2<string>(-205743112),
						_003CModule_003E.smethod_6<string>(1063443261),
						_003CModule_003E.smethod_6<string>(-538999001)
					};
					return;
				}
				break;
				IL_0016:
				ReinstallSteps = new string[7]
				{
					_003CModule_003E.smethod_4<string>(1079625764),
					_003CModule_003E.smethod_6<string>(546055787),
					_003CModule_003E.smethod_6<string>(-369532179),
					_003CModule_003E.smethod_4<string>(1718544091),
					_003CModule_003E.smethod_6<string>(1626082591),
					_003CModule_003E.smethod_5<string>(-733520962),
					_003CModule_003E.smethod_3<string>(601230667)
				};
				num = 49419204;
			}
		}
	}
}
