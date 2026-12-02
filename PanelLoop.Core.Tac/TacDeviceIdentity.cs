using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace PanelLoop.Core.Tac;

public static class TacDeviceIdentity
{
	public static readonly TacDevice TacDefault = new TacDevice(_003CModule_003E.smethod_6<string>(-942722355), _003CModule_003E.smethod_4<string>(-1530777201));

	public static readonly (string Brand, string Name, TacDevice Device)[] Shipped = new (string, string, TacDevice)[6]
	{
		(_003CModule_003E.smethod_3<string>(1487600609), _003CModule_003E.smethod_4<string>(634829958), new TacDevice(_003CModule_003E.smethod_3<string>(-343708489), _003CModule_003E.smethod_5<string>(1073749832))),
		(_003CModule_003E.smethod_2<string>(-1118582823), _003CModule_003E.smethod_6<string>(-1349494181), new TacDevice(_003CModule_003E.smethod_6<string>(-3231664), _003CModule_003E.smethod_6<string>(2141737992))),
		(_003CModule_003E.smethod_4<string>(-1051578757), _003CModule_003E.smethod_5<string>(-1729709800), new TacDevice(_003CModule_003E.smethod_2<string>(-1118582823), _003CModule_003E.smethod_4<string>(-64922005))),
		(_003CModule_003E.smethod_2<string>(-1301030462), _003CModule_003E.smethod_4<string>(1378816101), new TacDevice(_003CModule_003E.smethod_6<string>(810559427), _003CModule_003E.smethod_6<string>(-1605673926))),
		(_003CModule_003E.smethod_2<string>(8993544), _003CModule_003E.smethod_3<string>(-1465938202), new TacDevice(_003CModule_003E.smethod_3<string>(1346763647), _003CModule_003E.smethod_6<string>(-801938803))),
		(_003CModule_003E.smethod_4<string>(1186522446), _003CModule_003E.smethod_2<string>(1532227785), new TacDevice(_003CModule_003E.smethod_6<string>(278088001), _003CModule_003E.smethod_6<string>(1081823124)))
	};

	public static readonly (string Brand, string Name, TacDevice Device)[] Phones = Shipped;

	private const string PropKey = "prop";

	private static readonly Regex NameChars = new Regex(_003CModule_003E.smethod_3<string>(16327245), RegexOptions.Compiled);

	public static string BackupDir => Path.Combine(TacEnvironment.BackupRoot, _003CModule_003E.smethod_2<string>(1936397407));

