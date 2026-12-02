using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace PanelLoop.Core.Tac;

public sealed class TacEnvironment
{
	[CompilerGenerated]
	private sealed class _003CCandidateRoots_003Ed__40 : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private string _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		string IEnumerator<string>.Current => _003C_003E2__current;

		object IEnumerator.Current => _003C_003E2__current;

		public _003CCandidateRoots_003Ed__40(int _003C_003E1__state)
		{
			while (true)
			{
				int num = -661364932;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1229535687)) % 4)
					{
					case 2u:
						_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
						num = (int)(num2 * 1494181718) ^ -289987074;
						continue;
					case 1u:
						this._003C_003E1__state = _003C_003E1__state;
						num = (int)((num2 * 1597529950) ^ 0x48BC9879);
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

		void IDisposable.Dispose()
		{
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			string text = default;
			while (true)
			{
				int num2 = 1120342443;
				while (true)
				{
					int num4;
					uint num3;
					switch ((num3 = (uint)(num2 ^ 0xDD4339E)) % 4)
					{
					case 1u:
						switch (num)
						{
						case 0:
							goto IL_0056;
						case 1:
							goto IL_00d4;
						case 2:
							goto IL_00ff;
						case 3:
							goto IL_0197;
						}
						goto IL_001f;
					case 0u:
						break;
					case 2u:
						return false;
					default:
						goto IL_0056;
						IL_0056:
						_003C_003E1__state = -1;
						text = null;
						try
						{
							text = Registry.GetValue(_003CModule_003E.smethod_3<string>(702350984), _003CModule_003E.smethod_4<string>(-2041314655), null) as string;
						}
						catch
						{
						}
						if (!string.IsNullOrWhiteSpace(text))
						{
							goto IL_00e2;
						}
						goto IL_016a;
						IL_00d4:
						_003C_003E1__state = -1;
						num4 = 405462829;
						goto IL_0128;
						IL_016a:
						_003C_003E2__current = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), _003CModule_003E.smethod_4<string>(-493743495), _003CModule_003E.smethod_5<string>(2116670198));
						num4 = 1285878726;
						goto IL_0128;
						IL_0128:
						while (true)
						{
							switch ((num3 = (uint)(num4 ^ 0xDD4339E)) % 12)
							{
							case 10u:
								_003C_003E2__current = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), _003CModule_003E.smethod_6<string>(-379835586), _003CModule_003E.smethod_2<string>(-105545092));
								num4 = 359185419;
								continue;
							case 9u:
								_003C_003E1__state = 3;
								num4 = ((int)num3 * -573477780) ^ -1906669589;
								continue;
							case 8u:
								break;
							case 7u:
								goto IL_00e2;
							case 6u:
								_003C_003E1__state = 1;
								num4 = (int)(num3 * 548071704) ^ -1233869555;
								continue;
							case 5u:
								goto IL_00ff;
							case 2u:
								_003C_003E2__current = text.TrimEnd('\\');
								num4 = (int)((num3 * 1485801048) ^ 0x76D74CCC);
								continue;
							case 3u:
								goto IL_016a;
							default:
								goto IL_0197;
							case 1u:
								return true;
							case 4u:
								_003C_003E1__state = 2;
								return true;
							case 11u:
								return true;
							}
							break;
						}
						goto IL_00d4;
						IL_0197:
						_003C_003E1__state = -1;
						return false;
						IL_00ff:
						_003C_003E1__state = -1;
						num4 = 844306324;
						goto IL_0128;
						IL_00e2:
						num4 = 1416320272;
						goto IL_0128;
					}
					break;
					IL_001f:
					num2 = (int)(num3 * 1876951270) ^ -1612635570;
				}
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			if (_003C_003E1__state == -2)
			{
				goto IL_0064;
			}
			goto IL_0092;
			IL_0064:
			int num = 451920419;
			goto IL_0069;
			IL_0069:
			_003CCandidateRoots_003Ed__40 result = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x52480C58)) % 6)
				{
				case 3u:
					result = this;
					num = ((int)num2 * -569313463) ^ -1394190217;
					continue;
				case 2u:
					_003C_003E1__state = 0;
					num = (int)(num2 * 1625733738) ^ -1745997641;
					continue;
				case 1u:
				{
					int num3;
					int num4;
					if (_003C_003El__initialThreadId != Environment.CurrentManagedThreadId)
					{
						num3 = 1682652322;
						num4 = 1682652322;
					}
					else
					{
						num3 = 643970301;
						num4 = 643970301;
					}
					num = num3 ^ ((int)num2 * -171212107);
					continue;
				}
				case 0u:
					break;
				case 5u:
					goto IL_0092;
				default:
					return result;
				}
				break;
			}
			goto IL_0064;
			IL_0092:
			result = new _003CCandidateRoots_003Ed__40(0);
			num = 997702084;
			goto IL_0069;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	public const string PubgPackage = "com.tencent.ig";

	public const int AdbPort = 5555;

	public const string AdbSerial = "127.0.0.1:5555";

	public const string VmName = "TVM_9000";

	public static readonly string[] VmProcesses = new string[3]
	{
		_003CModule_003E.smethod_2<string>(-1289419299),
		_003CModule_003E.smethod_5<string>(-1227268174),
		_003CModule_003E.smethod_4<string>(-58161850)
	};

	public const string LauncherProcess = "GameLoop";

	public static readonly string[] UpdateProcesses = new string[5]
	{
		_003CModule_003E.smethod_6<string>(-1872731160),
		_003CModule_003E.smethod_2<string>(-540245756),
		_003CModule_003E.smethod_3<string>(1987401825),
		_003CModule_003E.smethod_3<string>(-1675216371),
		_003CModule_003E.smethod_6<string>(1889764710)
	};

	public string Root { get; }

	public string AppDir { get; }

	public string Launcher { get; }

	public string Adb { get; }

	public string BoxManage { get; }

	public string SqliteDll { get; }

	public string ConfigsDb { get; }

	public string EmulatorLog { get; }

	public string Version => Path.GetFileName(AppDir);

	public string VmMachine
	{
		get
		{
			try
			{
				Match match = Regex.Match(File.ReadAllText(Path.Combine(Root, _003CModule_003E.smethod_3<string>(121353500), _003CModule_003E.smethod_3<string>(1403141291))), _003CModule_003E.smethod_4<string>(521767225));
				if (match.Success)
				{
					string value = default;
					while (true)
					{
						IL_007e:
						int num = -1070518542;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ -2065072509)) % 4)
							{
							case 1u:
								goto IL_003e;
							default:
								goto end_IL_005d;
							case 0u:
								break;
							case 3u:
								goto end_IL_005d;
							case 2u:
								return value;
							}
							goto IL_007e;
							IL_003e:
							value = match.Groups[1].Value;
							num = (int)((num2 * 533088564) ^ 0x31DB1081);
							continue;
							end_IL_005d:
							break;
						}
						break;
					}
				}
			}
			catch
			{
			}
			return _003CModule_003E.smethod_3<string>(-1806692775);
		}
	}

	public static string BackupRoot => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), _003CModule_003E.smethod_6<string>(-1340259734), _003CModule_003E.smethod_6<string>(-265260914));

	private TacEnvironment(string root, string appDir)
	{
		while (true)
		{
			int num = -101000938;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -2065955755)) % 8)
				{
				case 7u:
				{
					string text = Path.Combine(appDir, _003CModule_003E.smethod_2<string>(-1537463023));
					Launcher = (File.Exists(text) ? text : Path.Combine(root, _003CModule_003E.smethod_4<string>(1407075965), _003CModule_003E.smethod_4<string>(-149701597)));
					num = -1109810668;
					continue;
				}
				case 6u:
					EmulatorLog = Path.Combine(appDir, _003CModule_003E.smethod_4<string>(514412966), _003CModule_003E.smethod_2<string>(-2063479997));
					num = -1100614057;
					continue;
				case 5u:
					AppDir = appDir;
					num = (int)((num2 * 1235814812) ^ 0x142E926);
					continue;
				case 4u:
					BoxManage = Path.Combine(appDir, _003CModule_003E.smethod_2<string>(-1498373660), _003CModule_003E.smethod_5<string>(-169010670));
					SqliteDll = Path.Combine(appDir, _003CModule_003E.smethod_6<string>(-1335231750));
					ConfigsDb = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), _003CModule_003E.smethod_4<string>(-493743495), _003CModule_003E.smethod_6<string>(-1726098103), _003CModule_003E.smethod_6<string>(-1744230527), _003CModule_003E.smethod_3<string>(1706370789));
					num = -281216101;
					continue;
				case 3u:
					Root = root;
					num = (int)(num2 * 1172085667) ^ -1686815039;
					continue;
				case 1u:
					Adb = Path.Combine(appDir, _003CModule_003E.smethod_5<string>(110647017));
					num = -1603232727;
					continue;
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

	internal static TacEnvironment ForTests(string root, string appDir)
	{
		return new TacEnvironment(root, appDir);
	}

	public static TacEnvironment? TryLocate()
	{
		IEnumerator<string> enumerator = new _003CCandidateRoots_003Ed__40(-2).Distinct(StringComparer.OrdinalIgnoreCase).GetEnumerator();
		try
		{
			string text = default;
			TacEnvironment tacEnvironment = default;
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				try
				{
					string path = Path.Combine(current, _003CModule_003E.smethod_6<string>(-1454834406));
					if (Directory.Exists(path))
					{
						goto IL_00bb;
					}
					goto IL_01c8;
					IL_00bb:
					text = (from d in Directory.EnumerateDirectories(path)
						where File.Exists(Path.Combine(d, _003CModule_003E.smethod_6<string>(-293864980)))
						orderby (!System.Version.TryParse(Path.GetFileName(d), out Version result)) ? new Version(0, 0) : result descending
						select d).FirstOrDefault();
					int num;
					int num2;
					if (text != null)
					{
						num = -606354056;
						num2 = -606354056;
					}
					else
					{
						num = -1467436697;
						num2 = -1467436697;
					}
					goto IL_0189;
					IL_01c8:
					num = -169657016;
					goto IL_0189;
					IL_0189:
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num ^ -130301660)) % 11)
						{
						case 9u:
						{
							int num6;
							int num7;
							if (File.Exists(tacEnvironment.SqliteDll))
							{
								num6 = 815935739;
								num7 = 815935739;
							}
							else
							{
								num6 = 1126752043;
								num7 = 1126752043;
							}
							num = num6 ^ (int)(num3 * 1864057113);
							continue;
						}
						case 8u:
						{
							int num8;
							int num9;
							if (File.Exists(tacEnvironment.ConfigsDb))
							{
								num8 = 748837279;
								num9 = 748837279;
							}
							else
							{
								num8 = 528857455;
								num9 = 528857455;
							}
							num = num8 ^ (int)(num3 * 1184665416);
							continue;
						}
						case 7u:
							tacEnvironment = new TacEnvironment(current, text);
							num = -1470950099;
							continue;
						case 6u:
							break;
						case 1u:
						{
							int num10;
							int num11;
							if (!File.Exists(tacEnvironment.Adb))
							{
								num10 = 797812081;
								num11 = 797812081;
							}
							else
							{
								num10 = 724303518;
								num11 = 724303518;
							}
							num = num10 ^ (int)(num3 * 502310846);
							continue;
						}
						case 0u:
						{
							int num4;
							int num5;
							if (File.Exists(tacEnvironment.Launcher))
							{
								num4 = -463012074;
								num5 = -463012074;
							}
							else
							{
								num4 = -1939678165;
								num5 = -1939678165;
							}
							num = num4 ^ ((int)num3 * -823449380);
							continue;
						}
						default:
							goto end_IL_0024;
						case 4u:
							goto IL_01c8;
						case 2u:
							goto end_IL_0024;
						case 3u:
							goto end_IL_0024;
						case 5u:
							goto end_IL_0024;
						case 10u:
							return tacEnvironment;
						}
						break;
					}
					goto IL_00bb;
					end_IL_0024:;
				}
				catch
				{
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
					int num12 = -1809773244;
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num12 ^ -130301660)) % 3)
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
						enumerator.Dispose();
						num12 = (int)((num3 * 465276465) ^ 0x210FF9DF);
						continue;
						end_IL_0204:
						break;
					}
					break;
				}
			}
		}
		return null;
	}

	public bool IsVmRunning()
	{
		return VmProcesses.Any(AnyProcess);
	}

	public DateTime? VmStartTime()
	{
		return EarliestStart(VmProcesses);
	}

	public static DateTime? LauncherStartTime()
	{
		return EarliestStart(new string[1] { _003CModule_003E.smethod_5<string>(2116670198) });
	}

	private static DateTime? EarliestStart(IEnumerable<string> names)
	{
		DateTime? dateTime = null;
		IEnumerator<string> enumerator = names.GetEnumerator();
		try
		{
			DateTime startTime = default;
			DateTime? dateTime2 = default;
			while (enumerator.MoveNext())
			{
				string current;
				while (true)
				{
					current = enumerator.Current;
					int num = 1856184504;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x591430D)) % 3)
						{
						case 0u:
							num = 288788632;
							continue;
						case 1u:
							break;
						default:
							goto end_IL_0038;
						}
						break;
					}
					continue;
					end_IL_0038:
					break;
				}
				Process[] array = Array.Empty<Process>();
				try
				{
					array = Process.GetProcessesByName(current);
					Process[] array2 = array;
					int num3 = 0;
					uint num2 = 390524555u;
					while (true)
					{
						if (num3 < array2.Length)
						{
							Process process = array2[num3];
							try
							{
								if (dateTime.HasValue)
								{
									goto IL_00a6;
								}
								goto IL_0117;
								IL_00a6:
								int num4 = 185866472;
								goto IL_00e9;
								IL_00e9:
								while (true)
								{
									switch ((num2 = (uint)(num4 ^ 0x591430D)) % 7)
									{
									case 5u:
										startTime = process.StartTime;
										num4 = ((int)num2 * -1997814823) ^ -1553251873;
										continue;
									case 4u:
										break;
									case 3u:
										dateTime2 = dateTime;
										num4 = ((int)num2 * -162705742) ^ -231608486;
										continue;
									case 0u:
										goto IL_00c0;
									default:
										goto end_IL_0072;
									case 1u:
										goto IL_0117;
									case 2u:
										goto end_IL_0072;
									case 6u:
										goto end_IL_0072;
									}
									break;
									IL_00c0:
									if (!dateTime2.HasValue)
									{
										num4 = (int)((num2 * 1699282613) ^ 0x51EC6F7B);
										continue;
									}
									if (startTime < dateTime2.GetValueOrDefault())
									{
										num4 = 27537261;
										continue;
									}
									goto end_IL_0072;
								}
								goto IL_00a6;
								IL_0117:
								dateTime = process.StartTime;
								num4 = 35744237;
								goto IL_00e9;
								end_IL_0072:;
							}
							catch
							{
							}
							num3++;
							goto IL_0153;
						}
						int num5 = 1599966140;
						goto IL_0135;
						IL_0135:
						switch ((num2 = (uint)(num5 ^ 0x591430D)) % 3)
						{
						case 1u:
							break;
						default:
							goto end_IL_0060;
						case 0u:
							goto IL_0153;
						case 2u:
							goto end_IL_0060;
						}
						continue;
						IL_0153:
						num5 = 1506972949;
						goto IL_0135;
						continue;
						end_IL_0060:
						break;
					}
				}
				catch
				{
				}
				finally
				{
					Process[] array2 = array;
					int num3 = 0;
					while (true)
					{
						IL_01dd:
						int num6;
						int num7;
						if (num3 >= array2.Length)
						{
							num6 = 1231820914;
							num7 = 1231820914;
						}
						else
						{
							num6 = 575039274;
							num7 = 575039274;
						}
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num6 ^ 0x591430D)) % 5)
							{
							case 4u:
								array2[num3].Dispose();
								num6 = 316729818;
								continue;
							case 1u:
								num3++;
								num6 = ((int)num2 * -1320312215) ^ -1688926389;
								continue;
							case 0u:
								num6 = 575039274;
								continue;
							default:
								goto end_IL_01ab;
							case 3u:
								break;
							case 2u:
								goto end_IL_01ab;
							}
							goto IL_01dd;
							continue;
							end_IL_01ab:
							break;
						}
						break;
					}
				}
			}
			return dateTime;
		}
		finally
		{
			if (enumerator != null)
			{
				while (true)
				{
					IL_022c:
					int num8 = 1948052984;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num8 ^ 0x591430D)) % 3)
						{
						case 1u:
							goto IL_01fa;
						default:
							goto end_IL_020e;
						case 0u:
							break;
						case 2u:
							goto end_IL_020e;
						}
						goto IL_022c;
						IL_01fa:
						enumerator.Dispose();
						num8 = ((int)num2 * -1857793643) ^ 0x783FFA46;
						continue;
						end_IL_020e:
						break;
					}
					break;
				}
			}
		}
	}

	public static bool AnyProcess(string name)
	{
		Process[] array = Array.Empty<Process>();
		bool result = default;
		try
		{
			array = Process.GetProcessesByName(name);
			result = array.Length != 0;
		}
		catch
		{
			while (true)
			{
				IL_0049:
				int num = -549503966;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1480821514)) % 3)
					{
					case 1u:
						goto IL_001b;
					default:
						goto end_IL_002b;
					case 2u:
						break;
					case 0u:
						goto end_IL_002b;
					}
					goto IL_0049;
					IL_001b:
					result = false;
					num = ((int)num2 * -1603375610) ^ -542137449;
					continue;
					end_IL_002b:
					break;
				}
				break;
			}
		}
		finally
		{
			Process[] array2 = array;
			int num4 = default;
			while (true)
			{
				IL_00be:
				int num3 = -710228042;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num3 ^ -1480821514)) % 5)
					{
					case 4u:
						num4 = 0;
						num3 = (int)(num2 * 1602391083) ^ -1715228794;
						continue;
					case 3u:
					{
						int num5;
						if (num4 < array2.Length)
						{
							num3 = -1803488937;
							num5 = -1803488937;
						}
						else
						{
							num3 = -499366430;
							num5 = -499366430;
						}
						continue;
					}
					case 0u:
						array2[num4].Dispose();
						num4++;
						num3 = -1013664698;
						continue;
					default:
						goto end_IL_0098;
					case 2u:
						break;
					case 1u:
						goto end_IL_0098;
					}
					goto IL_00be;
					continue;
					end_IL_0098:
					break;
				}
				break;
			}
		}
		return result;
	}

	public static int? ListenerPid(int port)
	{
		return TcpListeners.ListenerPid(port);
	}

	public static string? ProcessNameOf(int pid)
	{
		string result = default;
		try
		{
			Process processById = Process.GetProcessById(pid);
			try
			{
				result = processById.ProcessName;
			}
			finally
			{
				if (processById != null)
				{
					while (true)
					{
						IL_0045:
						int num = -869408171;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ -231693716)) % 3)
							{
							case 2u:
								goto IL_0015;
							default:
								goto end_IL_0028;
							case 0u:
								break;
							case 1u:
								goto end_IL_0028;
							}
							goto IL_0045;
							IL_0015:
							((IDisposable)processById).Dispose();
							num = ((int)num2 * -1396267096) ^ 0x298B6C4D;
							continue;
							end_IL_0028:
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
				IL_007c:
				int num3 = -666103573;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num3 ^ -231693716)) % 3)
					{
					case 2u:
						goto IL_0050;
					default:
						goto end_IL_005f;
					case 0u:
						break;
					case 1u:
						goto end_IL_005f;
					}
					goto IL_007c;
					IL_0050:
					result = null;
					num3 = (int)((num2 * 1946176069) ^ 0x7C742337);
					continue;
					end_IL_005f:
					break;
				}
				break;
			}
		}
		return result;
	}

	public static void Prune(string dir, string pattern, int keep)
	{
		try
		{
			IEnumerator<FileInfo> enumerator = (from f in new DirectoryInfo(dir).GetFiles(pattern)
				orderby f.LastWriteTimeUtc descending
				select f).Skip(keep).GetEnumerator();
			try
			{
				while (true)
				{
					int num;
					int num2;
					if (enumerator.MoveNext())
					{
						num = -1926709800;
						num2 = -1926709800;
					}
					else
					{
						num = -40047439;
						num2 = -40047439;
					}
					while (true)
					{
						uint num3;
						switch ((num3 = (uint)(num ^ -4734493)) % 4)
						{
						case 3u:
							enumerator.Current.Delete();
							num = -1753240574;
							continue;
						case 0u:
							num = -1926709800;
							continue;
						default:
							return;
						case 1u:
							break;
						case 2u:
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
						IL_00d1:
						int num4 = -1248375555;
						while (true)
						{
							uint num3;
							switch ((num3 = (uint)(num4 ^ -4734493)) % 3)
							{
							case 1u:
								goto IL_00a1;
							default:
								goto end_IL_00b4;
							case 2u:
								break;
							case 0u:
								goto end_IL_00b4;
							}
							goto IL_00d1;
							IL_00a1:
							enumerator.Dispose();
							num4 = (int)(num3 * 776184721) ^ -1863245976;
							continue;
							end_IL_00b4:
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
}
