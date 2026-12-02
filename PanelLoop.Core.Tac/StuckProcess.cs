using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record StuckProcess(int Pid, string Name)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_003CModule_003E.smethod_6<string>(1129549370));
		while (true)
		{
			int num = 230678460;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0xCC2B83A)) % 5)
				{
				case 4u:
				{
					int num3;
					int num4;
					if (!PrintMembers(stringBuilder))
					{
						num3 = 1249686208;
						num4 = 1249686208;
					}
					else
					{
						num3 = 1269526841;
						num4 = 1269526841;
					}
					num = num3 ^ (int)(num2 * 1996202677);
					continue;
				}
				case 3u:
					stringBuilder.Append(_003CModule_003E.smethod_4<string>(416730445));
					num = 333297202;
					continue;
				case 1u:
					stringBuilder.Append(' ');
					num = (int)(num2 * 1720293762) ^ -222452546;
					continue;
				case 0u:
					break;
				default:
					stringBuilder.Append('}');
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
			int num = -956797527;
			while (true)
			{
				switch ((uint)(num ^ -759590526) % 4u)
				{
				case 3u:
					builder.Append(_003CModule_003E.smethod_2<string>(1294268803));
					builder.Append(Pid.ToString());
					num = -1447825204;
					continue;
				case 2u:
					builder.Append(_003CModule_003E.smethod_4<string>(-1809694832));
					num = -1117223133;
					continue;
				case 0u:
					break;
				default:
					builder.Append((object?)Name);
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(StuckProcess? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = -1121316546;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -874340083)) % 7)
					{
					case 6u:
					{
						int num7;
						int num8;
						if ((object)other != null)
						{
							num7 = 1242469427;
							num8 = 1242469427;
						}
						else
						{
							num7 = 834846028;
							num8 = 834846028;
						}
						num = num7 ^ ((int)num2 * -655162469);
						continue;
					}
					case 2u:
					{
						int num5;
						int num6;
						if (!(EqualityContract == other.EqualityContract))
						{
							num5 = 647436603;
							num6 = 647436603;
						}
						else
						{
							num5 = 813876888;
							num6 = 813876888;
						}
						num = num5 ^ ((int)num2 * -1148365526);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if (!EqualityComparer<int>.Default.Equals(Pid__BackingField, other.Pid__BackingField))
						{
							num3 = -1144375120;
							num4 = -1144375120;
						}
						else
						{
							num3 = -1482513356;
							num4 = -1482513356;
						}
						num = num3 ^ (int)(num2 * 432379743);
						continue;
					}
					case 0u:
						break;
					case 4u:
						return EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField);
					case 5u:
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
	private StuckProcess(StuckProcess original)
	{
		while (true)
		{
			int num = 761604400;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x57BF8163)) % 4)
				{
				case 3u:
					Pid__BackingField = original.Pid__BackingField;
					num = ((int)num2 * -2036881625) ^ 0x59F51674;
					continue;
				case 2u:
					Name__BackingField = original.Name__BackingField;
					num = ((int)num2 * -1285946149) ^ -657594344;
					continue;
				default:
					return;
				case 0u:
					break;
				case 1u:
					return;
				}
				break;
			}
		}
	}
}
