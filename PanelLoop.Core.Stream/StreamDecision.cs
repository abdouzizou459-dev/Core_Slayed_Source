using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Stream;

public readonly record struct StreamDecision(StreamAction Action, PxRect Target, StreamState State, string Note)
{
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (true)
		{
			int num = -1420909491;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -2064790404)) % 5)
				{
				case 4u:
				{
					stringBuilder.Append(_003CModule_003E.smethod_4<string>(416730445));
					int num3;
					if (!PrintMembers(stringBuilder))
					{
						num = -604643101;
						num3 = -604643101;
					}
					else
					{
						num = -1183144720;
						num3 = -1183144720;
					}
					continue;
				}
				case 3u:
					stringBuilder.Append(_003CModule_003E.smethod_2<string>(-1876036560));
					num = -892176445;
					continue;
				case 1u:
					stringBuilder.Append(' ');
					num = ((int)num2 * -395619530) ^ 0x7CAC916B;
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
		builder.Append(_003CModule_003E.smethod_2<string>(1352879561));
		builder.Append(Action.ToString());
		while (true)
		{
			int num = -419914919;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1533421035)) % 8)
				{
				case 6u:
					builder.Append(Target.ToString());
					num = ((int)num2 * -525440242) ^ 0x65A14ABB;
					continue;
				case 5u:
					builder.Append(_003CModule_003E.smethod_6<string>(-1661476628));
					num = -892555332;
					continue;
				case 4u:
					builder.Append(_003CModule_003E.smethod_3<string>(1138771254));
					num = -439246037;
					continue;
				case 3u:
					builder.Append(State.ToString());
					num = (int)((num2 * 853459125) ^ 0x5A22187);
					continue;
				case 2u:
					builder.Append(_003CModule_003E.smethod_4<string>(-40350909));
					num = -669301186;
					continue;
				case 1u:
					builder.Append((object?)Note);
					num = (int)((num2 * 1387699371) ^ 0xD1EF096);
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
	public bool Equals(StreamDecision other)
	{
		if (EqualityComparer<StreamAction>.Default.Equals(Action__BackingField, other.Action__BackingField))
		{
			while (true)
			{
				int num = -19911522;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -449926295)) % 5)
					{
					case 4u:
					{
						int num5;
						int num6;
						if (EqualityComparer<StreamState>.Default.Equals(State__BackingField, other.State__BackingField))
						{
							num5 = 1022894948;
							num6 = 1022894948;
						}
						else
						{
							num5 = 278082037;
							num6 = 278082037;
						}
						num = num5 ^ (int)(num2 * 396757583);
						continue;
					}
					case 3u:
					{
						int num3;
						int num4;
						if (EqualityComparer<PxRect>.Default.Equals(Target__BackingField, other.Target__BackingField))
						{
							num3 = 1024538322;
							num4 = 1024538322;
						}
						else
						{
							num3 = 185693686;
							num4 = 185693686;
						}
						num = num3 ^ (int)(num2 * 67774409);
						continue;
					}
					case 0u:
						break;
					case 2u:
						return EqualityComparer<string>.Default.Equals(Note__BackingField, other.Note__BackingField);
					default:
						goto end_IL_00b5;
					}
					break;
				}
				continue;
				end_IL_00b5:
				break;
			}
		}
		return false;
	}

	[CompilerGenerated]
	public void Deconstruct(out StreamAction Action, out PxRect Target, out StreamState State, out string Note)
	{
		Action = this.Action;
		Target = this.Target;
		State = this.State;
		while (true)
		{
			int num = -700037603;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -812334230)) % 3)
				{
				case 1u:
					goto IL_001e;
				default:
					return;
				case 0u:
					break;
				case 2u:
					return;
				}
				break;
				IL_001e:
				Note = this.Note;
				num = ((int)num2 * -466026370) ^ -390533671;
			}
		}
	}
}
