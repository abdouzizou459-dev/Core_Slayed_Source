using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;

namespace PanelLoop.Core.Tac;

public static class TacLiteAndroid
{
	public enum Mode
	{
		None,
		On,
		Undo
	}

	internal static readonly string[] Packages = new string[2]
	{
		_003CModule_003E.smethod_3<string>(-396608787),
		_003CModule_003E.smethod_5<string>(-1617050053)
	};

	internal static string? FlagFileForTests;

	private static string FlagFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_5<string>(928004062), _003CModule_003E.smethod_6<string>(-278286150));

	private static string Flag => FlagFileForTests ?? FlagFile;

	public static Mode Current
	{
		get
		{
			Mode result = default;
			try
			{
				if (!File.Exists(Flag))
				{
					goto IL_0026;
				}
				goto IL_0050;
				IL_0026:
				int num = -507528011;
				goto IL_002b;
				IL_002b:
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1748105977)) % 5)
					{
					case 4u:
						result = Mode.None;
						num = (int)((num2 * 540735849) ^ 0x7065CD0B);
						continue;
					case 2u:
						break;
					case 3u:
						goto IL_0050;
					case 0u:
						goto end_IL_0000;
					default:
						goto IL_0074;
					}
					break;
				}
				goto IL_0026;
				IL_0050:
				if (!(File.ReadAllText(Flag).Trim() == _003CModule_003E.smethod_3<string>(-939818290)))
				{
					num = -1432492150;
					goto IL_002b;
				}
				int num3 = 1;
				goto IL_0078;
				IL_0074:
				num3 = 2;
				goto IL_0078;
				IL_0078:
				result = (Mode)num3;
				end_IL_0000:;
			}
			catch
			{
				result = Mode.None;
			}
			return result;
		}
	}

	public static bool On
	{
		get
		{
			return Current == Mode.On;
		}
		set
		{
			try
			{
				if (value != On)
				{
					Directory.CreateDirectory(Path.GetDirectoryName(Flag));
					File.WriteAllText(Flag, value ? _003CModule_003E.smethod_2<string>(-344290571) : _003CModule_003E.smethod_4<string>(-1020857128));
				}
			}
			catch
			{
			}
		}
	}

	internal static HashSet<string> ParseDisabled(string output)
	{
		return (from l in output.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			where l.StartsWith(_003CModule_003E.smethod_2<string>(-1524880382), StringComparison.Ordinal)
			select l.Substring(_003CModule_003E.smethod_2<string>(-1524880382).Length)).ToHashSet(StringComparer.Ordinal);
	}

	internal static List<string> Commands(Mode mode, ISet<string> disabled)
	{
		List<string> result = default;
		ISet<string> disabled2 = default;
		while (true)
		{
			int num = -1160031096;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1347441324)) % 10)
				{
				case 9u:
					result = (from p in Packages
						where !disabled2.Contains(p)
						select _003CModule_003E.smethod_5<string>(-1217245973) + p).ToList();
					num = -1891037857;
					continue;
				case 8u:
				{
					int num5;
					int num6;
					if (mode == Mode.Undo)
					{
						num5 = -1484812287;
						num6 = -1484812287;
					}
					else
					{
						num5 = -1172268661;
						num6 = -1172268661;
					}
					num = num5 ^ ((int)num2 * -8447504);
					continue;
				}
				case 6u:
					disabled2 = disabled;
					num = ((int)num2 * -851168556) ^ -2120104110;
					continue;
				case 5u:
					result = (from p in Packages.Where(disabled2.Contains)
						select _003CModule_003E.smethod_6<string>(-1920952284) + p).ToList();
					num = -882955602;
					continue;
				case 4u:
					result = new List<string>();
					num = -1891037857;
					continue;
				case 2u:
				{
					int num3;
					int num4;
					if (mode == Mode.On)
					{
						num3 = 1194974983;
						num4 = 1194974983;
					}
					else
					{
						num3 = 1520695592;
						num4 = 1520695592;
					}
					num = num3 ^ (int)(num2 * 473069444);
					continue;
				}
				case 1u:
					num = ((int)num2 * -1576621757) ^ -1851807371;
					continue;
				case 0u:
					num = (int)((num2 * 952705560) ^ 0x54ACFE2F);
					continue;
				case 7u:
					break;
				default:
					return result;
				}
				break;
			}
		}
	}

	public static void Apply(TacAdb adb)
	{
		Mode current = Current;
		if (current == Mode.None)
		{
			goto IL_001d;
		}
		goto IL_0071;
		IL_001d:
		int num = 818561865;
		goto IL_0047;
		IL_0047:
		int num5 = default;
		TacAdb.Result result = default;
		List<string> list = default;
		string output = default;
		string current2 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		while (true)
		{
			int num7;
			uint num2;
			switch ((num2 = (uint)(num ^ 0x6605D255)) % 6)
			{
			case 5u:
				num5 = 0;
				num = ((int)num2 * -1016830175) ^ 0x612981B6;
				continue;
			case 3u:
				break;
			case 0u:
			{
				HashSet<string> disabled = ParseDisabled(result.Output);
				list = Commands(current, disabled);
				num = ((int)num2 * -1450890714) ^ -704221188;
				continue;
			}
			case 1u:
				goto IL_0071;
			default:
			{
				using (List<string>.Enumerator enumerator = list.GetEnumerator())
				{
					while (true)
					{
						IL_01cc:
						int num3;
						int num4;
						if (!enumerator.MoveNext())
						{
							num3 = 1218767745;
							num4 = 1218767745;
						}
						else
						{
							num3 = 405078542;
							num4 = 405078542;
						}
						while (true)
						{
							switch ((num2 = (uint)(num3 ^ 0x6605D255)) % 8)
							{
							case 7u:
							{
								int num6;
								if (!output.Contains(_003CModule_003E.smethod_4<string>(-1971266858), StringComparison.Ordinal))
								{
									num3 = 2077146412;
									num6 = 2077146412;
								}
								else
								{
									num3 = 196907471;
									num6 = 196907471;
								}
								continue;
							}
							case 6u:
								output = adb.Shell(current2).Output;
								num3 = ((int)num2 * -438985982) ^ 0x5DC2222E;
								continue;
							case 5u:
								num3 = 405078542;
								continue;
							case 3u:
								current2 = enumerator.Current;
								num3 = 64174987;
								continue;
							case 1u:
								num5++;
								num3 = (int)(num2 * 480699694) ^ -427770061;
								continue;
							case 0u:
								TacLog.Write(_003CModule_003E.smethod_2<string>(899165872) + current2 + _003CModule_003E.smethod_4<string>(194340301) + output.Trim());
								num3 = 196907471;
								continue;
							default:
								goto end_IL_018b;
							case 2u:
								break;
							case 4u:
								goto end_IL_018b;
							}
							goto IL_01cc;
							continue;
							end_IL_018b:
							break;
						}
						break;
					}
				}
				if (list.Count > 0)
				{
					goto IL_02fd;
				}
				goto IL_033d;
			}
			case 4u:
				return;
				IL_033d:
				if (current == Mode.Undo)
				{
					num7 = 1437860052;
					goto IL_0302;
				}
				return;
				IL_0302:
				while (true)
				{
					switch ((num2 = (uint)(num7 ^ 0x6605D255)) % 10)
					{
					case 9u:
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-1672309551));
						defaultInterpolatedStringHandler.AppendFormatted(list.Count - num5);
						num7 = 1016296126;
						continue;
					case 8u:
						defaultInterpolatedStringHandler.AppendFormatted(list.Count);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-2024391475));
						num7 = 1379737764;
						continue;
					case 5u:
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(308503344));
						num7 = 1850785265;
						continue;
					case 4u:
						adb.TrySync(6000);
						num7 = ((int)num2 * -1589008242) ^ 0x12D2D19D;
						continue;
					case 3u:
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-1597005651));
						defaultInterpolatedStringHandler.AppendFormatted((current == Mode.On) ? _003CModule_003E.smethod_4<string>(-1071241841) : _003CModule_003E.smethod_3<string>(1306272661));
						num7 = 817049630;
						continue;
					case 2u:
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 3);
						num7 = (int)((num2 * 1792217170) ^ 0x5C6190E6);
						continue;
					case 1u:
						TacLog.Write(defaultInterpolatedStringHandler.ToStringAndClear());
						num7 = (int)(num2 * 323202902) ^ -316070623;
						continue;
					case 0u:
						break;
					case 6u:
						goto IL_033d;
					default:
						if (num5 == 0)
						{
							try
							{
								File.Delete(Flag);
								return;
							}
							catch
							{
								return;
							}
						}
						return;
					}
					break;
				}
				goto IL_02fd;
				IL_02fd:
				num7 = 1842617379;
				goto IL_0302;
			}
			break;
		}
		goto IL_001d;
		IL_0071:
		result = adb.Shell(_003CModule_003E.smethod_5<string>(1148252446), _003CModule_003E.smethod_2<string>(-672039442), _003CModule_003E.smethod_6<string>(-933161265), _003CModule_003E.smethod_5<string>(120305372));
		num = 751714967;
		goto IL_0047;
	}
}
