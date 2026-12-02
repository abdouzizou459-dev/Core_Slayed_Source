using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace PanelLoop.Core.Tac;

public static class TacKeymapProfiles
{
	private sealed record OfficialPlan(string? Mode, string PersonalKey)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(_003CModule_003E.smethod_6<string>(1464444786));
			while (true)
			{
				int num = -85855358;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -900317989)) % 6)
					{
					case 5u:
						stringBuilder.Append(_003CModule_003E.smethod_4<string>(416730445));
						num = -412438104;
						continue;
					case 4u:
						stringBuilder.Append(' ');
						num = (int)(num2 * 1828084750) ^ -1759374381;
						continue;
					case 2u:
						stringBuilder.Append('}');
						num = -1604943928;
						continue;
					case 1u:
					{
						int num3;
						int num4;
						if (!PrintMembers(stringBuilder))
						{
							num3 = -1537836643;
							num4 = -1537836643;
						}
						else
						{
							num3 = -1226536887;
							num4 = -1226536887;
						}
						num = num3 ^ ((int)num2 * -263707150);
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
				int num = 754639307;
				while (true)
				{
					switch ((uint)(num ^ 0x3FDAF1AA) % 3u)
					{
					case 2u:
						goto IL_0007;
					case 0u:
						break;
					default:
						builder.Append((object?)Mode);
						builder.Append(_003CModule_003E.smethod_5<string>(-2126858306));
						builder.Append((object?)PersonalKey);
						return true;
					}
					break;
					IL_0007:
					builder.Append(_003CModule_003E.smethod_5<string>(956259013));
					num = 578340037;
				}
			}
		}

		[CompilerGenerated]
		public bool Equals(OfficialPlan? other)
		{
			if ((object)this != other)
			{
				while (true)
				{
					int num = -679444204;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -188919541)) % 7)
						{
						case 6u:
						{
							int num7;
							int num8;
							if (!(EqualityContract == other.EqualityContract))
							{
								num7 = -1231801264;
								num8 = -1231801264;
							}
							else
							{
								num7 = -1271543025;
								num8 = -1271543025;
							}
							num = num7 ^ (int)(num2 * 664602968);
							continue;
						}
						case 5u:
						{
							int num5;
							int num6;
							if ((object)other == null)
							{
								num5 = 306420595;
								num6 = 306420595;
							}
							else
							{
								num5 = 1016567928;
								num6 = 1016567928;
							}
							num = num5 ^ ((int)num2 * -217420035);
							continue;
						}
						case 4u:
						{
							int num3;
							int num4;
							if (EqualityComparer<string>.Default.Equals(Mode__BackingField, other.Mode__BackingField))
							{
								num3 = 395154757;
								num4 = 395154757;
							}
							else
							{
								num3 = 1289006400;
								num4 = 1289006400;
							}
							num = num3 ^ (int)(num2 * 1304947748);
							continue;
						}
						case 0u:
							break;
						case 1u:
							return EqualityComparer<string>.Default.Equals(PersonalKey__BackingField, other.PersonalKey__BackingField);
						case 3u:
							return false;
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

		[CompilerGenerated]
		private OfficialPlan(OfficialPlan original)
		{
			while (true)
			{
				int num = 54692585;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x70E13C23)) % 3)
					{
					case 2u:
						goto IL_0008;
					default:
						return;
					case 0u:
						break;
					case 1u:
						return;
					}
					break;
					IL_0008:
					Mode__BackingField = original.Mode__BackingField;
					PersonalKey__BackingField = original.PersonalKey__BackingField;
					num = ((int)num2 * -622131866) ^ 0x66B35A86;
				}
			}
		}

		[CompilerGenerated]
		public void Deconstruct(out string? Mode, out string PersonalKey)
		{
			Mode = this.Mode;
			while (true)
			{
				int num = 546459322;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0xB927310)) % 3)
					{
					case 1u:
						goto IL_000a;
					default:
						return;
					case 0u:
						break;
					case 2u:
						return;
					}
					break;
					IL_000a:
					PersonalKey = this.PersonalKey;
					num = ((int)num2 * -1623462122) ^ -1781556585;
				}
			}
		}
	}

	private const string Table = "key_map_configs_cache_official";

	private const string ModeKey = "keymap_mode.unlogin.com.tencent.ig.5";

	private const string PersonalPrefix = "keymap_data.unlogin.com.tencent.ig.5.";

	private const string OfficialPrefix = "offcial_keymap_data2.com.tencent.ig.5.";

	public static string Folder => Path.Combine(TacEnvironment.BackupRoot, _003CModule_003E.smethod_4<string>(-238169957));

	private static string RowKey(TacEnvironment env)
	{
		TacSqlite.EnsureLoaded(env.SqliteDll);
		JsonNode jsonNode = JsonNode.Parse(TacSqlite.Scalar(env.ConfigsDb, _003CModule_003E.smethod_5<string>(234896790), _003CModule_003E.smethod_6<string>(1610256322)) ?? throw new TacException(_003CModule_003E.smethod_4<string>(-1166462597)))[_003CModule_003E.smethod_3<string>(-1892700775)];
		while (true)
		{
			int num = 1651169093;
			while (true)
			{
				switch ((uint)(num ^ 0x1FF0FC06) % 4u)
				{
				case 3u:
				{
					int num2;
					if (jsonNode[_003CModule_003E.smethod_5<string>(1436120682)].ToString() != _003CModule_003E.smethod_3<string>(-316615452))
					{
						num = 1052236820;
						num2 = 1052236820;
					}
					else
					{
						num = 1268452091;
						num2 = 1268452091;
					}
					continue;
				}
				case 0u:
					break;
				default:
					return _003CModule_003E.smethod_3<string>(2032870229) + jsonNode[_003CModule_003E.smethod_2<string>(-588078421)];
				case 2u:
					throw new TacException(_003CModule_003E.smethod_6<string>(-459541013));
				}
				break;
			}
		}
	}

	private static string CurrentXml(TacEnvironment env)
	{
		return TacSqlite.Scalar(env.ConfigsDb, _003CModule_003E.smethod_2<string>(-1245704100), RowKey(env)) ?? throw new TacException(_003CModule_003E.smethod_5<string>(-1080798501));
	}

	public static string? TryOfficialXml(TacEnvironment env)
	{
		string result = default;
		try
		{
			TacSqlite.EnsureLoaded(env.SqliteDll);
			while (true)
			{
				IL_0056:
				int num = 1554126904;
				while (true)
				{
					switch ((uint)(num ^ 0x34261E54) % 3u)
					{
					case 2u:
						goto IL_000d;
					default:
						goto end_IL_003b;
					case 0u:
						break;
					case 1u:
						goto end_IL_003b;
					}
					goto IL_0056;
					IL_000d:
					result = TacSqlite.Scalar(env.ConfigsDb, _003CModule_003E.smethod_6<string>(1966748308), _003CModule_003E.smethod_4<string>(-1021474509));
					num = 848585799;
					continue;
					end_IL_003b:
					break;
				}
				break;
			}
		}
		catch
		{
			result = null;
		}
		return result;
	}

	public static string? TryCurrentXml(TacEnvironment env)
	{
		try
		{
			return CurrentXml(env);
		}
		catch
		{
			return null;
		}
	}

	public static void ApplyXml(TacEnvironment env, string xml, string what, Action<string> log)
	{
		RequireClosed(env);
		TacSqlite.EnsureLoaded(env.SqliteDll);
		string text3 = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		string value2 = default;
		string text2 = default;
		string text4 = default;
		JsonNode jsonNode2 = default;
		while (true)
		{
			int num = -604553216;
			while (true)
			{
				uint num2;
				object obj3;
				object obj4;
				object obj;
				object obj2;
				JsonNode? jsonNode;
				bool flag;
				object obj5;
				int num4;
				switch ((num2 = (uint)(num ^ -1337534415)) % 21)
				{
				case 20u:
					obj3 = ((TacKeymapProfiles)(object)JsonNode.Parse(text3))?.method_0(_003CModule_003E.smethod_2<string>(1300051098));
					goto IL_0046;
				case 19u:
					obj4 = null;
					goto IL_0070;
				case 17u:
					defaultInterpolatedStringHandler.AppendFormatted(value2);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-755944630));
					num = -1971930426;
					continue;
				case 16u:
				{
					string text = defaultInterpolatedStringHandler.ToStringAndClear();
					TacSqlite.ExecuteTransaction(env.ConfigsDb, new TacSqlite.Statement(_003CModule_003E.smethod_5<string>(151699762), 1, text2, xml), (text3 == null) ? new TacSqlite.Statement(_003CModule_003E.smethod_6<string>(-1323611944), 1, _003CModule_003E.smethod_3<string>(-510567008), text) : new TacSqlite.Statement(_003CModule_003E.smethod_5<string>(704132374), 1, text, _003CModule_003E.smethod_2<string>(-148890329)));
					num = -592231047;
					continue;
				}
				case 15u:
					TacSqlite.ExecuteTransaction(env.ConfigsDb, new TacSqlite.Statement(_003CModule_003E.smethod_6<string>(-1012124375), 1, xml, text2));
					num = -1442433116;
					continue;
				case 14u:
					defaultInterpolatedStringHandler.AppendFormatted(text4);
					num = ((int)num2 * -706819513) ^ 0x2A47A434;
					continue;
				case 13u:
					num = ((int)num2 * -899354796) ^ -1180831075;
					continue;
				case 12u:
					obj = null;
					goto IL_0249;
				case 11u:
					if (jsonNode2 == null)
					{
						num = -1327690345;
						continue;
					}
					obj = ((TacKeymapProfiles)(object)jsonNode2).method_0(_003CModule_003E.smethod_4<string>(1492472938))?.ToString();
					goto IL_0249;
				case 10u:
					defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(229, 4);
					num = ((int)num2 * -893791394) ^ 0x26A024F7;
					continue;
				case 9u:
				{
					int num5;
					int num6;
					if (CurrentXml(env) != xml)
					{
						num5 = 713090807;
						num6 = 713090807;
					}
					else
					{
						num5 = 581654537;
						num6 = 581654537;
					}
					num = num5 ^ ((int)num2 * -958304264);
					continue;
				}
				case 8u:
					defaultInterpolatedStringHandler.AppendFormatted(text4);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-787375290));
					num = -1876714797;
					continue;
				case 6u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(682081186));
					num = -811491785;
					continue;
				case 5u:
					text3 = TacSqlite.Scalar(env.ConfigsDb, _003CModule_003E.smethod_4<string>(-466710634), _003CModule_003E.smethod_2<string>(-148890329));
					if (text3 != null)
					{
						num = -191174580;
						continue;
					}
					obj3 = null;
					goto IL_0046;
				case 3u:
				{
					int num3;
					if (!(RowKey(env) != text2))
					{
						num = -21107412;
						num3 = -21107412;
					}
					else
					{
						num = -1587486225;
						num3 = -1587486225;
					}
					continue;
				}
				case 2u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(-2112263115));
					defaultInterpolatedStringHandler.AppendFormatted(text4);
					num = -1152551093;
					continue;
				case 1u:
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-1877273105));
					num = -1931274817;
					continue;
				case 0u:
					obj2 = _003CModule_003E.smethod_4<string>(-1406061819);
					goto IL_028e;
				case 18u:
					break;
				case 4u:
					throw new TacException(_003CModule_003E.smethod_2<string>(814233373));
				default:
					{
						log(what + _003CModule_003E.smethod_6<string>(1403119222) + (what.EndsWith(_003CModule_003E.smethod_3<string>(1568022536), StringComparison.OrdinalIgnoreCase) ? _003CModule_003E.smethod_3<string>(-2094595660) : _003CModule_003E.smethod_3<string>(369062538)) + _003CModule_003E.smethod_4<string>(-1673920905));
						return;
					}
					IL_0249:
					if (!((string?)obj == _003CModule_003E.smethod_3<string>(-762346)))
					{
						num = -1048281265;
						continue;
					}
					jsonNode = jsonNode2[_003CModule_003E.smethod_5<string>(1909099589)];
					if (jsonNode == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = jsonNode.ToString();
						if (obj2 != null)
						{
							goto IL_028e;
						}
					}
					obj2 = _003CModule_003E.smethod_4<string>(-1406061819);
					goto IL_028e;
					IL_0046:
					jsonNode2 = (JsonNode)obj3;
					if (jsonNode2 == null)
					{
						num = -1229161764;
						continue;
					}
					obj4 = ((TacKeymapProfiles)(object)jsonNode2).method_0(_003CModule_003E.smethod_4<string>(1492472938))?.ToString();
					goto IL_0070;
					IL_0070:
					flag = (string?)obj4 == _003CModule_003E.smethod_3<string>(-316615452);
					if (!flag)
					{
						string value = Regex.Match(xml, _003CModule_003E.smethod_2<string>(354922370)).Groups[1].Value;
						obj5 = ((value == null || value.Length <= 0) ? _003CModule_003E.smethod_2<string>(-1990390215) : value);
					}
					else
					{
						obj5 = jsonNode2[_003CModule_003E.smethod_6<string>(-1795747562)].ToString();
					}
					text4 = (string)obj5;
					text2 = _003CModule_003E.smethod_5<string>(1443003444) + text4;
					Backup(env);
					TacSqlite.VerifyWriteLockAvailable(env.ConfigsDb);
					if (flag)
					{
						num = -89222476;
						num4 = -89222476;
					}
					else
					{
						num = -753154875;
						num4 = -753154875;
					}
					continue;
					IL_028e:
					value2 = (string)obj2;
					num = -393234052;
					continue;
				}
				break;
			}
		}
	}

	public static bool RestoreOfficial(TacEnvironment env)
	{
		RequireClosed(env);
		TacSqlite.EnsureLoaded(env.SqliteDll);
		OfficialPlan officialPlan = default;
		while (true)
		{
			int num = 19800991;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x3BB7E80)) % 10)
				{
				case 9u:
				{
					int num5;
					int num6;
					if ((object)officialPlan == null)
					{
						num5 = -770296835;
						num6 = -770296835;
					}
					else
					{
						num5 = -610988282;
						num6 = -610988282;
					}
					num = num5 ^ (int)(num2 * 1235426325);
					continue;
				}
				case 7u:
				{
					int num4;
					if (!(TacSqlite.Scalar(env.ConfigsDb, _003CModule_003E.smethod_3<string>(1103174843), _003CModule_003E.smethod_5<string>(1633185225)) != officialPlan.Mode))
					{
						num = 583002619;
						num4 = 583002619;
					}
					else
					{
						num = 1784215162;
						num4 = 1784215162;
					}
					continue;
				}
				case 5u:
					officialPlan = OfficialMode(env.ConfigsDb);
					num = (int)(num2 * 1668673142) ^ -852143493;
					continue;
				case 4u:
					Write(env.ConfigsDb, officialPlan);
					num = ((int)num2 * -2064851783) ^ 0x7994E94B;
					continue;
				case 3u:
					Backup(env);
					TacSqlite.VerifyWriteLockAvailable(env.ConfigsDb);
					num = 469057024;
					continue;
				case 1u:
				{
					int num3;
					if (TacSqlite.Scalar(env.ConfigsDb, _003CModule_003E.smethod_2<string>(-889320570), officialPlan.PersonalKey) == null)
					{
						num = 2111766858;
						num3 = 2111766858;
					}
					else
					{
						num = 1784215162;
						num3 = 1784215162;
					}
					continue;
				}
				case 2u:
					break;
				default:
					return true;
				case 8u:
					throw new TacException(_003CModule_003E.smethod_3<string>(-45719315));
				case 6u:
					return false;
				}
				break;
			}
		}
	}

	public static void ScrubBackup(TacEnvironment env, string backupDb)
	{
		try
		{
			TacSqlite.EnsureLoaded(env.SqliteDll);
			OfficialPlan officialPlan = OfficialMode(backupDb);
			while (true)
			{
				int num = -1451298020;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1106195382)) % 5)
					{
					case 2u:
					{
						int num3;
						int num4;
						if ((object)officialPlan == null)
						{
							num3 = 1652522019;
							num4 = 1652522019;
						}
						else
						{
							num3 = 1100219010;
							num4 = 1100219010;
						}
						num = num3 ^ ((int)num2 * -1578474880);
						continue;
					}
					case 1u:
						Write(backupDb, officialPlan);
						num = (int)(num2 * 81999) ^ -1699586149;
						continue;
					case 0u:
						TacSqlite.ExecuteTransaction(backupDb, new TacSqlite.Statement(_003CModule_003E.smethod_5<string>(562733811), 1, _003CModule_003E.smethod_3<string>(1001411638)));
						num = -762776255;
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
		catch
		{
		}
	}

	private static OfficialPlan? OfficialMode(string db)
	{
		string text = TacSqlite.Scalar(db, _003CModule_003E.smethod_4<string>(-466710634), _003CModule_003E.smethod_3<string>(-510567008));
		string text2 = default;
		JsonNode jsonNode = default;
		JsonNode jsonNode2 = default;
		string text3 = default;
		while (true)
		{
			int num = 1036701726;
			while (true)
			{
				uint num2;
				object obj3;
				object obj2;
				object obj4;
				object obj;
				int num4;
				int num5;
				switch ((num2 = (uint)(num ^ 0x5A7C9B9C)) % 17)
				{
				case 15u:
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(52, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-1986014171));
					defaultInterpolatedStringHandler.AppendFormatted(_003CModule_003E.smethod_5<string>(-1581308456).Length + 1);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(2028189950));
					defaultInterpolatedStringHandler.AppendFormatted(_003CModule_003E.smethod_3<string>(1744884501));
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1395840850));
					text2 = TacSqlite.Scalar(db, defaultInterpolatedStringHandler.ToStringAndClear(), _003CModule_003E.smethod_3<string>(-1847315214));
					num = 180344998;
					continue;
				}
				case 14u:
				{
					int num7;
					int num8;
					if (text != null)
					{
						num7 = 2014702438;
						num8 = 2014702438;
					}
					else
					{
						num7 = 2095225981;
						num8 = 2095225981;
					}
					num = num7 ^ ((int)num2 * -506158496);
					continue;
				}
				case 13u:
					obj3 = null;
					goto IL_00e4;
				case 12u:
					if (jsonNode == null)
					{
						num = (int)(num2 * 892149633) ^ -2055038005;
						continue;
					}
					obj3 = ((TacKeymapProfiles)(object)jsonNode).method_0(_003CModule_003E.smethod_2<string>(1300051098));
					goto IL_00e4;
				case 10u:
					obj2 = null;
					goto IL_010e;
				case 9u:
				{
					int num9;
					if (!string.IsNullOrEmpty(text2))
					{
						num = 2126192427;
						num9 = 2126192427;
					}
					else
					{
						num = 1758886829;
						num9 = 1758886829;
					}
					continue;
				}
				case 8u:
				{
					JsonNode? jsonNode3 = jsonNode2[_003CModule_003E.smethod_4<string>(349769553)];
					if (jsonNode3 == null)
					{
						obj4 = null;
					}
					else
					{
						obj4 = jsonNode3.ToString();
						if (obj4 != null)
						{
							goto IL_01b0;
						}
					}
					obj4 = "";
					goto IL_01b0;
				}
				case 6u:
				{
					int num6;
					if (!text2.All(char.IsAsciiDigit))
					{
						num = 1091648597;
						num6 = 1091648597;
					}
					else
					{
						num = 1027643143;
						num6 = 1027643143;
					}
					continue;
				}
				case 4u:
				{
					int num3;
					if (TacSqlite.Scalar(db, _003CModule_003E.smethod_6<string>(690877567), _003CModule_003E.smethod_2<string>(-981608358) + text2) == null)
					{
						num = 2063262307;
						num3 = 2063262307;
					}
					else
					{
						num = 180344998;
						num3 = 180344998;
					}
					continue;
				}
				case 2u:
					obj = null;
					goto IL_0213;
				case 1u:
					jsonNode = JsonNode.Parse(text);
					num = 553222014;
					continue;
				case 5u:
					break;
				case 0u:
					return new OfficialPlan(null, _003CModule_003E.smethod_2<string>(1330813694) + text3);
				case 3u:
					return null;
				default:
					return new OfficialPlan(_003CModule_003E.smethod_3<string>(682081186) + text2 + _003CModule_003E.smethod_4<string>(-1456438773), _003CModule_003E.smethod_3<string>(2032870229) + text3);
				case 11u:
					return null;
				case 16u:
					{
						return null;
					}
					IL_010e:
					if ((string?)obj2 != _003CModule_003E.smethod_3<string>(-316615452))
					{
						num = 1983459695;
						num4 = 1983459695;
					}
					else
					{
						num = 1239582747;
						num4 = 1239582747;
					}
					continue;
					IL_0213:
					text2 = (string)obj;
					if (text2 != null)
					{
						num = 1529213029;
						num5 = 1529213029;
					}
					else
					{
						num = 2063262307;
						num5 = 2063262307;
					}
					continue;
					IL_00e4:
					jsonNode2 = (JsonNode)obj3;
					if (jsonNode2 == null)
					{
						num = 411850166;
						continue;
					}
					obj2 = ((TacKeymapProfiles)(object)jsonNode2).method_0(_003CModule_003E.smethod_4<string>(1492472938))?.ToString();
					goto IL_010e;
					IL_01b0:
					text3 = (string)obj4;
					if (jsonNode == null)
					{
						num = 2077937718;
						continue;
					}
					obj = ((TacKeymapProfiles)(object)((TacKeymapProfiles)(object)((TacKeymapProfiles)(object)((TacKeymapProfiles)(object)jsonNode).method_0(_003CModule_003E.smethod_5<string>(849274260)))?.method_0(text3))?.method_0(_003CModule_003E.smethod_5<string>(1967905008)))?.method_0(_003CModule_003E.smethod_3<string>(-283639203))?.ToString();
					goto IL_0213;
				}
				break;
			}
		}
	}

	private static void Write(string db, OfficialPlan plan)
	{
		TacSqlite.ExecuteTransaction(db, (plan.Mode == null) ? new TacSqlite.Statement(_003CModule_003E.smethod_4<string>(1152119808), 1, _003CModule_003E.smethod_6<string>(1610256322)) : new TacSqlite.Statement(_003CModule_003E.smethod_3<string>(-800184261), 1, plan.Mode, _003CModule_003E.smethod_4<string>(-2102742395)), new TacSqlite.Statement(_003CModule_003E.smethod_3<string>(1876360905), 1, plan.PersonalKey));
	}

	private static void RequireClosed(TacEnvironment env)
	{
		if (!env.IsVmRunning())
		{
			while (true)
			{
				int num = -1583158386;
				while (true)
				{
					switch ((uint)(num ^ -685177225) % 4u)
					{
					case 1u:
						break;
					default:
						return;
					case 0u:
						goto end_IL_0032;
					case 3u:
						goto end_IL_0051;
					case 2u:
						return;
					}
					int num2;
					if (!TacEnvironment.AnyProcess(_003CModule_003E.smethod_5<string>(-1366735066)))
					{
						num = -871912427;
						num2 = -871912427;
					}
					else
					{
						num = -973773616;
						num2 = -973773616;
					}
					continue;
					end_IL_0032:
					break;
				}
				continue;
				end_IL_0051:
				break;
			}
		}
		throw new TacException(_003CModule_003E.smethod_5<string>(-355692955));
	}

	private static void Backup(TacEnvironment env)
	{
		Directory.CreateDirectory(TacEnvironment.BackupRoot);
		string text = default;
		int num3 = default;
		while (true)
		{
			int num = -2101692824;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -456893182)) % 10)
				{
				case 9u:
					TacSqlite.BackupDatabase(env.ConfigsDb, text);
					num = (int)(num2 * 1627550898) ^ -271047922;
					continue;
				case 8u:
					ScrubBackup(env, text);
					num = (int)(num2 * 173554118) ^ -1927429790;
					continue;
				case 7u:
					num3 = 2;
					num = (int)(num2 * 1388021829) ^ -2122049262;
					continue;
				case 6u:
					TacEnvironment.Prune(TacEnvironment.BackupRoot, _003CModule_003E.smethod_6<string>(394473950), 10);
					num = -1229552620;
					continue;
				case 5u:
				{
					int num4;
					if (!File.Exists(text))
					{
						num = -780041209;
						num4 = -780041209;
					}
					else
					{
						num = -987952443;
						num4 = -987952443;
					}
					continue;
				}
				case 4u:
				{
					string backupRoot2 = TacEnvironment.BackupRoot;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(11, 1);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_5<string>(1229033938));
					defaultInterpolatedStringHandler2.AppendFormatted(DateTime.Now, _003CModule_003E.smethod_5<string>(769820555));
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(1457934971));
					text = Path.Combine(backupRoot2, defaultInterpolatedStringHandler2.ToStringAndClear());
					num = -1102307511;
					continue;
				}
				case 3u:
					num3++;
					num = ((int)num2 * -270824352) ^ 0x360A6345;
					continue;
				case 1u:
				{
					string backupRoot = TacEnvironment.BackupRoot;
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 2);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(1229033938));
					defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, _003CModule_003E.smethod_5<string>(769820555));
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(605952713));
					defaultInterpolatedStringHandler.AppendFormatted(num3);
					defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(1457934971));
					text = Path.Combine(backupRoot, defaultInterpolatedStringHandler.ToStringAndClear());
					num = -1345359101;
					continue;
				}
				default:
					return;
				case 2u:
					break;
				case 0u:
					return;
				}
				break;
			}
		}
	}

	JsonNode method_0(string string_0)
	{
		return ((JsonNode)this)[string_0];
	}
}
