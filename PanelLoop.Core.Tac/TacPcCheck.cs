using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Win32;
using PanelLoop.Core.Cloud;

namespace PanelLoop.Core.Tac;

public static class TacPcCheck
{
	private sealed class UndoRecord
	{
		public List<RegBackup> Registry { get; set; } = new List<RegBackup>();

		public List<StepBack> Features { get; set; } = new List<StepBack>();

		public StepBack? Boot { get; set; }

		public StepBack? BitLockerPause { get; set; }

		public string BitLockerScope { get; set; } = "";

		public string BitLockerQuery { get; set; } = "";
	}

	private sealed class RegBackup
	{
		public string Hive { get; set; } = _003CModule_003E.smethod_5<string>(-354485187);

		public string Path { get; set; } = "";

		public string Name { get; set; } = "";

		public int? Old { get; set; }
	}

	private sealed class StepBack
	{
		public string Key { get; set; } = "";

		public string Exe { get; set; } = "";

		public string Args { get; set; } = "";

		public string Say { get; set; } = "";
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass52_2
	{
		public PcNamed n;

		internal bool _003CFixItem_003Eb__2(StepBack f)
		{
			return f.Key == n.Key;
		}
	}

	internal static string? DirOverride;

	internal static Func<PcCheckSpec, Dictionary<string, int>> ReadFeatures = (PcCheckSpec s) =>
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		while (true)
		{
			int num3 = -2119407619;
			while (true)
			{
				uint num4;
				switch ((num4 = (uint)(num3 ^ -1799047477)) % 3)
				{
				case 1u:
					if (s.Names.Count > 0)
					{
						goto IL_001e;
					}
					goto IL_0270;
				case 0u:
					break;
				default:
					{
						if (s.Query.Length > 0)
						{
							try
							{
								string newValue = string.Join(_003CModule_003E.smethod_2<string>(2030998113), s.Names.Select((PcNamed n) => _003CModule_003E.smethod_2<string>(-314314472) + n.Key.Replace(_003CModule_003E.smethod_4<string>(2101302535), "") + _003CModule_003E.smethod_6<string>(-1704748972)));
								ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(s.Query.Replace(_003CModule_003E.smethod_3<string>(-1906955908), newValue));
								try
								{
									ManagementObjectCollection.ManagementObjectEnumerator enumerator = managementObjectSearcher.Get().GetEnumerator();
									try
									{
										while (enumerator.MoveNext())
										{
											ManagementObject managementObject;
											while (true)
											{
												managementObject = (ManagementObject)enumerator.Current;
												int num5 = -758211275;
												while (true)
												{
													switch ((num4 = (uint)(num5 ^ -1799047477)) % 3)
													{
													case 0u:
														num5 = -1073987481;
														continue;
													case 1u:
														break;
													default:
														goto end_IL_00ed;
													}
													break;
												}
												continue;
												end_IL_00ed:
												break;
											}
											ManagementObject managementObject2 = managementObject;
											try
											{
												string text = managementObject[_003CModule_003E.smethod_4<string>(1327212144)] as string;
												while (true)
												{
													IL_0194:
													int num6 = -2065715050;
													while (true)
													{
														switch ((num4 = (uint)(num6 ^ -1799047477)) % 4)
														{
														case 2u:
															dictionary[text] = Convert.ToInt32(managementObject[_003CModule_003E.smethod_5<string>(-910661122)] ?? ((object)0));
															num6 = -1807737109;
															continue;
														case 1u:
														{
															int num7;
															int num8;
															if (text == null)
															{
																num7 = -1343075972;
																num8 = -1343075972;
															}
															else
															{
																num7 = -1500572082;
																num8 = -1500572082;
															}
															num6 = num7 ^ (int)(num4 * 1330187907);
															continue;
														}
														default:
															goto end_IL_0172;
														case 3u:
															break;
														case 0u:
															goto end_IL_0172;
														}
														goto IL_0194;
														continue;
														end_IL_0172:
														break;
													}
													break;
												}
											}
											finally
											{
												if (managementObject2 != null)
												{
													while (true)
													{
														IL_01d6:
														int num9 = -1339713372;
														while (true)
														{
															switch ((num4 = (uint)(num9 ^ -1799047477)) % 3)
															{
															case 1u:
																goto IL_01a3;
															default:
																goto end_IL_01b8;
															case 0u:
																break;
															case 2u:
																goto end_IL_01b8;
															}
															goto IL_01d6;
															IL_01a3:
															((IDisposable)managementObject2).Dispose();
															num9 = (int)((num4 * 935939763) ^ 0x1C6AD477);
															continue;
															end_IL_01b8:
															break;
														}
														break;
													}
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
												IL_0222:
												int num10 = -959326837;
												while (true)
												{
													switch ((num4 = (uint)(num10 ^ -1799047477)) % 3)
													{
													case 2u:
														goto IL_01f0;
													default:
														goto end_IL_0204;
													case 0u:
														break;
													case 1u:
														goto end_IL_0204;
													}
													goto IL_0222;
													IL_01f0:
													((IDisposable)enumerator).Dispose();
													num10 = (int)((num4 * 377140517) ^ 0x31C75B12);
													continue;
													end_IL_0204:
													break;
												}
												break;
											}
										}
									}
								}
								finally
								{
									if (managementObjectSearcher != null)
									{
										while (true)
										{
											IL_0263:
											int num11 = -650488387;
											while (true)
											{
												switch ((num4 = (uint)(num11 ^ -1799047477)) % 3)
												{
												case 1u:
													goto IL_0231;
												default:
													goto end_IL_0245;
												case 0u:
													break;
												case 2u:
													goto end_IL_0245;
												}
												goto IL_0263;
												IL_0231:
												((IDisposable)managementObjectSearcher).Dispose();
												num11 = ((int)num4 * -1532200385) ^ -574439589;
												continue;
												end_IL_0245:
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
						goto IL_0270;
					}
					IL_0270:
					return dictionary;
				}
				break;
				IL_001e:
				num3 = ((int)num4 * -213617049) ^ 0x71B81A5F;
			}
		}
	};

	internal static Func<bool> HypervisorRunning = () => TacHostCheck.Read(fresh: true).HypervisorOn;

	internal static Func<string, string, bool> BitLockerCheck;

	internal static Func<string, string, TimeSpan, int> RunTool;

	internal static Func<string, string, string> ReadToolOutput;

	private static string Dir => DirOverride ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_2<string>(1051637412));

	private static string UndoFile => Path.Combine(Dir, _003CModule_003E.smethod_6<string>(1234147278));

	private static string PendingFile => Path.Combine(Dir, _003CModule_003E.smethod_4<string>(1477116003));

	private static string ChoiceFile => Path.Combine(Dir, _003CModule_003E.smethod_2<string>(-1429123217));

	public static TacEngineChoice EngineChoice
	{
		get
		{
			TacEngineChoice result = default;
			try
			{
				if (File.Exists(ChoiceFile))
				{
					goto IL_000c;
				}
				goto IL_0060;
				IL_000c:
				int num = -849048627;
				goto IL_0038;
				IL_0038:
				while (true)
				{
					switch ((uint)(num ^ -1228022544) % 4u)
					{
					case 2u:
						break;
					case 1u:
						goto IL_0013;
					default:
						goto end_IL_0000;
					case 3u:
						goto IL_0060;
					case 0u:
						goto end_IL_0000;
					}
					break;
					IL_0013:
					if (!(File.ReadAllText(ChoiceFile).Trim() == _003CModule_003E.smethod_2<string>(-1147217482)))
					{
						num = -1876871845;
						continue;
					}
					goto IL_0057;
				}
				goto IL_000c;
				IL_0058:
				int num2;
				result = (TacEngineChoice)num2;
				num = -549835672;
				goto IL_0038;
				IL_0057:
				num2 = 1;
				goto IL_0058;
				IL_0060:
				num2 = 0;
				goto IL_0058;
				end_IL_0000:;
			}
			catch
			{
				result = TacEngineChoice.Fast;
			}
			return result;
		}
		private set
		{
			Directory.CreateDirectory(Dir);
			File.WriteAllText(ChoiceFile, (value == TacEngineChoice.Stable) ? _003CModule_003E.smethod_4<string>(1077781380) : _003CModule_003E.smethod_2<string>(-1749701780));
		}
	}

	private static DateTime BootTime => DateTime.Now - TimeSpan.FromMilliseconds(Environment.TickCount64);

	public static bool CanUndo
	{
		get
		{
			UndoRecord undoRecord = LoadUndo();
			while (true)
			{
				int num = -1033162258;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -130503843)) % 5)
					{
					case 4u:
					{
						int num5;
						int num6;
						if (undoRecord.Registry.Count > 0)
						{
							num5 = -1732457790;
							num6 = -1732457790;
						}
						else
						{
							num5 = -1885613616;
							num6 = -1885613616;
						}
						num = num5 ^ (int)(num2 * 1068592457);
						continue;
					}
					case 3u:
					{
						int num3;
						int num4;
						if (undoRecord.Features.Count > 0)
						{
							num3 = 1940085777;
							num4 = 1940085777;
						}
						else
						{
							num3 = 862656140;
							num4 = 862656140;
						}
						num = num3 ^ ((int)num2 * -1155845084);
						continue;
					}
					case 0u:
						break;
					default:
						return true;
					case 2u:
						return undoRecord.Boot != null;
					}
					break;
				}
			}
		}
	}

	public static PcReport Check(TacEnvironment? env)
	{
		return Check(env, CloudRecipes.PcCheck());
	}

	public static PcReport Check(TacEnvironment? env, PcRecipe recipe)
	{
		return Check(env, recipe, EngineChoice);
	}

	public static PcReport Check(TacEnvironment? env, PcRecipe recipe, TacEngineChoice choice)
	{
		HostCheck hostCheck = TacHostCheck.Read(fresh: true);
		PcCheckSpec pcCheckSpec = default;
		Dictionary<string, bool> facts = default;
		string text = default;
		bool flag2 = default;
		bool flag = default;
		string kind = default;
		int length = default;
		char c = default;
		HashSet<string> hashSet = default;
		while (true)
		{
			int num = 1754774692;
			while (true)
			{
				HashSet<string> hashSet2;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x190E6AB2)) % 8)
				{
				case 7u:
				{
					int num40;
					int num41;
					if (pcCheckSpec == null)
					{
						num40 = -1826143140;
						num41 = -1826143140;
					}
					else
					{
						num40 = -499534430;
						num41 = -499534430;
					}
					num = num40 ^ ((int)num2 * -191131282);
					continue;
				}
				case 6u:
					facts = new Dictionary<string, bool>
					{
						[_003CModule_003E.smethod_4<string>(69624919)] = hostCheck.HypervisorOn,
						[_003CModule_003E.smethod_4<string>(-1831194541)] = hostCheck.VbsOn,
						[_003CModule_003E.smethod_4<string>(-1109325488)] = hostCheck.MemoryIntegrityOn
					};
					num = 599818523;
					continue;
				case 4u:
					hashSet2 = new HashSet<string>();
					goto IL_0089;
				case 2u:
					if (choice != TacEngineChoice.Stable)
					{
						num = ((int)num2 * -1410505307) ^ -1629057532;
						continue;
					}
					hashSet2 = pcCheckSpec.Requires.ToHashSet();
					goto IL_0089;
				case 1u:
					text = CustomWindowsName(recipe);
					num = ((int)num2 * -658099923) ^ -712120777;
					continue;
				case 0u:
					flag2 = RestartPending();
					pcCheckSpec = recipe.Items.FirstOrDefault((PcCheckSpec i) => i.Kind == _003CModule_003E.smethod_2<string>(579928749));
					num = 415498189;
					continue;
				case 3u:
					break;
				default:
					{
						List<PcItem> list = new List<PcItem>();
						using (List<PcCheckSpec>.Enumerator enumerator = recipe.Items.GetEnumerator())
						{
							while (true)
							{
								IL_0150:
								if (enumerator.MoveNext())
								{
									PcCheckSpec current;
									while (true)
									{
										current = enumerator.Current;
										int num3 = 1881111014;
										while (true)
										{
											switch ((num2 = (uint)(num3 ^ 0x190E6AB2)) % 32)
											{
											case 31u:
												break;
											case 30u:
												goto IL_0190;
											case 29u:
												goto IL_01bf;
											case 28u:
												num3 = 43804569;
												continue;
											case 27u:
												goto IL_01f5;
											case 26u:
												goto IL_0224;
											case 25u:
												num3 = ((int)num2 * -1607168645) ^ 0x5502BC0B;
												continue;
											case 24u:
												flag = true;
												num3 = 1808307651;
												continue;
											case 23u:
											{
												int num8;
												int num9;
												if (kind == null)
												{
													num8 = 270822410;
													num9 = 270822410;
												}
												else
												{
													num8 = 1201746885;
													num9 = 1201746885;
												}
												num3 = num8 ^ (int)(num2 * 1299384398);
												continue;
											}
											case 22u:
												goto IL_027a;
											case 21u:
												length = kind.Length;
												switch (length)
												{
												case 3:
													break;
												case 5:
												case 9:
													goto IL_0224;
												case 6:
													goto IL_027a;
												default:
													goto IL_02db;
												case 4:
													goto IL_02ee;
												case 7:
													goto IL_031d;
												case 8:
													goto IL_034c;
												case 10:
													goto IL_0360;
												}
												goto IL_01bf;
											case 4u:
												goto IL_02ee;
											case 1u:
												goto IL_031d;
											case 19u:
												goto IL_034c;
											case 7u:
												goto IL_0360;
											case 20u:
												kind = current.Kind;
												num3 = ((int)num2 * -1838584415) ^ 0xEE989F1;
												continue;
											case 18u:
												num3 = ((int)num2 * -1176307392) ^ -983888760;
												continue;
											case 17u:
												goto IL_03be;
											case 16u:
											{
												int num10;
												int num11;
												if (c == 'r')
												{
													num10 = -1025537268;
													num11 = -1025537268;
												}
												else
												{
													num10 = -406172899;
													num11 = -406172899;
												}
												num3 = num10 ^ ((int)num2 * -1794626362);
												continue;
											}
											case 15u:
												num3 = ((int)num2 * -848713395) ^ -200493237;
												continue;
											case 14u:
												num3 = (int)(num2 * 1351849005) ^ -245119106;
												continue;
											case 13u:
												num3 = (int)((num2 * 279640600) ^ 0x2CC1AF30);
												continue;
											case 12u:
												num3 = ((int)num2 * -1241971150) ^ 0x27A61CD0;
												continue;
											case 10u:
												num3 = ((int)num2 * -1946831646) ^ 0x3879C15C;
												continue;
											case 8u:
												num3 = (int)(num2 * 187075646) ^ -1277653512;
												continue;
											case 6u:
											{
												int num6;
												int num7;
												if (c != 'f')
												{
													num6 = 538998460;
													num7 = 538998460;
												}
												else
												{
													num6 = 645139731;
													num7 = 645139731;
												}
												num3 = num6 ^ (int)(num2 * 846545413);
												continue;
											}
											case 5u:
												num3 = (int)(num2 * 542255363) ^ -1318190617;
												continue;
											case 3u:
											{
												int num4;
												int num5;
												if (c == 'g')
												{
													num4 = -918075387;
													num5 = -918075387;
												}
												else
												{
													num4 = -1135982827;
													num5 = -1135982827;
												}
												num3 = num4 ^ (int)(num2 * 250918599);
												continue;
											}
											case 2u:
												goto IL_04cc;
											case 0u:
												num3 = ((int)num2 * -1969799378) ^ -172235832;
												continue;
											case 11u:
												goto end_IL_0506;
											default:
												goto end_IL_0599;
												IL_034c:
												c = kind[0];
												num3 = 357825332;
												continue;
												IL_0224:
												flag = false;
												num3 = 1808307651;
												continue;
												IL_02db:
												num3 = (int)((num2 * 1936516427) ^ 0xF932B9);
												continue;
											}
											int num12;
											if (!(kind == _003CModule_003E.smethod_5<string>(-195577777)))
											{
												num3 = 1165919511;
												num12 = 1165919511;
											}
											else
											{
												num3 = 660093258;
												num12 = 660093258;
											}
											continue;
											IL_04cc:
											int num13;
											if (kind == _003CModule_003E.smethod_2<string>(-2037991326))
											{
												num3 = 660093258;
												num13 = 660093258;
											}
											else
											{
												num3 = 730301432;
												num13 = 730301432;
											}
											continue;
											IL_0190:
											int num14;
											if (!(kind == _003CModule_003E.smethod_2<string>(1830555500)))
											{
												num3 = 1405362106;
												num14 = 1405362106;
											}
											else
											{
												num3 = 660093258;
												num14 = 660093258;
											}
											continue;
											IL_01bf:
											c = kind[0];
											int num15;
											if (c != 'c')
											{
												num3 = 966842961;
												num15 = 966842961;
											}
											else
											{
												num3 = 547062569;
												num15 = 547062569;
											}
											continue;
											IL_03be:
											if (!flag)
											{
												goto IL_0150;
											}
											num3 = 1147496763;
											continue;
											IL_027a:
											int num16;
											if (!(kind == _003CModule_003E.smethod_6<string>(-1478489692)))
											{
												num3 = 1071659528;
												num16 = 1071659528;
											}
											else
											{
												num3 = 660093258;
												num16 = 660093258;
											}
											continue;
											IL_0360:
											int num17;
											if (kind == _003CModule_003E.smethod_3<string>(-1642371575))
											{
												num3 = 660093258;
												num17 = 660093258;
											}
											else
											{
												num3 = 226196626;
												num17 = 226196626;
											}
											continue;
											IL_02ee:
											int num18;
											if (kind == _003CModule_003E.smethod_4<string>(-2023488196))
											{
												num3 = 660093258;
												num18 = 660093258;
											}
											else
											{
												num3 = 813409407;
												num18 = 813409407;
											}
											continue;
											IL_01f5:
											int num19;
											if (!(kind == _003CModule_003E.smethod_4<string>(334412618)))
											{
												num3 = 2035672491;
												num19 = 2035672491;
											}
											else
											{
												num3 = 660093258;
												num19 = 660093258;
											}
											continue;
											IL_031d:
											int num20;
											if (!(kind == _003CModule_003E.smethod_5<string>(-1214106534)))
											{
												num3 = 479602108;
												num20 = 479602108;
											}
											else
											{
												num3 = 660093258;
												num20 = 660093258;
											}
											continue;
											end_IL_0506:
											break;
										}
										continue;
										end_IL_0599:
										break;
									}
									PcItem pcItem = new PcItem
									{
										Id = current.Id,
										Title = current.Title,
										Detail = current.Detail,
										Critical = current.Critical,
										Confirm = T(current, _003CModule_003E.smethod_5<string>(-281914244))
									};
									try
									{
										if (hashSet.Contains(current.Id))
										{
											goto IL_06f6;
										}
										goto IL_0b9b;
										IL_06f6:
										int num21 = 1506466942;
										goto IL_0ad8;
										IL_0ad8:
										while (true)
										{
											switch ((num2 = (uint)(num21 ^ 0x190E6AB2)) % 44)
											{
											case 43u:
												c = kind[0];
												num21 = 1319028619;
												continue;
											case 42u:
												num21 = ((int)num2 * -1999555921) ^ 0x2DC39C19;
												continue;
											case 41u:
											{
												int num28;
												int num29;
												if (c != 'c')
												{
													num28 = -329460139;
													num29 = -329460139;
												}
												else
												{
													num28 = -64432102;
													num29 = -64432102;
												}
												num21 = num28 ^ ((int)num2 * -973404608);
												continue;
											}
											case 40u:
												Set(pcItem, PcState.Info, T(pcCheckSpec, _003CModule_003E.smethod_2<string>(-699332661)));
												num21 = 1915388605;
												continue;
											case 39u:
												num21 = (int)(num2 * 160640282) ^ -835446587;
												continue;
											case 38u:
												Gpu(current, pcItem, env);
												num21 = 829446125;
												continue;
											case 36u:
												break;
											case 35u:
												num21 = (int)((num2 * 1755927836) ^ 0x38C945B7);
												continue;
											case 34u:
												goto end_IL_0ad8;
											case 33u:
												Cpu(current, pcItem, hostCheck.HypervisorOn, text != null);
												num21 = 908414170;
												continue;
											case 32u:
												goto IL_071d;
											case 31u:
												switch (length)
												{
												case 3:
													break;
												case 10:
													goto end_IL_0ae4;
												case 6:
													goto IL_071d;
												default:
													goto IL_0775;
												case 4:
													goto IL_0788;
												case 7:
													goto IL_07b7;
												case 8:
													goto IL_07e6;
												case 5:
												case 9:
													goto end_IL_05fe;
												}
												goto case 43u;
											case 0u:
												goto IL_0788;
											case 11u:
												goto IL_07b7;
											case 9u:
												goto IL_07e6;
											case 30u:
											{
												int num26;
												int num27;
												if (kind != null)
												{
													num26 = 339272861;
													num27 = 339272861;
												}
												else
												{
													num26 = 265639453;
													num27 = 265639453;
												}
												num21 = num26 ^ (int)(num2 * 1355123345);
												continue;
											}
											case 29u:
												num21 = ((int)num2 * -737903741) ^ 0x62D31C88;
												continue;
											case 28u:
												goto IL_084e;
											case 27u:
											{
												int num24;
												int num25;
												if (c != 'g')
												{
													num24 = -1685581338;
													num25 = -1685581338;
												}
												else
												{
													num24 = -2066892479;
													num25 = -2066892479;
												}
												num21 = num24 ^ (int)(num2 * 109070859);
												continue;
											}
											case 26u:
												num21 = (int)((num2 * 1914569416) ^ 0x3A6BC6D3);
												continue;
											case 25u:
												num21 = ((int)num2 * -130766002) ^ 0x481BD25D;
												continue;
											case 24u:
												num21 = ((int)num2 * -1507594572) ^ -1273796765;
												continue;
											case 23u:
												num21 = (int)(num2 * 1590058798) ^ -462140759;
												continue;
											case 22u:
												Hypervisor(current, pcItem, hostCheck.HypervisorOn, flag2, text != null, list);
												num21 = 991906827;
												continue;
											case 21u:
												num21 = ((int)num2 * -1401771781) ^ -1482042768;
												continue;
											case 20u:
												num21 = ((int)num2 * -1649662878) ^ 0x6DA3DD1B;
												continue;
											case 19u:
												num21 = (int)(num2 * 2108185291) ^ -1599225978;
												continue;
											case 18u:
												goto IL_094d;
											case 17u:
												num21 = (int)(num2 * 91872927) ^ -558855036;
												continue;
											case 16u:
												num21 = (int)((num2 * 1820116786) ^ 0x65168433);
												continue;
											case 15u:
											{
												int num22;
												int num23;
												if (c == 'r')
												{
													num22 = 635343583;
													num23 = 635343583;
												}
												else
												{
													num22 = 1175978310;
													num23 = 1175978310;
												}
												num21 = num22 ^ (int)(num2 * 58079070);
												continue;
											}
											case 14u:
												FeatureItem(current, pcItem);
												num21 = 697931762;
												continue;
											case 13u:
												Engine(current, pcItem, choice, hostCheck.HypervisorOn, flag2);
												num21 = 740095587;
												continue;
											case 12u:
												WindowsBuild(current, pcItem, text, list);
												num21 = 740095587;
												continue;
											case 10u:
												num21 = (int)(num2 * 1293287113) ^ -1175396835;
												continue;
											case 8u:
												goto IL_0a24;
											case 7u:
												goto IL_0a53;
											case 6u:
												FileItem(current, pcItem, env);
												num21 = 740095587;
												continue;
											case 5u:
												length = kind.Length;
												num21 = (int)(num2 * 792335645) ^ -725206000;
												continue;
											case 4u:
												num21 = ((int)num2 * -1089865439) ^ -762319605;
												continue;
											case 2u:
												num21 = (int)((num2 * 1022893883) ^ 0x57DE6CF1);
												continue;
											case 1u:
												Registry(current, pcItem, facts);
												num21 = 740095587;
												continue;
											default:
												goto end_IL_05fe;
											case 3u:
												goto IL_0b9b;
											case 37u:
												goto end_IL_05fe;
												IL_0775:
												num21 = (int)((num2 * 515131590) ^ 0x121966E1);
												continue;
												end_IL_0ae4:
												break;
											}
											int num30;
											if (kind == _003CModule_003E.smethod_5<string>(-654791160))
											{
												num21 = 1163688804;
												num30 = 1163688804;
											}
											else
											{
												num21 = 1237174076;
												num30 = 1237174076;
											}
											continue;
											IL_0a53:
											int num31;
											if (!(kind == _003CModule_003E.smethod_2<string>(1830555500)))
											{
												num21 = 1777754148;
												num31 = 1777754148;
											}
											else
											{
												num21 = 258429031;
												num31 = 258429031;
											}
											continue;
											IL_0788:
											int num32;
											if (!(kind == _003CModule_003E.smethod_3<string>(-1010022475)))
											{
												num21 = 159506299;
												num32 = 159506299;
											}
											else
											{
												num21 = 298899812;
												num32 = 298899812;
											}
											continue;
											IL_07e6:
											c = kind[0];
											int num33;
											if (c != 'f')
											{
												num21 = 1258995989;
												num33 = 1258995989;
											}
											else
											{
												num21 = 484364822;
												num33 = 484364822;
											}
											continue;
											IL_0a24:
											int num34;
											if (kind == _003CModule_003E.smethod_3<string>(1823032015))
											{
												num21 = 295221095;
												num34 = 295221095;
											}
											else
											{
												num21 = 182308046;
												num34 = 182308046;
											}
											continue;
											IL_084e:
											int num35;
											if (kind == _003CModule_003E.smethod_3<string>(-357320734))
											{
												num21 = 1512433640;
												num35 = 1512433640;
											}
											else
											{
												num21 = 1347900241;
												num35 = 1347900241;
											}
											continue;
											IL_071d:
											int num36;
											if (kind == _003CModule_003E.smethod_2<string>(579928749))
											{
												num21 = 35518843;
												num36 = 35518843;
											}
											else
											{
												num21 = 365153233;
												num36 = 365153233;
											}
											continue;
											IL_094d:
											int num37;
											if (kind == _003CModule_003E.smethod_2<string>(-2037991326))
											{
												num21 = 779314244;
												num37 = 779314244;
											}
											else
											{
												num21 = 373477850;
												num37 = 373477850;
											}
											continue;
											IL_07b7:
											int num38;
											if (kind == _003CModule_003E.smethod_4<string>(1321069370))
											{
												num21 = 166467702;
												num38 = 166467702;
											}
											else
											{
												num21 = 402747060;
												num38 = 402747060;
											}
											continue;
											end_IL_0ad8:
											break;
										}
										goto IL_06f6;
										IL_0b9b:
										kind = current.Kind;
										num21 = 2037743916;
										goto IL_0ad8;
										end_IL_05fe:;
									}
									catch (Exception ex)
									{
										pcItem.State = PcState.Unknown;
										pcItem.Note = ex.Message;
									}
									list.Add(pcItem);
									goto IL_0bca;
								}
								int num39 = 1352309862;
								goto IL_0bcf;
								IL_0bca:
								num39 = 349576134;
								goto IL_0bcf;
								IL_0bcf:
								switch ((num2 = (uint)(num39 ^ 0x190E6AB2)) % 3)
								{
								case 2u:
									break;
								case 0u:
									goto IL_0bca;
								default:
									goto end_IL_0150;
								case 1u:
									goto end_IL_0150;
								}
								continue;
								end_IL_0150:
								break;
							}
						}
						string value;
						return new PcReport(list, flag2, text != null)
						{
							FixAllWarning = (recipe.Text.TryGetValue(_003CModule_003E.smethod_4<string>(-86421714), out value) ? value : ""),
							Engine = ((pcCheckSpec == null) ? null : new PcEngine(choice, hostCheck.HypervisorOn, flag2, pcCheckSpec.Text))
						};
					}
					IL_0089:
					hashSet = hashSet2;
					num = 1032178871;
					continue;
				}
				break;
			}
		}
	}

	public static bool Critical(PcReport r)
	{
		return r.Items.Any((PcItem i) => i.State == PcState.Problem && i.Critical);
	}

	private static string T(PcCheckSpec s, string key)
	{
		if (!s.Text.TryGetValue(key, out string value))
		{
			return "";
		}
		return value;
	}

	private static void Set(PcItem item, PcState state, string note, string? manual = null, string? fix = null)
	{
		item.State = state;
		while (true)
		{
			int num = -922410110;
			while (true)
			{
				switch ((uint)(num ^ -111641500) % 4u)
				{
				case 2u:
					item.Note = note;
					item.Manual = (string.IsNullOrEmpty(manual) ? null : manual);
					num = -2012555491;
					continue;
				case 1u:
					item.Fix = (string.IsNullOrEmpty(fix) ? null : fix);
					num = -125800424;
					continue;
				default:
					return;
				case 3u:
					break;
				case 0u:
					return;
				}
				break;
			}
		}
	}

	private static void Cpu(PcCheckSpec s, PcItem item, bool hypervisorOn, bool custom)
	{
		var (flag, flag2) = WmiFlags(s.Query, s.Fields);
		if (!hypervisorOn)
		{
			goto IL_013c;
		}
		goto IL_0276;
		IL_013c:
		int num = 2141824559;
		goto IL_0223;
		IL_0223:
		bool? flag3 = default;
		bool flag4 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x2B067474)) % 16)
			{
			case 15u:
			{
				flag3 = flag2;
				flag4 = false;
				int num5;
				int num6;
				if (flag3 == false)
				{
					num5 = -1972956010;
					num6 = -1972956010;
				}
				else
				{
					num5 = -1726335761;
					num6 = -1726335761;
				}
				num = num5 ^ ((int)num2 * -936269507);
				continue;
			}
			case 14u:
				num = (int)(num2 * 955577818) ^ -1795016211;
				continue;
			case 13u:
				flag3 = flag;
				num = 1891654078;
				continue;
			case 12u:
				Set(item, PcState.Unknown, T(s, _003CModule_003E.smethod_2<string>(1389054490)));
				num = 237624481;
				continue;
			case 11u:
			{
				int num9;
				int num10;
				if (flag == true)
				{
					num9 = 538877206;
					num10 = 538877206;
				}
				else
				{
					num9 = 1599121292;
					num10 = 1599121292;
				}
				num = num9 ^ (int)(num2 * 491196799);
				continue;
			}
			case 10u:
				flag4 = false;
				num = ((int)num2 * -1540898095) ^ 0x7ABC0BBD;
				continue;
			case 9u:
				Set(item, PcState.Problem, T(s, _003CModule_003E.smethod_3<string>(1306272661)), T(s, _003CModule_003E.smethod_2<string>(1889952755)) + (custom ? T(s, _003CModule_003E.smethod_4<string>(2079185445)) : ""));
				num = 1498427856;
				continue;
			case 6u:
				break;
			case 5u:
				goto IL_0146;
			case 4u:
				item.Stuck = true;
				num = ((int)num2 * -1964446012) ^ 0x47D6B456;
				continue;
			case 3u:
			{
				int num7;
				int num8;
				if (flag3 != flag4)
				{
					num7 = -1371574701;
					num8 = -1371574701;
				}
				else
				{
					num7 = -1572318090;
					num8 = -1572318090;
				}
				num = num7 ^ ((int)num2 * -1733326135);
				continue;
			}
			case 2u:
				num = (int)((num2 * 1592807436) ^ 0x2C85C8F9);
				continue;
			case 1u:
			{
				int num3;
				int num4;
				if (!hypervisorOn)
				{
					num3 = -1763812029;
					num4 = -1763812029;
				}
				else
				{
					num3 = -1347867221;
					num4 = -1347867221;
				}
				num = num3 ^ (int)(num2 * 1924159911);
				continue;
			}
			case 0u:
				Set(item, PcState.Problem, T(s, _003CModule_003E.smethod_5<string>(929935733)), T(s, _003CModule_003E.smethod_3<string>(37108478)));
				item.Stuck = true;
				num = 920849292;
				continue;
			default:
				return;
			case 7u:
				goto IL_0276;
			case 8u:
				return;
			}
			break;
			IL_0146:
			int num11;
			if (item.State == PcState.Ok)
			{
				num = 202940779;
				num11 = 202940779;
			}
			else
			{
				num = 920849292;
				num11 = 920849292;
			}
		}
		goto IL_013c;
		IL_0276:
		Set(item, PcState.Ok, T(s, _003CModule_003E.smethod_3<string>(1478454347)));
		num = 1259113994;
		goto IL_0223;
	}

	private static void Registry(PcCheckSpec s, PcItem item, Dictionary<string, bool> facts)
	{
		string note = default;
		KeyValuePair<string, string> keyValuePair = default;
		while (true)
		{
			int num = 1677012191;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x6DFEE27E)) % 12)
				{
				case 11u:
					Set(item, PcState.Ok, note);
					num = ((int)num2 * -1037736112) ^ 0x7C011DBE;
					continue;
				case 10u:
					Set(item, PcState.Problem, T(s, _003CModule_003E.smethod_3<string>(669457578)), T(s, _003CModule_003E.smethod_4<string>(-1950994152)));
					num = 1284981202;
					continue;
				case 9u:
					if (!s.On.Any(Matches))
					{
						num = 40354925;
						continue;
					}
					goto case 1u;
				case 1u:
				{
					int num3;
					if (s.Policy.Any(Matches))
					{
						num = 36217016;
						num3 = 36217016;
					}
					else
					{
						num = 257102068;
						num3 = 257102068;
					}
					continue;
				}
				case 6u:
					Set(item, PcState.Problem, T(s, _003CModule_003E.smethod_2<string>(-344290571)), null, T(s, _003CModule_003E.smethod_4<string>(443153684)));
					num = 1204442509;
					continue;
				case 5u:
					if (!s.Fields.Any((string f) => facts.GetValueOrDefault(f)))
					{
						num = ((int)num2 * -703522355) ^ -1061355994;
						continue;
					}
					goto case 1u;
				case 3u:
					keyValuePair = s.Text.FirstOrDefault((KeyValuePair<string, string> t) => t.Key.StartsWith(_003CModule_003E.smethod_3<string>(1037222345), StringComparison.Ordinal) && facts.GetValueOrDefault(t.Key.Substring(5)));
					num = (int)((num2 * 841625120) ^ 0x65A1A2B0);
					continue;
				case 2u:
					note = keyValuePair.Value ?? T(s, _003CModule_003E.smethod_6<string>(1980595065));
					num = 1438878237;
					continue;
				default:
					return;
				case 0u:
					break;
				case 4u:
					return;
				case 7u:
					return;
				case 8u:
					item.Stuck = true;
					return;
				}
				break;
			}
		}
	}

	private static void FeatureItem(PcCheckSpec s, PcItem item)
	{
		List<PcNamed> list = EnabledFeatures(s);
		while (true)
		{
			int num = 1208137024;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x326B6053)) % 5)
				{
				case 4u:
				{
					int num3;
					int num4;
					if (list.Count == 0)
					{
						num3 = 35320079;
						num4 = 35320079;
					}
					else
					{
						num3 = 310928907;
						num4 = 310928907;
					}
					num = num3 ^ ((int)num2 * -1911085240);
					continue;
				}
				case 1u:
					Set(item, PcState.Ok, T(s, _003CModule_003E.smethod_5<string>(98449318)));
					num = 1224096077;
					continue;
				case 0u:
					break;
				default:
					Set(item, PcState.Problem, T(s, _003CModule_003E.smethod_2<string>(-344290571)).Replace(_003CModule_003E.smethod_6<string>(947799629), string.Join(_003CModule_003E.smethod_6<string>(-1269293876), list.Select((PcNamed n) => n.Name))), null, T(s, _003CModule_003E.smethod_6<string>(1485299039)));
					return;
				case 3u:
					return;
				}
				break;
			}
		}
	}

	private static void Hypervisor(PcCheckSpec s, PcItem item, bool hypervisorOn, bool pending, bool custom, List<PcItem> before)
	{
		bool flag = default;
		while (true)
		{
			int num = -250854139;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -503821694)) % 14)
				{
				case 13u:
					flag = s.Requires.All((string id) =>
					{
						PcItem pcItem = default;
						while (true)
						{
							int num7 = -167624605;
							while (true)
							{
								uint num8;
								int num9;
								switch ((num8 = (uint)(num7 ^ -1700282570)) % 4)
								{
								case 1u:
								{
									pcItem = before.FirstOrDefault((PcItem i) => i.Id == id);
									int num10;
									if (pcItem == null)
									{
										num9 = -510834016;
										num10 = -510834016;
									}
									else
									{
										num9 = -1038933763;
										num10 = -1038933763;
									}
									goto IL_0040;
								}
								case 0u:
									break;
								default:
									return true;
								case 3u:
									return pcItem.Ready;
								}
								break;
								IL_0040:
								num7 = num9 ^ ((int)num8 * -1246857860);
							}
						}
					});
					num = ((int)num2 * -816766548) ^ 0x14749768;
					continue;
				case 12u:
					item.Stuck = true;
					num = ((int)num2 * -1745563340) ^ 0x1D359235;
					continue;
				case 11u:
					Set(item, PcState.Problem, T(s, _003CModule_003E.smethod_6<string>(-1463405740)), T(s, _003CModule_003E.smethod_5<string>(-1773421908)));
					num = -760412054;
					continue;
				case 8u:
					Set(item, PcState.Problem, T(s, _003CModule_003E.smethod_6<string>(651396012)), custom ? T(s, _003CModule_003E.smethod_3<string>(-1379418767)) : T(s, _003CModule_003E.smethod_6<string>(-689838521)), T(s, _003CModule_003E.smethod_5<string>(1030037724)));
					num = -2039517694;
					continue;
				case 7u:
					Set(item, PcState.Problem, T(s, _003CModule_003E.smethod_5<string>(2055449243)), T(s, _003CModule_003E.smethod_3<string>(1519373925)));
					num = -1675679996;
					continue;
				case 5u:
					Set(item, PcState.Ok, T(s, _003CModule_003E.smethod_2<string>(844810988)));
					num = -1173429571;
					continue;
				case 4u:
				{
					int num6;
					if (!pending)
					{
						num = -1307588479;
						num6 = -1307588479;
					}
					else
					{
						num = -673991419;
						num6 = -673991419;
					}
					continue;
				}
				case 1u:
				{
					int num5;
					if (flag)
					{
						num = -1058062916;
						num5 = -1058062916;
					}
					else
					{
						num = -1728309989;
						num5 = -1728309989;
					}
					continue;
				}
				case 0u:
				{
					int num3;
					int num4;
					if (hypervisorOn)
					{
						num3 = -496874446;
						num4 = -496874446;
					}
					else
					{
						num3 = -1185238053;
						num4 = -1185238053;
					}
					num = num3 ^ (int)(num2 * 2066166352);
					continue;
				}
				default:
					return;
				case 6u:
					break;
				case 2u:
					return;
				case 3u:
					return;
				case 9u:
					return;
				case 10u:
					return;
				}
				break;
			}
		}
	}

	internal static void Engine(PcCheckSpec s, PcItem item, TacEngineChoice choice, bool hypervisorOn, bool pending)
	{
		if (choice == TacEngineChoice.Fast)
		{
			goto IL_007c;
		}
		goto IL_00e1;
		IL_007c:
		int num = -2092038677;
		goto IL_009e;
		IL_009e:
		while (true)
		{
			switch ((uint)(num ^ -1364054970) % 9u)
			{
			case 6u:
				Set(item, PcState.Problem, T(s, _003CModule_003E.smethod_2<string>(641453941)), T(s, _003CModule_003E.smethod_5<string>(1775791556)));
				num = -412276673;
				continue;
			case 4u:
				Set(item, hypervisorOn ? PcState.Info : PcState.Ok, T(s, hypervisorOn ? _003CModule_003E.smethod_6<string>(917631725) : _003CModule_003E.smethod_2<string>(-1749701780)));
				num = -1614890132;
				continue;
			case 3u:
				break;
			case 1u:
				goto IL_0083;
			case 0u:
				goto IL_00e1;
			default:
				Set(item, PcState.Problem, T(s, _003CModule_003E.smethod_2<string>(247924004)), T(s, _003CModule_003E.smethod_3<string>(-180458769)), T(s, _003CModule_003E.smethod_4<string>(443153684)));
				return;
			case 5u:
				return;
			case 7u:
				return;
			case 8u:
				Set(item, PcState.Ok, T(s, _003CModule_003E.smethod_5<string>(-763103700)));
				return;
			}
			break;
			IL_0083:
			int num2;
			if (pending)
			{
				num = -2119447463;
				num2 = -2119447463;
			}
			else
			{
				num = -1349531883;
				num2 = -1349531883;
			}
		}
		goto IL_007c;
		IL_00e1:
		int num3;
		if (!hypervisorOn)
		{
			num = -136646920;
			num3 = -136646920;
		}
		else
		{
			num = -2072766641;
			num3 = -2072766641;
		}
		goto IL_009e;
	}

	private static void Gpu(PcCheckSpec s, PcItem item, TacEnvironment? env)
	{
		TacGpuRouteState tacGpuRouteState;
		if (env == null)
		{
			tacGpuRouteState = new TacGpuRouteState(0, 0);
			goto IL_004c;
		}
		goto IL_02b1;
		IL_02b1:
		int num = 1875280644;
		goto IL_0256;
		IL_004c:
		TacGpuRouteState tacGpuRouteState2 = tacGpuRouteState;
		num = 780991977;
		goto IL_0256;
		IL_0256:
		PlayRecord playRecord = default;
		bool flag = default;
		while (true)
		{
			uint num2;
			object note;
			switch ((num2 = (uint)(num ^ 0x5FE29736)) % 18)
			{
			case 17u:
				break;
			case 16u:
				goto end_IL_0256;
			case 15u:
				goto IL_0057;
			case 14u:
			{
				int num5;
				int num6;
				if (playRecord.NoGpu)
				{
					num5 = 1488856620;
					num6 = 1488856620;
				}
				else
				{
					num5 = 1674159048;
					num6 = 1674159048;
				}
				num = num5 ^ ((int)num2 * -806599368);
				continue;
			}
			case 13u:
				if ((object)playRecord != null)
				{
					string gpu = playRecord.Gpu;
					if (gpu != null && gpu.Length > 0)
					{
						note = T(s, _003CModule_003E.smethod_2<string>(918317305)).Replace(_003CModule_003E.smethod_6<string>(390188283), playRecord.Gpu);
						goto IL_0107;
					}
				}
				note = BestCardName() ?? T(s, _003CModule_003E.smethod_6<string>(-951046250));
				goto IL_0107;
			case 12u:
				goto IL_0118;
			case 10u:
			{
				int num7;
				int num8;
				if (tacGpuRouteState2.Ready)
				{
					num7 = 1540807918;
					num8 = 1540807918;
				}
				else
				{
					num7 = 722189133;
					num8 = 722189133;
				}
				num = num7 ^ (int)(num2 * 687438706);
				continue;
			}
			case 9u:
				playRecord = TacPlayHistory.LastMeasured();
				num = ((int)num2 * -432215849) ^ -1157968368;
				continue;
			case 6u:
				goto IL_017d;
			case 5u:
			{
				int num3;
				int num4;
				if (tacGpuRouteState2.Targets > 0)
				{
					num3 = 2083801203;
					num4 = 2083801203;
				}
				else
				{
					num3 = 1802098343;
					num4 = 1802098343;
				}
				num = num3 ^ (int)(num2 * 1104780555);
				continue;
			}
			case 4u:
				goto IL_01ca;
			case 2u:
				Set(item, PcState.Problem, T(s, _003CModule_003E.smethod_2<string>(1984368480)), T(s, _003CModule_003E.smethod_5<string>(-1107121781)));
				num = 1272300132;
				continue;
			case 0u:
				Set(item, PcState.Problem, T(s, _003CModule_003E.smethod_2<string>(918317305)).Replace(_003CModule_003E.smethod_2<string>(-147733870), playRecord.Gpu), T(s, _003CModule_003E.smethod_3<string>(2131370384)));
				num = 1632310951;
				continue;
			default:
				return;
			case 3u:
				goto IL_02b1;
			case 1u:
				Set(item, PcState.Problem, T(s, _003CModule_003E.smethod_6<string>(-2031073054)), null, T(s, _003CModule_003E.smethod_6<string>(1485299039)));
				return;
			case 7u:
				return;
			case 8u:
				return;
			case 11u:
				return;
				IL_0107:
				Set(item, PcState.Ok, (string)note);
				num = 1520138087;
				continue;
			}
			if ((object)playRecord != null)
			{
				num = ((int)num2 * -305607084) ^ 0x6E74B09E;
				continue;
			}
			goto IL_0025;
			IL_01ca:
			if (playRecord.GpuIntegrated)
			{
				num = (int)(num2 * 17268573) ^ -746491619;
				continue;
			}
			goto IL_0025;
			IL_0057:
			int num9 = (TacGpuUse.Adapters().Any((GpuAdapter a) => !a.Integrated && !a.Software) ? 1 : 0);
			goto IL_0026;
			IL_017d:
			int num10;
			if ((object)playRecord != null)
			{
				num = 1744118868;
				num10 = 1744118868;
			}
			else
			{
				num = 656999608;
				num10 = 656999608;
			}
			continue;
			IL_0026:
			flag = (byte)num9 != 0;
			int num11;
			if (env != null)
			{
				num = 1789489045;
				num11 = 1789489045;
			}
			else
			{
				num = 1837330598;
				num11 = 1837330598;
			}
			continue;
			IL_0025:
			num9 = 0;
			goto IL_0026;
			IL_0118:
			int num12;
			if (flag)
			{
				num = 351829588;
				num12 = 351829588;
			}
			else
			{
				num = 1430042467;
				num12 = 1430042467;
			}
			continue;
			end_IL_0256:
			break;
		}
		tacGpuRouteState = TacGpuRouting.Status(env);
		goto IL_004c;
	}

	private static void FileItem(PcCheckSpec s, PcItem item, TacEnvironment? env)
	{
		if (env == null)
		{
			goto IL_00c8;
		}
		goto IL_0112;
		IL_00c8:
		int num = 660908647;
		goto IL_00cd;
		IL_00cd:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x6E399889)) % 9)
			{
			case 7u:
				Set(item, PcState.Ok, T(s, _003CModule_003E.smethod_5<string>(98449318)));
				num = 1547153660;
				continue;
			case 5u:
				Set(item, PcState.Problem, T(s, _003CModule_003E.smethod_3<string>(-1247942363)), T(s, _003CModule_003E.smethod_4<string>(-1591595319)));
				num = 62076179;
				continue;
			case 3u:
			{
				int num3;
				int num4;
				if (Directory.GetFiles(env.AppDir, Path.GetFileName(s.File), SearchOption.AllDirectories).Length != 0)
				{
					num3 = -1007362987;
					num4 = -1007362987;
				}
				else
				{
					num3 = -983222781;
					num4 = -983222781;
				}
				num = num3 ^ (int)(num2 * 2142017175);
				continue;
			}
			case 1u:
				Set(item, PcState.Unknown, T(s, _003CModule_003E.smethod_6<string>(666479964)));
				num = 1982983991;
				continue;
			case 0u:
				break;
			default:
				return;
			case 6u:
				goto IL_0112;
			case 2u:
				return;
			case 4u:
				return;
			case 8u:
				return;
			}
			break;
		}
		goto IL_00c8;
		IL_0112:
		int num5;
		if (s.File.Length <= 0)
		{
			num = 1795712564;
			num5 = 1795712564;
		}
		else
		{
			num = 2012446696;
			num5 = 2012446696;
		}
		goto IL_00cd;
	}

	private static void WindowsBuild(PcCheckSpec s, PcItem item, string? custom, List<PcItem> before)
	{
		bool flag = default;
		while (true)
		{
			int num = 1316485620;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x6E2DA42F)) % 9)
				{
				case 8u:
				{
					int num5;
					if (flag)
					{
						num = 607817011;
						num5 = 607817011;
					}
					else
					{
						num = 531212007;
						num5 = 531212007;
					}
					continue;
				}
				case 6u:
				{
					int num3;
					int num4;
					if (custom == null)
					{
						num3 = -489472923;
						num4 = -489472923;
					}
					else
					{
						num3 = -1198837806;
						num4 = -1198837806;
					}
					num = num3 ^ ((int)num2 * -1377421380);
					continue;
				}
				case 4u:
					Set(item, PcState.Problem, T(s, _003CModule_003E.smethod_3<string>(-1313680565)).Replace(_003CModule_003E.smethod_5<string>(757262799), custom), T(s, _003CModule_003E.smethod_2<string>(551294090)));
					num = 2085282112;
					continue;
				case 3u:
					Set(item, PcState.Info, T(s, _003CModule_003E.smethod_2<string>(-301546850)).Replace(_003CModule_003E.smethod_3<string>(-1596986014), custom));
					num = 797512664;
					continue;
				case 2u:
					flag = s.Requires.Any((string id) =>
					{
						string id2;
						PcItem pcItem = default;
						while (true)
						{
							int num6 = 115974478;
							while (true)
							{
								uint num7;
								switch ((num7 = (uint)(num6 ^ 0x58890C86)) % 6)
								{
								case 2u:
									id2 = id;
									pcItem = before.FirstOrDefault((PcItem i) => i.Id == id2);
									num6 = ((int)num7 * -1731356144) ^ -267828253;
									continue;
								case 1u:
								{
									int num10;
									int num11;
									if (pcItem != null)
									{
										num10 = 656502498;
										num11 = 656502498;
									}
									else
									{
										num10 = 1168666180;
										num11 = 1168666180;
									}
									num6 = num10 ^ ((int)num7 * -1354737566);
									continue;
								}
								case 0u:
								{
									int num8;
									int num9;
									if (pcItem.State == PcState.Problem)
									{
										num8 = 843462039;
										num9 = 843462039;
									}
									else
									{
										num8 = 1824952026;
										num9 = 1824952026;
									}
									num6 = num8 ^ ((int)num7 * -1845904042);
									continue;
								}
								case 5u:
									break;
								case 3u:
									return pcItem.Stuck;
								default:
									return false;
								}
								break;
							}
						}
					});
					num = (int)((num2 * 1761396745) ^ 0x47CB75A7);
					continue;
				default:
					return;
				case 7u:
					break;
				case 0u:
					Set(item, PcState.Ok, T(s, _003CModule_003E.smethod_6<string>(1980595065)));
					return;
				case 1u:
					return;
				case 5u:
					return;
				}
				break;
			}
		}
	}

	public static string? CustomWindowsName(PcRecipe recipe)
	{
		try
		{
			List<string> list = new List<string>();
			using (List<PcRegRead>.Enumerator enumerator = recipe.WindowsTexts.GetEnumerator())
			{
				string current2 = default;
				string text = default;
				while (enumerator.MoveNext())
				{
					PcRegRead current;
					while (true)
					{
						current = enumerator.Current;
						int num = -689343083;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ -1598086728)) % 3)
							{
							case 2u:
								num = -900302490;
								continue;
							case 1u:
								break;
							default:
								goto end_IL_003b;
							}
							break;
						}
						continue;
						end_IL_003b:
						break;
					}
					RegistryKey registryKey = Hive(current.Hive)?.OpenSubKey(current.Path);
					try
					{
						using List<string>.Enumerator enumerator2 = current.Names.GetEnumerator();
						while (true)
						{
							IL_0134:
							int num3;
							int num4;
							if (enumerator2.MoveNext())
							{
								num3 = -686877985;
								num4 = -686877985;
							}
							else
							{
								num3 = -1150786672;
								num4 = -1150786672;
							}
							while (true)
							{
								uint num2;
								object? obj;
								int num5;
								switch ((num2 = (uint)(num3 ^ -1598086728)) % 7)
								{
								case 6u:
									if (registryKey == null)
									{
										num3 = ((int)num2 * -1332345183) ^ 0x67AD297;
										continue;
									}
									obj = registryKey.GetValue(current2);
									goto IL_00a3;
								case 4u:
									num3 = -686877985;
									continue;
								case 2u:
									obj = null;
									goto IL_00a3;
								case 1u:
									current2 = enumerator2.Current;
									num3 = -239462958;
									continue;
								case 0u:
									list.Add(text);
									num3 = ((int)num2 * -274143947) ^ 0x9DB6536;
									continue;
								default:
									goto end_IL_00f7;
								case 3u:
									break;
								case 5u:
									goto end_IL_00f7;
									IL_00a3:
									text = obj as string;
									if (text == null)
									{
										num3 = -1079425920;
										num5 = -1079425920;
									}
									else
									{
										num3 = -437158362;
										num5 = -437158362;
									}
									continue;
								}
								goto IL_0134;
								continue;
								end_IL_00f7:
								break;
							}
							break;
						}
					}
					finally
					{
						if (registryKey != null)
						{
							while (true)
							{
								IL_018b:
								int num6 = -29794839;
								while (true)
								{
									uint num2;
									switch ((num2 = (uint)(num6 ^ -1598086728)) % 3)
									{
									case 1u:
										goto IL_0159;
									default:
										goto end_IL_016d;
									case 2u:
										break;
									case 0u:
										goto end_IL_016d;
									}
									goto IL_018b;
									IL_0159:
									((IDisposable)registryKey).Dispose();
									num6 = (int)(num2 * 1351133587) ^ -782292258;
									continue;
									end_IL_016d:
									break;
								}
								break;
							}
						}
					}
				}
			}
			return CustomMarker(list, recipe.CustomMarkers);
		}
		catch
		{
			return null;
		}
	}

	public static string? CustomMarker(IEnumerable<string> texts, IEnumerable<PcNamed> markers)
	{
		List<PcNamed> list = markers.ToList();
		IEnumerator<string> enumerator = texts.GetEnumerator();
		try
		{
			PcNamed current = default;
			string name = default;
			while (enumerator.MoveNext())
			{
				string text;
				while (true)
				{
					text = enumerator.Current.ToLowerInvariant();
					int num = 1525881951;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x2F66D903)) % 3)
						{
						case 2u:
							num = 412616808;
							continue;
						case 1u:
							break;
						default:
							goto end_IL_0037;
						}
						break;
					}
					continue;
					end_IL_0037:
					break;
				}
				using List<PcNamed>.Enumerator enumerator2 = list.GetEnumerator();
				while (true)
				{
					IL_0139:
					int num3;
					int num4;
					if (!enumerator2.MoveNext())
					{
						num3 = 2085652163;
						num4 = 2085652163;
					}
					else
					{
						num3 = 629478711;
						num4 = 629478711;
					}
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num3 ^ 0x2F66D903)) % 8)
						{
						case 6u:
						{
							int num7;
							int num8;
							if (current.Key.Length > 0)
							{
								num7 = 1553590534;
								num8 = 1553590534;
							}
							else
							{
								num7 = 1102637805;
								num8 = 1102637805;
							}
							num3 = num7 ^ ((int)num2 * -513470362);
							continue;
						}
						case 5u:
							num3 = 629478711;
							continue;
						case 4u:
							current = enumerator2.Current;
							num3 = 161081685;
							continue;
						case 3u:
							name = current.Name;
							num3 = (int)((num2 * 1181863920) ^ 0x1F788D74);
							continue;
						case 1u:
						{
							int num5;
							int num6;
							if (!text.Contains(current.Key, StringComparison.Ordinal))
							{
								num5 = 786760509;
								num6 = 786760509;
							}
							else
							{
								num5 = 1884758916;
								num6 = 1884758916;
							}
							num3 = num5 ^ ((int)num2 * -1391378796);
							continue;
						}
						default:
							goto end_IL_00f8;
						case 2u:
							break;
						case 0u:
							goto end_IL_00f8;
						case 7u:
							return name;
						}
						goto IL_0139;
						continue;
						end_IL_00f8:
						break;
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
					IL_019d:
					int num9 = 806305569;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num9 ^ 0x2F66D903)) % 3)
						{
						case 1u:
							goto IL_016b;
						default:
							goto end_IL_017f;
						case 2u:
							break;
						case 0u:
							goto end_IL_017f;
						}
						goto IL_019d;
						IL_016b:
						enumerator.Dispose();
						num9 = (int)((num2 * 904283931) ^ 0x48928CFC);
						continue;
						end_IL_017f:
						break;
					}
					break;
				}
			}
		}
		return null;
	}

	private static (bool? First, bool? Second) WmiFlags(string query, List<string> fields)
	{
		if (query.Length != 0)
		{
			while (true)
			{
				int num = -309454847;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1171867282)) % 4)
					{
					case 3u:
					{
						int num7;
						int num8;
						if (fields.Count == 0)
						{
							num7 = -1309874358;
							num8 = -1309874358;
						}
						else
						{
							num7 = -852443987;
							num8 = -852443987;
						}
						num = num7 ^ ((int)num2 * -409566930);
						continue;
					}
					case 0u:
						break;
					default:
					{
						try
						{
							ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(query);
							try
							{
								ManagementObjectCollection.ManagementObjectEnumerator enumerator = managementObjectSearcher.Get().GetEnumerator();
								try
								{
									if (enumerator.MoveNext())
									{
										while (true)
										{
											ManagementObject managementObject = (ManagementObject)enumerator.Current;
											int num3 = -1616078023;
											while (true)
											{
												switch ((num2 = (uint)(num3 ^ -1171867282)) % 3)
												{
												case 0u:
													goto IL_007f;
												case 1u:
													break;
												default:
												{
													ManagementObject managementObject2 = managementObject;
													try
													{
														return (First: managementObject[fields[0]] as bool?, Second: (fields.Count > 1) ? (managementObject[fields[1]] as bool?) : ((bool?)null));
													}
													finally
													{
														if (managementObject2 != null)
														{
															while (true)
															{
																IL_013f:
																int num4 = -2055048593;
																while (true)
																{
																	switch ((num2 = (uint)(num4 ^ -1171867282)) % 3)
																	{
																	case 2u:
																		goto IL_010c;
																	default:
																		goto end_IL_0121;
																	case 0u:
																		break;
																	case 1u:
																		goto end_IL_0121;
																	}
																	goto IL_013f;
																	IL_010c:
																	((IDisposable)managementObject2).Dispose();
																	num4 = ((int)num2 * -1273530225) ^ 0x49CEEC2B;
																	continue;
																	end_IL_0121:
																	break;
																}
																break;
															}
														}
													}
												}
												}
												break;
												IL_007f:
												num3 = -572297171;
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
											IL_0180:
											int num5 = -983618772;
											while (true)
											{
												switch ((num2 = (uint)(num5 ^ -1171867282)) % 3)
												{
												case 1u:
													goto IL_014e;
												default:
													goto end_IL_0162;
												case 2u:
													break;
												case 0u:
													goto end_IL_0162;
												}
												goto IL_0180;
												IL_014e:
												((IDisposable)enumerator).Dispose();
												num5 = (int)((num2 * 328959644) ^ 0x38AB8AF8);
												continue;
												end_IL_0162:
												break;
											}
											break;
										}
									}
								}
							}
							finally
							{
								if (managementObjectSearcher != null)
								{
									while (true)
									{
										IL_01c1:
										int num6 = -657325560;
										while (true)
										{
											switch ((num2 = (uint)(num6 ^ -1171867282)) % 3)
											{
											case 1u:
												goto IL_018f;
											default:
												goto end_IL_01a3;
											case 2u:
												break;
											case 0u:
												goto end_IL_01a3;
											}
											goto IL_01c1;
											IL_018f:
											((IDisposable)managementObjectSearcher).Dispose();
											num6 = ((int)num2 * -663980333) ^ -1896728277;
											continue;
											end_IL_01a3:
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
						bool? item = null;
						num2 = 110636033u;
						return (First: item, Second: null);
					}
					case 2u:
						goto end_IL_0057;
					}
					break;
				}
				continue;
				end_IL_0057:
				break;
			}
		}
		return (First: null, Second: null);
	}

	private static List<PcNamed> EnabledFeatures(PcCheckSpec s)
	{
		Dictionary<string, int> states = default;
		while (true)
		{
			int num = 1438914922;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x4E7695E1)) % 3)
				{
				case 1u:
					goto IL_0008;
				case 2u:
					break;
				default:
					return s.Names.Where((PcNamed n) => states.GetValueOrDefault(n.Key) == 1).ToList();
				}
				break;
				IL_0008:
				states = ReadFeatures(s);
				num = ((int)num2 * -300498076) ^ 0x383992B3;
			}
		}
	}

	private static string? BestCardName()
	{
		return (from a in TacGpuUse.Adapters()
			where !a.Software
			orderby a.Integrated, a.DedicatedMb descending
			select a).FirstOrDefault()?.Name;
	}

	private static RegistryKey? Hive(string hive)
	{
		string text = hive.ToUpperInvariant();
		if (!(text == _003CModule_003E.smethod_4<string>(-604938567)))
		{
			goto IL_001c;
		}
		goto IL_00b1;
		IL_001c:
		int num = -2038373365;
		goto IL_0080;
		IL_0080:
		RegistryKey result = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -128644456)) % 8)
			{
			case 7u:
				break;
			case 6u:
				result = Microsoft.Win32.Registry.CurrentUser;
				num = -192190630;
				continue;
			case 5u:
				num = (int)((num2 * 1930778898) ^ 0x666D306A);
				continue;
			case 4u:
				num = (int)((num2 * 2088152032) ^ 0x78C718DA);
				continue;
			case 3u:
				goto IL_004e;
			case 0u:
				result = null;
				num = -192190630;
				continue;
			case 1u:
				goto IL_00b1;
			default:
				return result;
			}
			break;
			IL_004e:
			int num3;
			if (text == _003CModule_003E.smethod_6<string>(-1518713564))
			{
				num = -1228447306;
				num3 = -1228447306;
			}
			else
			{
				num = -1639458483;
				num3 = -1639458483;
			}
		}
		goto IL_001c;
		IL_00b1:
		result = Microsoft.Win32.Registry.LocalMachine;
		num = -675706084;
		goto IL_0080;
	}

	private static int? RegInt(string hive, string key, string name)
	{
		int? num4 = default;
		try
		{
			RegistryKey registryKey = Hive(hive)?.OpenSubKey(key);
			try
			{
				object? obj;
				if (registryKey != null)
				{
					obj = registryKey.GetValue(name);
					goto IL_0021;
				}
				goto IL_0063;
				IL_0063:
				int num = 1413377581;
				goto IL_0041;
				IL_0021:
				object obj2 = obj;
				int num2;
				if (obj2 is int)
				{
					num = 190208706;
					num2 = 190208706;
				}
				else
				{
					num = 2086542496;
					num2 = 2086542496;
				}
				goto IL_0041;
				IL_0041:
				uint num3;
				int? num5;
				switch ((num3 = (uint)(num ^ 0x7B4E1CFB)) % 4)
				{
				case 2u:
					break;
				case 0u:
					goto IL_0063;
				case 1u:
				{
					int value = (int)obj2;
					num5 = value;
					goto IL_0082;
				}
				default:
					{
						num4 = null;
						num5 = num4;
						goto IL_0082;
					}
					IL_0082:
					num4 = num5;
					goto end_IL_0014;
				}
				obj = null;
				goto IL_0021;
				end_IL_0014:;
			}
			finally
			{
				if (registryKey != null)
				{
					while (true)
					{
						IL_00bf:
						int num6 = 1122683804;
						while (true)
						{
							uint num3;
							switch ((num3 = (uint)(num6 ^ 0x7B4E1CFB)) % 3)
							{
							case 2u:
								goto IL_008d;
							default:
								goto end_IL_00a1;
							case 0u:
								break;
							case 1u:
								goto end_IL_00a1;
							}
							goto IL_00bf;
							IL_008d:
							((IDisposable)registryKey).Dispose();
							num6 = ((int)num3 * -760712710) ^ -1967531288;
							continue;
							end_IL_00a1:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
			int? num8 = default;
			while (true)
			{
				IL_0115:
				int num7 = 1071590126;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num7 ^ 0x7B4E1CFB)) % 4)
					{
					case 2u:
						num4 = num8;
						num7 = (int)((num3 * 1999979915) ^ 0x4237A5D9);
						continue;
					case 1u:
						num8 = null;
						num7 = ((int)num3 * -770295309) ^ 0x152DA9EA;
						continue;
					default:
						goto end_IL_00f3;
					case 3u:
						break;
					case 0u:
						goto end_IL_00f3;
					}
					goto IL_0115;
					continue;
					end_IL_00f3:
					break;
				}
				break;
			}
		}
		return num4;
	}

	private static bool Matches(PcRegMatch m)
	{
		int? num = RegInt(m.Hive, m.Path, m.Name);
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			return m.Values.Contains(valueOrDefault);
		}
		return false;
	}

	public static bool RestartPending()
	{
		try
		{
			if (!File.Exists(PendingFile))
			{
				goto IL_001b;
			}
			goto IL_004f;
			IL_001b:
			int num = 697746208;
			goto IL_0020;
			IL_0020:
			switch ((uint)(num ^ 0x235D97FB) % 5u)
			{
			case 2u:
				break;
			case 4u:
				goto IL_004f;
			default:
				File.Delete(PendingFile);
				goto end_IL_0000;
			case 1u:
				return false;
			case 3u:
				return true;
			}
			goto IL_001b;
			IL_004f:
			int num2;
			if (File.GetLastWriteTime(PendingFile) > BootTime)
			{
				num = 1342529662;
				num2 = 1342529662;
			}
			else
			{
				num = 1783609175;
				num2 = 1783609175;
			}
			goto IL_0020;
			end_IL_0000:;
		}
		catch
		{
		}
		return false;
	}

	private static void MarkRestart()
	{
		Directory.CreateDirectory(Dir);
		while (true)
		{
			int num = -1895056413;
			while (true)
			{
				switch ((uint)(num ^ -711426606) % 3u)
				{
				case 1u:
					goto IL_000d;
				default:
					return;
				case 2u:
					break;
				case 0u:
					return;
				}
				break;
				IL_000d:
				File.WriteAllText(PendingFile, DateTime.Now.ToString(_003CModule_003E.smethod_5<string>(764145561)));
				num = -1111245944;
			}
		}
	}

	public static string UseStableEngine(Action<string> log)
	{
		return UseStableEngine(CloudRecipes.PcCheck(), log);
	}

	internal static string UseStableEngine(PcRecipe recipe, Action<string> log)
	{
		PcCheckSpec pcCheckSpec = recipe.Items.FirstOrDefault((PcCheckSpec i) => i.Kind == _003CModule_003E.smethod_6<string>(-1478489692)) ?? throw new TacException(_003CModule_003E.smethod_5<string>(577707103));
		Dictionary<string, int> dictionary = ReadFeatures(pcCheckSpec);
		bool flag2 = default;
		PcNamed current = default;
		int value = default;
		int num5 = default;
		bool flag = default;
		int num16 = default;
		string item5 = default;
		string item6 = default;
		string text = default;
		while (true)
		{
			int num = 2038897717;
			while (true)
			{
				int num15;
				UndoRecord undoRecord;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x487E6BB7)) % 3)
				{
				case 1u:
					goto IL_004d;
				case 2u:
					break;
				default:
					{
						using (List<PcNamed>.Enumerator enumerator = pcCheckSpec.Names.GetEnumerator())
						{
							while (true)
							{
								IL_027a:
								int num3;
								int num4;
								if (enumerator.MoveNext())
								{
									num3 = 1809737207;
									num4 = 1809737207;
								}
								else
								{
									num3 = 15057353;
									num4 = 15057353;
								}
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ 0x487E6BB7)) % 14)
									{
									case 13u:
										flag2 = true;
										num3 = 1272960355;
										continue;
									case 11u:
									{
										int num8;
										int num9;
										if (!dictionary.TryGetValue(current.Key, out value))
										{
											num8 = 1085833890;
											num9 = 1085833890;
										}
										else
										{
											num8 = 2141907391;
											num9 = 2141907391;
										}
										num3 = num8 ^ (int)(num2 * 1609854997);
										continue;
									}
									case 10u:
									{
										int num11;
										int num12;
										if (num5 != 3010)
										{
											num11 = -825230470;
											num12 = -825230470;
										}
										else
										{
											num11 = -1231223544;
											num12 = -1231223544;
										}
										num3 = num11 ^ ((int)num2 * -2038912434);
										continue;
									}
									case 9u:
									{
										int num10;
										if (flag)
										{
											num3 = 1094973308;
											num10 = 1094973308;
										}
										else
										{
											num3 = 2018085746;
											num10 = 2018085746;
										}
										continue;
									}
									case 8u:
									{
										(string Exe, string Args) tuple = Step(pcCheckSpec.Command, current.Key);
										string item = tuple.Exe;
										string item2 = tuple.Args;
										num5 = RunTool(item, item2, TimeSpan.FromMinutes(10.0));
										int num13;
										int num14;
										if (num5 != 0)
										{
											num13 = -1018782583;
											num14 = -1018782583;
										}
										else
										{
											num13 = -136201836;
											num14 = -136201836;
										}
										num3 = num13 ^ ((int)num2 * -1816672982);
										continue;
									}
									case 7u:
										flag = true;
										num3 = 1275815038;
										continue;
									case 6u:
										current = enumerator.Current;
										num3 = 1573547082;
										continue;
									case 4u:
										num3 = 1809737207;
										continue;
									case 3u:
										flag = false;
										num3 = 1275815038;
										continue;
									case 1u:
									{
										int num6;
										int num7;
										if (value == 1)
										{
											num6 = 2004224095;
											num7 = 2004224095;
										}
										else
										{
											num6 = 1170017841;
											num7 = 1170017841;
										}
										num3 = num6 ^ (int)(num2 * 1631142236);
										continue;
									}
									case 0u:
										log(T(pcCheckSpec, _003CModule_003E.smethod_2<string>(-57574019)).Replace(_003CModule_003E.smethod_6<string>(1440047183), current.Name));
										num3 = 118741363;
										continue;
									default:
										goto end_IL_0220;
									case 2u:
										break;
									case 5u:
										throw new TacException(T(pcCheckSpec, _003CModule_003E.smethod_6<string>(-976186170)).Replace(_003CModule_003E.smethod_6<string>(1440047183), current.Name).Replace(_003CModule_003E.smethod_4<string>(1596915614), num5.ToString()));
									case 12u:
										goto end_IL_0220;
									}
									goto IL_027a;
									continue;
									end_IL_0220:
									break;
								}
								break;
							}
						}
						if (!string.Equals(ReadBoot(pcCheckSpec), _003CModule_003E.smethod_6<string>(619248596), StringComparison.OrdinalIgnoreCase))
						{
							goto IL_035d;
						}
						goto IL_0562;
					}
					IL_035d:
					num15 = 464796844;
					goto IL_0507;
					IL_0562:
					undoRecord = LoadUndo();
					undoRecord.Features.Clear();
					undoRecord.Boot = null;
					undoRecord.BitLockerPause = null;
					SaveUndo(undoRecord);
					num15 = 1431297337;
					goto IL_0507;
					IL_0507:
					while (true)
					{
						switch ((num2 = (uint)(num15 ^ 0x487E6BB7)) % 18)
						{
						case 17u:
						{
							int num25;
							int num26;
							if (num16 == 0)
							{
								num25 = 1832532857;
								num26 = 1832532857;
							}
							else
							{
								num25 = 1016520979;
								num26 = 1016520979;
							}
							num15 = num25 ^ ((int)num2 * -824613154);
							continue;
						}
						case 16u:
						{
							int num19;
							int num20;
							if (HypervisorRunning())
							{
								num19 = -607118895;
								num20 = -607118895;
							}
							else
							{
								num19 = -1606626544;
								num20 = -1606626544;
							}
							num15 = num19 ^ (int)(num2 * 275717648);
							continue;
						}
						case 14u:
							flag2 = true;
							num15 = 1523195282;
							continue;
						case 13u:
							break;
						case 12u:
						{
							int num21;
							int num22;
							if (RunTool(item5, item6, TimeSpan.FromMinutes(1.0)) != 0)
							{
								num21 = 130153125;
								num22 = 130153125;
							}
							else
							{
								num21 = 790005968;
								num22 = 790005968;
							}
							num15 = num21 ^ ((int)num2 * -613930877);
							continue;
						}
						case 11u:
						{
							int num23;
							int num24;
							if (!flag2)
							{
								num23 = -1152619697;
								num24 = -1152619697;
							}
							else
							{
								num23 = -1512913422;
								num24 = -1512913422;
							}
							num15 = num23 ^ (int)(num2 * 932438178);
							continue;
						}
						case 10u:
						{
							(string Exe, string Args) tuple3 = Step(recipe.BitLockerPause, "");
							item5 = tuple3.Exe;
							item6 = tuple3.Args;
							num15 = ((int)num2 * -50245549) ^ 0x7DCC869;
							continue;
						}
						case 9u:
						{
							int num17;
							int num18;
							if (!BitLockerOn(recipe.BitLockerScope, recipe.BitLockerQuery))
							{
								num17 = 1082276057;
								num18 = 1082276057;
							}
							else
							{
								num17 = 715446783;
								num18 = 715446783;
							}
							num15 = num17 ^ ((int)num2 * -1804585405);
							continue;
						}
						case 7u:
							MarkRestart();
							num15 = 1184431729;
							continue;
						case 6u:
							text = T(pcCheckSpec, _003CModule_003E.smethod_3<string>(1478668643));
							TacLog.Write(_003CModule_003E.smethod_3<string>(2111017743) + text);
							num15 = 1838588331;
							continue;
						case 4u:
							log(text);
							num15 = (int)(num2 * 134059695) ^ -1160552570;
							continue;
						case 3u:
						{
							(string Exe, string Args) tuple2 = Step(pcCheckSpec.ClearCommand, "");
							string item3 = tuple2.Exe;
							string item4 = tuple2.Args;
							num16 = RunTool(item3, item4, TimeSpan.FromMinutes(1.0));
							num15 = 1450212560;
							continue;
						}
						case 1u:
							log(T(pcCheckSpec, _003CModule_003E.smethod_5<string>(1143905239)));
							num15 = 885658533;
							continue;
						case 0u:
							EngineChoice = TacEngineChoice.Stable;
							num15 = (int)((num2 * 1817254485) ^ 0x4E06DDC0);
							continue;
						case 5u:
							goto IL_0562;
						case 2u:
							throw new TacException(T(pcCheckSpec, _003CModule_003E.smethod_6<string>(907575757)).Replace(_003CModule_003E.smethod_4<string>(1596915614), num16.ToString()));
						case 8u:
							throw new TacException(T(pcCheckSpec, _003CModule_003E.smethod_2<string>(826029517)));
						default:
							return text;
						}
						break;
					}
					goto IL_035d;
				}
				break;
				IL_004d:
				flag2 = false;
				num = ((int)num2 * -1612754467) ^ -1999904216;
			}
		}
	}

	public static string UseFastEngine(TacEnvironment? env, Action<string> log)
	{
		return UseFastEngine(env, CloudRecipes.PcCheck(), log);
	}

	internal static string UseFastEngine(TacEnvironment? env, PcRecipe recipe, Action<string> log)
	{
		PcCheckSpec s = recipe.Items.FirstOrDefault((PcCheckSpec i) => i.Kind == _003CModule_003E.smethod_4<string>(2042938423)) ?? throw new TacException(_003CModule_003E.smethod_3<string>(1696235890));
		string text = default;
		while (true)
		{
			int num = 827313171;
			while (true)
			{
				PcCheckSpec pcCheckSpec;
				uint num2;
				int num5;
				switch ((num2 = (uint)(num ^ 0x137FEAF8)) % 3)
				{
				case 1u:
					goto IL_004c;
				case 0u:
					break;
				default:
					{
						using (List<PcItem>.Enumerator enumerator = Check(env, recipe, TacEngineChoice.Fast).Fixable.Where((PcItem i) => i.Id != s.Id).ToList().GetEnumerator())
						{
							while (true)
							{
								IL_0122:
								int num3;
								int num4;
								if (enumerator.MoveNext())
								{
									num3 = 832533609;
									num4 = 832533609;
								}
								else
								{
									num3 = 2067393215;
									num4 = 2067393215;
								}
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ 0x137FEAF8)) % 4)
									{
									case 1u:
										FixItem(enumerator.Current.Id, env, recipe, log);
										num3 = 578360490;
										continue;
									case 0u:
										num3 = 832533609;
										continue;
									default:
										goto end_IL_00f4;
									case 2u:
										break;
									case 3u:
										goto end_IL_00f4;
									}
									goto IL_0122;
									continue;
									end_IL_00f4:
									break;
								}
								break;
							}
						}
						pcCheckSpec = recipe.Items.FirstOrDefault((PcCheckSpec i) => i.Kind == _003CModule_003E.smethod_2<string>(2072400394));
						if (pcCheckSpec != null)
						{
							goto IL_01bd;
						}
						goto IL_01e8;
					}
					IL_01c2:
					while (true)
					{
						switch ((num2 = (uint)(num5 ^ 0x137FEAF8)) % 5)
						{
						case 4u:
							break;
						case 1u:
							FixItem(pcCheckSpec.Id, env, recipe, log);
							num5 = ((int)num2 * -560393076) ^ -254924789;
							continue;
						case 0u:
							goto end_IL_01c2;
						case 3u:
							goto IL_01e8;
						default:
							return text;
						}
						int num6;
						if (string.Equals(ReadBoot(pcCheckSpec), _003CModule_003E.smethod_3<string>(1306272661), StringComparison.OrdinalIgnoreCase))
						{
							num5 = 1169441879;
							num6 = 1169441879;
						}
						else
						{
							num5 = 281950597;
							num6 = 281950597;
						}
						continue;
						end_IL_01c2:
						break;
					}
					goto IL_01bd;
					IL_01bd:
					num5 = 1444994628;
					goto IL_01c2;
					IL_01e8:
					MarkRestart();
					text = T(s, _003CModule_003E.smethod_2<string>(1709633053));
					TacLog.Write(_003CModule_003E.smethod_4<string>(682752906) + text);
					log(text);
					num5 = 955556511;
					goto IL_01c2;
				}
				break;
				IL_004c:
				EngineChoice = TacEngineChoice.Fast;
				num = ((int)num2 * -1209623304) ^ 0x58A2238E;
			}
		}
	}

	private static UndoRecord LoadUndo()
	{
		UndoRecord result = default;
		try
		{
			if (!File.Exists(UndoFile))
			{
				goto IL_0027;
			}
			object obj = JsonSerializer.Deserialize<UndoRecord>(File.ReadAllText(UndoFile)) ?? new UndoRecord();
			goto IL_004c;
			IL_0047:
			obj = new UndoRecord();
			goto IL_004c;
			IL_0027:
			int num = 997426118;
			goto IL_002c;
			IL_004c:
			result = (UndoRecord)obj;
			num = 605008590;
			goto IL_002c;
			IL_002c:
			switch ((uint)(num ^ 0x4CF6DB09) % 3u)
			{
			case 2u:
				break;
			default:
				goto end_IL_0000;
			case 1u:
				goto IL_0047;
			case 0u:
				goto end_IL_0000;
			}
			goto IL_0027;
			end_IL_0000:;
		}
		catch
		{
			result = new UndoRecord();
		}
		return result;
	}

	private static void SaveUndo(UndoRecord u)
	{
		Directory.CreateDirectory(Dir);
		while (true)
		{
			int num = -322582817;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -699596786)) % 3)
				{
				case 1u:
					goto IL_000d;
				default:
					return;
				case 2u:
					break;
				case 0u:
					return;
				}
				break;
				IL_000d:
				File.WriteAllText(UndoFile, JsonSerializer.Serialize(u, new JsonSerializerOptions
				{
					WriteIndented = true
				}));
				num = ((int)num2 * -1912779249) ^ 0x4721DD15;
			}
		}
	}

	public static string FixItem(string id, TacEnvironment? env, Action<string> log)
	{
		return FixItem(id, env, CloudRecipes.PcCheck(), log);
	}

	internal static string FixItem(string id, TacEnvironment? env, PcRecipe recipe, Action<string> log)
	{
		string id2 = default;
		UndoRecord undoRecord = default;
		string kind = default;
		PcCheckSpec pcCheckSpec = default;
		_003C_003Ec__DisplayClass52_2 obj2 = default;
		string item3 = default;
		string item4 = default;
		int num13 = default;
		bool flag = default;
		string item = default;
		string item2 = default;
		int? old = default;
		PcRegWrite w = default;
		string text = default;
		string text2 = default;
		string item6 = default;
		string item7 = default;
		string item8 = default;
		(string, string) tuple3 = default;
		string item9 = default;
		string item10 = default;
		string item5 = default;
		int num22 = default;
		while (true)
		{
			int num = 1817021426;
			while (true)
			{
				int num9;
				int num10;
				int num20;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x5DC576F9)) % 12)
				{
				case 11u:
					id2 = id;
					num = (int)(num2 * 839015586) ^ -1768194677;
					continue;
				case 10u:
					undoRecord = LoadUndo();
					kind = pcCheckSpec.Kind;
					num = ((int)num2 * -1830579687) ^ -1107123345;
					continue;
				case 8u:
				{
					PcCheckSpec? pcCheckSpec2 = recipe.Items.FirstOrDefault((PcCheckSpec i) => i.Id == id2);
					if (pcCheckSpec2 != null)
					{
						pcCheckSpec = pcCheckSpec2;
						num = 1550595251;
						continue;
					}
					throw new TacException(_003CModule_003E.smethod_6<string>(1450103151));
				}
				case 7u:
				{
					int num21;
					if (kind == _003CModule_003E.smethod_4<string>(-1566406842))
					{
						num = 1282466192;
						num21 = 1282466192;
					}
					else
					{
						num = 950730331;
						num21 = 950730331;
					}
					continue;
				}
				case 6u:
				{
					if (!(kind == _003CModule_003E.smethod_2<string>(1617345265)))
					{
						num = 302510463;
						continue;
					}
					using (List<PcNamed>.Enumerator enumerator2 = EnabledFeatures(pcCheckSpec).GetEnumerator())
					{
						while (true)
						{
							IL_06ea:
							int num11;
							int num12;
							if (!enumerator2.MoveNext())
							{
								num11 = 395876707;
								num12 = 395876707;
							}
							else
							{
								num11 = 1266048391;
								num12 = 1266048391;
							}
							while (true)
							{
								switch ((num2 = (uint)(num11 ^ 0x5DC576F9)) % 17)
								{
								case 15u:
									num11 = (int)(num2 * 327292988) ^ -29066901;
									continue;
								case 14u:
								{
									int num16;
									if (!undoRecord.Features.Any(obj2._003CFixItem_003Eb__2))
									{
										num11 = 1699474410;
										num16 = 1699474410;
									}
									else
									{
										num11 = 707742091;
										num16 = 707742091;
									}
									continue;
								}
								case 13u:
									obj2 = new _003C_003Ec__DisplayClass52_2();
									num11 = 557731777;
									continue;
								case 12u:
								{
									obj2.n = enumerator2.Current;
									log(T(pcCheckSpec, _003CModule_003E.smethod_4<string>(-568691545)).Replace(_003CModule_003E.smethod_5<string>(-2132533300), obj2.n.Name));
									(string Exe, string Args) tuple2 = Step(pcCheckSpec.Command, obj2.n.Key);
									item3 = tuple2.Exe;
									item4 = tuple2.Args;
									num11 = 1080762286;
									continue;
								}
								case 10u:
								{
									int num17;
									int num18;
									if (num13 == 0)
									{
										num17 = 1742939510;
										num18 = 1742939510;
									}
									else
									{
										num17 = 962282177;
										num18 = 962282177;
									}
									num11 = num17 ^ ((int)num2 * -1376212754);
									continue;
								}
								case 9u:
									flag = false;
									num11 = 120047755;
									continue;
								case 8u:
								{
									int num19;
									if (!flag)
									{
										num11 = 809208939;
										num19 = 809208939;
									}
									else
									{
										num11 = 872806736;
										num19 = 872806736;
									}
									continue;
								}
								case 6u:
									num11 = 1266048391;
									continue;
								case 5u:
									undoRecord.Features.Add(new StepBack
									{
										Key = obj2.n.Key,
										Exe = item,
										Args = item2,
										Say = T(pcCheckSpec, _003CModule_003E.smethod_2<string>(1879313070)).Replace(_003CModule_003E.smethod_2<string>(-1123625194), obj2.n.Name)
									});
									num11 = 707742091;
									continue;
								case 4u:
									num13 = RunTool(item3, item4, TimeSpan.FromMinutes(10.0));
									num11 = (int)(num2 * 723225935) ^ -254339913;
									continue;
								case 3u:
									SaveUndo(undoRecord);
									num11 = 497121814;
									continue;
								case 2u:
									flag = true;
									num11 = 1522463473;
									continue;
								case 1u:
								{
									int num14;
									int num15;
									if (num13 == 3010)
									{
										num14 = 401621650;
										num15 = 401621650;
									}
									else
									{
										num14 = 1010390888;
										num15 = 1010390888;
									}
									num11 = num14 ^ (int)(num2 * 19051439);
									continue;
								}
								case 0u:
								{
									(string Exe, string Args) tuple = Step(pcCheckSpec.UndoCommand, obj2.n.Key);
									item = tuple.Exe;
									item2 = tuple.Args;
									num11 = ((int)num2 * -1382930395) ^ -123996609;
									continue;
								}
								default:
									goto end_IL_0684;
								case 7u:
									break;
								case 11u:
									throw new TacException(T(pcCheckSpec, _003CModule_003E.smethod_6<string>(-976186170)).Replace(_003CModule_003E.smethod_2<string>(-1123625194), obj2.n.Name).Replace(_003CModule_003E.smethod_5<string>(1423562926), num13.ToString()));
								case 16u:
									goto end_IL_0684;
								}
								goto IL_06ea;
								continue;
								end_IL_0684:
								break;
							}
							break;
						}
					}
					MarkRestart();
					goto IL_0be2;
				}
				case 3u:
					if (!(kind == _003CModule_003E.smethod_4<string>(-615997112)))
					{
						num = 2134711124;
						continue;
					}
					goto IL_07be;
				case 2u:
					if (!(kind == _003CModule_003E.smethod_3<string>(-1642371575)))
					{
						num = 682824478;
						continue;
					}
					goto IL_0a87;
				case 0u:
				{
					int num8;
					if (kind == _003CModule_003E.smethod_5<string>(-2256557))
					{
						num = 1988864425;
						num8 = 1988864425;
					}
					else
					{
						num = 764404854;
						num8 = 764404854;
					}
					continue;
				}
				case 5u:
					break;
				default:
				{
					using (List<PcRegWrite>.Enumerator enumerator = pcCheckSpec.Writes.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							while (true)
							{
								int num3 = 1169019788;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ 0x5DC576F9)) % 10)
									{
									case 9u:
										old = RegInt(w.Hive, w.Path, w.Name);
										num3 = (int)((num2 * 192762431) ^ 0x44224BCB);
										continue;
									case 8u:
										break;
									case 7u:
										num3 = 615787151;
										continue;
									case 6u:
										undoRecord.Registry.Add(new RegBackup
										{
											Hive = w.Hive,
											Path = w.Path,
											Name = w.Name,
											Old = old
										});
										num3 = ((int)num2 * -1815355296) ^ 0x1A13D571;
										continue;
									case 5u:
										w = enumerator.Current;
										num3 = (int)((num2 * 235450783) ^ 0x5D98F1D5);
										continue;
									case 3u:
										goto IL_0264;
									case 1u:
									{
										int num4;
										int num5;
										if (w.OnlyIf.Count > 0)
										{
											num4 = -1685222477;
											num5 = -1685222477;
										}
										else
										{
											num4 = -35498977;
											num5 = -35498977;
										}
										num3 = num4 ^ ((int)num2 * -1485563308);
										continue;
									}
									case 0u:
										goto IL_02c7;
									case 4u:
										goto end_IL_02f8;
									default:
										goto IL_0341;
									}
									if (!old.HasValue)
									{
										goto end_IL_0333;
									}
									num3 = ((int)num2 * -2096797046) ^ -1512434276;
									continue;
									IL_02c7:
									int num6;
									if (undoRecord.Registry.Any((RegBackup r) => Same(r, w)))
									{
										num3 = 237594481;
										num6 = 237594481;
									}
									else
									{
										num3 = 1562845641;
										num6 = 1562845641;
									}
									continue;
									IL_0264:
									if (!w.OnlyIf.Contains(old.Value))
									{
										goto end_IL_0333;
									}
									num3 = ((int)num2 * -215196524) ^ -1685914249;
									continue;
									end_IL_02f8:
									break;
								}
								continue;
								IL_0341:
								SaveUndo(undoRecord);
								RegistryKey? registryKey = Hive(w.Hive);
								object obj;
								if (registryKey != null)
								{
									obj = registryKey.CreateSubKey(w.Path, writable: true);
									if (obj != null)
									{
										RegistryKey registryKey2 = (RegistryKey)obj;
										try
										{
											registryKey2.SetValue(w.Name, w.Value, RegistryValueKind.DWord);
										}
										finally
										{
											if (registryKey2 != null)
											{
												while (true)
												{
													IL_03d5:
													int num7 = 1979063470;
													while (true)
													{
														switch ((num2 = (uint)(num7 ^ 0x5DC576F9)) % 3)
														{
														case 2u:
															goto IL_03a2;
														default:
															goto end_IL_03b7;
														case 0u:
															break;
														case 1u:
															goto end_IL_03b7;
														}
														goto IL_03d5;
														IL_03a2:
														((IDisposable)registryKey2).Dispose();
														num7 = ((int)num2 * -250438940) ^ 0xC69D982;
														continue;
														end_IL_03b7:
														break;
													}
													break;
												}
											}
										}
										break;
									}
								}
								else
								{
									obj = null;
								}
								throw new TacException(_003CModule_003E.smethod_4<string>(2112361080));
								continue;
								end_IL_0333:
								break;
							}
						}
					}
					MarkRestart();
					num2 = 2008833602u;
					goto IL_0989;
				}
				case 4u:
					return UseStableEngine(recipe, log);
				case 9u:
					goto IL_0c55;
					IL_0c55:
					throw new TacException(_003CModule_003E.smethod_6<string>(1450103151));
					IL_0a87:
					if (undoRecord.Boot != null)
					{
						num9 = 1210423254;
						num10 = 1210423254;
					}
					else
					{
						num9 = 906087089;
						num10 = 906087089;
					}
					goto IL_0b44;
					IL_0989:
					text = T(pcCheckSpec, _003CModule_003E.smethod_4<string>(-474080411));
					TacLog.Write(_003CModule_003E.smethod_6<string>(-619694184) + text);
					num9 = 2064563568;
					goto IL_0b44;
					IL_07be:
					if (env == null)
					{
						num9 = 1528034136;
						num20 = 1528034136;
					}
					else
					{
						num9 = 366414097;
						num20 = 366414097;
					}
					goto IL_0b44;
					IL_0be2:
					num9 = 1072772206;
					goto IL_0b44;
					IL_0b44:
					while (true)
					{
						switch ((num2 = (uint)(num9 ^ 0x5DC576F9)) % 34)
						{
						case 33u:
							log(T(pcCheckSpec, _003CModule_003E.smethod_2<string>(1678870457)));
							num9 = 2066709856;
							continue;
						case 32u:
							break;
						case 31u:
							goto end_IL_0b44;
						case 30u:
						{
							int num29;
							int num30;
							if (text2.Length > 0)
							{
								num29 = -36843779;
								num30 = -36843779;
							}
							else
							{
								num29 = -731744899;
								num30 = -731744899;
							}
							num9 = num29 ^ ((int)num2 * -1255889066);
							continue;
						}
						case 29u:
						{
							(string Exe, string Args) tuple5 = Step(pcCheckSpec.Command, "");
							item6 = tuple5.Exe;
							item7 = tuple5.Args;
							num9 = 256754312;
							continue;
						}
						case 28u:
							item8 = tuple3.Item1;
							num9 = ((int)num2 * -165227099) ^ -2121684763;
							continue;
						case 27u:
							num9 = ((int)num2 * -1484479224) ^ -249752954;
							continue;
						case 25u:
							num9 = (int)(num2 * 63922960) ^ -1654601170;
							continue;
						case 24u:
							TacGpuRouting.EnsureHighPerformance(env, log);
							num9 = 2133909180;
							continue;
						case 23u:
							num9 = (int)(num2 * 1711037364) ^ -1576885574;
							continue;
						case 20u:
							tuple3 = Step(pcCheckSpec.ClearCommand, "");
							num9 = 934775236;
							continue;
						case 19u:
						{
							(string Exe, string Args) tuple6 = Step(recipe.BitLockerPause, "");
							string item11 = tuple6.Exe;
							string item12 = tuple6.Args;
							undoRecord.BitLockerPause = new StepBack
							{
								Exe = item11,
								Args = item12
							};
							num9 = ((int)num2 * -1660070980) ^ -264512440;
							continue;
						}
						case 18u:
							SaveUndo(undoRecord);
							num9 = ((int)num2 * -924815358) ^ -1033147830;
							continue;
						case 17u:
							MarkRestart();
							num9 = 1308161848;
							continue;
						case 16u:
							tuple3 = Step(pcCheckSpec.UndoCommand, text2);
							num9 = 1137089089;
							continue;
						case 15u:
						{
							int num27;
							int num28;
							if (RunTool(item9, item10, TimeSpan.FromMinutes(1.0)) == 0)
							{
								num27 = -1594900792;
								num28 = -1594900792;
							}
							else
							{
								num27 = -1539802211;
								num28 = -1539802211;
							}
							num9 = num27 ^ (int)(num2 * 848937308);
							continue;
						}
						case 13u:
							goto IL_0989;
						case 12u:
							undoRecord.BitLockerQuery = recipe.BitLockerQuery;
							num9 = (int)(num2 * 1360137185) ^ -734019449;
							continue;
						case 11u:
						{
							(string Exe, string Args) tuple4 = Step(recipe.BitLockerPause, "");
							item9 = tuple4.Exe;
							item10 = tuple4.Args;
							num9 = ((int)num2 * -1747524220) ^ 0x7687276C;
							continue;
						}
						case 10u:
						{
							int num25;
							int num26;
							if (text2 == null)
							{
								num25 = -1051980759;
								num26 = -1051980759;
							}
							else
							{
								num25 = -802178987;
								num26 = -802178987;
							}
							num9 = num25 ^ ((int)num2 * -193567711);
							continue;
						}
						case 9u:
							item8 = tuple3.Item1;
							item5 = tuple3.Item2;
							num9 = ((int)num2 * -138100951) ^ 0x6D402D60;
							continue;
						case 7u:
							goto IL_0a58;
						case 6u:
							goto IL_0a87;
						case 5u:
							undoRecord.BitLockerScope = recipe.BitLockerScope;
							num9 = 380311625;
							continue;
						case 4u:
						{
							int num23;
							int num24;
							if (num22 != 0)
							{
								num23 = 1946951465;
								num24 = 1946951465;
							}
							else
							{
								num23 = 617006110;
								num24 = 617006110;
							}
							num9 = num23 ^ (int)(num2 * 1958081470);
							continue;
						}
						case 2u:
							text2 = ReadBoot(pcCheckSpec);
							num9 = ((int)num2 * -661468249) ^ 0x1B60C1E5;
							continue;
						case 1u:
							num22 = RunTool(item6, item7, TimeSpan.FromMinutes(1.0));
							num9 = ((int)num2 * -2019475385) ^ 0x114CAC8E;
							continue;
						case 0u:
							item5 = tuple3.Item2;
							num9 = (int)((num2 * 709521180) ^ 0x5974B4D5);
							continue;
						case 14u:
							goto IL_0be2;
						case 8u:
							throw new TacException(T(pcCheckSpec, _003CModule_003E.smethod_6<string>(-976186170)).Replace(_003CModule_003E.smethod_6<string>(1982574577), num22.ToString()));
						case 21u:
							throw new TacException(T(pcCheckSpec, _003CModule_003E.smethod_4<string>(-1195949464)));
						case 22u:
							throw new TacException(T(pcCheckSpec, _003CModule_003E.smethod_5<string>(-2032431309)));
						case 26u:
							goto IL_0c55;
						default:
							log(text);
							return text;
						}
						undoRecord.Boot = new StepBack
						{
							Exe = item8,
							Args = item5
						};
						int num31;
						if (recipe.BitLockerPause.Length > 0)
						{
							num9 = 1857082974;
							num31 = 1857082974;
						}
						else
						{
							num9 = 1892205548;
							num31 = 1892205548;
						}
						continue;
						IL_0a58:
						int num32;
						if (BitLockerOn(recipe.BitLockerScope, recipe.BitLockerQuery))
						{
							num9 = 339679804;
							num32 = 339679804;
						}
						else
						{
							num9 = 1230978900;
							num32 = 1230978900;
						}
						continue;
						end_IL_0b44:
						break;
					}
					goto IL_07be;
				}
				break;
			}
		}
	}

	private static bool Same(RegBackup r, PcRegWrite w)
	{
		if (r.Hive.Equals(w.Hive, StringComparison.OrdinalIgnoreCase))
		{
			while (true)
			{
				int num = 1989457276;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x7AC5F91D)) % 4)
					{
					case 1u:
					{
						int num3;
						int num4;
						if (r.Path.Equals(w.Path, StringComparison.OrdinalIgnoreCase))
						{
							num3 = -1873999282;
							num4 = -1873999282;
						}
						else
						{
							num3 = -1249739804;
							num4 = -1249739804;
						}
						num = num3 ^ ((int)num2 * -837668525);
						continue;
					}
					case 3u:
						break;
					case 0u:
						return r.Name.Equals(w.Name, StringComparison.OrdinalIgnoreCase);
					default:
						goto end_IL_006a;
					}
					break;
				}
				continue;
				end_IL_006a:
				break;
			}
		}
		return false;
	}

	public static void Undo(Action<string> log)
	{
		UndoRecord undoRecord = LoadUndo();
		using (List<RegBackup>.Enumerator enumerator = undoRecord.Registry.GetEnumerator())
		{
			int valueOrDefault = default;
			int? old = default;
			while (enumerator.MoveNext())
			{
				RegBackup current;
				while (true)
				{
					current = enumerator.Current;
					int num = 2047345873;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0xD2DFFCF)) % 3)
						{
						case 0u:
							num = 1769881005;
							continue;
						case 1u:
							break;
						default:
							goto end_IL_003b;
						}
						break;
					}
					continue;
					end_IL_003b:
					break;
				}
				RegistryKey registryKey = Hive(current.Hive)?.CreateSubKey(current.Path, writable: true);
				try
				{
					if (registryKey == null)
					{
						goto IL_00a5;
					}
					goto IL_0119;
					IL_00a5:
					int num3 = 2020132090;
					goto IL_00d8;
					IL_00d8:
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num3 ^ 0xD2DFFCF)) % 8)
						{
						case 6u:
							registryKey.SetValue(current.Name, valueOrDefault, RegistryValueKind.DWord);
							num3 = (int)((num2 * 1033837087) ^ 0x2E54060A);
							continue;
						case 2u:
							break;
						case 1u:
							valueOrDefault = old.GetValueOrDefault();
							num3 = ((int)num2 * -106375940) ^ 0x2BD64795;
							continue;
						case 0u:
							registryKey.DeleteValue(current.Name, throwOnMissingValue: false);
							num3 = 2011489532;
							continue;
						default:
							goto end_IL_006a;
						case 4u:
							goto IL_0119;
						case 3u:
							goto end_IL_006a;
						case 5u:
							goto end_IL_006a;
						case 7u:
							goto end_IL_006a;
						}
						break;
					}
					goto IL_00a5;
					IL_0119:
					old = current.Old;
					int num4;
					if (!old.HasValue)
					{
						num3 = 801805759;
						num4 = 801805759;
					}
					else
					{
						num3 = 349470646;
						num4 = 349470646;
					}
					goto IL_00d8;
					end_IL_006a:;
				}
				finally
				{
					if (registryKey != null)
					{
						while (true)
						{
							IL_016e:
							int num5 = 2123571815;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num5 ^ 0xD2DFFCF)) % 3)
								{
								case 1u:
									goto IL_013b;
								default:
									goto end_IL_0150;
								case 2u:
									break;
								case 0u:
									goto end_IL_0150;
								}
								goto IL_016e;
								IL_013b:
								((IDisposable)registryKey).Dispose();
								num5 = ((int)num2 * -812770832) ^ -1467147781;
								continue;
								end_IL_0150:
								break;
							}
							break;
						}
					}
				}
			}
		}
		using (List<StepBack>.Enumerator enumerator2 = undoRecord.Features.GetEnumerator())
		{
			StepBack current2 = default;
			while (true)
			{
				IL_026f:
				int num6;
				int num7;
				if (enumerator2.MoveNext())
				{
					num6 = 1781088534;
					num7 = 1781088534;
				}
				else
				{
					num6 = 1000754398;
					num7 = 1000754398;
				}
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num6 ^ 0xD2DFFCF)) % 6)
					{
					case 3u:
						log(current2.Say);
						num6 = (int)(num2 * 1825501010) ^ -453953397;
						continue;
					case 2u:
						num6 = 1781088534;
						continue;
					case 1u:
					{
						current2 = enumerator2.Current;
						int num8;
						if (current2.Say.Length > 0)
						{
							num6 = 2017833370;
							num8 = 2017833370;
						}
						else
						{
							num6 = 67193521;
							num8 = 67193521;
						}
						continue;
					}
					case 0u:
						RunTool(current2.Exe, current2.Args, TimeSpan.FromMinutes(10.0));
						num6 = 835175081;
						continue;
					default:
						goto end_IL_0236;
					case 4u:
						break;
					case 5u:
						goto end_IL_0236;
					}
					goto IL_026f;
					continue;
					end_IL_0236:
					break;
				}
				break;
			}
		}
		StepBack boot = undoRecord.Boot;
		if (boot != null)
		{
			goto IL_035b;
		}
		goto IL_03dc;
		IL_03a5:
		int num9;
		StepBack bitLockerPause = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num9 ^ 0xD2DFFCF)) % 9)
			{
			case 8u:
			{
				int num12;
				int num13;
				if (!BitLockerOn(undoRecord.BitLockerScope, undoRecord.BitLockerQuery))
				{
					num12 = 1874496286;
					num13 = 1874496286;
				}
				else
				{
					num12 = 1793335843;
					num13 = 1793335843;
				}
				num9 = num12 ^ ((int)num2 * -1635072221);
				continue;
			}
			case 7u:
				RunTool(boot.Exe, boot.Args, TimeSpan.FromMinutes(1.0));
				num9 = 1396676929;
				continue;
			case 6u:
				MarkRestart();
				TacLog.Write(_003CModule_003E.smethod_4<string>(969657695));
				num9 = 1357909444;
				continue;
			case 4u:
				RunTool(bitLockerPause.Exe, bitLockerPause.Args, TimeSpan.FromMinutes(1.0));
				num9 = ((int)num2 * -1036126830) ^ -558768953;
				continue;
			case 3u:
				break;
			case 1u:
			{
				bitLockerPause = undoRecord.BitLockerPause;
				int num10;
				int num11;
				if (bitLockerPause != null)
				{
					num10 = -1176580312;
					num11 = -1176580312;
				}
				else
				{
					num10 = -258172973;
					num11 = -258172973;
				}
				num9 = num10 ^ ((int)num2 * -1538286211);
				continue;
			}
			case 0u:
				log(_003CModule_003E.smethod_5<string>(760402238));
				num9 = 1273257275;
				continue;
			default:
				return;
			case 5u:
				goto IL_03dc;
			case 2u:
				return;
			}
			break;
		}
		goto IL_035b;
		IL_03dc:
		File.Delete(UndoFile);
		num9 = 1959852476;
		goto IL_03a5;
		IL_035b:
		num9 = 1262273285;
		goto IL_03a5;
	}

	private static (string Exe, string Args) Step(string template, string name)
	{
		int num = template.IndexOf('|');
		while (true)
		{
			int num2 = -1550504125;
			while (true)
			{
				uint num3;
				int num4;
				switch ((num3 = (uint)(num2 ^ -464976879)) % 4)
				{
				case 2u:
				{
					int num5;
					if (num <= 0)
					{
						num4 = -1131497900;
						num5 = -1131497900;
					}
					else
					{
						num4 = -1691359606;
						num5 = -1691359606;
					}
					goto IL_0025;
				}
				case 0u:
					break;
				case 3u:
					throw new TacException(_003CModule_003E.smethod_5<string>(767285000));
				default:
					return (Exe: template.Substring(0, num).Trim(), Args: template.Substring(num + 1).Replace(_003CModule_003E.smethod_5<string>(757262799), name));
				}
				break;
				IL_0025:
				num2 = num4 ^ ((int)num3 * -675805931);
			}
		}
	}

	private static string? ReadBoot(PcCheckSpec s)
	{
		string result = default;
		try
		{
			(string Exe, string Args) tuple = Step(s.ReadCommand, "");
			string item = tuple.Exe;
			string item2 = tuple.Args;
			Match match = Regex.Match(ReadToolOutput(item, item2), s.ReadPattern, RegexOptions.IgnoreCase);
			while (true)
			{
				IL_00c3:
				int num = 252207807;
				while (true)
				{
					uint num2;
					object obj;
					switch ((num2 = (uint)(num ^ 0x62297CC3)) % 5)
					{
					case 3u:
						obj = null;
						goto IL_003c;
					case 2u:
						if (match.Groups.Count <= 1)
						{
							num = (int)((num2 * 2097285280) ^ 0x77E52CDD);
							continue;
						}
						obj = match.Groups[1].Value;
						goto IL_003c;
					case 1u:
					{
						int num3;
						int num4;
						if (!match.Success)
						{
							num3 = 1511390909;
							num4 = 1511390909;
						}
						else
						{
							num3 = 1497143325;
							num4 = 1497143325;
						}
						num = num3 ^ (int)(num2 * 498586584);
						continue;
					}
					default:
						goto end_IL_009d;
					case 4u:
						break;
					case 0u:
						goto end_IL_009d;
						IL_003c:
						result = (string)obj;
						num = 735287642;
						continue;
					}
					goto IL_00c3;
					continue;
					end_IL_009d:
					break;
				}
				break;
			}
		}
		catch
		{
			result = null;
		}
		return result;
	}

	private static bool BitLockerOn(string scope, string query)
	{
		return BitLockerCheck(scope, query);
	}

	private static string SystemTool(string exe)
	{
		if (exe.Length != 0)
		{
			while (true)
			{
				int num = 1072366190;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x13A20598)) % 7)
					{
					case 4u:
						break;
					case 3u:
						goto IL_0029;
					case 2u:
					{
						int num3;
						int num4;
						if (!(exe != Path.GetFileName(exe)))
						{
							num3 = 1591589623;
							num4 = 1591589623;
						}
						else
						{
							num3 = 1630605456;
							num4 = 1630605456;
						}
						num = num3 ^ ((int)num2 * -558594098);
						continue;
					}
					case 1u:
						goto IL_0078;
					case 5u:
						goto end_IL_00a2;
					default:
						goto IL_00d6;
					case 6u:
						goto end_IL_00cf;
					}
					if (!Environment.Is64BitOperatingSystem)
					{
						num = (int)(num2 * 1868558530) ^ -286552236;
						continue;
					}
					string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), _003CModule_003E.smethod_2<string>(-2081521544));
					goto IL_00f3;
					IL_00d6:
					path = Environment.SystemDirectory;
					goto IL_00f3;
					IL_0078:
					int num5;
					if (!exe.EndsWith(_003CModule_003E.smethod_4<string>(356529708), StringComparison.OrdinalIgnoreCase))
					{
						num = 1943941476;
						num5 = 1943941476;
					}
					else
					{
						num = 1883144149;
						num5 = 1883144149;
					}
					continue;
					IL_0029:
					int num6;
					if (Environment.Is64BitProcess)
					{
						num = 914274498;
						num6 = 914274498;
					}
					else
					{
						num = 1904383539;
						num6 = 1904383539;
					}
					continue;
					IL_00f3:
					string text = Path.Combine(path, exe);
					if (!File.Exists(text))
					{
						throw new TacException(_003CModule_003E.smethod_3<string>(1841753131) + exe + _003CModule_003E.smethod_2<string>(507763872));
					}
					return text;
					continue;
					end_IL_00a2:
					break;
				}
				continue;
				end_IL_00cf:
				break;
			}
		}
		throw new TacException(_003CModule_003E.smethod_2<string>(-1685863670));
	}

	private static int Run(string exe, string args, TimeSpan timeout)
	{
		Process process = Process.Start(new ProcessStartInfo(SystemTool(exe), args)
		{
			UseShellExecute = false,
			CreateNoWindow = true
		}) ?? throw new TacException(exe + _003CModule_003E.smethod_6<string>(-97278726));
		int exitCode;
		try
		{
			if (!process.WaitForExit((int)timeout.TotalMilliseconds))
			{
				try
				{
					process.Kill();
				}
				catch
				{
				}
				throw new TacException(exe + _003CModule_003E.smethod_6<string>(168956987));
			}
			while (true)
			{
				IL_008d:
				exitCode = process.ExitCode;
				int num = -1926306940;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -387069071)) % 3)
					{
					case 0u:
						goto IL_006b;
					default:
						goto end_IL_0070;
					case 1u:
						break;
					case 2u:
						goto end_IL_0070;
					}
					goto IL_008d;
					IL_006b:
					num = -415452583;
					continue;
					end_IL_0070:
					break;
				}
				break;
			}
		}
		finally
		{
			if (process != null)
			{
				while (true)
				{
					IL_00d2:
					int num3 = -1613199382;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num3 ^ -387069071)) % 3)
						{
						case 1u:
							goto IL_00a2;
						default:
							goto end_IL_00b5;
						case 2u:
							break;
						case 0u:
							goto end_IL_00b5;
						}
						goto IL_00d2;
						IL_00a2:
						((IDisposable)process).Dispose();
						num3 = ((int)num2 * -1824331619) ^ -1299341113;
						continue;
						end_IL_00b5:
						break;
					}
					break;
				}
			}
		}
		return exitCode;
	}

	static TacPcCheck()
	{
		while (true)
		{
			int num = 751819694;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x61D64FA2)) % 3)
				{
				case 1u:
					goto IL_002c;
				case 0u:
					break;
				default:
					ReadToolOutput = (string exe, string args) =>
					{
						Process process = Process.Start(new ProcessStartInfo(SystemTool(exe), args)
						{
							RedirectStandardOutput = true,
							UseShellExecute = false,
							CreateNoWindow = true
						});
						try
						{
							string result = process.StandardOutput.ReadToEnd();
							process.WaitForExit(10000);
							return result;
						}
						finally
						{
							if (process != null)
							{
								while (true)
								{
									IL_0076:
									int num3 = -116452426;
									while (true)
									{
										uint num4;
										switch ((num4 = (uint)(num3 ^ -1787438645)) % 3)
										{
										case 2u:
											goto IL_0046;
										default:
											goto end_IL_0059;
										case 0u:
											break;
										case 1u:
											goto end_IL_0059;
										}
										goto IL_0076;
										IL_0046:
										((IDisposable)process).Dispose();
										num3 = ((int)num4 * -985790043) ^ -960462784;
										continue;
										end_IL_0059:
										break;
									}
									break;
								}
							}
						}
					};
					return;
				}
				break;
				IL_002c:
				BitLockerCheck = (string scope, string query) =>
				{
					if (scope.Length != 0)
					{
						bool result = default;
						ManagementStatus errorCode = default;
						while (true)
						{
							int num3 = 107958355;
							while (true)
							{
								uint num4;
								switch ((num4 = (uint)(num3 ^ 0x15F42462)) % 4)
								{
								case 1u:
								{
									int num5;
									int num6;
									if (query.Length != 0)
									{
										num5 = 412503669;
										num6 = 412503669;
									}
									else
									{
										num5 = 733984811;
										num6 = 733984811;
									}
									num3 = num5 ^ (int)(num4 * 2021212113);
									continue;
								}
								case 3u:
									break;
								default:
									goto IL_005f;
								case 0u:
									goto end_IL_0057;
								}
								break;
							}
							continue;
							IL_01f2:
							return result;
							IL_005f:
							try
							{
								ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(scope, query);
								try
								{
									ManagementObjectCollection.ManagementObjectEnumerator enumerator = managementObjectSearcher.Get().GetEnumerator();
									try
									{
										if (enumerator.MoveNext())
										{
											ManagementObject managementObject = (ManagementObject)enumerator.Current;
											ManagementObject managementObject2 = managementObject;
											try
											{
												result = Convert.ToInt32(managementObject[_003CModule_003E.smethod_5<string>(-258126519)] ?? ((object)0)) != 0;
											}
											finally
											{
												if (managementObject2 != null)
												{
													while (true)
													{
														IL_00e9:
														int num7 = 1058718321;
														while (true)
														{
															uint num4;
															switch ((num4 = (uint)(num7 ^ 0x15F42462)) % 3)
															{
															case 1u:
																goto IL_00b7;
															default:
																goto end_IL_00cb;
															case 2u:
																break;
															case 0u:
																goto end_IL_00cb;
															}
															goto IL_00e9;
															IL_00b7:
															((IDisposable)managementObject2).Dispose();
															num7 = (int)((num4 * 1036095808) ^ 0x71D47969);
															continue;
															end_IL_00cb:
															break;
														}
														break;
													}
												}
											}
											goto IL_01f2;
										}
									}
									finally
									{
										if (enumerator != null)
										{
											while (true)
											{
												IL_012a:
												int num8 = 574485754;
												while (true)
												{
													uint num4;
													switch ((num4 = (uint)(num8 ^ 0x15F42462)) % 3)
													{
													case 1u:
														goto IL_00f8;
													default:
														goto end_IL_010c;
													case 0u:
														break;
													case 2u:
														goto end_IL_010c;
													}
													goto IL_012a;
													IL_00f8:
													((IDisposable)enumerator).Dispose();
													num8 = ((int)num4 * -236610497) ^ 0x2FD61AA6;
													continue;
													end_IL_010c:
													break;
												}
												break;
											}
										}
									}
								}
								finally
								{
									if (managementObjectSearcher != null)
									{
										while (true)
										{
											IL_016b:
											int num9 = 946759253;
											while (true)
											{
												uint num4;
												switch ((num4 = (uint)(num9 ^ 0x15F42462)) % 3)
												{
												case 2u:
													goto IL_0139;
												default:
													goto end_IL_014d;
												case 0u:
													break;
												case 1u:
													goto end_IL_014d;
												}
												goto IL_016b;
												IL_0139:
												((IDisposable)managementObjectSearcher).Dispose();
												num9 = ((int)num4 * -1906411269) ^ -1010992458;
												continue;
												end_IL_014d:
												break;
											}
											break;
										}
									}
								}
							}
							catch (ManagementException ex) when (((Func<bool>)delegate
							{
								// Could not convert BlockContainer to single expression
								errorCode = ex.ErrorCode;
								return (errorCode == ManagementStatus.InvalidNamespace || errorCode == ManagementStatus.InvalidClass) ? true : false;
							}).Invoke())
							{
								while (true)
								{
									IL_01e1:
									int num10 = 2018985452;
									while (true)
									{
										uint num4;
										switch ((num4 = (uint)(num10 ^ 0x15F42462)) % 3)
										{
										case 1u:
											goto IL_01b2;
										case 2u:
											break;
										default:
											goto end_IL_01c3;
										}
										goto IL_01e1;
										IL_01b2:
										result = false;
										num10 = ((int)num4 * -458248483) ^ -1361785806;
										continue;
										end_IL_01c3:
										break;
									}
									break;
								}
								goto IL_01f2;
							}
							catch
							{
								result = true;
								goto IL_01f2;
							}
							return false;
							continue;
							end_IL_0057:
							break;
						}
					}
					return true;
				};
				RunTool = Run;
				num = ((int)num2 * -1145227852) ^ -1222285722;
			}
		}
	}
}
