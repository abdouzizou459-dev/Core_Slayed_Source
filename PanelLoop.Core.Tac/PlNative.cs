using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using PanelLoop.Core.Cloud;

namespace PanelLoop.Core.Tac;

internal static class PlNative
{
	private sealed class Tally(string name)
	{
		public readonly string Name = name;

		public long Compared;

		public long Different;

		public long ManagedTicks;

		public long NativeTicks;

		public long NextReport = 1L;

		public long PlayCompared;

		public long PlayDifferent;
	}

	private const string Dll = "pl_native";

	internal const uint AbiMajor = 1u;

	internal const int Ok = 0;

	internal const int ErrArgument = -1;

	internal const int ErrInternal = -2;

	internal const int KnockSizesMax = 16;

	private static int _state;

	private static uint _minor;

	private static readonly object Gate = new object();

	internal static string? DirForTests;

	private static int _returned;

	private static readonly Tally Knock = new Tally(_003CModule_003E.smethod_2<string>(1694182551));

	private static readonly Tally Horse = new Tally(_003CModule_003E.smethod_6<string>(2013732237));

	private static readonly Tally Positions = new Tally(_003CModule_003E.smethod_2<string>(414921141));

	private static readonly Tally Wings;

	private static readonly Tally Lobby;

	private static volatile bool _playHasChecks;

