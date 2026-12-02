using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;

namespace PanelLoop.Core.Tac;

public sealed class TacSetup
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass27_0
	{
		public JobProgress p;

		internal void _003CFixAll_003Eb__0(CloseStage stage, StageStatus status, string _)
		{
			if (status != StageStatus.Running)
			{
				return;
			}
			while (true)
			{
				int num = -1361755191;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -150378606)) % 3)
					{
					case 1u:
						goto IL_0006;
					default:
						return;
					case 2u:
						break;
					case 0u:
						return;
					}
					break;
					IL_0006:
					p.Update(6, CloseStages.Title(stage));
					num = (int)(num2 * 28616874) ^ -953387797;
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass27_1
	{
		public ApkInfo info;

		public _003C_003Ec__DisplayClass27_0 CS_0024_003C_003E8__locals1;

		internal void _003CFixAll_003Eb__5(int phase, string note, double? f)
		{
			if (phase != 1)
			{
				goto IL_0006;
			}
			goto IL_005d;
			IL_005d:
			int num = 1162051841;
			goto IL_00b2;
			IL_00b2:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x6EF2B0DA)) % 6)
				{
				case 0u:
					break;
				case 5u:
				{
					int num3;
					int num4;
					if (CS_0024_003C_003E8__locals1.p.Running == 3)
					{
						num3 = 1634574344;
						num4 = 1634574344;
					}
					else
					{
						num3 = 89213082;
						num4 = 89213082;
					}
					num = num3 ^ ((int)num2 * -1927101156);
					continue;
				}
				case 4u:
					goto IL_005d;
				case 2u:
					CS_0024_003C_003E8__locals1.p.Done(3, info.SizeText);
					num = ((int)num2 * -1597734749) ^ -1589054817;
					continue;
				case 1u:
					CS_0024_003C_003E8__locals1.p.Start(4);
					num = (int)((num2 * 27003231) ^ 0x66053547);
					continue;
				default:
					return;
				case 3u:
					return;
				}
				break;
			}
			goto IL_0006;
			IL_0006:
			CS_0024_003C_003E8__locals1.p.Update((phase != 0) ? 4 : 3, note, f);
			num = 885866461;
			goto IL_00b2;
		}
	}

	public const string DownloadPage = "https://www.gameloop.com/";

	internal static string? BuildFileForTests;

	private readonly TacEnvironment? _env;

	private readonly TacController? _controller;

	private const int PGpu = 0;

	private const int PConnect = 1;

	private const int PStart = 2;

	private const int PCopy = 3;

	private const int PInstall = 4;

	private const int PFirst = 5;

	private const int PClose = 6;

	private const int PFrames = 7;

	private const int PRender = 8;

	private const int PSystem = 9;

	private const int PSize = 10;

	private static string BuildFile => BuildFileForTests ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_2<string>(1051637412), _003CModule_003E.smethod_5<string>(-478254884));

	public static bool Prefers64Bit
	{
		get
		{
			return ChosenBuild != 32;
		}
		set
		{
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(BuildFile));
				File.WriteAllText(BuildFile, value ? _003CModule_003E.smethod_5<string>(900473014) : _003CModule_003E.smethod_5<string>(714034556));
			}
			catch
			{
			}
		}
	}

	public static int? ChosenBuild
	{
		get
		{
			int? num4 = default;
			int? num3 = default;
			try
			{
				if (File.Exists(BuildFile))
				{
					goto IL_0090;
				}
				goto IL_0144;
				IL_0090:
				int num = -465187348;
				goto IL_00fd;
				IL_00fd:
				string text = default;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1179301377)) % 13)
					{
					case 12u:
						num = (int)(num2 * 1546833446) ^ -51596587;
						continue;
					case 11u:
						num = (int)((num2 * 408602762) ^ 0x6151F37B);
						continue;
					case 10u:
						break;
					case 9u:
						goto IL_0065;
					case 8u:
						goto end_IL_00fd;
					case 7u:
						num = (int)(num2 * 1478588790) ^ -1475219238;
						continue;
					case 6u:
						num4 = num3;
						num = -185654673;
						continue;
					case 5u:
						text = File.ReadAllText(BuildFile).Trim();
						num = ((int)num2 * -10822998) ^ 0x48E756FC;
						continue;
					case 4u:
						num3 = 64;
						num = -445476173;
						continue;
					case 3u:
						num3 = 32;
						num = -530677858;
						continue;
					case 0u:
						num3 = null;
						num = -445476173;
						continue;
					case 1u:
						goto IL_0144;
					default:
						num3 = num4;
						goto end_IL_0000;
					}
					int num5;
					if (text == _003CModule_003E.smethod_2<string>(1907762748))
					{
						num = -288007738;
						num5 = -288007738;
					}
					else
					{
						num = -26896756;
						num5 = -26896756;
					}
					continue;
					IL_0065:
					int num6;
					if (!(text == _003CModule_003E.smethod_4<string>(-955740620)))
					{
						num = -740629470;
						num6 = -740629470;
					}
					else
					{
						num = -964741802;
						num6 = -964741802;
					}
					continue;
					end_IL_00fd:
					break;
				}
				goto IL_0090;
				IL_0144:
				num4 = null;
				num = -969439013;
				goto IL_00fd;
				end_IL_0000:;
			}
			catch
			{
				while (true)
				{
					IL_01a4:
					int num7 = -1975505130;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num7 ^ -1179301377)) % 4)
						{
						case 2u:
							num3 = num4;
							num7 = ((int)num2 * -951103679) ^ -168713119;
							continue;
						case 1u:
							num4 = null;
							num7 = ((int)num2 * -1307021422) ^ 0x2CED31D3;
							continue;
						default:
							goto end_IL_0182;
						case 3u:
							break;
						case 0u:
							goto end_IL_0182;
						}
						goto IL_01a4;
						continue;
						end_IL_0182:
						break;
					}
					break;
				}
			}
			return num3;
		}
	}

	public TacSetup(TacEnvironment? env, TacController? controller)
	{
		while (true)
		{
			int num = -1513089770;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -826050492)) % 3)
				{
				case 2u:
					goto IL_0008;
				case 0u:
					break;
				default:
					_controller = controller;
					return;
				}
				break;
				IL_0008:
				_env = env;
				num = ((int)num2 * -462713485) ^ 0x47C374B6;
			}
		}
	}

	public List<SetupStep> Check()
	{
		List<SetupStep> steps = new List<SetupStep>
		{
			new SetupStep
			{
				Id = _003CModule_003E.smethod_5<string>(547156635),
				Title = _003CModule_003E.smethod_3<string>(1130399333),
				Detail = _003CModule_003E.smethod_6<string>(521410745),
				Manual = true
			},
			new SetupStep
			{
				Id = _003CModule_003E.smethod_6<string>(435440139),
				Title = _003CModule_003E.smethod_5<string>(181162481),
				Detail = _003CModule_003E.smethod_5<string>(926916313)
			},
			new SetupStep
			{
				Id = _003CModule_003E.smethod_4<string>(2042938423),
				Title = _003CModule_003E.smethod_4<string>(-217295388),
				Detail = _003CModule_003E.smethod_4<string>(1226442718),
				Manual = true
			},
			new SetupStep
			{
				Id = _003CModule_003E.smethod_5<string>(-1590002870),
				Title = _003CModule_003E.smethod_4<string>(1034149063),
				Detail = _003CModule_003E.smethod_3<string>(1939610398),
				Manual = true
			},
			new SetupStep
			{
				Id = _003CModule_003E.smethod_3<string>(1524828545),
				Title = _003CModule_003E.smethod_5<string>(840579846),
				Detail = _003CModule_003E.smethod_5<string>(-84729682)
			},
			new SetupStep
			{
				Id = _003CModule_003E.smethod_5<string>(1406777982),
				Title = _003CModule_003E.smethod_2<string>(914477966),
				Detail = _003CModule_003E.smethod_4<string>(685808775)
			},
			new SetupStep
			{
				Id = _003CModule_003E.smethod_5<string>(1489371126),
				Title = _003CModule_003E.smethod_2<string>(-2144758138),
				Detail = _003CModule_003E.smethod_2<string>(1510578453)
			},
			new SetupStep
			{
				Id = _003CModule_003E.smethod_2<string>(-408313662),
				Title = _003CModule_003E.smethod_5<string>(-1407307735),
				Detail = _003CModule_003E.smethod_6<string>(-1849818191)
			},
			new SetupStep
			{
				Id = _003CModule_003E.smethod_3<string>(-1708966961),
				Title = _003CModule_003E.smethod_4<string>(1730829639),
				Detail = _003CModule_003E.smethod_5<string>(-375013454)
			},
			new SetupStep
			{
				Id = _003CModule_003E.smethod_4<string>(-1692349227),
				Title = _003CModule_003E.smethod_5<string>(-181692234),
				Detail = _003CModule_003E.smethod_5<string>(-647788379)
			},
			new SetupStep
			{
				Id = _003CModule_003E.smethod_4<string>(131044900),
				Title = _003CModule_003E.smethod_3<string>(-1294185108),
				Detail = _003CModule_003E.smethod_2<string>(2088683966)
			}
		};
		if (_env == null)
		{
			while (true)
			{
				int num = -2081659035;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1451023543)) % 3)
					{
					case 1u:
						goto IL_02b7;
					case 2u:
						break;
					default:
					{
						smethod_0(_003CModule_003E.smethod_4<string>(-504200177)).Note = _003CModule_003E.smethod_5<string>(1503136650);
						IEnumerator<SetupStep> enumerator = steps.Skip(1).GetEnumerator();
						try
						{
							while (true)
							{
								IL_0392:
								int num3;
								int num4;
								if (!enumerator.MoveNext())
								{
									num3 = -1637043959;
									num4 = -1637043959;
								}
								else
								{
									num3 = -1547939860;
									num4 = -1547939860;
								}
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ -1451023543)) % 4)
									{
									case 2u:
										num3 = -1547939860;
										continue;
									case 1u:
									{
										SetupStep current = enumerator.Current;
										current.State = StepState.Unknown;
										current.Note = _003CModule_003E.smethod_4<string>(2104358404);
										num3 = -1558721450;
										continue;
									}
									default:
										goto end_IL_0364;
									case 3u:
										break;
									case 0u:
										goto end_IL_0364;
									}
									goto IL_0392;
									continue;
									end_IL_0364:
									break;
								}
								break;
							}
						}
						finally
						{
							if (enumerator != null)
							{
								while (true)
								{
									IL_03d8:
									int num5 = -2072555980;
									while (true)
									{
										switch ((num2 = (uint)(num5 ^ -1451023543)) % 3)
										{
										case 1u:
											goto IL_03a5;
										default:
											goto end_IL_03ba;
										case 2u:
											break;
										case 0u:
											goto end_IL_03ba;
										}
										goto IL_03d8;
										IL_03a5:
										enumerator.Dispose();
										num5 = (int)(num2 * 497951758) ^ -1609991854;
										continue;
										end_IL_03ba:
										break;
									}
									break;
								}
							}
						}
						return steps;
					}
					}
					break;
					IL_02b7:
					smethod_0(_003CModule_003E.smethod_3<string>(1413704782)).State = StepState.Missing;
					num = -753728752;
				}
			}
		}
		smethod_0(_003CModule_003E.smethod_4<string>(-504200177)).State = StepState.Ready;
		smethod_0(_003CModule_003E.smethod_5<string>(547156635)).Note = _003CModule_003E.smethod_6<string>(516135322) + _env.Version;
		try
		{
			TacGpuRouteState tacGpuRouteState = TacGpuRouting.Status(_env);
			smethod_0(_003CModule_003E.smethod_3<string>(-1905324383)).State = ((tacGpuRouteState.Targets == 0) ? StepState.Unknown : (tacGpuRouteState.Ready ? StepState.Ready : StepState.Missing));
			smethod_0(_003CModule_003E.smethod_3<string>(-1905324383)).Note = tacGpuRouteState.Summary;
		}
		catch (Exception ex)
		{
			smethod_0(_003CModule_003E.smethod_4<string>(-615997112)).State = StepState.Unknown;
			smethod_0(_003CModule_003E.smethod_6<string>(435440139)).Note = ex.Message;
		}
		try
		{
			HostCheck hostCheck = TacHostCheck.Read(fresh: true);
			bool flag = default;
			while (true)
			{
				IL_059b:
				int num6 = -881960413;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num6 ^ -1451023543)) % 4)
					{
					case 2u:
						flag = TacPcCheck.EngineChoice == TacEngineChoice.Stable;
						smethod_0(_003CModule_003E.smethod_4<string>(2042938423)).State = ((hostCheck.HypervisorOn == flag) ? StepState.Ready : StepState.Missing);
						num6 = -366113944;
						continue;
					case 1u:
					{
						SetupStep setupStep = smethod_0(_003CModule_003E.smethod_4<string>(2042938423));
						string note;
						if (flag)
						{
							note = (hostCheck.HypervisorOn ? _003CModule_003E.smethod_6<string>(-11308120) : _003CModule_003E.smethod_3<string>(-1051584941));
						}
						else if (hostCheck.HypervisorOn)
						{
							note = (hostCheck.MemoryIntegrityOn ? _003CModule_003E.smethod_3<string>(1498164100) : _003CModule_003E.smethod_3<string>(1214858651));
						}
						else
						{
							note = _003CModule_003E.smethod_4<string>(1368359419);
						}
						setupStep.Note = note;
						num6 = -129167474;
						continue;
					}
					default:
						goto end_IL_0579;
					case 0u:
						break;
					case 3u:
						goto end_IL_0579;
					}
					goto IL_059b;
					continue;
					end_IL_0579:
					break;
				}
				break;
			}
		}
		catch (Exception ex2)
		{
			smethod_0(_003CModule_003E.smethod_2<string>(579928749)).State = StepState.Unknown;
			smethod_0(_003CModule_003E.smethod_5<string>(-2256557)).Note = ex2.Message;
		}
		try
		{
			object obj;
			if (_env.IsVmRunning())
			{
				obj = TacGpuUse.Measure();
				goto IL_08c1;
			}
			goto IL_0963;
			IL_0963:
			int num7 = -957366728;
			goto IL_0910;
			IL_08c1:
			GpuUse gpuUse = (GpuUse)obj;
			PlayRecord playRecord = TacPlayHistory.LastMeasured();
			int num8;
			if ((object)gpuUse != null)
			{
				num7 = -1219885154;
				num8 = -1219885154;
			}
			else
			{
				num7 = -865773594;
				num8 = -865773594;
			}
			goto IL_0910;
			IL_0910:
			bool flag2 = default;
			while (true)
			{
				uint num2;
				int num13;
				switch ((num2 = (uint)(num7 ^ -1451023543)) % 16)
				{
				case 15u:
					break;
				case 14u:
					if (playRecord.GpuIntegrated)
					{
						num7 = (int)(num2 * 199777653) ^ -51503124;
						continue;
					}
					num13 = 0;
					goto IL_0635;
				case 13u:
					num7 = ((int)num2 * -1116336398) ^ 0x64480BD6;
					continue;
				case 12u:
				{
					int num11;
					int num12;
					if ((object)gpuUse.Adapter == null)
					{
						num11 = -837048762;
						num12 = -837048762;
					}
					else
					{
						num11 = -74672717;
						num12 = -74672717;
					}
					num7 = num11 ^ (int)(num2 * 2054830776);
					continue;
				}
				case 11u:
					smethod_0(_003CModule_003E.smethod_6<string>(-568672027)).Note = _003CModule_003E.smethod_4<string>(-2059750736);
					num7 = -64220420;
					continue;
				case 10u:
					smethod_0(_003CModule_003E.smethod_2<string>(-272495656)).State = ((!gpuUse.NoGpu && !gpuUse.OnIntegratedWithCardAvailable) ? StepState.Ready : StepState.Missing);
					smethod_0(_003CModule_003E.smethod_2<string>(-272495656)).Note = (gpuUse.OnIntegratedWithCardAvailable ? (gpuUse.Adapter.Name + _003CModule_003E.smethod_4<string>(1705641162)) : gpuUse.Summary);
					num7 = -1078002453;
					continue;
				case 8u:
				{
					smethod_0(_003CModule_003E.smethod_4<string>(312280010)).State = ((!(playRecord.NoGpu | flag2)) ? StepState.Ready : StepState.Missing);
					SetupStep setupStep2 = smethod_0(_003CModule_003E.smethod_6<string>(-568672027));
					string note2;
					if (!playRecord.NoGpu)
					{
						if (!flag2)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 2);
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-1382710557));
							defaultInterpolatedStringHandler.AppendFormatted(playRecord.Gpu);
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(2096386764));
							defaultInterpolatedStringHandler.AppendFormatted(playRecord.Gpu3D, _003CModule_003E.smethod_2<string>(-235950765));
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(1194995688));
							note2 = defaultInterpolatedStringHandler.ToStringAndClear();
						}
						else
						{
							note2 = _003CModule_003E.smethod_4<string>(1248559808) + playRecord.Gpu + _003CModule_003E.smethod_3<string>(1346335055);
						}
					}
					else
					{
						note2 = _003CModule_003E.smethod_2<string>(-1199629410);
					}
					setupStep2.Note = note2;
					num7 = -1297131084;
					continue;
				}
				case 7u:
				{
					int num14;
					int num15;
					if (!gpuUse.Measured)
					{
						num14 = 234935223;
						num15 = 234935223;
					}
					else
					{
						num14 = 9359860;
						num15 = 9359860;
					}
					num7 = num14 ^ (int)(num2 * 1039848215);
					continue;
				}
				case 6u:
					smethod_0(_003CModule_003E.smethod_6<string>(-568672027)).State = StepState.Unknown;
					num7 = -1308753198;
					continue;
				case 4u:
					goto IL_0862;
				case 3u:
					num13 = (TacGpuUse.Adapters().Any((GpuAdapter a) => !a.Integrated && !a.Software) ? 1 : 0);
					goto IL_0635;
				case 2u:
					num7 = ((int)num2 * -1999782091) ^ 0x154F3876;
					continue;
				case 1u:
					goto end_IL_0910;
				case 0u:
				{
					int num9;
					int num10;
					if (gpuUse.NoGpu)
					{
						num9 = 70707027;
						num10 = 70707027;
					}
					else
					{
						num9 = 2050150861;
						num10 = 2050150861;
					}
					num7 = num9 ^ ((int)num2 * -201731396);
					continue;
				}
				default:
					goto end_IL_05dd;
				case 9u:
					goto IL_0963;
				case 5u:
					goto end_IL_05dd;
					IL_0635:
					flag2 = (byte)num13 != 0;
					num7 = -1600961791;
					continue;
				}
				int num16;
				if ((object)gpuUse != null)
				{
					num7 = -1597250695;
					num16 = -1597250695;
				}
				else
				{
					num7 = -2013900147;
					num16 = -2013900147;
				}
				continue;
				IL_0862:
				int num17;
				if ((object)playRecord != null)
				{
					num7 = -507674553;
					num17 = -507674553;
				}
				else
				{
					num7 = -207063457;
					num17 = -207063457;
				}
				continue;
				end_IL_0910:
				break;
			}
			obj = null;
			goto IL_08c1;
			end_IL_05dd:;
		}
		catch (Exception ex3)
		{
			while (true)
			{
				IL_09d2:
				int num18 = -1186247048;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num18 ^ -1451023543)) % 4)
					{
					case 2u:
						smethod_0(_003CModule_003E.smethod_5<string>(-1590002870)).Note = ex3.Message;
						num18 = -1838016959;
						continue;
					case 1u:
						smethod_0(_003CModule_003E.smethod_2<string>(-272495656)).State = StepState.Unknown;
						num18 = -1976844809;
						continue;
					default:
						goto end_IL_09b0;
					case 3u:
						break;
					case 0u:
						goto end_IL_09b0;
					}
					goto IL_09d2;
					continue;
					end_IL_09b0:
					break;
				}
				break;
			}
		}
		try
		{
			VmSizeState vmSizeState = TacVmSize.Read(_env);
			bool item = default;
			VmSize vmSize = default;
			string item2 = default;
			while (true)
			{
				IL_0b26:
				int num19 = -1989998480;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num19 ^ -1451023543)) % 9)
					{
					case 8u:
						smethod_0(_003CModule_003E.smethod_5<string>(1027018304)).State = (item ? StepState.Ready : StepState.Missing);
						num19 = -1828724315;
						continue;
					case 7u:
						smethod_0(_003CModule_003E.smethod_3<string>(1524828545)).Note = _003CModule_003E.smethod_3<string>(-1269152188);
						num19 = -614420705;
						continue;
					case 5u:
					{
						(bool Fits, string Note) tuple = SizeVerdict(vmSize, TacVmSize.Pc, TacVmSize.Recommend(TacVmSize.Pc, vmSizeState.Max));
						item = tuple.Fits;
						item2 = tuple.Note;
						num19 = -347766784;
						continue;
					}
					case 4u:
						smethod_0(_003CModule_003E.smethod_5<string>(1027018304)).Note = item2;
						num19 = -1322163083;
						continue;
					case 2u:
					{
						vmSize = TacVmSize.Configured(vmSizeState) ?? vmSizeState.InUse;
						int num20;
						if ((object)vmSize == null)
						{
							num19 = -1942232105;
							num20 = -1942232105;
						}
						else
						{
							num19 = -542712619;
							num20 = -542712619;
						}
						continue;
					}
					case 1u:
						smethod_0(_003CModule_003E.smethod_2<string>(-1705570046)).State = StepState.Unknown;
						num19 = -772741149;
						continue;
					case 0u:
						num19 = (int)((num2 * 1365416604) ^ 0x6530241D);
						continue;
					default:
						goto end_IL_0aef;
					case 6u:
						break;
					case 3u:
						goto end_IL_0aef;
					}
					goto IL_0b26;
					continue;
					end_IL_0aef:
					break;
				}
				break;
			}
		}
		catch (Exception ex4)
		{
			smethod_0(_003CModule_003E.smethod_5<string>(1027018304)).State = StepState.Unknown;
			smethod_0(_003CModule_003E.smethod_4<string>(1335183784)).Note = ex4.Message;
		}
		bool flag3 = TacConfigStore.IsLinked(_env);
		int? chosenBuild = default;
		bool flag5 = default;
		bool flag6 = default;
		TacGameBuild tacGameBuild2 = default;
		int valueOrDefault = default;
		TacLaunchChoice tacLaunchChoice = default;
		bool flag4 = default;
		while (true)
		{
			int num21 = -284118532;
			while (true)
			{
				SetupStep setupStep4;
				int state;
				TacGameBuild tacGameBuild;
				int num22;
				uint num2;
				switch ((num2 = (uint)(num21 ^ -1451023543)) % 3)
				{
				case 1u:
					setupStep4 = smethod_0(_003CModule_003E.smethod_4<string>(1864759182));
					state = (flag3 ? 1 : 0);
					goto IL_0b8d;
				case 0u:
					break;
				default:
					{
						SetupStep setupStep3 = smethod_0(_003CModule_003E.smethod_4<string>(1864759182));
						string note3;
						if (flag3)
						{
							note3 = _003CModule_003E.smethod_2<string>(-711683748);
						}
						else
						{
							note3 = (TacConfigStore.AdbNeedsRestart(_env) ? _003CModule_003E.smethod_2<string>(1207208367) : _003CModule_003E.smethod_3<string>(845462359));
						}
						setupStep3.Note = note3;
						try
						{
							tacGameBuild = TacGameBuild.Read(_env);
						}
						catch
						{
							tacGameBuild = new TacGameBuild();
						}
						if (tacGameBuild.Installed)
						{
							goto IL_0c88;
						}
						goto IL_0fdb;
					}
					IL_0f70:
					while (true)
					{
						int num31;
						switch ((num2 = (uint)(num22 ^ -1451023543)) % 22)
						{
						case 21u:
						{
							int num40;
							int num41;
							if (!_env.IsVmRunning())
							{
								num40 = -1649637601;
								num41 = -1649637601;
							}
							else
							{
								num40 = -1427100183;
								num41 = -1427100183;
							}
							num22 = num40 ^ ((int)num2 * -1650468881);
							continue;
						}
						case 20u:
						{
							int num36;
							int num37;
							if (!chosenBuild.HasValue)
							{
								num36 = -1211414830;
								num37 = -1211414830;
							}
							else
							{
								num36 = -735645128;
								num37 = -735645128;
							}
							num22 = num36 ^ (int)(num2 * 223699020);
							continue;
						}
						case 19u:
							break;
						case 18u:
						{
							int num29;
							int num30;
							if (!tacGameBuild.Installed)
							{
								num29 = 334792130;
								num30 = 334792130;
							}
							else
							{
								num29 = 206282201;
								num30 = 206282201;
							}
							num22 = num29 ^ (int)(num2 * 1401125814);
							continue;
						}
						case 17u:
							flag5 = flag6;
							num22 = -1671278195;
							continue;
						case 15u:
						{
							tacGameBuild2 = TacGameBuild.ReadLive(_env);
							int num34;
							int num35;
							if (tacGameBuild2 != null)
							{
								num34 = -1971893716;
								num35 = -1971893716;
							}
							else
							{
								num34 = -1512734043;
								num35 = -1512734043;
							}
							num22 = num34 ^ ((int)num2 * -1306643397);
							continue;
						}
						case 14u:
							num22 = (int)((num2 * 464947594) ^ 0x1F89EEE);
							continue;
						case 13u:
							valueOrDefault = chosenBuild.GetValueOrDefault();
							num22 = ((int)num2 * -982083925) ^ 0x74AAB8A1;
							continue;
						case 12u:
							smethod_0(_003CModule_003E.smethod_6<string>(827622891)).State = (flag5 ? StepState.Ready : StepState.Missing);
							num22 = -206637777;
							continue;
						case 11u:
							smethod_0(_003CModule_003E.smethod_2<string>(-408313662)).State = StepState.Missing;
							smethod_0(_003CModule_003E.smethod_6<string>(827622891)).Note = _003CModule_003E.smethod_6<string>(-830127195);
							num22 = -2102067051;
							continue;
						case 10u:
							tacGameBuild = tacGameBuild2;
							num22 = (int)(num2 * 1225626922) ^ -1092795030;
							continue;
						case 9u:
							flag6 = tacGameBuild.Is32Bit;
							num22 = -1897816043;
							continue;
						case 8u:
						{
							int num38;
							int num39;
							if (valueOrDefault != 64)
							{
								num38 = 1586758922;
								num39 = 1586758922;
							}
							else
							{
								num38 = 1543532825;
								num39 = 1543532825;
							}
							num22 = num38 ^ ((int)num2 * -3171745);
							continue;
						}
						case 7u:
						{
							int num32;
							int num33;
							if (valueOrDefault != 32)
							{
								num32 = -1233938296;
								num33 = -1233938296;
							}
							else
							{
								num32 = -170607437;
								num33 = -170607437;
							}
							num22 = num32 ^ ((int)num2 * -752072349);
							continue;
						}
						case 6u:
							chosenBuild = ChosenBuild;
							num22 = -610265717;
							continue;
						case 5u:
							if (!tacGameBuild.Is64Bit)
							{
								num22 = -524300028;
								continue;
							}
							num31 = 1;
							goto IL_0e9b;
						case 4u:
						{
							SetupStep setupStep6 = smethod_0(_003CModule_003E.smethod_5<string>(-1127650048));
							string note5;
							if (flag5)
							{
								if (tacGameBuild.Is64Bit)
								{
									note5 = _003CModule_003E.smethod_6<string>(646862906);
								}
								else
								{
									note5 = ((chosenBuild == 32) ? _003CModule_003E.smethod_4<string>(-749942173) : _003CModule_003E.smethod_3<string>(-891383975));
								}
							}
							else if (chosenBuild == 64)
							{
								note5 = _003CModule_003E.smethod_3<string>(289843544);
							}
							else
							{
								note5 = ((chosenBuild != 32 || !tacGameBuild.Is64Bit) ? _003CModule_003E.smethod_3<string>(693633314) : _003CModule_003E.smethod_5<string>(-975625400));
							}
							setupStep6.Note = note5;
							num22 = -147812746;
							continue;
						}
						case 3u:
							num31 = (tacGameBuild.Is32Bit ? 1 : 0);
							goto IL_0e9b;
						case 2u:
							flag6 = tacGameBuild.Is64Bit;
							num22 = (int)(num2 * 2062409946) ^ -1012798942;
							continue;
						case 0u:
							num22 = (int)(num2 * 777983447) ^ -164718138;
							continue;
						case 16u:
							goto IL_0fdb;
						default:
							{
								try
								{
									if (!tacGameBuild.Installed)
									{
										goto IL_10a3;
									}
									goto IL_10d6;
									IL_10a3:
									int num23 = -2013569094;
									goto IL_10a8;
									IL_10a8:
									while (true)
									{
										switch ((num2 = (uint)(num23 ^ -1451023543)) % 7)
										{
										case 5u:
											smethod_0(_003CModule_003E.smethod_5<string>(-1120767286)).State = StepState.Ready;
											smethod_0(_003CModule_003E.smethod_2<string>(1785313880)).Note = TacDisplayPlan.PictureName(tacLaunchChoice.Picture) + _003CModule_003E.smethod_6<string>(423157220) + TacLaunchPicture.DetailName(tacLaunchChoice.Detail);
											num23 = -560570384;
											continue;
										case 4u:
											num23 = ((int)num2 * -1511045734) ^ 0x523B856C;
											continue;
										case 3u:
											smethod_0(_003CModule_003E.smethod_6<string>(-769791387)).State = StepState.Missing;
											num23 = -241928989;
											continue;
										case 1u:
											smethod_0(_003CModule_003E.smethod_3<string>(-1708966961)).Note = _003CModule_003E.smethod_5<string>(-1838990070);
											num23 = -1684951601;
											continue;
										case 0u:
											break;
										default:
											goto end_IL_0fe3;
										case 6u:
											goto IL_10d6;
										case 2u:
											goto end_IL_0fe3;
										}
										break;
									}
									goto IL_10a3;
									IL_10d6:
									tacLaunchChoice = TacLaunchPicture.Current(_env);
									num23 = -1345161907;
									goto IL_10a8;
									end_IL_0fe3:;
								}
								catch (Exception ex5)
								{
									smethod_0(_003CModule_003E.smethod_2<string>(1785313880)).State = StepState.Unknown;
									while (true)
									{
										IL_1147:
										int num24 = -947900694;
										while (true)
										{
											switch ((num2 = (uint)(num24 ^ -1451023543)) % 3)
											{
											case 1u:
												goto IL_1107;
											default:
												goto end_IL_1129;
											case 0u:
												break;
											case 2u:
												goto end_IL_1129;
											}
											goto IL_1147;
											IL_1107:
											smethod_0(_003CModule_003E.smethod_3<string>(-1708966961)).Note = ex5.Message;
											num24 = -1834557418;
											continue;
											end_IL_1129:
											break;
										}
										break;
									}
								}
								try
								{
									TacController? controller = _controller;
									object obj3;
									if (controller == null)
									{
										obj3 = null;
									}
									else
									{
										obj3 = controller.Config.Read();
										if (obj3 != null)
										{
											goto IL_1171;
										}
									}
									obj3 = new TacDisplayState();
									goto IL_1171;
									IL_123d:
									int num25;
									TacDisplayState tacDisplayState;
									while (true)
									{
										switch ((num2 = (uint)(num25 ^ -1451023543)) % 5)
										{
										case 2u:
											smethod_0(_003CModule_003E.smethod_3<string>(1467676560)).State = (flag4 ? StepState.Ready : StepState.Missing);
											num25 = -214615929;
											continue;
										case 1u:
											break;
										case 0u:
										{
											SetupStep setupStep5 = smethod_0(_003CModule_003E.smethod_2<string>(1428513815));
											string note4;
											if (tacDisplayState.FrameRate < 120)
											{
												if (tacDisplayState.FrameRate <= 0)
												{
													note4 = _003CModule_003E.smethod_5<string>(-1000017009);
												}
												else
												{
													DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(4, 1);
													defaultInterpolatedStringHandler2.AppendFormatted(tacDisplayState.FrameRate);
													defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(988861171));
													note4 = defaultInterpolatedStringHandler2.ToStringAndClear();
												}
											}
											else
											{
												note4 = _003CModule_003E.smethod_2<string>(1514834327);
											}
											setupStep5.Note = note4;
											num25 = -1745434668;
											continue;
										}
										default:
											goto end_IL_1151;
										case 3u:
											goto IL_1263;
										case 4u:
											goto end_IL_1151;
										}
										break;
									}
									int num26 = ((tacDisplayState.MaxFrameRate >= 240) ? 1 : 0);
									goto IL_11bd;
									IL_11bd:
									flag4 = (byte)num26 != 0;
									num25 = -1315261693;
									goto IL_123d;
									IL_1263:
									num25 = -389333417;
									goto IL_123d;
									IL_1171:
									tacDisplayState = (TacDisplayState)obj3;
									if (tacDisplayState.FrameRate < 120)
									{
										num26 = 0;
										goto IL_11bd;
									}
									goto IL_1263;
									end_IL_1151:;
								}
								catch (Exception ex6)
								{
									while (true)
									{
										IL_12aa:
										int num27 = -518516336;
										while (true)
										{
											switch ((num2 = (uint)(num27 ^ -1451023543)) % 3)
											{
											case 2u:
												goto IL_1270;
											case 0u:
												break;
											default:
												smethod_0(_003CModule_003E.smethod_6<string>(2108026738)).Note = ex6.Message;
												goto end_IL_128c;
											}
											goto IL_12aa;
											IL_1270:
											smethod_0(_003CModule_003E.smethod_5<string>(-1031411399)).State = StepState.Unknown;
											num27 = -1077871436;
											continue;
											end_IL_128c:
											break;
										}
										break;
									}
								}
								smethod_0(_003CModule_003E.smethod_5<string>(1123376972)).State = StepState.Unknown;
								while (true)
								{
									int num28 = -1465023555;
									while (true)
									{
										switch ((num2 = (uint)(num28 ^ -1451023543)) % 3)
										{
										case 1u:
											goto IL_12e9;
										case 2u:
											break;
										default:
											return steps;
										}
										break;
										IL_12e9:
										smethod_0(_003CModule_003E.smethod_5<string>(1123376972)).Note = _003CModule_003E.smethod_6<string>(1189390300);
										num28 = -1690488495;
									}
								}
							}
							IL_0e9b:
							flag6 = (byte)num31 != 0;
							num22 = -1719122046;
							continue;
						}
						break;
					}
					goto IL_0c88;
					IL_0c88:
					smethod_0(_003CModule_003E.smethod_3<string>(-1840443365)).State = (tacGameBuild.Installed ? StepState.Ready : StepState.Missing);
					smethod_0(_003CModule_003E.smethod_6<string>(285095497)).Note = (tacGameBuild.Installed ? (_003CModule_003E.smethod_3<string>(1042676965) + tacGameBuild.Version) : _003CModule_003E.smethod_2<string>(-1564524688));
					num22 = -1090272591;
					goto IL_0f70;
					IL_0fdb:
					num22 = -992309714;
					goto IL_0f70;
				}
				break;
				IL_0b8d:
				setupStep4.State = (StepState)state;
				num21 = -1275071215;
			}
		}
		SetupStep smethod_0(string id)
		{
			string id2 = default;
			while (true)
			{
				int num42 = 486893171;
				while (true)
				{
					uint num43;
					switch ((num43 = (uint)(num42 ^ 0x4AAF3723)) % 3)
					{
					case 1u:
						goto IL_0008;
					case 0u:
						break;
					default:
						return steps.First((SetupStep s) => s.Id == id2);
					}
					break;
					IL_0008:
					id2 = id;
					num42 = ((int)num43 * -1939606464) ^ 0x36BF2375;
				}
			}
		}
	}

	public static (bool Fits, string Note) SizeVerdict(VmSize size, PcSpec pc, VmSize recommended)
	{
		if (TacVmSize.Warnings(size, pc).Count != 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 2);
			defaultInterpolatedStringHandler.AppendFormatted(size);
			defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-220366775));
			defaultInterpolatedStringHandler.AppendFormatted(recommended);
			return (Fits: false, Note: defaultInterpolatedStringHandler.ToStringAndClear());
		}
		return (Fits: true, Note: size.ToString());
	}

	public static bool NeedsApk(List<SetupStep> steps)
	{
		if (steps.First((SetupStep s) => s.Id == _003CModule_003E.smethod_6<string>(285095497)).Ready)
		{
			return !steps.First((SetupStep s) => s.Id == _003CModule_003E.smethod_6<string>(827622891)).Ready;
		}
		return true;
	}

	public static JobProgress NewProgress()
	{
		return new JobProgress(new JobProgress.Step(_003CModule_003E.smethod_3<string>(1969323597), 1.0), new JobProgress.Step(_003CModule_003E.smethod_3<string>(-863730893), 2.0), new JobProgress.Step(_003CModule_003E.smethod_2<string>(1008292175), 6.0), new JobProgress.Step(_003CModule_003E.smethod_5<string>(890450813), 10.0), new JobProgress.Step(_003CModule_003E.smethod_3<string>(69656135), 45.0), new JobProgress.Step(_003CModule_003E.smethod_4<string>(-1856398536), 10.0), new JobProgress.Step(_003CModule_003E.smethod_2<string>(-557870768), 8.0), new JobProgress.Step(_003CModule_003E.smethod_3<string>(-312792357), 3.0), new JobProgress.Step(_003CModule_003E.smethod_3<string>(-226701514), 4.0), new JobProgress.Step(_003CModule_003E.smethod_6<string>(-533723578), 2.0), new JobProgress.Step(_003CModule_003E.smethod_5<string>(-1528058012), 1.0));
	}

	public void FixAll(Action<string> log, string? apkPath = null, TacScalePreset preferredScale = TacScalePreset.P2K, JobProgress? progress = null)
	{
		_003C_003Ec__DisplayClass27_0 CS_0024_003C_003E8__locals33 = new _003C_003Ec__DisplayClass27_0();
		TacEnvironment tacEnvironment = _env ?? throw new TacException(_003CModule_003E.smethod_5<string>(-409427264));
		TacController controller = _controller;
		CS_0024_003C_003E8__locals33.p = progress ?? NewProgress();
		bool prefers64Bit = default;
		_003C_003Ec__DisplayClass27_1 obj = default;
		bool ready = default;
		List<SetupStep> list = default;
		TacGpuRouteState tacGpuRouteState = default;
		TacGameInstaller tacGameInstaller = default;
		TacAdb tacAdb = default;
		string value = default;
		TacAdb adb = default;
		bool flag2 = default;
		TacLaunchChoice tacLaunchChoice = default;
		VmSize vmSize = default;
		string text = default;
		TacDisplayState tacDisplayState = default;
		SetupStep setupStep = default;
		SetupStep setupStep2 = default;
		while (true)
		{
			int num = -1905877567;
			while (true)
			{
				bool flag;
				string message;
				int num9;
				uint num2;
				switch ((num2 = (uint)(num ^ -2065116886)) % 31)
				{
				case 30u:
				{
					int num41;
					int num42;
					if (apkPath != null)
					{
						num41 = 1126436897;
						num42 = 1126436897;
					}
					else
					{
						num41 = 385432514;
						num42 = 385432514;
					}
					num = num41 ^ (int)(num2 * 1804065002);
					continue;
				}
				case 29u:
				{
					int num45;
					if (!TacConfigStore.AdbNeedsRestart(tacEnvironment))
					{
						num = -590797955;
						num45 = -590797955;
					}
					else
					{
						num = -1056280361;
						num45 = -1056280361;
					}
					continue;
				}
				case 27u:
					if (!prefers64Bit)
					{
						num = (int)(num2 * 2063587914) ^ -451851585;
						continue;
					}
					flag = !obj.info.Has64;
					goto IL_00b0;
				case 8u:
					ready = list.First((SetupStep s) => s.Id == _003CModule_003E.smethod_2<string>(-1718337668)).Ready;
					num = -720091863;
					continue;
				case 26u:
					if (!prefers64Bit)
					{
						num = (int)(num2 * 1766429296) ^ -1147147987;
						continue;
					}
					message = _003CModule_003E.smethod_6<string>(-498527690);
					goto IL_11ad;
				case 25u:
					log(_003CModule_003E.smethod_3<string>(-1319218028));
					CS_0024_003C_003E8__locals33.p.Done(1, _003CModule_003E.smethod_6<string>(234815657));
					num = -593646044;
					continue;
				case 24u:
				{
					tacGpuRouteState = TacGpuRouting.EnsureHighPerformance(tacEnvironment, log);
					int num43;
					int num44;
					if (!tacGpuRouteState.Ready)
					{
						num43 = 1329379815;
						num44 = 1329379815;
					}
					else
					{
						num43 = 984494596;
						num44 = 984494596;
					}
					num = num43 ^ (int)(num2 * 800247895);
					continue;
				}
				case 23u:
				{
					int num7;
					int num8;
					if (TacConfigStore.EnsureAdbEnabled())
					{
						num7 = 93435330;
						num8 = 93435330;
					}
					else
					{
						num7 = 1724582888;
						num8 = 1724582888;
					}
					num = num7 ^ ((int)num2 * -1296768991);
					continue;
				}
				case 22u:
				{
					int num3;
					int num4;
					if (new TacPubgRecovery(tacEnvironment, controller, tacGameInstaller).InspectLive(tacAdb).SurvivingBytes < 52428800L)
					{
						num3 = -146473250;
						num4 = -146473250;
					}
					else
					{
						num3 = -1991584546;
						num4 = -1991584546;
					}
					num = num3 ^ (int)(num2 * 1501932357);
					continue;
				}
				case 21u:
					tacGameInstaller = new TacGameInstaller(tacEnvironment, controller, new TacBridge(tacEnvironment));
					tacGameInstaller.PrepareQuickInstalls();
					num = ((int)num2 * -5349053) ^ -277365741;
					continue;
				case 19u:
					log(ready ? (_003CModule_003E.smethod_6<string>(767781961) + (prefers64Bit ? _003CModule_003E.smethod_4<string>(-676822989) : _003CModule_003E.smethod_6<string>(1268105971)) + _003CModule_003E.smethod_6<string>(-834660301)) : _003CModule_003E.smethod_4<string>(48109692));
					num = -1090700379;
					continue;
				case 17u:
					CS_0024_003C_003E8__locals33.p.Done(0, tacGpuRouteState.Summary);
					CS_0024_003C_003E8__locals33.p.Start(1);
					num = -264068373;
					continue;
				case 16u:
					CS_0024_003C_003E8__locals33.p.Start(0);
					num = (int)(num2 * 1202806602) ^ -1486765232;
					continue;
				case 15u:
					obj.CS_0024_003C_003E8__locals1 = CS_0024_003C_003E8__locals33;
					num = (int)(num2 * 605248899) ^ -203773132;
					continue;
				case 11u:
					tacAdb = StartTac(controller, tacEnvironment, obj.CS_0024_003C_003E8__locals1.p, log);
					num = ((int)num2 * -1384428993) ^ -747126172;
					continue;
				case 10u:
					flag = !obj.info.Has32;
					goto IL_00b0;
				case 9u:
					obj.CS_0024_003C_003E8__locals1.p.Start(3, obj.info.SizeText);
					num = ((int)num2 * -1662919383) ^ 0x768E359F;
					continue;
				case 7u:
					obj.info = TacGameInstaller.Inspect(apkPath);
					num = -1103974325;
					continue;
				case 6u:
					list = Check();
					tacAdb = null;
					if (NeedsApk(list))
					{
						num = (int)(num2 * 1602486239) ^ -94078157;
						continue;
					}
					goto IL_0719;
				case 5u:
					prefers64Bit = Prefers64Bit;
					num = ((int)num2 * -1451500865) ^ 0xBD117BD;
					continue;
				case 4u:
					tacGameInstaller.InstallPackage(obj.info, !prefers64Bit, log, obj._003CFixAll_003Eb__5);
					num = (int)((num2 * 1846738262) ^ 0x4903397A);
					continue;
				case 3u:
					log(_003CModule_003E.smethod_4<string>(2053981450));
					num = -1572945911;
					continue;
				case 2u:
				{
					int num5;
					int num6;
					if (ready)
					{
						num5 = -192446062;
						num6 = -192446062;
					}
					else
					{
						num5 = -870944266;
						num6 = -870944266;
					}
					num = num5 ^ ((int)num2 * -491341248);
					continue;
				}
				case 1u:
					obj = new _003C_003Ec__DisplayClass27_1();
					num = ((int)num2 * -1865789515) ^ -583358371;
					continue;
				case 13u:
					break;
				case 0u:
					message = _003CModule_003E.smethod_4<string>(1198182854);
					goto IL_11ad;
				case 12u:
					throw new TacException(_003CModule_003E.smethod_5<string>(1568824831));
				default:
					value = Regex.Match(tacAdb.Shell(_003CModule_003E.smethod_6<string>(-1907352966), _003CModule_003E.smethod_5<string>(-567246925), _003CModule_003E.smethod_3<string>(2129524563)).Output, _003CModule_003E.smethod_2<string>(-214856376)).Groups[1].Value;
					try
					{
						TacPubgRecovery.KeepApk(apkPath, (value.Length > 0) ? value : _003CModule_003E.smethod_6<string>(926203059), log);
					}
					catch (Exception ex) when ((ex is TacException || ex is IOException) ? true : false)
					{
						log(_003CModule_003E.smethod_5<string>(-885545610) + ex.Message);
					}
					log(_003CModule_003E.smethod_6<string>(-1909659121));
					goto IL_0777;
				case 18u:
					throw new TacException(_003CModule_003E.smethod_6<string>(-714483563));
				case 20u:
					throw new TacException(_003CModule_003E.smethod_5<string>(-1034430819));
				case 28u:
					{
						throw new TacException(_003CModule_003E.smethod_5<string>(249990101));
					}
					IL_0719:
					CS_0024_003C_003E8__locals33.p.Skip(3, _003CModule_003E.smethod_3<string>(881273066));
					num9 = -931202393;
					goto IL_0734;
					IL_0734:
					while (true)
					{
						switch ((num2 = (uint)(num9 ^ -2065116886)) % 12)
						{
						case 11u:
							break;
						case 10u:
							CS_0024_003C_003E8__locals33.p.Start(5, _003CModule_003E.smethod_5<string>(1984809971));
							num9 = -906204040;
							continue;
						case 9u:
							goto IL_05f0;
						case 8u:
							obj.CS_0024_003C_003E8__locals1.p.Done(4, _003CModule_003E.smethod_3<string>(1164578515) + ((value.Length > 0) ? (value + _003CModule_003E.smethod_4<string>(-1214385545)) : "") + (prefers64Bit ? _003CModule_003E.smethod_6<string>(-1690654776) : _003CModule_003E.smethod_6<string>(1268105971)));
							num9 = -2120243069;
							continue;
						case 6u:
							goto IL_0680;
						case 5u:
							CS_0024_003C_003E8__locals33.p.Skip(4, _003CModule_003E.smethod_5<string>(-308721389));
							num9 = -2120243069;
							continue;
						case 3u:
							adb = tacAdb;
							num9 = (int)(num2 * 2069158437) ^ -1577220626;
							continue;
						case 2u:
							log(_003CModule_003E.smethod_3<string>(1731189413));
							controller.LaunchPackage(_003CModule_003E.smethod_6<string>(-410745807));
							num9 = -691067303;
							continue;
						case 1u:
							tacAdb = StartTac(controller, tacEnvironment, CS_0024_003C_003E8__locals33.p, log);
							num9 = (int)(num2 * 1964020035) ^ -1709950213;
							continue;
						case 0u:
							goto end_IL_0734;
						case 4u:
							goto IL_0777;
						default:
							goto IL_077e;
						}
						if (tacEnvironment.IsVmRunning())
						{
							num9 = ((int)num2 * -1360151918) ^ -852709234;
							continue;
						}
						goto IL_1153;
						IL_077e:
						IDisposable disposable = CS_0024_003C_003E8__locals33.p.Ticking(5, (TimeSpan t) => ((string Note, double? Fraction))(Note: _003CModule_003E.smethod_4<string>(-325419073) + JobProgress.Took(t), Fraction: JobProgress.Eased(t, TimeSpan.FromSeconds(40.0))));
						try
						{
							Stopwatch stopwatch = Stopwatch.StartNew();
							while (true)
							{
								IL_08ae:
								int num10 = -1057815728;
								while (true)
								{
									switch ((num2 = (uint)(num10 ^ -2065116886)) % 8)
									{
									case 7u:
										Thread.Sleep(3000);
										num10 = -157659266;
										continue;
									case 5u:
										Thread.Sleep(5000);
										num10 = -1123225348;
										continue;
									case 4u:
									{
										int num13;
										if (!(stopwatch.Elapsed < TimeSpan.FromMinutes(3.0)))
										{
											num10 = -1174770953;
											num13 = -1174770953;
										}
										else
										{
											num10 = -1481842806;
											num13 = -1481842806;
										}
										continue;
									}
									case 2u:
										num10 = (int)(num2 * 899825435) ^ -1938458720;
										continue;
									case 1u:
									{
										int num14;
										int num15;
										if (!controller.Config.HasPubgSettings())
										{
											num14 = 1436813529;
											num15 = 1436813529;
										}
										else
										{
											num14 = 2109586723;
											num15 = 2109586723;
										}
										num10 = num14 ^ ((int)num2 * -1562568780);
										continue;
									}
									case 0u:
									{
										int num11;
										int num12;
										if (SafeIsRunning(adb))
										{
											num11 = 379990371;
											num12 = 379990371;
										}
										else
										{
											num11 = 2056474733;
											num12 = 2056474733;
										}
										num10 = num11 ^ ((int)num2 * -1414565073);
										continue;
									}
									default:
										goto end_IL_087c;
									case 3u:
										break;
									case 6u:
										goto end_IL_087c;
									}
									goto IL_08ae;
									continue;
									end_IL_087c:
									break;
								}
								break;
							}
						}
						finally
						{
							if (disposable != null)
							{
								while (true)
								{
									IL_08f0:
									int num16 = -1235494111;
									while (true)
									{
										switch ((num2 = (uint)(num16 ^ -2065116886)) % 3)
										{
										case 1u:
											goto IL_08bd;
										default:
											goto end_IL_08d2;
										case 0u:
											break;
										case 2u:
											goto end_IL_08d2;
										}
										goto IL_08f0;
										IL_08bd:
										disposable.Dispose();
										num16 = ((int)num2 * -111315379) ^ -890979237;
										continue;
										end_IL_08d2:
										break;
									}
									break;
								}
							}
						}
						flag2 = controller.Config.HasPubgSettings();
						goto IL_0c96;
						IL_0c96:
						int num17 = -1650353763;
						goto IL_1074;
						IL_1074:
						while (true)
						{
							TacDisplayState tacDisplayState2;
							switch ((num2 = (uint)(num17 ^ -2065116886)) % 51)
							{
							case 50u:
								CS_0024_003C_003E8__locals33.p.Done(8, TacDisplayPlan.PictureName(tacLaunchChoice.Picture) + _003CModule_003E.smethod_6<string>(423157220) + TacLaunchPicture.DetailName(tacLaunchChoice.Detail));
								num17 = -1637744815;
								continue;
							case 49u:
								CS_0024_003C_003E8__locals33.p.Done(10, vmSize.ToString());
								num17 = ((int)num2 * -1365995432) ^ 0x1090D54F;
								continue;
							case 48u:
								CS_0024_003C_003E8__locals33.p.Start(6);
								num17 = ((int)num2 * -1566074586) ^ 0x3EB9C5D;
								continue;
							case 47u:
								break;
							case 46u:
								CS_0024_003C_003E8__locals33.p.Skip(7, _003CModule_003E.smethod_3<string>(-621345022));
								num17 = -1333309162;
								continue;
							case 45u:
								CS_0024_003C_003E8__locals33.p.Start(8);
								num17 = -1120210605;
								continue;
							case 44u:
								Thread.Sleep(2000);
								num17 = ((int)num2 * -704928779) ^ -1043522391;
								continue;
							case 42u:
								goto IL_0a30;
							case 41u:
								log(_003CModule_003E.smethod_5<string>(-245568763));
								num17 = -2120597405;
								continue;
							case 39u:
								CS_0024_003C_003E8__locals33.p.Skip(9, _003CModule_003E.smethod_6<string>(1189390300));
								num17 = -1013373474;
								continue;
							case 38u:
								goto IL_0ab8;
							case 37u:
								num17 = (int)((num2 * 994328369) ^ 0x64FFCE3B);
								continue;
							case 36u:
								num17 = (int)(num2 * 1847201523) ^ -1876071326;
								continue;
							case 34u:
								log(_003CModule_003E.smethod_5<string>(-1450535978));
								num17 = -421111864;
								continue;
							case 33u:
								goto IL_0b1c;
							case 32u:
								num17 = ((int)num2 * -270507573) ^ -1468255167;
								continue;
							case 31u:
							{
								int num24;
								int num25;
								if (controller.CloseClean(log, (CloseStage stage, StageStatus status, string _) =>
								{
									if (status == StageStatus.Running)
									{
										while (true)
										{
											int num46 = -1361755191;
											while (true)
											{
												uint num47;
												switch ((num47 = (uint)(num46 ^ -150378606)) % 3)
												{
												case 1u:
													goto IL_0006;
												default:
													return;
												case 2u:
													break;
												case 0u:
													return;
												}
												break;
												IL_0006:
												CS_0024_003C_003E8__locals33.p.Update(6, CloseStages.Title(stage));
												num46 = (int)(num47 * 28616874) ^ -953387797;
											}
										}
									}
								}))
								{
									num24 = -37932380;
									num25 = -37932380;
								}
								else
								{
									num24 = -905179404;
									num25 = -905179404;
								}
								num17 = num24 ^ (int)(num2 * 435741107);
								continue;
							}
							case 30u:
								text = controller.PinWindow(log);
								num17 = (int)((num2 * 1935185865) ^ 0x6FA1B1F4);
								continue;
							case 29u:
								goto IL_0bab;
							case 28u:
							{
								int num22;
								int num23;
								if (TacLaunchPicture.Saved)
								{
									num22 = 323007423;
									num23 = 323007423;
								}
								else
								{
									num22 = 750314378;
									num23 = 750314378;
								}
								num17 = num22 ^ (int)(num2 * 1512428919);
								continue;
							}
							case 27u:
								goto IL_0c01;
							case 26u:
								num17 = (int)((num2 * 534906453) ^ 0x5976963);
								continue;
							case 25u:
							{
								int num30;
								int num31;
								if (!tacDisplayState.Pinned)
								{
									num30 = 150088469;
									num31 = 150088469;
								}
								else
								{
									num30 = 1065554729;
									num31 = 1065554729;
								}
								num17 = num30 ^ ((int)num2 * -1508249077);
								continue;
							}
							case 24u:
							{
								int num28;
								int num29;
								if (setupStep.State != StepState.Missing)
								{
									num28 = -446869257;
									num29 = -446869257;
								}
								else
								{
									num28 = -1621350095;
									num29 = -1621350095;
								}
								num17 = num28 ^ (int)(num2 * 1159799856);
								continue;
							}
							case 23u:
								goto end_IL_1074;
							case 22u:
								vmSize = TacVmSize.Apply(tacEnvironment, TacVmSize.Recommend(TacVmSize.Pc, TacVmSize.Read(tacEnvironment).Max), log);
								num17 = ((int)num2 * -95615176) ^ -690857112;
								continue;
							case 21u:
								tacDisplayState2 = new TacDisplayState();
								goto IL_0cd6;
							case 20u:
								CS_0024_003C_003E8__locals33.p.Skip(10, setupStep2.Note);
								num17 = ((int)num2 * -659775529) ^ -63590789;
								continue;
							case 19u:
								CS_0024_003C_003E8__locals33.p.Done(10, setupStep2.Note);
								num17 = -1495656450;
								continue;
							case 18u:
							{
								int num26;
								int num27;
								if (controller.Config.Read().Pinned)
								{
									num26 = -1307691683;
									num27 = -1307691683;
								}
								else
								{
									num26 = -1173089754;
									num27 = -1173089754;
								}
								num17 = num26 ^ (int)(num2 * 1015889601);
								continue;
							}
							case 17u:
								CS_0024_003C_003E8__locals33.p.Skip(5, _003CModule_003E.smethod_5<string>(313746611));
								num17 = -701103858;
								continue;
							case 16u:
								CS_0024_003C_003E8__locals33.p.Start(9);
								num17 = -1460364067;
								continue;
							case 15u:
								if (!controller.Config.HasPubgSettings())
								{
									num17 = (int)((num2 * 169894195) ^ 0x41E18779);
									continue;
								}
								tacDisplayState2 = controller.Config.Read();
								goto IL_0cd6;
							case 14u:
							{
								JobProgress jobProgress = CS_0024_003C_003E8__locals33.p;
								DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(18, 2);
								defaultInterpolatedStringHandler.AppendFormatted(tacDisplayState.Width);
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1041104374));
								defaultInterpolatedStringHandler.AppendFormatted(tacDisplayState.Height);
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1912239028));
								jobProgress.Done(7, defaultInterpolatedStringHandler.ToStringAndClear());
								num17 = -902651754;
								continue;
							}
							case 13u:
								tacLaunchChoice = TacLaunchPicture.Save(TacLaunchPicture.Load() with
								{
									Picture = preferredScale
								});
								num17 = (int)((num2 * 893310835) ^ 0x2013AB3D);
								continue;
							case 12u:
								setupStep = list.First((SetupStep s) => s.Id == _003CModule_003E.smethod_5<string>(-1120767286));
								num17 = -1610470380;
								continue;
							case 11u:
								goto IL_0e8c;
							case 10u:
								CS_0024_003C_003E8__locals33.p.Skip(8, setupStep.Note);
								num17 = (int)((num2 * 314274153) ^ 0x751CEB6B);
								continue;
							case 9u:
								CS_0024_003C_003E8__locals33.p.Start(10);
								num17 = ((int)num2 * -883191187) ^ 0x2ADCDBFE;
								continue;
							case 8u:
								log(_003CModule_003E.smethod_5<string>(-798001375) + setupStep.Note);
								num17 = -1435238355;
								continue;
							case 7u:
								CS_0024_003C_003E8__locals33.p.Done(8, setupStep.Note);
								num17 = -240240204;
								continue;
							case 6u:
								log(_003CModule_003E.smethod_3<string>(2125618625) + text);
								CS_0024_003C_003E8__locals33.p.Skip(7, _003CModule_003E.smethod_6<string>(466350360));
								num17 = -898146217;
								continue;
							case 5u:
								log(_003CModule_003E.smethod_4<string>(-1707721680));
								num17 = -701103858;
								continue;
							case 4u:
								CS_0024_003C_003E8__locals33.p.Skip(6, _003CModule_003E.smethod_6<string>(-243832579));
								num17 = -559511024;
								continue;
							case 3u:
							{
								int num20;
								int num21;
								if (text == null)
								{
									num20 = -661502816;
									num21 = -661502816;
								}
								else
								{
									num20 = -2143928136;
									num21 = -2143928136;
								}
								num17 = num20 ^ ((int)num2 * -1851332903);
								continue;
							}
							case 2u:
								log(_003CModule_003E.smethod_3<string>(-904650471));
								num17 = -1394847837;
								continue;
							case 1u:
							{
								int num18;
								int num19;
								if (!controller.Config.HasPubgSettings())
								{
									num18 = 1408684686;
									num19 = 1408684686;
								}
								else
								{
									num18 = 586130041;
									num19 = 586130041;
								}
								num17 = num18 ^ (int)(num2 * 844470559);
								continue;
							}
							case 0u:
								CS_0024_003C_003E8__locals33.p.Done(6, _003CModule_003E.smethod_6<string>(727558089));
								num17 = -1506292934;
								continue;
							case 40u:
								goto IL_1153;
							case 43u:
								throw new TacException(_003CModule_003E.smethod_3<string>(-1385170526));
							default:
								{
									log(_003CModule_003E.smethod_2<string>(-1235619358));
									return;
								}
								IL_0cd6:
								tacDisplayState = tacDisplayState2;
								num17 = -288966194;
								continue;
							}
							CS_0024_003C_003E8__locals33.p.Done(5, flag2 ? _003CModule_003E.smethod_2<string>(-1391560275) : _003CModule_003E.smethod_3<string>(-1081512436));
							int num32;
							if (flag2)
							{
								num17 = -701103858;
								num32 = -701103858;
							}
							else
							{
								num17 = -1066252139;
								num32 = -1066252139;
							}
							continue;
							IL_0e8c:
							list = Check();
							CS_0024_003C_003E8__locals33.p.Start(7);
							int num33;
							if (list.First((SetupStep s) => s.Id == _003CModule_003E.smethod_3<string>(1467676560)).Ready)
							{
								num17 = -804860883;
								num33 = -804860883;
							}
							else
							{
								num17 = -1033025748;
								num33 = -1033025748;
							}
							continue;
							IL_0b1c:
							int num34;
							if (setupStep.State == StepState.Unknown)
							{
								num17 = -870311605;
								num34 = -870311605;
							}
							else
							{
								num17 = -1503001074;
								num34 = -1503001074;
							}
							continue;
							IL_0a30:
							setupStep2 = list.First((SetupStep s) => s.Id == _003CModule_003E.smethod_4<string>(1335183784));
							int num35;
							if (setupStep2.State == StepState.Missing)
							{
								num17 = -1170705894;
								num35 = -1170705894;
							}
							else
							{
								num17 = -656400591;
								num35 = -656400591;
							}
							continue;
							IL_0ab8:
							int num36;
							if (tacEnvironment.IsVmRunning())
							{
								num17 = -1652683994;
								num36 = -1652683994;
							}
							else
							{
								num17 = -268461805;
								num36 = -268461805;
							}
							continue;
							IL_0bab:
							int num37;
							if (CS_0024_003C_003E8__locals33.p.Running == 7)
							{
								num17 = -1228238530;
								num37 = -1228238530;
							}
							else
							{
								num17 = -1333309162;
								num37 = -1333309162;
							}
							continue;
							IL_0c01:
							int num38;
							if (setupStep2.State != StepState.Unknown)
							{
								num17 = -282443347;
								num38 = -282443347;
							}
							else
							{
								num17 = -1829148887;
								num38 = -1829148887;
							}
							continue;
							end_IL_1074:
							break;
						}
						goto IL_0c96;
						IL_1153:
						CS_0024_003C_003E8__locals33.p.Skip(2, _003CModule_003E.smethod_5<string>(866179223));
						num17 = -1224104325;
						goto IL_1074;
						IL_0680:
						int num39;
						if (tacAdb == null)
						{
							num9 = -1318980241;
							num39 = -1318980241;
						}
						else
						{
							num9 = -408180236;
							num39 = -408180236;
						}
						continue;
						IL_05f0:
						int num40;
						if (!controller.Config.HasPubgSettings())
						{
							num9 = -1494085232;
							num40 = -1494085232;
						}
						else
						{
							num9 = -1876416963;
							num40 = -1876416963;
						}
						continue;
						end_IL_0734:
						break;
					}
					goto IL_0719;
					IL_0777:
					num9 = -1441940358;
					goto IL_0734;
					IL_11ad:
					throw new TacException(message);
					IL_00b0:
					if (flag)
					{
						num = -401147657;
						continue;
					}
					goto case 8u;
				}
				break;
			}
		}
	}

	private static TacAdb StartTac(TacController controller, TacEnvironment env, JobProgress p, Action<string> log)
	{
		p.Start(2, env.IsVmRunning() ? _003CModule_003E.smethod_5<string>(144696981) : _003CModule_003E.smethod_3<string>(1966703435));
		IDisposable disposable = p.Ticking(2, (TimeSpan t) => ((string Note, double? Fraction))(Note: _003CModule_003E.smethod_2<string>(-1103687264) + JobProgress.Took(t), Fraction: JobProgress.Eased(t, TimeSpan.FromSeconds(45.0))));
		TacAdb result;
		try
		{
			result = controller.OpenAnchor(log);
		}
		finally
		{
			if (disposable != null)
			{
				while (true)
				{
					IL_0090:
					int num = 57503829;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x323B37AB)) % 3)
						{
						case 1u:
							goto IL_0060;
						default:
							goto end_IL_0073;
						case 0u:
							break;
						case 2u:
							goto end_IL_0073;
						}
						goto IL_0090;
						IL_0060:
						disposable.Dispose();
						num = (int)((num2 * 651425929) ^ 0x2F256FDF);
						continue;
						end_IL_0073:
						break;
					}
					break;
				}
			}
		}
		p.Done(2, _003CModule_003E.smethod_3<string>(1262304329));
		return result;
	}

	private static bool SafeIsRunning(TacAdb adb)
	{
		try
		{
			return adb.IsRunning(_003CModule_003E.smethod_2<string>(-2091374732));
		}
		catch (TacException)
		{
			return false;
		}
	}
}
