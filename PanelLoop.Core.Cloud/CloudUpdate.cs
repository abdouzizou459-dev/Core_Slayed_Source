using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using PanelLoop.Core.Tac;

namespace PanelLoop.Core.Cloud;

public static class CloudUpdate
{
	internal sealed class Heard
	{
		public string Latest { get; set; } = "";

		public string Minimum { get; set; } = "";

		public string Url { get; set; } = "";

		public string Notes { get; set; } = "";

		public string Off { get; set; } = "";

		public string Site { get; set; } = "";

		public long At { get; set; }

		public UpdateInfo Info()
		{
			return new UpdateInfo
			{
				Latest = Latest,
				Minimum = Minimum,
				Url = Url,
				Notes = Notes,
				Off = Off,
				Site = Site
			};
		}
	}

	private static UpdateInfo? _last;

	[CompilerGenerated]
	private static Action? m_Changed;

	public const int MaxOfflineDays = 14;

	private static int _unreached;

	internal static string? RecordFileForTests;

	private static readonly object RecordGate = new object();

	private static Heard? _record;

	private static bool _recordRead;

	private static int _checking;

	public static UpdateInfo? Last
	{
		get
		{
			UpdateInfo updateInfo = _last;
			if (updateInfo == null)
			{
				Heard? heard = Record();
				if (heard == null)
				{
					return null;
				}
				updateInfo = heard.Info();
			}
			return updateInfo;
		}
	}

