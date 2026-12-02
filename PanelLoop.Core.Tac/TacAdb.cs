using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace PanelLoop.Core.Tac;

public sealed class TacAdb
{
	public readonly struct Result(int exit, string output)
	{
		public int Exit { get; } = exit;

		public string Output { get; } = output;
	}

	private static readonly string[] TacPortOwners = new string[2]
	{
		_003CModule_003E.smethod_3<string>(1802465078),
		_003CModule_003E.smethod_2<string>(1513076352)
	};

	private readonly TacEnvironment _env;

	private string _serial = _003CModule_003E.smethod_2<string>(-1501843037);

	internal const string SyncMark = "panelloop-synced";

	public string Serial => _serial;

	public TacAdb(TacEnvironment env)
	{
		while (true)
		{
			int num = 1070914989;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x8ED555F)) % 3)
				{
				case 1u:
					goto IL_0018;
				default:
					return;
				case 0u:
					break;
				case 2u:
					return;
				}
				break;
				IL_0018:
				_env = env;
				num = (int)((num2 * 1841020038) ^ 0x24EE614);
			}
		}
	}

	public void ConnectVerified(Action<string> log)
	{
		if (!_env.IsVmRunning())
		{
			goto IL_01d4;
		}
		goto IL_028c;
		IL_01d4:
		int num = 664553291;
		goto IL_0229;
		IL_0229:
		int num5 = default;
		Result result = default;
		int result2 = default;
		string text = default;
		bool flag = default;
		while (true)
		{
			uint num2;
			int num6;
			switch ((num2 = (uint)(num ^ 0x20ED493E)) % 20)
			{
			case 19u:
				num5++;
				num = 1264818641;
				continue;
			case 18u:
				break;
			case 16u:
				result = Run(8000, _003CModule_003E.smethod_4<string>(1130612340), Serial, _003CModule_003E.smethod_5<string>(1524992704));
				if (result.Exit == 0)
				{
					num = 1577560335;
					continue;
				}
				num6 = 0;
				goto IL_009d;
			case 15u:
			{
				int num7;
				int num8;
				if (result2 >= 31)
				{
					num7 = -1561734558;
					num8 = -1561734558;
				}
				else
				{
					num7 = -759182728;
					num8 = -759182728;
				}
				num = num7 ^ (int)(num2 * 2009143965);
				continue;
			}
			case 14u:
				goto IL_00d2;
			case 13u:
				num6 = (result.Output.Contains(_003CModule_003E.smethod_6<string>(-1535529589), StringComparison.OrdinalIgnoreCase) ? 1 : 0);
				goto IL_009d;
			case 11u:
				goto IL_010b;
			case 10u:
				goto IL_012b;
			case 9u:
				Thread.Sleep(2000);
				num = (int)(num2 * 1732653885) ^ -1832355959;
				continue;
			case 7u:
				goto IL_01a1;
			case 6u:
				_serial = text;
				num = ((int)num2 * -1595576582) ^ -1200072534;
				continue;
			case 5u:
				goto end_IL_0229;
			case 4u:
				flag = false;
				num5 = 0;
				num = (int)((num2 * 1463145158) ^ 0x6F015FD9);
				continue;
			case 3u:
				log(_003CModule_003E.smethod_6<string>(1681637854));
				num = 1492883554;
				continue;
			case 2u:
			{
				int num3;
				int num4;
				if (!flag)
				{
					num3 = 1554101422;
					num4 = 1554101422;
				}
				else
				{
					num3 = 162360275;
					num4 = 162360275;
				}
				num = num3 ^ (int)(num2 * 1442052243);
				continue;
			}
			default:
				return;
			case 0u:
				goto IL_028c;
			case 1u:
				throw new TacException(_003CModule_003E.smethod_6<string>(-1693455809));
			case 12u:
				throw new TacException(_003CModule_003E.smethod_2<string>(-2110711146));
			case 17u:
				throw new TacException(_003CModule_003E.smethod_4<string>(87428101));
			case 8u:
				return;
				IL_009d:
				flag = (byte)num6 != 0;
				num = 129487281;
				continue;
			}
			text = new TacBridge(_env).Discover();
			int num9;
			if (text == null)
			{
				num = 129487281;
				num9 = 129487281;
			}
			else
			{
				num = 1391254228;
				num9 = 1391254228;
			}
			continue;
			IL_01a1:
			int num10;
			if (!flag)
			{
				num = 1318678306;
				num10 = 1318678306;
			}
			else
			{
				num = 1465719596;
				num10 = 1465719596;
			}
			continue;
			IL_010b:
			int num11;
			if (num5 >= 3)
			{
				num = 1797837785;
				num11 = 1797837785;
			}
			else
			{
				num = 325069104;
				num11 = 325069104;
			}
			continue;
			IL_00d2:
			int num12;
			if (num5 <= 0)
			{
				num = 2116068392;
				num12 = 2116068392;
			}
			else
			{
				num = 1894371595;
				num12 = 1894371595;
			}
			continue;
			IL_012b:
			int num13;
			if (!int.TryParse(Shell(_003CModule_003E.smethod_6<string>(41772753), _003CModule_003E.smethod_6<string>(-224462960)).Output.Trim(), out result2))
			{
				num = 413258831;
				num13 = 413258831;
			}
			else
			{
				num = 1667842269;
				num13 = 1667842269;
			}
			continue;
			end_IL_0229:
			break;
		}
		goto IL_01d4;
		IL_028c:
		TacConfigStore.RequireAdbReachable(_env);
		EnsureServer();
		num = 102943506;
		goto IL_0229;
	}

	public Result Shell(params string[] args)
	{
		Result result = Run(30000, ShellArgs(args));
		while (true)
		{
			int num = -1362722291;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -291485261)) % 5)
				{
				case 4u:
				{
					int num5;
					int num6;
					if (!TacBridge.LostConnection(result.Output))
					{
						num5 = 523175670;
						num6 = 523175670;
					}
					else
					{
						num5 = 1201713189;
						num6 = 1201713189;
					}
					num = num5 ^ (int)(num2 * 856020317);
					continue;
				}
				case 2u:
				{
					int num3;
					int num4;
					if (Reconnect())
					{
						num3 = -562394441;
						num4 = -562394441;
					}
					else
					{
						num3 = -249770688;
						num4 = -249770688;
					}
					num = num3 ^ ((int)num2 * -630987277);
					continue;
				}
				case 0u:
					break;
				default:
					return Run(30000, ShellArgs(args));
				case 3u:
					return result;
				}
				break;
			}
		}
	}

	private string[] ShellArgs(string[] args)
	{
		List<string> list = new List<string>();
		list.Add(_003CModule_003E.smethod_4<string>(1130612340));
		list.Add(Serial);
		list.Add(_003CModule_003E.smethod_2<string>(-1137734256));
		list.AddRange(args);
		return list.ToArray();
	}

	public bool IsRunning(string package)
	{
		Result result = Shell(_003CModule_003E.smethod_2<string>(-1777364961), package);
		if (result.Exit == 0)
		{
			return Regex.IsMatch(result.Output, _003CModule_003E.smethod_4<string>(-1827521291));
		}
		return false;
	}

	public void ForceStop(string package)
	{
		Shell(_003CModule_003E.smethod_2<string>(-10157889), _003CModule_003E.smethod_5<string>(-1879802777), package);
	}

	public void Sync()
	{
		Result result = Run(120000, _003CModule_003E.smethod_5<string>(450677948), Serial, _003CModule_003E.smethod_2<string>(-1137734256), _003CModule_003E.smethod_3<string>(122985025));
		if (TacBridge.LostConnection(result.Output))
		{
			goto IL_00b1;
		}
		goto IL_0181;
		IL_00b1:
		int num = 803342361;
		goto IL_013c;
		IL_013c:
		while (true)
		{
			uint num2;
			string message;
			switch ((num2 = (uint)(num ^ 0x79268BB8)) % 9)
			{
			case 6u:
				break;
			case 4u:
				if (result.Exit != -1)
				{
					num = 2121709867;
					continue;
				}
				message = _003CModule_003E.smethod_3<string>(-1140938834);
				goto IL_01a5;
			case 3u:
				goto end_IL_013c;
			case 2u:
				Thread.Sleep(1000);
				num = 573890527;
				continue;
			case 1u:
			{
				int num3;
				int num4;
				if (Reconnect())
				{
					num3 = -691808668;
					num4 = -691808668;
				}
				else
				{
					num3 = -124755682;
					num4 = -124755682;
				}
				num = num3 ^ (int)(num2 * 1843592444);
				continue;
			}
			case 0u:
				result = Run(120000, _003CModule_003E.smethod_2<string>(-711313786), Serial, _003CModule_003E.smethod_2<string>(-1137734256), _003CModule_003E.smethod_3<string>(122985025));
				num = 1689677666;
				continue;
			default:
				return;
			case 7u:
				goto IL_0181;
			case 5u:
				message = _003CModule_003E.smethod_3<string>(-1445371265);
				goto IL_01a5;
			case 8u:
				return;
				IL_01a5:
				throw new TacException(message);
			}
			int num5;
			if (!result.Output.Contains(_003CModule_003E.smethod_3<string>(1301592382), StringComparison.Ordinal))
			{
				num = 601285017;
				num5 = 601285017;
			}
			else
			{
				num = 168752462;
				num5 = 168752462;
			}
			continue;
			end_IL_013c:
			break;
		}
		goto IL_00b1;
		IL_0181:
		int num6;
		if (result.Exit != 0)
		{
			num = 601285017;
			num6 = 601285017;
		}
		else
		{
			num = 853377549;
			num6 = 853377549;
		}
		goto IL_013c;
	}

	public bool TrySync(int timeoutMs)
	{
		Result result = Run(timeoutMs, _003CModule_003E.smethod_4<string>(1130612340), Serial, _003CModule_003E.smethod_2<string>(-1137734256), _003CModule_003E.smethod_4<string>(-276878744));
		if (result.Exit == 0)
		{
			return result.Output.Contains(_003CModule_003E.smethod_4<string>(1888728415), StringComparison.Ordinal);
		}
		return false;
	}

	public bool Exists(string remote)
	{
		Result result = Shell(_003CModule_003E.smethod_4<string>(1553283297), remote);
		while (true)
		{
			int num = 767842113;
			while (true)
			{
				uint num2;
				int num3;
				switch ((num2 = (uint)(num ^ 0x6BEEFE0)) % 4)
				{
				case 1u:
				{
					int num4;
					if (result.Exit == 0)
					{
						num3 = -755474922;
						num4 = -755474922;
					}
					else
					{
						num3 = -1061185488;
						num4 = -1061185488;
					}
					goto IL_003f;
				}
				case 3u:
					break;
				case 0u:
					return !result.Output.Contains(_003CModule_003E.smethod_4<string>(602873567), StringComparison.OrdinalIgnoreCase);
				default:
					return false;
				}
				break;
				IL_003f:
				num = num3 ^ ((int)num2 * -1672800510);
			}
		}
	}

	public bool CanRead(string remote)
	{
		return Shell(_003CModule_003E.smethod_4<string>(1324742620) + remote + _003CModule_003E.smethod_5<string>(-325626352)).Output.Contains(_003CModule_003E.smethod_5<string>(-884941726), StringComparison.Ordinal);
	}

	public (uint Inode, long Size, long MTime)? Stat(string remote)
	{
		Match match = Regex.Match(Shell(_003CModule_003E.smethod_5<string>(326908251) + remote + _003CModule_003E.smethod_4<string>(-1777136578)).Output, _003CModule_003E.smethod_3<string>(2086544868), RegexOptions.Multiline);
		if (!match.Success)
		{
			(uint, long, long)? result = default;
			while (true)
			{
				int num = -749340580;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1892159958)) % 4)
					{
					case 2u:
						result = null;
						num = ((int)num2 * -510461535) ^ -955117855;
						continue;
					case 0u:
						break;
					case 1u:
						return result;
					default:
						goto end_IL_0082;
					}
					break;
				}
				continue;
				end_IL_0082:
				break;
			}
		}
		return (uint.Parse(match.Groups[1].Value), long.Parse(match.Groups[2].Value), long.Parse(match.Groups[3].Value));
	}

	public string Sha256(string remote)
	{
		Result result = Shell(_003CModule_003E.smethod_5<string>(606565938), remote);
		Match match = default;
		while (true)
		{
			int num = -1140600156;
			while (true)
			{
				switch ((uint)(num ^ -1954241906) % 4u)
				{
				case 2u:
				{
					match = Regex.Match(result.Output, _003CModule_003E.smethod_6<string>(-1196180271));
					int num2;
					if (!match.Success)
					{
						num = -1982794353;
						num2 = -1982794353;
					}
					else
					{
						num = -348998675;
						num2 = -348998675;
					}
					continue;
				}
				case 0u:
					break;
				case 1u:
					return "";
				default:
					return match.Value.ToUpperInvariant();
				}
				break;
			}
		}
	}

	public void Pull(string remote, string local)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(local));
		Result result = default;
		while (true)
		{
			int num = 1760681237;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7B4A0A56)) % 7)
				{
				case 6u:
				{
					result = Run(60000, _003CModule_003E.smethod_5<string>(450677948), Serial, _003CModule_003E.smethod_2<string>(-227993960), remote, local);
					int num7;
					if (!File.Exists(local))
					{
						num = 1579581458;
						num7 = 1579581458;
					}
					else
					{
						num = 656504599;
						num7 = 656504599;
					}
					continue;
				}
				case 4u:
				{
					int num5;
					int num6;
					if (File.Exists(local))
					{
						num5 = 507113469;
						num6 = 507113469;
					}
					else
					{
						num5 = 221555678;
						num6 = 221555678;
					}
					num = num5 ^ (int)(num2 * 1268079132);
					continue;
				}
				case 3u:
				{
					int num3;
					int num4;
					if (new FileInfo(local).Length != 0L)
					{
						num3 = -746624110;
						num4 = -746624110;
					}
					else
					{
						num3 = -1579002620;
						num4 = -1579002620;
					}
					num = num3 ^ (int)(num2 * 1104163222);
					continue;
				}
				case 0u:
					File.Delete(local);
					num = ((int)num2 * -1918206576) ^ 0x299060FA;
					continue;
				default:
					return;
				case 2u:
					break;
				case 5u:
					throw new TacException(_003CModule_003E.smethod_6<string>(145054262) + Short(result.Output));
				case 1u:
					return;
				}
				break;
			}
		}
	}

	public void PushVerified(string local, string remote, string expectedSha, string originalFile, string originalSha)
	{
		Run(60000, _003CModule_003E.smethod_3<string>(-1010236771), Serial, _003CModule_003E.smethod_5<string>(1476089467), local, remote);
		if (Sha256(remote).Equals(expectedSha, StringComparison.OrdinalIgnoreCase))
		{
			goto IL_00c2;
		}
		goto IL_01be;
		IL_00c2:
		int num = -2109018708;
		goto IL_0179;
		IL_0179:
		while (true)
		{
			uint num2;
			string message;
			switch ((num2 = (uint)(num ^ -1916768890)) % 12)
			{
			case 11u:
				KeepWritableByGame(remote);
				num = ((int)num2 * -28564757) ^ 0x17922012;
				continue;
			case 10u:
				Shell(_003CModule_003E.smethod_2<string>(1636126736), _003CModule_003E.smethod_3<string>(148017945), _003CModule_003E.smethod_5<string>(2104956364));
				num = -2039204791;
				continue;
			case 9u:
				KeepWritableByGame(remote);
				num = ((int)num2 * -1267444512) ^ -1434064390;
				continue;
			case 8u:
				break;
			case 7u:
			{
				int num3;
				int num4;
				if (Sha256(remote).Equals(expectedSha, StringComparison.OrdinalIgnoreCase))
				{
					num3 = 96876439;
					num4 = 96876439;
				}
				else
				{
					num3 = 650228819;
					num4 = 650228819;
				}
				num = num3 ^ ((int)num2 * -1770456810);
				continue;
			}
			case 4u:
				if (!Sha256(remote).Equals(originalSha, StringComparison.OrdinalIgnoreCase))
				{
					num = ((int)num2 * -1232062967) ^ 0x4826CCC3;
					continue;
				}
				message = _003CModule_003E.smethod_2<string>(2082485136);
				goto IL_0292;
			case 3u:
				Run(60000, _003CModule_003E.smethod_4<string>(1130612340), Serial, _003CModule_003E.smethod_6<string>(-1475441220), originalFile, remote);
				num = -516102257;
				continue;
			case 2u:
				KeepWritableByGame(remote);
				num = (int)((num2 * 1170233780) ^ 0x76687660);
				continue;
			case 0u:
				goto IL_01be;
			case 1u:
				return;
			default:
				message = _003CModule_003E.smethod_3<string>(-964076869);
				goto IL_0292;
			case 6u:
				return;
				IL_0292:
				throw new TacException(message);
			}
			break;
		}
		goto IL_00c2;
		IL_01be:
		Run(60000, _003CModule_003E.smethod_2<string>(-711313786), Serial, _003CModule_003E.smethod_6<string>(-1475441220), local, _003CModule_003E.smethod_5<string>(2104956364));
		string[] array = new string[1];
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-1468952504));
		defaultInterpolatedStringHandler.AppendFormatted(_003CModule_003E.smethod_6<string>(-1728651697));
		defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-1996689712));
		defaultInterpolatedStringHandler.AppendFormatted(remote);
		defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(1653684787));
		array[0] = defaultInterpolatedStringHandler.ToStringAndClear();
		Shell(array);
		num = -1118473208;
		goto IL_0179;
	}

	public void CreateVerified(string local, string remote, string expectedSha)
	{
		Run(60000, _003CModule_003E.smethod_4<string>(1130612340), Serial, _003CModule_003E.smethod_3<string>(-1991629522), local, remote);
		while (true)
		{
			int num = -2105505572;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -809693185)) % 5)
				{
				case 3u:
				{
					int num3;
					int num4;
					if (!Sha256(remote).Equals(expectedSha, StringComparison.OrdinalIgnoreCase))
					{
						num3 = 1024627069;
						num4 = 1024627069;
					}
					else
					{
						num3 = 1608501292;
						num4 = 1608501292;
					}
					num = num3 ^ ((int)num2 * -1158924154);
					continue;
				}
				case 1u:
					KeepWritableByGame(remote);
					num = ((int)num2 * -400913945) ^ -976159311;
					continue;
				case 4u:
					break;
				default:
					Shell(_003CModule_003E.smethod_3<string>(-418592953), _003CModule_003E.smethod_2<string>(1209706266), remote);
					throw new TacException(_003CModule_003E.smethod_3<string>(-1641382938));
				case 2u:
					return;
				}
				break;
			}
		}
	}

	private void KeepWritableByGame(string remote)
	{
		Shell(_003CModule_003E.smethod_5<string>(1396635762), _003CModule_003E.smethod_6<string>(-1555146647), remote);
	}

	public Result StreamFolder(string localFolder, string remoteParent, int timeoutMs)
	{
		if (!File.Exists(_env.Adb))
		{
			goto IL_001b;
		}
		goto IL_018a;
		IL_001b:
		int num = -576889680;
		goto IL_0150;
		IL_0150:
		string item = default;
		string[] array2 = default;
		int num3 = default;
		ProcessStartInfo processStartInfo = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -199588416)) % 9)
			{
			case 8u:
				break;
			case 7u:
				goto IL_0025;
			case 5u:
				item = array2[num3];
				num = -1287535124;
				continue;
			case 3u:
			{
				processStartInfo.Environment[_003CModule_003E.smethod_5<string>(81544355)] = _003CModule_003E.smethod_4<string>(-828571232);
				string[] array = new string[4]
				{
					_003CModule_003E.smethod_3<string>(-1010236771),
					Serial,
					_003CModule_003E.smethod_2<string>(-1207956177),
					null
				};
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(34, 3);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-1015339494));
				defaultInterpolatedStringHandler.AppendFormatted(remoteParent);
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_3<string>(-397037379));
				defaultInterpolatedStringHandler.AppendFormatted(_003CModule_003E.smethod_3<string>(888013462));
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_5<string>(-1660642142));
				defaultInterpolatedStringHandler.AppendFormatted(_003CModule_003E.smethod_3<string>(1237057113));
				array[3] = defaultInterpolatedStringHandler.ToStringAndClear();
				array2 = array;
				num3 = 0;
				num = -230284920;
				continue;
			}
			case 1u:
				num = (int)((num2 * 589842119) ^ 0x55DA56E);
				continue;
			case 0u:
				processStartInfo.ArgumentList.Add(item);
				num3++;
				num = (int)(num2 * 788844634) ^ -2120578578;
				continue;
			case 6u:
				goto IL_018a;
			default:
				goto IL_021f;
			case 4u:
				throw new TacException(_003CModule_003E.smethod_6<string>(-1256021201));
			}
			break;
			IL_0025:
			int num4;
			if (num3 >= array2.Length)
			{
				num = -603485149;
				num4 = -603485149;
			}
			else
			{
				num = -362529190;
				num4 = -362529190;
			}
		}
		goto IL_001b;
		IL_018a:
		Shell(_003CModule_003E.smethod_6<string>(-1254457363), _003CModule_003E.smethod_4<string>(-73526544), _003CModule_003E.smethod_2<string>(-1878349478), _003CModule_003E.smethod_4<string>(-1280127193));
		processStartInfo = new ProcessStartInfo(_env.Adb)
		{
			UseShellExecute = false,
			RedirectStandardInput = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			CreateNoWindow = true,
			WorkingDirectory = Path.GetDirectoryName(_env.Adb)
		};
		num = -1257212642;
		goto IL_0150;
		IL_021f:
		Process p = Process.Start(processStartInfo) ?? throw new TacException(_003CModule_003E.smethod_4<string>(1872136718));
		try
		{
			StringBuilder output = new StringBuilder();
			Result result2 = default;
			string text = default;
			StringBuilder obj = default;
			while (true)
			{
				int num5 = -29822411;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num5 ^ -199588416)) % 4)
					{
					case 3u:
						p.ErrorDataReceived += (object sender, DataReceivedEventArgs e) =>
						{
							StringBuilder obj3 = default;
							if (e.Data != null)
							{
								while (true)
								{
									int num21 = 103043383;
									while (true)
									{
										uint num22;
										switch ((num22 = (uint)(num21 ^ 0x603AC85D)) % 3)
										{
										case 1u:
											goto IL_000d;
										case 2u:
											break;
										default:
										{
											bool lockTaken2 = false;
											try
											{
												Monitor.Enter(obj3, ref lockTaken2);
												output.AppendLine(e.Data);
												return;
											}
											finally
											{
												if (lockTaken2)
												{
													while (true)
													{
														IL_0098:
														int num23 = 1407475671;
														while (true)
														{
															switch ((num22 = (uint)(num23 ^ 0x603AC85D)) % 3)
															{
															case 1u:
																goto IL_0068;
															default:
																goto end_IL_007b;
															case 0u:
																break;
															case 2u:
																goto end_IL_007b;
															}
															goto IL_0098;
															IL_0068:
															Monitor.Exit(obj3);
															num23 = ((int)num22 * -1721784705) ^ -474392285;
															continue;
															end_IL_007b:
															break;
														}
														break;
													}
												}
											}
										}
										}
										break;
										IL_000d:
										obj3 = output;
										num21 = (int)((num22 * 1090303047) ^ 0x1F391447);
									}
								}
							}
						};
						p.BeginOutputReadLine();
						num5 = ((int)num2 * -2050247823) ^ 0x7ADF681D;
						continue;
					case 1u:
						p.OutputDataReceived += (object sender, DataReceivedEventArgs e) =>
						{
							if (e.Data != null)
							{
								StringBuilder obj3 = output;
								bool lockTaken2 = false;
								try
								{
									Monitor.Enter(obj3, ref lockTaken2);
									while (true)
									{
										int num21 = 1907857624;
										while (true)
										{
											uint num22;
											switch ((num22 = (uint)(num21 ^ 0x53C8265B)) % 3)
											{
											case 2u:
												goto IL_001e;
											default:
												return;
											case 0u:
												break;
											case 1u:
												return;
											}
											break;
											IL_001e:
											output.AppendLine(e.Data);
											num21 = (int)((num22 * 808411045) ^ 0x305C6062);
										}
									}
								}
								finally
								{
									if (lockTaken2)
									{
										while (true)
										{
											IL_0098:
											int num23 = 1557654004;
											while (true)
											{
												uint num22;
												switch ((num22 = (uint)(num23 ^ 0x53C8265B)) % 3)
												{
												case 2u:
													goto IL_0068;
												default:
													goto end_IL_007b;
												case 0u:
													break;
												case 1u:
													goto end_IL_007b;
												}
												goto IL_0098;
												IL_0068:
												Monitor.Exit(obj3);
												num23 = (int)((num22 * 727783668) ^ 0x6378706C);
												continue;
												end_IL_007b:
												break;
											}
											break;
										}
									}
								}
							}
						};
						num5 = ((int)num2 * -842139019) ^ 0x398557A2;
						continue;
					case 0u:
						break;
					default:
						p.BeginErrorReadLine();
						try
						{
							System.IO.Stream baseStream = p.StandardInput.BaseStream;
							try
							{
								TacTar.WriteFolder(localFolder, baseStream);
							}
							finally
							{
								if (baseStream != null)
								{
									while (true)
									{
										IL_032c:
										int num6 = -755691412;
										while (true)
										{
											switch ((num2 = (uint)(num6 ^ -199588416)) % 3)
											{
											case 1u:
												goto IL_02f9;
											default:
												goto end_IL_030e;
											case 2u:
												break;
											case 0u:
												goto end_IL_030e;
											}
											goto IL_032c;
											IL_02f9:
											((IDisposable)baseStream).Dispose();
											num6 = (int)(num2 * 1296861597) ^ -1923863766;
											continue;
											end_IL_030e:
											break;
										}
										break;
									}
								}
							}
						}
						catch (IOException ex)
						{
							while (true)
							{
								IL_0371:
								int num7 = -501348048;
								while (true)
								{
									switch ((num2 = (uint)(num7 ^ -199588416)) % 3)
									{
									case 1u:
										goto IL_033d;
									case 0u:
										break;
									default:
									{
										bool lockTaken = false;
										try
										{
											Monitor.Enter(obj, ref lockTaken);
											while (true)
											{
												IL_03cb:
												int num8 = -1419154361;
												while (true)
												{
													switch ((num2 = (uint)(num8 ^ -199588416)) % 3)
													{
													case 2u:
														goto IL_0386;
													default:
														goto end_IL_03ad;
													case 0u:
														break;
													case 1u:
														goto end_IL_03ad;
													}
													goto IL_03cb;
													IL_0386:
													output.AppendLine(_003CModule_003E.smethod_5<string>(-628347861) + ex.Message);
													num8 = -1306321571;
													continue;
													end_IL_03ad:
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
													IL_040d:
													int num9 = -1604406325;
													while (true)
													{
														switch ((num2 = (uint)(num9 ^ -199588416)) % 3)
														{
														case 1u:
															goto IL_03da;
														default:
															goto end_IL_03ef;
														case 0u:
															break;
														case 2u:
															goto end_IL_03ef;
														}
														goto IL_040d;
														IL_03da:
														Monitor.Exit(obj);
														num9 = ((int)num2 * -306608947) ^ 0x437AECA4;
														continue;
														end_IL_03ef:
														break;
													}
													break;
												}
											}
										}
										goto end_IL_0353;
									}
									}
									goto IL_0371;
									IL_033d:
									obj = output;
									num7 = (int)((num2 * 261215234) ^ 0x6DE415AC);
									continue;
									end_IL_0353:
									break;
								}
								break;
							}
						}
						if (!p.WaitForExit(timeoutMs))
						{
							try
							{
								p.Kill();
							}
							catch
							{
							}
							return new Result(-1, _003CModule_003E.smethod_3<string>(-832171873));
						}
						while (true)
						{
							Task.Run(() =>
							{
								p.WaitForExit();
							}).Wait(3000);
							string s = "";
							int num10 = 0;
							int num11 = -497934406;
							while (true)
							{
								switch ((num2 = (uint)(num11 ^ -199588416)) % 9)
								{
								case 8u:
									num11 = -1471151977;
									continue;
								case 7u:
									result2 = Shell(_003CModule_003E.smethod_3<string>(1500009921));
									num11 = -539538141;
									continue;
								case 4u:
								{
									int num19;
									if (num10 >= 30)
									{
										num11 = -2065714754;
										num19 = -2065714754;
									}
									else
									{
										num11 = -1388492501;
										num19 = -1388492501;
									}
									continue;
								}
								case 3u:
									text = result2.Output.Trim();
									num11 = ((int)num2 * -1088668698) ^ -1143345620;
									continue;
								case 2u:
									Thread.Sleep(1000);
									num10++;
									num11 = -497934406;
									continue;
								case 1u:
								{
									int num17;
									int num18;
									if ((s = result2.Output.Trim()).Length != 0)
									{
										num17 = 263822220;
										num18 = 263822220;
									}
									else
									{
										num17 = 1271361157;
										num18 = 1271361157;
									}
									num11 = num17 ^ (int)(num2 * 238972873);
									continue;
								}
								case 0u:
									result2 = Shell(_003CModule_003E.smethod_3<string>(-1813564624));
									num11 = -1790312350;
									continue;
								case 5u:
									break;
								default:
								{
									Shell(_003CModule_003E.smethod_2<string>(1636126736), _003CModule_003E.smethod_6<string>(363068851), _003CModule_003E.smethod_2<string>(-1878349478), _003CModule_003E.smethod_3<string>(888013462));
									obj = output;
									bool lockTaken = false;
									try
									{
										Monitor.Enter(obj, ref lockTaken);
										while (true)
										{
											int num12 = -1816182819;
											while (true)
											{
												int num13;
												switch ((num2 = (uint)(num12 ^ -199588416)) % 6)
												{
												case 5u:
												{
													if (!int.TryParse(s, out var result))
													{
														num12 = -1209581992;
														continue;
													}
													num13 = result;
													goto IL_0692;
												}
												case 4u:
													output.AppendLine(text);
													num12 = (int)(num2 * 1533148176) ^ -1366980371;
													continue;
												case 3u:
												{
													int num14;
													int num15;
													if (text.Length <= 0)
													{
														num14 = 299972214;
														num15 = 299972214;
													}
													else
													{
														num14 = 355825015;
														num15 = 355825015;
													}
													num12 = num14 ^ ((int)num2 * -912770345);
													continue;
												}
												case 2u:
													if (p.ExitCode == 0)
													{
														num12 = ((int)num2 * -725524525) ^ 0x2B2EB227;
														continue;
													}
													num13 = p.ExitCode;
													goto IL_0692;
												case 0u:
													break;
												default:
													{
														num13 = -2;
														goto IL_0692;
													}
													IL_0692:
													if (num13 == -2)
													{
														output.AppendLine(_003CModule_003E.smethod_2<string>(-260699512));
													}
													return new Result(num13, output.ToString().Trim());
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
												IL_0702:
												int num16 = -1601469500;
												while (true)
												{
													switch ((num2 = (uint)(num16 ^ -199588416)) % 3)
													{
													case 2u:
														goto IL_06cf;
													default:
														goto end_IL_06e4;
													case 0u:
														break;
													case 1u:
														goto end_IL_06e4;
													}
													goto IL_0702;
													IL_06cf:
													Monitor.Exit(obj);
													num16 = (int)(num2 * 289861491) ^ -163899313;
													continue;
													end_IL_06e4:
													break;
												}
												break;
											}
										}
									}
								}
								}
								break;
							}
						}
					}
					break;
				}
			}
		}
		finally
		{
			if (p != null)
			{
				while (true)
				{
					IL_075f:
					int num20 = -801577184;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num20 ^ -199588416)) % 3)
						{
						case 2u:
							goto IL_0728;
						default:
							goto end_IL_0741;
						case 0u:
							break;
						case 1u:
							goto end_IL_0741;
						}
						goto IL_075f;
						IL_0728:
						((IDisposable)p).Dispose();
						num20 = ((int)num2 * -959910027) ^ -1164384492;
						continue;
						end_IL_0741:
						break;
					}
					break;
				}
			}
		}
	}

	public Result Run(int timeoutMs, params string[] args)
	{
		int num7 = default;
		string[] array = default;
		ProcessStartInfo processStartInfo = default;
		Process p;
		StringBuilder output;
		Result result = default;
		StringBuilder obj2 = default;
		while (true)
		{
			int num = 339934895;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x19AE7567)) % 11)
				{
				case 9u:
					num7 = 0;
					num = (int)(num2 * 1108640488) ^ -459237576;
					continue;
				case 8u:
				{
					string item = array[num7];
					processStartInfo.ArgumentList.Add(item);
					num = 1084990813;
					continue;
				}
				case 6u:
					num7++;
					num = (int)((num2 * 2129724038) ^ 0x5CAAE414);
					continue;
				case 4u:
					processStartInfo = new ProcessStartInfo(_env.Adb)
					{
						UseShellExecute = false,
						RedirectStandardOutput = true,
						RedirectStandardError = true,
						CreateNoWindow = true,
						WorkingDirectory = Path.GetDirectoryName(_env.Adb)
					};
					num = 975286252;
					continue;
				case 3u:
					array = args;
					num = ((int)num2 * -859827167) ^ -128469701;
					continue;
				case 2u:
				{
					int num8;
					if (num7 >= array.Length)
					{
						num = 1651872158;
						num8 = 1651872158;
					}
					else
					{
						num = 699049984;
						num8 = 699049984;
					}
					continue;
				}
				case 1u:
				{
					int num9;
					int num10;
					if (!File.Exists(_env.Adb))
					{
						num9 = -443607290;
						num10 = -443607290;
					}
					else
					{
						num9 = -783189578;
						num10 = -783189578;
					}
					num = num9 ^ ((int)num2 * -509025529);
					continue;
				}
				case 0u:
					processStartInfo.Environment[_003CModule_003E.smethod_4<string>(350379175)] = _003CModule_003E.smethod_6<string>(589328131);
					num = 1325375101;
					continue;
				case 5u:
					break;
				case 7u:
					throw new TacException(_003CModule_003E.smethod_4<string>(1763395652));
				default:
					p = Process.Start(processStartInfo) ?? throw new TacException(_003CModule_003E.smethod_5<string>(-542011394));
					try
					{
						output = new StringBuilder();
						while (true)
						{
							IL_0247:
							int num3 = 1205039879;
							while (true)
							{
								int num4;
								switch ((num2 = (uint)(num3 ^ 0x19AE7567)) % 5)
								{
								case 2u:
									p.ErrorDataReceived += (object sender, DataReceivedEventArgs e) =>
									{
										if (e.Data != null)
										{
											StringBuilder obj3 = output;
											bool lockTaken2 = false;
											try
											{
												Monitor.Enter(obj3, ref lockTaken2);
												output.AppendLine(e.Data);
											}
											finally
											{
												if (lockTaken2)
												{
													while (true)
													{
														IL_0062:
														int num11 = 151352767;
														while (true)
														{
															uint num12;
															switch ((num12 = (uint)(num11 ^ 0x38390B9E)) % 3)
															{
															case 1u:
																goto IL_0032;
															default:
																goto end_IL_0045;
															case 2u:
																break;
															case 0u:
																goto end_IL_0045;
															}
															goto IL_0062;
															IL_0032:
															Monitor.Exit(obj3);
															num11 = (int)(num12 * 1212469101) ^ -1802724467;
															continue;
															end_IL_0045:
															break;
														}
														break;
													}
												}
											}
										}
									};
									p.BeginOutputReadLine();
									num3 = (int)((num2 * 406995367) ^ 0x63D2EFAF);
									continue;
								case 1u:
									p.OutputDataReceived += (object sender, DataReceivedEventArgs e) =>
									{
										StringBuilder obj3 = default;
										if (e.Data != null)
										{
											while (true)
											{
												int num11 = -2106082774;
												while (true)
												{
													uint num12;
													switch ((num12 = (uint)(num11 ^ -1386259128)) % 3)
													{
													case 2u:
														goto IL_000d;
													case 0u:
														break;
													default:
													{
														bool lockTaken2 = false;
														try
														{
															Monitor.Enter(obj3, ref lockTaken2);
															output.AppendLine(e.Data);
															return;
														}
														finally
														{
															if (lockTaken2)
															{
																while (true)
																{
																	IL_0098:
																	int num13 = -907801263;
																	while (true)
																	{
																		switch ((num12 = (uint)(num13 ^ -1386259128)) % 3)
																		{
																		case 2u:
																			goto IL_0068;
																		default:
																			goto end_IL_007b;
																		case 0u:
																			break;
																		case 1u:
																			goto end_IL_007b;
																		}
																		goto IL_0098;
																		IL_0068:
																		Monitor.Exit(obj3);
																		num13 = (int)((num12 * 888440282) ^ 0x37BAC8C4);
																		continue;
																		end_IL_007b:
																		break;
																	}
																	break;
																}
															}
														}
													}
													}
													break;
													IL_000d:
													obj3 = output;
													num11 = (int)((num12 * 407653797) ^ 0xF2BF544);
												}
											}
										}
									};
									num3 = ((int)num2 * -1581099099) ^ -156339781;
									continue;
								case 0u:
									p.BeginErrorReadLine();
									num3 = (int)(num2 * 456583069) ^ -730448373;
									continue;
								case 3u:
									break;
								default:
									{
										if (!p.WaitForExit(timeoutMs))
										{
											try
											{
												p.Kill();
											}
											catch
											{
											}
											result = new Result(-1, _003CModule_003E.smethod_2<string>(-2027906584));
											goto IL_027e;
										}
										goto IL_02a5;
									}
									IL_02a5:
									Task.Run(() =>
									{
										p.WaitForExit();
									}).Wait(3000);
									obj2 = output;
									num4 = 327618321;
									goto IL_0283;
									IL_0283:
									switch ((num2 = (uint)(num4 ^ 0x19AE7567)) % 4)
									{
									case 0u:
										break;
									case 3u:
										goto IL_02a5;
									default:
									{
										bool lockTaken = false;
										try
										{
											Monitor.Enter(obj2, ref lockTaken);
											result = new Result(p.ExitCode, output.ToString().Trim());
										}
										finally
										{
											if (lockTaken)
											{
												while (true)
												{
													IL_033c:
													int num5 = 1570480719;
													while (true)
													{
														switch ((num2 = (uint)(num5 ^ 0x19AE7567)) % 3)
														{
														case 1u:
															goto IL_0309;
														default:
															goto end_IL_031e;
														case 2u:
															break;
														case 0u:
															goto end_IL_031e;
														}
														goto IL_033c;
														IL_0309:
														Monitor.Exit(obj2);
														num5 = ((int)num2 * -1615269972) ^ -1332851967;
														continue;
														end_IL_031e:
														break;
													}
													break;
												}
											}
										}
										goto end_IL_0221;
									}
									case 1u:
										goto end_IL_0221;
									}
									goto IL_027e;
									IL_027e:
									num4 = 1540286038;
									goto IL_0283;
								}
								goto IL_0247;
								continue;
								end_IL_0221:
								break;
							}
							break;
						}
					}
					finally
					{
						if (p != null)
						{
							while (true)
							{
								IL_0387:
								int num6 = 1368674697;
								while (true)
								{
									switch ((num2 = (uint)(num6 ^ 0x19AE7567)) % 3)
									{
									case 2u:
										goto IL_0350;
									default:
										goto end_IL_0369;
									case 0u:
										break;
									case 1u:
										goto end_IL_0369;
									}
									goto IL_0387;
									IL_0350:
									((IDisposable)p).Dispose();
									num6 = ((int)num2 * -470315452) ^ 0x734C6632;
									continue;
									end_IL_0369:
									break;
								}
								break;
							}
						}
					}
					return result;
				}
				break;
			}
		}
	}

	public bool WriteFile(string remote, byte[] data, int timeoutMs)
	{
		if (!File.Exists(_env.Adb))
		{
			goto IL_00f9;
		}
		goto IL_013d;
		IL_00f9:
		int num = 201797758;
		goto IL_00fe;
		IL_00fe:
		int num3 = default;
		string[] array = default;
		ProcessStartInfo processStartInfo = default;
		uint num2;
		while (true)
		{
			switch ((num2 = (uint)(num ^ 0x51DA6F27)) % 11)
			{
			case 9u:
				break;
			case 8u:
				num3++;
				num = (int)(num2 * 1907955597) ^ -966239418;
				continue;
			case 7u:
				num3 = 0;
				num = (int)(num2 * 1122275244) ^ -1556394876;
				continue;
			case 6u:
				array = new string[4]
				{
					_003CModule_003E.smethod_4<string>(1130612340),
					Serial,
					_003CModule_003E.smethod_4<string>(-1737208547),
					_003CModule_003E.smethod_4<string>(-427399984) + remote
				};
				num = 585800161;
				continue;
			case 5u:
				processStartInfo.Environment[_003CModule_003E.smethod_5<string>(81544355)] = _003CModule_003E.smethod_5<string>(-750545944);
				num = 2085217106;
				continue;
			case 3u:
				num = (int)(num2 * 1683134778) ^ -1410820560;
				continue;
			case 2u:
			{
				string item = array[num3];
				processStartInfo.ArgumentList.Add(item);
				num = 1658365647;
				continue;
			}
			case 0u:
				goto end_IL_00fe;
			case 10u:
				goto IL_013d;
			case 1u:
				throw new TacException(_003CModule_003E.smethod_5<string>(1688367340));
			default:
				goto IL_01a1;
			}
			int num4;
			if (num3 >= array.Length)
			{
				num = 658537278;
				num4 = 658537278;
			}
			else
			{
				num = 377797227;
				num4 = 377797227;
			}
			continue;
			end_IL_00fe:
			break;
		}
		goto IL_00f9;
		IL_01a1:
		Process process = Process.Start(processStartInfo) ?? throw new TacException(_003CModule_003E.smethod_3<string>(-462775581));
		try
		{
			process.OutputDataReceived += (object sender, DataReceivedEventArgs e) =>
			{
			};
			process.ErrorDataReceived += (object sender, DataReceivedEventArgs e) =>
			{
			};
			while (true)
			{
				IL_023e:
				int num5 = 100953224;
				while (true)
				{
					switch ((num2 = (uint)(num5 ^ 0x51DA6F27)) % 3)
					{
					case 1u:
						goto IL_020b;
					case 0u:
						break;
					default:
						process.BeginErrorReadLine();
						try
						{
							process.StandardInput.BaseStream.Write(data);
							process.StandardInput.Close();
						}
						catch (IOException)
						{
						}
						if (!process.WaitForExit(timeoutMs))
						{
							try
							{
								process.Kill();
							}
							catch
							{
							}
							bool result = false;
							num2 = 115199068u;
							return result;
						}
						goto end_IL_0220;
					}
					goto IL_023e;
					IL_020b:
					process.BeginOutputReadLine();
					num5 = (int)(num2 * 1344518691) ^ -804868185;
					continue;
					end_IL_0220:
					break;
				}
				break;
			}
		}
		finally
		{
			if (process != null)
			{
				while (true)
				{
					IL_02d4:
					int num6 = 1311288969;
					while (true)
					{
						switch ((num2 = (uint)(num6 ^ 0x51DA6F27)) % 3)
						{
						case 1u:
							goto IL_02a1;
						default:
							goto end_IL_02b6;
						case 2u:
							break;
						case 0u:
							goto end_IL_02b6;
						}
						goto IL_02d4;
						IL_02a1:
						((IDisposable)process).Dispose();
						num6 = ((int)num2 * -1794166649) ^ -1873309106;
						continue;
						end_IL_02b6:
						break;
					}
					break;
				}
			}
		}
		Result result2 = Shell(_003CModule_003E.smethod_6<string>(-144262655), _003CModule_003E.smethod_6<string>(-1078477923), _003CModule_003E.smethod_6<string>(1468235575), remote);
		num2 = 406929115u;
		return result2.Output.Trim() == data.Length.ToString(CultureInfo.InvariantCulture);
		IL_013d:
		processStartInfo = new ProcessStartInfo(_env.Adb)
		{
			UseShellExecute = false,
			RedirectStandardInput = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			CreateNoWindow = true,
			WorkingDirectory = Path.GetDirectoryName(_env.Adb)
		};
		num = 1614964175;
		goto IL_00fe;
	}

	public Process StartLong(params string[] args)
	{
		if (!File.Exists(_env.Adb))
		{
			uint num = 1517451698u;
			throw new TacException(_003CModule_003E.smethod_5<string>(1688367340));
		}
		ProcessStartInfo processStartInfo = new ProcessStartInfo(_env.Adb)
		{
			UseShellExecute = false,
			RedirectStandardInput = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			CreateNoWindow = true,
			WorkingDirectory = Path.GetDirectoryName(_env.Adb)
		};
		processStartInfo.Environment[_003CModule_003E.smethod_5<string>(81544355)] = _003CModule_003E.smethod_4<string>(-828571232);
		IEnumerator<string> enumerator = new string[2]
		{
			_003CModule_003E.smethod_4<string>(1130612340),
			Serial
		}.Concat(args).GetEnumerator();
		try
		{
			while (true)
			{
				IL_0115:
				int num2;
				int num3;
				if (!enumerator.MoveNext())
				{
					num2 = 1737767316;
					num3 = 1737767316;
				}
				else
				{
					num2 = 1947381983;
					num3 = 1947381983;
				}
				while (true)
				{
					uint num;
					switch ((num = (uint)(num2 ^ 0x6C317B9E)) % 4)
					{
					case 1u:
					{
						string current = enumerator.Current;
						processStartInfo.ArgumentList.Add(current);
						num2 = 1217231461;
						continue;
					}
					case 0u:
						num2 = 1947381983;
						continue;
					default:
						goto end_IL_00e8;
					case 3u:
						break;
					case 2u:
						goto end_IL_00e8;
					}
					goto IL_0115;
					continue;
					end_IL_00e8:
					break;
				}
				break;
			}
		}
		finally
		{
			if (enumerator != null)
			{
				while (true)
				{
					IL_0156:
					int num4 = 658040438;
					while (true)
					{
						uint num;
						switch ((num = (uint)(num4 ^ 0x6C317B9E)) % 3)
						{
						case 2u:
							goto IL_0126;
						default:
							goto end_IL_0139;
						case 0u:
							break;
						case 1u:
							goto end_IL_0139;
						}
						goto IL_0156;
						IL_0126:
						enumerator.Dispose();
						num4 = (int)((num * 1100355109) ^ 0x78272ABE);
						continue;
						end_IL_0139:
						break;
					}
					break;
				}
			}
		}
		return Process.Start(processStartInfo) ?? throw new TacException(_003CModule_003E.smethod_3<string>(-462775581));
	}

	private void EnsureServer()
	{
		TacBridge.EnsureServer(_env);
	}

	private bool Reconnect()
	{
		if (_env.IsVmRunning())
		{
			string text = default;
			while (true)
			{
				int num = -166847623;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -2050742801)) % 5)
					{
					case 4u:
						text = new TacBridge(_env).Discover();
						num = ((int)num2 * -1031168444) ^ 0x58D49CFC;
						continue;
					case 3u:
					{
						int num3;
						int num4;
						if (text == null)
						{
							num3 = -1796996362;
							num4 = -1796996362;
						}
						else
						{
							num3 = -1994785847;
							num4 = -1994785847;
						}
						num = num3 ^ (int)(num2 * 797076968);
						continue;
					}
					case 0u:
						break;
					default:
						_serial = text;
						return true;
					case 1u:
						goto end_IL_0076;
					}
					break;
				}
				continue;
				end_IL_0076:
				break;
			}
		}
		return false;
	}

	private static string Short(string s)
	{
		if (s.Length > 160)
		{
			return s.Substring(0, 160) + _003CModule_003E.smethod_3<string>(-1481396268);
		}
		return s;
	}
}
