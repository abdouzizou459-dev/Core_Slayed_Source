using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record ManifestEntry(string Path, long Size)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_003CModule_003E.smethod_5<string>(933075172));
		stringBuilder.Append(_003CModule_003E.smethod_6<string>(2131187146));
		if (PrintMembers(stringBuilder))
		{
			while (true)
			{
				int num = -494525857;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1352129120)) % 3)
					{
					case 1u:
						stringBuilder.Append(' ');
						num = (int)(num2 * 833068091) ^ -515650105;
						continue;
					case 2u:
						break;
					default:
						goto end_IL_0066;
					}
					break;
				}
				continue;
				end_IL_0066:
				break;
			}
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append(_003CModule_003E.smethod_2<string>(479915710));
		builder.Append((object?)Path);
		while (true)
		{
			int num = 559429453;
			while (true)
			{
				switch ((uint)(num ^ 0x3DBDFAD9) % 3u)
				{
				case 1u:
					goto IL_0025;
				case 0u:
					break;
				default:
					builder.Append(Size.ToString());
					return true;
				}
				break;
				IL_0025:
				builder.Append(_003CModule_003E.smethod_5<string>(1958486691));
				num = 1283051135;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(ManifestEntry? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = -1071057391;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -919270717)) % 7)
					{
					case 6u:
					{
						int num7;
						int num8;
						if (EqualityContract == other.EqualityContract)
						{
							num7 = -589197541;
							num8 = -589197541;
						}
						else
						{
							num7 = -569435277;
							num8 = -569435277;
						}
						num = num7 ^ ((int)num2 * -442217457);
						continue;
					}
					case 5u:
					{
						int num5;
						int num6;
						if (!EqualityComparer<string>.Default.Equals(Path__BackingField, other.Path__BackingField))
						{
							num5 = -1674733057;
							num6 = -1674733057;
						}
						else
						{
							num5 = -2084729408;
							num6 = -2084729408;
						}
						num = num5 ^ ((int)num2 * -1325226059);
						continue;
					}
					case 4u:
					{
						int num3;
						int num4;
						if ((object)other == null)
						{
							num3 = -1968265236;
							num4 = -1968265236;
						}
						else
						{
							num3 = -444846190;
							num4 = -444846190;
						}
						num = num3 ^ ((int)num2 * -2029171441);
						continue;
					}
					case 2u:
						break;
					case 1u:
						return false;
					case 3u:
						return EqualityComparer<long>.Default.Equals(Size__BackingField, other.Size__BackingField);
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
	private ManifestEntry(ManifestEntry original)
	{
		while (true)
		{
			int num = -557635558;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -226230003)) % 4)
				{
				case 3u:
					Path__BackingField = original.Path__BackingField;
					num = (int)(num2 * 441047047) ^ -921457894;
					continue;
				case 2u:
					Size__BackingField = original.Size__BackingField;
					num = (int)(num2 * 284570796) ^ -1692055524;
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