	private static string Dir => DirForTests ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_4<string>(-1835500690));

	private static string MarkerFile
	{
		get
		{
			string dir = Dir;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-421985020));
			defaultInterpolatedStringHandler.AppendFormatted(Environment.ProcessId);
			defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-2040674206));
			return Path.Combine(dir, defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private static string OffFile => Path.Combine(Dir, _003CModule_003E.smethod_3<string>(1177202123));

	internal static bool Available
	{
		get
		{
			if (Loaded)
			{
				return !CloudUpdate.Off(_003CModule_003E.smethod_3<string>(175456731));
			}
			return false;
		}
	}

	private static bool Loaded
	{
		get
		{
			int num = Volatile.Read(in _state);
			if (num != 0)
			{
				goto IL_000e;
			}
			goto IL_0035;
			IL_000e:
			int num2 = -225860732;
			goto IL_0013;
			IL_0013:
			object gate = default;
			uint num3;
			switch ((num3 = (uint)(num2 ^ -27446613)) % 4)
			{
			case 0u:
				break;
			case 1u:
				goto IL_0035;
			default:
			{
				bool lockTaken = false;
				bool result = default;
				try
				{
					Monitor.Enter(gate, ref lockTaken);
					if (_state != 0)
					{
						goto IL_00a5;
					}
					goto IL_0106;
					IL_00a5:
					int num4 = -273516316;
					goto IL_00c5;
					IL_00c5:
					string text = default;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
					uint num6 = default;
					bool flag = default;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
					while (true)
					{
						switch ((num3 = (uint)(num4 ^ -27446613)) % 8)
						{
						case 7u:
							result = _state == 1;
							num4 = (int)(num3 * 857282415) ^ -156186872;
							continue;
						case 6u:
							TacLog.Write(_003CModule_003E.smethod_4<string>(1980260403) + text + _003CModule_003E.smethod_6<string>(351201606));
							num4 = -403226894;
							continue;
						case 3u:
							break;
						case 1u:
							Volatile.Write(ref _state, 2);
							num4 = ((int)num3 * -732522182) ^ -1655292924;
							continue;
						case 0u:
							goto IL_0106;
						case 2u:
							goto end_IL_0044;
						default:
							try
							{
								bool marked = Enter(31, _003CModule_003E.smethod_5<string>(1735822771));
								while (true)
								{
									IL_030c:
									int num5 = -1418735920;
									while (true)
									{
										switch ((num3 = (uint)(num5 ^ -27446613)) % 14)
										{
										case 13u:
											defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(-2086165618));
											num5 = -364363979;
											continue;
										case 10u:
											Volatile.Write(ref _minor, num6 & 0xFFFF);
											Volatile.Write(ref _state, flag ? 1 : 2);
											num5 = -146425102;
											continue;
										case 9u:
											defaultInterpolatedStringHandler2.AppendFormatted(num6 & 0xFFFF);
											defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(-1053958216));
											TacLog.Write(defaultInterpolatedStringHandler2.ToStringAndClear());
											num5 = -1549078159;
											continue;
										case 8u:
											defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(873804040));
											num5 = -1356259980;
											continue;
										case 7u:
											num6 = pl_abi_version();
											num5 = ((int)num3 * -977893460) ^ -1740377535;
											continue;
										case 6u:
											defaultInterpolatedStringHandler2.AppendFormatted(num6 >> 16);
											num5 = (int)(num3 * 1922882808) ^ -1588675109;
											continue;
										case 5u:
											defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(48, 2);
											num5 = -815586518;
											continue;
										case 4u:
										{
											Leave(31, marked);
											int num7;
											int num8;
											if (flag = num6 >> 16 == 1)
											{
												num7 = -390818634;
												num8 = -390818634;
											}
											else
											{
												num7 = -1976216204;
												num8 = -1976216204;
											}
											num5 = num7 ^ ((int)num3 * -127277701);
											continue;
										}
										case 3u:
											TacLog.Write(defaultInterpolatedStringHandler.ToStringAndClear());
											num5 = ((int)num3 * -512168072) ^ -1257942791;
											continue;
										case 2u:
											defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(-235419184));
											num5 = -970768274;
											continue;
										case 1u:
											defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(71, 1);
											num5 = (int)(num3 * 1549379) ^ -398576402;
											continue;
										case 0u:
											defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(851981296));
											defaultInterpolatedStringHandler.AppendFormatted(num6 >> 16);
											num5 = -262686273;
											continue;
										default:
											goto end_IL_02c1;
										case 12u:
											break;
										case 11u:
											goto end_IL_02c1;
										}
										goto IL_030c;
										continue;
										end_IL_02c1:
										break;
									}
									break;
								}
							}
							catch (Exception ex) when ((ex is DllNotFoundException || ex is EntryPointNotFoundException || ex is BadImageFormatException) ? true : false)
							{
								TacLog.Write(_003CModule_003E.smethod_2<string>(1311292299) + ex.GetType().Name + _003CModule_003E.smethod_4<string>(-834714006));
								Volatile.Write(ref _state, 2);
							}
							result = _state == 1;
							goto end_IL_0044;
						case 5u:
							result = false;
							goto end_IL_0044;
						}
						break;
					}
					goto IL_00a5;
					IL_0106:
					text = LeftOff();
					int num9;
					if (text != null)
					{
						num4 = -1847514875;
						num9 = -1847514875;
					}
					else
					{
						num4 = -1100868017;
						num9 = -1100868017;
					}
					goto IL_00c5;
					end_IL_0044:;
				}
				finally
				{
					if (lockTaken)
					{
						while (true)
						{
							IL_03cd:
							int num10 = -906835887;
							while (true)
							{
								switch ((num3 = (uint)(num10 ^ -27446613)) % 3)
								{
								case 1u:
									goto IL_039b;
								default:
									goto end_IL_03af;
								case 2u:
									break;
								case 0u:
									goto end_IL_03af;
								}
								goto IL_03cd;
								IL_039b:
								Monitor.Exit(gate);
								num10 = (int)(num3 * 1218494000) ^ -318138174;
								continue;
								end_IL_03af:
								break;
							}
							break;
						}
					}
				}
				return result;
			}
			case 3u:
				return num == 1;
			}
			goto IL_000e;
			IL_0035:
			gate = Gate;
			num2 = -288419495;
			goto IL_0013;
		}
	}

	internal static bool PositionsAvailable
	{
		get
		{
			if (Available)
			{
				return Volatile.Read(in _minor) >= 1;
			}
			return false;
		}
	}

	internal static bool ArrowsAvailable
	{
		get
		{
			if (Available)
			{
				return Volatile.Read(in _minor) >= 2;
			}
			return false;
		}
	}

	internal static bool LooksAvailable
	{
		get
		{
			if (Available)
			{
				return Volatile.Read(in _minor) >= 4;
			}
			return false;
		}
	}

	internal static bool PlayHasChecks => _playHasChecks;

	[DllImport("pl_native", CallingConvention = CallingConvention.Cdecl)]
	[DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
	private static extern uint pl_abi_version();

	[DllImport("pl_native", CallingConvention = CallingConvention.Cdecl)]
	[DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
	private static extern int pl_knock_score(ref byte bgra, nuint len, int stride, int width, int height, double x, double y, double reach, out double score);

	[DllImport("pl_native", CallingConvention = CallingConvention.Cdecl)]
	[DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
	private static extern int pl_horse_score(ref byte bgra, nuint len, int stride, int width, int height, double x, double y, double length, int dirX, int dirY, out double score);

	[DllImport("pl_native", CallingConvention = CallingConvention.Cdecl)]
	[DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
	private static extern int pl_knock_spot(int width, int height, int standard, double size, out double x, out double y, out double reach);

	[DllImport("pl_native", CallingConvention = CallingConvention.Cdecl)]
	[DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
	private static extern int pl_knock_sizes(int fourK, double size, ref double sizes, nuint capacity, out nuint count);

	[DllImport("pl_native", CallingConvention = CallingConvention.Cdecl)]
	[DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
	private static extern int pl_horse_length(int width, int height, int standard, double size, out double length);

	private static string Stamp()
	{
		string result = default;
		try
		{
			FileInfo fileInfo = new FileInfo(Path.Combine(AppContext.BaseDirectory, _003CModule_003E.smethod_4<string>(43193921)));
			string text;
			if (fileInfo.Exists)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				defaultInterpolatedStringHandler.AppendFormatted(fileInfo.Length);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(605952713));
				defaultInterpolatedStringHandler.AppendFormatted(fileInfo.LastWriteTimeUtc.Ticks);
				text = defaultInterpolatedStringHandler.ToStringAndClear();
				goto IL_0070;
			}
			goto IL_0091;
			IL_0091:
			int num = 1012112639;
			goto IL_0076;
			IL_0070:
			result = text;
			num = 1881523809;
			goto IL_0076;
			IL_0076:
			switch ((uint)(num ^ 0x3A717E79) % 3u)
			{
			case 1u:
				break;
			default:
				goto end_IL_0000;
			case 2u:
				goto IL_0091;
			case 0u:
				goto end_IL_0000;
			}
			text = _003CModule_003E.smethod_5<string>(-1347414567);
			goto IL_0070;
			end_IL_0000:;
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			while (true)
			{
				IL_00f7:
				int num2 = 1427576629;
				while (true)
				{
					switch ((uint)(num2 ^ 0x3A717E79) % 3u)
					{
					case 1u:
						goto IL_00cc;
					default:
						goto end_IL_00dc;
					case 2u:
						break;
					case 0u:
						goto end_IL_00dc;
					}
					goto IL_00f7;
					IL_00cc:
					result = _003CModule_003E.smethod_4<string>(-1353230859);
					num2 = 2003301988;
					continue;
					end_IL_00dc:
					break;
				}
				break;
			}
		}
		return result;
	}

	internal static string? LeftOff()
	{
		string result = default;
		try
		{
			if (Directory.Exists(Dir))
			{
				goto IL_000f;
			}
			goto IL_033d;
			IL_000f:
			string text = Stamp();
			string[] files = Directory.GetFiles(Dir, _003CModule_003E.smethod_4<string>(-185346756));
			int num = -1389983591;
			goto IL_002f;
			IL_002f:
			int result2 = default;
			bool flag = default;
			string path = default;
			int num3 = default;
			string[] array = default;
			string text2 = default;
			while (true)
			{
				int num4;
				uint num2;
				switch ((num2 = (uint)(num ^ -426562398)) % 8)
				{
				case 7u:
					break;
				default:
					try
					{
						Process processById = Process.GetProcessById(result2);
						try
						{
							flag = !processById.HasExited;
						}
						finally
						{
							if (processById != null)
							{
								while (true)
								{
									IL_00b0:
									int num5 = -512500847;
									while (true)
									{
										switch ((num2 = (uint)(num5 ^ -426562398)) % 3)
										{
										case 1u:
											goto IL_007d;
										default:
											goto end_IL_0092;
										case 2u:
											break;
										case 0u:
											goto end_IL_0092;
										}
										goto IL_00b0;
										IL_007d:
										((IDisposable)processById).Dispose();
										num5 = ((int)num2 * -760083648) ^ -1962927550;
										continue;
										end_IL_0092:
										break;
									}
									break;
								}
							}
						}
					}
					catch (Exception ex) when ((ex is ArgumentException || ex is InvalidOperationException || ex is Win32Exception) ? true : false)
					{
						while (true)
						{
							IL_0127:
							int num6 = -1452743532;
							while (true)
							{
								switch ((num2 = (uint)(num6 ^ -426562398)) % 3)
								{
								case 2u:
									goto IL_00f8;
								default:
									goto end_IL_0109;
								case 0u:
									break;
								case 1u:
									goto end_IL_0109;
								}
								goto IL_0127;
								IL_00f8:
								flag = false;
								num6 = ((int)num2 * -734312010) ^ 0x43A22D86;
								continue;
								end_IL_0109:
								break;
							}
							break;
						}
					}
					if (!flag)
					{
						goto IL_01e4;
					}
					goto IL_0304;
				case 2u:
					path = files[num3];
					num = -1597479598;
					continue;
				case 5u:
					if (result2 != Environment.ProcessId)
					{
						num = (int)((num2 * 278756801) ^ 0x1DDE9DC9);
						continue;
					}
					goto IL_0304;
				case 4u:
					goto IL_033d;
				case 3u:
					num3 = 0;
					goto IL_02a2;
				case 0u:
					if (int.TryParse(Path.GetFileNameWithoutExtension(path).Substring(_003CModule_003E.smethod_3<string>(1242940325).Length), out result2))
					{
						num = -1262000985;
						continue;
					}
					goto IL_0304;
				case 1u:
					{
						result = null;
						goto end_IL_0000;
					}
					IL_02a2:
					if (num3 >= files.Length)
					{
						num4 = -1378437541;
						goto IL_02ae;
					}
					goto case 2u;
					IL_01e4:
					num4 = -1416316908;
					goto IL_02ae;
					IL_0304:
					num3++;
					num4 = -1277562654;
					goto IL_02ae;
					IL_02ae:
					while (true)
					{
						switch ((num2 = (uint)(num4 ^ -426562398)) % 16)
						{
						case 15u:
							File.Delete(path);
							num4 = ((int)num2 * -1728061631) ^ 0x584A3228;
							continue;
						case 13u:
							result = null;
							num4 = ((int)num2 * -1755927221) ^ 0x13142873;
							continue;
						case 12u:
							break;
						case 9u:
						{
							int num9;
							int num10;
							if (!File.Exists(OffFile))
							{
								num9 = 608834991;
								num10 = 608834991;
							}
							else
							{
								num9 = 1653387134;
								num10 = 1653387134;
							}
							num4 = num9 ^ (int)(num2 * 2082002672);
							continue;
						}
						case 8u:
							result = array[1];
							num4 = ((int)num2 * -369435984) ^ -1566228698;
							continue;
						case 7u:
							goto end_IL_02ae;
						case 6u:
							text2 = File.ReadAllText(path).Trim();
							num4 = ((int)num2 * -1236048200) ^ 0x6193090D;
							continue;
						case 5u:
						{
							string offFile = OffFile;
							string text3 = text;
							string text4 = _003CModule_003E.smethod_2<string>(1084527945);
							int length = text2.Length;
							File.WriteAllText(offFile, text3 + text4 + ((length <= 0 || length >= 60) ? _003CModule_003E.smethod_5<string>(-453983294) : text2));
							num4 = -676588439;
							continue;
						}
						case 3u:
						{
							int num7;
							int num8;
							if (array[0] == text)
							{
								num7 = -1679645892;
								num8 = -1679645892;
							}
							else
							{
								num7 = -937477978;
								num8 = -937477978;
							}
							num4 = num7 ^ ((int)num2 * -90978670);
							continue;
						}
						case 2u:
							File.Delete(OffFile);
							num4 = -777804093;
							continue;
						case 1u:
							result = null;
							num4 = ((int)num2 * -320488071) ^ -1451073791;
							continue;
						case 0u:
							goto IL_02a2;
						default:
							goto end_IL_0000;
						case 11u:
							goto IL_0304;
						case 4u:
							goto end_IL_0000;
						case 10u:
							goto end_IL_0000;
						case 14u:
							goto end_IL_0000;
						}
						array = File.ReadAllText(OffFile).Trim().Split('|');
						int num11;
						if (array.Length == 2)
						{
							num4 = -59735391;
							num11 = -59735391;
						}
						else
						{
							num4 = -2143832304;
							num11 = -2143832304;
						}
						continue;
						end_IL_02ae:
						break;
					}
					goto IL_01e4;
				}
				break;
			}
			goto IL_000f;
			IL_033d:
			num = -1997638021;
			goto IL_002f;
			end_IL_0000:;
		}
		catch (Exception ex2) when ((ex2 is IOException || ex2 is UnauthorizedAccessException) ? true : false)
		{
			result = null;
		}
		return result;
	}

	private static bool Enter(int bit, string name)
	{
		if ((Volatile.Read(in _returned) & (1 << bit)) != 0)
		{
			uint num = 245721941u;
			return false;
		}
		bool result = default;
		try
		{
			Directory.CreateDirectory(Dir);
			File.WriteAllText(MarkerFile, name);
			while (true)
			{
				IL_0060:
				int num2 = -478266173;
				while (true)
				{
					uint num;
					switch ((num = (uint)(num2 ^ -1805471688)) % 3)
					{
					case 1u:
						goto IL_0034;
					default:
						goto end_IL_0043;
					case 2u:
						break;
					case 0u:
						goto end_IL_0043;
					}
					goto IL_0060;
					IL_0034:
					result = true;
					num2 = ((int)num * -1606213572) ^ -441230308;
					continue;
					end_IL_0043:
					break;
				}
				break;
			}
		}
		catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
		{
			while (true)
			{
				IL_00c1:
				int num3 = -2032246340;
				while (true)
				{
					uint num;
					switch ((num = (uint)(num3 ^ -1805471688)) % 3)
					{
					case 1u:
						goto IL_0095;
					default:
						goto end_IL_00a4;
					case 0u:
						break;
					case 2u:
						goto end_IL_00a4;
					}
					goto IL_00c1;
					IL_0095:
					result = false;
					num3 = (int)(num * 1987475854) ^ -1303319215;
					continue;
					end_IL_00a4:
					break;
				}
				break;
			}
		}
		return result;
	}

	private static void Leave(int bit, bool marked)
	{
		if ((Volatile.Read(in _returned) & (1 << bit)) == 0)
		{
			goto IL_0042;
		}
		goto IL_0078;
		IL_0042:
		int num = -320566540;
		goto IL_0047;
		IL_0047:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -894652979)) % 5)
			{
			case 1u:
				Interlocked.Or(ref _returned, 1 << bit);
				num = ((int)num2 * -1864938659) ^ -1340457469;
				continue;
			case 0u:
				break;
			case 4u:
				goto IL_0078;
			default:
				try
				{
					File.Delete(MarkerFile);
					return;
				}
				catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) ? true : false)
				{
					return;
				}
			case 3u:
				return;
			}
			break;
		}
		goto IL_0042;
		IL_0078:
		int num3;
		if (!marked)
		{
			num = -135922180;
			num3 = -135922180;
		}
		else
		{
			num = -2065984506;
			num3 = -2065984506;
		}
		goto IL_0047;
	}

	internal static void ForgetForTests()
	{
		object gate = Gate;
		bool lockTaken = false;
		try
		{
			Monitor.Enter(gate, ref lockTaken);
			while (true)
			{
				int num = -2030233796;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -155017364)) % 3)
					{
					case 1u:
						goto IL_0012;
					case 2u:
						break;
					default:
						_returned = 0;
						return;
					}
					break;
					IL_0012:
					_state = 0;
					num = (int)(num2 * 1384613826) ^ -357453985;
				}
			}
		}
		finally
		{
			if (lockTaken)
			{
				while (true)
				{
					IL_0086:
					int num3 = -1257878668;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num3 ^ -155017364)) % 3)
						{
						case 1u:
							goto IL_0056;
						default:
							goto end_IL_0069;
						case 0u:
							break;
						case 2u:
							goto end_IL_0069;
						}
						goto IL_0086;
						IL_0056:
						Monitor.Exit(gate);
						num3 = ((int)num2 * -256939263) ^ -1023490768;
						continue;
						end_IL_0069:
						break;
					}
					break;
				}
			}
		}
	}

	internal static int TryKnock(ReadOnlySpan<byte> bgra, int stride, int width, int height, double x, double y, double reach, out double score)
	{
		score = 0.0;
		if (bgra.IsEmpty)
		{
			return -1;
		}
		bool marked = Enter(0, _003CModule_003E.smethod_6<string>(-2085143683));
		int result = pl_knock_score(ref MemoryMarshal.GetReference(bgra), (nuint)bgra.Length, stride, width, height, x, y, reach, out score);
		Leave(0, marked);
		return result;
	}

	internal static int TryHorse(ReadOnlySpan<byte> bgra, int stride, int width, int height, double x, double y, double length, (int X, int Y) dir, out double score)
	{
		score = 0.0;
		if (bgra.IsEmpty)
		{
			return -1;
		}
		bool marked = Enter(1, _003CModule_003E.smethod_3<string>(352318696));
		int result = pl_horse_score(ref MemoryMarshal.GetReference(bgra), (nuint)bgra.Length, stride, width, height, x, y, length, dir.X, dir.Y, out score);
		Leave(1, marked);
		return result;
	}

	internal static int TryKnockSpot(int width, int height, TacHudFamily family, double size, out (double X, double Y, double Reach) spot)
	{
		bool marked = Enter(2, _003CModule_003E.smethod_6<string>(1677352187));
		int result = pl_knock_spot(width, height, (family == TacHudFamily.Standard) ? 1 : 0, size, out var x, out var y, out var reach);
		Leave(2, marked);
		spot = (X: x, Y: y, Reach: reach);
		return result;
	}

	internal static int TryKnockSizes(TacScalePreset picture, double size, out double[] sizes)
	{
		Span<double> span = stackalloc double[16];
		bool marked = default;
		int num3 = default;
		nuint count = default;
		while (true)
		{
			int num = 1227868650;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0xA421D6D)) % 6)
				{
				case 5u:
					Leave(3, marked);
					num = (int)((num2 * 71652472) ^ 0x5D74DF81);
					continue;
				case 4u:
					sizes = ((num3 != 0 || count > (nuint)span.Length) ? Array.Empty<double>() : span.Slice(0, (int)count).ToArray());
					num = 917553432;
					continue;
				case 2u:
					num3 = pl_knock_sizes((picture == TacScalePreset.P4K) ? 1 : 0, size, ref MemoryMarshal.GetReference(span), (nuint)span.Length, out count);
					num = ((int)num2 * -565119363) ^ -1386098380;
					continue;
				case 1u:
					marked = Enter(3, _003CModule_003E.smethod_6<string>(873617064));
					num = 305300513;
					continue;
				case 0u:
					break;
				default:
					return num3;
				}
				break;
			}
		}
	}

	internal static int TryHorseLength(int width, int height, TacHudFamily family, double size, out double length)
	{
		bool marked = Enter(4, _003CModule_003E.smethod_4<string>(475086798));
		int result = pl_horse_length(width, height, (family == TacHudFamily.Standard) ? 1 : 0, size, out length);
		Leave(4, marked);
		return result;
	}

	[DllImport("pl_native", CallingConvention = CallingConvention.Cdecl)]
	[DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
	private static extern int pl_wing_score(ref byte bgra, nuint len, int stride, int width, int height, double x, double y, double length, int which, out double score);

	[DllImport("pl_native", CallingConvention = CallingConvention.Cdecl)]
	[DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory)]
	private static extern int pl_lobby_start(ref byte bgra, nuint len, int stride, int width, int height, int viewWidth, int viewHeight, out int seen);

	internal static int TryWing(ReadOnlySpan<byte> bgra, int stride, int width, int height, double x, double y, double length, int which, out double score)
	{
		score = 0.0;
		if (bgra.IsEmpty)
		{
			return -1;
		}
		bool marked = Enter(7, _003CModule_003E.smethod_4<string>(246546121));
		int result = pl_wing_score(ref MemoryMarshal.GetReference(bgra), (nuint)bgra.Length, stride, width, height, x, y, length, which, out score);
		Leave(7, marked);
		return result;
	}

	internal static int TryLobbyStart(ReadOnlySpan<byte> bgra, int stride, int width, int height, int viewWidth, int viewHeight, out bool seen)
	{
		seen = false;
		while (true)
		{
			int num = 1677840126;
			while (true)
			{
				uint num2;
				int num3;
				switch ((num2 = (uint)(num ^ 0x1D6FBF27)) % 4)
				{
				case 1u:
				{
					int num4;
					if (!bgra.IsEmpty)
					{
						num3 = -1929185430;
						num4 = -1929185430;
					}
					else
					{
						num3 = -1282363381;
						num4 = -1282363381;
					}
					goto IL_0025;
				}
				case 0u:
					break;
				default:
				{
					bool marked = Enter(8, _003CModule_003E.smethod_2<string>(-119654154));
					int result = pl_lobby_start(ref MemoryMarshal.GetReference(bgra), (nuint)bgra.Length, stride, width, height, viewWidth, viewHeight, out var seen2);
					Leave(8, marked);
					seen = seen2 != 0;
					return result;
				}
				case 3u:
					return -1;
				}
				break;
				IL_0025:
				num = num3 ^ (int)(num2 * 282360487);
			}
		}
	}

	internal static double KnockScore(ReadOnlySpan<byte> bgra, int stride, int width, int height, double x, double y, double reach)
	{
		long timestamp = Stopwatch.GetTimestamp();
		long timestamp2 = default;
		int num4 = default;
		double score = default;
		double num3 = default;
		bool flag = default;
		while (true)
		{
			int num = -1865937407;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1676759695)) % 7)
				{
				case 6u:
					timestamp2 = Stopwatch.GetTimestamp();
					num = -169727186;
					continue;
				case 4u:
					num4 = TryKnock(bgra, stride, width, height, x, y, reach, out score);
					num = ((int)num2 * -262285048) ^ 0x7018BE6E;
					continue;
				case 3u:
				{
					num3 = TacKnockLook.Score(bgra, stride, width, height, x, y, reach);
					int num5;
					int num6;
					if (Available)
					{
						num5 = -792617535;
						num6 = -792617535;
					}
					else
					{
						num5 = -56726402;
						num6 = -56726402;
					}
					num = num5 ^ (int)(num2 * 611181432);
					continue;
				}
				case 0u:
					flag = Same(num3, score);
					num = (int)((num2 * 1094601893) ^ 0x66206094);
					continue;
				case 2u:
					break;
				default:
				{
					Tally knock = Knock;
					int status = num4;
					bool same = flag;
					object differs;
					if (!flag)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(761821445));
						defaultInterpolatedStringHandler.AppendFormatted(num3, _003CModule_003E.smethod_6<string>(1380948570));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(258080631));
						defaultInterpolatedStringHandler.AppendFormatted(score, _003CModule_003E.smethod_4<string>(-1160944963));
						differs = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						differs = null;
					}
					Compare(knock, status, same, (string?)differs, timestamp2 - timestamp, Stopwatch.GetTimestamp() - timestamp2);
					return num3;
				}
				case 5u:
					return num3;
				}
				break;
			}
		}
	}

	internal static double HorseScore(ReadOnlySpan<byte> bgra, int stride, int width, int height, double x, double y, double length, (int X, int Y) dir)
	{
		long timestamp = Stopwatch.GetTimestamp();
		int num6 = default;
		double score = default;
		double num3 = default;
		long timestamp2 = default;
		while (true)
		{
			int num = -1551954523;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -467667010)) % 7)
				{
				case 6u:
					num6 = TryHorse(bgra, stride, width, height, x, y, length, dir, out score);
					num = ((int)num2 * -2018063250) ^ -1366193813;
					continue;
				case 5u:
				{
					bool flag = Same(num3, score);
					Tally horse = Horse;
					int status = num6;
					bool same = flag;
					object differs;
					if (!flag)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(630957547));
						defaultInterpolatedStringHandler.AppendFormatted(num3, _003CModule_003E.smethod_6<string>(1380948570));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-1301520496));
						defaultInterpolatedStringHandler.AppendFormatted(score, _003CModule_003E.smethod_6<string>(1380948570));
						differs = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						differs = null;
					}
					Compare(horse, status, same, (string?)differs, timestamp2 - timestamp, Stopwatch.GetTimestamp() - timestamp2);
					num = -638247864;
					continue;
				}
				case 2u:
				{
					num3 = TacHorseLook.Score(bgra, stride, width, height, x, y, length, dir);
					int num4;
					int num5;
					if (!ArrowsAvailable)
					{
						num4 = -650609517;
						num5 = -650609517;
					}
					else
					{
						num4 = -2027358173;
						num5 = -2027358173;
					}
					num = num4 ^ ((int)num2 * -1807904960);
					continue;
				}
				case 1u:
					timestamp2 = Stopwatch.GetTimestamp();
					num = -1161532553;
					continue;
				case 4u:
					break;
				default:
					return num3;
				case 3u:
					return num3;
				}
				break;
			}
		}
	}

	internal static double WingScore(ReadOnlySpan<byte> bgra, int stride, int width, int height, double x, double y, double length, int which)
	{
		long timestamp = Stopwatch.GetTimestamp();
		double num3 = default;
		long timestamp2 = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			int num = -521559563;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1626936980)) % 13)
				{
				case 12u:
				{
					int status = TryWing(bgra, stride, width, height, x, y, length, which, out var score);
					bool flag3 = Same(num3, score);
					Tally wings = Wings;
					bool same = flag3;
					object differs;
					if (!flag3)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 3);
						defaultInterpolatedStringHandler.AppendFormatted((which == 0) ? _003CModule_003E.smethod_5<string>(1190272921) : _003CModule_003E.smethod_3<string>(1399449649));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(54252466));
						defaultInterpolatedStringHandler.AppendFormatted(num3, _003CModule_003E.smethod_2<string>(335400975));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(258080631));
						defaultInterpolatedStringHandler.AppendFormatted(score, _003CModule_003E.smethod_4<string>(-1160944963));
						differs = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						differs = null;
					}
					Compare(wings, status, same, (string?)differs, timestamp2 - timestamp, Stopwatch.GetTimestamp() - timestamp2);
					num = -2000738954;
					continue;
				}
				case 10u:
				{
					int num7;
					int num8;
					if ((uint)which <= 1u)
					{
						num7 = -590218299;
						num8 = -590218299;
					}
					else
					{
						num7 = -378757448;
						num8 = -378757448;
					}
					num = num7 ^ (int)(num2 * 1477007542);
					continue;
				}
				case 7u:
					num3 = TacWingLook.Score(bgra, stride, width, height, x, y, length, which);
					num = (int)((num2 * 1132946964) ^ 0x297B4DDF);
					continue;
				case 6u:
				{
					int num5;
					int num6;
					if (flag2)
					{
						num5 = 1957086623;
						num6 = 1957086623;
					}
					else
					{
						num5 = 1733841431;
						num6 = 1733841431;
					}
					num = num5 ^ ((int)num2 * -1168593848);
					continue;
				}
				case 5u:
					flag2 = !LooksAvailable;
					num = ((int)num2 * -76087399) ^ 0x211FF8B6;
					continue;
				case 4u:
					timestamp2 = Stopwatch.GetTimestamp();
					num = -199862539;
					continue;
				case 3u:
					flag2 = !flag;
					num = -956345481;
					continue;
				case 2u:
				{
					int num4;
					if (flag2)
					{
						num = -1339817911;
						num4 = -1339817911;
					}
					else
					{
						num = -1245925854;
						num4 = -1245925854;
					}
					continue;
				}
				case 1u:
					flag = false;
					num = -117775806;
					continue;
				case 0u:
					flag = true;
					num = ((int)num2 * -406634796) ^ -352395298;
					continue;
				case 11u:
					break;
				case 8u:
					return num3;
				default:
					return num3;
				}
				break;
			}
		}
	}

	internal static bool LobbyStart(ReadOnlySpan<byte> bgra, int stride, int width, int height, int viewWidth, int viewHeight)
	{
		long timestamp = Stopwatch.GetTimestamp();
		bool flag2 = default;
		bool flag = default;
		bool seen = default;
		long timestamp2 = default;
		int num3 = default;
		while (true)
		{
			int num = -1009685933;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -844723000)) % 14)
				{
				case 13u:
				{
					int num16;
					int num17;
					if (bgra.Length < (long)(height - 1) * (long)stride + width * 4L)
					{
						num16 = -1767681659;
						num17 = -1767681659;
					}
					else
					{
						num16 = -1362586551;
						num17 = -1362586551;
					}
					num = num16 ^ (int)(num2 * 866572519);
					continue;
				}
				case 12u:
					flag2 = flag == seen;
					num = (int)(num2 * 1795592644) ^ -896550234;
					continue;
				case 11u:
				{
					flag = TacLobbyLook.Start(bgra, stride, width, height, viewWidth, viewHeight);
					int num8;
					int num9;
					if (!LooksAvailable)
					{
						num8 = -1337241511;
						num9 = -1337241511;
					}
					else
					{
						num8 = -1625956069;
						num9 = -1625956069;
					}
					num = num8 ^ (int)(num2 * 127661677);
					continue;
				}
				case 10u:
				{
					int num12;
					int num13;
					if (viewWidth > 0)
					{
						num12 = 1026144881;
						num13 = 1026144881;
					}
					else
					{
						num12 = 1745320076;
						num13 = 1745320076;
					}
					num = num12 ^ (int)(num2 * 1137723141);
					continue;
				}
				case 9u:
					timestamp2 = Stopwatch.GetTimestamp();
					num = -701194395;
					continue;
				case 7u:
				{
					int num4;
					int num5;
					if (stride >= width * 4)
					{
						num4 = -2070130746;
						num5 = -2070130746;
					}
					else
					{
						num4 = -1029449267;
						num5 = -1029449267;
					}
					num = num4 ^ ((int)num2 * -1665598541);
					continue;
				}
				case 6u:
				{
					int num6;
					int num7;
					if (width > 0)
					{
						num6 = 1466139176;
						num7 = 1466139176;
					}
					else
					{
						num6 = 939272006;
						num7 = 939272006;
					}
					num = num6 ^ (int)(num2 * 639030312);
					continue;
				}
				case 5u:
				{
					int num14;
					int num15;
					if (viewHeight <= 0)
					{
						num14 = -1426963396;
						num15 = -1426963396;
					}
					else
					{
						num14 = -1103344309;
						num15 = -1103344309;
					}
					num = num14 ^ (int)(num2 * 1077407806);
					continue;
				}
				case 4u:
				{
					int num10;
					int num11;
					if (height > 0)
					{
						num10 = 453597345;
						num11 = 453597345;
					}
					else
					{
						num10 = 1411662246;
						num11 = 1411662246;
					}
					num = num10 ^ (int)(num2 * 127732754);
					continue;
				}
				case 2u:
				{
					Tally lobby = Lobby;
					int status = num3;
					bool same = flag2;
					object differs;
					if (!flag2)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(25, 6);
						defaultInterpolatedStringHandler.AppendFormatted(width);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(492295876));
						defaultInterpolatedStringHandler.AppendFormatted(height);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1923475964));
						defaultInterpolatedStringHandler.AppendFormatted(viewWidth);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(279494349));
						defaultInterpolatedStringHandler.AppendFormatted(viewHeight);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(582241431));
						defaultInterpolatedStringHandler.AppendFormatted(flag);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-2111354693));
						defaultInterpolatedStringHandler.AppendFormatted(seen);
						differs = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						differs = null;
					}
					Compare(lobby, status, same, (string?)differs, timestamp2 - timestamp, Stopwatch.GetTimestamp() - timestamp2);
					num = -413847683;
					continue;
				}
				case 1u:
					num3 = TryLobbyStart(bgra, stride, width, height, viewWidth, viewHeight, out seen);
					num = ((int)num2 * -2002534461) ^ -1164910035;
					continue;
				case 0u:
					break;
				default:
					return flag;
				case 8u:
					return flag;
				}
				break;
			}
		}
	}

	internal static (double X, double Y, double Reach) KnockSpot(int width, int height, TacHudFamily family, double size)
	{
		long timestamp = Stopwatch.GetTimestamp();
		int num4 = default;
		(double, double, double) spot = default;
		(double, double, double) result = default;
		long timestamp2 = default;
		while (true)
		{
			int num = -619166573;
			while (true)
			{
				uint num2;
				int num3;
				bool flag;
				Tally positions;
				int status;
				bool same;
				object differs;
				switch ((num2 = (uint)(num ^ -257220544)) % 10)
				{
				case 8u:
					num4 = TryKnockSpot(width, height, family, size, out spot);
					num = (int)(num2 * 218351962) ^ -1255591954;
					continue;
				case 6u:
				{
					int num7;
					int num8;
					if (!double.IsFinite(size))
					{
						num7 = 290605818;
						num8 = 290605818;
					}
					else
					{
						num7 = 1292097476;
						num8 = 1292097476;
					}
					num = num7 ^ ((int)num2 * -377356319);
					continue;
				}
				case 5u:
					if (Same(result.Item2, spot.Item2))
					{
						num = ((int)num2 * -1604747607) ^ 0x69D35364;
						continue;
					}
					goto IL_0134;
				case 4u:
				{
					int num5;
					int num6;
					if (PositionsAvailable)
					{
						num5 = -1709159889;
						num6 = -1709159889;
					}
					else
					{
						num5 = -1003288282;
						num6 = -1003288282;
					}
					num = num5 ^ (int)(num2 * 1257872557);
					continue;
				}
				case 3u:
					result = TacKnockLook.Expected(width, height, family, size);
					num = (int)(num2 * 267683619) ^ -267734205;
					continue;
				case 1u:
					timestamp2 = Stopwatch.GetTimestamp();
					num = -1388676592;
					continue;
				case 0u:
					if (Same(result.Item1, spot.Item1))
					{
						num = (int)(num2 * 1263300336) ^ -1230083805;
						continue;
					}
					goto IL_0134;
				case 9u:
					break;
				case 2u:
					return result;
				default:
					{
						num3 = (Same(result.Item3, spot.Item3) ? 1 : 0);
						goto IL_0149;
					}
					IL_0149:
					flag = (byte)num3 != 0;
					positions = Positions;
					status = num4;
					same = flag;
					if (!flag)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 10);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1652212267));
						defaultInterpolatedStringHandler.AppendFormatted(width);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(279494349));
						defaultInterpolatedStringHandler.AppendFormatted(height);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-654881316));
						defaultInterpolatedStringHandler.AppendFormatted(family);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-654881316));
						defaultInterpolatedStringHandler.AppendFormatted(size, _003CModule_003E.smethod_6<string>(1380948570));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1991318948));
						defaultInterpolatedStringHandler.AppendFormatted(result.Item1, _003CModule_003E.smethod_4<string>(-1160944963));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-1269293876));
						defaultInterpolatedStringHandler.AppendFormatted(result.Item2, _003CModule_003E.smethod_4<string>(-1160944963));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1192047839));
						defaultInterpolatedStringHandler.AppendFormatted(result.Item3, _003CModule_003E.smethod_4<string>(-1160944963));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-1339518309));
						defaultInterpolatedStringHandler.AppendFormatted(spot.Item1, _003CModule_003E.smethod_3<string>(1116144200));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-1269293876));
						defaultInterpolatedStringHandler.AppendFormatted(spot.Item2, _003CModule_003E.smethod_4<string>(-1160944963));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-1269293876));
						defaultInterpolatedStringHandler.AppendFormatted(spot.Item3, _003CModule_003E.smethod_2<string>(335400975));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-1107319697));
						differs = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						differs = null;
					}
					Compare(positions, status, same, (string?)differs, timestamp2 - timestamp, Stopwatch.GetTimestamp() - timestamp2);
					return result;
					IL_0134:
					num3 = 0;
					goto IL_0149;
				}
				break;
			}
		}
	}

	internal static double[] KnockSizes(TacScalePreset picture, double size)
	{
		long timestamp = Stopwatch.GetTimestamp();
		double[] array = TacKnockLook.Sizes(picture, size);
		double[] sizes = default;
		long timestamp2 = default;
		int num3 = default;
		while (true)
		{
			int num = -973818492;
			while (true)
			{
				uint num2;
				int num6;
				bool flag;
				Tally positions;
				int status;
				bool same;
				object differs;
				switch ((num2 = (uint)(num ^ -701734747)) % 8)
				{
				case 6u:
				{
					int num7;
					int num8;
					if (PositionsAvailable)
					{
						num7 = 1826446397;
						num8 = 1826446397;
					}
					else
					{
						num7 = 168061450;
						num8 = 168061450;
					}
					num = num7 ^ ((int)num2 * -501174732);
					continue;
				}
				case 4u:
					num6 = (array.Zip(sizes).All(((double First, double Second) p) => Same(p.First, p.Second)) ? 1 : 0);
					goto IL_006b;
				case 2u:
					if (array.Length == sizes.Length)
					{
						num = (int)((num2 * 130039768) ^ 0x334F1BD1);
						continue;
					}
					num6 = 0;
					goto IL_006b;
				case 1u:
				{
					int num4;
					int num5;
					if (!double.IsFinite(size))
					{
						num4 = 1618818811;
						num5 = 1618818811;
					}
					else
					{
						num4 = 516753554;
						num5 = 516753554;
					}
					num = num4 ^ (int)(num2 * 2116002761);
					continue;
				}
				case 0u:
					timestamp2 = Stopwatch.GetTimestamp();
					num3 = TryKnockSizes(picture, size, out sizes);
					num = -1838858073;
					continue;
				case 5u:
					break;
				default:
					return array;
				case 7u:
					{
						return array;
					}
					IL_006b:
					flag = (byte)num6 != 0;
					positions = Positions;
					status = num3;
					same = flag;
					if (!flag)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 4);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1391004538));
						defaultInterpolatedStringHandler.AppendFormatted(picture);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-654881316));
						defaultInterpolatedStringHandler.AppendFormatted(size, _003CModule_003E.smethod_5<string>(444519089));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-1828963938));
						defaultInterpolatedStringHandler.AppendFormatted(List(array));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-1699523178));
						defaultInterpolatedStringHandler.AppendFormatted(List(sizes));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(2027565970));
						differs = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						differs = null;
					}
					Compare(positions, status, same, (string?)differs, timestamp2 - timestamp, Stopwatch.GetTimestamp() - timestamp2);
					num = -149245002;
					continue;
				}
				break;
			}
		}
	}

	internal static double HorseLength(int width, int height, TacHudFamily family, double size)
	{
		long timestamp = Stopwatch.GetTimestamp();
		double num = TacHorseLook.Length(width, height, family, size);
		long timestamp2 = default;
		int num4 = default;
		double length = default;
		bool flag = default;
		while (true)
		{
			int num2 = 1414258917;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num2 ^ 0x6D9D3157)) % 7)
				{
				case 5u:
					timestamp2 = Stopwatch.GetTimestamp();
					num2 = 434763177;
					continue;
				case 2u:
				{
					int num5;
					int num6;
					if (PositionsAvailable)
					{
						num5 = -893832786;
						num6 = -893832786;
					}
					else
					{
						num5 = -798641211;
						num6 = -798641211;
					}
					num2 = num5 ^ ((int)num3 * -1469818349);
					continue;
				}
				case 1u:
				{
					int num7;
					int num8;
					if (double.IsFinite(size))
					{
						num7 = 2111327206;
						num8 = 2111327206;
					}
					else
					{
						num7 = 869874638;
						num8 = 869874638;
					}
					num2 = num7 ^ (int)(num3 * 1631956401);
					continue;
				}
				case 0u:
					num4 = TryHorseLength(width, height, family, size, out length);
					flag = Same(num, length);
					num2 = (int)((num3 * 2030609063) ^ 0x75ED9202);
					continue;
				case 4u:
					break;
				default:
				{
					Tally positions = Positions;
					int status = num4;
					bool same = flag;
					object differs;
					if (!flag)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 6);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(898576953));
						defaultInterpolatedStringHandler.AppendFormatted(width);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-87989140));
						defaultInterpolatedStringHandler.AppendFormatted(height);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1403119222));
						defaultInterpolatedStringHandler.AppendFormatted(family);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1155800817));
						defaultInterpolatedStringHandler.AppendFormatted(size, _003CModule_003E.smethod_2<string>(335400975));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(54252466));
						defaultInterpolatedStringHandler.AppendFormatted(num, _003CModule_003E.smethod_3<string>(1116144200));
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-82815798));
						defaultInterpolatedStringHandler.AppendFormatted(length, _003CModule_003E.smethod_4<string>(-1160944963));
						differs = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						differs = null;
					}
					Compare(positions, status, same, (string?)differs, timestamp2 - timestamp, Stopwatch.GetTimestamp() - timestamp2);
					return num;
				}
				case 6u:
					return num;
				}
				break;
			}
		}
	}

	private static bool Same(double a, double b)
	{
		return BitConverter.DoubleToInt64Bits(a) == BitConverter.DoubleToInt64Bits(b);
	}

	private static string List(double[] v)
	{
		return string.Join(_003CModule_003E.smethod_5<string>(827298187), v.Select((double d) => d.ToString(_003CModule_003E.smethod_3<string>(1116144200))));
	}

	private static void Compare(Tally t, int status, bool same, string? differs, long managedTicks, long nativeTicks)
	{
		if (status != 0)
		{
			goto IL_006a;
		}
		goto IL_00e5;
		IL_006a:
		int num = 683004434;
		goto IL_00ae;
		IL_00ae:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		object gate = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		double num4 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x2CCEA45A)) % 9)
			{
			case 7u:
				defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(-1233427033));
				num = 1071465791;
				continue;
			case 5u:
				Volatile.Write(ref _state, 2);
				num = (int)(num2 * 132254064) ^ -854374462;
				continue;
			case 4u:
				defaultInterpolatedStringHandler2.AppendFormatted(status);
				defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(-1523710805));
				TacLog.Write(defaultInterpolatedStringHandler2.ToStringAndClear());
				num = 1322639376;
				continue;
			case 2u:
				break;
			case 1u:
				defaultInterpolatedStringHandler2.AppendFormatted(t.Name);
				defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(-301234743));
				num = 1986003925;
				continue;
			case 0u:
				defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(64, 2);
				num = ((int)num2 * -1230944623) ^ 0x63E6AB40;
				continue;
			case 8u:
				goto IL_00e5;
			case 3u:
				return;
			default:
			{
				bool lockTaken = false;
				try
				{
					Monitor.Enter(gate, ref lockTaken);
					while (true)
					{
						int num3 = 1362982430;
						while (true)
						{
							switch ((num2 = (uint)(num3 ^ 0x2CCEA45A)) % 24)
							{
							case 23u:
								TacLog.Write(_003CModule_003E.smethod_2<string>(-1735176183) + t.Name + _003CModule_003E.smethod_6<string>(-412557084) + differs);
								num3 = 374799426;
								continue;
							case 22u:
								defaultInterpolatedStringHandler.AppendFormatted(t.Different);
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1821142383));
								num3 = 1982129091;
								continue;
							case 21u:
								t.PlayDifferent++;
								num3 = ((int)num2 * -1201413061) ^ -1762248705;
								continue;
							case 19u:
							{
								int num9;
								if (same)
								{
									num3 = 374799426;
									num9 = 374799426;
								}
								else
								{
									num3 = 1336983127;
									num9 = 1336983127;
								}
								continue;
							}
							case 18u:
								t.ManagedTicks += managedTicks;
								num3 = (int)(num2 * 94704641) ^ -1518814282;
								continue;
							case 17u:
								defaultInterpolatedStringHandler.AppendFormatted((double)t.ManagedTicks * num4 / (double)t.Compared, _003CModule_003E.smethod_5<string>(307467733));
								num3 = 167392530;
								continue;
							case 16u:
							{
								int num10;
								if (t.Compared >= t.NextReport)
								{
									num3 = 609530215;
									num10 = 609530215;
								}
								else
								{
									num3 = 295865996;
									num10 = 295865996;
								}
								continue;
							}
							case 15u:
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(662441736));
								num3 = 1761836684;
								continue;
							case 13u:
								t.NextReport *= 10L;
								num3 = 36631359;
								continue;
							case 12u:
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(366359533));
								num3 = 441544418;
								continue;
							case 10u:
							{
								int num7;
								int num8;
								if (++t.Different > 5L)
								{
									num7 = 885420156;
									num8 = 885420156;
								}
								else
								{
									num7 = 1016000499;
									num8 = 1016000499;
								}
								num3 = num7 ^ (int)(num2 * 1972488827);
								continue;
							}
							case 9u:
								defaultInterpolatedStringHandler.AppendFormatted(t.Compared);
								num3 = ((int)num2 * -1688013588) ^ 0x35F70E79;
								continue;
							case 8u:
								TacLog.Write(defaultInterpolatedStringHandler.ToStringAndClear());
								num3 = (int)(num2 * 1272709760) ^ -540449687;
								continue;
							case 7u:
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-1848386694));
								num3 = 1188682784;
								continue;
							case 6u:
								t.NativeTicks += nativeTicks;
								num3 = ((int)num2 * -1368463352) ^ 0x66E1FF29;
								continue;
							case 5u:
								num4 = 1000.0 / (double)Stopwatch.Frequency;
								defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(67, 5);
								num3 = ((int)num2 * -1631331063) ^ 0x611F51E0;
								continue;
							case 4u:
								t.Compared++;
								t.PlayCompared++;
								num3 = ((int)num2 * -343521530) ^ 0x263716D8;
								continue;
							case 3u:
							{
								int num5;
								int num6;
								if (t != Positions)
								{
									num5 = -2107352809;
									num6 = -2107352809;
								}
								else
								{
									num5 = -2033133659;
									num6 = -2033133659;
								}
								num3 = num5 ^ ((int)num2 * -472609636);
								continue;
							}
							case 2u:
								defaultInterpolatedStringHandler.AppendFormatted(t.Name);
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-298215323));
								num3 = 1298451995;
								continue;
							case 1u:
								_playHasChecks = true;
								num3 = (int)((num2 * 1976766433) ^ 0x77348908);
								continue;
							case 0u:
								defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(806769920));
								defaultInterpolatedStringHandler.AppendFormatted((double)t.NativeTicks * num4 / (double)t.Compared, _003CModule_003E.smethod_3<string>(1361447372));
								num3 = 1994823958;
								continue;
							default:
								return;
							case 20u:
								break;
							case 11u:
								return;
							case 14u:
								return;
							}
							break;
						}
					}
				}
				finally
				{
					if (lockTaken)
					{
						while (true)
						{
							IL_04f8:
							int num11 = 528172980;
							while (true)
							{
								switch ((num2 = (uint)(num11 ^ 0x2CCEA45A)) % 3)
								{
								case 1u:
									goto IL_04c6;
								default:
									goto end_IL_04da;
								case 0u:
									break;
								case 2u:
									goto end_IL_04da;
								}
								goto IL_04f8;
								IL_04c6:
								Monitor.Exit(gate);
								num11 = ((int)num2 * -1230432932) ^ 0x1D2D2D9;
								continue;
								end_IL_04da:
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
		goto IL_006a;
		IL_00e5:
		gate = Gate;
		num = 1057534105;
		goto IL_00ae;
	}

	internal static string TakePlaySummary()
	{
		object gate = Gate;
		bool lockTaken = false;
		string result = default;
		try
		{
			Monitor.Enter(gate, ref lockTaken);
			int num3 = default;
			Tally[] array = default;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
			string text = default;
			while (true)
			{
				IL_025a:
				int num = 254767110;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x6EE77C0)) % 16)
					{
					case 15u:
					{
						int num4;
						if (num3 >= array.Length)
						{
							num = 1828102042;
							num4 = 1828102042;
						}
						else
						{
							num = 1102095767;
							num4 = 1102095767;
						}
						continue;
					}
					case 14u:
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-977918243));
						defaultInterpolatedStringHandler.AppendFormatted(Counted(Positions));
						text = defaultInterpolatedStringHandler.ToStringAndClear();
						array = new Tally[5] { Knock, Horse, Wings, Lobby, Positions };
						num = 899831764;
						continue;
					case 12u:
						defaultInterpolatedStringHandler.AppendFormatted(Counted(Lobby));
						num = ((int)num2 * -1288507192) ^ 0x1B4AEC0E;
						continue;
					case 10u:
						_playHasChecks = false;
						num = (int)((num2 * 1972110714) ^ 0x5F864694);
						continue;
					case 9u:
						defaultInterpolatedStringHandler.AppendFormatted(Counted(Wings));
						num = (int)((num2 * 568223299) ^ 0x2ADFAC3A);
						continue;
					case 8u:
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-568790473));
						num = 1875453721;
						continue;
					case 7u:
					{
						Tally obj = array[num3];
						obj.PlayDifferent = 0L;
						obj.PlayCompared = 0L;
						num = 169834594;
						continue;
					}
					case 6u:
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 5);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-255472160));
						defaultInterpolatedStringHandler.AppendFormatted(Counted(Knock));
						num = 1929321955;
						continue;
					case 5u:
						defaultInterpolatedStringHandler.AppendFormatted(Counted(Horse));
						num = (int)((num2 * 624266584) ^ 0x1A487860);
						continue;
					case 4u:
						num3 = 0;
						num = (int)((num2 * 377742158) ^ 0x78079287);
						continue;
					case 3u:
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-568790473));
						num = 1108032069;
						continue;
					case 2u:
						num3++;
						num = (int)(num2 * 1596999855) ^ -1973997791;
						continue;
					case 1u:
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-25440398));
						num = 1201074684;
						continue;
					case 0u:
						result = text;
						num = ((int)num2 * -1410115216) ^ -1961341187;
						continue;
					default:
						goto end_IL_0207;
					case 11u:
						break;
					case 13u:
						goto end_IL_0207;
					}
					goto IL_025a;
					continue;
					end_IL_0207:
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
					IL_029a:
					int num5 = 1967874523;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num5 ^ 0x6EE77C0)) % 3)
						{
						case 2u:
							goto IL_0268;
						default:
							goto end_IL_027c;
						case 0u:
							break;
						case 1u:
							goto end_IL_027c;
						}
						goto IL_029a;
						IL_0268:
						Monitor.Exit(gate);
						num5 = ((int)num2 * -1079457233) ^ 0x6BE2CA13;
						continue;
						end_IL_027c:
						break;
					}
					break;
				}
			}
		}
		return result;
	}

	private static string Counted(Tally t)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(22, 3);
		defaultInterpolatedStringHandler.AppendFormatted(t.Name);
		while (true)
		{
			int num = 1772984836;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x5A070239)) % 6)
				{
				case 5u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(1312633739));
					num = 360139655;
					continue;
				case 4u:
					defaultInterpolatedStringHandler.AppendFormatted(t.PlayCompared);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-499444991));
					num = 329369755;
					continue;
				case 3u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-918691308));
					num = 1563498228;
					continue;
				case 0u:
					defaultInterpolatedStringHandler.AppendFormatted(t.PlayDifferent);
					num = ((int)num2 * -279611002) ^ -141067488;
					continue;
				case 2u:
					break;
				default:
					return defaultInterpolatedStringHandler.ToStringAndClear();
				}
				break;
			}
		}
	}

	static PlNative()
	{
		while (true)
		{
			int num = 231996955;
			while (true)
			{
				switch ((uint)(num ^ 0x48DFC9E) % 4u)
				{
				case 1u:
					Wings = new Tally(_003CModule_003E.smethod_6<string>(-1467443968));
					num = 458968350;
					continue;
				case 0u:
					Lobby = new Tally(_003CModule_003E.smethod_5<string>(2118721888));
					num = 1525770497;
					continue;
				default:
					return;
				case 2u:
					break;
				case 3u:
					return;
				}
				break;
			}
		}
	}
}
