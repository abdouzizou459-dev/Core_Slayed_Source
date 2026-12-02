using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using PanelLoop.Core.Cloud;

namespace PanelLoop.Core.Tac;

public sealed class TacGuard
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass25_0
	{
		public string text;

		internal bool _003CWatch_003Eb__0(string t)
		{
			return text.Contains(t, StringComparison.Ordinal);
		}

		internal bool _003CWatch_003Eb__1(string t)
		{
			return text.Contains(t, StringComparison.Ordinal);
		}
	}

	private static readonly string[] Triggers = new string[3]
	{
		_003CModule_003E.smethod_5<string>(611517029),
		_003CModule_003E.smethod_4<string>(-155844371),
		_003CModule_003E.smethod_5<string>(-970070425)
	};

	private static readonly string[] CleanEnd;

	internal static readonly Regex regex_0;

	private readonly TacEnvironment _env;

	private TacAdb? _adb;

	private DateTime _lastFlush = DateTime.MinValue;

	private bool _wasRunning;

	private bool _sawCleanEnd;

	private bool _sawNormalQuit;

	private int _started;

	private DateTime? _startedAt;

	private TacGpuUse.GpuTally _gpu = new TacGpuUse.GpuTally();

	private int _gpuLooks;

	private int _gpuBusy;

	private TacEngine _renderer;

	private bool _hyperV;

	private DateTime? _pubgSince;

	private DateTime _lastMarketClose = DateTime.MinValue;

	private int _marketBusy;

	private int _marketFails;

	private bool _marketBlocked;

	public TacGuard(TacEnvironment env)
	{
		_env = env;
	}

	public void Start()
	{
		if (Interlocked.Exchange(ref _started, 1) != 1)
		{
			Thread thread = new Thread(Watch);
			thread.IsBackground = true;
			thread.Name = _003CModule_003E.smethod_4<string>(1251646713);
			thread.Start();
		}
	}

	public void Run(CancellationToken stop)
	{
		Interlocked.Exchange(ref _started, 1);
		Watch(stop);
	}

	private void Watch()
	{
		Watch(CancellationToken.None);
	}

	private void Watch(CancellationToken stop)
	{
		TacNoticeTamer.Start();
		string emulatorLog = _env.EmulatorLog;
		long pos = -1L;
		_wasRunning = _env.IsVmRunning();
		int num6 = default;
		DateTime? dateTime = default;
		_003C_003Ec__DisplayClass25_0 obj = default;
		DateTime valueOrDefault2 = default;
		bool flag2 = default;
		DateTime valueOrDefault = default;
		bool flag = default;
		while (true)
		{
			int num = 1947941542;
			while (true)
			{
				int num44;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x45E0264F)) % 8)
				{
				case 7u:
					Warm(0);
					num = (int)(num2 * 1811720517) ^ -540624967;
					continue;
				case 5u:
					_startedAt = _env.VmStartTime();
					num = ((int)num2 * -265796583) ^ -59051008;
					continue;
				case 3u:
					num6 = 0;
					num = 806222867;
					continue;
				case 2u:
					BeginPlay(TacEnvironment.AnyProcess(_003CModule_003E.smethod_2<string>(1513076352)) || TacHostCheck.Read().HypervisorOn);
					num = 1084539916;
					continue;
				case 1u:
				{
					int num45;
					int num46;
					if (_wasRunning)
					{
						num45 = 1419984463;
						num46 = 1419984463;
					}
					else
					{
						num45 = 885071395;
						num46 = 885071395;
					}
					num = num45 ^ ((int)num2 * -1231655081);
					continue;
				}
				case 0u:
					break;
				default:
					try
					{
						FileInfo fileInfo = new FileInfo(emulatorLog);
						while (true)
						{
							IL_09d8:
							int num3 = 199564734;
							while (true)
							{
								int num36;
								switch ((num2 = (uint)(num3 ^ 0x45E0264F)) % 55)
								{
								case 54u:
									_sawNormalQuit = true;
									num3 = (int)((num2 * 1431450060) ^ 0x3EC43434);
									continue;
								case 52u:
									dateTime = _env.VmStartTime();
									num3 = (int)(num2 * 1062157915) ^ -1932149339;
									continue;
								case 51u:
								{
									int num21;
									int num22;
									if (!_wasRunning)
									{
										num21 = 1250668929;
										num22 = 1250668929;
									}
									else
									{
										num21 = 611527925;
										num22 = 611527925;
									}
									num3 = num21 ^ ((int)num2 * -55807903);
									continue;
								}
								case 50u:
								{
									int num19;
									if (Triggers.Any(obj._003CWatch_003Eb__0))
									{
										num3 = 1505730354;
										num19 = 1505730354;
									}
									else
									{
										num3 = 543273006;
										num19 = 543273006;
									}
									continue;
								}
								case 49u:
									_wasRunning = false;
									num3 = (int)((num2 * 101395138) ^ 0x4B01303A);
									continue;
								case 48u:
									KeepMarketClosed();
									num3 = (int)(num2 * 1227772326) ^ -527417823;
									continue;
								case 47u:
									valueOrDefault2 = dateTime.GetValueOrDefault();
									num3 = (int)((num2 * 558433298) ^ 0x213320C8);
									continue;
								case 46u:
									_sawCleanEnd = false;
									num3 = ((int)num2 * -580965068) ^ 0x1014CA14;
									continue;
								case 45u:
									AfterStop();
									num3 = ((int)num2 * -258506661) ^ 0xF325F42;
									continue;
								case 44u:
									_wasRunning = flag2;
									num3 = 1176051099;
									continue;
								case 43u:
									_sawCleanEnd = true;
									num3 = (int)((num2 * 58530425) ^ 0xA92A472);
									continue;
								case 42u:
								{
									int num23;
									int num24;
									if (!(valueOrDefault - valueOrDefault2 > TimeSpan.FromSeconds(20.0)))
									{
										num23 = -2123322932;
										num24 = -2123322932;
									}
									else
									{
										num23 = -1394736433;
										num24 = -1394736433;
									}
									num3 = num23 ^ (int)(num2 * 1264109177);
									continue;
								}
								case 41u:
								{
									int num9;
									int num10;
									if (!dateTime.HasValue)
									{
										num9 = 1560633473;
										num10 = 1560633473;
									}
									else
									{
										num9 = 520136152;
										num10 = 520136152;
									}
									num3 = num9 ^ ((int)num2 * -1321045815);
									continue;
								}
								case 40u:
								{
									int num42;
									if (fileInfo.Length > pos)
									{
										num3 = 1783321381;
										num42 = 1783321381;
									}
									else
									{
										num3 = 582433952;
										num42 = 582433952;
									}
									continue;
								}
								case 39u:
								{
									dateTime = _startedAt;
									int num32;
									int num33;
									if (!dateTime.HasValue)
									{
										num32 = 1330768681;
										num33 = 1330768681;
									}
									else
									{
										num32 = 2006587365;
										num33 = 2006587365;
									}
									num3 = num32 ^ ((int)num2 * -662471725);
									continue;
								}
								case 38u:
								{
									int num17;
									int num18;
									if (flag2)
									{
										num17 = 1939342288;
										num18 = 1939342288;
									}
									else
									{
										num17 = 2087483803;
										num18 = 2087483803;
									}
									num3 = num17 ^ (int)(num2 * 645181083);
									continue;
								}
								case 37u:
								{
									int num12;
									if (!regex_0.IsMatch(obj.text))
									{
										num3 = 582433952;
										num12 = 582433952;
									}
									else
									{
										num3 = 129470280;
										num12 = 129470280;
									}
									continue;
								}
								case 36u:
								{
									int num5;
									if (fileInfo.Length < pos)
									{
										num3 = 331783697;
										num5 = 331783697;
									}
									else
									{
										num3 = 1793417304;
										num5 = 1793417304;
									}
									continue;
								}
								case 35u:
								{
									int num43;
									if (pos < 0L)
									{
										num3 = 102904456;
										num43 = 102904456;
									}
									else
									{
										num3 = 1815170343;
										num43 = 1815170343;
									}
									continue;
								}
								case 34u:
								{
									int num38;
									int num39;
									if (!dateTime.HasValue)
									{
										num38 = 530652133;
										num39 = 530652133;
									}
									else
									{
										num38 = 549062202;
										num39 = 549062202;
									}
									num3 = num38 ^ (int)(num2 * 1272319244);
									continue;
								}
								case 33u:
									AfterStop();
									num3 = ((int)num2 * -226463903) ^ -2041903397;
									continue;
								case 32u:
									pos = 0L;
									num3 = (int)((num2 * 1032919437) ^ 0x6477D99E);
									continue;
								case 31u:
									obj = new _003C_003Ec__DisplayClass25_0();
									num3 = (int)((num2 * 1141538902) ^ 0x6DEC113B);
									continue;
								case 30u:
									pos = fileInfo.Length;
									num3 = ((int)num2 * -9481906) ^ 0x3261A9D6;
									continue;
								case 29u:
									_adb = null;
									_startedAt = DateTime.Now;
									num3 = ((int)num2 * -1139721753) ^ 0x67523461;
									continue;
								case 28u:
								{
									int num28;
									int num29;
									if (!fileInfo.Exists)
									{
										num28 = 1408281795;
										num29 = 1408281795;
									}
									else
									{
										num28 = 1963955573;
										num29 = 1963955573;
									}
									num3 = num28 ^ ((int)num2 * -100255504);
									continue;
								}
								case 27u:
									obj.text = ReadFrom(emulatorLog, ref pos, fileInfo.Length);
									num3 = ((int)num2 * -1594414691) ^ 0x67479310;
									continue;
								case 26u:
								{
									int num27;
									if (_wasRunning)
									{
										num3 = 1430238289;
										num27 = 1430238289;
									}
									else
									{
										num3 = 2068013057;
										num27 = 2068013057;
									}
									continue;
								}
								case 25u:
								{
									int num15;
									int num16;
									if (num6 % 50 != 0)
									{
										num15 = -1431091443;
										num16 = -1431091443;
									}
									else
									{
										num15 = -822488646;
										num16 = -822488646;
									}
									num3 = num15 ^ ((int)num2 * -629680102);
									continue;
								}
								case 24u:
								{
									int num7;
									int num8;
									if (num6 % 25 == 0)
									{
										num7 = -810478011;
										num8 = -810478011;
									}
									else
									{
										num7 = -65988336;
										num8 = -65988336;
									}
									num3 = num7 ^ ((int)num2 * -1096490953);
									continue;
								}
								case 23u:
									valueOrDefault = dateTime.GetValueOrDefault();
									num3 = (int)((num2 * 86772625) ^ 0x2A44B555);
									continue;
								case 22u:
									if (!TacEnvironment.AnyProcess(_003CModule_003E.smethod_2<string>(1513076352)))
									{
										num3 = 91826798;
										continue;
									}
									num36 = 1;
									goto IL_0592;
								case 21u:
								{
									int num40;
									int num41;
									if (flag2)
									{
										num40 = 75779912;
										num41 = 75779912;
									}
									else
									{
										num40 = 112195708;
										num41 = 112195708;
									}
									num3 = num40 ^ ((int)num2 * -343773855);
									continue;
								}
								case 20u:
								{
									int num37;
									if (++num6 % 5 != 0)
									{
										num3 = 516761799;
										num37 = 516761799;
									}
									else
									{
										num3 = 1985196466;
										num37 = 1985196466;
									}
									continue;
								}
								case 19u:
									LookAtGpu();
									num3 = ((int)num2 * -1975114213) ^ 0x60A44129;
									continue;
								case 18u:
									pos = 0L;
									num3 = (int)((num2 * 790848451) ^ 0x35D187D4);
									continue;
								case 17u:
									num36 = (TacHostCheck.Read().HypervisorOn ? 1 : 0);
									goto IL_0592;
								case 16u:
								{
									int num34;
									int num35;
									if (_wasRunning)
									{
										num34 = -747699717;
										num35 = -747699717;
									}
									else
									{
										num34 = -422003816;
										num35 = -422003816;
									}
									num3 = num34 ^ (int)(num2 * 1545055537);
									continue;
								}
								case 15u:
									num3 = (int)((num2 * 1566800134) ^ 0x586A1C3A);
									continue;
								case 14u:
								{
									int num31;
									if (obj.text.Contains(_003CModule_003E.smethod_6<string>(1132597842), StringComparison.Ordinal))
									{
										num3 = 135196870;
										num31 = 135196870;
									}
									else
									{
										num3 = 1618763666;
										num31 = 1618763666;
									}
									continue;
								}
								case 13u:
								{
									int num30;
									if (!flag2)
									{
										num3 = 910340436;
										num30 = 910340436;
									}
									else
									{
										num3 = 45770128;
										num30 = 45770128;
									}
									continue;
								}
								case 12u:
									ThreadPool.QueueUserWorkItem((object? _) =>
									{
										try
										{
											TacCorePin.PinEarly();
										}
										catch
										{
										}
									});
									num3 = 516761799;
									continue;
								case 11u:
								{
									DateTime valueOrDefault3 = dateTime.GetValueOrDefault();
									int num25;
									int num26;
									if (DateTime.Now - valueOrDefault3 > TimeSpan.FromMinutes(1.0))
									{
										num25 = 1201108416;
										num26 = 1201108416;
									}
									else
									{
										num25 = 279062134;
										num26 = 279062134;
									}
									num3 = num25 ^ ((int)num2 * -582439545);
									continue;
								}
								case 10u:
									dateTime = _startedAt;
									num3 = ((int)num2 * -1282688897) ^ -1309634853;
									continue;
								case 9u:
									flag2 = _env.IsVmRunning();
									num3 = ((int)num2 * -826122765) ^ 0x228DE84C;
									continue;
								case 8u:
								{
									int num20;
									if (!_wasRunning)
									{
										num3 = 2060349471;
										num20 = 2060349471;
									}
									else
									{
										num3 = 995739558;
										num20 = 995739558;
									}
									continue;
								}
								case 7u:
								{
									int num13;
									int num14;
									if (!_wasRunning)
									{
										num13 = -1210892526;
										num14 = -1210892526;
									}
									else
									{
										num13 = -774803666;
										num14 = -774803666;
									}
									num3 = num13 ^ ((int)num2 * -1354958674);
									continue;
								}
								case 6u:
									Warm(5000);
									num3 = (int)((num2 * 1991120051) ^ 0x7D9CEA59);
									continue;
								case 5u:
								{
									int num11;
									if (!flag2)
									{
										num3 = 551702966;
										num11 = 551702966;
									}
									else
									{
										num3 = 1530123480;
										num11 = 1530123480;
									}
									continue;
								}
								case 4u:
									_sawNormalQuit = false;
									num3 = ((int)num2 * -396315802) ^ 0x1EB55B8C;
									continue;
								case 3u:
									Flush(obj.text.Contains(_003CModule_003E.smethod_3<string>(-1631379492), StringComparison.Ordinal) || obj.text.Contains(_003CModule_003E.smethod_2<string>(102437791), StringComparison.Ordinal));
									num3 = 543273006;
									continue;
								case 2u:
								{
									int num4;
									if (CleanEnd.Any(obj._003CWatch_003Eb__1))
									{
										num3 = 1141660808;
										num4 = 1141660808;
									}
									else
									{
										num3 = 1073453693;
										num4 = 1073453693;
									}
									continue;
								}
								case 1u:
									BeginPlay(flag);
									num3 = ((int)num2 * -1422111052) ^ -1653767072;
									continue;
								default:
									goto end_IL_08e9;
								case 53u:
									break;
								case 0u:
									goto end_IL_08e9;
									IL_0592:
									flag = (byte)num36 != 0;
									TacLog.Write(_003CModule_003E.smethod_6<string>(-1278607527) + (flag ? _003CModule_003E.smethod_4<string>(-1791876132) : _003CModule_003E.smethod_5<string>(2103024693)) + _003CModule_003E.smethod_2<string>(-1053958216));
									num3 = 118223470;
									continue;
								}
								goto IL_09d8;
								continue;
								end_IL_08e9:
								break;
							}
							break;
						}
					}
					catch
					{
					}
					if (!stop.WaitHandle.WaitOne(400))
					{
						goto IL_0a28;
					}
					return;
				case 4u:
					{
						if (stop.IsCancellationRequested)
						{
							num44 = 1656040579;
							goto IL_0a0a;
						}
						goto default;
					}
					IL_0a28:
					num44 = 1416951914;
					goto IL_0a0a;
					IL_0a0a:
					switch ((num2 = (uint)(num44 ^ 0x45E0264F)) % 3)
					{
					case 1u:
						break;
					default:
						return;
					case 0u:
						goto IL_0a28;
					case 2u:
						return;
					}
					goto case 4u;
				}
				break;
			}
		}
	}

	private static string ReadFrom(string file, ref long pos, long length)
	{
		int num = (int)Math.Min(length - pos, 4194304L);
		byte[] array = default;
		string result = default;
		while (true)
		{
			int num2 = 882795079;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x67F85C55)) % 3)
				{
				case 1u:
					goto IL_0016;
				case 2u:
					break;
				default:
				{
					FileStream fileStream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
					try
					{
						fileStream.Position = pos;
						int num4 = fileStream.Read(array, 0, num);
						while (true)
						{
							IL_00c4:
							int num5 = 1131583738;
							while (true)
							{
								switch ((num3 = (uint)(num5 ^ 0x67F85C55)) % 4)
								{
								case 3u:
									pos += num4;
									num5 = (int)((num3 * 128847269) ^ 0xD8BF2F0);
									continue;
								case 2u:
									result = Encoding.UTF8.GetString(array, 0, num4);
									num5 = ((int)num3 * -173714846) ^ -338175588;
									continue;
								default:
									goto end_IL_00a2;
								case 0u:
									break;
								case 1u:
									goto end_IL_00a2;
								}
								goto IL_00c4;
								continue;
								end_IL_00a2:
								break;
							}
							break;
						}
					}
					finally
					{
						if (fileStream != null)
						{
							while (true)
							{
								IL_0104:
								int num6 = 415682999;
								while (true)
								{
									switch ((num3 = (uint)(num6 ^ 0x67F85C55)) % 3)
									{
									case 1u:
										goto IL_00d2;
									default:
										goto end_IL_00e6;
									case 0u:
										break;
									case 2u:
										goto end_IL_00e6;
									}
									goto IL_0104;
									IL_00d2:
									((IDisposable)fileStream).Dispose();
									num6 = ((int)num3 * -1339577308) ^ -675358537;
									continue;
									end_IL_00e6:
									break;
								}
								break;
							}
						}
					}
					return result;
				}
				}
				break;
				IL_0016:
				array = new byte[num];
				num2 = (int)((num3 * 513274174) ^ 0x64089F8A);
			}
		}
	}

	private void Warm(int delayMs)
	{
		ThreadPool.QueueUserWorkItem((object? _) =>
		{
			Thread.Sleep(delayMs);
			if (_adb == null)
			{
				while (true)
				{
					int num = 1955551840;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x3303C832)) % 3)
						{
						case 1u:
							Connect();
							num = ((int)num2 * -184357095) ^ -1779831303;
							continue;
						case 2u:
							break;
						default:
							goto end_IL_0050;
						}
						break;
					}
					continue;
					end_IL_0050:
					break;
				}
			}
			try
			{
				TacAdb adb = _adb;
				if (adb != null)
				{
					while (true)
					{
						int num3 = 159674870;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num3 ^ 0x3303C832)) % 3)
							{
							case 1u:
								goto IL_0069;
							default:
								return;
							case 0u:
								break;
							case 2u:
								return;
							}
							break;
							IL_0069:
							TacLiteAndroid.Apply(adb);
							num3 = ((int)num2 * -271459325) ^ -839702415;
						}
					}
				}
			}
			catch (Exception ex)
			{
				TacLog.Write(_003CModule_003E.smethod_3<string>(1391160571) + ex.Message);
			}
		});
	}

	private TacAdb? Connect()
	{
		TacAdb result = default;
		try
		{
			if (!_env.IsVmRunning())
			{
				goto IL_0010;
			}
			goto IL_0097;
			IL_0010:
			int num = -920330485;
			goto IL_006a;
			IL_006a:
			TacAdb tacAdb2 = default;
			TacAdb tacAdb = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -623300412)) % 7)
				{
				case 6u:
					break;
				case 4u:
					tacAdb2.ConnectVerified((string _) =>
					{
					});
					num = -252423546;
					continue;
				case 2u:
					tacAdb = (_adb = tacAdb2);
					num = ((int)num2 * -1558107396) ^ 0x41EBB559;
					continue;
				case 1u:
					result = null;
					num = (int)((num2 * 694352935) ^ 0x550D543D);
					continue;
				case 0u:
					goto IL_0097;
				default:
					result = tacAdb;
					goto end_IL_0000;
				case 5u:
					goto end_IL_0000;
				}
				break;
			}
			goto IL_0010;
			IL_0097:
			tacAdb2 = new TacAdb(_env);
			num = -1378634260;
			goto IL_006a;
			end_IL_0000:;
		}
		catch (TacException)
		{
			result = null;
		}
		return result;
	}

	private void Flush(bool closing)
	{
		if ((DateTime.UtcNow - _lastFlush).TotalSeconds < 10.0)
		{
			return;
		}
		while (true)
		{
			int num = -98007887;
			while (true)
			{
				string text;
				string text2;
				uint num2;
				switch ((num2 = (uint)(num ^ -667969254)) % 5)
				{
				case 4u:
					_lastFlush = DateTime.UtcNow;
					if (!closing)
					{
						num = -1383983802;
						continue;
					}
					text = _003CModule_003E.smethod_3<string>(-300943090);
					goto IL_00ad;
				case 1u:
				{
					int num3;
					int num4;
					if (!_env.IsVmRunning())
					{
						num3 = 488635599;
						num4 = 488635599;
					}
					else
					{
						num3 = 566004140;
						num4 = 566004140;
					}
					num = num3 ^ (int)(num2 * 1268757069);
					continue;
				}
				case 0u:
					break;
				default:
					text = _003CModule_003E.smethod_5<string>(-1812182925);
					goto IL_00ad;
				case 3u:
					return;
					IL_00ad:
					text2 = text;
					try
					{
						TacAdb? tacAdb = _adb;
						if (tacAdb == null)
						{
							tacAdb = Connect();
							if (tacAdb == null)
							{
								goto IL_00c6;
							}
						}
						else if (tacAdb == null)
						{
							goto IL_00c6;
						}
						int num5 = (tacAdb.TrySync(6000) ? 1 : 0);
						goto IL_00d4;
						IL_00d4:
						bool flag = (byte)num5 != 0;
						while (true)
						{
							int num6 = -507164894;
							while (true)
							{
								string message;
								switch ((num2 = (uint)(num6 ^ -667969254)) % 5)
								{
								case 4u:
								{
									int num7;
									int num8;
									if (flag)
									{
										num7 = 345489965;
										num8 = 345489965;
									}
									else
									{
										num7 = 368957007;
										num8 = 368957007;
									}
									num6 = num7 ^ ((int)num2 * -1146778587);
									continue;
								}
								case 3u:
									if (!flag)
									{
										num6 = -555164778;
										continue;
									}
									message = text2 + _003CModule_003E.smethod_5<string>(-1152765560);
									goto IL_0179;
								case 2u:
									_adb = null;
									flag = Connect()?.TrySync(6000) ?? false;
									num6 = -435717067;
									continue;
								case 0u:
									break;
								default:
									{
										message = text2 + _003CModule_003E.smethod_5<string>(-1625744467);
										goto IL_0179;
									}
									IL_0179:
									TacLog.Write(message);
									return;
								}
								break;
							}
						}
						IL_00c6:
						num5 = 0;
						goto IL_00d4;
					}
					catch (Exception ex)
					{
						TacLog.Write(text2 + _003CModule_003E.smethod_3<string>(-720619518) + ex.Message);
						return;
					}
				}
				break;
			}
		}
	}

	private void BeginPlay(bool hyperV)
	{
		_gpu = new TacGpuUse.GpuTally();
		while (true)
		{
			int num = 2060139784;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7316A9B7)) % 3)
				{
				case 2u:
					goto IL_000d;
				case 0u:
					break;
				default:
					_hyperV = hyperV;
					try
					{
						_renderer = TacEngines.Current(_env);
						return;
					}
					catch
					{
						while (true)
						{
							int num3 = 1737715541;
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ 0x7316A9B7)) % 3)
								{
								case 1u:
									goto IL_0062;
								default:
									return;
								case 0u:
									break;
								case 2u:
									return;
								}
								break;
								IL_0062:
								_renderer = TacEngine.Auto;
								num3 = ((int)num2 * -302328236) ^ 0x546F13B;
							}
						}
					}
				}
				break;
				IL_000d:
				_gpuLooks = 0;
				num = ((int)num2 * -304327685) ^ 0x7312B954;
			}
		}
	}

	private void LookAtGpu()
	{
		TacGpuUse.GpuTally tally = default;
		bool hyperV;
		bool prime = default;
		while (true)
		{
			int num = -1267507657;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -701634116)) % 7)
				{
				case 4u:
					tally = _gpu;
					num = -1389459164;
					continue;
				case 3u:
					hyperV = _hyperV;
					ThreadPool.QueueUserWorkItem((object? _) =>
					{
						try
						{
							object processes;
							if (hyperV)
							{
								processes = TacGpuUse.HyperVRenderProcesses;
								goto IL_0032;
							}
							goto IL_00be;
							IL_00be:
							int num5 = -419444167;
							goto IL_0091;
							IL_0032:
							Dictionary<ulong, double> sample = TacGpuUse.SampleOnce((IEnumerable<string>?)processes);
							num5 = -173218687;
							goto IL_0091;
							IL_0091:
							TacGpuUse.GpuTally obj = default;
							while (true)
							{
								uint num6;
								switch ((num6 = (uint)(num5 ^ -796878450)) % 7)
								{
								case 6u:
									if (PubgRunning())
									{
										num5 = (int)(num6 * 436441078) ^ -1321627969;
										continue;
									}
									return;
								case 4u:
									break;
								case 3u:
									if (!prime)
									{
										num5 = (int)((num6 * 1853570873) ^ 0x36D8525E);
										continue;
									}
									return;
								case 1u:
									obj = tally;
									num5 = (int)((num6 * 589701558) ^ 0x36C7541D);
									continue;
								case 0u:
									if (_env.IsVmRunning())
									{
										num5 = (int)(num6 * 1701607404) ^ -370203157;
										continue;
									}
									return;
								case 2u:
									goto IL_00be;
								default:
								{
									bool lockTaken = false;
									try
									{
										Monitor.Enter(obj, ref lockTaken);
										while (true)
										{
											int num7 = -14040561;
											while (true)
											{
												switch ((num6 = (uint)(num7 ^ -796878450)) % 3)
												{
												case 1u:
													goto IL_00d1;
												default:
													return;
												case 0u:
													break;
												case 2u:
													return;
												}
												break;
												IL_00d1:
												tally.Add(sample);
												num7 = (int)((num6 * 1983665939) ^ 0x74573C69);
											}
										}
									}
									finally
									{
										if (lockTaken)
										{
											while (true)
											{
												IL_0145:
												int num8 = -1228116923;
												while (true)
												{
													switch ((num6 = (uint)(num8 ^ -796878450)) % 3)
													{
													case 2u:
														goto IL_0115;
													default:
														goto end_IL_0128;
													case 0u:
														break;
													case 1u:
														goto end_IL_0128;
													}
													goto IL_0145;
													IL_0115:
													Monitor.Exit(obj);
													num8 = ((int)num6 * -1783813902) ^ 0x6BF126C6;
													continue;
													end_IL_0128:
													break;
												}
												break;
											}
										}
									}
								}
								}
								break;
							}
							processes = null;
							goto IL_0032;
						}
						catch
						{
						}
						finally
						{
							Interlocked.Exchange(ref _gpuBusy, 0);
						}
					});
					num = (int)((num2 * 1888945832) ^ 0x16052A2B);
					continue;
				case 2u:
				{
					int num3;
					int num4;
					if (Interlocked.Exchange(ref _gpuBusy, 1) != 1)
					{
						num3 = -2111283011;
						num4 = -2111283011;
					}
					else
					{
						num3 = -1665946944;
						num4 = -1665946944;
					}
					num = num3 ^ ((int)num2 * -1761825554);
					continue;
				}
				case 0u:
					prime = _gpuLooks++ == 0;
					num = ((int)num2 * -1228695621) ^ -1771565945;
					continue;
				default:
					return;
				case 5u:
					break;
				case 1u:
					return;
				case 6u:
					return;
				}
				break;
			}
		}
	}

	private void KeepMarketClosed()
	{
		if (!TacStore.MarketOn)
		{
			goto IL_00d8;
		}
		goto IL_011b;
		IL_00d8:
		int num = 586514043;
		goto IL_00dd;
		IL_00dd:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x564D6BA5)) % 11)
			{
			case 10u:
				_marketFails = 0;
				num = (int)((num2 * 1950374507) ^ 0x76ACB52F);
				continue;
			case 6u:
				break;
			case 5u:
			{
				int num5;
				int num6;
				if (!TacStore.IsOpen())
				{
					num5 = 1349524023;
					num6 = 1349524023;
				}
				else
				{
					num5 = 1675122068;
					num6 = 1675122068;
				}
				num = num5 ^ (int)(num2 * 1333206576);
				continue;
			}
			case 4u:
				_marketBlocked = false;
				num = ((int)num2 * -733776133) ^ 0x7338D7BD;
				continue;
			case 3u:
				ThreadPool.QueueUserWorkItem((object? _) =>
				{
					try
					{
						if (!PubgRunning())
						{
							goto IL_0151;
						}
						goto IL_0353;
						IL_0151:
						int num8 = 416210731;
						goto IL_02cd;
						IL_02cd:
						bool flag = default;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
						DateTime dateTime = default;
						TimeSpan? timeSpan = default;
						while (true)
						{
							uint num9;
							string message;
							TimeSpan? timeSpan2;
							switch ((num9 = (uint)(num8 ^ 0x3956B921)) % 25)
							{
							case 24u:
								if (!flag)
								{
									num8 = (int)((num9 * 1860827575) ^ 0x5424E87B);
									continue;
								}
								message = _003CModule_003E.smethod_3<string>(-1902061333);
								goto IL_0040;
							case 23u:
								TacLog.Write(_003CModule_003E.smethod_6<string>(-1122492584));
								num8 = 1631935711;
								continue;
							case 21u:
								defaultInterpolatedStringHandler.AppendFormatted(_marketFails);
								num8 = ((int)num9 * -365149368) ^ -650386902;
								continue;
							case 19u:
								dateTime = DateTime.Now;
								num8 = 564582490;
								continue;
							case 18u:
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(910640516));
								num8 = 432443418;
								continue;
							case 17u:
								dateTime = DateTime.Now;
								_pubgSince = dateTime;
								num8 = ((int)num9 * -209287425) ^ -1014401120;
								continue;
							case 16u:
							{
								TimeSpan timeSpan3 = TimeSpan.FromSeconds(20.0);
								if (!timeSpan.HasValue)
								{
									num8 = (int)((num9 * 732648819) ^ 0x4E977CF8);
									continue;
								}
								if (timeSpan.GetValueOrDefault() < timeSpan3)
								{
									return;
								}
								goto case 6u;
							}
							case 6u:
								num8 = 600729978;
								continue;
							case 15u:
								timeSpan2 = null;
								goto IL_0129;
							case 13u:
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(44, 2);
								num8 = (int)((num9 * 619600573) ^ 0x7A7E550C);
								continue;
							case 12u:
								break;
							case 11u:
								flag = TacStore.Close(null);
								_marketFails = ((!flag) ? (_marketFails + 1) : 0);
								num8 = 977286486;
								continue;
							case 10u:
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(809922294));
								num8 = 1416065675;
								continue;
							case 9u:
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-605105110));
								defaultInterpolatedStringHandler.AppendFormatted(MarketRetry(_marketFails).TotalMinutes, _003CModule_003E.smethod_2<string>(-235950765));
								num8 = 882821308;
								continue;
							case 7u:
							{
								int num12;
								int num13;
								if (_marketBlocked)
								{
									num12 = -1066380585;
									num13 = -1066380585;
								}
								else
								{
									num12 = -1981832757;
									num13 = -1981832757;
								}
								num8 = num12 ^ (int)(num9 * 610404758);
								continue;
							}
							case 5u:
								goto IL_0212;
							case 4u:
							{
								DateTime? pubgSince = _pubgSince;
								if (!pubgSince.HasValue)
								{
									num8 = ((int)num9 * -809645609) ^ 0x45F2A27E;
									continue;
								}
								timeSpan2 = dateTime - pubgSince.GetValueOrDefault();
								goto IL_0129;
							}
							case 2u:
							{
								int num10;
								int num11;
								if (!(DateTime.Now - _lastMarketClose < MarketRetry(_marketFails)))
								{
									num10 = -1922159189;
									num11 = -1922159189;
								}
								else
								{
									num10 = -721601731;
									num11 = -721601731;
								}
								num8 = num10 ^ ((int)num9 * -228992008);
								continue;
							}
							case 1u:
								message = defaultInterpolatedStringHandler.ToStringAndClear();
								goto IL_0040;
							case 0u:
								_lastMarketClose = DateTime.Now;
								num8 = 863352338;
								continue;
							default:
								return;
							case 8u:
								goto IL_0353;
							case 14u:
								return;
							case 3u:
								return;
							case 20u:
								_marketBlocked = true;
								return;
							case 22u:
								{
									_pubgSince = null;
									return;
								}
								IL_0129:
								timeSpan = timeSpan2;
								num8 = 1568670381;
								continue;
								IL_0040:
								TacLog.Write(message);
								num8 = 594015099;
								continue;
							}
							break;
							IL_0212:
							int num14;
							if (TacStore.CanAsk())
							{
								num8 = 435868397;
								num14 = 435868397;
							}
							else
							{
								num8 = 1285030317;
								num14 = 1285030317;
							}
						}
						goto IL_0151;
						IL_0353:
						dateTime = _pubgSince.GetValueOrDefault();
						int num15;
						if (_pubgSince.HasValue)
						{
							num8 = 2120599679;
							num15 = 2120599679;
						}
						else
						{
							num8 = 2083331584;
							num15 = 2083331584;
						}
						goto IL_02cd;
					}
					catch
					{
					}
					finally
					{
						Interlocked.Exchange(ref _marketBusy, 0);
					}
				});
				num = 2066062537;
				continue;
			case 2u:
			{
				int num3;
				int num4;
				if (TacStore.KeepsAndroid(_env))
				{
					num3 = 523465592;
					num4 = 523465592;
				}
				else
				{
					num3 = 2121734607;
					num4 = 2121734607;
				}
				num = num3 ^ (int)(num2 * 1999593788);
				continue;
			}
			case 0u:
				goto end_IL_00dd;
			default:
				return;
			case 9u:
				goto IL_011b;
			case 1u:
				return;
			case 7u:
				return;
			case 8u:
				return;
			}
			int num7;
			if (Interlocked.Exchange(ref _marketBusy, 1) != 1)
			{
				num = 801704049;
				num7 = 801704049;
			}
			else
			{
				num = 1082399301;
				num7 = 1082399301;
			}
			continue;
			end_IL_00dd:
			break;
		}
		goto IL_00d8;
		IL_011b:
		_pubgSince = null;
		num = 282093608;
		goto IL_00dd;
	}

	internal static TimeSpan MarketRetry(int failures)
	{
		if (failures > 1)
		{
			goto IL_0074;
		}
		goto IL_00e2;
		IL_0074:
		int num = 1457550404;
		goto IL_00a4;
		IL_00a4:
		int num3 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x59A6A0FD)) % 11)
			{
			case 9u:
				num = (int)(num2 * 928646636) ^ -2059343205;
				continue;
			case 8u:
			{
				int num6;
				int num7;
				if (failures == 2)
				{
					num6 = -54463106;
					num7 = -54463106;
				}
				else
				{
					num6 = -405376284;
					num7 = -405376284;
				}
				num = num6 ^ (int)(num2 * 1696788411);
				continue;
			}
			case 7u:
			{
				int num4;
				int num5;
				if (failures == 3)
				{
					num4 = 134317207;
					num5 = 134317207;
				}
				else
				{
					num4 = 1761478548;
					num5 = 1761478548;
				}
				num = num4 ^ ((int)num2 * -481907940);
				continue;
			}
			case 5u:
				num = ((int)num2 * -705982231) ^ 0x2BB58AAE;
				continue;
			case 4u:
				break;
			case 3u:
				num3 = 5;
				num = 532691479;
				continue;
			case 2u:
				num3 = 2;
				num = 575741868;
				continue;
			case 1u:
				num = (int)((num2 * 1098203420) ^ 0x3D679628);
				continue;
			case 0u:
				num3 = 10;
				num = 532691479;
				continue;
			case 10u:
				goto IL_00e2;
			default:
				return TimeSpan.FromMinutes(num3);
			}
			break;
		}
		goto IL_0074;
		IL_00e2:
		num3 = 1;
		num = 930747268;
		goto IL_00a4;
	}

	private bool PubgRunning()
	{
		bool result = default;
		try
		{
			TacAdb? tacAdb = _adb;
			if (tacAdb == null)
			{
				tacAdb = Connect();
				if (tacAdb == null)
				{
					goto IL_0018;
				}
			}
			else if (tacAdb == null)
			{
				goto IL_0018;
			}
			int num = (tacAdb.IsRunning(_003CModule_003E.smethod_5<string>(1217683950)) ? 1 : 0);
			goto IL_002b;
			IL_002b:
			result = (byte)num != 0;
			goto end_IL_0000;
			IL_0018:
			num = 0;
			goto IL_002b;
			end_IL_0000:;
		}
		catch
		{
			while (true)
			{
				IL_005d:
				int num2 = -1120607330;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num2 ^ -1493146516)) % 3)
					{
					case 2u:
						goto IL_0031;
					default:
						goto end_IL_0040;
					case 0u:
						break;
					case 1u:
						goto end_IL_0040;
					}
					goto IL_005d;
					IL_0031:
					result = false;
					num2 = (int)((num3 * 2088369421) ^ 0x2E34F518);
					continue;
					end_IL_0040:
					break;
				}
				break;
			}
		}
		return result;
	}

	private void AfterStop()
	{
		bool clean = _sawCleanEnd;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		bool closedNormally = default;
		double minutes = default;
		DateTime started = default;
		GpuUse gpu2 = default;
		TacEngine renderer = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		bool hyperV = default;
		DateTime stoppedUtc = default;
		while (true)
		{
			int num = -410100654;
			while (true)
			{
				int num5;
				uint num2;
				switch ((num2 = (uint)(num ^ -400667325)) % 8)
				{
				case 7u:
				{
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(1378536963));
					string text = defaultInterpolatedStringHandler2.ToStringAndClear();
					string text2;
					if (clean)
					{
						text2 = _003CModule_003E.smethod_3<string>(-255557529);
					}
					else
					{
						text2 = (closedNormally ? _003CModule_003E.smethod_4<string>(711012770) : _003CModule_003E.smethod_6<string>(585042464));
					}
					TacLog.Write(text + text2 + _003CModule_003E.smethod_5<string>(-1834158998));
					num = -1658905671;
					continue;
				}
				case 6u:
					defaultInterpolatedStringHandler2.AppendFormatted(minutes, _003CModule_003E.smethod_6<string>(1388777587));
					num = -412788956;
					continue;
				case 5u:
					defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(24, 1);
					num = ((int)num2 * -235497180) ^ 0x717349C4;
					continue;
				case 4u:
					_startedAt = null;
					minutes = (DateTime.Now - started).TotalMinutes;
					num = (int)((num2 * 167506746) ^ 0x534A367E);
					continue;
				case 3u:
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_6<string>(-1303747447));
					num = -462471899;
					continue;
				case 1u:
					closedNormally = clean || (_hyperV && _sawNormalQuit);
					_adb = null;
					started = _startedAt ?? _env.VmStartTime() ?? DateTime.Now;
					num = -797161857;
					continue;
				case 0u:
					break;
				default:
					{
						TacGpuUse.GpuTally gpu = _gpu;
						bool lockTaken = false;
						try
						{
							Monitor.Enter(gpu, ref lockTaken);
							while (true)
							{
								IL_021a:
								int num3 = -1091764563;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ -400667325)) % 3)
									{
									case 1u:
										goto IL_01d8;
									default:
										goto end_IL_01fc;
									case 0u:
										break;
									case 2u:
										goto end_IL_01fc;
									}
									goto IL_021a;
									IL_01d8:
									gpu2 = _gpu.Result(TacGpuUse.Adapters());
									num3 = (int)((num2 * 1607168370) ^ 0x6C22F962);
									continue;
									end_IL_01fc:
									break;
								}
								break;
							}
						}
						finally
						{
							if (lockTaken)
							{
								while (true)
								{
									IL_025c:
									int num4 = -2108198393;
									while (true)
									{
										switch ((num2 = (uint)(num4 ^ -400667325)) % 3)
										{
										case 1u:
											goto IL_0229;
										default:
											goto end_IL_023e;
										case 2u:
											break;
										case 0u:
											goto end_IL_023e;
										}
										goto IL_025c;
										IL_0229:
										Monitor.Exit(gpu);
										num4 = ((int)num2 * -1900231758) ^ 0x730E83BD;
										continue;
										end_IL_023e:
										break;
									}
									break;
								}
							}
						}
						if (gpu2.Measured)
						{
							goto IL_0295;
						}
						goto IL_03e8;
					}
					IL_03e8:
					renderer = _renderer;
					num5 = -100754373;
					goto IL_03b1;
					IL_03b1:
					while (true)
					{
						switch ((num2 = (uint)(num5 ^ -400667325)) % 9)
						{
						case 8u:
							TacLog.Write(defaultInterpolatedStringHandler.ToStringAndClear());
							num5 = ((int)num2 * -1196766029) ^ 0x60BCB1E9;
							continue;
						case 7u:
							break;
						case 6u:
							defaultInterpolatedStringHandler.AppendFormatted(_renderer);
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1192047839));
							num5 = -1334607242;
							continue;
						case 4u:
							defaultInterpolatedStringHandler.AppendFormatted(_hyperV ? _003CModule_003E.smethod_2<string>(-1373010358) : _003CModule_003E.smethod_6<string>(-1554899208));
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(707875697));
							num5 = -896381162;
							continue;
						case 3u:
							hyperV = _hyperV;
							stoppedUtc = DateTime.UtcNow;
							num5 = (int)(num2 * 1885683556) ^ -1837370769;
							continue;
						case 2u:
							defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(36, 4);
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(1564146840));
							defaultInterpolatedStringHandler.AppendFormatted(gpu2.Summary);
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(394613355));
							num5 = -1008386965;
							continue;
						case 0u:
							defaultInterpolatedStringHandler.AppendFormatted(gpu2.OnIntegratedWithCardAvailable ? _003CModule_003E.smethod_2<string>(1642695528) : "");
							defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-834714006));
							num5 = -272144497;
							continue;
						case 1u:
							goto IL_03e8;
						default:
							ThreadPool.QueueUserWorkItem((object? _) =>
							{
								try
								{
									if (WaitForQuietDisk(TimeSpan.FromSeconds(8.0), TimeSpan.FromMinutes(2.0)))
									{
										goto IL_005f;
									}
									goto IL_008a;
									IL_005f:
									int num6 = -1590989756;
									goto IL_0064;
									IL_0064:
									while (true)
									{
										uint num7;
										switch ((num7 = (uint)(num6 ^ -949445483)) % 5)
										{
										case 3u:
										{
											int num8;
											int num9;
											if (_env.IsVmRunning())
											{
												num8 = 1958556548;
												num9 = 1958556548;
											}
											else
											{
												num8 = 1164355258;
												num9 = 1164355258;
											}
											num6 = num8 ^ ((int)num7 * -1280835234);
											continue;
										}
										case 0u:
											break;
										case 1u:
											goto IL_008a;
										case 2u:
											return;
										default:
											goto IL_00c5;
										}
										break;
									}
									goto IL_005f;
									IL_008a:
									TacPlayHistory.Add(Record(started, minutes, renderer, hyperV, gpu2, closedNormally, 0));
									num6 = -7151649;
									goto IL_0064;
									IL_00c5:
									List<TacCrashRecords.Crash> list = TacCrashRecords.Since(_env, started.AddMinutes(-1.0), 5);
									using (List<TacCrashRecords.Crash>.Enumerator enumerator = list.GetEnumerator())
									{
										while (true)
										{
											IL_0165:
											int num10;
											int num11;
											if (enumerator.MoveNext())
											{
												num10 = -1975706980;
												num11 = -1975706980;
											}
											else
											{
												num10 = -1347360665;
												num11 = -1347360665;
											}
											while (true)
											{
												uint num7;
												switch ((num7 = (uint)(num10 ^ -949445483)) % 4)
												{
												case 1u:
												{
													TacCrashRecords.Crash current = enumerator.Current;
													TacLog.Write(_003CModule_003E.smethod_4<string>(-1740272175) + current);
													num10 = -1905686806;
													continue;
												}
												case 0u:
													num10 = -1975706980;
													continue;
												default:
													goto end_IL_0137;
												case 3u:
													break;
												case 2u:
													goto end_IL_0137;
												}
												goto IL_0165;
												continue;
												end_IL_0137:
												break;
											}
											break;
										}
									}
									TacPlayHistory.Add(Record(started, minutes, renderer, hyperV, gpu2, closedNormally, Enumerable.Count(list, (TacCrashRecords.Crash c) => c.Process == _003CModule_003E.smethod_6<string>(-410745807))));
									FinishKeys(stoppedUtc);
									while (true)
									{
										int num12 = -840721002;
										while (true)
										{
											uint num7;
											string message;
											switch ((num7 = (uint)(num12 ^ -949445483)) % 5)
											{
											case 4u:
												if (!closedNormally)
												{
													num12 = (int)(num7 * 1066005713) ^ -1754001093;
													continue;
												}
												message = _003CModule_003E.smethod_3<string>(-1224326672);
												goto IL_02c6;
											case 3u:
											{
												int num13;
												int num14;
												if (!clean)
												{
													num13 = 532778173;
													num14 = 532778173;
												}
												else
												{
													num13 = 1019408805;
													num14 = 1019408805;
												}
												num12 = num13 ^ ((int)num7 * -1310324526);
												continue;
											}
											case 0u:
												break;
											case 1u:
												message = _003CModule_003E.smethod_5<string>(75989380);
												goto IL_02c6;
											default:
												{
													TacAppList.KeepCopy(_env, TacLog.Write);
													TacSettingsVault.KeepCopy(_env, TacLog.Write);
													return;
												}
												IL_02c6:
												TacLog.Write(message);
												return;
											}
											break;
										}
									}
								}
								catch (Exception ex)
								{
									while (true)
									{
										int num15 = -200543924;
										while (true)
										{
											uint num7;
											switch ((num7 = (uint)(num15 ^ -949445483)) % 3)
											{
											case 2u:
												goto IL_02d0;
											default:
												return;
											case 0u:
												break;
											case 1u:
												return;
											}
											break;
											IL_02d0:
											TacLog.Write(_003CModule_003E.smethod_2<string>(-1645617848) + ex.Message);
											num15 = -1625844032;
										}
									}
								}
							});
							return;
						}
						break;
					}
					goto IL_0295;
					IL_0295:
					num5 = -1999877256;
					goto IL_03b1;
				}
				break;
			}
		}
	}

	private static PlayRecord Record(DateTime started, double minutes, TacEngine renderer, bool hyperV, GpuUse gpu, bool clean, int pubgCrashes)
	{
		double minutes2 = Math.Round(minutes, 1);
		string renderer2 = renderer.ToString();
		bool hyperV2 = hyperV;
		GpuAdapter? adapter = gpu.Adapter;
		object obj;
		if ((object)adapter == null)
		{
			obj = null;
		}
		else
		{
			obj = adapter.Name;
			if (obj != null)
			{
				goto IL_0032;
			}
		}
		obj = "";
		goto IL_0032;
		IL_004e:
		object obj2;
		return new PlayRecord(started, minutes2, renderer2, hyperV2, (string)obj, (string)obj2, gpu.Adapter?.Integrated ?? false, Math.Round(gpu.ThreeD, 1), gpu.NoGpu, clean, pubgCrashes);
		IL_0032:
		GpuAdapter? adapter2 = gpu.Adapter;
		if ((object)adapter2 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = adapter2.Vendor;
			if (obj2 != null)
			{
				goto IL_004e;
			}
		}
		obj2 = "";
		goto IL_004e;
	}

	private void FinishKeys(DateTime stoppedUtc)
	{
		try
		{
			TacEngine tacEngine = TacEngines.Installed(_env);
			if ((uint)(tacEngine - 3) <= 1u)
			{
				goto IL_0015;
			}
			goto IL_019c;
			IL_0015:
			int num = -1334622837;
			goto IL_0149;
			IL_0149:
			bool flag2 = default;
			int num10 = default;
			bool flag = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -50547687)) % 16)
				{
				case 15u:
					break;
				case 13u:
					num = (int)(num2 * 2122020427) ^ -1213331149;
					continue;
				case 12u:
					goto IL_0032;
				case 11u:
				{
					int num11;
					int num12;
					if (!flag2)
					{
						num11 = 2009454056;
						num12 = 2009454056;
					}
					else
					{
						num11 = 1939968457;
						num12 = 1939968457;
					}
					num = num11 ^ (int)(num2 * 2103315842);
					continue;
				}
				case 10u:
					Thread.Sleep(1000);
					num = -1334133859;
					continue;
				case 9u:
					goto IL_0093;
				case 6u:
					num10 = 0;
					num = -44006476;
					continue;
				case 5u:
					goto IL_00ca;
				case 4u:
					num10++;
					num = (int)(num2 * 1649140467) ^ -943962416;
					continue;
				case 2u:
					flag = true;
					num = ((int)num2 * -1328448449) ^ -59203114;
					continue;
				case 1u:
					num = (int)((num2 * 1936193156) ^ 0x3E7AD561);
					continue;
				case 0u:
					goto IL_0121;
				case 14u:
					goto IL_019c;
				case 3u:
					return;
				case 7u:
					return;
				default:
				{
					Thread.Sleep(3000);
					IDisposable disposable = TacPlayLock.TryHold(TimeSpan.FromMinutes(2.0));
					try
					{
						if (disposable != null)
						{
							goto IL_01d3;
						}
						goto IL_02dc;
						IL_01d3:
						int num3 = -113932713;
						goto IL_02a5;
						IL_02a5:
						while (true)
						{
							switch ((num2 = (uint)(num3 ^ -50547687)) % 9)
							{
							case 8u:
								break;
							case 7u:
							{
								int num4;
								int num5;
								if (TacPlayLock.PreparedSince(stoppedUtc))
								{
									num4 = 797153292;
									num5 = 797153292;
								}
								else
								{
									num4 = 395852272;
									num5 = 395852272;
								}
								num3 = num4 ^ ((int)num2 * -591641274);
								continue;
							}
							case 5u:
							{
								int num6;
								int num7;
								if (_env.IsVmRunning())
								{
									num6 = -1172511417;
									num7 = -1172511417;
								}
								else
								{
									num6 = -184442590;
									num7 = -184442590;
								}
								num3 = num6 ^ (int)(num2 * 876925963);
								continue;
							}
							case 4u:
								TacEngines.EndSession(_env, (string _) =>
								{
								});
								num3 = -299563006;
								continue;
							case 2u:
								goto IL_026b;
							case 1u:
								TacLog.Write(_003CModule_003E.smethod_5<string>(-1995481944));
								num3 = -1450561290;
								continue;
							default:
								return;
							case 0u:
								goto IL_02dc;
							case 3u:
								return;
							case 6u:
								return;
							}
							break;
							IL_026b:
							int num8;
							if (!KeymapSession.Finish(_env))
							{
								num3 = -1450561290;
								num8 = -1450561290;
							}
							else
							{
								num3 = -725283806;
								num8 = -725283806;
							}
						}
						goto IL_01d3;
						IL_02dc:
						TacLog.Write(_003CModule_003E.smethod_5<string>(-1909145477));
						num3 = -1836395779;
						goto IL_02a5;
					}
					finally
					{
						if (disposable != null)
						{
							while (true)
							{
								IL_032d:
								int num9 = -857259899;
								while (true)
								{
									switch ((num2 = (uint)(num9 ^ -50547687)) % 3)
									{
									case 1u:
										goto IL_02fb;
									default:
										goto end_IL_030f;
									case 2u:
										break;
									case 0u:
										goto end_IL_030f;
									}
									goto IL_032d;
									IL_02fb:
									disposable.Dispose();
									num9 = ((int)num2 * -395157401) ^ -1987744339;
									continue;
									end_IL_030f:
									break;
								}
								break;
							}
						}
					}
				}
				}
				break;
				IL_0121:
				int num13;
				if (!TacEnvironment.AnyProcess(_003CModule_003E.smethod_6<string>(-1228327687)))
				{
					num = -1371624064;
					num13 = -1371624064;
				}
				else
				{
					num = -1311672669;
					num13 = -1311672669;
				}
				continue;
				IL_0093:
				int num14;
				if (TacEnvironment.AnyProcess(_003CModule_003E.smethod_3<string>(589678539)))
				{
					num = -1478976806;
					num14 = -1478976806;
				}
				else
				{
					num = -860308639;
					num14 = -860308639;
				}
				continue;
				IL_0032:
				flag2 = flag;
				int num15;
				if (KeymapSession.Active)
				{
					num = -1670184545;
					num15 = -1670184545;
				}
				else
				{
					num = -1392713230;
					num15 = -1392713230;
				}
				continue;
				IL_00ca:
				int num16;
				if (num10 >= 60)
				{
					num = -1371624064;
					num16 = -1371624064;
				}
				else
				{
					num = -587807399;
					num16 = -587807399;
				}
			}
			goto IL_0015;
			IL_019c:
			flag = false;
			num = -1990224283;
			goto IL_0149;
		}
		catch (Exception ex)
		{
			TacLog.Write(_003CModule_003E.smethod_3<string>(-1031792345) + ex.Message);
		}
	}

	private bool WaitForQuietDisk(TimeSpan quiet, TimeSpan limit)
	{
		string path = Path.Combine(_env.Root, _003CModule_003E.smethod_5<string>(1856453029), _003CModule_003E.smethod_2<string>(-693318812));
		DateTime dateTime = DateTime.UtcNow + limit;
		bool result = default;
		while (true)
		{
			int num = 937869538;
			while (true)
			{
				int num6;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x74488F97)) % 5)
				{
				default:
					try
					{
						if (DateTime.UtcNow - File.GetLastWriteTimeUtc(path) >= quiet)
						{
							while (true)
							{
								IL_0081:
								int num3 = 911866342;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ 0x74488F97)) % 4)
									{
									case 1u:
										goto IL_0051;
									default:
										goto end_IL_0060;
									case 0u:
										break;
									case 3u:
										goto end_IL_0060;
									case 2u:
										goto IL_0167;
									}
									goto IL_0081;
									IL_0051:
									result = true;
									num3 = (int)((num2 * 1983530708) ^ 0x39399489);
									continue;
									end_IL_0060:
									break;
								}
								break;
							}
						}
					}
					catch
					{
						while (true)
						{
							IL_00be:
							int num4 = 1997386042;
							while (true)
							{
								switch ((num2 = (uint)(num4 ^ 0x74488F97)) % 3)
								{
								case 1u:
									goto IL_0092;
								case 0u:
									break;
								default:
									goto end_IL_00a1;
								}
								goto IL_00be;
								IL_0092:
								result = false;
								num4 = ((int)num2 * -1955575694) ^ 0x65C4A09C;
								continue;
								end_IL_00a1:
								break;
							}
							break;
						}
						goto IL_0167;
					}
					Thread.Sleep(1000);
					goto IL_0109;
				case 2u:
					if (!(DateTime.UtcNow < dateTime))
					{
						num6 = 1839067589;
						goto IL_00e8;
					}
					goto case 1u;
				case 1u:
				{
					int num5;
					if (_env.IsVmRunning())
					{
						num = 1506207037;
						num5 = 1506207037;
					}
					else
					{
						num = 569693763;
						num5 = 569693763;
					}
					continue;
				}
				case 0u:
					break;
				case 3u:
					{
						return false;
					}
					IL_0109:
					num6 = 55868678;
					goto IL_00e8;
					IL_00e8:
					switch ((num2 = (uint)(num6 ^ 0x74488F97)) % 4)
					{
					case 1u:
						break;
					case 0u:
						goto IL_0109;
					case 2u:
						return false;
					default:
						goto IL_0167;
					}
					goto case 2u;
					IL_0167:
					return result;
				}
				break;
			}
		}
	}

	static TacGuard()
	{
		while (true)
		{
			int num = 1179175968;
			while (true)
			{
				switch ((uint)(num ^ 0x2C4A7BEE) % 3u)
				{
				case 2u:
					goto IL_0034;
				default:
					return;
				case 0u:
					break;
				case 1u:
					return;
				}
				break;
				IL_0034:
				CleanEnd = new string[3]
				{
					_003CModule_003E.smethod_3<string>(-814225098),
					_003CModule_003E.smethod_6<string>(1826212195),
					_003CModule_003E.smethod_3<string>(996731359)
				};
				regex_0 = new Regex(_003CModule_003E.smethod_2<string>(1123987270));
				num = 1010726717;
			}
		}
	}
}
