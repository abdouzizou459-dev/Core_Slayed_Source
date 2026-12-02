using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record TacDevice(string Manufacturer, string Model)
{
	public override string ToString()
	{
		return Manufacturer + _003CModule_003E.smethod_4<string>(-1214385545) + Model;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		while (true)
		{
			int num = -1935987617;
			while (true)
			{
				switch ((uint)(num ^ -1898305866) % 3u)
				{
				case 1u:
					goto IL_0007;
				case 2u:
					break;
				default:
					builder.Append((object?)Manufacturer);
					builder.Append(_003CModule_003E.smethod_3<string>(1185574044));
					builder.Append((object?)Model);
					return true;
				}
				break;
				IL_0007:
				builder.Append(_003CModule_003E.smethod_6<string>(-1786433911));
				num = -319222080;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(TacDevice? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = -436073246;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -254016422)) % 7)
					{
					case 5u:
					{
						int num7;
						int num8;
						if (EqualityComparer<string>.Default.Equals(Manufacturer__BackingField, other.Manufacturer__BackingField))
						{
							num7 = 411678771;
							num8 = 411678771;
						}
						else
						{
							num7 = 2069414252;
							num8 = 2069414252;
						}
						num = num7 ^ ((int)num2 * -949013696);
						continue;
					}
					case 3u:
					{
						int num5;
						int num6;
						if ((object)other == null)
						{
							num5 = 54655876;
							num6 = 54655876;
						}
						else
						{
							num5 = 1759611706;
							num6 = 1759611706;
						}
						num = num5 ^ ((int)num2 * -1032844341);
						continue;
					}
					case 2u:
					{
						int num3;
						int num4;
						if (EqualityContract == other.EqualityContract)
						{
							num3 = -16106034;
							num4 = -16106034;
						}
						else
						{
							num3 = -1904994908;
							num4 = -1904994908;
						}
						num = num3 ^ (int)(num2 * 1483754409);
						continue;
					}
					case 6u:
						break;
					case 1u:
						return EqualityComparer<string>.Default.Equals(Model__BackingField, other.Model__BackingField);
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
	private TacDevice(TacDevice original)
	{
		while (true)
		{
			int num = 714208494;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x2C62DB2)) % 3)
				{
				case 1u:
					goto IL_0008;
				default:
					return;
				case 0u:
					break;
				case 2u:
					return;
				}
				break;
				IL_0008:
				Manufacturer__BackingField = original.Manufacturer__BackingField;
				Model__BackingField = original.Model__BackingField;
				num = ((int)num2 * -742810711) ^ -1573119840;
			}
		}
	}
}