	public static (string Brand, string Name)? Known(TacDevice d)
	{
		(string, string, TacDevice)[] phones = Phones;
		int num5 = default;
		TacDevice item3 = default;
		string item = default;
		string item2 = default;
		while (true)
		{
			int num = -1946545814;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -1861195886)) % 10)
				{
				case 9u:
					num5++;
					num = -866831454;
					continue;
				case 8u:
					num = ((int)num2 * -1995387905) ^ -721221942;
					continue;
				case 6u:
					num5 = 0;
					num = (int)(num2 * 19562540) ^ -1837957206;
					continue;
				case 4u:
				{
					int num6;
					if (num5 < phones.Length)
					{
						num = -859297477;
						num6 = -859297477;
					}
					else
					{
						num = -999044865;
						num6 = -999044865;
					}
					continue;
				}
				case 2u:
				{
					int num7;
					int num8;
					if (string.Equals(item3.Manufacturer, d.Manufacturer.Trim(), StringComparison.Ordinal))
					{
						num7 = -1144534960;
						num8 = -1144534960;
					}
					else
					{
						num7 = -1622878997;
						num8 = -1622878997;
					}
					num = num7 ^ ((int)num2 * -408621692);
					continue;
				}
				case 1u:
				{
					(string, string, TacDevice) tuple = phones[num5];
					item = tuple.Item1;
					item2 = tuple.Item2;
					item3 = tuple.Item3;
					num = -1521678466;
					continue;
				}
				case 0u:
				{
					int num3;
					int num4;
					if (string.Equals(item3.Model, d.Model.Trim(), StringComparison.Ordinal))
					{
						num3 = -698703379;
						num4 = -698703379;
					}
					else
					{
						num3 = -800432181;
						num4 = -800432181;
					}
					num = num3 ^ (int)(num2 * 875446664);
					continue;
				}
				case 5u:
					break;
				default:
					return null;
				case 7u:
					return (item, item2);
				}
				break;
			}
		}
	}

	public static string ConfigPath(TacEnvironment env)
	{
		return Path.Combine(env.AppDir, _003CModule_003E.smethod_2<string>(870346232));
	}

	private static string AboxPath(TacEnvironment env)
	{
		return Path.Combine(env.Root, _003CModule_003E.smethod_2<string>(372732363), _003CModule_003E.smethod_3<string>(1403141291));
	}

	public static string? Validate(string manufacturer, string model)
	{
		manufacturer = manufacturer.Trim();
		while (true)
		{
			int num = -1238733;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -43438338)) % 12)
				{
				case 11u:
				{
					int num10;
					int num11;
					if (!NameChars.IsMatch(model))
					{
						num10 = -849173758;
						num11 = -849173758;
					}
					else
					{
						num10 = -1957773065;
						num11 = -1957773065;
					}
					num = num10 ^ (int)(num2 * 163935190);
					continue;
				}
				case 10u:
				{
					int num7;
					if (!NameChars.IsMatch(manufacturer))
					{
						num = -870882512;
						num7 = -870882512;
					}
					else
					{
						num = -88356875;
						num7 = -88356875;
					}
					continue;
				}
				case 9u:
				{
					int num8;
					if (model.Length <= 40)
					{
						num = -1291531784;
						num8 = -1291531784;
					}
					else
					{
						num = -1793801901;
						num8 = -1793801901;
					}
					continue;
				}
				case 6u:
				{
					int num5;
					int num6;
					if (model.Length != 0)
					{
						num5 = 137858976;
						num6 = 137858976;
					}
					else
					{
						num5 = 1639097860;
						num6 = 1639097860;
					}
					num = num5 ^ ((int)num2 * -872818211);
					continue;
				}
				case 4u:
				{
					int num9;
					if (manufacturer.Length <= 24)
					{
						num = -822130193;
						num9 = -822130193;
					}
					else
					{
						num = -1981402299;
						num9 = -1981402299;
					}
					continue;
				}
				case 1u:
				{
					model = model.Trim();
					int num3;
					int num4;
					if (manufacturer.Length != 0)
					{
						num3 = 685494173;
						num4 = 685494173;
					}
					else
					{
						num3 = 1118876543;
						num4 = 1118876543;
					}
					num = num3 ^ ((int)num2 * -1528552031);
					continue;
				}
				case 8u:
					break;
				case 0u:
					return _003CModule_003E.smethod_2<string>(-835335648);
				case 2u:
					return _003CModule_003E.smethod_4<string>(1128158334);
				default:
					return null;
				case 5u:
					return _003CModule_003E.smethod_4<string>(-1480400247);
				case 7u:
					return _003CModule_003E.smethod_4<string>(-1745187946);
				}
				break;
			}
		}
	}

	public static TacDevice? Configured(TacEnvironment env)
	{
		return ConfiguredAt(ConfigPath(env));
	}

	public static TacDevice? ConfiguredAt(string path)
	{
		JsonObject jsonObject = Load(path, out var _)[_003CModule_003E.smethod_2<string>(-1914154445)] as JsonObject;
		string text2 = default;
		string text = default;
		while (true)
		{
			int num = 1932165375;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x68AACB43)) % 8)
				{
				case 7u:
				{
					int num6;
					int num7;
					if (text2 != null)
					{
						num6 = 806395120;
						num7 = 806395120;
					}
					else
					{
						num6 = 609649307;
						num7 = 609649307;
					}
					num = num6 ^ ((int)num2 * -1950701011);
					continue;
				}
				case 4u:
				{
					int num3;
					int num4;
					if (jsonObject != null)
					{
						num3 = -1640836587;
						num4 = -1640836587;
					}
					else
					{
						num3 = -1112067670;
						num4 = -1112067670;
					}
					num = num3 ^ ((int)num2 * -389987615);
					continue;
				}
				case 2u:
					text = Str(jsonObject, _003CModule_003E.smethod_5<string>(828505955));
					num = 1434204130;
					continue;
				case 1u:
				{
					text2 = Str(jsonObject, _003CModule_003E.smethod_3<string>(1983793026));
					int num5;
					if (text != null)
					{
						num = 2079268859;
						num5 = 2079268859;
					}
					else
					{
						num = 1660515924;
						num5 = 1660515924;
					}
					continue;
				}
				case 6u:
					break;
				default:
					return new TacDevice(text ?? TacDefault.Manufacturer, text2 ?? TacDefault.Model);
				case 3u:
					return null;
				case 5u:
					return null;
				}
				break;
			}
		}
	}

	public static TacDevice? LastStarted(TacEnvironment env)
	{
		try
		{
			string xml = File.ReadAllText(AboxPath(env));
			string text = GuestProperty(xml, _003CModule_003E.smethod_5<string>(-3584344));
			string text2 = GuestProperty(xml, _003CModule_003E.smethod_5<string>(-656118947));
			while (true)
			{
				int num = -684633553;
				while (true)
				{
					uint num2;
					object result;
					switch ((num2 = (uint)(num ^ -555203579)) % 4)
					{
					case 3u:
						if (text2 != null)
						{
							num = ((int)num2 * -106544230) ^ 0x10F0250E;
							continue;
						}
						goto IL_0081;
					case 2u:
						if (text != null)
						{
							num = ((int)num2 * -1297241497) ^ -191111456;
							continue;
						}
						goto IL_0081;
					case 0u:
						break;
					default:
						{
							result = new TacDevice(text, text2);
							goto IL_0082;
						}
						IL_0081:
						result = null;
						goto IL_0082;
						IL_0082:
						return (TacDevice?)result;
					}
					break;
				}
			}
		}
		catch
		{
			return null;
		}
	}

	public static void Apply(TacEnvironment env, TacDevice? device, Action<string> log)
	{
		ApplyAt(ConfigPath(env), BackupDir, device, log);
	}

	public static void ApplyAt(string path, string backupDir, TacDevice? device, Action<string> log)
	{
		if ((object)device != null)
		{
			goto IL_0159;
		}
		goto IL_0364;
		IL_0159:
		int num = 886899353;
		goto IL_02f2;
		IL_02f2:
		JsonObject jsonObject = default;
		string text = default;
		string path2 = default;
		bool bom = default;
		byte[] bytes = default;
		string s = default;
		while (true)
		{
			byte[] first;
			string obj;
			int num5;
			byte[] bytes2;
			string text2;
			uint num2;
			switch ((num2 = (uint)(num ^ 0xAA50AEC)) % 20)
			{
			case 18u:
				jsonObject.Remove(_003CModule_003E.smethod_5<string>(-476563251));
				num = 1569912127;
				continue;
			case 17u:
				device = new TacDevice(device.Manufacturer.Trim(), device.Model.Trim());
				num = (int)((num2 * 1837940366) ^ 0x6A508137);
				continue;
			case 16u:
			{
				int num8;
				int num9;
				if (text == null)
				{
					num8 = -502520728;
					num9 = -502520728;
				}
				else
				{
					num8 = -952809937;
					num9 = -952809937;
				}
				num = num8 ^ ((int)num2 * -1593803748);
				continue;
			}
			case 15u:
			{
				int num6;
				int num7;
				if (!File.Exists(path2))
				{
					num6 = 2063313494;
					num7 = 2063313494;
				}
				else
				{
					num6 = 842527694;
					num7 = 842527694;
				}
				num = num6 ^ (int)(num2 * 986110046);
				continue;
			}
			case 14u:
				if (!bom)
				{
					num = ((int)num2 * -372002693) ^ 0x53D25390;
					continue;
				}
				first = Encoding.UTF8.GetPreamble();
				goto IL_0392;
			case 13u:
				path2 = Path.Combine(backupDir, _003CModule_003E.smethod_3<string>(-85435960));
				num = 548175883;
				continue;
			case 10u:
				jsonObject = Load(path, out bom);
				Directory.CreateDirectory(backupDir);
				num = ((int)num2 * -1860212609) ^ 0x3494BB4B;
				continue;
			case 9u:
				TacEnvironment.Prune(backupDir, _003CModule_003E.smethod_4<string>(1995015475), 10);
				log(_003CModule_003E.smethod_6<string>(167472353));
				num = 1809229160;
				continue;
			case 8u:
				File.WriteAllBytes(path2, bytes);
				num = ((int)num2 * -434732552) ^ -1192192036;
				continue;
			case 7u:
				break;
			case 5u:
				text = Validate(device.Manufacturer, device.Model);
				num = ((int)num2 * -1668765992) ^ 0xBFFAFF0;
				continue;
			case 4u:
			{
				int num3;
				int num4;
				if ((object)device != null)
				{
					num3 = 470204513;
					num4 = 470204513;
				}
				else
				{
					num3 = 1813650010;
					num4 = 1813650010;
				}
				num = num3 ^ ((int)num2 * -1005726550);
				continue;
			}
			case 3u:
				s = jsonObject.ToJsonString(new JsonSerializerOptions
				{
					WriteIndented = true,
					Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
				});
				num = 580851126;
				continue;
			case 2u:
				bytes = File.ReadAllBytes(path);
				num = 299093722;
				continue;
			case 1u:
				jsonObject[_003CModule_003E.smethod_3<string>(784833028)] = new JsonObject
				{
					[_003CModule_003E.smethod_2<string>(1862104593)] = Squeeze(device.Model, '_'),
					[_003CModule_003E.smethod_5<string>(-1674647704)] = Squeeze(device.Manufacturer, null),
					[_003CModule_003E.smethod_5<string>(828505955)] = device.Manufacturer,
					[_003CModule_003E.smethod_6<string>(2066318232)] = device.Model
				};
				num = 1569912127;
				continue;
			case 0u:
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 1);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1273146422));
				defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, _003CModule_003E.smethod_4<string>(-1619862942));
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_6<string>(835451908));
				File.WriteAllBytes(Path.Combine(backupDir, defaultInterpolatedStringHandler.ToStringAndClear()), bytes);
				num = 2084013993;
				continue;
			}
			case 12u:
				goto IL_0364;
			default:
				first = Array.Empty<byte>();
				goto IL_0392;
			case 11u:
				throw new TacException(_003CModule_003E.smethod_6<string>(2071346216));
			case 19u:
				{
					throw new TacException(text);
				}
				IL_045d:
				TacLog.Write(_003CModule_003E.smethod_6<string>(152388401) + (((object)device != null) ? device.ToString() : _003CModule_003E.smethod_4<string>(-1675765289)));
				if ((object)device != null)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(20, 2);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_6<string>(2031122344));
					defaultInterpolatedStringHandler2.AppendFormatted(device.Manufacturer);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(1312633739));
					defaultInterpolatedStringHandler2.AppendFormatted(device.Model);
					defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_3<string>(-235419184));
					obj = defaultInterpolatedStringHandler2.ToStringAndClear();
				}
				else
				{
					obj = _003CModule_003E.smethod_2<string>(-815212737);
				}
				log(obj);
				num5 = 2072275675;
				goto IL_0515;
				IL_0515:
				while (true)
				{
					switch ((num2 = (uint)(num5 ^ 0xAA50AEC)) % 5)
					{
					case 3u:
						break;
					case 1u:
						File.WriteAllBytes(path, bytes);
						num5 = (int)((num2 * 326108224) ^ 0x3D36133A);
						continue;
					default:
						return;
					case 4u:
						goto IL_053b;
					case 0u:
						throw new TacException(_003CModule_003E.smethod_2<string>(-1942789104));
					case 2u:
						return;
					}
					break;
				}
				goto IL_045d;
				IL_0392:
				bytes2 = first.Concat(Encoding.UTF8.GetBytes(s)).ToArray();
				text2 = path + _003CModule_003E.smethod_3<string>(678389544);
				try
				{
					File.WriteAllBytes(text2, bytes2);
					File.Move(text2, path, overwrite: true);
				}
				catch (UnauthorizedAccessException)
				{
					TryDelete(text2);
					throw new TacException(_003CModule_003E.smethod_5<string>(-928893872));
				}
				catch (IOException ex2)
				{
					while (true)
					{
						int num10 = 840279181;
						while (true)
						{
							switch ((num2 = (uint)(num10 ^ 0xAA50AEC)) % 3)
							{
							case 2u:
								goto IL_03ec;
							case 0u:
								break;
							default:
								throw new TacException(_003CModule_003E.smethod_6<string>(2056262264) + ex2.Message + _003CModule_003E.smethod_5<string>(-922011110));
							}
							break;
							IL_03ec:
							TryDelete(text2);
							num10 = (int)(num2 * 1155390982) ^ -1869102494;
						}
					}
				}
				if (object.Equals(ConfiguredAt(path), device))
				{
					goto IL_045d;
				}
				goto IL_053b;
				IL_053b:
				num5 = 1537027212;
				goto IL_0515;
			}
			break;
		}
		goto IL_0159;
		IL_0364:
		int num11;
		if (!File.Exists(path))
		{
			num = 1203878691;
			num11 = 1203878691;
		}
		else
		{
			num = 1583189178;
			num11 = 1583189178;
		}
		goto IL_02f2;
	}

	private static string Squeeze(string value, char? space)
	{
		if (space.HasValue)
		{
			return value.Replace(' ', space.Value);
		}
		return value.Replace(_003CModule_003E.smethod_6<string>(1403119222), "");
	}

	private static JsonObject Load(string path, out bool bom)
	{
		byte[] array = File.ReadAllBytes(path);
		bom = array.Length >= 3 && array[0] == 239 && array[1] == 187 && array[2] == 191;
		try
		{
			ReadOnlySpan<byte> utf8Json = array.AsSpan(bom ? 3 : 0).ToArray();
			JsonDocumentOptions documentOptions = new JsonDocumentOptions
			{
				CommentHandling = JsonCommentHandling.Skip,
				AllowTrailingCommas = true
			};
			return (JsonNode.Parse(utf8Json, null, documentOptions) as JsonObject) ?? throw new TacException(_003CModule_003E.smethod_6<string>(-917582435));
		}
		catch (JsonException)
		{
			throw new TacException(_003CModule_003E.smethod_6<string>(-1213986052));
		}
	}

	private static string? Str(JsonObject o, string key)
	{
		if (o[key] is JsonValue jsonValue)
		{
			string value = default;
			while (true)
			{
				int num = 587446089;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x36A5250C)) % 5)
					{
					case 2u:
					{
						int num5;
						int num6;
						if (!jsonValue.TryGetValue<string>(out value))
						{
							num5 = -1695878539;
							num6 = -1695878539;
						}
						else
						{
							num5 = -1966570183;
							num6 = -1966570183;
						}
						num = num5 ^ (int)(num2 * 777121211);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if (!string.IsNullOrWhiteSpace(value))
						{
							num3 = -748777751;
							num4 = -748777751;
						}
						else
						{
							num3 = -806258638;
							num4 = -806258638;
						}
						num = num3 ^ ((int)num2 * -445171952);
						continue;
					}
					case 4u:
						break;
					default:
						return value;
					case 0u:
						goto end_IL_008c;
					}
					break;
				}
				continue;
				end_IL_008c:
				break;
			}
		}
		return null;
	}

	private static string? GuestProperty(string xml, string name)
	{
		Match match = Regex.Match(xml, _003CModule_003E.smethod_2<string>(-511842651) + Regex.Escape(name) + _003CModule_003E.smethod_5<string>(23946704));
		if (!match.Success)
		{
			return null;
		}
		return WebUtility.HtmlDecode(match.Groups[1].Value);
	}

	private static void TryDelete(string path)
	{
		try
		{
			File.Delete(path);
		}
		catch
		{
		}
	}
}
