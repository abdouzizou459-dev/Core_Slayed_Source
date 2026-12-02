using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace PanelLoop.Core.Tac;

public sealed class TacGameInstaller
{
	public const string SettingsPackage = "com.android.settings";

	private const string Remote = "/data/local/tmp/tac-panel-loop-install.apk";

	private readonly TacEnvironment _env;

	private readonly TacController _controller;

	private readonly TacBridge _bridge;

	public TacGameInstaller(TacEnvironment env, TacController controller, TacBridge bridge)
	{
		_env = env;
		_controller = controller;
		_bridge = bridge;
	}

	public static ApkInfo Inspect(string path)
	{
		ApkInfo apkInfo = new ApkInfo
		{
			Path = path,
			Bytes = new FileInfo(path).Length
		};
		ZipArchive zipArchive = ZipFile.OpenRead(path);
		try
		{
			IEnumerator<ZipArchiveEntry> enumerator = zipArchive.Entries.GetEnumerator();
			try
			{
				ZipArchiveEntry current = default;
				string item = default;
				while (true)
				{
					IL_0134:
					int num;
					int num2;
					if (enumerator.MoveNext())
					{
						num = 943392195;
						num2 = 943392195;
					}
					else
					{
						num = 1316729630;
						num2 = 1316729630;
					}
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num ^ 0x6F2B10AE)) % 7)
						{
						case 5u:
							num = 943392195;
							continue;
						case 4u:
						{
							current = enumerator.Current;
							int num6;
							if (!current.FullName.StartsWith(_003CModule_003E.smethod_2<string>(1434712645), StringComparison.Ordinal))
							{
								num = 234925282;
								num6 = 234925282;
							}
							else
							{
								num = 80164517;
								num6 = 80164517;
							}
							continue;
						}
						case 2u:
						{
							int num4;
							int num5;
							if (!apkInfo.Abis.Contains(item))
							{
								num4 = -813185682;
								num5 = -813185682;
							}
							else
							{
								num4 = -184798814;
								num5 = -184798814;
							}
							num = num4 ^ (int)(num3 * 8280696);
							continue;
						}
						case 1u:
							apkInfo.Abis.Add(item);
							num = ((int)num3 * -2045802883) ^ 0x50A6CA62;
							continue;
						case 0u:
							item = current.FullName.Split('/')[1];
							num = ((int)num3 * -249793204) ^ 0x47646532;
							continue;
						default:
							goto end_IL_00f7;
						case 3u:
							break;
						case 6u:
							goto end_IL_00f7;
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
				if (enumerator != null)
				{
					while (true)
					{
						IL_017a:
						int num7 = 529002887;
						while (true)
						{
							uint num3;
							switch ((num3 = (uint)(num7 ^ 0x6F2B10AE)) % 3)
							{
							case 1u:
								goto IL_0148;
							default:
								goto end_IL_015c;
							case 2u:
								break;
							case 0u:
								goto end_IL_015c;
							}
							goto IL_017a;
							IL_0148:
							enumerator.Dispose();
							num7 = ((int)num3 * -53615808) ^ 0x441EBCA1;
							continue;
							end_IL_015c:
							break;
						}
						break;
					}
				}
			}
			return apkInfo;
		}
		finally
		{
			if (zipArchive != null)
			{
				while (true)
				{
					IL_01be:
					int num8 = 1967985537;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num8 ^ 0x6F2B10AE)) % 3)
						{
						case 1u:
							goto IL_018c;
						default:
							goto end_IL_01a0;
						case 0u:
							break;
						case 2u:
							goto end_IL_01a0;
						}
						goto IL_01be;
						IL_018c:
						((IDisposable)zipArchive).Dispose();
						num8 = ((int)num3 * -977597811) ^ 0x3DF11CD6;
						continue;
						end_IL_01a0:
						break;
					}
					break;
				}
			}
		}
	}

	public static JobProgress NewProgress()
	{
		return new JobProgress(new JobProgress.Step(_003CModule_003E.smethod_2<string>(1008292175), 10.0), new JobProgress.Step(_003CModule_003E.smethod_3<string>(-2044958412), 15.0), new JobProgress.Step(_003CModule_003E.smethod_3<string>(69656135), 60.0), new JobProgress.Step(_003CModule_003E.smethod_2<string>(1891895711), 15.0));
	}

	public void Install(string apkPath, bool prefer32, Action<string> log, CancellationToken cancel = default(CancellationToken), JobProgress? progress = null)
	{
		JobProgress p = default;
		ApkInfo info = default;
		TacGameInstaller tacGameInstaller = default;
		while (true)
		{
			int num = -743391248;
			while (true)
			{
				int num8;
				uint num2;
				switch ((num2 = (uint)(num ^ -645180420)) % 12)
				{
				case 11u:
					log(_003CModule_003E.smethod_5<string>(-407735631));
					num = -2114774089;
					continue;
				case 10u:
				{
					int num7;
					if (prefer32)
					{
						num = -1405203951;
						num7 = -1405203951;
					}
					else
					{
						num = -586568847;
						num7 = -586568847;
					}
					continue;
				}
				case 9u:
				{
					p = progress ?? NewProgress();
					info = Inspect(apkPath);
					int num6;
					if (prefer32)
					{
						num = -1631128838;
						num6 = -1631128838;
					}
					else
					{
						num = -1388896798;
						num6 = -1388896798;
					}
					continue;
				}
				case 8u:
					tacGameInstaller = this;
					num = ((int)num2 * -276545435) ^ 0x766C6EA9;
					continue;
				case 6u:
				{
					int num14;
					int num15;
					if (!info.Has32)
					{
						num14 = -1884482690;
						num15 = -1884482690;
					}
					else
					{
						num14 = -1340482080;
						num15 = -1340482080;
					}
					num = num14 ^ ((int)num2 * -1763631573);
					continue;
				}
				case 5u:
					TacConfigStore.RequireAdbReachable(_env);
					num = -1856739717;
					continue;
				case 3u:
					p.Start(0, _env.IsVmRunning() ? _003CModule_003E.smethod_2<string>(1100579963) : _003CModule_003E.smethod_3<string>(1966703435));
					num = -441605841;
					continue;
				case 1u:
				{
					int num12;
					int num13;
					if (!info.Has64)
					{
						num12 = -1908808751;
						num13 = -1908808751;
					}
					else
					{
						num12 = -520020590;
						num13 = -520020590;
					}
					num = num12 ^ ((int)num2 * -1917307825);
					continue;
				}
				case 4u:
					break;
				case 0u:
					throw new TacException(_003CModule_003E.smethod_3<string>(-628431167));
				case 2u:
					throw new TacException(_003CModule_003E.smethod_5<string>(51477752));
				default:
					{
						_controller.LaunchPackage(_003CModule_003E.smethod_2<string>(1888611315));
						IDisposable disposable = p.Ticking(0, (TimeSpan t) => ((string Note, double? Fraction))(Note: _003CModule_003E.smethod_4<string>(473867554) + JobProgress.Took(t), Fraction: JobProgress.Eased(t, TimeSpan.FromSeconds(45.0))));
						try
						{
							WaitForTac(log, cancel);
							while (true)
							{
								IL_0302:
								int num3 = -2027451432;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ -645180420)) % 7)
									{
									case 6u:
										WaitFor(() => tacGameInstaller._bridge.IsRunning(_003CModule_003E.smethod_5<string>(2118601869)), 70, cancel);
										num3 = ((int)num2 * -1640779420) ^ -1639351012;
										continue;
									case 4u:
										_bridge.Sh(TacController.AnchorStart(_bridge.Sh(_003CModule_003E.smethod_4<string>(-1500063331), _003CModule_003E.smethod_2<string>(-758914897), _003CModule_003E.smethod_2<string>(-1824966072))));
										num3 = -430681069;
										continue;
									case 3u:
									{
										int num4;
										if (_bridge.IsRunning(_003CModule_003E.smethod_2<string>(1888611315)))
										{
											num3 = -1603197632;
											num4 = -1603197632;
										}
										else
										{
											num3 = -1563316341;
											num4 = -1563316341;
										}
										continue;
									}
									case 2u:
										log(_003CModule_003E.smethod_5<string>(897333575));
										num3 = -1457633247;
										continue;
									case 1u:
										WaitFor(() => tacGameInstaller._bridge.IsRunning(_003CModule_003E.smethod_6<string>(-716710514)), 20, cancel);
										num3 = (int)(num2 * 1148792803) ^ -1428473005;
										continue;
									default:
										goto end_IL_02d5;
									case 5u:
										break;
									case 0u:
										goto end_IL_02d5;
									}
									goto IL_0302;
									continue;
									end_IL_02d5:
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
									IL_0340:
									int num5 = -1757951827;
									while (true)
									{
										switch ((num2 = (uint)(num5 ^ -645180420)) % 3)
										{
										case 1u:
											goto IL_0310;
										default:
											goto end_IL_0323;
										case 0u:
											break;
										case 2u:
											goto end_IL_0323;
										}
										goto IL_0340;
										IL_0310:
										disposable.Dispose();
										num5 = (int)((num2 * 1581786121) ^ 0x454C210B);
										continue;
										end_IL_0323:
										break;
									}
									break;
								}
							}
						}
						if (!_bridge.IsRunning(_003CModule_003E.smethod_4<string>(604108329)))
						{
							goto IL_03e3;
						}
						goto IL_0486;
					}
					IL_0486:
					p.Done(0, _003CModule_003E.smethod_4<string>(800090752));
					num8 = -813494781;
					goto IL_044c;
					IL_044c:
					while (true)
					{
						switch ((num2 = (uint)(num8 ^ -645180420)) % 10)
						{
						case 9u:
							p.Done(2, prefer32 ? _003CModule_003E.smethod_3<string>(913260678) : _003CModule_003E.smethod_4<string>(571550075));
							log(_003CModule_003E.smethod_5<string>(-2003088609));
							num8 = -1076304298;
							continue;
						case 6u:
							p.Start(3);
							num8 = (int)(num2 * 1207057737) ^ -2079594131;
							continue;
						case 5u:
							_controller.LaunchPackage(_003CModule_003E.smethod_2<string>(-2091374732));
							num8 = -1974971826;
							continue;
						case 4u:
							break;
						case 3u:
							PrepareQuickInstalls();
							num8 = (int)(num2 * 1076838852) ^ -772718124;
							continue;
						case 1u:
							InstallPackage(info, prefer32, log, (int phase, string note, double? f) =>
							{
								if (phase == 1)
								{
									while (true)
									{
										int num16 = -1433094811;
										while (true)
										{
											uint num17;
											switch ((num17 = (uint)(num16 ^ -548351533)) % 4)
											{
											case 2u:
											{
												int num18;
												int num19;
												if (p.Running != 1)
												{
													num18 = 1872293755;
													num19 = 1872293755;
												}
												else
												{
													num18 = 1960076790;
													num19 = 1960076790;
												}
												num16 = num18 ^ ((int)num17 * -1868495316);
												continue;
											}
											case 1u:
												p.Done(1, info.SizeText);
												p.Start(2);
												num16 = ((int)num17 * -859569945) ^ 0x6253EF68;
												continue;
											case 3u:
												break;
											default:
												goto end_IL_0091;
											}
											break;
										}
										continue;
										end_IL_0091:
										break;
									}
								}
								p.Update((phase == 0) ? 1 : 2, note, f);
							});
							num8 = ((int)num2 * -377981290) ^ -1190939873;
							continue;
						case 0u:
							p.Start(1, info.SizeText);
							num8 = (int)(num2 * 678731766) ^ -393958641;
							continue;
						case 8u:
							goto IL_0486;
						default:
						{
							IDisposable disposable = p.Ticking(3, (TimeSpan t) => ((string Note, double? Fraction))(Note: JobProgress.Took(t), Fraction: JobProgress.Eased(t, TimeSpan.FromSeconds(30.0))));
							try
							{
								WaitFor(() => tacGameInstaller._bridge.IsRunning(_003CModule_003E.smethod_5<string>(1217683950)), 180, cancel);
							}
							finally
							{
								if (disposable != null)
								{
									while (true)
									{
										IL_051e:
										int num9 = -714926937;
										while (true)
										{
											switch ((num2 = (uint)(num9 ^ -645180420)) % 3)
											{
											case 1u:
												goto IL_04ee;
											default:
												goto end_IL_0501;
											case 2u:
												break;
											case 0u:
												goto end_IL_0501;
											}
											goto IL_051e;
											IL_04ee:
											disposable.Dispose();
											num9 = ((int)num2 * -1658983301) ^ -1647867249;
											continue;
											end_IL_0501:
											break;
										}
										break;
									}
								}
							}
							Thread.Sleep(4000);
							while (true)
							{
								int num10 = -1893174161;
								while (true)
								{
									switch ((num2 = (uint)(num10 ^ -645180420)) % 8)
									{
									case 7u:
										log(_003CModule_003E.smethod_6<string>(-821803300));
										p.Skip(3, _003CModule_003E.smethod_4<string>(-1220528319));
										num10 = -1706076802;
										continue;
									case 6u:
										p.Done(3, _003CModule_003E.smethod_3<string>(1393780733));
										num10 = -190336196;
										continue;
									case 5u:
										_bridge.ForceStop(_003CModule_003E.smethod_4<string>(604108329));
										num10 = -2090499835;
										continue;
									case 3u:
									{
										int num11;
										if (_bridge.IsRunning(_003CModule_003E.smethod_2<string>(-2091374732)))
										{
											num10 = -625957207;
											num11 = -625957207;
										}
										else
										{
											num10 = -436141861;
											num11 = -436141861;
										}
										continue;
									}
									case 1u:
										log(_003CModule_003E.smethod_3<string>(1196566127));
										num10 = -239062366;
										continue;
									default:
										return;
									case 4u:
										break;
									case 0u:
										return;
									case 2u:
										return;
									}
									break;
								}
							}
						}
						case 7u:
							throw new TacException(_003CModule_003E.smethod_6<string>(-1454586967));
						}
						break;
					}
					goto IL_03e3;
					IL_03e3:
					num8 = -1860536797;
					goto IL_044c;
				}
				break;
			}
		}
	}

	public void InstallPackage(ApkInfo info, bool prefer32, Action<string> log, Action<int, string, double?>? progress = null)
	{
		ApkInfo info2 = default;
		Action<int, string, double?> progress2 = default;
		string text3 = default;
		string abi = default;
		TacGameInstaller tacGameInstaller = default;
		string text = default;
		while (true)
		{
			int num = 2126804394;
			while (true)
			{
				bool flag;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x310ADFE7)) % 15)
				{
				case 14u:
					info2 = info;
					num = (int)(num2 * 629780418) ^ -1216982274;
					continue;
				case 13u:
				{
					log(_003CModule_003E.smethod_6<string>(1835525846) + (prefer32 ? _003CModule_003E.smethod_3<string>(-891383975) : _003CModule_003E.smethod_5<string>(-801260833)) + _003CModule_003E.smethod_5<string>(-1523226940));
					Action<int, string, double?> action = progress2;
					if (action != null)
					{
						action(1, _003CModule_003E.smethod_3<string>(1307689890), 0.0);
						num = 476813309;
						continue;
					}
					goto case 0u;
				}
				case 0u:
				{
					text3 = _bridge.Sh(_003CModule_003E.smethod_5<string>(2046030926), _003CModule_003E.smethod_4<string>(1268230651)).Trim();
					int num6;
					if (text3.Length <= 0)
					{
						num = 326208504;
						num6 = 326208504;
					}
					else
					{
						num = 1986205422;
						num6 = 1986205422;
					}
					continue;
				}
				case 12u:
					_bridge.Sh(_003CModule_003E.smethod_6<string>(-610875411), _003CModule_003E.smethod_5<string>(-1796001865), _003CModule_003E.smethod_4<string>(-1582998539));
					num = 326208504;
					continue;
				case 11u:
				{
					int num5;
					if (text3 != _003CModule_003E.smethod_2<string>(-160686473))
					{
						num = 251224977;
						num5 = 251224977;
					}
					else
					{
						num = 326208504;
						num5 = 326208504;
					}
					continue;
				}
				case 9u:
					abi = (prefer32 ? _003CModule_003E.smethod_2<string>(-1431436135) : _003CModule_003E.smethod_5<string>(-428383917));
					if (!prefer32)
					{
						num = 893019709;
						continue;
					}
					flag = !info2.Has32;
					goto IL_0190;
				case 8u:
					log(_003CModule_003E.smethod_2<string>(-224339602) + info2.SizeText + _003CModule_003E.smethod_5<string>(1180130701));
					num = 1050826640;
					continue;
				case 7u:
					tacGameInstaller = this;
					num = (int)((num2 * 73712420) ^ 0x7534C715);
					continue;
				case 6u:
					progress2 = progress;
					num = ((int)num2 * -1977004618) ^ -2053305194;
					continue;
				case 5u:
					flag = !info2.Has64;
					goto IL_0190;
				case 3u:
				{
					text = WithProgress(() => tacGameInstaller._bridge.Push(info2.Path, _003CModule_003E.smethod_2<string>(-1439947883)), (progress2 == null) ? null : ((Action<TimeSpan>)((TimeSpan elapsed) =>
					{
						long num8 = tacGameInstaller.RemoteSize();
						while (true)
						{
							int num9 = 510954898;
							while (true)
							{
								uint num10;
								switch ((num10 = (uint)(num9 ^ 0x707DC7D7)) % 7)
								{
								case 4u:
									progress2(0, info2.SizeText + _003CModule_003E.smethod_6<string>(423157220) + JobProgress.Took(elapsed), JobProgress.Eased(elapsed, TimeSpan.FromSeconds(40.0)));
									num9 = 75230664;
									continue;
								case 3u:
								{
									int num13;
									int num14;
									if (num8 <= 0L)
									{
										num13 = 891446921;
										num14 = 891446921;
									}
									else
									{
										num13 = 1891167741;
										num14 = 1891167741;
									}
									num9 = num13 ^ (int)(num10 * 257949462);
									continue;
								}
								case 1u:
								{
									Action<int, string, double?> action2 = progress2;
									DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 2);
									defaultInterpolatedStringHandler.AppendFormatted((double)num8 / 1048576.0, _003CModule_003E.smethod_5<string>(880428612));
									defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-1008819542));
									defaultInterpolatedStringHandler.AppendFormatted((double)info2.Bytes / 1048576.0, _003CModule_003E.smethod_3<string>(-246625563));
									defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-251072886));
									action2(0, defaultInterpolatedStringHandler.ToStringAndClear(), (double)num8 / (double)info2.Bytes);
									num9 = 452377400;
									continue;
								}
								case 0u:
								{
									int num11;
									int num12;
									if (info2.Bytes > 0L)
									{
										num11 = -1529135284;
										num12 = -1529135284;
									}
									else
									{
										num11 = -1212932397;
										num12 = -1212932397;
									}
									num9 = num11 ^ ((int)num10 * -103811523);
									continue;
								}
								default:
									return;
								case 2u:
									break;
								case 5u:
									return;
								case 6u:
									return;
								}
								break;
							}
						}
					})), 2000);
					int num7;
					if (!text.Contains(_003CModule_003E.smethod_2<string>(1725315109), StringComparison.OrdinalIgnoreCase))
					{
						num = 1100553487;
						num7 = 1100553487;
					}
					else
					{
						num = 1964676518;
						num7 = 1964676518;
					}
					continue;
				}
				case 4u:
					break;
				case 1u:
					throw new TacException(_003CModule_003E.smethod_5<string>(-124938505) + (prefer32 ? _003CModule_003E.smethod_4<string>(-955740620) : _003CModule_003E.smethod_2<string>(1907762748)) + _003CModule_003E.smethod_6<string>(-590763475));
				default:
				{
					string text2;
					try
					{
						text2 = WithProgress(() => tacGameInstaller._bridge.Sh(_003CModule_003E.smethod_3<string>(-124295421), _003CModule_003E.smethod_4<string>(-1655492583), _003CModule_003E.smethod_6<string>(-1575258583), _003CModule_003E.smethod_3<string>(1105795005), _003CModule_003E.smethod_6<string>(-500259763), abi, _003CModule_003E.smethod_3<string>(-1591102802)), (progress2 == null) ? null : ((Action<TimeSpan>)((TimeSpan elapsed) =>
						{
							progress2(1, tacGameInstaller.InstallPhase(elapsed), JobProgress.Eased(elapsed, TimeSpan.FromMinutes(2.0)));
						})), 4000);
					}
					finally
					{
						if (text3.Length > 0)
						{
							while (true)
							{
								IL_03c2:
								int num3 = 1440280033;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ 0x310ADFE7)) % 4)
									{
									case 2u:
									{
										int num4;
										if (text3 != _003CModule_003E.smethod_5<string>(-863809575))
										{
											num3 = 1703690030;
											num4 = 1703690030;
										}
										else
										{
											num3 = 6617739;
											num4 = 6617739;
										}
										continue;
									}
									case 1u:
										_bridge.Sh(_003CModule_003E.smethod_5<string>(-1143467262), _003CModule_003E.smethod_3<string>(1570642698), text3);
										num3 = 6617739;
										continue;
									default:
										goto end_IL_03a0;
									case 3u:
										break;
									case 0u:
										goto end_IL_03a0;
									}
									goto IL_03c2;
									continue;
									end_IL_03a0:
									break;
								}
								break;
							}
						}
					}
					_bridge.Sh(_003CModule_003E.smethod_5<string>(1217080066), _003CModule_003E.smethod_6<string>(363068851), _003CModule_003E.smethod_5<string>(68382715));
					if (!text2.Contains(_003CModule_003E.smethod_5<string>(441259631), StringComparison.Ordinal))
					{
						num2 = 1723393165u;
						throw new TacException(_003CModule_003E.smethod_3<string>(786464553) + text2.Trim());
					}
					return;
				}
				case 10u:
					{
						throw new TacException(_003CModule_003E.smethod_4<string>(-2098444005) + text.Trim());
					}
					IL_0190:
					if (flag)
					{
						num = 275279493;
						continue;
					}
					goto case 8u;
				}
				break;
			}
		}
	}

	public void PrepareQuickInstalls()
	{
		try
		{
			string text = _bridge.Sh(_003CModule_003E.smethod_3<string>(589464243), _003CModule_003E.smethod_3<string>(1570642698)).Trim();
			if (text.Length <= 0)
			{
				return;
			}
			while (true)
			{
				int num = -1999690918;
				while (true)
				{
					switch ((uint)(num ^ -332252825) % 4u)
					{
					case 3u:
						_bridge.Sh(_003CModule_003E.smethod_6<string>(-610875411), _003CModule_003E.smethod_3<string>(1570642698), _003CModule_003E.smethod_3<string>(1504904496));
						num = -1080164491;
						continue;
					case 1u:
					{
						int num2;
						if (!(text != _003CModule_003E.smethod_6<string>(730359122)))
						{
							num = -1080164491;
							num2 = -1080164491;
						}
						else
						{
							num = -1805777580;
							num2 = -1805777580;
						}
						continue;
					}
					default:
						return;
					case 0u:
						break;
					case 2u:
						return;
					}
					break;
				}
			}
		}
		catch (TacException)
		{
		}
	}

	private static T WithProgress<T>(Func<T> work, Action<TimeSpan>? poll, int everyMs)
	{
		if (poll == null)
		{
			goto IL_001b;
		}
		goto IL_0049;
		IL_001b:
		int num = 1766129573;
		goto IL_0020;
		IL_0020:
		Task<T> task = default;
		Stopwatch stopwatch = default;
		TaskAwaiter<T> awaiter = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x6F72DE5F)) % 6)
			{
			case 3u:
				task = Task.Run(work);
				num = ((int)num2 * -1324557373) ^ -1567091293;
				continue;
			case 0u:
				break;
			case 2u:
				goto IL_0049;
			case 4u:
				return work();
			default:
				try
				{
					poll(stopwatch.Elapsed);
				}
				catch
				{
				}
				goto case 5u;
			case 5u:
				if (task.Wait(everyMs))
				{
					while (true)
					{
						int num3 = 2136060254;
						while (true)
						{
							switch ((num2 = (uint)(num3 ^ 0x6F72DE5F)) % 3)
							{
							case 1u:
								goto IL_007a;
							case 2u:
								break;
							default:
								return awaiter.GetResult();
							}
							break;
							IL_007a:
							awaiter = task.GetAwaiter();
							num3 = ((int)num2 * -1305893648) ^ 0x6DA26F95;
						}
					}
				}
				goto default;
			}
			break;
		}
		goto IL_001b;
		IL_0049:
		stopwatch = Stopwatch.StartNew();
		num = 162844716;
		goto IL_0020;
	}

	private long RemoteSize()
	{
		if (!long.TryParse(_bridge.Sh(_003CModule_003E.smethod_6<string>(-144262655), _003CModule_003E.smethod_3<string>(-1520470025), _003CModule_003E.smethod_3<string>(16541541), _003CModule_003E.smethod_2<string>(-1439947883)).Trim(), out var result))
		{
			return 0L;
		}
		return result;
	}

	private string InstallPhase(TimeSpan elapsed)
	{
		string text = _bridge.Sh(_003CModule_003E.smethod_4<string>(1340724695));
		string text2 = default;
		while (true)
		{
			int num = 1268261725;
			while (true)
			{
				switch ((uint)(num ^ 0x1C1F66DF) % 6u)
				{
				case 4u:
				{
					text2 = JobProgress.Took(elapsed);
					int num3;
					if (text.Contains(_003CModule_003E.smethod_3<string>(2129524563), StringComparison.Ordinal))
					{
						num = 349889079;
						num3 = 349889079;
					}
					else
					{
						num = 758973886;
						num3 = 758973886;
					}
					continue;
				}
				case 3u:
				{
					int num2;
					if (text.Contains(_003CModule_003E.smethod_6<string>(710247186), StringComparison.Ordinal))
					{
						num = 1181117566;
						num2 = 1181117566;
					}
					else
					{
						num = 1354546613;
						num2 = 1354546613;
					}
					continue;
				}
				case 5u:
					break;
				default:
					return _003CModule_003E.smethod_3<string>(-1348502635) + text2;
				case 1u:
					return _003CModule_003E.smethod_5<string>(1480436674) + text2;
				case 2u:
					return _003CModule_003E.smethod_4<string>(655102664) + text2;
				}
				break;
			}
		}
	}

	public void InstallDataFile(string path, Action<string> log)
	{
		string fileName = Path.GetFileName(path);
		string text3 = default;
		string text = default;
		string text2 = default;
		string text4 = default;
		while (true)
		{
			int num = 128120889;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x5D399D28)) % 13)
				{
				case 12u:
				{
					text3 = Path.GetExtension(path).ToLowerInvariant();
					int num4;
					if (text3 == _003CModule_003E.smethod_5<string>(1282768247))
					{
						num = 762462254;
						num4 = 762462254;
					}
					else
					{
						num = 596392323;
						num4 = 596392323;
					}
					continue;
				}
				case 11u:
					num = (int)((num2 * 939451603) ^ 0x318338A3);
					continue;
				case 9u:
				{
					int num5;
					if (text.Contains(_003CModule_003E.smethod_2<string>(1725315109), StringComparison.OrdinalIgnoreCase))
					{
						num = 1312103681;
						num5 = 1312103681;
					}
					else
					{
						num = 1243034638;
						num5 = 1243034638;
					}
					continue;
				}
				case 8u:
					text2 = text4;
					WaitForTac(log, default);
					_bridge.Sh(_003CModule_003E.smethod_5<string>(1970924428), _003CModule_003E.smethod_3<string>(-968114260), text2.Substring(0, text2.LastIndexOf('/')));
					log(_003CModule_003E.smethod_4<string>(-462412244) + fileName + _003CModule_003E.smethod_3<string>(1126147646));
					text = _bridge.Push(path, text2);
					num = 1226109609;
					continue;
				case 7u:
					text4 = _003CModule_003E.smethod_6<string>(-344639698) + fileName;
					num = 2019667855;
					continue;
				case 6u:
					num = (int)((num2 * 1752422460) ^ 0x50C8DC6C);
					continue;
				case 5u:
					text4 = _003CModule_003E.smethod_2<string>(1940653281) + fileName;
					num = 1899077004;
					continue;
				case 2u:
				{
					int num3;
					if (text3 == _003CModule_003E.smethod_2<string>(1273359395))
					{
						num = 1994789233;
						num3 = 1994789233;
					}
					else
					{
						num = 284028545;
						num3 = 284028545;
					}
					continue;
				}
				case 0u:
					_bridge.Sh(_003CModule_003E.smethod_3<string>(583152439), _003CModule_003E.smethod_4<string>(-585283242), text2);
					_bridge.Sync();
					log(fileName + _003CModule_003E.smethod_2<string>(-554216410));
					num = 586282693;
					continue;
				default:
					return;
				case 10u:
					break;
				case 1u:
					throw new TacException(_003CModule_003E.smethod_5<string>(1504828283));
				case 4u:
					throw new TacException(_003CModule_003E.smethod_3<string>(1758496746) + text.Trim());
				case 3u:
					return;
				}
				break;
			}
		}
	}

	private string WaitForTac(Action<string> log, CancellationToken cancel)
	{
		string text = _bridge.Discover();
		if (text == null)
		{
			goto IL_006a;
		}
		goto IL_00c9;
		IL_006a:
		int num = -1286818429;
		goto IL_008d;
		IL_008d:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -636285599)) % 7)
			{
			case 5u:
				text = _bridge.Endpoint;
				num = ((int)num2 * -968645713) ^ -1884235686;
				continue;
			case 4u:
				log(_003CModule_003E.smethod_2<string>(-1193847115));
				WaitFor(() => _bridge.Discover() != null, 300, cancel);
				num = -78002797;
				continue;
			case 3u:
				break;
			case 0u:
				WaitFor(() => _bridge.Sh(_003CModule_003E.smethod_4<string>(542672830), _003CModule_003E.smethod_5<string>(672737984)).Trim() == _003CModule_003E.smethod_6<string>(287401652), 240, cancel);
				num = -887377715;
				continue;
			case 6u:
				goto IL_00c9;
			case 1u:
				throw new TacException(_003CModule_003E.smethod_2<string>(329387126));
			default:
				return text;
			}
			break;
		}
		goto IL_006a;
		IL_00c9:
		int num3;
		if (text == null)
		{
			num = -2127106031;
			num3 = -2127106031;
		}
		else
		{
			num = -140265055;
			num3 = -140265055;
		}
		goto IL_008d;
	}

	private static void WaitFor(Func<bool> ready, int seconds, CancellationToken cancel)
	{
		DateTime dateTime = DateTime.UtcNow.AddSeconds(seconds);
		while (true)
		{
			if (DateTime.UtcNow < dateTime)
			{
				cancel.ThrowIfCancellationRequested();
				try
				{
					if (ready())
					{
						break;
					}
				}
				catch (TacException)
				{
				}
				Thread.Sleep(3000);
				goto IL_0053;
			}
			int num = 1841913256;
			goto IL_0038;
			IL_0038:
			switch ((uint)(num ^ 0xD1C9B4B) % 3u)
			{
			case 1u:
				break;
			default:
				return;
			case 0u:
				goto IL_0053;
			case 2u:
				return;
			}
			continue;
			IL_0053:
			num = 446166651;
			goto IL_0038;
		}
	}
}
