using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace PanelLoop.Core.Tac;

public static class TacVmHealth
{
	public sealed record StartupScreen(bool Showing, int Progress, TimeSpan AtThisProgress)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_003CModule_003E.smethod_2<string>(70148774));
			while (true)
			{
				int num = 1866030298;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x162C7623)) % 6)
					{
					case 5u:
						stringBuilder.Append(' ');
						num = (int)((num2 * 163786894) ^ 0x184A35D3);
						continue;
					case 3u:
					{
						int num3;
						int num4;
						if (PrintMembers(stringBuilder))
						{
							num3 = -740034185;
							num4 = -740034185;
						}
						else
						{
							num3 = -462621204;
							num4 = -462621204;
						}
						num = num3 ^ (int)(num2 * 1604553763);
						continue;
					}
					case 1u:
						stringBuilder.Append(_003CModule_003E.smethod_4<string>(416730445));
						num = 1311899040;
						continue;
					case 0u:
						stringBuilder.Append('}');
						num = 2003922963;
						continue;
					case 2u:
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
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(_003CModule_003E.smethod_5<string>(1294118235));
			while (true)
			{
				int num = -1721125046;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -389999723)) % 4)
					{
					case 3u:
						builder.Append(Showing.ToString());
						num = (int)((num2 * 1578623338) ^ 0x3E05560A);
						continue;
					case 1u:
						builder.Append(_003CModule_003E.smethod_6<string>(-1749011072));
						builder.Append(Progress.ToString());
						builder.Append(_003CModule_003E.smethod_4<string>(738647494));
						num = -1697966625;
						continue;
					case 0u:
						break;
					default:
						builder.Append(AtThisProgress.ToString());
						return true;
					}
					break;
				}
			}
		}

		[CompilerGenerated]
		public bool Equals(StartupScreen? other)
		{
			if ((object)this != other)
			{
				while (true)
				{
					int num = 1394658387;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x7926FDB4)) % 8)
						{
						case 7u:
						{
							int num7;
							int num8;
							if ((object)other != null)
							{
								num7 = 1576947020;
								num8 = 1576947020;
							}
							else
							{
								num7 = 1722464400;
								num8 = 1722464400;
							}
							num = num7 ^ ((int)num2 * -966431473);
							continue;
						}
						case 6u:
						{
							int num5;
							int num6;
							if (!EqualityComparer<bool>.Default.Equals(Showing__BackingField, other.Showing__BackingField))
							{
								num5 = 505273595;
								num6 = 505273595;
							}
							else
							{
								num5 = 1333423868;
								num6 = 1333423868;
							}
							num = num5 ^ ((int)num2 * -1085544957);
							continue;
						}
						case 2u:
						{
							int num9;
							int num10;
							if (!EqualityComparer<int>.Default.Equals(Progress__BackingField, other.Progress__BackingField))
							{
								num9 = 2143466647;
								num10 = 2143466647;
							}
							else
							{
								num9 = 116010258;
								num10 = 116010258;
							}
							num = num9 ^ ((int)num2 * -72281685);
							continue;
						}
						case 1u:
						{
							int num3;
							int num4;
							if (EqualityContract == other.EqualityContract)
							{
								num3 = 1130775719;
								num4 = 1130775719;
							}
							else
							{
								num3 = 1790908924;
								num4 = 1790908924;
							}
							num = num3 ^ ((int)num2 * -1404685131);
							continue;
						}
						case 3u:
							break;
						case 0u:
							return EqualityComparer<TimeSpan>.Default.Equals(AtThisProgress__BackingField, other.AtThisProgress__BackingField);
						case 5u:
							return false;
						default:
							goto end_IL_0108;
						}
						break;
					}
					continue;
					end_IL_0108:
					break;
				}
			}
			return true;
		}

		[CompilerGenerated]
		private StartupScreen(StartupScreen original)
		{
			while (true)
			{
				int num = 1796179771;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x70CEC93E)) % 5)
					{
					case 3u:
						Showing__BackingField = original.Showing__BackingField;
						num = ((int)num2 * -551031246) ^ 0x55E08E02;
						continue;
					case 2u:
						AtThisProgress__BackingField = original.AtThisProgress__BackingField;
						num = (int)(num2 * 1760651281) ^ -441415618;
						continue;
					case 1u:
						Progress__BackingField = original.Progress__BackingField;
						num = (int)(num2 * 1844932113) ^ -815824593;
						continue;
					default:
						return;
					case 0u:
						break;
					case 4u:
						return;
					}
					break;
				}
			}
		}

		[CompilerGenerated]
		public void Deconstruct(out bool Showing, out int Progress, out TimeSpan AtThisProgress)
		{
			Showing = this.Showing;
			Progress = this.Progress;
			while (true)
			{
				int num = -1487320337;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1564626617)) % 3)
					{
					case 1u:
						goto IL_0012;
					default:
						return;
					case 2u:
						break;
					case 0u:
						return;
					}
					break;
					IL_0012:
					AtThisProgress = this.AtThisProgress;
					num = (int)((num2 * 1507717703) ^ 0x6860FDF7);
				}
			}
		}
	}

	private const string UiProcess = "GameLoopEmulator";

	private const string VmProcess = "GLABoxHeadless";

	private const string HyperVProcess = "GameLoopVm";

	private const string ManagerProcess = "GLABoxManage";

	private const string ComService = "GLABoxSVC";

	private static readonly TimeSpan DiskQuiet = TimeSpan.FromMinutes(2.0);

	private const int CpuSampleMs = 700;

	public static readonly TimeSpan BootHangAfter = TimeSpan.FromSeconds(60.0);

	private static readonly TimeSpan StartupGrace;

	public static readonly TimeSpan ProgressStall;

	public static TacVmReport Check(TacEnvironment env)
	{
		int[] array = PidsOf(_003CModule_003E.smethod_4<string>(-926253753));
		bool flag = TacEnvironment.AnyProcess(_003CModule_003E.smethod_2<string>(1471859052));
		List<StuckProcess> list = default;
		List<StuckProcess> list2 = default;
		TimeSpan? timeSpan = default;
		TacVmReport tacVmReport = default;
		bool flag2 = default;
		TimeSpan sinceWrite = default;
		TimeSpan valueOrDefault = default;
		List<StuckProcess> list3 = default;
		while (true)
		{
			int num = -908877177;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -647537120)) % 47)
				{
				case 46u:
					list.AddRange(Named(PidsOf(_003CModule_003E.smethod_4<string>(-122066873)), _003CModule_003E.smethod_6<string>(-477920876)));
					num = -2019751029;
					continue;
				case 45u:
					list2 = Named(array, _003CModule_003E.smethod_3<string>(1802465078));
					num = -106244038;
					continue;
				case 44u:
				{
					int num18;
					if (flag)
					{
						num = -1258910928;
						num18 = -1258910928;
					}
					else
					{
						num = -1538802596;
						num18 = -1538802596;
					}
					continue;
				}
				case 42u:
				{
					int num7;
					int num8;
					if (!timeSpan.HasValue)
					{
						num7 = -1042670806;
						num8 = -1042670806;
					}
					else
					{
						num7 = -1399155158;
						num8 = -1399155158;
					}
					num = num7 ^ (int)(num2 * 1244321536);
					continue;
				}
				case 40u:
					tacVmReport.StuckPids = list2.Select((StuckProcess p) => p.Pid).ToArray();
					num = -694872520;
					continue;
				case 39u:
					list.AddRange(Named(PidsOf(_003CModule_003E.smethod_6<string>(-1547891712)), _003CModule_003E.smethod_5<string>(452005735)));
					list.AddRange(Named(PidsOf(_003CModule_003E.smethod_5<string>(-1366735066)), _003CModule_003E.smethod_6<string>(-1228327687)));
					num = -1973056158;
					continue;
				case 38u:
				{
					TacVmReport tacVmReport2 = tacVmReport;
					string[] array2 = new string[3];
					StartupScreen startupScreen = Startup(env);
					string text;
					if ((object)startupScreen != null && startupScreen.Showing && startupScreen.AtThisProgress >= ProgressStall)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(91, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-1418066997));
						defaultInterpolatedStringHandler.AppendFormatted(startupScreen.Progress);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(613639979));
						defaultInterpolatedStringHandler.AppendFormatted(Describe(startupScreen.AtThisProgress));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-49572829));
						text = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(55, 2);
						defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(-433490974));
						defaultInterpolatedStringHandler2.AppendFormatted(Describe(DateTime.Now - OldestStart(array)));
						defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(-802887266));
						defaultInterpolatedStringHandler2.AppendFormatted(StartupGrace.TotalMinutes, _003CModule_003E.smethod_5<string>(279936685));
						defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(1204642329));
						text = defaultInterpolatedStringHandler2.ToStringAndClear();
					}
					array2[0] = text;
					array2[1] = _003CModule_003E.smethod_4<string>(215214870);
					array2[2] = _003CModule_003E.smethod_2<string>(2085584551);
					tacVmReport2.Evidence = array2;
					num = -1526219376;
					continue;
				}
				case 37u:
					tacVmReport.State = TacVmState.Stuck;
					tacVmReport.SafeToClear = true;
					num = (int)(num2 * 1086665647) ^ -1209532136;
					continue;
				case 36u:
					flag2 = PidsOf(_003CModule_003E.smethod_6<string>(-1199149539)).Length != 0;
					num = -451288926;
					continue;
				case 35u:
				{
					int num13;
					int num14;
					if (flag)
					{
						num13 = 1410105787;
						num14 = 1410105787;
					}
					else
					{
						num13 = 348161934;
						num14 = 348161934;
					}
					num = num13 ^ (int)(num2 * 1671179328);
					continue;
				}
				case 33u:
					tacVmReport.Detail = _003CModule_003E.smethod_5<string>(279332801);
					num = -1201172859;
					continue;
				case 31u:
				{
					int num24;
					if (!flag)
					{
						num = -865089085;
						num24 = -865089085;
					}
					else
					{
						num = -344148484;
						num24 = -344148484;
					}
					continue;
				}
				case 29u:
					tacVmReport.Evidence = new string[3]
					{
						_003CModule_003E.smethod_2<string>(-1367181490),
						_003CModule_003E.smethod_5<string>(1694526199) + Describe(sinceWrite) + _003CModule_003E.smethod_5<string>(668390777),
						_003CModule_003E.smethod_2<string>(-881363765)
					};
					tacVmReport.Headline = _003CModule_003E.smethod_2<string>(-637390934);
					num = -1832702379;
					continue;
				case 28u:
				{
					int num19;
					int num20;
					if (array.Length != 0)
					{
						num19 = -1852124615;
						num20 = -1852124615;
					}
					else
					{
						num19 = -1546355190;
						num20 = -1546355190;
					}
					num = num19 ^ ((int)num2 * -1424678768);
					continue;
				}
				case 26u:
					tacVmReport.StuckPids = list.Select((StuckProcess p) => p.Pid).ToArray();
					num = -958092578;
					continue;
				case 25u:
					tacVmReport.Detail = _003CModule_003E.smethod_5<string>(-1195269900) + Describe(sinceWrite) + _003CModule_003E.smethod_2<string>(459422837);
					num = -759048206;
					continue;
				case 24u:
				{
					int num9;
					int num10;
					if (!StalledOnStartup(env, array))
					{
						num9 = 1520490819;
						num10 = 1520490819;
					}
					else
					{
						num9 = 789559371;
						num10 = 789559371;
					}
					num = num9 ^ ((int)num2 * -1930692192);
					continue;
				}
				case 22u:
				{
					int num3;
					int num4;
					if (array.Length == 0)
					{
						num3 = -547017363;
						num4 = -547017363;
					}
					else
					{
						num3 = -896061713;
						num4 = -896061713;
					}
					num = num3 ^ ((int)num2 * -1299878390);
					continue;
				}
				case 21u:
					tacVmReport.SafeToClear = true;
					num = (int)(num2 * 1010555729) ^ -210690447;
					continue;
				case 19u:
					list2.AddRange(Named(PidsOf(_003CModule_003E.smethod_6<string>(-1228327687)), _003CModule_003E.smethod_5<string>(-1366735066)));
					list2.AddRange(Named(PidsOf(_003CModule_003E.smethod_3<string>(-1065840074)), _003CModule_003E.smethod_5<string>(1570636483)));
					tacVmReport = new TacVmReport();
					num = -1973823984;
					continue;
				case 18u:
					tacVmReport.SafeToClear = true;
					num = (int)(num2 * 727492828) ^ -49600957;
					continue;
				case 17u:
					tacVmReport = new TacVmReport();
					num = (int)(num2 * 2003307609) ^ -1632563981;
					continue;
				case 15u:
				{
					int num22;
					int num23;
					if (flag2)
					{
						num22 = -1522779525;
						num23 = -1522779525;
					}
					else
					{
						num22 = -862451409;
						num23 = -862451409;
					}
					num = num22 ^ ((int)num2 * -1050932928);
					continue;
				}
				case 14u:
					list2.AddRange(Named(PidsOf(_003CModule_003E.smethod_2<string>(-1690674487)), _003CModule_003E.smethod_3<string>(831207226)));
					num = -1281116461;
					continue;
				case 13u:
					tacVmReport.BootHang = true;
					num = ((int)num2 * -88587487) ^ 0x127AD935;
					continue;
				case 12u:
				{
					int num21;
					if (flag)
					{
						num = -1855581118;
						num21 = -1855581118;
					}
					else
					{
						num = -1715181270;
						num21 = -1715181270;
					}
					continue;
				}
				case 11u:
				{
					int num17;
					if (CpuMoved(array))
					{
						num = -1877227665;
						num17 = -1877227665;
					}
					else
					{
						num = -832438334;
						num17 = -832438334;
					}
					continue;
				}
				case 10u:
					tacVmReport.Headline = _003CModule_003E.smethod_3<string>(-823239907);
					num = -1688308472;
					continue;
				case 9u:
				{
					int num15;
					int num16;
					if (array.Length == 0)
					{
						num15 = 1023901056;
						num16 = 1023901056;
					}
					else
					{
						num15 = 184241374;
						num16 = 184241374;
					}
					num = num15 ^ (int)(num2 * 704259796);
					continue;
				}
				case 8u:
					valueOrDefault = timeSpan.GetValueOrDefault();
					list = Named(array, _003CModule_003E.smethod_5<string>(-761172029));
					num = -915185745;
					continue;
				case 7u:
				{
					int num11;
					int num12;
					if (array.Length == 0)
					{
						num11 = -387939189;
						num12 = -387939189;
					}
					else
					{
						num11 = -1408926212;
						num12 = -1408926212;
					}
					num = num11 ^ (int)(num2 * 843247806);
					continue;
				}
				case 6u:
				{
					int num6;
					if (!((array.Length == 0) & flag2))
					{
						num = -629475385;
						num6 = -629475385;
					}
					else
					{
						num = -1884724742;
						num6 = -1884724742;
					}
					continue;
				}
				case 5u:
				{
					int num5;
					if (!DiskIdleFor(env, DiskQuiet, out sinceWrite))
					{
						num = -853611582;
						num5 = -853611582;
					}
					else
					{
						num = -2052552434;
						num5 = -2052552434;
					}
					continue;
				}
				case 4u:
					timeSpan = BootHung(env);
					num = (int)(num2 * 71462606) ^ -352718048;
					continue;
				case 3u:
					tacVmReport.State = TacVmState.Stuck;
					num = (int)(num2 * 1416090390) ^ -507005848;
					continue;
				case 2u:
					tacVmReport.StuckPids = list3.Select((StuckProcess p) => p.Pid).ToArray();
					tacVmReport.Processes = list3;
					num = -861760479;
					continue;
				case 1u:
					list3 = Named(array, _003CModule_003E.smethod_2<string>(-1289419299));
					list3.AddRange(Named(PidsOf(_003CModule_003E.smethod_3<string>(831207226)), _003CModule_003E.smethod_5<string>(452005735)));
					list3.AddRange(Named(PidsOf(_003CModule_003E.smethod_4<string>(-122066873)), _003CModule_003E.smethod_4<string>(-122066873)));
					tacVmReport = new TacVmReport
					{
						State = TacVmState.Stuck
					};
					num = -1150303930;
					continue;
				case 0u:
					tacVmReport.Processes = list2;
					num = (int)((num2 * 1778950229) ^ 0x5704CA67);
					continue;
				case 23u:
					break;
				case 16u:
					return new TacVmReport
					{
						State = TacVmState.Running,
						Headline = (flag ? _003CModule_003E.smethod_6<string>(-744156589) : _003CModule_003E.smethod_2<string>(228217628))
					};
				case 20u:
					return new TacVmReport
					{
						State = TacVmState.Stopped,
						Headline = _003CModule_003E.smethod_6<string>(-243832579)
					};
				case 27u:
					return tacVmReport;
				case 30u:
					return new TacVmReport
					{
						State = TacVmState.Running,
						Headline = _003CModule_003E.smethod_5<string>(918101880),
						Detail = _003CModule_003E.smethod_2<string>(1617761800)
					};
				case 32u:
					return new TacVmReport
					{
						State = TacVmState.Running,
						Headline = _003CModule_003E.smethod_4<string>(2007293264)
					};
				default:
					return tacVmReport;
				case 41u:
					return new TacVmReport
					{
						State = TacVmState.Running,
						Headline = _003CModule_003E.smethod_6<string>(858285673),
						Detail = _003CModule_003E.smethod_3<string>(-1244333564)
					};
				case 43u:
					tacVmReport.Processes = list;
					tacVmReport.Evidence = new string[3]
					{
						_003CModule_003E.smethod_5<string>(1404846311) + Describe(valueOrDefault) + _003CModule_003E.smethod_4<string>(-375796027),
						_003CModule_003E.smethod_4<string>(382320048),
						_003CModule_003E.smethod_2<string>(-2055569765)
					};
					tacVmReport.Headline = _003CModule_003E.smethod_4<string>(-495595638);
					tacVmReport.Detail = _003CModule_003E.smethod_5<string>(386317554) + Describe(valueOrDefault) + _003CModule_003E.smethod_6<string>(1144385883);
					return tacVmReport;
				}
				break;
			}
		}
	}

	public static bool Clear(TacEnvironment env, Action<string> log)
	{
		TacVmReport tacVmReport = Check(env);
		int num8 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		bool flag = default;
		while (true)
		{
			int num = -55437096;
			while (true)
			{
				string message;
				int num13;
				uint num2;
				switch ((num2 = (uint)(num ^ -1738941161)) % 17)
				{
				case 15u:
					if (tacVmReport.State != TacVmState.Running)
					{
						num = -1372075634;
						continue;
					}
					message = _003CModule_003E.smethod_2<string>(-1639788980);
					goto IL_0697;
				case 13u:
				{
					tacVmReport = Check(env);
					int num18;
					int num19;
					if (tacVmReport.State != TacVmState.Stopped)
					{
						num18 = -2081654229;
						num19 = -2081654229;
					}
					else
					{
						num18 = -1078451405;
						num19 = -1078451405;
					}
					num = num18 ^ ((int)num2 * -584945650);
					continue;
				}
				case 12u:
				{
					int num12;
					if (tacVmReport.State != TacVmState.Stuck)
					{
						num = -237977193;
						num12 = -237977193;
					}
					else
					{
						num = -1734916962;
						num12 = -1734916962;
					}
					continue;
				}
				case 11u:
				{
					int num21;
					int num22;
					if (tacVmReport.SafeToClear)
					{
						num21 = -1983447762;
						num22 = -1983447762;
					}
					else
					{
						num21 = -2085784034;
						num22 = -2085784034;
					}
					num = num21 ^ ((int)num2 * -1907592226);
					continue;
				}
				case 10u:
					log(_003CModule_003E.smethod_6<string>(-1302015374));
					num = -624197097;
					continue;
				case 9u:
					num8 = 0;
					num = (int)(num2 * 1776550535) ^ -1243320031;
					continue;
				case 8u:
				{
					int num23;
					int num24;
					if (tacVmReport.State == TacVmState.Stuck)
					{
						num23 = 629754548;
						num24 = 629754548;
					}
					else
					{
						num23 = 1162953071;
						num24 = 1162953071;
					}
					num = num23 ^ ((int)num2 * -762536853);
					continue;
				}
				case 7u:
					log(_003CModule_003E.smethod_3<string>(-1239653285));
					num = -116624327;
					continue;
				case 4u:
				{
					int num20;
					if (!tacVmReport.BootHang)
					{
						num = -474746139;
						num20 = -474746139;
					}
					else
					{
						num = -367195616;
						num20 = -367195616;
					}
					continue;
				}
				case 3u:
				{
					int num16;
					int num17;
					if (tacVmReport.SafeToClear)
					{
						num16 = -1049172546;
						num17 = -1049172546;
					}
					else
					{
						num16 = -753543476;
						num17 = -753543476;
					}
					num = num16 ^ (int)(num2 * 855639235);
					continue;
				}
				case 1u:
					PowerOff(env);
					WaitGone(_003CModule_003E.smethod_2<string>(-1289419299), 20000);
					WaitGone(_003CModule_003E.smethod_3<string>(589678539), 15000);
					num = -1623648821;
					continue;
				case 0u:
					log(tacVmReport.Headline + _003CModule_003E.smethod_4<string>(2040468899));
					num = -999417910;
					continue;
				case 16u:
					break;
				case 2u:
					log(_003CModule_003E.smethod_2<string>(-512212613));
					return true;
				default:
				{
					int num3 = 0;
					IEnumerator<StuckProcess> enumerator = tacVmReport.Processes.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int num5;
							string text2;
							while (true)
							{
								(num5, text2) = enumerator.Current;
								int num6 = -2070830619;
								while (true)
								{
									switch ((num2 = (uint)(num6 ^ -1738941161)) % 3)
									{
									case 2u:
										num6 = -281621114;
										continue;
									case 1u:
										break;
									default:
										goto end_IL_0267;
									}
									break;
								}
								continue;
								end_IL_0267:
								break;
							}
							string value = text2;
							try
							{
								Process processById = Process.GetProcessById(num5);
								try
								{
									if (!processById.ProcessName.Equals(value, StringComparison.OrdinalIgnoreCase))
									{
										goto IL_02a3;
									}
									goto IL_037a;
									IL_02a3:
									int num7 = -1424518400;
									goto IL_0340;
									IL_0340:
									while (true)
									{
										switch ((num2 = (uint)(num7 ^ -1738941161)) % 9)
										{
										case 8u:
											break;
										case 7u:
											defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-522087011));
											num7 = -1915451244;
											continue;
										case 5u:
											defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(21, 2);
											num7 = ((int)num2 * -1055728696) ^ 0x6B1BA03F;
											continue;
										case 4u:
											processById.Kill();
											processById.WaitForExit(10000);
											num7 = ((int)num2 * -590124033) ^ -1604144572;
											continue;
										case 3u:
											defaultInterpolatedStringHandler.AppendFormatted(num5);
											num7 = ((int)num2 * -2132307145) ^ -176624422;
											continue;
										case 0u:
											defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(556606633));
											defaultInterpolatedStringHandler.AppendFormatted(processById.ProcessName);
											num7 = -604183680;
											continue;
										case 6u:
											goto IL_037a;
										case 1u:
											defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-759133230));
											TacLog.Write(defaultInterpolatedStringHandler.ToStringAndClear());
											goto end_IL_028f;
										default:
											num8++;
											goto end_IL_028f;
										}
										break;
									}
									goto IL_02a3;
									IL_037a:
									DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(15, 2);
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(1638786766));
									defaultInterpolatedStringHandler2.AppendFormatted(value);
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_6<string>(29163191));
									defaultInterpolatedStringHandler2.AppendFormatted(num5);
									defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(44012014));
									log(defaultInterpolatedStringHandler2.ToStringAndClear());
									num7 = -1160860717;
									goto IL_0340;
									end_IL_028f:;
								}
								finally
								{
									if (processById != null)
									{
										while (true)
										{
											IL_0441:
											int num9 = -1286058724;
											while (true)
											{
												switch ((num2 = (uint)(num9 ^ -1738941161)) % 3)
												{
												case 1u:
													goto IL_040e;
												default:
													goto end_IL_0423;
												case 2u:
													break;
												case 0u:
													goto end_IL_0423;
												}
												goto IL_0441;
												IL_040e:
												((IDisposable)processById).Dispose();
												num9 = (int)(num2 * 150868468) ^ -108535486;
												continue;
												end_IL_0423:
												break;
											}
											break;
										}
									}
								}
							}
							catch (ArgumentException)
							{
							}
							catch (Exception ex2)
							{
								num3++;
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(8, 2);
								while (true)
								{
									IL_0503:
									int num10 = -505566878;
									while (true)
									{
										switch ((num2 = (uint)(num10 ^ -1738941161)) % 6)
										{
										case 4u:
											TacLog.Write(defaultInterpolatedStringHandler3.ToStringAndClear());
											num10 = (int)((num2 * 133975916) ^ 0x1E303D64);
											continue;
										case 3u:
											defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_4<string>(1583387545));
											num10 = -152158251;
											continue;
										case 2u:
											defaultInterpolatedStringHandler3.AppendFormatted(num5);
											num10 = (int)((num2 * 96525400) ^ 0x3685E818);
											continue;
										case 1u:
											defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_6<string>(1945646616));
											defaultInterpolatedStringHandler3.AppendFormatted(ex2.Message);
											num10 = -321256513;
											continue;
										default:
											goto end_IL_04d9;
										case 0u:
											break;
										case 5u:
											goto end_IL_04d9;
										}
										goto IL_0503;
										continue;
										end_IL_04d9:
										break;
									}
									break;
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
								IL_0553:
								int num11 = -1160851197;
								while (true)
								{
									switch ((num2 = (uint)(num11 ^ -1738941161)) % 3)
									{
									case 1u:
										goto IL_0520;
									default:
										goto end_IL_0535;
									case 2u:
										break;
									case 0u:
										goto end_IL_0535;
									}
									goto IL_0553;
									IL_0520:
									enumerator.Dispose();
									num11 = (int)(num2 * 25635334) ^ -1800256846;
									continue;
									end_IL_0535:
									break;
								}
								break;
							}
						}
					}
					if (num3 > 0)
					{
						goto IL_0562;
					}
					goto IL_065e;
				}
				case 14u:
					message = _003CModule_003E.smethod_2<string>(705523605);
					goto IL_0697;
				case 6u:
					{
						return false;
					}
					IL_065e:
					Thread.Sleep(1500);
					num13 = -247510463;
					goto IL_0634;
					IL_0634:
					while (true)
					{
						switch ((num2 = (uint)(num13 ^ -1738941161)) % 6)
						{
						case 5u:
							break;
						case 3u:
						{
							int num14;
							int num15;
							if (num8 != 0)
							{
								num14 = 1467672036;
								num15 = 1467672036;
							}
							else
							{
								num14 = 333657771;
								num15 = 333657771;
							}
							num13 = num14 ^ ((int)num2 * -1988262207);
							continue;
						}
						case 0u:
						{
							flag = Check(env).State == TacVmState.Stopped;
							string obj;
							if (!flag)
							{
								obj = _003CModule_003E.smethod_2<string>(463678711);
							}
							else
							{
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler4 = new DefaultInterpolatedStringHandler(62, 2);
								defaultInterpolatedStringHandler4.AppendLiteral(_003CModule_003E.smethod_2<string>(920861777));
								defaultInterpolatedStringHandler4.AppendFormatted(num8);
								defaultInterpolatedStringHandler4.AppendLiteral(_003CModule_003E.smethod_5<string>(-1150230005));
								defaultInterpolatedStringHandler4.AppendFormatted((num8 == 1) ? "" : _003CModule_003E.smethod_4<string>(-1666558887));
								defaultInterpolatedStringHandler4.AppendLiteral(_003CModule_003E.smethod_4<string>(1677998679));
								obj = defaultInterpolatedStringHandler4.ToStringAndClear() + _003CModule_003E.smethod_2<string>(525203903);
							}
							log(obj);
							num13 = -1525694035;
							continue;
						}
						case 2u:
							goto IL_065e;
						case 1u:
							throw new TacException(_003CModule_003E.smethod_3<string>(-192522332));
						default:
							return flag;
						}
						break;
					}
					goto IL_0562;
					IL_0562:
					num13 = -1877209606;
					goto IL_0634;
					IL_0697:
					throw new TacException(message);
				}
				break;
			}
		}
	}

	private static TimeSpan? BootHung(TacEnvironment env)
	{
		try
		{
			TimeSpan? timeSpan = ReadBootHang(Tail(env.EmulatorLog, 262144), DateTime.Now);
			if (timeSpan.HasValue)
			{
				goto IL_003d;
			}
			goto IL_0083;
			IL_003d:
			int num = -522720072;
			goto IL_005e;
			IL_005e:
			TimeSpan valueOrDefault = default;
			while (true)
			{
				uint num2;
				TimeSpan? result;
				switch ((num2 = (uint)(num ^ -677927220)) % 5)
				{
				case 4u:
					valueOrDefault = timeSpan.GetValueOrDefault();
					num = ((int)num2 * -256894768) ^ 0x2DE600E9;
					continue;
				case 3u:
					break;
				case 0u:
					if (!(valueOrDefault >= BootHangAfter))
					{
						num = ((int)num2 * -278318603) ^ -558619636;
						continue;
					}
					result = valueOrDefault;
					goto IL_009b;
				case 2u:
					goto IL_0083;
				default:
					{
						result = timeSpan;
						goto IL_009b;
					}
					IL_009b:
					return result;
				}
				break;
			}
			goto IL_003d;
			IL_0083:
			timeSpan = null;
			num = -709746800;
			goto IL_005e;
		}
		catch
		{
			return null;
		}
	}

	public static TimeSpan? ReadBootHang(string logTail, DateTime now)
	{
		string[] array = logTail.Split('\n');
		DateTime result2 = default;
		int num3 = default;
		int num9 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		TimeSpan? result = default;
		Match match = default;
		while (true)
		{
			int num = -692520947;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1797927380)) % 20)
				{
				case 19u:
					result2 = result2.AddYears(-1);
					num = ((int)num2 * -836502252) ^ 0x2E31AFCF;
					continue;
				case 18u:
					num3 = num9 + 1;
					num = -836072047;
					continue;
				case 17u:
				{
					num9 = Array.FindLastIndex(array, (string l) => l.Contains(_003CModule_003E.smethod_3<string>(673066377), StringComparison.Ordinal));
					int num10;
					if (num9 < 0)
					{
						num = -998408713;
						num10 = -998408713;
					}
					else
					{
						num = -1060468422;
						num10 = -1060468422;
					}
					continue;
				}
				case 16u:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
					num = (int)((num2 * 67235906) ^ 0x54A8CBBA);
					continue;
				case 15u:
					result = null;
					num = -1014494798;
					continue;
				case 14u:
					num3++;
					num = -836072047;
					continue;
				case 13u:
					result = null;
					num = -688436327;
					continue;
				case 12u:
				{
					match = Regex.Match(array[num9], _003CModule_003E.smethod_2<string>(188943284));
					int num12;
					if (!match.Success)
					{
						num = -386467229;
						num12 = -386467229;
					}
					else
					{
						num = -1510429720;
						num12 = -1510429720;
					}
					continue;
				}
				case 10u:
				{
					defaultInterpolatedStringHandler.AppendFormatted(now.Year);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-1048557458));
					defaultInterpolatedStringHandler.AppendFormatted(match.Groups[1].Value);
					int num7;
					if (!DateTime.TryParseExact(defaultInterpolatedStringHandler.ToStringAndClear(), _003CModule_003E.smethod_2<string>(-1943159066), CultureInfo.InvariantCulture, DateTimeStyles.None, out result2))
					{
						num = -386467229;
						num7 = -386467229;
					}
					else
					{
						num = -1310542236;
						num7 = -1310542236;
					}
					continue;
				}
				case 8u:
				{
					int num5;
					if (!array[num3].Contains(_003CModule_003E.smethod_6<string>(-1738955104), StringComparison.Ordinal))
					{
						num = -197143565;
						num5 = -197143565;
					}
					else
					{
						num = -2060984287;
						num5 = -2060984287;
					}
					continue;
				}
				case 7u:
				{
					int num13;
					if (!array[num3].Contains(_003CModule_003E.smethod_3<string>(-50053845), StringComparison.Ordinal))
					{
						num = -1677584018;
						num13 = -1677584018;
					}
					else
					{
						num = -2060984287;
						num13 = -2060984287;
					}
					continue;
				}
				case 6u:
				{
					int num11;
					if (array[num3].Contains(_003CModule_003E.smethod_4<string>(-872195790), StringComparison.Ordinal))
					{
						num = -2060984287;
						num11 = -2060984287;
					}
					else
					{
						num = -798138268;
						num11 = -798138268;
					}
					continue;
				}
				case 5u:
				{
					int num8;
					if (!array[num3].Contains(_003CModule_003E.smethod_4<string>(-643655113), StringComparison.Ordinal))
					{
						num = -1614782094;
						num8 = -1614782094;
					}
					else
					{
						num = -2060984287;
						num8 = -2060984287;
					}
					continue;
				}
				case 4u:
				{
					int num6;
					if (!(result2 > now.AddDays(1.0)))
					{
						num = -1918821453;
						num6 = -1918821453;
					}
					else
					{
						num = -439635649;
						num6 = -439635649;
					}
					continue;
				}
				case 1u:
				{
					int num4;
					if (num3 >= array.Length)
					{
						num = -650081908;
						num4 = -650081908;
					}
					else
					{
						num = -1310488151;
						num4 = -1310488151;
					}
					continue;
				}
				case 0u:
					break;
				case 2u:
					return result;
				default:
					return now - result2;
				case 9u:
					return result;
				case 11u:
					return null;
				}
				break;
			}
		}
	}

	private static void PowerOff(TacEnvironment env)
	{
		try
		{
			Process process = Process.Start(new ProcessStartInfo(env.BoxManage, _003CModule_003E.smethod_4<string>(872577037) + env.VmMachine + _003CModule_003E.smethod_4<string>(-1028242423))
			{
				UseShellExecute = false,
				CreateNoWindow = true
			});
			try
			{
				if (process == null)
				{
					return;
				}
				while (true)
				{
					int num = -1596816217;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -1633116437)) % 3)
						{
						case 1u:
							if (!process.WaitForExit(30000))
							{
								goto IL_0050;
							}
							return;
						case 0u:
							break;
						default:
							TacLog.Write(_003CModule_003E.smethod_6<string>(-1196427710));
							try
							{
								process.Kill();
								return;
							}
							catch
							{
								return;
							}
						}
						break;
						IL_0050:
						num = (int)(num2 * 924620426) ^ -1872761648;
					}
				}
			}
			finally
			{
				if (process != null)
				{
					while (true)
					{
						IL_00d2:
						int num3 = -1087410179;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num3 ^ -1633116437)) % 3)
							{
							case 2u:
								goto IL_00a2;
							default:
								goto end_IL_00b5;
							case 0u:
								break;
							case 1u:
								goto end_IL_00b5;
							}
							goto IL_00d2;
							IL_00a2:
							((IDisposable)process).Dispose();
							num3 = ((int)num2 * -636641373) ^ 0x492BF4F8;
							continue;
							end_IL_00b5:
							break;
						}
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			TacLog.Write(_003CModule_003E.smethod_5<string>(-1975437542) + ex.Message);
		}
	}

	private static void WaitGone(string process, int timeoutMs)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (true)
		{
			int num;
			int num2;
			if (stopwatch.ElapsedMilliseconds < timeoutMs)
			{
				num = -2141373576;
				num2 = -2141373576;
			}
			else
			{
				num = -1612767547;
				num2 = -1612767547;
			}
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num ^ -1786978111)) % 5)
				{
				case 4u:
					Thread.Sleep(500);
					num = -342802789;
					continue;
				case 3u:
				{
					int num4;
					int num5;
					if (PidsOf(process).Length != 0)
					{
						num4 = 1710814415;
						num5 = 1710814415;
					}
					else
					{
						num4 = 961239729;
						num5 = 961239729;
					}
					num = num4 ^ (int)(num3 * 1910041108);
					continue;
				}
				case 2u:
					num = -1016287045;
					continue;
				default:
					return;
				case 0u:
					break;
				case 1u:
					return;
				}
				break;
			}
		}
	}

	public static StartupScreen ReadStartup(string logTail, DateTime now)
	{
		List<(DateTime, int)> list = new List<(DateTime, int)>();
		string[] array = logTail.Split('\n');
		Match match = default;
		string text = default;
		int num5 = default;
		DateTime result = default;
		DateTime item = default;
		(DateTime, int) tuple = default;
		int num3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		while (true)
		{
			int num = 1047554428;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x68C924F7)) % 27)
				{
				case 26u:
				{
					match = Regex.Match(text, _003CModule_003E.smethod_5<string>(-204272191));
					int num17;
					if (match.Success)
					{
						num = 1068263425;
						num17 = 1068263425;
					}
					else
					{
						num = 284190737;
						num17 = 284190737;
					}
					continue;
				}
				case 25u:
					num = ((int)num2 * -17545627) ^ 0x1AD13D71;
					continue;
				case 24u:
				{
					int num6;
					int num7;
					if (list[num5 + 1].Item1 - list[num5].Item1 > TimeSpan.FromSeconds(5.0))
					{
						num6 = -1003009186;
						num7 = -1003009186;
					}
					else
					{
						num6 = -1527926256;
						num7 = -1527926256;
					}
					num = num6 ^ ((int)num2 * -1504880868);
					continue;
				}
				case 23u:
				{
					int num12;
					int num13;
					if (!(result > now.AddDays(1.0)))
					{
						num12 = -763953854;
						num13 = -763953854;
					}
					else
					{
						num12 = -755434144;
						num13 = -755434144;
					}
					num = num12 ^ (int)(num2 * 1944061765);
					continue;
				}
				case 22u:
					item = tuple.Item1;
					num5 = list.Count - 2;
					num = 1685467416;
					continue;
				case 21u:
				{
					int num16;
					if (list[num5].Item2 == tuple.Item2)
					{
						num = 989630697;
						num16 = 989630697;
					}
					else
					{
						num = 455912982;
						num16 = 455912982;
					}
					continue;
				}
				case 18u:
				{
					int num11;
					if (num3 < array.Length)
					{
						num = 1635032188;
						num11 = 1635032188;
					}
					else
					{
						num = 321788379;
						num11 = 321788379;
					}
					continue;
				}
				case 17u:
					num5--;
					num = (int)(num2 * 509283582) ^ -1395353870;
					continue;
				case 16u:
					list.Add((result, int.Parse(match.Groups[2].Value)));
					num = 284190737;
					continue;
				case 15u:
					defaultInterpolatedStringHandler.AppendFormatted(now.Year);
					num = ((int)num2 * -479626965) ^ 0xD59D15C;
					continue;
				case 14u:
				{
					defaultInterpolatedStringHandler.AppendFormatted(match.Groups[1].Value);
					int num18;
					if (!DateTime.TryParseExact(defaultInterpolatedStringHandler.ToStringAndClear(), _003CModule_003E.smethod_6<string>(-2005190817), CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
					{
						num = 284190737;
						num18 = 284190737;
					}
					else
					{
						num = 588602742;
						num18 = 588602742;
					}
					continue;
				}
				case 12u:
				{
					int num14;
					int num15;
					if (list.Count == 0)
					{
						num14 = -918939543;
						num15 = -918939543;
					}
					else
					{
						num14 = -1454830538;
						num15 = -1454830538;
					}
					num = num14 ^ ((int)num2 * -1014726253);
					continue;
				}
				case 11u:
				{
					int num9;
					int num10;
					if (!(now - tuple.Item1 > TimeSpan.FromSeconds(10.0)))
					{
						num9 = 930230645;
						num10 = 930230645;
					}
					else
					{
						num9 = 1193683179;
						num10 = 1193683179;
					}
					num = num9 ^ (int)(num2 * 88085114);
					continue;
				}
				case 10u:
				{
					int num8;
					if (num5 >= 0)
					{
						num = 1168922999;
						num8 = 1168922999;
					}
					else
					{
						num = 455912982;
						num8 = 455912982;
					}
					continue;
				}
				case 9u:
					num3++;
					num = 1174570420;
					continue;
				case 8u:
					result = result.AddYears(-1);
					num = (int)(num2 * 1621638322) ^ -42449789;
					continue;
				case 7u:
					tuple = list[list.Count - 1];
					num = 627843367;
					continue;
				case 6u:
					item = list[num5].Item1;
					num = ((int)num2 * -1431044479) ^ -2048104124;
					continue;
				case 5u:
					num = (int)((num2 * 447556666) ^ 0x34AFE508);
					continue;
				case 3u:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
					num = ((int)num2 * -1850058602) ^ 0x28BF274A;
					continue;
				case 2u:
				{
					text = array[num3];
					int num4;
					if (text.Contains(_003CModule_003E.smethod_2<string>(-1270637828), StringComparison.Ordinal))
					{
						num = 888534623;
						num4 = 888534623;
					}
					else
					{
						num = 284190737;
						num4 = 284190737;
					}
					continue;
				}
				case 1u:
					num3 = 0;
					num = (int)(num2 * 584982224) ^ -299293327;
					continue;
				case 0u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-1568266835));
					num = 1128968713;
					continue;
				case 13u:
					break;
				case 4u:
					return new StartupScreen(Showing: false, tuple.Item2, TimeSpan.Zero);
				case 19u:
					return new StartupScreen(Showing: false, 0, TimeSpan.Zero);
				default:
					return new StartupScreen(Showing: true, tuple.Item2, now - item);
				}
				break;
			}
		}
	}

	public static StartupScreen Startup(TacEnvironment env)
	{
		StartupScreen result = default;
		try
		{
			result = ReadStartup(Tail(env.EmulatorLog, 262144), DateTime.Now);
		}
		catch
		{
			while (true)
			{
				IL_0057:
				int num = 143657863;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x58AE499B)) % 3)
					{
					case 2u:
						goto IL_0020;
					default:
						goto end_IL_003a;
					case 0u:
						break;
					case 1u:
						goto end_IL_003a;
					}
					goto IL_0057;
					IL_0020:
					result = new StartupScreen(Showing: false, 0, TimeSpan.Zero);
					num = ((int)num2 * -793630325) ^ 0x2F1CA2DB;
					continue;
					end_IL_003a:
					break;
				}
				break;
			}
		}
		return result;
	}

	private static bool StalledOnStartup(TacEnvironment env, int[] vmPids)
	{
		bool result = default;
		try
		{
			StartupScreen startupScreen = Startup(env);
			DateTime dateTime = default;
			while (true)
			{
				IL_014d:
				int num = 332620518;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x4FD42C56)) % 9)
					{
					case 8u:
					{
						int num4;
						int num5;
						if (!startupScreen.Showing)
						{
							num4 = 1273024177;
							num5 = 1273024177;
						}
						else
						{
							num4 = 830050732;
							num5 = 830050732;
						}
						num = num4 ^ (int)(num2 * 1026120557);
						continue;
					}
					case 7u:
						dateTime = (from t in vmPids.Select(StartTimeOf)
							where t.HasValue
							select t.Value).DefaultIfEmpty(DateTime.Now).Min();
						num = 1633591879;
						continue;
					case 6u:
						result = true;
						num = (int)((num2 * 644573080) ^ 0x28136B4D);
						continue;
					case 4u:
						result = DateTime.Now - dateTime >= StartupGrace;
						num = ((int)num2 * -431508478) ^ 0x4734CA5E;
						continue;
					case 3u:
					{
						int num3;
						if (startupScreen.AtThisProgress >= ProgressStall)
						{
							num = 1736186356;
							num3 = 1736186356;
						}
						else
						{
							num = 1173145660;
							num3 = 1173145660;
						}
						continue;
					}
					default:
						goto end_IL_0117;
					case 0u:
						break;
					case 1u:
						goto end_IL_0117;
					case 2u:
						goto end_IL_0117;
					case 5u:
						result = false;
						goto end_IL_0117;
					}
					goto IL_014d;
					continue;
					end_IL_0117:
					break;
				}
				break;
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	private static DateTime? StartTimeOf(int pid)
	{
		DateTime? result = default;
		try
		{
			Process processById = Process.GetProcessById(pid);
			try
			{
				result = processById.StartTime;
			}
			finally
			{
				if (processById != null)
				{
					while (true)
					{
						IL_004d:
						int num = 331766130;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ 0x4FB51D22)) % 3)
							{
							case 1u:
								goto IL_001d;
							default:
								goto end_IL_0030;
							case 0u:
								break;
							case 2u:
								goto end_IL_0030;
							}
							goto IL_004d;
							IL_001d:
							((IDisposable)processById).Dispose();
							num = ((int)num2 * -2112158836) ^ -727951854;
							continue;
							end_IL_0030:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
			DateTime? dateTime = default;
			while (true)
			{
				IL_009f:
				int num3 = 1075311403;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num3 ^ 0x4FB51D22)) % 4)
					{
					case 1u:
						dateTime = null;
						num3 = (int)(num2 * 318599869) ^ -1587752505;
						continue;
					case 0u:
						result = dateTime;
						num3 = (int)((num2 * 2075362033) ^ 0x28A42C00);
						continue;
					default:
						goto end_IL_007e;
					case 3u:
						break;
					case 2u:
						goto end_IL_007e;
					}
					goto IL_009f;
					continue;
					end_IL_007e:
					break;
				}
				break;
			}
		}
		return result;
	}

	private static string Tail(string path, int bytes)
	{
		FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
		try
		{
			if (fileStream.Length > bytes)
			{
				while (true)
				{
					int num = -917691915;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -420324649)) % 3)
						{
						case 2u:
							fileStream.Seek(-bytes, SeekOrigin.End);
							num = (int)((num2 * 1135735166) ^ 0x1E0129F1);
							continue;
						case 0u:
							break;
						default:
							goto end_IL_004b;
						}
						break;
					}
					continue;
					end_IL_004b:
					break;
				}
			}
			StreamReader streamReader = new StreamReader(fileStream);
			try
			{
				return streamReader.ReadToEnd();
			}
			finally
			{
				if (streamReader != null)
				{
					while (true)
					{
						IL_0097:
						int num3 = -198481434;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num3 ^ -420324649)) % 3)
							{
							case 2u:
								goto IL_0067;
							default:
								goto end_IL_007a;
							case 0u:
								break;
							case 1u:
								goto end_IL_007a;
							}
							goto IL_0097;
							IL_0067:
							((IDisposable)streamReader).Dispose();
							num3 = (int)(num2 * 607808756) ^ -381955171;
							continue;
							end_IL_007a:
							break;
						}
						break;
					}
				}
			}
		}
		finally
		{
			if (fileStream != null)
			{
				while (true)
				{
					IL_00d4:
					int num4 = -2081114813;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num4 ^ -420324649)) % 3)
						{
						case 2u:
							goto IL_00a4;
						default:
							goto end_IL_00b7;
						case 0u:
							break;
						case 1u:
							goto end_IL_00b7;
						}
						goto IL_00d4;
						IL_00a4:
						((IDisposable)fileStream).Dispose();
						num4 = ((int)num2 * -30921662) ^ 0x1B757CBD;
						continue;
						end_IL_00b7:
						break;
					}
					break;
				}
			}
		}
	}

	private static List<StuckProcess> Named(IEnumerable<int> pids, string name)
	{
		return pids.Select((int p) => new StuckProcess(p, name)).ToList();
	}

	private static DateTime OldestStart(int[] pids)
	{
		return (from t in pids.Select(StartTimeOf)
			where t.HasValue
			select t.Value).DefaultIfEmpty(DateTime.Now).Min();
	}

	private static int[] PidsOf(string name)
	{
		try
		{
			return Process.GetProcessesByName(name).Select((Process p) =>
			{
				int id = p.Id;
				p.Dispose();
				return id;
			}).ToArray();
		}
		catch
		{
			return Array.Empty<int>();
		}
	}

	private static bool CpuMoved(int[] pids)
	{
		Dictionary<int, TimeSpan> dictionary = new Dictionary<int, TimeSpan>();
		int num9 = default;
		int[] array = default;
		int key = default;
		TimeSpan valueOrDefault2 = default;
		TimeSpan? timeSpan = default;
		TimeSpan valueOrDefault = default;
		TimeSpan timeSpan2 = default;
		bool result = default;
		KeyValuePair<int, TimeSpan> current = default;
		while (true)
		{
			int num = 1892276643;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x6B08742F)) % 12)
				{
				case 11u:
					num9 = array[key];
					num = 1795816755;
					continue;
				case 10u:
					dictionary[num9] = valueOrDefault2;
					num = (int)(num2 * 2067594366) ^ -1969187338;
					continue;
				case 8u:
					array = pids;
					num = (int)(num2 * 190745877) ^ -244293060;
					continue;
				case 7u:
					valueOrDefault2 = timeSpan.GetValueOrDefault();
					num = ((int)num2 * -1250903198) ^ -1913132301;
					continue;
				case 6u:
				{
					int num12;
					int num13;
					if (dictionary.Count != 0)
					{
						num12 = -1264266782;
						num13 = -1264266782;
					}
					else
					{
						num12 = -1233262737;
						num13 = -1233262737;
					}
					num = num12 ^ (int)(num2 * 865002440);
					continue;
				}
				case 5u:
				{
					int num14;
					if (key < array.Length)
					{
						num = 430768372;
						num14 = 430768372;
					}
					else
					{
						num = 1704724861;
						num14 = 1704724861;
					}
					continue;
				}
				case 4u:
				{
					timeSpan = CpuOf(num9);
					int num10;
					int num11;
					if (timeSpan.HasValue)
					{
						num10 = 1459798656;
						num11 = 1459798656;
					}
					else
					{
						num10 = 1283346134;
						num11 = 1283346134;
					}
					num = num10 ^ (int)(num2 * 569463197);
					continue;
				}
				case 3u:
					key = 0;
					num = (int)(num2 * 430461245) ^ -1737511383;
					continue;
				case 1u:
					key++;
					num = 1616863578;
					continue;
				case 2u:
					break;
				case 0u:
					return false;
				default:
				{
					Thread.Sleep(700);
					using (Dictionary<int, TimeSpan>.Enumerator enumerator = dictionary.GetEnumerator())
					{
						while (true)
						{
							IL_0281:
							int num3;
							int num4;
							if (!enumerator.MoveNext())
							{
								num3 = 846513073;
								num4 = 846513073;
							}
							else
							{
								num3 = 1927869727;
								num4 = 1927869727;
							}
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ 0x6B08742F)) % 10)
								{
								case 9u:
								{
									int num7;
									int num8;
									if (valueOrDefault > timeSpan2)
									{
										num7 = 88617170;
										num8 = 88617170;
									}
									else
									{
										num7 = 1374412384;
										num8 = 1374412384;
									}
									num3 = num7 ^ ((int)num2 * -1441746451);
									continue;
								}
								case 8u:
									result = true;
									num3 = (int)((num2 * 533116340) ^ 0x23D8E500);
									continue;
								case 7u:
									num3 = 1927869727;
									continue;
								case 6u:
									current = enumerator.Current;
									num3 = 762099290;
									continue;
								case 3u:
								{
									int num5;
									int num6;
									if (!timeSpan.HasValue)
									{
										num5 = -997121763;
										num6 = -997121763;
									}
									else
									{
										num5 = -217515921;
										num6 = -217515921;
									}
									num3 = num5 ^ ((int)num2 * -358246094);
									continue;
								}
								case 1u:
								{
									current.Deconstruct(out key, out var value);
									int pid = key;
									timeSpan2 = value;
									timeSpan = CpuOf(pid);
									num3 = (int)((num2 * 648313646) ^ 0x298F5A78);
									continue;
								}
								case 0u:
									valueOrDefault = timeSpan.GetValueOrDefault();
									num3 = (int)(num2 * 963224319) ^ -450463286;
									continue;
								default:
									goto end_IL_0237;
								case 2u:
									break;
								case 4u:
									goto end_IL_0237;
								case 5u:
									return result;
								}
								goto IL_0281;
								continue;
								end_IL_0237:
								break;
							}
							break;
						}
					}
					return false;
				}
				}
				break;
			}
		}
	}

	private static TimeSpan? CpuOf(int pid)
	{
		TimeSpan? result = default;
		try
		{
			Process processById = Process.GetProcessById(pid);
			try
			{
				result = processById.TotalProcessorTime;
			}
			finally
			{
				if (processById != null)
				{
					while (true)
					{
						IL_004a:
						int num = 361861478;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ 0x53FA2ACD)) % 3)
							{
							case 1u:
								goto IL_001a;
							default:
								goto end_IL_002d;
							case 0u:
								break;
							case 2u:
								goto end_IL_002d;
							}
							goto IL_004a;
							IL_001a:
							((IDisposable)processById).Dispose();
							num = ((int)num2 * -1455847468) ^ -1208982152;
							continue;
							end_IL_002d:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
			TimeSpan? timeSpan = null;
			while (true)
			{
				IL_0089:
				int num3 = 1991209128;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num3 ^ 0x53FA2ACD)) % 3)
					{
					case 1u:
						goto IL_005d;
					default:
						goto end_IL_006c;
					case 2u:
						break;
					case 0u:
						goto end_IL_006c;
					}
					goto IL_0089;
					IL_005d:
					result = timeSpan;
					num3 = (int)(num2 * 1260405412) ^ -444988543;
					continue;
					end_IL_006c:
					break;
				}
				break;
			}
		}
		return result;
	}

	private static bool DiskIdleFor(TacEnvironment env, TimeSpan quiet, out TimeSpan sinceWrite)
	{
		sinceWrite = TimeSpan.Zero;
		bool result = default;
		try
		{
			FileInfo fileInfo = new FileInfo(Path.Combine(env.Root, _003CModule_003E.smethod_2<string>(372732363), _003CModule_003E.smethod_3<string>(1603618947)));
			while (true)
			{
				IL_00c0:
				int num = -1074062789;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -511354558)) % 6)
					{
					case 4u:
						result = false;
						num = (int)(num2 * 622795298) ^ -72307832;
						continue;
					case 3u:
					{
						int num3;
						int num4;
						if (!fileInfo.Exists)
						{
							num3 = -1611102278;
							num4 = -1611102278;
						}
						else
						{
							num3 = -765712971;
							num4 = -765712971;
						}
						num = num3 ^ ((int)num2 * -474768108);
						continue;
					}
					case 1u:
						sinceWrite = DateTime.Now - fileInfo.LastWriteTime;
						result = sinceWrite >= quiet;
						num = -1923100389;
						continue;
					default:
						goto end_IL_0097;
					case 0u:
						break;
					case 2u:
						goto end_IL_0097;
					case 5u:
						goto end_IL_0097;
					}
					goto IL_00c0;
					continue;
					end_IL_0097:
					break;
				}
				break;
			}
		}
		catch
		{
			result = false;
		}
		return result;
	}

	public static string Describe(TimeSpan span)
	{
		if (!(span.TotalHours >= 1.0))
		{
			goto IL_00f5;
		}
		goto IL_015a;
		IL_00f5:
		int num = 1453440401;
		goto IL_0118;
		IL_0118:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x6A970F8)) % 12)
			{
			case 11u:
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
				num = (int)((num2 * 1380535176) ^ 0x54E5CC98);
				continue;
			case 10u:
				defaultInterpolatedStringHandler3.AppendFormatted(span.Minutes);
				num = (int)((num2 * 549459506) ^ 0x6CEC7416);
				continue;
			case 9u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-290608658));
				num = 1226035124;
				continue;
			case 7u:
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(8, 1);
				defaultInterpolatedStringHandler2.AppendFormatted(Math.Max(1, (int)span.TotalSeconds));
				num = 1554507482;
				continue;
			case 5u:
			{
				int num3;
				int num4;
				if (!(span.TotalSeconds < 90.0))
				{
					num3 = 974765640;
					num4 = 974765640;
				}
				else
				{
					num3 = 1532627348;
					num4 = 1532627348;
				}
				num = num3 ^ ((int)num2 * -321076745);
				continue;
			}
			case 4u:
				defaultInterpolatedStringHandler.AppendFormatted(((int)span.TotalMinutes == 1) ? "" : _003CModule_003E.smethod_5<string>(-111776865));
				num = 950601808;
				continue;
			case 3u:
				break;
			case 0u:
				defaultInterpolatedStringHandler.AppendFormatted((int)span.TotalMinutes);
				num = ((int)num2 * -1836802648) ^ 0x62DAADD5;
				continue;
			case 1u:
				goto IL_015a;
			default:
				defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_2<string>(496569244));
				return defaultInterpolatedStringHandler3.ToStringAndClear();
			case 6u:
				defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(1457244522));
				return defaultInterpolatedStringHandler2.ToStringAndClear();
			case 8u:
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			break;
		}
		goto IL_00f5;
		IL_015a:
		defaultInterpolatedStringHandler3 = new DefaultInterpolatedStringHandler(3, 2);
		defaultInterpolatedStringHandler3.AppendFormatted((int)span.TotalHours);
		defaultInterpolatedStringHandler3.AppendLiteral(_003CModule_003E.smethod_5<string>(641583632));
		num = 1119483470;
		goto IL_0118;
	}

	static TacVmHealth()
	{
		while (true)
		{
			int num = -29496764;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1803624282)) % 4)
				{
				case 2u:
					StartupGrace = TimeSpan.FromMinutes(2.0);
					num = (int)(num2 * 100968689) ^ -1121821903;
					continue;
				case 1u:
					ProgressStall = TimeSpan.FromSeconds(60.0);
					num = ((int)num2 * -674583685) ^ 0x31C0DD72;
					continue;
				default:
					return;
				case 0u:
					break;
				case 3u:
					return;
				}
				break;
			}
		}
	}
}
