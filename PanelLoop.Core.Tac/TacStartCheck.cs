using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

namespace PanelLoop.Core.Tac;

public static class TacStartCheck
{
	public sealed record Look(bool PubgRunning, int? CoreStarts)
	{
		public bool CoreRestarted
		{
			get
			{
				int? coreStarts = CoreStarts;
				int num3 = default;
				while (true)
				{
					int num = -882012296;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -1878034889)) % 3)
						{
						case 1u:
							goto IL_0009;
						case 2u:
							break;
						default:
							return coreStarts > num3;
						}
						break;
						IL_0009:
						num3 = 1;
						num = (int)((num2 * 807560077) ^ 0x340E4657);
					}
				}
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			while (true)
			{
				int num = 832013733;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x5C027C3A)) % 5)
					{
					case 3u:
						stringBuilder.Append(' ');
						num = ((int)num2 * -1046050331) ^ -1619301013;
						continue;
					case 2u:
					{
						stringBuilder.Append(_003CModule_003E.smethod_3<string>(-60188744));
						int num3;
						if (PrintMembers(stringBuilder))
						{
							num = 1352337635;
							num3 = 1352337635;
						}
						else
						{
							num = 1576585846;
							num3 = 1576585846;
						}
						continue;
					}
					case 1u:
						stringBuilder.Append(_003CModule_003E.smethod_5<string>(-1098063521));
						num = 777156637;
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
				int num = 1038534331;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0xF6EC338)) % 5)
					{
					case 3u:
						builder.Append(PubgRunning.ToString());
						num = (int)((num2 * 1257716924) ^ 0x308C0431);
						continue;
					case 2u:
						builder.Append(_003CModule_003E.smethod_2<string>(-973050037));
						num = 555204249;
						continue;
					case 1u:
						builder.Append(_003CModule_003E.smethod_4<string>(-25009492));
						num = 1343401081;
						continue;
					case 4u:
						break;
					default:
						builder.Append(CoreStarts.ToString());
						builder.Append(_003CModule_003E.smethod_5<string>(766321059));
						builder.Append(CoreRestarted.ToString());
						return true;
					}
					break;
				}
			}
		}

		[CompilerGenerated]
		public bool Equals(Look? other)
		{
			if ((object)this != other)
			{
				while (true)
				{
					int num = 1638480334;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x570A746B)) % 7)
						{
						case 6u:
						{
							int num7;
							int num8;
							if ((object)other == null)
							{
								num7 = -960190706;
								num8 = -960190706;
							}
							else
							{
								num7 = -283529712;
								num8 = -283529712;
							}
							num = num7 ^ (int)(num2 * 1529482561);
							continue;
						}
						case 3u:
						{
							int num5;
							int num6;
							if (EqualityContract == other.EqualityContract)
							{
								num5 = 530729588;
								num6 = 530729588;
							}
							else
							{
								num5 = 1384320553;
								num6 = 1384320553;
							}
							num = num5 ^ ((int)num2 * -2106367281);
							continue;
						}
						case 0u:
						{
							int num3;
							int num4;
							if (!EqualityComparer<bool>.Default.Equals(PubgRunning__BackingField, other.PubgRunning__BackingField))
							{
								num3 = 782801371;
								num4 = 782801371;
							}
							else
							{
								num3 = 1369863152;
								num4 = 1369863152;
							}
							num = num3 ^ ((int)num2 * -988798224);
							continue;
						}
						case 2u:
							break;
						case 1u:
							return false;
						case 4u:
							return EqualityComparer<int?>.Default.Equals(CoreStarts__BackingField, other.CoreStarts__BackingField);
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
	}

	public static readonly TimeSpan GameDue = TimeSpan.FromSeconds(45.0);

	public static readonly TimeSpan LookAgain;

	internal static readonly string Command;

	internal static Look? Parse(string answer)
	{
		Match match = Regex.Match(answer ?? "", _003CModule_003E.smethod_3<string>(-244648289));
		if (!match.Success)
		{
			goto IL_002c;
		}
		goto IL_0083;
		IL_0074:
		int? num;
		int? coreStarts = num;
		int num2 = -592341715;
		goto IL_0049;
		IL_0073:
		int? num3 = default;
		num = num3;
		goto IL_0074;
		IL_002c:
		num2 = -798381142;
		goto IL_0049;
		IL_0049:
		while (true)
		{
			uint num4;
			switch ((num4 = (uint)(num2 ^ -1523800323)) % 6)
			{
			case 5u:
				break;
			case 3u:
				num3 = null;
				num2 = (int)((num4 * 414988538) ^ 0xA074823);
				continue;
			case 2u:
				goto IL_0073;
			case 4u:
				goto IL_0083;
			default:
				return new Look(Regex.IsMatch(match.Groups[2].Value, _003CModule_003E.smethod_6<string>(894966195)), coreStarts);
			case 1u:
				return null;
			}
			break;
		}
		goto IL_002c;
		IL_0083:
		if (int.TryParse(match.Groups[1].Value, out var result))
		{
			num = result;
			goto IL_0074;
		}
		num2 = -2068080716;
		goto IL_0049;
	}

	public static Look? Read(TacEnvironment env)
	{
		Look result2 = default;
		try
		{
			if (env.IsVmRunning())
			{
				goto IL_000b;
			}
			goto IL_0094;
			IL_000b:
			TacAdb tacAdb = new TacAdb(env);
			tacAdb.ConnectVerified((string _) =>
			{
			});
			TacAdb.Result result = tacAdb.Shell(Command);
			int num;
			if (result.Exit != 0)
			{
				num = -1000459310;
				goto IL_0071;
			}
			object obj = Parse(result.Output);
			goto IL_0066;
			IL_006e:
			obj = null;
			goto IL_0066;
			IL_0071:
			switch ((uint)(num ^ -1710803529) % 5u)
			{
			case 2u:
				break;
			case 0u:
				goto IL_006e;
			default:
				goto end_IL_0000;
			case 3u:
				goto IL_0094;
			case 1u:
				result2 = null;
				goto end_IL_0000;
			case 4u:
				goto end_IL_0000;
			}
			goto IL_000b;
			IL_0094:
			num = -712789850;
			goto IL_0071;
			IL_0066:
			result2 = (Look)obj;
			num = -1256460734;
			goto IL_0071;
			end_IL_0000:;
		}
		catch (TacException)
		{
			result2 = null;
		}
		return result2;
	}

	public static bool Broken(Look look)
	{
		return !look.PubgRunning;
	}

	public static string Describe(Look look)
	{
		string text = (look.PubgRunning ? _003CModule_003E.smethod_4<string>(1365913172) : _003CModule_003E.smethod_4<string>(1273740526));
		int? coreStarts = look.CoreStarts;
		string text2;
		if (coreStarts.HasValue)
		{
			int valueOrDefault = coreStarts.GetValueOrDefault();
			if (valueOrDefault <= 1)
			{
				text2 = _003CModule_003E.smethod_5<string>(-1764363648);
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(75, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-978739764));
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-1541241642));
				text2 = defaultInterpolatedStringHandler.ToStringAndClear();
			}
		}
		else
		{
			text2 = "";
		}
		return text + text2;
	}

	static TacStartCheck()
	{
		while (true)
		{
			int num = 599697148;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x327FAC20)) % 3)
				{
				case 2u:
					goto IL_0015;
				case 0u:
					break;
				default:
					Command = _003CModule_003E.smethod_6<string>(-436212370);
					return;
				}
				break;
				IL_0015:
				LookAgain = TimeSpan.FromSeconds(5.0);
				num = (int)((num2 * 1139079326) ^ 0x1513A27A);
			}
		}
	}
}