	public static string? Site
	{
		get
		{
			string text = Last?.Site;
			Uri result = default;
			while (true)
			{
				int num = 1048703493;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x66A772F6)) % 11)
					{
					case 10u:
					{
						int num15;
						int num16;
						if (!string.IsNullOrEmpty(result.Fragment))
						{
							num15 = -12995787;
							num16 = -12995787;
						}
						else
						{
							num15 = -571202589;
							num16 = -571202589;
						}
						num = num15 ^ ((int)num2 * -2003862252);
						continue;
					}
					case 9u:
					{
						int num5;
						int num6;
						if (!string.IsNullOrEmpty(result.Query))
						{
							num5 = 169106053;
							num6 = 169106053;
						}
						else
						{
							num5 = 1945372010;
							num6 = 1945372010;
						}
						num = num5 ^ (int)(num2 * 1272880);
						continue;
					}
					case 8u:
					{
						int num17;
						int num18;
						if (!string.IsNullOrEmpty(result.UserInfo))
						{
							num17 = -1989403246;
							num18 = -1989403246;
						}
						else
						{
							num17 = -817357751;
							num18 = -817357751;
						}
						num = num17 ^ ((int)num2 * -480206981);
						continue;
					}
					case 7u:
					{
						int num7;
						int num8;
						if (result.Host.Contains('.'))
						{
							num7 = 328612410;
							num8 = 328612410;
						}
						else
						{
							num7 = 1977155420;
							num8 = 1977155420;
						}
						num = num7 ^ (int)(num2 * 2074569707);
						continue;
					}
					case 6u:
					{
						int num13;
						int num14;
						if (result.Scheme == Uri.UriSchemeHttps)
						{
							num13 = -1062392263;
							num14 = -1062392263;
						}
						else
						{
							num13 = -950440959;
							num14 = -950440959;
						}
						num = num13 ^ (int)(num2 * 2126999092);
						continue;
					}
					case 4u:
					{
						int num9;
						int num10;
						if (text.Length > 8)
						{
							num9 = -2031885547;
							num10 = -2031885547;
						}
						else
						{
							num9 = -1670958923;
							num10 = -1670958923;
						}
						num = num9 ^ ((int)num2 * -1813520983);
						continue;
					}
					case 1u:
					{
						int num11;
						int num12;
						if (text == null)
						{
							num11 = -1847645658;
							num12 = -1847645658;
						}
						else
						{
							num11 = -1456428059;
							num12 = -1456428059;
						}
						num = num11 ^ (int)(num2 * 614710545);
						continue;
					}
					case 0u:
					{
						int num3;
						int num4;
						if (!Uri.TryCreate(text.Trim(), UriKind.Absolute, out result))
						{
							num3 = -2040593207;
							num4 = -2040593207;
						}
						else
						{
							num3 = -1879169089;
							num4 = -1879169089;
						}
						num = num3 ^ (int)(num2 * 491939204);
						continue;
					}
					case 2u:
						break;
					default:
						return result.GetLeftPart(UriPartial.Path).TrimEnd('/');
					case 5u:
						return null;
					}
					break;
				}
			}
		}
	}

	public static bool Required
	{
		get
		{
			UpdateInfo last = Last;
			if (last != null)
			{
				return UpdateInfo.Older(_003CModule_003E.smethod_5<string>(1473917758), last.Minimum);
			}
			return false;
		}
	}

	public static bool Overdue
	{
		get
		{
			if (Volatile.Read(in _unreached) == 1)
			{
				return Stale(Record(), DateTimeOffset.UtcNow.ToUnixTimeSeconds());
			}
			return false;
		}
	}

	public static bool Locked
	{
		get
		{
			if (!Required)
			{
				return Overdue;
			}
			return true;
		}
	}

	private static string RecordFile => RecordFileForTests ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_4<string>(-1835500690), _003CModule_003E.smethod_6<string>(192038191));

	public static bool Available
	{
		get
		{
			UpdateInfo last = Last;
			while (true)
			{
				int num = -1223635227;
				while (true)
				{
					uint num2;
					int num3;
					switch ((num2 = (uint)(num ^ -1946654568)) % 4)
					{
					case 1u:
					{
						int num4;
						if (last == null)
						{
							num3 = 1130167188;
							num4 = 1130167188;
						}
						else
						{
							num3 = 1055357986;
							num4 = 1055357986;
						}
						goto IL_0021;
					}
					case 3u:
						break;
					default:
						return false;
					case 2u:
						return UpdateInfo.Older(_003CModule_003E.smethod_5<string>(1473917758), last.Latest);
					}
					break;
					IL_0021:
					num = num3 ^ (int)(num2 * 198391884);
				}
			}
		}
	}

	public static string AppVersion => _003CModule_003E.smethod_3<string>(588178467);

	public static bool Checked => _last != null;

	private static string SeenFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_3<string>(739661763), _003CModule_003E.smethod_3<string>(-1992915298));

	public static bool NoticeShown
	{
		get
		{
			bool result = default;
			try
			{
				UpdateInfo last = Last;
				while (true)
				{
					IL_007f:
					int num = -801853992;
					while (true)
					{
						uint num2;
						int num3;
						switch ((num2 = (uint)(num ^ -937087575)) % 5)
						{
						case 2u:
							if (last != null)
							{
								num = ((int)num2 * -601448846) ^ 0x4054B07B;
								continue;
							}
							goto IL_001a;
						case 1u:
							if (File.Exists(SeenFile))
							{
								num = ((int)num2 * -1853227469) ^ 0x876EB7A;
								continue;
							}
							goto IL_001a;
						case 0u:
							num3 = ((File.ReadAllText(SeenFile).Trim() == last.Latest) ? 1 : 0);
							goto IL_001b;
						default:
							goto end_IL_005a;
						case 3u:
							break;
						case 4u:
							goto end_IL_005a;
							IL_001a:
							num3 = 0;
							goto IL_001b;
							IL_001b:
							result = (byte)num3 != 0;
							num = -1810969448;
							continue;
						}
						goto IL_007f;
						continue;
						end_IL_005a:
						break;
					}
					break;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}
		set
		{
			try
			{
				if (!value)
				{
					return;
				}
				UpdateInfo last = default;
				while (true)
				{
					int num = -1893945806;
					while (true)
					{
						uint num2;
						int num3;
						switch ((num2 = (uint)(num ^ -1997333328)) % 4)
						{
						case 2u:
						{
							last = Last;
							int num4;
							if (last != null)
							{
								num3 = -1231074820;
								num4 = -1231074820;
							}
							else
							{
								num3 = -355606931;
								num4 = -355606931;
							}
							goto IL_0024;
						}
						case 3u:
							break;
						default:
							Directory.CreateDirectory(Path.GetDirectoryName(SeenFile));
							File.WriteAllText(SeenFile, last.Latest);
							return;
						case 1u:
							return;
						}
						break;
						IL_0024:
						num = num3 ^ ((int)num2 * -1523513280);
					}
				}
			}
			catch
			{
			}
		}
	}

	public static event Action? Changed
	{
		[CompilerGenerated]
		add
		{
			Action action = CloudUpdate.m_Changed;
			Action action2 = default;
			while (true)
			{
				int num = -1701290606;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -882591995)) % 5)
					{
					case 4u:
					{
						Action value2 = (Action)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange(ref CloudUpdate.m_Changed, value2, action2);
						num = ((int)num2 * -1040403410) ^ -1500516209;
						continue;
					}
					case 3u:
						action2 = action;
						num = -602397344;
						continue;
					case 2u:
					{
						int num3;
						int num4;
						if ((object)action == action2)
						{
							num3 = 1800153338;
							num4 = 1800153338;
						}
						else
						{
							num3 = 319414314;
							num4 = 319414314;
						}
						num = num3 ^ ((int)num2 * -723731510);
						continue;
					}
					default:
						return;
					case 0u:
						break;
					case 1u:
						return;
					}
					break;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			Action action = CloudUpdate.m_Changed;
			Action action2 = default;
			while (true)
			{
				int num = 1947883475;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x3FF6C7A4)) % 5)
					{
					case 4u:
						action2 = action;
						num = 1658214307;
						continue;
					case 2u:
					{
						int num3;
						int num4;
						if ((object)action == action2)
						{
							num3 = -87480094;
							num4 = -87480094;
						}
						else
						{
							num3 = -975569748;
							num4 = -975569748;
						}
						num = num3 ^ ((int)num2 * -273981881);
						continue;
					}
					case 1u:
					{
						Action value2 = (Action)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref CloudUpdate.m_Changed, value2, action2);
						num = (int)((num2 * 1847689849) ^ 0x3D162BE2);
						continue;
					}
					default:
						return;
					case 0u:
						break;
					case 3u:
						return;
					}
					break;
				}
			}
		}
	}

	internal static void Seen(UpdateInfo u)
	{
		bool flag = Interlocked.Exchange(ref _unreached, 0) == 1;
		Remember(u, DateTimeOffset.UtcNow.ToUnixTimeSeconds());
		UpdateInfo last = _last;
		if (flag)
		{
			goto IL_010d;
		}
		goto IL_01f5;
		IL_010d:
		_last = u;
		Action? changed = CloudUpdate.m_Changed;
		int num;
		if (changed != null)
		{
			changed();
			num = -469318807;
			goto IL_01b7;
		}
		return;
		IL_01f5:
		num = -408602867;
		goto IL_01b7;
		IL_01b7:
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -183763281)) % 11)
			{
			case 10u:
			{
				int num7;
				int num8;
				if (!(last.Minimum == u.Minimum))
				{
					num7 = -1115070923;
					num8 = -1115070923;
				}
				else
				{
					num7 = -1331732643;
					num8 = -1331732643;
				}
				num = num7 ^ (int)(num2 * 12388792);
				continue;
			}
			case 9u:
			{
				int num13;
				int num14;
				if (last.Notes == u.Notes)
				{
					num13 = -789230800;
					num14 = -789230800;
				}
				else
				{
					num13 = -2069404313;
					num14 = -2069404313;
				}
				num = num13 ^ (int)(num2 * 2083510906);
				continue;
			}
			case 8u:
			{
				int num9;
				int num10;
				if (last.Off == u.Off)
				{
					num9 = 739656429;
					num10 = 739656429;
				}
				else
				{
					num9 = 65760359;
					num10 = 65760359;
				}
				num = num9 ^ ((int)num2 * -1473183862);
				continue;
			}
			case 7u:
			{
				int num15;
				int num16;
				if (last.Site == u.Site)
				{
					num15 = 754619085;
					num16 = 754619085;
				}
				else
				{
					num15 = 1757448741;
					num16 = 1757448741;
				}
				num = num15 ^ ((int)num2 * -2076701999);
				continue;
			}
			case 6u:
				break;
			case 3u:
			{
				int num5;
				int num6;
				if (last.Url == u.Url)
				{
					num5 = -1001549684;
					num6 = -1001549684;
				}
				else
				{
					num5 = -567815389;
					num6 = -567815389;
				}
				num = num5 ^ (int)(num2 * 1133908211);
				continue;
			}
			case 2u:
			{
				int num11;
				int num12;
				if (last.Latest == u.Latest)
				{
					num11 = 725688643;
					num12 = 725688643;
				}
				else
				{
					num11 = 1021351331;
					num12 = 1021351331;
				}
				num = num11 ^ (int)(num2 * 613982434);
				continue;
			}
			case 1u:
			{
				int num3;
				int num4;
				if (last != null)
				{
					num3 = -726763334;
					num4 = -726763334;
				}
				else
				{
					num3 = -578563565;
					num4 = -578563565;
				}
				num = num3 ^ (int)(num2 * 1769194395);
				continue;
			}
			default:
				return;
			case 4u:
				goto IL_01f5;
			case 0u:
				return;
			case 5u:
				return;
			}
			break;
		}
		goto IL_010d;
	}

	public static bool Off(string part)
	{
		UpdateInfo last = Last;
		while (true)
		{
			int num = 1411798243;
			while (true)
			{
				uint num2;
				int num3;
				switch ((num2 = (uint)(num ^ 0x7CE9DC7E)) % 4)
				{
				case 1u:
				{
					int num4;
					if (last != null)
					{
						num3 = 1259740439;
						num4 = 1259740439;
					}
					else
					{
						num3 = 1180555916;
						num4 = 1180555916;
					}
					goto IL_0021;
				}
				case 2u:
					break;
				default:
					return false;
				case 3u:
					return last.IsOff(part);
				}
				break;
				IL_0021:
				num = num3 ^ (int)(num2 * 601604174);
			}
		}
	}

	public static string? SitePage(string page, string language)
	{
		string site = Site;
		if (site != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
			while (true)
			{
				int num = 1486059912;
				while (true)
				{
					switch ((uint)(num ^ 0x693E3D18) % 7u)
					{
					case 6u:
						break;
					case 4u:
						goto IL_003f;
					case 3u:
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 3);
						defaultInterpolatedStringHandler.AppendFormatted(site);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-867768284));
						defaultInterpolatedStringHandler.AppendFormatted(page);
						defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(778289998));
						num = 210354072;
						continue;
					case 2u:
						defaultInterpolatedStringHandler.AppendFormatted((language == _003CModule_003E.smethod_6<string>(-74197522)) ? "" : (_003CModule_003E.smethod_5<string>(1829285827) + language));
						num = 1336672191;
						continue;
					case 0u:
						goto end_IL_00e1;
					default:
						return defaultInterpolatedStringHandler.ToStringAndClear();
					case 1u:
						goto end_IL_010c;
					}
					int num2;
					if (Regex.IsMatch(page, _003CModule_003E.smethod_2<string>(-1171364713)))
					{
						num = 1014128504;
						num2 = 1014128504;
					}
					else
					{
						num = 1741957568;
						num2 = 1741957568;
					}
					continue;
					IL_003f:
					int num3;
					if (Regex.IsMatch(language, _003CModule_003E.smethod_3<string>(-1906824455)))
					{
						num = 1927169775;
						num3 = 1927169775;
					}
					else
					{
						num = 1741957568;
						num3 = 1741957568;
					}
					continue;
					end_IL_00e1:
					break;
				}
				continue;
				end_IL_010c:
				break;
			}
		}
		return null;
	}

	internal static void Unreached()
	{
		if (Interlocked.Exchange(ref _unreached, 1) != 0)
		{
			return;
		}
		while (true)
		{
			int num = 1694948985;
			while (true)
			{
				Action? changed;
				switch ((uint)(num ^ 0x317629CD) % 3u)
				{
				case 2u:
					changed = CloudUpdate.m_Changed;
					if (changed != null)
					{
						goto IL_0017;
					}
					return;
				default:
					return;
				case 0u:
					break;
				case 1u:
					return;
				}
				break;
				IL_0017:
				changed();
				num = 1049673979;
			}
		}
	}

	internal static bool Stale(Heard? record, long nowUnix)
	{
		if (record != null)
		{
			while (true)
			{
				int num = 1891313794;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x35257D9B)) % 5)
					{
					case 2u:
					{
						int num5;
						int num6;
						if (record.At > 0L)
						{
							num5 = -262355257;
							num6 = -262355257;
						}
						else
						{
							num5 = -1699148820;
							num6 = -1699148820;
						}
						num = num5 ^ (int)(num2 * 1415495858);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if (nowUnix - record.At <= 1209600L)
						{
							num3 = 1767232813;
							num4 = 1767232813;
						}
						else
						{
							num3 = 114483484;
							num4 = 114483484;
						}
						num = num3 ^ ((int)num2 * -1434330601);
						continue;
					}
					case 0u:
						break;
					case 3u:
						return record.At - nowUnix > 86400L;
					default:
						goto end_IL_0094;
					}
					break;
				}
				continue;
				end_IL_0094:
				break;
			}
		}
		return true;
	}

	internal static Heard? Record()
	{
		object recordGate = RecordGate;
		bool lockTaken = false;
		Heard record = default;
		try
		{
			Monitor.Enter(recordGate, ref lockTaken);
			while (true)
			{
				IL_0075:
				int num = -1672161849;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1482178508)) % 5)
					{
					case 4u:
						record = _record;
						num = (int)(num2 * 2046283085) ^ -42348481;
						continue;
					case 1u:
					{
						int num4;
						int num5;
						if (_recordRead)
						{
							num4 = -849799269;
							num5 = -849799269;
						}
						else
						{
							num4 = -865301009;
							num5 = -865301009;
						}
						num = num4 ^ (int)(num2 * 398135582);
						continue;
					}
					case 0u:
						break;
					case 2u:
						goto end_IL_004f;
					default:
						_recordRead = true;
						try
						{
							if (File.Exists(RecordFile))
							{
								while (true)
								{
									IL_00e0:
									int num3 = -1691181804;
									while (true)
									{
										switch ((num2 = (uint)(num3 ^ -1482178508)) % 3)
										{
										case 1u:
											goto IL_0095;
										default:
											goto end_IL_00c2;
										case 0u:
											break;
										case 2u:
											goto end_IL_00c2;
										}
										goto IL_00e0;
										IL_0095:
										_record = JsonSerializer.Deserialize<Heard>(Dpapi.Unprotect(File.ReadAllBytes(RecordFile)));
										num3 = ((int)num2 * -1781889281) ^ 0x70298C28;
										continue;
										end_IL_00c2:
										break;
									}
									break;
								}
							}
						}
						catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException || ex is JsonException || ex is CryptographicException || ex is FormatException || ex is InvalidOperationException) ? true : false)
						{
							_record = null;
						}
						record = _record;
						goto end_IL_004f;
					}
					goto IL_0075;
					continue;
					end_IL_004f:
					break;
				}
				break;
			}
		}
		finally
		{
			if (lockTaken)
			{
				while (true)
				{
					IL_017d:
					int num6 = -2132340360;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num6 ^ -1482178508)) % 3)
						{
						case 1u:
							goto IL_014b;
						default:
							goto end_IL_015f;
						case 0u:
							break;
						case 2u:
							goto end_IL_015f;
						}
						goto IL_017d;
						IL_014b:
						Monitor.Exit(recordGate);
						num6 = ((int)num2 * -488204440) ^ -780352081;
						continue;
						end_IL_015f:
						break;
					}
					break;
				}
			}
		}
		return record;
	}

	internal static void Remember(UpdateInfo u, long nowUnix)
	{
		object recordGate = RecordGate;
		bool lockTaken = false;
		try
		{
			Monitor.Enter(recordGate, ref lockTaken);
			object obj;
			if (_recordRead)
			{
				obj = _record;
				goto IL_016a;
			}
			goto IL_029a;
			IL_029a:
			int num = 395952014;
			goto IL_024f;
			IL_016a:
			Heard heard = (Heard)obj;
			num = 1298345435;
			goto IL_024f;
			IL_024f:
			Heard heard2 = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x69752AEC)) % 14)
				{
				case 11u:
				{
					int num15;
					int num16;
					if (heard.Minimum == u.Minimum)
					{
						num15 = -865788784;
						num16 = -865788784;
					}
					else
					{
						num15 = -280001670;
						num16 = -280001670;
					}
					num = num15 ^ ((int)num2 * -396845771);
					continue;
				}
				case 10u:
				{
					int num5;
					int num6;
					if (!(heard.Off == u.Off))
					{
						num5 = 1782044217;
						num6 = 1782044217;
					}
					else
					{
						num5 = 688346111;
						num6 = 688346111;
					}
					num = num5 ^ (int)(num2 * 681592995);
					continue;
				}
				case 9u:
				{
					int num17;
					int num18;
					if (heard != null)
					{
						num17 = -1929338901;
						num18 = -1929338901;
					}
					else
					{
						num17 = -1952800998;
						num18 = -1952800998;
					}
					num = num17 ^ (int)(num2 * 798123021);
					continue;
				}
				case 8u:
				{
					int num7;
					int num8;
					if (Math.Abs(nowUnix - heard.At) >= 3600L)
					{
						num7 = 1091857513;
						num8 = 1091857513;
					}
					else
					{
						num7 = 168508562;
						num8 = 168508562;
					}
					num = num7 ^ (int)(num2 * 1626085964);
					continue;
				}
				case 6u:
				{
					int num13;
					int num14;
					if (!(heard.Notes == u.Notes))
					{
						num13 = 1205509061;
						num14 = 1205509061;
					}
					else
					{
						num13 = 1103742464;
						num14 = 1103742464;
					}
					num = num13 ^ ((int)num2 * -1201900026);
					continue;
				}
				case 5u:
				{
					int num9;
					int num10;
					if (heard.Site == u.Site)
					{
						num9 = 1405880177;
						num10 = 1405880177;
					}
					else
					{
						num9 = 18420246;
						num10 = 18420246;
					}
					num = num9 ^ (int)(num2 * 112702117);
					continue;
				}
				case 4u:
					break;
				case 3u:
					heard2 = new Heard
					{
						Latest = u.Latest,
						Minimum = u.Minimum,
						Url = u.Url,
						Notes = u.Notes,
						Off = u.Off,
						Site = u.Site,
						At = nowUnix
					};
					num = 1719517078;
					continue;
				case 2u:
				{
					int num11;
					int num12;
					if (heard.Latest == u.Latest)
					{
						num11 = -110851369;
						num12 = -110851369;
					}
					else
					{
						num11 = -1995737675;
						num12 = -1995737675;
					}
					num = num11 ^ (int)(num2 * 660494275);
					continue;
				}
				case 1u:
				{
					int num3;
					int num4;
					if (!(heard.Url == u.Url))
					{
						num3 = 1864768996;
						num4 = 1864768996;
					}
					else
					{
						num3 = 283667959;
						num4 = 283667959;
					}
					num = num3 ^ (int)(num2 * 1075218387);
					continue;
				}
				case 0u:
					_record = heard2;
					num = ((int)num2 * -970504807) ^ 0x6BE38097;
					continue;
				case 13u:
					goto IL_029a;
				default:
					_recordRead = true;
					try
					{
						Directory.CreateDirectory(Path.GetDirectoryName(RecordFile));
						File.WriteAllBytes(RecordFile, Dpapi.Protect(JsonSerializer.SerializeToUtf8Bytes(heard2)));
						return;
					}
					catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException || ex is CryptographicException || ex is InvalidOperationException) ? true : false)
					{
						return;
					}
				case 12u:
					return;
				}
				break;
			}
			obj = null;
			goto IL_016a;
		}
		finally
		{
			if (lockTaken)
			{
				while (true)
				{
					IL_034f:
					int num19 = 725974798;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num19 ^ 0x69752AEC)) % 3)
						{
						case 2u:
							goto IL_031d;
						default:
							goto end_IL_0331;
						case 0u:
							break;
						case 1u:
							goto end_IL_0331;
						}
						goto IL_034f;
						IL_031d:
						Monitor.Exit(recordGate);
						num19 = ((int)num2 * -1116441198) ^ -918405694;
						continue;
						end_IL_0331:
						break;
					}
					break;
				}
			}
		}
	}

	internal static void ForgetForTests()
	{
		object recordGate = RecordGate;
		bool lockTaken = false;
		try
		{
			Monitor.Enter(recordGate, ref lockTaken);
			while (true)
			{
				IL_005b:
				int num = -1103052962;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1215488840)) % 4)
					{
					case 3u:
						_recordRead = false;
						num = ((int)num2 * -1672422842) ^ -1197001701;
						continue;
					case 2u:
						_record = null;
						num = ((int)num2 * -1283177656) ^ 0x464A15C3;
						continue;
					default:
						goto end_IL_003a;
					case 0u:
						break;
					case 1u:
						goto end_IL_003a;
					}
					goto IL_005b;
					continue;
					end_IL_003a:
					break;
				}
				break;
			}
		}
		finally
		{
			if (lockTaken)
			{
				while (true)
				{
					IL_0099:
					int num3 = -1509014426;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num3 ^ -1215488840)) % 3)
						{
						case 2u:
							goto IL_0069;
						default:
							goto end_IL_007c;
						case 0u:
							break;
						case 1u:
							goto end_IL_007c;
						}
						goto IL_0099;
						IL_0069:
						Monitor.Exit(recordGate);
						num3 = (int)((num2 * 1025088633) ^ 0x7EE97175);
						continue;
						end_IL_007c:
						break;
					}
					break;
				}
			}
		}
		_last = null;
		while (true)
		{
			int num4 = -1307923624;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num4 ^ -1215488840)) % 3)
				{
				case 1u:
					goto IL_00a9;
				default:
					return;
				case 2u:
					break;
				case 0u:
					return;
				}
				break;
				IL_00a9:
				Interlocked.Exchange(ref _unreached, 0);
				num4 = (int)((num2 * 898772526) ^ 0x49DB5415);
			}
		}
	}

	public static bool CheckNow()
	{
		if (Interlocked.Exchange(ref _checking, 1) == 1)
		{
			uint num = 1185789256u;
			return Checked;
		}
		bool result = default;
		try
		{
			CloudAsk cloudAsk = CloudClient.NewAsk(free: true);
			cloudAsk.Recipe = new RecipeAsk
			{
				Name = _003CModule_003E.smethod_5<string>(1406777982)
			};
			CloudClient.Ask(cloudAsk);
			while (true)
			{
				IL_0070:
				int num2 = 255345687;
				while (true)
				{
					uint num;
					switch ((num = (uint)(num2 ^ 0x5DFF0D95)) % 3)
					{
					case 1u:
						goto IL_0044;
					default:
						goto end_IL_0053;
					case 0u:
						break;
					case 2u:
						goto end_IL_0053;
					}
					goto IL_0070;
					IL_0044:
					result = true;
					num2 = (int)((num * 31527690) ^ 0x24192E15);
					continue;
					end_IL_0053:
					break;
				}
				break;
			}
		}
		catch (CloudUnavailableException)
		{
			while (true)
			{
				IL_00a8:
				int num3 = 1443075801;
				while (true)
				{
					uint num;
					switch ((num = (uint)(num3 ^ 0x5DFF0D95)) % 3)
					{
					case 2u:
						goto IL_007c;
					default:
						goto end_IL_008b;
					case 0u:
						break;
					case 1u:
						goto end_IL_008b;
					}
					goto IL_00a8;
					IL_007c:
					result = false;
					num3 = ((int)num * -278967502) ^ -2028628907;
					continue;
					end_IL_008b:
					break;
				}
				break;
			}
		}
		finally
		{
			Interlocked.Exchange(ref _checking, 0);
		}
		return result;
	}
}
