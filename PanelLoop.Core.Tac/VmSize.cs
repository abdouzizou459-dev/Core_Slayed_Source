using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record VmSize(int Cores, int MemoryGb)
{
	public override string ToString()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
		while (true)
		{
			int num = -2131714197;
			while (true)
			{
				switch ((uint)(num ^ -1950006684) % 4u)
				{
				case 3u:
					defaultInterpolatedStringHandler.AppendFormatted(Cores);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(2053637591));
					num = -1919680578;
					continue;
				case 2u:
					defaultInterpolatedStringHandler.AppendFormatted(MemoryGb);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(298199937));
					num = -1404820043;
					continue;
				case 0u:
					break;
				default:
					return defaultInterpolatedStringHandler.ToStringAndClear();
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append(_003CModule_003E.smethod_2<string>(1896753101));
		while (true)
		{
			int num = 1010824171;
			while (true)
			{
				switch ((uint)(num ^ 0x14FC85EE) % 3u)
				{
				case 1u:
					goto IL_0018;
				case 0u:
					break;
				default:
					builder.Append(MemoryGb.ToString());
					return true;
				}
				break;
				IL_0018:
				builder.Append(Cores.ToString());
				builder.Append(_003CModule_003E.smethod_3<string>(804542781));
				num = 1896490510;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(VmSize? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = 1021388282;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x1C8F86E0)) % 7)
					{
					case 6u:
					{
						int num7;
						int num8;
						if ((object)other == null)
						{
							num7 = 38041726;
							num8 = 38041726;
						}
						else
						{
							num7 = 817616179;
							num8 = 817616179;
						}
						num = num7 ^ (int)(num2 * 1036499180);
						continue;
					}
					case 1u:
					{
						int num5;
						int num6;
						if (EqualityComparer<int>.Default.Equals(Cores__BackingField, other.Cores__BackingField))
						{
							num5 = 1740222511;
							num6 = 1740222511;
						}
						else
						{
							num5 = 875163878;
							num6 = 875163878;
						}
						num = num5 ^ ((int)num2 * -324859872);
						continue;
					}
					case 0u:
					{
						int num3;
						int num4;
						if (EqualityContract == other.EqualityContract)
						{
							num3 = -1773741932;
							num4 = -1773741932;
						}
						else
						{
							num3 = -2044127063;
							num4 = -2044127063;
						}
						num = num3 ^ ((int)num2 * -1277471987);
						continue;
					}
					case 2u:
						break;
					case 3u:
						return EqualityComparer<int>.Default.Equals(MemoryGb__BackingField, other.MemoryGb__BackingField);
					case 4u:
						return false;
					default:
						goto end_IL_00c8;
					}
					break;
				}
				continue;
				end_IL_00c8:
				break;
			}
		}
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Cores, out int MemoryGb)
	{
		Cores = this.Cores;
		while (true)
		{
			int num = -1874681166;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1691882710)) % 3)
				{
				case 1u:
					goto IL_000a;
				default:
					return;
				case 2u:
					break;
				case 0u:
					return;
				}
				break;
				IL_000a:
				MemoryGb = this.MemoryGb;
				num = (int)((num2 * 185862715) ^ 0x1B774791);
			}
		}
	}
}
