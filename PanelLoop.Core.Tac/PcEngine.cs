using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace PanelLoop.Core.Tac;

public sealed record PcEngine(TacEngineChoice Choice, bool HyperVOn, bool RestartPending, IReadOnlyDictionary<string, string> Text)
{
	public string T(string key)
	{
		if (!Text.TryGetValue(key, out string value))
		{
			return "";
		}
		return value;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (true)
		{
			int num = 1735998533;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x52380D6A)) % 6)
				{
				case 5u:
					stringBuilder.Append(' ');
					num = (int)((num2 * 806014440) ^ 0x441B4082);
					continue;
				case 4u:
				{
					int num3;
					int num4;
					if (!PrintMembers(stringBuilder))
					{
						num3 = -1906736892;
						num4 = -1906736892;
					}
					else
					{
						num3 = -916223021;
						num4 = -916223021;
					}
					num = num3 ^ (int)(num2 * 668333783);
					continue;
				}
				case 2u:
					stringBuilder.Append(_003CModule_003E.smethod_2<string>(1779300031));
					num = 831752760;
					continue;
				case 1u:
					stringBuilder.Append(_003CModule_003E.smethod_2<string>(245796067));
					num = 2132155584;
					continue;
				case 3u:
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
		builder.Append(_003CModule_003E.smethod_4<string>(-231409802));
		while (true)
		{
			int num = -1915991616;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1776627147)) % 5)
				{
				case 4u:
					builder.Append(_003CModule_003E.smethod_2<string>(-2132407051));
					builder.Append(RestartPending.ToString());
					builder.Append(_003CModule_003E.smethod_3<string>(1342511960));
					builder.Append(Text);
					num = -110977890;
					continue;
				case 3u:
					builder.Append(HyperVOn.ToString());
					num = ((int)num2 * -1477596618) ^ 0x1AEEC67A;
					continue;
				case 1u:
					builder.Append(Choice.ToString());
					builder.Append(_003CModule_003E.smethod_5<string>(1202710658));
					num = -86899185;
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
	public bool Equals(PcEngine? other)
	{
		if ((object)this != other)
		{
			while (true)
			{
				int num = 1046578472;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x5AEBED39)) % 9)
					{
					case 6u:
					{
						int num5;
						int num6;
						if (!(EqualityContract == other.EqualityContract))
						{
							num5 = -173841155;
							num6 = -173841155;
						}
						else
						{
							num5 = -2092321234;
							num6 = -2092321234;
						}
						num = num5 ^ ((int)num2 * -1560111388);
						continue;
					}
					case 5u:
					{
						int num9;
						int num10;
						if ((object)other != null)
						{
							num9 = 1339457850;
							num10 = 1339457850;
						}
						else
						{
							num9 = 1215777161;
							num10 = 1215777161;
						}
						num = num9 ^ (int)(num2 * 1196590456);
						continue;
					}
					case 4u:
					{
						int num7;
						int num8;
						if (!EqualityComparer<bool>.Default.Equals(RestartPending__BackingField, other.RestartPending__BackingField))
						{
							num7 = -624469847;
							num8 = -624469847;
						}
						else
						{
							num7 = -87344652;
							num8 = -87344652;
						}
						num = num7 ^ ((int)num2 * -2138885858);
						continue;
					}
					case 3u:
					{
						int num11;
						int num12;
						if (EqualityComparer<bool>.Default.Equals(HyperVOn__BackingField, other.HyperVOn__BackingField))
						{
							num11 = 1102203093;
							num12 = 1102203093;
						}
						else
						{
							num11 = 700561609;
							num12 = 700561609;
						}
						num = num11 ^ ((int)num2 * -362673773);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if (EqualityComparer<TacEngineChoice>.Default.Equals(Choice__BackingField, other.Choice__BackingField))
						{
							num3 = -219162013;
							num4 = -219162013;
						}
						else
						{
							num3 = -908694461;
							num4 = -908694461;
						}
						num = num3 ^ ((int)num2 * -1748681290);
						continue;
					}
					case 8u:
						break;
					case 0u:
						return false;
					case 2u:
						return EqualityComparer<IReadOnlyDictionary<string, string>>.Default.Equals(Text__BackingField, other.Text__BackingField);
					default:
						goto end_IL_0149;
					}
					break;
				}
				continue;
				end_IL_0149:
				break;
			}
		}
		return true;
	}

	[CompilerGenerated]
	public void Deconstruct(out TacEngineChoice Choice, out bool HyperVOn, out bool RestartPending, out IReadOnlyDictionary<string, string> Text)
	{
		Choice = this.Choice;
		HyperVOn = this.HyperVOn;
		while (true)
		{
			int num = 435042111;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x3352A44D)) % 3)
				{
				case 2u:
					goto IL_0012;
				case 0u:
					break;
				default:
					Text = this.Text;
					return;
				}
				break;
				IL_0012:
				RestartPending = this.RestartPending;
				num = ((int)num2 * -900831486) ^ 0x73C102F3;
			}
		}
	}
}
