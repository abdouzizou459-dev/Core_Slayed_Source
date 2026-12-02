using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record FastNetworkHealth(int WatchdogEvents, int AffectedSessions, DateTime? Latest)
{
	public bool Affected => WatchdogEvents > 0;

	public static FastNetworkHealth Clear { get; } = new FastNetworkHealth(0, 0, null);

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(_003CModule_003E.smethod_3<string>(534503828));
		stringBuilder.Append(_003CModule_003E.smethod_3<string>(-60188744));
		while (true)
		{
			int num = -1215961420;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -637546754)) % 5)
				{
				case 4u:
					stringBuilder.Append('}');
					num = -2138328000;
					continue;
				case 3u:
					stringBuilder.Append(' ');
					num = (int)(num2 * 393392311) ^ -1288622421;
					continue;
				case 1u:
				{
					int num3;
					int num4;
					if (PrintMembers(stringBuilder))
					{
						num3 = -311870333;
						num4 = -311870333;
					}
					else
					{
						num3 = -207582784;
						num4 = -207582784;
					}
					num = num3 ^ (int)(num2 * 1184990439);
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
		while (true)
		{
			int num = -1999722464;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1589728280)) % 7)
				{
				case 6u:
					builder.Append(WatchdogEvents.ToString());
					num = ((int)num2 * -153226951) ^ 0x4022F05C;
					continue;
				case 5u:
					builder.Append(_003CModule_003E.smethod_4<string>(948150227));
					num = -834155096;
					continue;
				case 3u:
					builder.Append(_003CModule_003E.smethod_4<string>(-687881534));
					builder.Append(Affected.ToString());
					num = -2092264127;
					continue;
				case 1u:
					builder.Append(_003CModule_003E.smethod_4<string>(-1903078963));
					builder.Append(AffectedSessions.ToString());
					num = -916855782;
					continue;
				case 0u:
					builder.Append(_003CModule_003E.smethod_4<string>(1212937926));
					builder.Append(Latest.ToString());
					num = -1552453278;
					continue;
				case 2u:
					break;
				default:
					return true;
				}
				break;
			}
		}
	}

	[CompilerGenerated]
	public bool Equals(FastNetworkHealth? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = -2091803370;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -2036314741)) % 8)
					{
					case 6u:
					{
						int num7;
						int num8;
						if (!EqualityComparer<int>.Default.Equals(WatchdogEvents__BackingField, other.WatchdogEvents__BackingField))
						{
							num7 = -1811882195;
							num8 = -1811882195;
						}
						else
						{
							num7 = -266818934;
							num8 = -266818934;
						}
						num = num7 ^ ((int)num2 * -6571925);
						continue;
					}
					case 5u:
					{
						int num5;
						int num6;
						if ((object)other != null)
						{
							num5 = -1495015612;
							num6 = -1495015612;
						}
						else
						{
							num5 = -21511190;
							num6 = -21511190;
						}
						num = num5 ^ (int)(num2 * 1949993785);
						continue;
					}
					case 3u:
					{
						int num9;
						int num10;
						if (!EqualityComparer<int>.Default.Equals(AffectedSessions__BackingField, other.AffectedSessions__BackingField))
						{
							num9 = -1565667097;
							num10 = -1565667097;
						}
						else
						{
							num9 = -1011730252;
							num10 = -1011730252;
						}
						num = num9 ^ ((int)num2 * -1211774680);
						continue;
					}
					case 2u:
					{
						int num3;
						int num4;
						if (EqualityContract == other.EqualityContract)
						{
							num3 = -1287135161;
							num4 = -1287135161;
						}
						else
						{
							num3 = -221076539;
							num4 = -221076539;
						}
						num = num3 ^ ((int)num2 * -1993114735);
						continue;
					}
					case 0u:
						break;
					case 4u:
						return false;
					case 7u:
						return EqualityComparer<DateTime?>.Default.Equals(Latest__BackingField, other.Latest__BackingField);
					default:
						goto end_IL_0108;
					}
					break;
				}
				continue;
				end_IL_0108:
				break;
			}
		}
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out int WatchdogEvents, out int AffectedSessions, out DateTime? Latest)
	{
		WatchdogEvents = this.WatchdogEvents;
		while (true)
		{
			int num = -1154523178;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -745567463)) % 3)
				{
				case 2u:
					goto IL_000a;
				default:
					return;
				case 0u:
					break;
				case 1u:
					return;
				}
				break;
				IL_000a:
				AffectedSessions = this.AffectedSessions;
				Latest = this.Latest;
				num = (int)((num2 * 424530764) ^ 0x5AFE06F0);
			}
		}
	}
}
