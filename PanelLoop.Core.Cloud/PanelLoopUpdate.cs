using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text.RegularExpressions;
using PanelLoop.Core.Tac;

namespace PanelLoop.Core.Cloud;

public static class PanelLoopUpdate
{
	public sealed class Staged : IDisposable
	{
		private readonly FileStream _held;

		public string Path { get; }

		public string Version { get; }

		internal Staged(string path, string version, FileStream held)
		{
			while (true)
			{
				int num = -1837757953;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1045764074)) % 5)
					{
					case 2u:
						_held = held;
						num = (int)((num2 * 805521438) ^ 0x361D2B71);
						continue;
					case 1u:
						Path = path;
						num = ((int)num2 * -1937963337) ^ 0x78B97AB;
						continue;
					case 0u:
						Version = version;
						num = ((int)num2 * -1937863120) ^ 0x26B29269;
						continue;
					default:
						return;
					case 3u:
						break;
					case 4u:
						return;
					}
					break;
				}
			}
		}

		public int Launch()
		{
			Process process = Process.Start(new ProcessStartInfo(Path)
			{
				UseShellExecute = false,
				WorkingDirectory = System.IO.Path.GetDirectoryName(Path),
				Arguments = _003CModule_003E.smethod_6<string>(644556751)
			}) ?? throw new TacException(_003CModule_003E.smethod_3<string>(-1233984369));
			try
			{
				TacLog.Write(_003CModule_003E.smethod_4<string>(-867905159) + Version + _003CModule_003E.smethod_3<string>(-1952424312));
				return process.Id;
			}
			finally
			{
				if (process != null)
				{
					while (true)
					{
						IL_00af:
						int num = -973488674;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ -60171799)) % 3)
							{
							case 2u:
								goto IL_007f;
							default:
								goto end_IL_0092;
							case 0u:
								break;
							case 1u:
								goto end_IL_0092;
							}
							goto IL_00af;
							IL_007f:
							((IDisposable)process).Dispose();
							num = ((int)num2 * -1583395931) ^ -207388010;
							continue;
							end_IL_0092:
							break;
						}
						break;
					}
				}
			}
		}

		public void Dispose()
		{
			_held.Dispose();
		}
	}

	public const string Edition = "free";

	private static readonly Regex SetupName = new Regex(_003CModule_003E.smethod_2<string>(1043542199), RegexOptions.CultureInvariant);

	internal static string? DirForTests;

	public static bool Installed
	{
		get
		{
			bool result = default;
			try
			{
				result = File.Exists(Path.Combine(AppContext.BaseDirectory, _003CModule_003E.smethod_5<string>(1729183836)));
			}
			catch
			{
				while (true)
				{
					IL_004b:
					int num = 924458321;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x23F39789)) % 3)
						{
						case 1u:
							goto IL_001f;
						default:
							goto end_IL_002e;
						case 2u:
							break;
						case 0u:
							goto end_IL_002e;
						}
						goto IL_004b;
						IL_001f:
						result = false;
						num = ((int)num2 * -61130484) ^ -304489082;
						continue;
						end_IL_002e:
						break;
					}
					break;
				}
			}
			return result;
		}
	}

	public static bool Possible
	{
		get
		{
			if (CloudUpdate.Available)
			{
				return Installed;
			}
			return false;
		}
	}

	public static bool TacRunning => TacEnvironment.VmProcesses.Any(TacEnvironment.AnyProcess);

	private static string Root => DirForTests ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), _003CModule_003E.smethod_6<string>(-214654431), _003CModule_003E.smethod_5<string>(833217008));

	public static Staged Download()
	{
		return Download(_003CModule_003E.smethod_5<string>(54981037), withKey: false);
	}

	internal static Staged Download(string edition, bool withKey)
	{
		UpdateInfo? last = CloudUpdate.Last;
		object obj;
		string text;
		object obj2;
		if (last == null)
		{
			obj = null;
		}
		else
		{
			obj = last.Latest;
			if (obj != null)
			{
				text = (string)obj;
				CloudAsk cloudAsk = CloudClient.NewAsk(!withKey);
				cloudAsk.Recipe = new RecipeAsk
				{
					Name = _003CModule_003E.smethod_3<string>(2136182116),
					Edition = edition
				};
				RecipeAnswer? recipe = CloudClient.Require(CloudClient.Ask(cloudAsk)).Recipe;
				if (recipe == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = recipe.Files;
					if (obj2 != null)
					{
						goto IL_0075;
					}
				}
				obj2 = new List<FileBlob>();
				goto IL_0075;
			}
		}
		throw new TacException(_003CModule_003E.smethod_4<string>(-330959984));
		IL_0075:
		if (((List<FileBlob>)obj2).Count != 1)
		{
			throw new TacException(_003CModule_003E.smethod_3<string>(-404206367));
		}
		byte[] array = Check(((List<FileBlob>)obj2)[0], text, edition, _003CModule_003E.smethod_5<string>(1473917758));
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(37, 2);
		defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-867905159));
		defaultInterpolatedStringHandler.AppendFormatted(text);
		defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(-146036106));
		defaultInterpolatedStringHandler.AppendFormatted(array.Length / 1024);
		defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_2<string>(-1635903068));
		TacLog.Write(defaultInterpolatedStringHandler.ToStringAndClear());
		return Stage(((List<FileBlob>)obj2)[0].Name, array, text);
	}

	internal static byte[] Check(FileBlob blob, string latest, string edition, string app)
	{
		Match match = SetupName.Match(blob.Name);
		string value = default;
		while (true)
		{
			int num = 610240833;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x5FC07590)) % 9)
				{
				case 7u:
				{
					int num15;
					int num16;
					if (UpdateInfo.Older(app, value))
					{
						num15 = 2120045074;
						num16 = 2120045074;
					}
					else
					{
						num15 = 1271135314;
						num16 = 1271135314;
					}
					num = num15 ^ ((int)num2 * -1635268850);
					continue;
				}
				case 5u:
				{
					int num12;
					int num13;
					if (match.Success)
					{
						num12 = 875969322;
						num13 = 875969322;
					}
					else
					{
						num12 = 155131633;
						num13 = 155131633;
					}
					num = num12 ^ ((int)num2 * -1509512239);
					continue;
				}
				case 4u:
				{
					int num14;
					if (match.Groups[_003CModule_003E.smethod_3<string>(-919119900)].Success == (edition == _003CModule_003E.smethod_5<string>(54981037)))
					{
						num = 892534373;
						num14 = 892534373;
					}
					else
					{
						num = 928784208;
						num14 = 928784208;
					}
					continue;
				}
				case 1u:
				{
					int num17;
					int num18;
					if (!(value != latest))
					{
						num17 = 1829456191;
						num18 = 1829456191;
					}
					else
					{
						num17 = 1436065458;
						num18 = 1436065458;
					}
					num = num17 ^ (int)(num2 * 314864058);
					continue;
				}
				case 0u:
					value = match.Groups[_003CModule_003E.smethod_2<string>(1451181198)].Value;
					num = 1932535603;
					continue;
				case 8u:
					break;
				case 2u:
					throw new TacException(_003CModule_003E.smethod_6<string>(403460958));
				case 3u:
					throw new TacException(_003CModule_003E.smethod_5<string>(-1417810012));
				default:
				{
					byte[] array;
					try
					{
						array = Convert.FromBase64String(blob.Data);
					}
					catch (FormatException)
					{
						throw new TacException(_003CModule_003E.smethod_6<string>(-400274165));
					}
					if (array.Length >= 262144)
					{
						while (true)
						{
							int num3 = 688982703;
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ 0x5FC07590)) % 7)
								{
								case 5u:
								{
									int num8;
									int num9;
									if (array[1] == 90)
									{
										num8 = 256132067;
										num9 = 256132067;
									}
									else
									{
										num8 = 824704883;
										num9 = 824704883;
									}
									num3 = num8 ^ ((int)num2 * -641618906);
									continue;
								}
								case 4u:
								{
									int num6;
									int num7;
									if (!string.Equals(Convert.ToHexString(SHA256.HashData(array)), blob.Sha256, StringComparison.OrdinalIgnoreCase))
									{
										num6 = -1575828635;
										num7 = -1575828635;
									}
									else
									{
										num6 = -945685;
										num7 = -945685;
									}
									num3 = num6 ^ (int)(num2 * 935224496);
									continue;
								}
								case 3u:
								{
									int num10;
									int num11;
									if (array[0] == 77)
									{
										num10 = -412720235;
										num11 = -412720235;
									}
									else
									{
										num10 = -1641463439;
										num11 = -1641463439;
									}
									num3 = num10 ^ ((int)num2 * -1414294834);
									continue;
								}
								case 1u:
								{
									int num4;
									int num5;
									if (array.Length <= 134217728)
									{
										num4 = 1545115393;
										num5 = 1545115393;
									}
									else
									{
										num4 = 1551120250;
										num5 = 1551120250;
									}
									num3 = num4 ^ ((int)num2 * -1945719599);
									continue;
								}
								case 6u:
									break;
								case 0u:
									goto end_IL_0270;
								default:
									return array;
								}
								break;
							}
							continue;
							end_IL_0270:
							break;
						}
					}
					throw new TacException(_003CModule_003E.smethod_2<string>(-1147957406));
				}
				}
				break;
			}
		}
	}

	public static void CleanUp()
	{
		try
		{
			if (!Directory.Exists(Root))
			{
				uint num = 1511561521u;
				return;
			}
			IEnumerator<string> enumerator = Directory.EnumerateDirectories(Root).GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					try
					{
						Directory.Delete(current, recursive: true);
					}
					catch
					{
					}
				}
			}
			finally
			{
				if (enumerator != null)
				{
					while (true)
					{
						IL_0079:
						int num2 = -1856233819;
						while (true)
						{
							uint num;
							switch ((num = (uint)(num2 ^ -1529395179)) % 3)
							{
							case 1u:
								goto IL_0049;
							default:
								goto end_IL_005c;
							case 2u:
								break;
							case 0u:
								goto end_IL_005c;
							}
							goto IL_0079;
							IL_0049:
							enumerator.Dispose();
							num2 = ((int)num * -201023914) ^ -1823607794;
							continue;
							end_IL_005c:
							break;
						}
						break;
					}
				}
			}
		}
		catch
		{
		}
	}

	internal static Staged Stage(string name, byte[] data, string version)
	{
		CleanUp();
		DirectorySecurity directorySecurity = default;
		DirectoryInfo directoryInfo = default;
		int num8 = default;
		WellKnownSidType[] array = default;
		string path = default;
		while (true)
		{
			int num = 1936835247;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x27FC4AD5)) % 11)
				{
				case 10u:
					directorySecurity = new DirectorySecurity();
					directorySecurity.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
					num = (int)((num2 * 2028448803) ^ 0x559CC2DD);
					continue;
				case 9u:
					directoryInfo.SetAccessControl(directorySecurity);
					num = (int)(num2 * 1528072508) ^ -925564724;
					continue;
				case 8u:
				{
					directoryInfo = Directory.CreateDirectory(Path.Combine(Root, Guid.NewGuid().ToString(_003CModule_003E.smethod_6<string>(2085361208))));
					int num7;
					if (DirForTests == null)
					{
						num = 218744095;
						num7 = 218744095;
					}
					else
					{
						num = 1510110056;
						num7 = 1510110056;
					}
					continue;
				}
				case 7u:
				{
					int num9;
					if (num8 < array.Length)
					{
						num = 746052988;
						num9 = 746052988;
					}
					else
					{
						num = 1359715730;
						num9 = 1359715730;
					}
					continue;
				}
				case 6u:
					num8 = 0;
					num = ((int)num2 * -1659255844) ^ -1619482477;
					continue;
				case 5u:
					num = ((int)num2 * -740208943) ^ -1943879279;
					continue;
				case 4u:
					path = Path.Combine(directoryInfo.FullName, name);
					num = 1535476761;
					continue;
				case 3u:
				{
					WellKnownSidType sidType = array[num8];
					directorySecurity.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(sidType, null), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
					num8++;
					num = 787963663;
					continue;
				}
				case 2u:
					array = new WellKnownSidType[2]
					{
						WellKnownSidType.BuiltinAdministratorsSid,
						WellKnownSidType.LocalSystemSid
					};
					num = ((int)num2 * -1370980469) ^ -247821963;
					continue;
				case 0u:
					break;
				default:
				{
					FileStream fileStream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
					try
					{
						fileStream.Write(data);
					}
					finally
					{
						if (fileStream != null)
						{
							while (true)
							{
								IL_01d6:
								int num3 = 1824960825;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ 0x27FC4AD5)) % 3)
									{
									case 2u:
										goto IL_01a3;
									default:
										goto end_IL_01b8;
									case 0u:
										break;
									case 1u:
										goto end_IL_01b8;
									}
									goto IL_01d6;
									IL_01a3:
									((IDisposable)fileStream).Dispose();
									num3 = ((int)num2 * -2142538832) ^ 0x4CD84021;
									continue;
									end_IL_01b8:
									break;
								}
								break;
							}
						}
					}
					FileStream fileStream2 = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
					while (true)
					{
						int num4 = 1812432747;
						while (true)
						{
							switch ((num2 = (uint)(num4 ^ 0x27FC4AD5)) % 5)
							{
							case 2u:
								fileStream2.Position = 0L;
								num4 = 1312739355;
								continue;
							case 1u:
							{
								int num5;
								int num6;
								if (!Convert.ToHexString(SHA256.HashData(fileStream2)).Equals(Convert.ToHexString(SHA256.HashData(data)), StringComparison.Ordinal))
								{
									num5 = 337498413;
									num6 = 337498413;
								}
								else
								{
									num5 = 1757542422;
									num6 = 1757542422;
								}
								num4 = num5 ^ ((int)num2 * -1199413699);
								continue;
							}
							case 3u:
								break;
							case 0u:
								fileStream2.Dispose();
								throw new TacException(_003CModule_003E.smethod_5<string>(1012772704));
							default:
								return new Staged(path, version, fileStream2);
							}
							break;
						}
					}
				}
				}
				break;
			}
		}
	}
}
