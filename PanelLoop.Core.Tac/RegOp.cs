using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.Win32;

namespace PanelLoop.Core.Tac;

public sealed record RegOp(TweakHive Hive, string Path, string Name, RegistryValueKind Kind, object Value)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (true)
		{
			int num = -1578198668;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -102331461)) % 7)
				{
				case 6u:
					stringBuilder.Append(_003CModule_003E.smethod_5<string>(-242549343));
					num = -529900673;
					continue;
				case 5u:
					stringBuilder.Append(_003CModule_003E.smethod_4<string>(555568000));
					num = -1505283860;
					continue;
				case 4u:
					stringBuilder.Append(' ');
					num = ((int)num2 * -1316597342) ^ -677413734;
					continue;
				case 3u:
				{
					int num3;
					int num4;
					if (PrintMembers(stringBuilder))
					{
						num3 = 603175596;
						num4 = 603175596;
					}
					else
					{
						num3 = 341482556;
						num4 = 341482556;
					}
					num = num3 ^ (int)(num2 * 1837829494);
					continue;
				}
				case 1u:
					stringBuilder.Append('}');
					num = -1886709463;
					continue;
				case 0u:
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
			int num = 1707063482;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7AE4B9CD)) % 9)
				{
				case 8u:
					builder.Append(_003CModule_003E.smethod_6<string>(1280388890));
					builder.Append(Hive.ToString());
					num = 168795869;
					continue;
				case 5u:
					builder.Append((object?)Name);
					builder.Append(_003CModule_003E.smethod_3<string>(-928611911));
					num = 696710682;
					continue;
				case 4u:
					builder.Append(Kind.ToString());
					num = ((int)num2 * -1496363861) ^ -1998829214;
					continue;
				case 3u:
					builder.Append(_003CModule_003E.smethod_2<string>(1819360872));
					num = 1945644703;
					continue;
				case 2u:
					builder.Append(Value);
					num = (int)((num2 * 1922368181) ^ 0x115DA3F3);
					continue;
				case 1u:
					builder.Append(_003CModule_003E.smethod_4<string>(1051365900));
					num = 779422508;
					continue;
				case 0u:
					builder.Append((object?)Path);
					builder.Append(_003CModule_003E.smethod_6<string>(755251603));
					num = 1473734870;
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
	public bool Equals(RegOp? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = -1163573097;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -689264492)) % 10)
					{
					case 9u:
					{
						int num13;
						int num14;
						if ((object)other == null)
						{
							num13 = -173707922;
							num14 = -173707922;
						}
						else
						{
							num13 = -726713412;
							num14 = -726713412;
						}
						num = num13 ^ ((int)num2 * -1480333786);
						continue;
					}
					case 7u:
					{
						int num5;
						int num6;
						if (EqualityComparer<string>.Default.Equals(Path__BackingField, other.Path__BackingField))
						{
							num5 = 772405430;
							num6 = 772405430;
						}
						else
						{
							num5 = 842271087;
							num6 = 842271087;
						}
						num = num5 ^ ((int)num2 * -915801769);
						continue;
					}
					case 6u:
					{
						int num9;
						int num10;
						if (EqualityComparer<RegistryValueKind>.Default.Equals(Kind__BackingField, other.Kind__BackingField))
						{
							num9 = -434163602;
							num10 = -434163602;
						}
						else
						{
							num9 = -1298671508;
							num10 = -1298671508;
						}
						num = num9 ^ ((int)num2 * -55363884);
						continue;
					}
					case 5u:
					{
						int num7;
						int num8;
						if (EqualityComparer<string>.Default.Equals(Name__BackingField, other.Name__BackingField))
						{
							num7 = -1972730041;
							num8 = -1972730041;
						}
						else
						{
							num7 = -741039325;
							num8 = -741039325;
						}
						num = num7 ^ ((int)num2 * -1556683377);
						continue;
					}
					case 3u:
					{
						int num11;
						int num12;
						if (!EqualityComparer<TweakHive>.Default.Equals(Hive__BackingField, other.Hive__BackingField))
						{
							num11 = -2016301269;
							num12 = -2016301269;
						}
						else
						{
							num11 = -291178778;
							num12 = -291178778;
						}
						num = num11 ^ (int)(num2 * 1640943475);
						continue;
					}
					case 0u:
					{
						int num3;
						int num4;
						if (EqualityContract == other.EqualityContract)
						{
							num3 = -297329079;
							num4 = -297329079;
						}
						else
						{
							num3 = -300479764;
							num4 = -300479764;
						}
						num = num3 ^ (int)(num2 * 16006616);
						continue;
					}
					case 8u:
						break;
					case 2u:
						return EqualityComparer<object>.Default.Equals(Value__BackingField, other.Value__BackingField);
					case 4u:
						return false;
					default:
						goto end_IL_0189;
					}
					break;
				}
				continue;
				end_IL_0189:
				break;
			}
		}
		return true;
	}

	[CompilerGenerated]
	private RegOp(RegOp original)
	{
		while (true)
		{
			int num = -86029551;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1657338485)) % 5)
				{
				case 4u:
					Path__BackingField = original.Path__BackingField;
					Name__BackingField = original.Name__BackingField;
					num = (int)(num2 * 122954329) ^ -350557398;
					continue;
				case 3u:
					Kind__BackingField = original.Kind__BackingField;
					Value__BackingField = original.Value__BackingField;
					num = ((int)num2 * -181363102) ^ -859372903;
					continue;
				case 2u:
					Hive__BackingField = original.Hive__BackingField;
					num = (int)((num2 * 94461233) ^ 0x1F650ACA);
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

	[CompilerGenerated]
	public void Deconstruct(out TweakHive Hive, out string Path, out string Name, out RegistryValueKind Kind, out object Value)
	{
		Hive = this.Hive;
		while (true)
		{
			int num = 64959189;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x5DAB4F1C)) % 4)
				{
				case 3u:
					Kind = this.Kind;
					Value = this.Value;
					num = ((int)num2 * -1079119121) ^ 0x4BBE98ED;
					continue;
				case 1u:
					Path = this.Path;
					Name = this.Name;
					num = ((int)num2 * -231510245) ^ -220073132;
					continue;
				default:
					return;
				case 2u:
					break;
				case 0u:
					return;
				}
				break;
			}
		}
	}
}
