using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;

namespace PanelLoop.Core.Tac;

public static class TacSession
{
	private static readonly object Gate = new object();

	[CompilerGenerated]
	private static string FilePath__BackingField = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_6<string>(-214654431), _003CModule_003E.smethod_6<string>(-1837535272));

	private static readonly Regex QuitLine = new Regex(_003CModule_003E.smethod_5<string>(-1581064629), RegexOptions.Multiline | RegexOptions.CultureInvariant);

	public static string FilePath
	{
		[CompilerGenerated]
		get
		{
			return FilePath__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FilePath__BackingField = value;
		}
	}

	public static TacSessionState Read()
	{
		object gate = Gate;
		bool lockTaken = false;
		TacSessionState result = default;
		try
		{
			Monitor.Enter(gate, ref lockTaken);
			try
			{
				result = (File.Exists(FilePath__BackingField) ? (JsonSerializer.Deserialize<TacSessionState>(File.ReadAllText(FilePath__BackingField)) ?? new TacSessionState()) : new TacSessionState());
			}
			catch
			{
				while (true)
				{
					IL_0084:
					int num = 1800826113;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x4C885DA6)) % 3)
						{
						case 2u:
							goto IL_0045;
						default:
							goto end_IL_0067;
						case 0u:
							break;
						case 1u:
							goto end_IL_0067;
						}
						goto IL_0084;
						IL_0045:
						result = new TacSessionState
						{
							Dirty = true,
							Reason = _003CModule_003E.smethod_4<string>(-1719405365)
						};
						num = 2071433878;
						continue;
						end_IL_0067:
						break;
					}
					break;
				}
			}
		}
		finally
		{
			if (lockTaken)
			{
				while (true)
				{
					IL_00c2:
					int num3 = 219091889;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num3 ^ 0x4C885DA6)) % 3)
						{
						case 1u:
							goto IL_0092;
						default:
							goto end_IL_00a5;
						case 0u:
							break;
						case 2u:
							goto end_IL_00a5;
						}
						goto IL_00c2;
						IL_0092:
						Monitor.Exit(gate);
						num3 = ((int)num2 * -877771516) ^ -183684212;
						continue;
						end_IL_00a5:
						break;
					}
					break;
				}
			}
		}
		return result;
	}

	public static void MarkDirty(string reason)
	{
		object gate = Gate;
		bool lockTaken = false;
		try
		{
			Monitor.Enter(gate, ref lockTaken);
			TacSessionState tacSessionState = Read();
			if (!tacSessionState.Dirty)
			{
				goto IL_005b;
			}
			goto IL_0085;
			IL_005b:
			int num = 140920772;
			goto IL_0060;
			IL_0060:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x149A13DC)) % 5)
				{
				case 3u:
					tacSessionState.Dirty = true;
					tacSessionState.DirtySince = DateTime.Now;
					num = ((int)num2 * -1191132114) ^ -338737700;
					continue;
				case 2u:
					Write(tacSessionState);
					num = (int)(num2 * 849706620) ^ -822478601;
					continue;
				case 0u:
					break;
				default:
					return;
				case 4u:
					goto IL_0085;
				case 1u:
					return;
				}
				break;
			}
			goto IL_005b;
			IL_0085:
			tacSessionState.Reason = reason;
			num = 809764987;
			goto IL_0060;
		}
		finally
		{
			if (lockTaken)
			{
				while (true)
				{
					IL_00ca:
					int num3 = 257641172;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num3 ^ 0x149A13DC)) % 3)
						{
						case 2u:
							goto IL_009a;
						default:
							goto end_IL_00ad;
						case 0u:
							break;
						case 1u:
							goto end_IL_00ad;
						}
						goto IL_00ca;
						IL_009a:
						Monitor.Exit(gate);
						num3 = (int)(num2 * 262692304) ^ -2051713372;
						continue;
						end_IL_00ad:
						break;
					}
					break;
				}
			}
		}
	}

	public static void MarkClean(string note)
	{
		object gate = Gate;
		bool lockTaken = false;
		try
		{
			Monitor.Enter(gate, ref lockTaken);
			TacSessionState tacSessionState = Read();
			tacSessionState.Dirty = false;
			tacSessionState.DirtySince = null;
			tacSessionState.Reason = "";
			tacSessionState.LastClean = DateTime.Now;
			tacSessionState.LastCleanNote = note;
			Write(tacSessionState);
		}
		finally
		{
			if (lockTaken)
			{
				while (true)
				{
					IL_0089:
					int num = 1016241840;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x6AA5C7C1)) % 3)
						{
						case 1u:
							goto IL_0059;
						default:
							goto end_IL_006c;
						case 0u:
							break;
						case 2u:
							goto end_IL_006c;
						}
						goto IL_0089;
						IL_0059:
						Monitor.Exit(gate);
						num = ((int)num2 * -1036782898) ^ 0x3881275D;
						continue;
						end_IL_006c:
						break;
					}
					break;
				}
			}
		}
	}

	public static bool NoteObservedStop(TacEnvironment env)
	{
		TacSessionState tacSessionState = Read();
		if (!tacSessionState.Dirty)
		{
			goto IL_0074;
		}
		goto IL_0247;
		IL_0074:
		int num = 174187973;
		goto IL_01dd;
		IL_01dd:
		DateTime? dateTime = default;
		DateTime? dateTime4 = default;
		DateTime? dirtySince = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		DateTime dateTime3 = default;
		DateTime dateTime2 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x4D63894C)) % 18)
			{
			case 17u:
				dateTime = dateTime4;
				num = ((int)num2 * -1784594583) ^ -1084059173;
				continue;
			case 16u:
				dateTime = dateTime4;
				dirtySince = tacSessionState.DirtySince;
				num = (int)(num2 * 1220121370) ^ -1097721028;
				continue;
			case 14u:
				MarkClean(defaultInterpolatedStringHandler.ToStringAndClear());
				num = ((int)num2 * -700776400) ^ 0x5F3DBF7B;
				continue;
			case 13u:
				break;
			case 12u:
				dateTime3 = dirtySince.Value;
				dateTime2 = dateTime3.AddSeconds(-5.0);
				num = (int)((num2 * 16485755) ^ 0x63BBB729);
				continue;
			case 11u:
				dateTime2 = dateTime3.AddMinutes(-3.0);
				num = ((int)num2 * -1915664089) ^ -2009478636;
				continue;
			case 9u:
				goto IL_00cf;
			case 3u:
			case 5u:
				goto IL_0104;
			case 8u:
				num = 1923147915;
				continue;
			case 6u:
				dateTime3 = DateTime.Now;
				num = ((int)num2 * -1341050927) ^ -998892485;
				continue;
			case 4u:
				defaultInterpolatedStringHandler.AppendFormatted(dateTime4, _003CModule_003E.smethod_4<string>(939530170));
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1377405220));
				num = 1632430776;
				continue;
			case 2u:
			{
				dateTime = tacSessionState.DirtySince;
				int num3;
				int num4;
				if (dateTime.HasValue)
				{
					num3 = 764939414;
					num4 = 764939414;
				}
				else
				{
					num3 = 1658400820;
					num4 = 1658400820;
				}
				num = num3 ^ (int)(num2 * 1128311460);
				continue;
			}
			case 1u:
				if (dateTime.HasValue)
				{
					if (!(dateTime.GetValueOrDefault() < dateTime2))
					{
						goto case 8u;
					}
					goto case 0u;
				}
				num = ((int)num2 * -1373142340) ^ -301900378;
				continue;
			case 10u:
				goto IL_0247;
			default:
				return true;
			case 0u:
				return false;
			case 15u:
				return true;
			}
			break;
			IL_00cf:
			if (!dateTime.HasValue)
			{
				num = ((int)num2 * -192247835) ^ -1314783006;
				continue;
			}
			if (dateTime.GetValueOrDefault() < dateTime2)
			{
				num = 645178052;
				continue;
			}
			goto IL_0104;
			IL_0104:
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(69, 1);
			defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(1950100518));
			num = 1463575818;
		}
		goto IL_0074;
		IL_0247:
		dateTime4 = LastNormalQuit(env.EmulatorLog);
		int num5;
		if (dateTime4.HasValue)
		{
			num = 1207310608;
			num5 = 1207310608;
		}
		else
		{
			num = 645178052;
			num5 = 645178052;
		}
		goto IL_01dd;
	}

	public static DateTime? LastNormalQuit(string emulatorLog)
	{
		try
		{
			FileStream fileStream = new FileStream(emulatorLog, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			try
			{
				if (fileStream.Length > 262144L)
				{
					while (true)
					{
						int num = -2097027840;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ -1686407639)) % 3)
							{
							case 1u:
								fileStream.Seek(-262144L, SeekOrigin.End);
								num = (int)((num2 * 216642307) ^ 0x36047);
								continue;
							case 0u:
								break;
							default:
								goto end_IL_005a;
							}
							break;
						}
						continue;
						end_IL_005a:
						break;
					}
				}
				StreamReader streamReader = new StreamReader(fileStream);
				try
				{
					return ParseNormalQuit(streamReader.ReadToEnd(), DateTime.Now);
				}
				finally
				{
					if (streamReader != null)
					{
						while (true)
						{
							IL_00b5:
							int num3 = -1561792682;
							while (true)
							{
								uint num2;
								switch ((num2 = (uint)(num3 ^ -1686407639)) % 3)
								{
								case 1u:
									goto IL_0083;
								default:
									goto end_IL_0097;
								case 0u:
									break;
								case 2u:
									goto end_IL_0097;
								}
								goto IL_00b5;
								IL_0083:
								((IDisposable)streamReader).Dispose();
								num3 = ((int)num2 * -1629120128) ^ 0xC800B1;
								continue;
								end_IL_0097:
								break;
							}
							break;
						}
					}
				}
			}
			finally
			{
				if (fileStream != null)
				{
					while (true)
					{
						IL_00f4:
						int num4 = -1002611075;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num4 ^ -1686407639)) % 3)
							{
							case 1u:
								goto IL_00c2;
							default:
								goto end_IL_00d6;
							case 2u:
								break;
							case 0u:
								goto end_IL_00d6;
							}
							goto IL_00f4;
							IL_00c2:
							((IDisposable)fileStream).Dispose();
							num4 = ((int)num2 * -1842404954) ^ -479113366;
							continue;
							end_IL_00d6:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
			return null;
		}
	}

	public static DateTime? ParseNormalQuit(string logText, DateTime now)
	{
		Match match = null;
		IEnumerator enumerator = QuitLine.Matches(logText).GetEnumerator();
		try
		{
			while (true)
			{
				IL_0069:
				int num;
				int num2;
				if (enumerator.MoveNext())
				{
					num = -1942509989;
					num2 = -1942509989;
				}
				else
				{
					num = -1823366799;
					num2 = -1823366799;
				}
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num ^ -1298579720)) % 4)
					{
					case 3u:
						match = (Match)enumerator.Current;
						num = -219372608;
						continue;
					case 2u:
						num = -1942509989;
						continue;
					default:
						goto end_IL_003b;
					case 0u:
						break;
					case 1u:
						goto end_IL_003b;
					}
					goto IL_0069;
					continue;
					end_IL_003b:
					break;
				}
				break;
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			while (true)
			{
				IL_00d9:
				int num4 = -116804946;
				while (true)
				{
					uint num3;
					switch ((num3 = (uint)(num4 ^ -1298579720)) % 4)
					{
					case 3u:
						disposable.Dispose();
						num4 = (int)(num3 * 30049205) ^ -1784373914;
						continue;
					case 2u:
					{
						int num5;
						int num6;
						if (disposable != null)
						{
							num5 = -2044259249;
							num6 = -2044259249;
						}
						else
						{
							num5 = -1855547571;
							num6 = -1855547571;
						}
						num4 = num5 ^ (int)(num3 * 1158253470);
						continue;
					}
					default:
						goto end_IL_00b7;
					case 0u:
						break;
					case 1u:
						goto end_IL_00b7;
					}
					goto IL_00d9;
					continue;
					end_IL_00b7:
					break;
				}
				break;
			}
		}
		if (match == null)
		{
			goto IL_015d;
		}
		goto IL_0194;
		IL_0194:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
		defaultInterpolatedStringHandler.AppendFormatted(now.Year);
		defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(605952713));
		defaultInterpolatedStringHandler.AppendFormatted(match.Groups[_003CModule_003E.smethod_5<string>(-1867605078)].Value);
		int num7 = -1193648796;
		goto IL_0162;
		IL_015d:
		num7 = -787270698;
		goto IL_0162;
		IL_0162:
		DateTime result = default;
		DateTime? result2 = default;
		while (true)
		{
			uint num3;
			DateTime value;
			switch ((num3 = (uint)(num7 ^ -1298579720)) % 8)
			{
			case 7u:
				if (!(result > now.AddMinutes(5.0)))
				{
					num7 = -1047241075;
					continue;
				}
				value = result.AddYears(-1);
				goto IL_0200;
			case 4u:
				break;
			case 1u:
				result2 = null;
				num7 = (int)((num3 * 978035975) ^ 0x12E78A2D);
				continue;
			case 0u:
				goto end_IL_0162;
			case 3u:
				goto IL_0194;
			case 2u:
				return result2;
			default:
				value = result;
				goto IL_0200;
			case 6u:
				{
					return null;
				}
				IL_0200:
				return value;
			}
			int num8;
			if (DateTime.TryParseExact(defaultInterpolatedStringHandler.ToStringAndClear(), _003CModule_003E.smethod_5<string>(1939770076), CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out result))
			{
				num7 = -1831958705;
				num8 = -1831958705;
			}
			else
			{
				num7 = -1284673791;
				num8 = -1284673791;
			}
			continue;
			end_IL_0162:
			break;
		}
		goto IL_015d;
	}

	private static void Write(TacSessionState s)
	{
		try
		{
			Directory.CreateDirectory(Path.GetDirectoryName(FilePath__BackingField));
			string text = FilePath__BackingField + _003CModule_003E.smethod_4<string>(-1039902831);
			File.WriteAllText(text, JsonSerializer.Serialize(s, new JsonSerializerOptions
			{
				WriteIndented = true
			}));
			File.Move(text, FilePath__BackingField, overwrite: true);
		}
		catch (Exception ex)
		{
			while (true)
			{
				int num = -1530284931;
				while (true)
				{
					switch ((uint)(num ^ -1164665495) % 3u)
					{
					case 1u:
						goto IL_004c;
					default:
						return;
					case 2u:
						break;
					case 0u:
						return;
					}
					break;
					IL_004c:
					TacLog.Write(_003CModule_003E.smethod_3<string>(-1831725695) + ex.Message);
					num = -1019512961;
				}
			}
		}
	}
}
