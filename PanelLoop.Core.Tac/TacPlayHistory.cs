using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace PanelLoop.Core.Tac;

public static class TacPlayHistory
{
	private const int Keep = 40;

	public static string FilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_4<string>(-1835500690), _003CModule_003E.smethod_6<string>(-1012371814));

	public static List<PlayRecord> Load()
	{
		try
		{
			return JsonSerializer.Deserialize<List<PlayRecord>>(File.ReadAllText(FilePath)) ?? new List<PlayRecord>();
		}
		catch
		{
			return new List<PlayRecord>();
		}
	}

	public static void Add(PlayRecord r)
	{
		try
		{
			List<PlayRecord> list = Load();
			while (true)
			{
				int num = -1252828997;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1485718226)) % 6)
					{
					case 4u:
						list = list.Skip(list.Count - 40).ToList();
						num = ((int)num2 * -1129380815) ^ 0x439357C2;
						continue;
					case 3u:
						File.WriteAllText(FilePath, JsonSerializer.Serialize(list, new JsonSerializerOptions
						{
							WriteIndented = true
						}));
						num = (int)((num2 * 769554595) ^ 0x5677BB8A);
						continue;
					case 2u:
						Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
						num = -650464593;
						continue;
					case 1u:
					{
						list.Add(r);
						int num3;
						int num4;
						if (list.Count <= 40)
						{
							num3 = 979432357;
							num4 = 979432357;
						}
						else
						{
							num3 = 725463145;
							num4 = 725463145;
						}
						num = num3 ^ (int)(num2 * 503311869);
						continue;
					}
					default:
						return;
					case 0u:
						break;
					case 5u:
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

	public static PlayRecord? LastMeasured()
	{
		return Load().LastOrDefault((PlayRecord r) =>
		{
			if (r.Minutes >= 1.0)
			{
				while (true)
				{
					int num = 316863236;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x5D41261B)) % 5)
						{
						case 1u:
						{
							int num3;
							int num4;
							if (r.Gpu.Length > 0)
							{
								num3 = 922056278;
								num4 = 922056278;
							}
							else
							{
								num3 = 2147304798;
								num4 = 2147304798;
							}
							num = num3 ^ (int)(num2 * 1033541652);
							continue;
						}
						case 4u:
							break;
						case 0u:
							return true;
						case 2u:
							return r.NoGpu;
						default:
							goto end_IL_0065;
						}
						break;
					}
					continue;
					end_IL_0065:
					break;
				}
			}
			return false;
		});
	}
}
