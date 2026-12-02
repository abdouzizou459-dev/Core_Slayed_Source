using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace PanelLoop.Core.Tac;

public static class TacProKeymap
{
	[CompilerGenerated]
	private static string SettingsFile__BackingField = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), _003CModule_003E.smethod_5<string>(928004062), _003CModule_003E.smethod_3<string>(116887517));

	private static readonly JsonSerializerOptions Json = new JsonSerializerOptions
	{
		WriteIndented = true
	};

	public static string SettingsFile
	{
		[CompilerGenerated]
		get
		{
			return SettingsFile__BackingField;
		}
		[CompilerGenerated]
		set
		{
			SettingsFile__BackingField = value;
		}
	}

	private static string PhysicalFlag => Path.Combine(Path.GetDirectoryName(SettingsFile__BackingField), _003CModule_003E.smethod_3<string>(-1997727030));

	public static bool Enabled => Load().Enabled;

	public static ProKeymapSettings Load()
	{
		ProKeymapSettings proKeymapSettings;
		try
		{
			proKeymapSettings = (File.Exists(SettingsFile__BackingField) ? (JsonSerializer.Deserialize<ProKeymapSettings>(File.ReadAllText(SettingsFile__BackingField)) ?? new ProKeymapSettings()) : new ProKeymapSettings());
		}
		catch
		{
			ProKeymapSettings result = default;
			while (true)
			{
				int num = -2050024633;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1806572772)) % 3)
					{
					case 1u:
						goto IL_0032;
					case 0u:
						break;
					default:
						return result;
					}
					break;
					IL_0032:
					result = new ProKeymapSettings();
					num = ((int)num2 * -1844278934) ^ 0x3D2CA654;
				}
			}
		}
		if (!File.Exists(PhysicalFlag))
		{
			try
			{
				if (File.Exists(SettingsFile__BackingField))
				{
					goto IL_00b3;
				}
				goto IL_00f2;
				IL_00b3:
				int num3 = -262660071;
				goto IL_00cd;
				IL_00cd:
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num3 ^ -1806572772)) % 5)
					{
					case 4u:
					{
						int num4;
						int num5;
						if (!PhysicalKeys.MigrateSaved(proKeymapSettings))
						{
							num4 = 1990764545;
							num5 = 1990764545;
						}
						else
						{
							num4 = 1087425169;
							num5 = 1087425169;
						}
						num3 = num4 ^ (int)(num2 * 2014207701);
						continue;
					}
					case 2u:
						break;
					case 0u:
						Save(proKeymapSettings);
						num3 = ((int)num2 * -2001674856) ^ 0x2473C448;
						continue;
					case 1u:
						goto IL_00f2;
					default:
						File.WriteAllText(PhysicalFlag, _003CModule_003E.smethod_4<string>(16176578));
						goto end_IL_007c;
					}
					break;
				}
				goto IL_00b3;
				IL_00f2:
				Directory.CreateDirectory(Path.GetDirectoryName(PhysicalFlag));
				num3 = -2086725337;
				goto IL_00cd;
				end_IL_007c:;
			}
			catch
			{
			}
		}
		return proKeymapSettings;
	}

	public static void Save(ProKeymapSettings s)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile__BackingField));
		File.WriteAllText(SettingsFile__BackingField, JsonSerializer.Serialize(s, Json));
	}

	public static void Set(bool on)
	{
		ProKeymapSettings proKeymapSettings = Load();
		while (true)
		{
			int num = 344711319;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x30E6E2AF)) % 5)
				{
				case 4u:
					proKeymapSettings.Enabled = on;
					num = 479074112;
					continue;
				case 3u:
				{
					int num3;
					int num4;
					if (proKeymapSettings.Enabled == on)
					{
						num3 = -572692379;
						num4 = -572692379;
					}
					else
					{
						num3 = -441272857;
						num4 = -441272857;
					}
					num = num3 ^ (int)(num2 * 531152115);
					continue;
				}
				case 0u:
					break;
				case 1u:
					return;
				default:
					Save(proKeymapSettings);
					return;
				}
				break;
			}
		}
	}
}
