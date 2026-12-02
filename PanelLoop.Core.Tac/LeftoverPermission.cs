using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record LeftoverPermission(string Name, string Owner)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (true)
		{
			int num = -1747906421;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1540194157)) % 5)
				{
				case 3u:
					stringBuilder.Append('}');
					num = -763913955;
					continue;
				case 1u:
				{
					stringBuilder.Append(_003CModule_003E.smethod_5<string>(1910307357));
					stringBuilder.Append(_003CModule_003E.smethod_6<string>(2131187146));
					int num3;
					if (!PrintMembers(stringBuilder))
					{
						num = -1453798234;
						num3 = -1453798234;
					}
					else
					{
						num = -1097233971;
						num3 = -1097233971;
					}
					continue;
				}
				case 0u:
					stringBuilder.Append(' ');
					num = (int)((num2 * 1595255466) ^ 0x59DA68CA);
					continue;
				case 2u:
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
			int num = 953869154;
			while (true)
			{
				switch ((uint)(num ^ 0x7DCAB6D3) % 4u)
				{
				case 3u:
					builder.Append(_003CModule_003E.smethod_6<string>(-473882648));
					num = 1218966773;
					continue;
				case 1u:
					builder.Append(_003CModule_003E.smethod_4<string>(-1267216505));
					builder.Append((object?)Name);
					num = 875983408;
					continue;
				case 0u:
					break;
				default:
					builder.Append((object?)Owner);
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(LeftoverPermission? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = 1558329345;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x53F592FE)) % 7)
					{
					case 6u:
					{
						int num7;
						int num8;
						if (EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField))
						{
							num7 = 116917838;
							num8 = 116917838;
						}
						else
						{
							num7 = 617896882;
							num8 = 617896882;
						}
						num = num7 ^ ((int)num2 * -1167644953);
						continue;
					}
					case 5u:
					{
						int num5;
						int num6;
						if (!(EqualityContract == other.EqualityContract))
						{
							num5 = -1681487750;
							num6 = -1681487750;
						}
						else
						{
							num5 = -551913696;
							num6 = -551913696;
						}
						num = num5 ^ (int)(num2 * 1426985607);
						continue;
					}
					case 2u:
					{
						int num3;
						int num4;
						if ((object)other != null)
						{
							num3 = 1286568026;
							num4 = 1286568026;
						}
						else
						{
							num3 = 1595769432;
							num4 = 1595769432;
						}
						num = num3 ^ ((int)num2 * -1478279515);
						continue;
					}
					case 0u:
						break;
					case 1u:
						return false;
					case 4u:
						return EqualityComparer<string>.Default.Equals(Owner__BackingField, other.Owner__BackingField);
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
}
