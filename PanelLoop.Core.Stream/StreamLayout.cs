using System;

namespace PanelLoop.Core.Stream;

public static class StreamLayout
{
	public static PxRect Shrunk(PxRect r)
	{
		return r with
		{
			Bottom = r.Bottom - 1
		};
	}

	public static StreamDecision Decide(PxRect top, PxRect monitor, PxRect surface, int parentClientHeight, PxRect? original)
	{
		if (!(top == monitor))
		{
			goto IL_007e;
		}
		goto IL_0170;
		IL_007e:
		int num = 1580730938;
		goto IL_011b;
		IL_011b:
		PxRect valueOrDefault = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x6B8EDEA9)) % 13)
			{
			case 12u:
			{
				int num7;
				int num8;
				if (surface == Shrunk(valueOrDefault))
				{
					num7 = 477793792;
					num8 = 477793792;
				}
				else
				{
					num7 = 1227064299;
					num8 = 1227064299;
				}
				num = num7 ^ (int)(num2 * 1366677496);
				continue;
			}
			case 10u:
			{
				int num5;
				int num6;
				if (surface.Height <= 1)
				{
					num5 = 818112341;
					num6 = 818112341;
				}
				else
				{
					num5 = 1863354950;
					num6 = 1863354950;
				}
				num = num5 ^ ((int)num2 * -1492349618);
				continue;
			}
			case 7u:
				break;
			case 3u:
				goto IL_0088;
			case 2u:
			{
				int num9;
				int num10;
				if (!original.HasValue)
				{
					num9 = 481506471;
					num10 = 481506471;
				}
				else
				{
					num9 = 1664915367;
					num10 = 1664915367;
				}
				num = num9 ^ (int)(num2 * 487828060);
				continue;
			}
			case 1u:
				valueOrDefault = original.GetValueOrDefault();
				num = (int)((num2 * 1843890835) ^ 0x110184CA);
				continue;
			case 0u:
			{
				int num3;
				int num4;
				if (surface.Height < monitor.Height)
				{
					num3 = 1558335361;
					num4 = 1558335361;
				}
				else
				{
					num3 = 2129616529;
					num4 = 2129616529;
				}
				num = num3 ^ (int)(num2 * 1810949622);
				continue;
			}
			case 4u:
				goto IL_0170;
			case 5u:
				return new StreamDecision(StreamAction.Restore, valueOrDefault, StreamState.Windowed, _003CModule_003E.smethod_4<string>(452977467));
			case 6u:
				return new StreamDecision(StreamAction.None, surface, StreamState.Windowed, _003CModule_003E.smethod_2<string>(1625487051));
			case 8u:
				return new StreamDecision(StreamAction.Shrink, Shrunk(surface), StreamState.Active, _003CModule_003E.smethod_5<string>(983066158));
			case 9u:
				return new StreamDecision(StreamAction.None, surface, StreamState.WaitingForTac, _003CModule_003E.smethod_6<string>(488521012));
			default:
				return new StreamDecision(StreamAction.None, surface, StreamState.Active, _003CModule_003E.smethod_2<string>(1443039412));
			}
			break;
			IL_0088:
			int num11;
			if (surface.Height < parentClientHeight)
			{
				num = 1674474975;
				num11 = 1674474975;
			}
			else
			{
				num = 1107515124;
				num11 = 1107515124;
			}
		}
		goto IL_007e;
		IL_0170:
		int num12;
		if (surface.Width <= 0)
		{
			num = 479088429;
			num12 = 479088429;
		}
		else
		{
			num = 813781965;
			num12 = 813781965;
		}
		goto IL_011b;
	}

	public static StreamAction RestoreOnStop(PxRect current, PxRect? original)
	{
		if (original.HasValue)
		{
			PxRect valueOrDefault = default;
			while (true)
			{
				int num = -1705907694;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -289081253)) % 5)
					{
					case 2u:
					{
						int num3;
						int num4;
						if (current == Shrunk(valueOrDefault))
						{
							num3 = 1961947642;
							num4 = 1961947642;
						}
						else
						{
							num3 = 1598643657;
							num4 = 1598643657;
						}
						num = num3 ^ (int)(num2 * 461618);
						continue;
					}
					case 1u:
						valueOrDefault = original.GetValueOrDefault();
						num = ((int)num2 * -1234002118) ^ -1482504526;
						continue;
					case 3u:
						break;
					default:
						return StreamAction.Restore;
					case 4u:
						goto end_IL_0074;
					}
					break;
				}
				continue;
				end_IL_0074:
				break;
			}
		}
		return StreamAction.None;
	}

	public static string Label(StreamState s)
	{
		int num;
		string result = default;
		switch (s)
		{
		default:
			num = -1021233470;
			goto IL_00a9;
		case StreamState.Active:
			goto IL_0024;
		case StreamState.WaitingForTac:
			goto IL_0045;
		case StreamState.Windowed:
			goto IL_0066;
		case StreamState.Off:
			goto IL_0087;
		case StreamState.NeedsAdmin:
			goto IL_00e7;
			IL_00a9:
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ -802536727)) % 11)
				{
				case 10u:
					break;
				case 8u:
					goto IL_0024;
				case 6u:
					num = ((int)num2 * -454375554) ^ 0x7DC4E69D;
					continue;
				case 5u:
					goto IL_0045;
				case 4u:
					num = ((int)num2 * -1160041016) ^ 0x463D622B;
					continue;
				case 3u:
					goto IL_0066;
				case 2u:
					num = ((int)num2 * -104629646) ^ -704450332;
					continue;
				case 1u:
					goto IL_0087;
				case 0u:
					result = _003CModule_003E.smethod_2<string>(2115560650);
					num = -110587829;
					continue;
				case 9u:
					goto IL_00e7;
				default:
					return result;
				}
				break;
			}
			goto default;
			IL_00e7:
			result = _003CModule_003E.smethod_4<string>(-2060969980);
			num = -1006447547;
			goto IL_00a9;
			IL_0087:
			result = _003CModule_003E.smethod_4<string>(-424938219);
			num = -110587829;
			goto IL_00a9;
			IL_0066:
			result = _003CModule_003E.smethod_4<string>(-1603888626);
			num = -110587829;
			goto IL_00a9;
			IL_0045:
			result = _003CModule_003E.smethod_2<string>(-475852703);
			num = -173186628;
			goto IL_00a9;
			IL_0024:
			result = _003CModule_003E.smethod_4<string>(1512128263);
			num = -110587829;
			goto IL_00a9;
		}
	}

	public static string Encode(StreamState s, string note, string monitor, string surface)
	{
		return string.Join('|', s, Clean(note), Clean(monitor), Clean(surface));
	}

	public static (StreamState State, string Note, string Monitor, string Surface)? Decode(string line)
	{
		string[] array = line.Split('|');
		StreamState result = default;
		(StreamState, string, string, string)? result2 = default;
		while (true)
		{
			int num = 1811426741;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x3A2AC2A2)) % 6)
				{
				case 5u:
				{
					int num5;
					int num6;
					if (!Enum.TryParse<StreamState>(array[0], out result))
					{
						num5 = 1284365789;
						num6 = 1284365789;
					}
					else
					{
						num5 = 247242152;
						num6 = 247242152;
					}
					num = num5 ^ (int)(num2 * 2006197043);
					continue;
				}
				case 1u:
				{
					int num3;
					int num4;
					if (array.Length >= 4)
					{
						num3 = -272354322;
						num4 = -272354322;
					}
					else
					{
						num3 = -586534613;
						num4 = -586534613;
					}
					num = num3 ^ ((int)num2 * -1840124879);
					continue;
				}
				case 0u:
					result2 = null;
					num = 2144894518;
					continue;
				case 4u:
					break;
				case 2u:
					return result2;
				default:
					return (result, array[1], array[2], array[3]);
				}
				break;
			}
		}
	}

	private static string Clean(string s)
	{
		return s.Replace('|', '/').Replace('\n', ' ').Replace('\r', ' ');
	}
}
