using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record TacGpuAdapter(string Name, string DriverVersion, string Status)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_003CModule_003E.smethod_2<string>(-1051645298));
		stringBuilder.Append(_003CModule_003E.smethod_2<string>(1779300031));
		if (PrintMembers(stringBuilder))
		{
			goto IL_004b;
		}
		goto IL_0071;
		IL_004b:
		int num = -1986459957;
		goto IL_0050;
		IL_0050:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -1244828004)) % 4)
			{
			case 3u:
				stringBuilder.Append(' ');
				num = ((int)num2 * -1811452781) ^ -1960862179;
				continue;
			case 2u:
				break;
			case 0u:
				goto IL_0071;
			default:
				return stringBuilder.ToString();
			}
			break;
		}
		goto IL_004b;
		IL_0071:
		stringBuilder.Append('}');
		num = -2000863263;
		goto IL_0050;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append(_003CModule_003E.smethod_4<string>(-1267216505));
		builder.Append((object?)Name);
		builder.Append(_003CModule_003E.smethod_4<string>(-545347452));
		while (true)
		{
			int num = -1183272603;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -2018336108)) % 4)
				{
				case 3u:
					builder.Append(_003CModule_003E.smethod_5<string>(-137376242));
					builder.Append((object?)Status);
					num = -317856466;
					continue;
				case 1u:
					builder.Append((object?)DriverVersion);
					num = ((int)num2 * -226103286) ^ -304919079;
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
	public bool Equals(TacGpuAdapter? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = -1463861432;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -595189903)) % 8)
					{
					case 5u:
					{
						int num7;
						int num8;
						if (EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField))
						{
							num7 = 637185343;
							num8 = 637185343;
						}
						else
						{
							num7 = 1314162979;
							num8 = 1314162979;
						}
						num = num7 ^ (int)(num2 * 1779792202);
						continue;
					}
					case 4u:
					{
						int num5;
						int num6;
						if (!EqualityComparer<string>.Default.Equals(DriverVersion__BackingField, other.DriverVersion__BackingField))
						{
							num5 = 609197565;
							num6 = 609197565;
						}
						else
						{
							num5 = 1926531298;
							num6 = 1926531298;
						}
						num = num5 ^ (int)(num2 * 946494085);
						continue;
					}
					case 3u:
					{
						int num9;
						int num10;
						if (!(EqualityContract == other.EqualityContract))
						{
							num9 = -880027888;
							num10 = -880027888;
						}
						else
						{
							num9 = -1696253051;
							num10 = -1696253051;
						}
						num = num9 ^ ((int)num2 * -1435890581);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if ((object)other != null)
						{
							num3 = -1693904086;
							num4 = -1693904086;
						}
						else
						{
							num3 = -1649362999;
							num4 = -1649362999;
						}
						num = num3 ^ ((int)num2 * -1683851976);
						continue;
					}
					case 2u:
						break;
					case 0u:
						return false;
					case 7u:
						return EqualityComparer<string>.Default.Equals(Status__BackingField, other.Status__BackingField);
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
	private TacGpuAdapter(TacGpuAdapter original)
	{
		while (true)
		{
			int num = 1202639736;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x748DE901)) % 3)
				{
				case 1u:
					goto IL_0008;
				default:
					return;
				case 2u:
					break;
				case 0u:
					return;
				}
				break;
				IL_0008:
				Name__BackingField = original.Name__BackingField;
				DriverVersion__BackingField = original.DriverVersion__BackingField;
				Status__BackingField = original.Status__BackingField;
				num = (int)((num2 * 1698774489) ^ 0x72E580D5);
			}
		}
	}
}
