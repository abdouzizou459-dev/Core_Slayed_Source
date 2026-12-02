using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record CleanItem(string Path, string Action, int Files, long Bytes, string? Refused = null)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (true)
		{
			int num = 1206895303;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7FCFAFF2)) % 6)
				{
				case 4u:
					stringBuilder.Append(_003CModule_003E.smethod_3<string>(-60188744));
					num = 619708690;
					continue;
				case 3u:
					stringBuilder.Append(' ');
					num = ((int)num2 * -1923282398) ^ -647263713;
					continue;
				case 1u:
					stringBuilder.Append(_003CModule_003E.smethod_5<string>(2107975784));
					num = 397868022;
					continue;
				case 0u:
				{
					int num3;
					int num4;
					if (!PrintMembers(stringBuilder))
					{
						num3 = -2131699659;
						num4 = -2131699659;
					}
					else
					{
						num3 = -562545465;
						num4 = -562545465;
					}
					num = num3 ^ ((int)num2 * -1038587683);
					continue;
				}
				case 2u:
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
		builder.Append(_003CModule_003E.smethod_5<string>(1735098868));
		while (true)
		{
			int num = -1528175200;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1361825239)) % 5)
				{
				case 4u:
					builder.Append((object?)Action);
					num = (int)((num2 * 78890007) ^ 0x7EB5DFA8);
					continue;
				case 3u:
					builder.Append((object?)Path);
					builder.Append(_003CModule_003E.smethod_5<string>(1455441181));
					num = -194767395;
					continue;
				case 1u:
					builder.Append(_003CModule_003E.smethod_2<string>(-586135465));
					num = -1311417633;
					continue;
				case 0u:
					break;
				default:
					builder.Append(Files.ToString());
					builder.Append(_003CModule_003E.smethod_2<string>(-1438976405));
					builder.Append(Bytes.ToString());
					builder.Append(_003CModule_003E.smethod_5<string>(-975141535));
					builder.Append((object?)Refused);
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(CleanItem? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = -1600536891;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -326619576)) % 10)
					{
					case 9u:
					{
						int num13;
						int num14;
						if (!(EqualityContract == other.EqualityContract))
						{
							num13 = -1237102242;
							num14 = -1237102242;
						}
						else
						{
							num13 = -1157061463;
							num14 = -1157061463;
						}
						num = num13 ^ ((int)num2 * -702200797);
						continue;
					}
					case 8u:
					{
						int num5;
						int num6;
						if (EqualityComparer<string>.Default.Equals(Path__BackingField, other.Path__BackingField))
						{
							num5 = -761147094;
							num6 = -761147094;
						}
						else
						{
							num5 = -1453685549;
							num6 = -1453685549;
						}
						num = num5 ^ ((int)num2 * -1010725801);
						continue;
					}
					case 7u:
					{
						int num9;
						int num10;
						if (!EqualityComparer<long>.Default.Equals(Bytes__BackingField, other.Bytes__BackingField))
						{
							num9 = -182353072;
							num10 = -182353072;
						}
						else
						{
							num9 = -2011179664;
							num10 = -2011179664;
						}
						num = num9 ^ (int)(num2 * 1942716273);
						continue;
					}
					case 4u:
					{
						int num7;
						int num8;
						if (EqualityComparer<string>.Default.Equals(Action__BackingField, other.Action__BackingField))
						{
							num7 = -1409313772;
							num8 = -1409313772;
						}
						else
						{
							num7 = -1603260791;
							num8 = -1603260791;
						}
						num = num7 ^ (int)(num2 * 113905612);
						continue;
					}
					case 3u:
					{
						int num11;
						int num12;
						if ((object)other != null)
						{
							num11 = -135763146;
							num12 = -135763146;
						}
						else
						{
							num11 = -241197110;
							num12 = -241197110;
						}
						num = num11 ^ ((int)num2 * -136529);
						continue;
					}
					case 0u:
					{
						int num3;
						int num4;
						if (EqualityComparer<int>.Default.Equals(Files__BackingField, other.Files__BackingField))
						{
							num3 = 1322279789;
							num4 = 1322279789;
						}
						else
						{
							num3 = 49484933;
							num4 = 49484933;
						}
						num = num3 ^ ((int)num2 * -1333489771);
						continue;
					}
					case 6u:
						break;
					case 1u:
						return false;
					case 5u:
						return EqualityComparer<string>.Default.Equals(Refused__BackingField, other.Refused__BackingField);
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
	private CleanItem(CleanItem original)
	{
		while (true)
		{
			int num = -1995479754;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -758202398)) % 5)
				{
				case 4u:
					Path__BackingField = original.Path__BackingField;
					num = ((int)num2 * -1811410992) ^ -324758536;
					continue;
				case 2u:
					Bytes__BackingField = original.Bytes__BackingField;
					num = (int)(num2 * 719594089) ^ -612556866;
					continue;
				case 1u:
					Action__BackingField = original.Action__BackingField;
					Files__BackingField = original.Files__BackingField;
					num = (int)(num2 * 1176505003) ^ -1845836214;
					continue;
				case 0u:
					break;
				default:
					Refused__BackingField = original.Refused__BackingField;
					return;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public void Deconstruct(out string Path, out string Action, out int Files, out long Bytes, out string? Refused)
	{
		Path = this.Path;
		while (true)
		{
			int num = 2013900651;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x3AAE7372)) % 3)
				{
				case 1u:
					goto IL_000a;
				case 2u:
					break;
				default:
					Files = this.Files;
					Bytes = this.Bytes;
					Refused = this.Refused;
					return;
				}
				break;
				IL_000a:
				Action = this.Action;
				num = (int)((num2 * 367078208) ^ 0x26442B9);
			}
		}
	}
}
