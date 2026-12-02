using System;

namespace PanelLoop.Core.Tac;

public static class CloseStages
{
	public static readonly CloseStage[] All = Enum.GetValues<CloseStage>();

	public static string Title(CloseStage s)
	{
		string result = default;
		int num;
		switch (s)
		{
		case CloseStage.Store:
			result = _003CModule_003E.smethod_3<string>(-1745634852);
			num = -261904272;
			goto IL_0161;
		default:
			goto IL_0045;
		case CloseStage.SelfShutdown:
			goto IL_0061;
		case CloseStage.Sync:
			goto IL_0076;
		case CloseStage.Adb:
			goto IL_009d;
		case CloseStage.SideApps:
			goto IL_00d6;
		case CloseStage.StopPubg:
			goto IL_00e8;
		case CloseStage.SyncAgain:
			goto IL_011e;
		case CloseStage.Health:
			goto IL_013f;
		case CloseStage.WindowClose:
			goto IL_0151;
		case CloseStage.Verify:
			goto IL_01bf;
			IL_0161:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -352314290)) % 19)
				{
				case 18u:
					break;
				case 17u:
					goto IL_0045;
				case 15u:
					num = ((int)num2 * -1063539452) ^ 0x69206EFC;
					continue;
				case 14u:
					goto IL_0061;
				case 13u:
					goto IL_0076;
				case 12u:
					num = ((int)num2 * -2041288377) ^ -367856160;
					continue;
				case 11u:
					goto IL_009d;
				case 9u:
					num = ((int)num2 * -1701297530) ^ 0x771A7F77;
					continue;
				case 8u:
					num = (int)(num2 * 2121863823) ^ -835294418;
					continue;
				case 7u:
					goto IL_00d6;
				case 6u:
					goto IL_00e8;
				case 5u:
					result = s.ToString();
					num = -261904272;
					continue;
				case 4u:
					num = ((int)num2 * -739826405) ^ -153626005;
					continue;
				case 3u:
					goto IL_011e;
				case 2u:
					num = ((int)num2 * -987157156) ^ -1741174308;
					continue;
				case 1u:
					goto IL_013f;
				case 0u:
					goto IL_0151;
				case 16u:
					goto IL_01bf;
				default:
					return result;
				}
				break;
			}
			goto case CloseStage.Store;
			IL_01bf:
			result = _003CModule_003E.smethod_3<string>(1481848850);
			num = -261904272;
			goto IL_0161;
			IL_0151:
			result = _003CModule_003E.smethod_5<string>(183217960);
			num = -261904272;
			goto IL_0161;
			IL_013f:
			result = _003CModule_003E.smethod_6<string>(-2088687033);
			num = -261904272;
			goto IL_0161;
			IL_011e:
			result = _003CModule_003E.smethod_2<string>(-1173492650);
			num = -261904272;
			goto IL_0161;
			IL_00e8:
			result = _003CModule_003E.smethod_3<string>(-199179885);
			num = -1688116802;
			goto IL_0161;
			IL_00d6:
			result = _003CModule_003E.smethod_2<string>(105768760);
			num = -343113332;
			goto IL_0161;
			IL_009d:
			result = _003CModule_003E.smethod_4<string>(994830654);
			num = -1102730417;
			goto IL_0161;
			IL_0076:
			result = _003CModule_003E.smethod_6<string>(-1018716197);
			num = -285941949;
			goto IL_0161;
			IL_0061:
			result = _003CModule_003E.smethod_2<string>(989372296);
			num = -1203008595;
			goto IL_0161;
			IL_0045:
			num = -341054333;
			goto IL_0161;
		}
	}
}
