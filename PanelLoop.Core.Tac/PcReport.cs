using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record PcReport(List<PcItem> Items, bool RestartPending, bool CustomWindows)
{
	public string FixAllWarning
	{
		[CompilerGenerated]
		get
		{
			return FixAllWarning__BackingField;
		}
		[CompilerGenerated]
		init
		{
			FixAllWarning__BackingField = value;
		}
	} = "";

	public PcEngine? Engine
	{
		[CompilerGenerated]
		get
		{
			return Engine__BackingField;
		}
		[CompilerGenerated]
		init
		{
			Engine__BackingField = value;
		}
	}

	public bool Ready => Items.All((PcItem i) => i.Ready);

	public IEnumerable<PcItem> Fixable => Items.Where((PcItem i) => i.State == PcState.Problem && i.Fix != null);

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_003CModule_003E.smethod_5<string>(-313188615));
		stringBuilder.Append(_003CModule_003E.smethod_4<string>(416730445));
		while (true)
		{
			int num = -166241640;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -574833462)) % 5)
				{
				case 2u:
					stringBuilder.Append('}');
					num = -407809084;
					continue;
				case 1u:
				{
					int num3;
					int num4;
					if (!PrintMembers(stringBuilder))
					{
						num3 = -1305807627;
						num4 = -1305807627;
					}
					else
					{
						num3 = -2048492024;
						num4 = -2048492024;
					}
					num = num3 ^ (int)(num2 * 2131794232);
					continue;
				}
				case 0u:
					stringBuilder.Append(' ');
					num = ((int)num2 * -373930427) ^ 0x3DF9897F;
					continue;
				case 3u:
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
			int num = 1260702405;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x669395D0)) % 12)
				{
				case 11u:
					builder.Append(Items);
					builder.Append(_003CModule_003E.smethod_2<string>(-2132407051));
					builder.Append(RestartPending.ToString());
					num = 1412974015;
					continue;
				case 10u:
					builder.Append(Engine);
					num = ((int)num2 * -1892867422) ^ -1375386186;
					continue;
				case 9u:
					builder.Append(_003CModule_003E.smethod_2<string>(-1239505270));
					num = 2127167490;
					continue;
				case 8u:
					builder.Append(Fixable);
					num = (int)(num2 * 1442920193) ^ -1788315072;
					continue;
				case 7u:
					builder.Append((object?)FixAllWarning);
					num = (int)((num2 * 1648454481) ^ 0x20E1FDB2);
					continue;
				case 5u:
					builder.Append(_003CModule_003E.smethod_4<string>(-1203936622));
					num = 804418771;
					continue;
				case 4u:
					builder.Append(_003CModule_003E.smethod_3<string>(1746301730));
					num = 1097734123;
					continue;
				case 3u:
					builder.Append(_003CModule_003E.smethod_2<string>(883298835));
					num = 1987802485;
					continue;
				case 2u:
					builder.Append(_003CModule_003E.smethod_3<string>(392463933));
					builder.Append(Ready.ToString());
					builder.Append(_003CModule_003E.smethod_6<string>(154120474));
					num = 2072679208;
					continue;
				case 1u:
					builder.Append(CustomWindows.ToString());
					num = (int)(num2 * 1932530176) ^ -774406392;
					continue;
				case 6u:
					break;
				default:
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(PcReport? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = -1076914312;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -320193777)) % 10)
					{
					case 9u:
					{
						int num13;
						int num14;
						if (EqualityComparer<string>.Default.Equals(FixAllWarning__BackingField, other.FixAllWarning__BackingField))
						{
							num13 = 1523148758;
							num14 = 1523148758;
						}
						else
						{
							num13 = 604128921;
							num14 = 604128921;
						}
						num = num13 ^ (int)(num2 * 228952810);
						continue;
					}
					case 8u:
					{
						int num5;
						int num6;
						if (EqualityComparer<bool>.Default.Equals(RestartPending__BackingField, other.RestartPending__BackingField))
						{
							num5 = 109254355;
							num6 = 109254355;
						}
						else
						{
							num5 = 1108322079;
							num6 = 1108322079;
						}
						num = num5 ^ (int)(num2 * 1501583961);
						continue;
					}
					case 5u:
					{
						int num9;
						int num10;
						if (EqualityComparer<List<PcItem>>.Default.Equals(Items__BackingField, other.Items__BackingField))
						{
							num9 = 341400485;
							num10 = 341400485;
						}
						else
						{
							num9 = 2031100021;
							num10 = 2031100021;
						}
						num = num9 ^ ((int)num2 * -1703408302);
						continue;
					}
					case 3u:
					{
						int num7;
						int num8;
						if (EqualityContract == other.EqualityContract)
						{
							num7 = 1701618664;
							num8 = 1701618664;
						}
						else
						{
							num7 = 778772993;
							num8 = 778772993;
						}
						num = num7 ^ (int)(num2 * 385565482);
						continue;
					}
					case 2u:
					{
						int num11;
						int num12;
						if (EqualityComparer<bool>.Default.Equals(CustomWindows__BackingField, other.CustomWindows__BackingField))
						{
							num11 = -200315012;
							num12 = -200315012;
						}
						else
						{
							num11 = -350579049;
							num12 = -350579049;
						}
						num = num11 ^ ((int)num2 * -1603645908);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if ((object)other != null)
						{
							num3 = -1278346201;
							num4 = -1278346201;
						}
						else
						{
							num3 = -2087478712;
							num4 = -2087478712;
						}
						num = num3 ^ ((int)num2 * -1918536631);
						continue;
					}
					case 4u:
						break;
					case 0u:
						return false;
					case 7u:
						return EqualityComparer<PcEngine>.Default.Equals(Engine__BackingField, other.Engine__BackingField);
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
	private PcReport(PcReport original)
	{
		while (true)
		{
			int num = -1857860827;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -309422860)) % 6)
				{
				case 5u:
					Items__BackingField = original.Items__BackingField;
					RestartPending__BackingField = original.RestartPending__BackingField;
					num = ((int)num2 * -2083174843) ^ -1283761829;
					continue;
				case 2u:
					Engine__BackingField = original.Engine__BackingField;
					num = (int)(num2 * 1160286039) ^ -2126489569;
					continue;
				case 1u:
					FixAllWarning__BackingField = original.FixAllWarning__BackingField;
					num = (int)(num2 * 502974306) ^ -1230494432;
					continue;
				case 0u:
					CustomWindows__BackingField = original.CustomWindows__BackingField;
					num = (int)((num2 * 1317362077) ^ 0x36916EE9);
					continue;
				default:
					return;
				case 4u:
					break;
				case 3u:
					return;
				}
				break;
			}
		}
	}
}
