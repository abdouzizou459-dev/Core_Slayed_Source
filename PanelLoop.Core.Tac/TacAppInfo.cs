using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record TacAppInfo(string Package, string Activity, string Version, string Abi, bool IsThirdParty, bool Running)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (true)
		{
			int num = 1758496258;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x2D8A02EF)) % 6)
				{
				case 4u:
					stringBuilder.Append('}');
					num = 1862225106;
					continue;
				case 3u:
					stringBuilder.Append(_003CModule_003E.smethod_2<string>(273089286));
					num = 118807968;
					continue;
				case 2u:
					stringBuilder.Append(' ');
					num = (int)(num2 * 1673559028) ^ -1893503733;
					continue;
				case 1u:
				{
					stringBuilder.Append(_003CModule_003E.smethod_5<string>(-242549343));
					int num3;
					if (!PrintMembers(stringBuilder))
					{
						num = 1761768051;
						num3 = 1761768051;
					}
					else
					{
						num = 1589985881;
						num3 = 1589985881;
					}
					continue;
				}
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
		builder.Append(_003CModule_003E.smethod_4<string>(1434718448));
		builder.Append((object?)Package);
		while (true)
		{
			int num = 436013228;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x41C4DBB)) % 10)
				{
				case 8u:
					builder.Append((object?)Activity);
					num = ((int)num2 * -680459292) ^ -104533490;
					continue;
				case 7u:
					builder.Append(_003CModule_003E.smethod_2<string>(-975409528));
					num = 1910296375;
					continue;
				case 6u:
					builder.Append((object?)Abi);
					num = ((int)num2 * -2027895717) ^ 0x574D5F5;
					continue;
				case 5u:
					builder.Append(IsThirdParty.ToString());
					num = (int)(num2 * 1665273759) ^ -1535403713;
					continue;
				case 4u:
					builder.Append(Running.ToString());
					num = ((int)num2 * -1876652110) ^ -207281255;
					continue;
				case 3u:
					builder.Append(_003CModule_003E.smethod_5<string>(-636678429));
					builder.Append((object?)Version);
					builder.Append(_003CModule_003E.smethod_2<string>(1369903057));
					num = 22736277;
					continue;
				case 2u:
					builder.Append(_003CModule_003E.smethod_6<string>(528992323));
					num = 342212724;
					continue;
				case 1u:
					builder.Append(_003CModule_003E.smethod_3<string>(1444060869));
					num = 1710390077;
					continue;
				case 9u:
					break;
				default:
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(TacAppInfo? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = -96610214;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1372064349)) % 11)
					{
					case 10u:
					{
						int num7;
						int num8;
						if (!(EqualityContract == other.EqualityContract))
						{
							num7 = 1817822412;
							num8 = 1817822412;
						}
						else
						{
							num7 = 1117264805;
							num8 = 1117264805;
						}
						num = num7 ^ ((int)num2 * -1089663316);
						continue;
					}
					case 9u:
					{
						int num13;
						int num14;
						if (!EqualityComparer<bool>.Default.Equals(IsThirdParty__BackingField, other.IsThirdParty__BackingField))
						{
							num13 = -257946300;
							num14 = -257946300;
						}
						else
						{
							num13 = -1691428648;
							num14 = -1691428648;
						}
						num = num13 ^ (int)(num2 * 736415150);
						continue;
					}
					case 8u:
					{
						int num9;
						int num10;
						if (!EqualityComparer<string>.Default.Equals(Abi__BackingField, other.Abi__BackingField))
						{
							num9 = 2124710044;
							num10 = 2124710044;
						}
						else
						{
							num9 = 2091211503;
							num10 = 2091211503;
						}
						num = num9 ^ (int)(num2 * 1101876604);
						continue;
					}
					case 6u:
					{
						int num15;
						int num16;
						if (EqualityComparer<string>.Default.Equals(Version__BackingField, other.Version__BackingField))
						{
							num15 = -2058783053;
							num16 = -2058783053;
						}
						else
						{
							num15 = -955087920;
							num16 = -955087920;
						}
						num = num15 ^ (int)(num2 * 866160068);
						continue;
					}
					case 4u:
					{
						int num5;
						int num6;
						if (!EqualityComparer<string>.Default.Equals(Package__BackingField, other.Package__BackingField))
						{
							num5 = 216286608;
							num6 = 216286608;
						}
						else
						{
							num5 = 1157296772;
							num6 = 1157296772;
						}
						num = num5 ^ (int)(num2 * 48711674);
						continue;
					}
					case 3u:
					{
						int num11;
						int num12;
						if ((object)other != null)
						{
							num11 = -1315964447;
							num12 = -1315964447;
						}
						else
						{
							num11 = -552132946;
							num12 = -552132946;
						}
						num = num11 ^ ((int)num2 * -1997374094);
						continue;
					}
					case 2u:
					{
						int num3;
						int num4;
						if (!EqualityComparer<string>.Default.Equals(Activity__BackingField, other.Activity__BackingField))
						{
							num3 = 971339543;
							num4 = 971339543;
						}
						else
						{
							num3 = 1876776175;
							num4 = 1876776175;
						}
						num = num3 ^ (int)(num2 * 218106145);
						continue;
					}
					case 0u:
						break;
					case 5u:
						return false;
					case 7u:
						return EqualityComparer<bool>.Default.Equals(Running__BackingField, other.Running__BackingField);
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
	public void Deconstruct(out string Package, out string Activity, out string Version, out string Abi, out bool IsThirdParty, out bool Running)
	{
		Package = this.Package;
		while (true)
		{
			int num = -1227092907;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -921334576)) % 4)
				{
				case 2u:
					Abi = this.Abi;
					IsThirdParty = this.IsThirdParty;
					Running = this.Running;
					num = (int)((num2 * 376514407) ^ 0x620E8172);
					continue;
				case 1u:
					Activity = this.Activity;
					Version = this.Version;
					num = (int)(num2 * 2106823572) ^ -2099291390;
					continue;
				default:
					return;
				case 3u:
					break;
				case 0u:
					return;
				}
				break;
			}
		}
	}
}
