using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace PanelLoop.Core.Tac;

public static class TacVmSize
{
	private sealed record Saved(string Name, bool Existed, string? Kind, string? Value)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			while (true)
			{
				int num = -1068157788;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1859199210)) % 6)
					{
					case 5u:
						stringBuilder.Append('}');
						num = -1250173462;
						continue;
					case 4u:
						stringBuilder.Append(' ');
						num = (int)((num2 * 775644550) ^ 0xFFDB50B);
						continue;
					case 2u:
						stringBuilder.Append(_003CModule_003E.smethod_5<string>(-1727054226));
						stringBuilder.Append(_003CModule_003E.smethod_2<string>(1779300031));
						num = -730783205;
						continue;
					case 1u:
					{
						int num3;
						int num4;
						if (PrintMembers(stringBuilder))
						{
							num3 = -555844058;
							num4 = -555844058;
						}
						else
						{
							num3 = -1556722591;
							num4 = -1556722591;
						}
						num = num3 ^ ((int)num2 * -1482296394);
						continue;
					}
					case 3u:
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
			while (true)
			{
				int num = 389068534;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x1783EEB0)) % 8)
					{
					case 7u:
						builder.Append((object?)Name);
						num = (int)((num2 * 33066105) ^ 0x1CA8B826);
						continue;
					case 6u:
						builder.Append(_003CModule_003E.smethod_5<string>(397547523));
						num = 1314322271;
						continue;
					case 5u:
						builder.Append(_003CModule_003E.smethod_6<string>(1358609683));
						builder.Append((object?)Kind);
						num = 1244271138;
						continue;
					case 4u:
						builder.Append((object?)Value);
						num = (int)((num2 * 943653318) ^ 0x7ACDAA83);
						continue;
					case 2u:
						builder.Append(_003CModule_003E.smethod_5<string>(-2064309564));
						num = 929454812;
						continue;
					case 1u:
						builder.Append(_003CModule_003E.smethod_6<string>(-1231128720));
						builder.Append(Existed.ToString());
						num = 1231435221;
						continue;
					case 0u:
						break;
					default:
						return true;
					}
					break;
				}
			}
		}

		[CompilerGenerated]
		public bool Equals(Saved? other)
		{
			if ((object)this != other)
			{
				while (true)
				{
					int num = 1128964295;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x593B76E8)) % 9)
						{
						case 8u:
						{
							int num5;
							int num6;
							if (!(EqualityContract == other.EqualityContract))
							{
								num5 = 426319398;
								num6 = 426319398;
							}
							else
							{
								num5 = 804665139;
								num6 = 804665139;
							}
							num = num5 ^ (int)(num2 * 2080170219);
							continue;
						}
						case 7u:
						{
							int num9;
							int num10;
							if (!EqualityComparer<bool>.Default.Equals(Existed__BackingField, other.Existed__BackingField))
							{
								num9 = -1176884541;
								num10 = -1176884541;
							}
							else
							{
								num9 = -1936567409;
								num10 = -1936567409;
							}
							num = num9 ^ (int)(num2 * 1117763585);
							continue;
						}
						case 2u:
						{
							int num7;
							int num8;
							if (!EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField))
							{
								num7 = -2125604929;
								num8 = -2125604929;
							}
							else
							{
								num7 = -1959318636;
								num8 = -1959318636;
							}
							num = num7 ^ (int)(num2 * 527752744);
							continue;
						}
						case 1u:
						{
							int num11;
							int num12;
							if ((object)other != null)
							{
								num11 = 845114291;
								num12 = 845114291;
							}
							else
							{
								num11 = 1524916143;
								num12 = 1524916143;
							}
							num = num11 ^ (int)(num2 * 622129472);
							continue;
						}
						case 0u:
						{
							int num3;
							int num4;
							if (EqualityComparer<string>.Default.Equals(Kind__BackingField, other.Kind__BackingField))
							{
								num3 = -344060989;
								num4 = -344060989;
							}
							else
							{
								num3 = -515421809;
								num4 = -515421809;
							}
							num = num3 ^ (int)(num2 * 2129042080);
							continue;
						}
						case 6u:
							break;
						case 3u:
							return false;
						case 4u:
							return EqualityComparer<string>.Default.Equals(Value__BackingField, other.Value__BackingField);
						default:
							goto end_IL_0149;
						}
						break;
					}
					continue;
					end_IL_0149:
					break;
				}
			}
			return true;
		}

		[CompilerGenerated]
		public void Deconstruct(out string Name, out bool Existed, out string? Kind, out string? Value)
		{
			Name = this.Name;
			while (true)
			{
				int num = -695216076;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1761460907)) % 3)
					{
					case 1u:
						goto IL_000a;
					default:
						return;
					case 0u:
						break;
					case 2u:
						return;
					}
					break;
					IL_000a:
					Existed = this.Existed;
					Kind = this.Kind;
					Value = this.Value;
					num = ((int)num2 * -89334655) ^ 0x40A1CA69;
				}
			}
		}
	}

	private readonly record struct Core(byte Efficiency, int Threads, ulong Mask)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			while (true)
			{
				int num = 1711505976;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x15732D21)) % 6)
					{
					case 5u:
					{
						stringBuilder.Append(_003CModule_003E.smethod_6<string>(2131187146));
						int num3;
						if (!PrintMembers(stringBuilder))
						{
							num = 101858805;
							num3 = 101858805;
						}
						else
						{
							num = 602256321;
							num3 = 602256321;
						}
						continue;
					}
					case 4u:
						stringBuilder.Append(' ');
						num = (int)(num2 * 239549099) ^ -525802923;
						continue;
					case 2u:
						stringBuilder.Append('}');
						num = 971664451;
						continue;
					case 1u:
						stringBuilder.Append(_003CModule_003E.smethod_6<string>(-161157884));
						num = 586864592;
						continue;
					case 3u:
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
			builder.Append(_003CModule_003E.smethod_3<string>(327285776));
			builder.Append(Efficiency.ToString());
			builder.Append(_003CModule_003E.smethod_2<string>(2079200740));
			while (true)
			{
				int num = 2075615037;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x80AC52B)) % 4)
					{
					case 2u:
						builder.Append(Threads.ToString());
						num = (int)((num2 * 541511694) ^ 0x1911E22A);
						continue;
					case 1u:
						builder.Append(_003CModule_003E.smethod_2<string>(-334992326));
						builder.Append(Mask.ToString());
						num = 1965393616;
						continue;
					case 0u:
						break;
					default:
						return true;
					}
					break;
				}
			}
		}

		[CompilerGenerated]
		public bool Equals(Core other)
		{
			if (EqualityComparer<byte>.Default.Equals(Efficiency__BackingField, other.Efficiency__BackingField))
			{
				while (true)
				{
					int num = 1166086174;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x324C75F8)) % 4)
						{
						case 2u:
						{
							int num3;
							int num4;
							if (EqualityComparer<int>.Default.Equals(Threads__BackingField, other.Threads__BackingField))
							{
								num3 = -1301671883;
								num4 = -1301671883;
							}
							else
							{
								num3 = -1725492504;
								num4 = -1725492504;
							}
							num = num3 ^ (int)(num2 * 1080668938);
							continue;
						}
						case 3u:
							break;
						case 1u:
							return EqualityComparer<ulong>.Default.Equals(Mask__BackingField, other.Mask__BackingField);
						default:
							goto end_IL_0072;
						}
						break;
					}
					continue;
					end_IL_0072:
					break;
				}
			}
			return false;
		}

		[CompilerGenerated]
		public void Deconstruct(out byte Efficiency, out int Threads, out ulong Mask)
		{
			Efficiency = this.Efficiency;
			Threads = this.Threads;
			while (true)
			{
				int num = -1175339644;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -2051699298)) % 3)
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
					Mask = this.Mask;
					num = (int)(num2 * 29439031) ^ -443003887;
				}
			}
		}
	}

	private struct MemoryStatus
	{
		public uint Length;

		public uint MemoryLoad;

		public ulong TotalPhys;

		public ulong AvailPhys;

		public ulong TotalPageFile;

		public ulong AvailPageFile;

		public ulong TotalVirtual;

		public ulong AvailVirtual;

		public ulong AvailExtendedVirtual;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public string name;

		internal bool _003CLetTacDecide_003Eb__0(Saved x)
		{
			return x.Name == name;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public byte top;

		internal bool _003CDetect_003Eb__2(Core c)
		{
			return c.Efficiency != top;
		}

		internal bool _003CDetect_003Eb__3(Core c)
		{
			return c.Efficiency == top;
		}
	}

	public const long CustomMode = 3L;

	private const string SettingsKey = "Software\\Tencent\\GameLoop\\Settings\\Common";

	private const string TacKey = "Software\\Tencent\\GameLoop\\GameLoop";

	private static readonly string[] Names = new string[3]
	{
		_003CModule_003E.smethod_4<string>(-1904931106),
		_003CModule_003E.smethod_4<string>(-2133471783),
		_003CModule_003E.smethod_5<string>(1504344418)
	};

	private static PcSpec? _pc;

	private static string BackupFile => Path.Combine(TacEnvironment.BackupRoot, _003CModule_003E.smethod_6<string>(1450845468));

	public static PcSpec Pc => _pc ?? (_pc = Detect());

	private static PcSpec Detect()
	{
		int num = Environment.ProcessorCount;
		int physicalCores = num;
		int performanceThreads = num;
		bool hybrid = false;
		try
		{
			List<Core> list = Cores();
			_003C_003Ec__DisplayClass9_0 obj = default;
			while (true)
			{
				IL_013e:
				int num2 = 2060746657;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num2 ^ 0x77105DCE)) % 6)
					{
					case 5u:
						physicalCores = list.Count;
						num = list.Sum((Core c) => c.Threads);
						obj.top = list.Max((Core c) => c.Efficiency);
						hybrid = list.Any(obj._003CDetect_003Eb__2);
						num2 = 931023870;
						continue;
					case 4u:
						performanceThreads = list.Where(obj._003CDetect_003Eb__3).Sum((Core c) => c.Threads);
						num2 = 620540803;
						continue;
					case 3u:
					{
						int num4;
						int num5;
						if (list.Count <= 0)
						{
							num4 = 55411298;
							num5 = 55411298;
						}
						else
						{
							num4 = 1620798589;
							num5 = 1620798589;
						}
						num2 = num4 ^ (int)(num3 * 1601231023);
						continue;
					}
					case 2u:
						obj = new _003C_003Ec__DisplayClass9_0();
						num2 = (int)((num3 * 649287042) ^ 0x7AE5A9FB);
						continue;
					default:
						goto end_IL_0114;
					case 0u:
						break;
					case 1u:
						goto end_IL_0114;
					}
					goto IL_013e;
					continue;
					end_IL_0114:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		int val = 8;
		try
		{
			if (GetPhysicallyInstalledSystemMemory(out var kilobytes))
			{
				goto IL_0159;
			}
			goto IL_0297;
			IL_0159:
			int num6 = 1657945252;
			goto IL_0260;
			IL_0260:
			MemoryStatus status = default;
			MemoryStatus memoryStatus = default;
			while (true)
			{
				uint num3;
				switch ((num3 = (uint)(num6 ^ 0x77105DCE)) % 9)
				{
				case 8u:
					break;
				case 7u:
				{
					int num9;
					int num10;
					if (!GlobalMemoryStatusEx(ref status))
					{
						num9 = 33521778;
						num10 = 33521778;
					}
					else
					{
						num9 = 1373815279;
						num10 = 1373815279;
					}
					num6 = num9 ^ (int)(num3 * 1339983573);
					continue;
				}
				case 5u:
					memoryStatus.Length = (uint)Marshal.SizeOf<MemoryStatus>();
					status = memoryStatus;
					num6 = ((int)num3 * -308945214) ^ 0xFBBBFF6;
					continue;
				case 4u:
					val = (int)Math.Round((double)status.TotalPhys / 1024.0 / 1024.0 / 1024.0);
					num6 = (int)(num3 * 324876745) ^ -1693464693;
					continue;
				case 3u:
					val = (int)Math.Round((double)kilobytes / 1024.0 / 1024.0);
					num6 = ((int)num3 * -1985179178) ^ 0x269F4FCC;
					continue;
				case 1u:
				{
					int num7;
					int num8;
					if (kilobytes <= 0L)
					{
						num7 = 1367402784;
						num8 = 1367402784;
					}
					else
					{
						num7 = 407998552;
						num8 = 407998552;
					}
					num6 = num7 ^ ((int)num3 * -2115227981);
					continue;
				}
				case 0u:
					num6 = ((int)num3 * -1165988476) ^ -623565434;
					continue;
				default:
					goto end_IL_014d;
				case 2u:
					goto IL_0297;
				case 6u:
					goto end_IL_014d;
				}
				break;
			}
			goto IL_0159;
			IL_0297:
			memoryStatus = default;
			num6 = 1637016628;
			goto IL_0260;
			end_IL_014d:;
		}
		catch
		{
		}
		string cpuName = "";
		try
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(_003CModule_003E.smethod_4<string>(-331561847));
			try
			{
				object? obj4;
				if (registryKey != null)
				{
					obj4 = registryKey.GetValue(_003CModule_003E.smethod_3<string>(529180661));
					goto IL_02e0;
				}
				goto IL_0331;
				IL_0313:
				uint num3;
				int num11;
				switch ((num3 = (uint)(num11 ^ 0x77105DCE)) % 3)
				{
				case 1u:
					break;
				default:
					goto end_IL_02c8;
				case 2u:
					goto IL_0331;
				case 0u:
					goto end_IL_02c8;
				}
				obj4 = null;
				goto IL_02e0;
				IL_02e0:
				cpuName = Regex.Replace((obj4 as string) ?? "", _003CModule_003E.smethod_3<string>(-828694527), _003CModule_003E.smethod_4<string>(1155800817)).Trim();
				num11 = 1783805153;
				goto IL_0313;
				IL_0331:
				num11 = 2082636486;
				goto IL_0313;
				end_IL_02c8:;
			}
			finally
			{
				if (registryKey != null)
				{
					while (true)
					{
						IL_0373:
						int num12 = 1920752498;
						while (true)
						{
							uint num3;
							switch ((num3 = (uint)(num12 ^ 0x77105DCE)) % 3)
							{
							case 1u:
								goto IL_0340;
							default:
								goto end_IL_0355;
							case 0u:
								break;
							case 2u:
								goto end_IL_0355;
							}
							goto IL_0373;
							IL_0340:
							((IDisposable)registryKey).Dispose();
							num12 = (int)(num3 * 905595719) ^ -199229689;
							continue;
							end_IL_0355:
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
		return new PcSpec(cpuName, physicalCores, num, performanceThreads, hybrid, Math.Max(1, val));
	}

	public static VmSize Recommend(PcSpec pc, VmSize max)
	{
		int threads = pc.Threads;
		int num;
		if (threads >= 16)
		{
			num = 8;
			goto IL_009a;
		}
		goto IL_01f1;
		IL_01f1:
		int num2 = 1928869735;
		goto IL_019e;
		IL_009a:
		int num3 = num;
		num2 = 340988616;
		goto IL_019e;
		IL_019e:
		int ramGb = default;
		int memoryGb = default;
		while (true)
		{
			uint num4;
			int num7;
			switch ((num4 = (uint)(num2 ^ 0x6E2A817E)) % 16)
			{
			case 14u:
				if (ramGb < 15)
				{
					num2 = ((int)num4 * -1067196978) ^ 0x57112758;
					continue;
				}
				num7 = 8;
				goto IL_002e;
			case 13u:
				if (ramGb < 30)
				{
					num2 = ((int)num4 * -98068217) ^ -1062095634;
					continue;
				}
				num7 = 12;
				goto IL_002e;
			case 12u:
				ramGb = pc.RamGb;
				num2 = 1342428147;
				continue;
			case 11u:
				if (ramGb < 22)
				{
					num2 = ((int)num4 * -251430160) ^ 0x7E33D970;
					continue;
				}
				num7 = 10;
				goto IL_002e;
			case 10u:
				break;
			case 9u:
				goto IL_00a5;
			case 8u:
				if (ramGb < 7)
				{
					num2 = (int)(num4 * 1151252886) ^ -2138683829;
					continue;
				}
				num7 = 4;
				goto IL_002e;
			case 6u:
			{
				int num8;
				int num9;
				if (pc.Hybrid)
				{
					num8 = -1768880041;
					num9 = -1768880041;
				}
				else
				{
					num8 = -1828563878;
					num9 = -1828563878;
				}
				num2 = num8 ^ (int)(num4 * 2016357644);
				continue;
			}
			case 5u:
				num7 = 3;
				goto IL_002e;
			case 4u:
				num3 = Math.Min(num3, Math.Max(4, pc.PerformanceThreads));
				num2 = ((int)num4 * -282501675) ^ 0x75106676;
				continue;
			case 3u:
				goto IL_0133;
			case 2u:
				if (ramGb < 11)
				{
					num2 = ((int)num4 * -1991106431) ^ -257025900;
					continue;
				}
				num7 = 6;
				goto IL_002e;
			case 1u:
			{
				int num5;
				int num6;
				if (pc.PerformanceThreads < 4)
				{
					num5 = -521036271;
					num6 = -521036271;
				}
				else
				{
					num5 = -537864791;
					num6 = -537864791;
				}
				num2 = num5 ^ (int)(num4 * 750463459);
				continue;
			}
			case 0u:
				goto end_IL_019e;
			case 7u:
				goto IL_01f1;
			default:
				{
					return Clamp(new VmSize(num3, memoryGb), max);
				}
				IL_002e:
				memoryGb = num7;
				num2 = 557191777;
				continue;
			}
			if (threads < 6)
			{
				num2 = (int)((num4 * 2097300309) ^ 0x5EE466BF);
				continue;
			}
			goto IL_0099;
			IL_0133:
			if (pc.PhysicalCores < 4)
			{
				num2 = ((int)num4 * -381587529) ^ -455895525;
				continue;
			}
			goto IL_014c;
			IL_00a5:
			if (threads < 12)
			{
				num2 = ((int)num4 * -584684549) ^ -1877144265;
				continue;
			}
			goto IL_00bd;
			continue;
			end_IL_019e:
			break;
		}
		num = 2;
		goto IL_009a;
		IL_0099:
		num = 4;
		goto IL_009a;
		IL_00bd:
		num = 6;
		goto IL_009a;
		IL_014c:
		num = 3;
		goto IL_009a;
	}

	public static VmSize Clamp(VmSize size, VmSize max)
	{
		return new VmSize(Math.Clamp(size.Cores, 1, Math.Max(1, max.Cores)), Math.Clamp(size.MemoryGb, 2, Math.Max(2, max.MemoryGb)));
	}

	public static List<string> Warnings(VmSize size, PcSpec pc)
	{
		List<string> list = new List<string>();
		while (true)
		{
			int num = 1588473704;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x5F1FBB94)) % 14)
				{
				case 13u:
				{
					int num9;
					int num10;
					if (size.Cores > pc.PerformanceThreads)
					{
						num9 = -916861669;
						num10 = -916861669;
					}
					else
					{
						num9 = -190738636;
						num10 = -190738636;
					}
					num = num9 ^ (int)(num2 * 1292063025);
					continue;
				}
				case 12u:
					list.Add(_003CModule_003E.smethod_6<string>(1104656889));
					num = 1231227059;
					continue;
				case 11u:
					list.Add(_003CModule_003E.smethod_5<string>(637840309));
					num = 1125126140;
					continue;
				case 10u:
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(79, 1);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-1924007633));
					defaultInterpolatedStringHandler.AppendFormatted(Math.Max(0, pc.RamGb - size.MemoryGb));
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1839264422));
					list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
					num = 1113471204;
					continue;
				}
				case 9u:
					list.Add(_003CModule_003E.smethod_6<string>(-1070480671));
					num = 1218952279;
					continue;
				case 8u:
				{
					int num7;
					if (size.Cores <= Math.Max(2, pc.Threads - 2))
					{
						num = 1148859395;
						num7 = 1148859395;
					}
					else
					{
						num = 158237091;
						num7 = 158237091;
					}
					continue;
				}
				case 7u:
				{
					int num5;
					if (!pc.Hybrid)
					{
						num = 1231227059;
						num5 = 1231227059;
					}
					else
					{
						num = 665341347;
						num5 = 665341347;
					}
					continue;
				}
				case 5u:
				{
					int num8;
					if (pc.RamGb - size.MemoryGb >= 4)
					{
						num = 1113471204;
						num8 = 1113471204;
					}
					else
					{
						num = 1623084132;
						num8 = 1623084132;
					}
					continue;
				}
				case 3u:
				{
					int num6;
					if (size.MemoryGb < 4)
					{
						num = 1349897359;
						num6 = 1349897359;
					}
					else
					{
						num = 1218952279;
						num6 = 1218952279;
					}
					continue;
				}
				case 2u:
				{
					int num3;
					int num4;
					if (size.Cores >= 4)
					{
						num3 = -993517842;
						num4 = -993517842;
					}
					else
					{
						num3 = -1200391149;
						num4 = -1200391149;
					}
					num = num3 ^ ((int)num2 * -1357360413);
					continue;
				}
				case 1u:
					list.Add(_003CModule_003E.smethod_3<string>(463442459));
					num = 1493683610;
					continue;
				case 0u:
					num = ((int)num2 * -331638754) ^ 0x598FEC83;
					continue;
				case 6u:
					break;
				default:
					return list;
				}
				break;
			}
		}
	}

	public static VmSizeState Read(TacEnvironment env)
	{
		PcSpec pc = Pc;
		VmSize vmSize3 = default;
		VmSize vmSize4 = default;
		string text = default;
		JsonObject cfg = default;
		JsonNode jsonNode = default;
		while (true)
		{
			int num = 1382655356;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x3FBD79AE)) % 4)
				{
				case 2u:
					vmSize3 = new VmSize(8, 12);
					num = (int)((num2 * 633483680) ^ 0x478F161B);
					continue;
				case 1u:
					vmSize4 = new VmSize(4, 6);
					num = ((int)num2 * -1819988078) ^ 0x279CF38F;
					continue;
				case 0u:
					break;
				default:
				{
					VmSize vmSize = new VmSize(2, 3);
					VmSize vmSize2 = new VmSize(Math.Max(2, pc.Threads - 2), Math.Max(3, (int)((double)pc.RamGb * 0.75)));
					try
					{
						RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(_003CModule_003E.smethod_6<string>(1084544953));
						try
						{
							object? obj;
							if (registryKey != null)
							{
								obj = registryKey.GetValue(_003CModule_003E.smethod_3<string>(-710484619));
								goto IL_01b0;
							}
							goto IL_0211;
							IL_0211:
							int num3 = 916926079;
							goto IL_01da;
							IL_01b0:
							text = obj as string;
							num3 = 565229516;
							goto IL_01da;
							IL_01da:
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ 0x3FBD79AE)) % 9)
								{
								case 8u:
								{
									int num6;
									int num7;
									if (text == null)
									{
										num6 = 773011543;
										num7 = 773011543;
									}
									else
									{
										num6 = 2140932637;
										num7 = 2140932637;
									}
									num3 = num6 ^ (int)(num2 * 1340673763);
									continue;
								}
								case 7u:
								{
									cfg = jsonNode as JsonObject;
									int num4;
									int num5;
									if (cfg == null)
									{
										num4 = -179840932;
										num5 = -179840932;
									}
									else
									{
										num4 = -1614521602;
										num5 = -1614521602;
									}
									num3 = num4 ^ (int)(num2 * 1757297811);
									continue;
								}
								case 5u:
									vmSize3 = smethod_0(_003CModule_003E.smethod_5<string>(472050137)) ?? vmSize3;
									vmSize4 = smethod_0(_003CModule_003E.smethod_5<string>(285611679)) ?? vmSize4;
									num3 = 638708939;
									continue;
								case 4u:
									vmSize2 = smethod_0(_003CModule_003E.smethod_3<string>(1338391726)) ?? vmSize2;
									num3 = 1386898609;
									continue;
								case 2u:
									jsonNode = JsonNode.Parse(text);
									num3 = (int)(num2 * 594456956) ^ -1036887043;
									continue;
								case 1u:
									break;
								case 0u:
									vmSize = smethod_0(_003CModule_003E.smethod_6<string>(245613942)) ?? vmSize;
									num3 = 1027148960;
									continue;
								default:
									goto end_IL_00ab;
								case 6u:
									goto IL_0211;
								case 3u:
									goto end_IL_00ab;
								}
								break;
							}
							obj = null;
							goto IL_01b0;
							end_IL_00ab:;
						}
						finally
						{
							if (registryKey != null)
							{
								while (true)
								{
									IL_0253:
									int num8 = 1756635165;
									while (true)
									{
										switch ((num2 = (uint)(num8 ^ 0x3FBD79AE)) % 3)
										{
										case 1u:
											goto IL_0220;
										default:
											goto end_IL_0235;
										case 0u:
											break;
										case 2u:
											goto end_IL_0235;
										}
										goto IL_0253;
										IL_0220:
										((IDisposable)registryKey).Dispose();
										num8 = (int)((num2 * 1131065720) ^ 0x27235FCD);
										continue;
										end_IL_0235:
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
					long? mode = null;
					long? num9 = null;
					long? num10 = null;
					try
					{
						RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey(_003CModule_003E.smethod_2<string>(-1860354504));
						try
						{
							mode = AsQword(registryKey2, _003CModule_003E.smethod_5<string>(1131467502));
							while (true)
							{
								IL_02d9:
								int num11 = 588324160;
								while (true)
								{
									switch ((num2 = (uint)(num11 ^ 0x3FBD79AE)) % 3)
									{
									case 1u:
										goto IL_02a3;
									case 0u:
										break;
									default:
										num10 = AsQword(registryKey2, _003CModule_003E.smethod_2<string>(1612534448));
										goto end_IL_02bb;
									}
									goto IL_02d9;
									IL_02a3:
									num9 = AsQword(registryKey2, _003CModule_003E.smethod_3<string>(-1494662764));
									num11 = 1525411586;
									continue;
									end_IL_02bb:
									break;
								}
								break;
							}
						}
						finally
						{
							if (registryKey2 != null)
							{
								while (true)
								{
									IL_032e:
									int num12 = 1336189019;
									while (true)
									{
										switch ((num2 = (uint)(num12 ^ 0x3FBD79AE)) % 3)
										{
										case 2u:
											goto IL_02fb;
										default:
											goto end_IL_0310;
										case 0u:
											break;
										case 1u:
											goto end_IL_0310;
										}
										goto IL_032e;
										IL_02fb:
										((IDisposable)registryKey2).Dispose();
										num12 = (int)((num2 * 1488871485) ^ 0x3CC1C56A);
										continue;
										end_IL_0310:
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
					return new VmSizeState
					{
						Mode = mode,
						Custom = ((!num9.HasValue || num9.GetValueOrDefault() <= 0L || !num10.HasValue || num10.GetValueOrDefault() <= 0L) ? null : new VmSize((int)num9.Value, (int)num10.Value)),
						InUse = InUse(env),
						High = vmSize3,
						Mid = vmSize4,
						Low = vmSize,
						Max = vmSize2,
						ChangedByPanelLoop = File.Exists(BackupFile)
					};
				}
				}
				break;
			}
		}
	}

	private static long? AsQword(RegistryKey? key, string name)
	{
		if (key != null)
		{
			goto IL_0006;
		}
		goto IL_0094;
		IL_0006:
		int num = 1424798036;
		goto IL_006b;
		IL_006b:
		long? result = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x240DC319)) % 6)
			{
			case 5u:
				break;
			case 4u:
			{
				int num5;
				int num6;
				if (key.GetValueKind(name) != RegistryValueKind.QWord)
				{
					num5 = 397082076;
					num6 = 397082076;
				}
				else
				{
					num5 = 1670709455;
					num6 = 1670709455;
				}
				num = num5 ^ (int)(num2 * 1070179089);
				continue;
			}
			case 3u:
			{
				int num3;
				int num4;
				if (key.GetValueNames().Contains(name))
				{
					num3 = -2014316613;
					num4 = -2014316613;
				}
				else
				{
					num3 = -604069922;
					num4 = -604069922;
				}
				num = num3 ^ ((int)num2 * -1529304476);
				continue;
			}
			case 1u:
				goto IL_0094;
			default:
				return Convert.ToInt64(key.GetValue(name));
			case 2u:
				return result;
			}
			break;
		}
		goto IL_0006;
		IL_0094:
		result = null;
		num = 1175843279;
		goto IL_006b;
	}

	public static VmSize? InUse(TacEnvironment env)
	{
		try
		{
			string input = File.ReadAllText(Path.Combine(env.Root, _003CModule_003E.smethod_5<string>(1856453029), _003CModule_003E.smethod_5<string>(-1405012218)));
			Match match = Regex.Match(input, _003CModule_003E.smethod_2<string>(333273038));
			Match match2 = Regex.Match(input, _003CModule_003E.smethod_2<string>(-1372408842));
			VmSize result = default;
			while (true)
			{
				IL_0115:
				int num = 1282790897;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x2EE2C5E)) % 6)
					{
					case 5u:
						result = new VmSize(int.Parse(match.Groups[1].Value), (int)Math.Round((double)int.Parse(match2.Groups[1].Value) / 1024.0));
						num = (int)(num2 * 262206144) ^ -519985590;
						continue;
					case 3u:
					{
						int num5;
						int num6;
						if (!match.Success)
						{
							num5 = -685970548;
							num6 = -685970548;
						}
						else
						{
							num5 = -1424763469;
							num6 = -1424763469;
						}
						num = num5 ^ (int)(num2 * 1436824427);
						continue;
					}
					case 2u:
					{
						int num3;
						int num4;
						if (!match2.Success)
						{
							num3 = 870004985;
							num4 = 870004985;
						}
						else
						{
							num3 = 1233291539;
							num4 = 1233291539;
						}
						num = num3 ^ (int)(num2 * 347429082);
						continue;
					}
					default:
						goto end_IL_00ec;
					case 4u:
						break;
					case 1u:
						goto end_IL_00ec;
					case 0u:
						return result;
					}
					goto IL_0115;
					continue;
					end_IL_00ec:
					break;
				}
				break;
			}
		}
		catch
		{
		}
		return null;
	}

	public static VmSize? Configured(VmSizeState s)
	{
		long? mode = s.Mode;
		VmSize vmSize = default;
		long valueOrDefault = default;
		VmSize result = default;
		VmSize custom = default;
		while (true)
		{
			int num = 84041064;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x5B8D03D2)) % 18)
				{
				case 17u:
					vmSize = s.High;
					num = 490733400;
					continue;
				case 16u:
				{
					long num5 = valueOrDefault;
					if ((ulong)num5 <= 2uL)
					{
						switch ((int)num5)
						{
						case 0:
							break;
						default:
							goto IL_004a;
						case 1:
							goto IL_0054;
						case 2:
							goto IL_0065;
						}
						goto case 17u;
					}
					goto case 13u;
				}
				case 13u:
					vmSize = null;
					num = 244638228;
					continue;
				case 0u:
					goto IL_0054;
				case 7u:
					goto IL_0065;
				case 14u:
					num = ((int)num2 * -250402253) ^ 0x15C0116A;
					continue;
				case 12u:
				{
					mode = s.Mode;
					int num8;
					if (!mode.HasValue)
					{
						num = 529834161;
						num8 = 529834161;
					}
					else
					{
						num = 1735073017;
						num8 = 1735073017;
					}
					continue;
				}
				case 11u:
					num = ((int)num2 * -2000363958) ^ -671134882;
					continue;
				case 10u:
				{
					int num6;
					int num7;
					if (mode == 3L)
					{
						num6 = 472508224;
						num7 = 472508224;
					}
					else
					{
						num6 = 363577354;
						num7 = 363577354;
					}
					num = num6 ^ ((int)num2 * -1069597889);
					continue;
				}
				case 9u:
					num = ((int)num2 * -89290424) ^ 0x7519C6A9;
					continue;
				case 8u:
					result = vmSize;
					num = 299304655;
					continue;
				case 6u:
					custom = s.Custom;
					num = ((int)num2 * -737028476) ^ 0x40C2FBD;
					continue;
				case 4u:
					num = ((int)num2 * -640695269) ^ -564527737;
					continue;
				case 3u:
				{
					int num3;
					int num4;
					if ((object)custom == null)
					{
						num3 = 1733506384;
						num4 = 1733506384;
					}
					else
					{
						num3 = 838996664;
						num4 = 838996664;
					}
					num = num3 ^ ((int)num2 * -865072028);
					continue;
				}
				case 2u:
					result = Clamp(custom, s.Max);
					num = ((int)num2 * -502822589) ^ -1998760728;
					continue;
				case 1u:
					valueOrDefault = mode.GetValueOrDefault();
					num = ((int)num2 * -1965938243) ^ -687520531;
					continue;
				case 5u:
					break;
				default:
					{
						return result;
					}
					IL_004a:
					num = 387027929;
					continue;
					IL_0065:
					vmSize = s.Low;
					num = 633640019;
					continue;
					IL_0054:
					vmSize = s.Mid;
					num = 244638228;
					continue;
				}
				break;
			}
		}
	}

	public static VmSize Apply(TacEnvironment env, VmSize size, Action<string> log)
	{
		RequireClosed(env);
		VmSizeState vmSizeState = Read(env);
		VmSize vmSize = Clamp(size, vmSizeState.Max);
		if (!File.Exists(BackupFile))
		{
			RegistryKey s = Registry.CurrentUser.OpenSubKey(_003CModule_003E.smethod_6<string>(-15593787));
			try
			{
				List<Saved> value = Names.Select((string n) =>
				{
					if (s != null)
					{
						while (true)
						{
							int num11 = 1850317084;
							while (true)
							{
								uint num12;
								switch ((num12 = (uint)(num11 ^ 0x5DEAA4AF)) % 4)
								{
								case 3u:
								{
									int num13;
									int num14;
									if (!s.GetValueNames().Contains(n))
									{
										num13 = 84994404;
										num14 = 84994404;
									}
									else
									{
										num13 = 1746987043;
										num14 = 1746987043;
									}
									num11 = num13 ^ (int)(num12 * 1935539819);
									continue;
								}
								case 0u:
									break;
								default:
									return new Saved(n, Existed: true, s.GetValueKind(n).ToString(), Convert.ToString(s.GetValue(n), CultureInfo.InvariantCulture));
								case 2u:
									goto end_IL_0065;
								}
								break;
							}
							continue;
							end_IL_0065:
							break;
						}
					}
					return new Saved(n, Existed: false, null, null);
				}).ToList();
				while (true)
				{
					IL_00bc:
					int num = -621966877;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -1502676655)) % 3)
						{
						case 2u:
							goto IL_0068;
						default:
							goto end_IL_009e;
						case 0u:
							break;
						case 1u:
							goto end_IL_009e;
						}
						goto IL_00bc;
						IL_0068:
						Directory.CreateDirectory(TacEnvironment.BackupRoot);
						File.WriteAllText(BackupFile, JsonSerializer.Serialize(value, new JsonSerializerOptions
						{
							WriteIndented = true
						}));
						num = ((int)num2 * -1304367609) ^ 0x1FED01E5;
						continue;
						end_IL_009e:
						break;
					}
					break;
				}
			}
			finally
			{
				if (s != null)
				{
					while (true)
					{
						IL_0106:
						int num3 = -1035388334;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num3 ^ -1502676655)) % 3)
							{
							case 1u:
								goto IL_00cf;
							default:
								goto end_IL_00e8;
							case 0u:
								break;
							case 2u:
								goto end_IL_00e8;
							}
							goto IL_0106;
							IL_00cf:
							((IDisposable)s).Dispose();
							num3 = ((int)num2 * -1315590246) ^ -403197085;
							continue;
							end_IL_00e8:
							break;
						}
						break;
					}
				}
			}
		}
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(_003CModule_003E.smethod_2<string>(-1860354504), writable: true);
		try
		{
			registryKey.SetValue(_003CModule_003E.smethod_5<string>(1131467502), 3L, RegistryValueKind.QWord);
			while (true)
			{
				IL_01a9:
				int num4 = -1850574949;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num4 ^ -1502676655)) % 3)
					{
					case 1u:
						goto IL_0148;
					default:
						goto end_IL_018b;
					case 0u:
						break;
					case 2u:
						goto end_IL_018b;
					}
					goto IL_01a9;
					IL_0148:
					registryKey.SetValue(_003CModule_003E.smethod_2<string>(-763540733), (long)vmSize.Cores, RegistryValueKind.QWord);
					registryKey.SetValue(_003CModule_003E.smethod_2<string>(1612534448), (long)vmSize.MemoryGb, RegistryValueKind.QWord);
					num4 = -1210516310;
					continue;
					end_IL_018b:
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
					IL_01eb:
					int num5 = -507734353;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num5 ^ -1502676655)) % 3)
						{
						case 1u:
							goto IL_01b8;
						default:
							goto end_IL_01cd;
						case 2u:
							break;
						case 0u:
							goto end_IL_01cd;
						}
						goto IL_01eb;
						IL_01b8:
						((IDisposable)registryKey).Dispose();
						num5 = ((int)num2 * -2064799555) ^ 0x57285C2D;
						continue;
						end_IL_01cd:
						break;
					}
					break;
				}
			}
		}
		VmSizeState vmSizeState2 = Read(env);
		long? mode = vmSizeState2.Mode;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		while (true)
		{
			int num6 = -140538855;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num6 ^ -1502676655)) % 12)
				{
				case 11u:
				{
					int num9;
					int num10;
					if (!(vmSizeState2.Custom != vmSize))
					{
						num9 = -17379214;
						num10 = -17379214;
					}
					else
					{
						num9 = -571569279;
						num10 = -571569279;
					}
					num6 = num9 ^ ((int)num2 * -1789679621);
					continue;
				}
				case 10u:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(42, 4);
					num6 = ((int)num2 * -1513170357) ^ 0x5A81F42;
					continue;
				case 8u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-216197816));
					num6 = -988897526;
					continue;
				case 7u:
					defaultInterpolatedStringHandler.AppendFormatted(Pc.RamGb);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1039293097));
					defaultInterpolatedStringHandler.AppendFormatted(vmSizeState.Max);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-1107319697));
					num6 = -1442798276;
					continue;
				case 6u:
					defaultInterpolatedStringHandler.AppendFormatted(vmSize);
					num6 = (int)((num2 * 1194643153) ^ 0x4E3B1504);
					continue;
				case 4u:
				{
					int num7;
					int num8;
					if (mode == 3L)
					{
						num7 = -2069981026;
						num8 = -2069981026;
					}
					else
					{
						num7 = -192353164;
						num8 = -192353164;
					}
					num6 = num7 ^ (int)(num2 * 946905452);
					continue;
				}
				case 3u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-580992611));
					defaultInterpolatedStringHandler.AppendFormatted(Pc.Threads);
					num6 = -1401215083;
					continue;
				case 2u:
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(40, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_6<string>(1843028220));
					defaultInterpolatedStringHandler2.AppendFormatted(vmSize);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(-886591117));
					log(defaultInterpolatedStringHandler2.ToStringAndClear());
					num6 = -1188231521;
					continue;
				}
				case 1u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-1145619113));
					num6 = -1258089785;
					continue;
				case 0u:
					break;
				case 9u:
					throw new TacException(_003CModule_003E.smethod_5<string>(-2131205513));
				default:
					TacLog.Write(defaultInterpolatedStringHandler.ToStringAndClear());
					return vmSize;
				}
				break;
			}
		}
	}

	public static void LetTacDecide(TacEnvironment env, Action<string> log)
	{
		RequireClosed(env);
		List<Saved> source = new List<Saved>();
		try
		{
			source = JsonSerializer.Deserialize<List<Saved>>(File.ReadAllText(BackupFile)) ?? new List<Saved>();
		}
		catch
		{
		}
		RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(_003CModule_003E.smethod_3<string>(-1408571921), writable: true);
		try
		{
			string[] names = Names;
			Saved saved = default;
			RegistryValueKind result = default;
			_003C_003Ec__DisplayClass19_0 obj2 = default;
			int num3 = default;
			while (true)
			{
				IL_0244:
				int num = -1005248705;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -77116956)) % 14)
					{
					case 13u:
					{
						int num7;
						int num8;
						if (!Enum.TryParse<RegistryValueKind>(saved.Kind, out result))
						{
							num7 = -220107429;
							num8 = -220107429;
						}
						else
						{
							num7 = -1624733966;
							num8 = -1624733966;
						}
						num = num7 ^ ((int)num2 * -1703035840);
						continue;
					}
					case 12u:
					{
						int num11;
						int num12;
						if (!saved.Existed)
						{
							num11 = 553305289;
							num12 = 553305289;
						}
						else
						{
							num11 = 191418513;
							num12 = 191418513;
						}
						num = num11 ^ (int)(num2 * 842427557);
						continue;
					}
					case 11u:
						obj2.name = names[num3];
						num = (int)((num2 * 1341498796) ^ 0x7D6C5C44);
						continue;
					case 10u:
						saved = source.FirstOrDefault(obj2._003CLetTacDecide_003Eb__0);
						num = (int)(num2 * 1987673730) ^ -217508038;
						continue;
					case 8u:
						registryKey.SetValue(obj2.name, result switch
						{
							RegistryValueKind.DWord => (object)int.Parse(saved.Value), 
							RegistryValueKind.QWord => long.Parse(saved.Value), 
							_ => saved.Value, 
						}, result);
						num = -1600082984;
						continue;
					case 7u:
						num3 = 0;
						num = ((int)num2 * -1761417310) ^ -669639227;
						continue;
					case 6u:
						obj2 = new _003C_003Ec__DisplayClass19_0();
						num = -1616913495;
						continue;
					case 5u:
						registryKey.DeleteValue(obj2.name, throwOnMissingValue: false);
						num = -1600082984;
						continue;
					case 4u:
						num3++;
						num = -177828269;
						continue;
					case 3u:
					{
						int num9;
						int num10;
						if (saved.Value == null)
						{
							num9 = -1199509151;
							num10 = -1199509151;
						}
						else
						{
							num9 = -1374057053;
							num10 = -1374057053;
						}
						num = num9 ^ ((int)num2 * -2087984138);
						continue;
					}
					case 2u:
					{
						int num5;
						int num6;
						if ((object)saved != null)
						{
							num5 = 1919027842;
							num6 = 1919027842;
						}
						else
						{
							num5 = 1516216727;
							num6 = 1516216727;
						}
						num = num5 ^ ((int)num2 * -771874910);
						continue;
					}
					case 1u:
					{
						int num4;
						if (num3 < names.Length)
						{
							num = -2039723378;
							num4 = -2039723378;
						}
						else
						{
							num = -101984245;
							num4 = -101984245;
						}
						continue;
					}
					default:
						goto end_IL_01f9;
					case 0u:
						break;
					case 9u:
						goto end_IL_01f9;
					}
					goto IL_0244;
					continue;
					end_IL_01f9:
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
					IL_0284:
					int num13 = -1728008477;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num13 ^ -77116956)) % 3)
						{
						case 1u:
							goto IL_0252;
						default:
							goto end_IL_0266;
						case 0u:
							break;
						case 2u:
							goto end_IL_0266;
						}
						goto IL_0284;
						IL_0252:
						((IDisposable)registryKey).Dispose();
						num13 = ((int)num2 * -2063193072) ^ -1671019;
						continue;
						end_IL_0266:
						break;
					}
					break;
				}
			}
		}
		try
		{
			File.Delete(BackupFile);
		}
		catch
		{
		}
		log(_003CModule_003E.smethod_3<string>(-1231709956));
		TacLog.Write(_003CModule_003E.smethod_4<string>(-1001826943));
	}

	private static void RequireClosed(TacEnvironment env)
	{
		if (!env.IsVmRunning())
		{
			while (true)
			{
				int num = -279721439;
				while (true)
				{
					switch ((uint)(num ^ -995580644) % 4u)
					{
					case 1u:
						break;
					default:
						return;
					case 3u:
						goto end_IL_0032;
					case 2u:
						goto end_IL_0051;
					case 0u:
						return;
					}
					int num2;
					if (!TacEnvironment.AnyProcess(_003CModule_003E.smethod_3<string>(589678539)))
					{
						num = -1890004448;
						num2 = -1890004448;
					}
					else
					{
						num = -1487761410;
						num2 = -1487761410;
					}
					continue;
					end_IL_0032:
					break;
				}
				continue;
				end_IL_0051:
				break;
			}
		}
		throw new TacException(_003CModule_003E.smethod_6<string>(-171213852));
	}

	public static ulong PerformanceMask()
	{
		List<Core> list = default;
		byte fastest;
		while (true)
		{
			int num = -1367848485;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -2147054094)) % 7)
				{
				case 5u:
				{
					int num7;
					if (list.Select((Core c) => c.Efficiency).Distinct().Count() >= 2)
					{
						num = -2109857782;
						num7 = -2109857782;
					}
					else
					{
						num = -26206211;
						num7 = -26206211;
					}
					continue;
				}
				case 4u:
				{
					int num3;
					int num4;
					if (Environment.ProcessorCount <= 64)
					{
						num3 = 1317036607;
						num4 = 1317036607;
					}
					else
					{
						num3 = 720720053;
						num4 = 720720053;
					}
					num = num3 ^ (int)(num2 * 1967471191);
					continue;
				}
				case 3u:
					list = Cores();
					num = ((int)num2 * -1538676495) ^ -297688121;
					continue;
				case 1u:
				{
					int num5;
					int num6;
					if (list.Count != 0)
					{
						num5 = 847627661;
						num6 = 847627661;
					}
					else
					{
						num5 = 1149397485;
						num6 = 1149397485;
					}
					num = num5 ^ (int)(num2 * 799176332);
					continue;
				}
				case 6u:
					break;
				default:
					fastest = list.Max((Core c) => c.Efficiency);
					return list.Where((Core c) => c.Efficiency == fastest).Aggregate(0uL, (ulong m, Core c) => m | c.Mask);
				case 2u:
					return 0uL;
				}
				break;
			}
		}
	}

	private static List<Core> Cores()
	{
		List<Core> list = new List<Core>();
		uint length = 0u;
		byte efficiency = default;
		int num6 = default;
		ulong num7 = default;
		ulong num11 = default;
		nint ptr = default;
		int num8 = default;
		int num10 = default;
		int num9 = default;
		ushort num5 = default;
		while (true)
		{
			int num = 1690087556;
			while (true)
			{
				int num19;
				uint num2;
				switch ((num2 = (uint)(num ^ 0x387BEF6B)) % 4)
				{
				case 3u:
				{
					GetLogicalProcessorInformationEx(0, IntPtr.Zero, ref length);
					int num20;
					if (length != 0)
					{
						num19 = -1024187258;
						num20 = -1024187258;
					}
					else
					{
						num19 = -368574905;
						num20 = -368574905;
					}
					goto IL_0031;
				}
				case 2u:
					break;
				case 0u:
					return list;
				default:
				{
					nint num3 = Marshal.AllocHGlobal((int)length);
					try
					{
						if (!GetLogicalProcessorInformationEx(0, num3, ref length))
						{
							goto IL_01bd;
						}
						goto IL_027b;
						IL_01bd:
						int num4 = 1461605520;
						goto IL_0224;
						IL_0224:
						while (true)
						{
							switch ((num2 = (uint)(num4 ^ 0x387BEF6B)) % 17)
							{
							case 16u:
								list.Add(new Core(efficiency, Math.Max(1, num6), num7));
								num4 = (int)(num2 * 1482657762) ^ -276869645;
								continue;
							case 15u:
								num7 |= num11;
								num4 = (int)(num2 * 1848750576) ^ -2030641266;
								continue;
							case 14u:
							{
								num6 += BitOperations.PopCount(num11);
								int num14;
								int num15;
								if (Marshal.ReadInt16(ptr, 32 + num8 * 16 + 8) != 0)
								{
									num14 = -535481410;
									num15 = -535481410;
								}
								else
								{
									num14 = -593623326;
									num15 = -593623326;
								}
								num4 = num14 ^ ((int)num2 * -1119846990);
								continue;
							}
							case 13u:
							{
								num10 = Marshal.ReadInt32(ptr, 4);
								int num12;
								int num13;
								if (Marshal.ReadInt32(ptr, 0) != 0)
								{
									num12 = 324873821;
									num13 = 324873821;
								}
								else
								{
									num12 = 1395400787;
									num13 = 1395400787;
								}
								num4 = num12 ^ (int)(num2 * 557891694);
								continue;
							}
							case 10u:
								ptr = num3 + num9;
								num4 = 295103;
								continue;
							case 9u:
								num11 = (ulong)Marshal.ReadInt64(ptr, 32 + num8 * 16);
								num4 = 712770251;
								continue;
							case 7u:
								break;
							case 6u:
								num8++;
								num4 = 145532964;
								continue;
							case 5u:
								goto IL_019e;
							case 3u:
								goto end_IL_0224;
							case 2u:
								goto IL_01c4;
							case 1u:
								num9 += num10;
								num4 = 2121672491;
								continue;
							case 0u:
								efficiency = Marshal.ReadByte(ptr, 9);
								num5 = (ushort)Marshal.ReadInt16(ptr, 30);
								num6 = 0;
								num7 = 0uL;
								num8 = 0;
								num4 = ((int)num2 * -1023349151) ^ 0x6555E604;
								continue;
							default:
								goto end_IL_006d;
							case 11u:
								goto IL_027b;
							case 4u:
								return list;
							case 8u:
								goto end_IL_006d;
							case 12u:
								goto end_IL_006d;
							}
							int num16;
							if (num9 < length)
							{
								num4 = 1907693212;
								num16 = 1907693212;
							}
							else
							{
								num4 = 484372706;
								num16 = 484372706;
							}
							continue;
							IL_01c4:
							int num17;
							if (num10 <= 0)
							{
								num4 = 1795288295;
								num17 = 1795288295;
							}
							else
							{
								num4 = 1644201446;
								num17 = 1644201446;
							}
							continue;
							IL_019e:
							int num18;
							if (num8 >= num5)
							{
								num4 = 980275040;
								num18 = 980275040;
							}
							else
							{
								num4 = 487306927;
								num18 = 487306927;
							}
							continue;
							end_IL_0224:
							break;
						}
						goto IL_01bd;
						IL_027b:
						num9 = 0;
						num4 = 2121672491;
						goto IL_0224;
						end_IL_006d:;
					}
					finally
					{
						Marshal.FreeHGlobal(num3);
					}
					return list;
				}
				}
				break;
				IL_0031:
				num = num19 ^ ((int)num2 * -2053924052);
			}
		}
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GetLogicalProcessorInformationEx(int relationship, nint buffer, ref uint length);

	[DllImport("kernel32.dll")]
	private static extern bool GetPhysicallyInstalledSystemMemory(out ulong kilobytes);

	[DllImport("kernel32.dll")]
	private static extern bool GlobalMemoryStatusEx(ref MemoryStatus status);
}
