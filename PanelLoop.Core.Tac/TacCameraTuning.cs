using System;
using System.Globalization;
using System.IO;

namespace PanelLoop.Core.Tac;

public static class TacCameraTuning
{
	public const double RecommendedTurnRange = 1.0;

	public const double MinTurnRange = 0.15;

	public const double MaxTurnRange = 1.0;

	private static string PrefFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_3<string>(739661763), _003CModule_003E.smethod_6<string>(71693218));

	public static double TravelInches
	{
		get
		{
			double result2 = default;
			try
			{
				if (File.Exists(PrefFile))
				{
					goto IL_00a2;
				}
				goto IL_00d9;
				IL_00a2:
				int num = 1546719631;
				goto IL_00a7;
				IL_00a7:
				double result = default;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x5C264AE7)) % 6)
					{
					case 5u:
					{
						int num5;
						int num6;
						if (result <= 0.1)
						{
							num5 = 1283240722;
							num6 = 1283240722;
						}
						else
						{
							num5 = 1822724258;
							num6 = 1822724258;
						}
						num = num5 ^ (int)(num2 * 1162870792);
						continue;
					}
					case 3u:
						break;
					case 2u:
					{
						int num3;
						int num4;
						if (double.TryParse(File.ReadAllText(PrefFile).Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out result))
						{
							num3 = 1733993880;
							num4 = 1733993880;
						}
						else
						{
							num3 = 1033137306;
							num4 = 1033137306;
						}
						num = num3 ^ (int)(num2 * 44757174);
						continue;
					}
					case 0u:
						goto end_IL_00a7;
					default:
						goto end_IL_0000;
					case 1u:
						goto IL_00d9;
					case 4u:
						goto end_IL_0000;
					}
					if (!(result < 10.0))
					{
						num = (int)((num2 * 1649616929) ^ 0x4E4EDAB7);
						continue;
					}
					goto IL_00d0;
					continue;
					end_IL_00a7:
					break;
				}
				goto IL_00a2;
				IL_00d9:
				double num7 = 2.2857142857142856;
				goto IL_00d1;
				IL_00d1:
				result2 = num7;
				num = 1385302077;
				goto IL_00a7;
				IL_00d0:
				num7 = result;
				goto IL_00d1;
				end_IL_0000:;
			}
			catch
			{
				result2 = 2.2857142857142856;
			}
			return result2;
		}
	}

	private static string SmoothAimFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_2<string>(1051637412), _003CModule_003E.smethod_5<string>(944305141));

	public static bool SmoothAim
	{
		get
		{
			bool result = default;
			try
			{
				result = !File.Exists(SmoothAimFile) || File.ReadAllText(SmoothAimFile).Trim() != _003CModule_003E.smethod_3<string>(1306272661);
			}
			catch
			{
				while (true)
				{
					IL_005f:
					int num = -1749590689;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -454102408)) % 3)
						{
						case 1u:
							goto IL_0033;
						default:
							goto end_IL_0042;
						case 2u:
							break;
						case 0u:
							goto end_IL_0042;
						}
						goto IL_005f;
						IL_0033:
						result = true;
						num = ((int)num2 * -1384167422) ^ -476602701;
						continue;
						end_IL_0042:
						break;
					}
					break;
				}
			}
			return result;
		}
		set
		{
			try
			{
				if (value)
				{
					goto IL_001e;
				}
				goto IL_0048;
				IL_001e:
				int num = 1597752916;
				goto IL_0023;
				IL_0023:
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x74AA92C9)) % 5)
					{
					case 4u:
						File.Delete(SmoothAimFile);
						num = ((int)num2 * -1525900442) ^ -1788880613;
						continue;
					case 0u:
						break;
					default:
						return;
					case 3u:
						goto IL_0048;
					case 1u:
						return;
					case 2u:
						return;
					}
					break;
				}
				goto IL_001e;
				IL_0048:
				Directory.CreateDirectory(Path.GetDirectoryName(SmoothAimFile));
				File.WriteAllText(SmoothAimFile, _003CModule_003E.smethod_3<string>(1306272661));
				num = 1348746731;
				goto IL_0023;
			}
			catch
			{
			}
		}
	}

	private static string SmoothCameraFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_3<string>(739661763), _003CModule_003E.smethod_2<string>(1574601544));

	public static bool SmoothCamera
	{
		get
		{
			try
			{
				return !File.Exists(SmoothCameraFile) || File.ReadAllText(SmoothCameraFile).Trim() != _003CModule_003E.smethod_2<string>(2001022014);
			}
			catch
			{
				return true;
			}
		}
		set
		{
			try
			{
				if (value)
				{
					goto IL_001e;
				}
				goto IL_0048;
				IL_001e:
				int num = 2052840291;
				goto IL_0023;
				IL_0023:
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x35B37FFC)) % 5)
					{
					case 4u:
						File.Delete(SmoothCameraFile);
						num = ((int)num2 * -328214667) ^ -1356972785;
						continue;
					case 0u:
						break;
					case 1u:
						goto IL_0048;
					default:
						File.WriteAllText(SmoothCameraFile, _003CModule_003E.smethod_5<string>(298653300));
						return;
					case 3u:
						return;
					}
					break;
				}
				goto IL_001e;
				IL_0048:
				Directory.CreateDirectory(Path.GetDirectoryName(SmoothCameraFile));
				num = 1597008543;
				goto IL_0023;
			}
			catch
			{
			}
		}
	}

	private static string ShiftRunFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_3<string>(739661763), _003CModule_003E.smethod_6<string>(-727013921));

	public static bool ShiftToRun
	{
		get
		{
			bool result = default;
			try
			{
				int num;
				if (!File.Exists(ShiftRunFile))
				{
					num = 0;
					goto IL_002d;
				}
				goto IL_004e;
				IL_004e:
				int num2 = -533989059;
				goto IL_0033;
				IL_002d:
				result = (byte)num != 0;
				num2 = -248362836;
				goto IL_0033;
				IL_0033:
				switch ((uint)(num2 ^ -613419473) % 3u)
				{
				case 1u:
					break;
				default:
					goto end_IL_0000;
				case 2u:
					goto IL_004e;
				case 0u:
					goto end_IL_0000;
				}
				num = ((File.ReadAllText(ShiftRunFile).Trim() == _003CModule_003E.smethod_2<string>(-344290571)) ? 1 : 0);
				goto IL_002d;
				end_IL_0000:;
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
					goto IL_0020;
				}
				goto IL_0048;
				IL_0020:
				int num = 1703441087;
				goto IL_0025;
				IL_0025:
				while (true)
				{
					switch ((uint)(num ^ 0x56DD9AD3) % 5u)
					{
					case 4u:
						File.WriteAllText(ShiftRunFile, _003CModule_003E.smethod_3<string>(-939818290));
						num = 1723024570;
						continue;
					case 3u:
						break;
					default:
						return;
					case 2u:
						goto IL_0048;
					case 0u:
						return;
					case 1u:
						File.Delete(ShiftRunFile);
						return;
					}
					break;
				}
				goto IL_0020;
				IL_0048:
				Directory.CreateDirectory(Path.GetDirectoryName(ShiftRunFile));
				num = 933108328;
				goto IL_0025;
			}
			catch
			{
			}
		}
	}

	private static string CaptureFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_4<string>(-1835500690), _003CModule_003E.smethod_3<string>(891490808));

	public static bool AutoCapture
	{
		get
		{
			try
			{
				return !File.Exists(CaptureFile) || File.ReadAllText(CaptureFile).Trim() != _003CModule_003E.smethod_4<string>(372496265);
			}
			catch
			{
				return true;
			}
		}
		set
		{
			try
			{
				Directory.CreateDirectory(Path.GetDirectoryName(CaptureFile));
				File.WriteAllText(CaptureFile, value ? _003CModule_003E.smethod_6<string>(619248596) : _003CModule_003E.smethod_4<string>(372496265));
			}
			catch
			{
			}
		}
	}

	public static double TurnRangeFor(int width, int dpi)
	{
		return CameraPrefs.TurnRangeFor(width, dpi, TravelInches);
	}

	public static void RememberTurnRange(double range, int width, int dpi)
	{
		if (width <= 0)
		{
			return;
		}
		while (true)
		{
			int num = 1377800913;
			while (true)
			{
				uint num2;
				int num3;
				switch ((num2 = (uint)(num ^ 0x662CC4F)) % 4)
				{
				case 2u:
				{
					int num4;
					if (dpi > 0)
					{
						num3 = 1396257590;
						num4 = 1396257590;
					}
					else
					{
						num3 = 276960508;
						num4 = 276960508;
					}
					goto IL_0023;
				}
				case 0u:
					break;
				default:
					try
					{
						Directory.CreateDirectory(Path.GetDirectoryName(PrefFile));
						File.WriteAllText(PrefFile, (range * (double)width / (double)dpi).ToString(_003CModule_003E.smethod_4<string>(-1528323195), CultureInfo.InvariantCulture));
						return;
					}
					catch
					{
						return;
					}
				case 1u:
					return;
				}
				break;
				IL_0023:
				num = num3 ^ ((int)num2 * -207936465);
			}
		}
	}

	public static void Recommended()
	{
		try
		{
			File.Delete(PrefFile);
		}
		catch
		{
		}
		SmoothAim = true;
		while (true)
		{
			int num = 2134741492;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x3B9A3356)) % 3)
				{
				case 1u:
					goto IL_0017;
				default:
					return;
				case 2u:
					break;
				case 0u:
					return;
				}
				break;
				IL_0017:
				SmoothCamera = true;
				AutoCapture = true;
				num = ((int)num2 * -1972681234) ^ 0x179EAFFD;
			}
		}
	}
}
