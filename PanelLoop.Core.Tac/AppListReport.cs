using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record AppListReport(AppListHealth Health, string Detail, bool PubgListed, bool PubgFilesPresent, DateTime? LastGoodCopy)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (true)
		{
			int num = -298461852;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1806237168)) % 7)
				{
				case 6u:
					stringBuilder.Append(_003CModule_003E.smethod_2<string>(-1880292434));
					num = -2126091327;
					continue;
				case 5u:
					stringBuilder.Append(_003CModule_003E.smethod_2<string>(1779300031));
					num = -2059755397;
					continue;
				case 3u:
				{
					int num3;
					int num4;
					if (PrintMembers(stringBuilder))
					{
						num3 = 1777016420;
						num4 = 1777016420;
					}
					else
					{
						num3 = 1939767574;
						num4 = 1939767574;
					}
					num = num3 ^ (int)(num2 * 1704893803);
					continue;
				}
				case 1u:
					stringBuilder.Append('}');
					num = -397383834;
					continue;
				case 0u:
					stringBuilder.Append(' ');
					num = (int)(num2 * 1027921550) ^ -410327783;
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
			int num = 1326390019;
			while (true)
			{
				switch ((uint)(num ^ 0x59848B72) % 7u)
				{
				case 5u:
					builder.Append(Health.ToString());
					builder.Append(_003CModule_003E.smethod_4<string>(1715480463));
					num = 1145905481;
					continue;
				case 3u:
					builder.Append(_003CModule_003E.smethod_4<string>(758927959));
					num = 720954455;
					continue;
				case 2u:
					builder.Append(_003CModule_003E.smethod_2<string>(1775044157));
					num = 1230164907;
					continue;
				case 1u:
					builder.Append((object?)Detail);
					builder.Append(_003CModule_003E.smethod_6<string>(1503184024));
					builder.Append(PubgListed.ToString());
					num = 891912821;
					continue;
				case 0u:
					builder.Append(_003CModule_003E.smethod_6<string>(-370521935));
					builder.Append(PubgFilesPresent.ToString());
					num = 439197695;
					continue;
				case 6u:
					break;
				default:
					builder.Append(LastGoodCopy.ToString());
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(AppListReport? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = 239429626;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x53990778)) % 10)
					{
					case 9u:
					{
						int num13;
						int num14;
						if (!EqualityComparer<bool>.Default.Equals(PubgFilesPresent__BackingField, other.PubgFilesPresent__BackingField))
						{
							num13 = -1842636641;
							num14 = -1842636641;
						}
						else
						{
							num13 = -109332832;
							num14 = -109332832;
						}
						num = num13 ^ (int)(num2 * 2056358839);
						continue;
					}
					case 8u:
					{
						int num5;
						int num6;
						if (!EqualityComparer<string>.Default.Equals(Detail__BackingField, other.Detail__BackingField))
						{
							num5 = -669691258;
							num6 = -669691258;
						}
						else
						{
							num5 = -517508338;
							num6 = -517508338;
						}
						num = num5 ^ ((int)num2 * -601368435);
						continue;
					}
					case 7u:
					{
						int num9;
						int num10;
						if (!EqualityComparer<AppListHealth>.Default.Equals(Health__BackingField, other.Health__BackingField))
						{
							num9 = 785020444;
							num10 = 785020444;
						}
						else
						{
							num9 = 2054466498;
							num10 = 2054466498;
						}
						num = num9 ^ (int)(num2 * 1507854638);
						continue;
					}
					case 4u:
					{
						int num7;
						int num8;
						if ((object)other == null)
						{
							num7 = 1396513952;
							num8 = 1396513952;
						}
						else
						{
							num7 = 663740769;
							num8 = 663740769;
						}
						num = num7 ^ (int)(num2 * 333834263);
						continue;
					}
					case 3u:
					{
						int num11;
						int num12;
						if (!(EqualityContract == other.EqualityContract))
						{
							num11 = 1366247474;
							num12 = 1366247474;
						}
						else
						{
							num11 = 1805776795;
							num12 = 1805776795;
						}
						num = num11 ^ ((int)num2 * -946337116);
						continue;
					}
					case 0u:
					{
						int num3;
						int num4;
						if (EqualityComparer<bool>.Default.Equals(PubgListed__BackingField, other.PubgListed__BackingField))
						{
							num3 = 1460127751;
							num4 = 1460127751;
						}
						else
						{
							num3 = 1980757638;
							num4 = 1980757638;
						}
						num = num3 ^ (int)(num2 * 990343996);
						continue;
					}
					case 5u:
						break;
					case 1u:
						return EqualityComparer<DateTime?>.Default.Equals(LastGoodCopy__BackingField, other.LastGoodCopy__BackingField);
					case 6u:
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
	private AppListReport(AppListReport original)
	{
		while (true)
		{
			int num = -1236189952;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -302948771)) % 4)
				{
				case 1u:
					Health__BackingField = original.Health__BackingField;
					Detail__BackingField = original.Detail__BackingField;
					PubgListed__BackingField = original.PubgListed__BackingField;
					num = ((int)num2 * -2143100327) ^ 0x5B524514;
					continue;
				case 0u:
					PubgFilesPresent__BackingField = original.PubgFilesPresent__BackingField;
					LastGoodCopy__BackingField = original.LastGoodCopy__BackingField;
					num = (int)((num2 * 1077866652) ^ 0x3017BB0A);
					continue;
				default:
					return;
				case 2u:
					break;
				case 3u:
					return;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public void Deconstruct(out AppListHealth Health, out string Detail, out bool PubgListed, out bool PubgFilesPresent, out DateTime? LastGoodCopy)
	{
		Health = this.Health;
		Detail = this.Detail;
		while (true)
		{
			int num = -2016104230;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1501785633)) % 4)
				{
				case 3u:
					PubgFilesPresent = this.PubgFilesPresent;
					num = (int)(num2 * 376695289) ^ -1712044020;
					continue;
				case 1u:
					PubgListed = this.PubgListed;
					num = ((int)num2 * -600944422) ^ -581476374;
					continue;
				case 2u:
					break;
				default:
					LastGoodCopy = this.LastGoodCopy;
					return;
				}
				break;
			}
		}
	}
}
