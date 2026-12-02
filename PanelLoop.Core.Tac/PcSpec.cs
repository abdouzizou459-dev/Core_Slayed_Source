using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record PcSpec(string CpuName, int PhysicalCores, int Threads, int PerformanceThreads, bool Hybrid, int RamGb)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_003CModule_003E.smethod_6<string>(-1784206960));
		stringBuilder.Append(_003CModule_003E.smethod_6<string>(2131187146));
		while (true)
		{
			int num = 1527909333;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x4BA0D33D)) % 5)
				{
				case 2u:
				{
					int num3;
					int num4;
					if (PrintMembers(stringBuilder))
					{
						num3 = -119660454;
						num4 = -119660454;
					}
					else
					{
						num3 = -825352705;
						num4 = -825352705;
					}
					num = num3 ^ ((int)num2 * -1584252532);
					continue;
				}
				case 1u:
					stringBuilder.Append(' ');
					num = (int)((num2 * 1368810745) ^ 0x14831750);
					continue;
				case 0u:
					stringBuilder.Append('}');
					num = 1260272231;
					continue;
				case 4u:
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
			int num = 1642941760;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x4092E68F)) % 9)
				{
				case 8u:
					builder.Append(PerformanceThreads.ToString());
					num = (int)((num2 * 2026049590) ^ 0x5840743B);
					continue;
				case 6u:
					builder.Append(PhysicalCores.ToString());
					builder.Append(_003CModule_003E.smethod_3<string>(-25020925));
					builder.Append(Threads.ToString());
					num = 821955758;
					continue;
				case 4u:
					builder.Append(_003CModule_003E.smethod_4<string>(-1619253320));
					num = 280202747;
					continue;
				case 3u:
					builder.Append(_003CModule_003E.smethod_6<string>(365790680));
					builder.Append(Hybrid.ToString());
					builder.Append(_003CModule_003E.smethod_6<string>(1445817484));
					num = 1470683349;
					continue;
				case 2u:
					builder.Append(RamGb.ToString());
					num = ((int)num2 * -1029012) ^ 0x7BB30DD9;
					continue;
				case 1u:
					builder.Append(_003CModule_003E.smethod_4<string>(317813162));
					num = 1945954703;
					continue;
				case 0u:
					builder.Append((object?)CpuName);
					builder.Append(_003CModule_003E.smethod_6<string>(-2055470657));
					num = 566747810;
					continue;
				case 7u:
					break;
				default:
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(PcSpec? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = 1962447441;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0xB53508)) % 11)
					{
					case 10u:
					{
						int num7;
						int num8;
						if (!EqualityComparer<int>.Default.Equals(PhysicalCores__BackingField, other.PhysicalCores__BackingField))
						{
							num7 = -2129672695;
							num8 = -2129672695;
						}
						else
						{
							num7 = -1382242208;
							num8 = -1382242208;
						}
						num = num7 ^ (int)(num2 * 33249063);
						continue;
					}
					case 7u:
					{
						int num13;
						int num14;
						if (EqualityComparer<int>.Default.Equals(PerformanceThreads__BackingField, other.PerformanceThreads__BackingField))
						{
							num13 = -473639914;
							num14 = -473639914;
						}
						else
						{
							num13 = -125493477;
							num14 = -125493477;
						}
						num = num13 ^ (int)(num2 * 1806339265);
						continue;
					}
					case 5u:
					{
						int num9;
						int num10;
						if (!(EqualityContract == other.EqualityContract))
						{
							num9 = -594401502;
							num10 = -594401502;
						}
						else
						{
							num9 = -982447411;
							num10 = -982447411;
						}
						num = num9 ^ (int)(num2 * 2131403894);
						continue;
					}
					case 4u:
					{
						int num15;
						int num16;
						if ((object)other != null)
						{
							num15 = 436376689;
							num16 = 436376689;
						}
						else
						{
							num15 = 1603144620;
							num16 = 1603144620;
						}
						num = num15 ^ (int)(num2 * 1578522808);
						continue;
					}
					case 2u:
					{
						int num5;
						int num6;
						if (EqualityComparer<bool>.Default.Equals(Hybrid__BackingField, other.Hybrid__BackingField))
						{
							num5 = 2021420990;
							num6 = 2021420990;
						}
						else
						{
							num5 = 767346423;
							num6 = 767346423;
						}
						num = num5 ^ (int)(num2 * 1299954867);
						continue;
					}
					case 1u:
					{
						int num11;
						int num12;
						if (!EqualityComparer<int>.Default.Equals(Threads__BackingField, other.Threads__BackingField))
						{
							num11 = 1645444880;
							num12 = 1645444880;
						}
						else
						{
							num11 = 164893251;
							num12 = 164893251;
						}
						num = num11 ^ (int)(num2 * 328618676);
						continue;
					}
					case 0u:
					{
						int num3;
						int num4;
						if (!EqualityComparer<string>.Default.Equals(CpuName__BackingField, other.CpuName__BackingField))
						{
							num3 = -1932047704;
							num4 = -1932047704;
						}
						else
						{
							num3 = -1856211153;
							num4 = -1856211153;
						}
						num = num3 ^ ((int)num2 * -118072556);
						continue;
					}
					case 3u:
						break;
					case 6u:
						return EqualityComparer<int>.Default.Equals(RamGb__BackingField, other.RamGb__BackingField);
					case 8u:
						return false;
					default:
						goto end_IL_01c9;
					}
					break;
				}
				continue;
				end_IL_01c9:
				break;
			}
		}
		return true;
	}

	[CompilerGenerated]
	private PcSpec(PcSpec original)
	{
		while (true)
		{
			int num = 1230722699;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x6C5F63BB)) % 5)
				{
				case 4u:
					PerformanceThreads__BackingField = original.PerformanceThreads__BackingField;
					num = (int)((num2 * 1127547846) ^ 0x3E0427EB);
					continue;
				case 2u:
					CpuName__BackingField = original.CpuName__BackingField;
					PhysicalCores__BackingField = original.PhysicalCores__BackingField;
					Threads__BackingField = original.Threads__BackingField;
					num = (int)(num2 * 1685917114) ^ -2119755215;
					continue;
				case 1u:
					Hybrid__BackingField = original.Hybrid__BackingField;
					num = ((int)num2 * -364844054) ^ -462447168;
					continue;
				case 0u:
					break;
				default:
					RamGb__BackingField = original.RamGb__BackingField;
					return;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public void Deconstruct(out string CpuName, out int PhysicalCores, out int Threads, out int PerformanceThreads, out bool Hybrid, out int RamGb)
	{
		CpuName = this.CpuName;
		PhysicalCores = this.PhysicalCores;
		Threads = this.Threads;
		while (true)
		{
			int num = 1702734202;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x5B42BA8B)) % 4)
				{
				case 3u:
					Hybrid = this.Hybrid;
					num = (int)(num2 * 2004987250) ^ -1096414085;
					continue;
				case 1u:
					PerformanceThreads = this.PerformanceThreads;
					num = ((int)num2 * -808185614) ^ 0x55C88306;
					continue;
				case 0u:
					break;
				default:
					RamGb = this.RamGb;
					return;
				}
				break;
			}
		}
	}
}
