using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using PanelLoop.Core.Licensing;
using PanelLoop.Core.Tac;

namespace PanelLoop.Core.Cloud;

public static class CloudRecipes
{
	private static readonly object Gate = new object();

	private static List<RegStep>? _link;

	private static readonly Dictionary<long, LibSpot?> _picture;

	[CompilerGenerated]
	private static Action? m_Changed;

	private static readonly object LinkFetch;

	private static int _warming;

	private static SmoothRecipe? _smooth;

	private static PcRecipe? _pcCheck;

	private static CoresRecipe? _cores;

	private static string? _coresLease;

	private static Dictionary<string, byte[]>? _pictureFiles;

	private static string? _pictureFilesLease;

	private static Dictionary<string, string>? _launch;

	private static readonly Dictionary<string, (long Until, int Times, string Message, bool Unreachable)> Refused;

	private static bool MayWait => SynchronizationContext.Current == null;

	public static CoresRecipe? CoresIfHere
	{
		get
		{
			object gate = Gate;
			bool lockTaken = false;
			CoresRecipe cores = default;
			try
			{
				Monitor.Enter(gate, ref lockTaken);
				while (true)
				{
					IL_0042:
					int num = -1134470636;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ -385290661)) % 3)
						{
						case 2u:
							goto IL_0012;
						default:
							goto end_IL_0025;
						case 0u:
							break;
						case 1u:
							goto end_IL_0025;
						}
						goto IL_0042;
						IL_0012:
						cores = _cores;
						num = ((int)num2 * -387496456) ^ 0x554AADB9;
						continue;
						end_IL_0025:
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
						IL_0080:
						int num3 = -1639099732;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num3 ^ -385290661)) % 3)
							{
							case 2u:
								goto IL_0050;
							default:
								goto end_IL_0063;
							case 0u:
								break;
							case 1u:
								goto end_IL_0063;
							}
							goto IL_0080;
							IL_0050:
							Monitor.Exit(gate);
							num3 = ((int)num2 * -1386909508) ^ 0x7442BB92;
							continue;
							end_IL_0063:
							break;
						}
						break;
					}
				}
			}
			return cores;
		}
	}

	public static SmoothRecipe? SmoothIfHere
	{
		get
		{
			object gate = Gate;
			bool lockTaken = false;
			try
			{
				Monitor.Enter(gate, ref lockTaken);
				return _smooth;
			}
			finally
			{
				if (lockTaken)
				{
					while (true)
					{
						IL_004d:
						int num = 1234624647;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num ^ 0x4FA8697D)) % 3)
							{
							case 2u:
								goto IL_001d;
							default:
								goto end_IL_0030;
							case 0u:
								break;
							case 1u:
								goto end_IL_0030;
							}
							goto IL_004d;
							IL_001d:
							Monitor.Exit(gate);
							num = (int)((num2 * 1298504847) ^ 0x43B4565E);
							continue;
							end_IL_0030:
							break;
						}
						break;
					}
				}
			}
		}
	}

	public static event Action? Changed
	{
		[CompilerGenerated]
		add
		{
			Action action = CloudRecipes.m_Changed;
			Action action2 = default;
			while (true)
			{
				int num = -783043542;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1996092951)) % 4)
					{
					case 3u:
					{
						action2 = action;
						Action value2 = (Action)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange(ref CloudRecipes.m_Changed, value2, action2);
						num = -804571287;
						continue;
					}
					case 0u:
					{
						int num3;
						int num4;
						if ((object)action == action2)
						{
							num3 = 478803848;
							num4 = 478803848;
						}
						else
						{
							num3 = 1622691882;
							num4 = 1622691882;
						}
						num = num3 ^ ((int)num2 * -2083227288);
						continue;
					}
					default:
						return;
					case 2u:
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
			Action action = CloudRecipes.m_Changed;
			Action action2 = default;
			while (true)
			{
				int num = 873275752;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x5F4D97E9)) % 5)
					{
					case 3u:
					{
						Action value2 = (Action)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref CloudRecipes.m_Changed, value2, action2);
						num = ((int)num2 * -305312635) ^ -695491507;
						continue;
					}
					case 2u:
						action2 = action;
						num = 2026111107;
						continue;
					case 1u:
					{
						int num3;
						int num4;
						if ((object)action == action2)
						{
							num3 = -1586672776;
							num4 = -1586672776;
						}
						else
						{
							num3 = -495520898;
							num4 = -495520898;
						}
						num = num3 ^ (int)(num2 * 1479458705);
						continue;
					}
					default:
						return;
					case 4u:
						break;
					case 0u:
						return;
					}
					break;
				}
			}
		}
	}

	public static List<RegStep>? Link()
	{
		object gate = Gate;
		bool lockTaken = false;
		List<RegStep> link = default;
		try
		{
			Monitor.Enter(gate, ref lockTaken);
			while (true)
			{
				IL_0075:
				int num = -1599001996;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -453915430)) % 5)
					{
					case 2u:
						link = _link;
						num = (int)((num2 * 474197144) ^ 0x44ABE880);
						continue;
					case 1u:
					{
						int num3;
						int num4;
						if (_link == null)
						{
							num3 = -1247623982;
							num4 = -1247623982;
						}
						else
						{
							num3 = -879594573;
							num4 = -879594573;
						}
						num = num3 ^ ((int)num2 * -74832026);
						continue;
					}
					default:
						goto end_IL_004f;
					case 3u:
						break;
					case 4u:
						goto end_IL_004f;
					case 0u:
						goto IL_02c8;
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
					IL_00ba:
					int num5 = -1173664209;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num5 ^ -453915430)) % 3)
						{
						case 2u:
							goto IL_0088;
						default:
							goto end_IL_009c;
						case 0u:
							break;
						case 1u:
							goto end_IL_009c;
						}
						goto IL_00ba;
						IL_0088:
						Monitor.Exit(gate);
						num5 = ((int)num2 * -673604133) ^ 0x45F46FE6;
						continue;
						end_IL_009c:
						break;
					}
					break;
				}
			}
		}
		if (!MayWait)
		{
			uint num2 = 1235574046u;
			Warm();
			return null;
		}
		gate = LinkFetch;
		lockTaken = false;
		try
		{
			Monitor.Enter(gate, ref lockTaken);
			object gate2 = Gate;
			bool lockTaken2 = false;
			try
			{
				Monitor.Enter(gate2, ref lockTaken2);
				while (true)
				{
					IL_015f:
					int num6 = -494544873;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num6 ^ -453915430)) % 5)
						{
						case 2u:
						{
							int num7;
							int num8;
							if (_link != null)
							{
								num7 = -1745531884;
								num8 = -1745531884;
							}
							else
							{
								num7 = -663504916;
								num8 = -663504916;
							}
							num6 = num7 ^ ((int)num2 * -1721583332);
							continue;
						}
						case 1u:
							link = _link;
							num6 = ((int)num2 * -1504592594) ^ -514801062;
							continue;
						default:
							goto end_IL_0139;
						case 4u:
							break;
						case 0u:
							goto end_IL_0139;
						case 3u:
							goto end_IL_00df;
						}
						goto IL_015f;
						continue;
						end_IL_0139:
						break;
					}
					break;
				}
			}
			finally
			{
				if (lockTaken2)
				{
					while (true)
					{
						IL_01a6:
						int num9 = -604054352;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num9 ^ -453915430)) % 3)
							{
							case 2u:
								goto IL_0173;
							default:
								goto end_IL_0188;
							case 0u:
								break;
							case 1u:
								goto end_IL_0188;
							}
							goto IL_01a6;
							IL_0173:
							Monitor.Exit(gate2);
							num9 = ((int)num2 * -1736441066) ^ 0x5EB29B0F;
							continue;
							end_IL_0188:
							break;
						}
						break;
					}
				}
			}
			List<RegStep> link2 = Fetch(new RecipeAsk
			{
				Name = _003CModule_003E.smethod_3<string>(1089694051)
			}, free: true).Registry ?? new List<RegStep>();
			while (true)
			{
				IL_020d:
				int num10 = -219132206;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num10 ^ -453915430)) % 3)
					{
					case 2u:
						goto IL_01da;
					case 0u:
						break;
					default:
						lockTaken2 = false;
						try
						{
							Monitor.Enter(gate2, ref lockTaken2);
							_link = link2;
						}
						finally
						{
							if (lockTaken2)
							{
								while (true)
								{
									IL_0264:
									int num11 = -1335434827;
									while (true)
									{
										switch ((num2 = (uint)(num11 ^ -453915430)) % 3)
										{
										case 1u:
											goto IL_0231;
										default:
											goto end_IL_0246;
										case 0u:
											break;
										case 2u:
											goto end_IL_0246;
										}
										goto IL_0264;
										IL_0231:
										Monitor.Exit(gate2);
										num11 = (int)(num2 * 1833044400) ^ -336058712;
										continue;
										end_IL_0246:
										break;
									}
									break;
								}
							}
						}
						goto end_IL_01ef;
					}
					goto IL_020d;
					IL_01da:
					gate2 = Gate;
					num10 = (int)((num2 * 528895630) ^ 0x6B8E17E2);
					continue;
					end_IL_01ef:
					break;
				}
				break;
			}
			goto IL_02ab;
			end_IL_00df:;
		}
		finally
		{
			if (lockTaken)
			{
				while (true)
				{
					IL_02a3:
					int num12 = -550109328;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num12 ^ -453915430)) % 3)
						{
						case 2u:
							goto IL_0271;
						default:
							goto end_IL_0285;
						case 0u:
							break;
						case 1u:
							goto end_IL_0285;
						}
						goto IL_02a3;
						IL_0271:
						Monitor.Exit(gate);
						num12 = (int)((num2 * 2065088818) ^ 0x18592206);
						continue;
						end_IL_0285:
						break;
					}
					break;
				}
			}
		}
		goto IL_02c8;
		IL_02c8:
		return link;
		IL_02ab:
		Action? changed = CloudRecipes.m_Changed;
		if (changed != null)
		{
			changed();
			uint num2 = 441258392u;
		}
		return _link;
	}

	public static SmoothRecipe Smooth()
	{
		object gate = Gate;
		bool lockTaken = false;
		try
		{
			Monitor.Enter(gate, ref lockTaken);
			while (true)
			{
				IL_005b:
				int num = 103403798;
				while (true)
				{
					uint num2;
					int num3;
					switch ((num2 = (uint)(num ^ 0x3394B84C)) % 4)
					{
					case 2u:
					{
						int num4;
						if (_smooth == null)
						{
							num3 = 2067960822;
							num4 = 2067960822;
						}
						else
						{
							num3 = 104475347;
							num4 = 104475347;
						}
						goto IL_002f;
					}
					default:
						goto end_IL_0039;
					case 3u:
						break;
					case 0u:
						goto end_IL_0039;
					case 1u:
						return _smooth;
					}
					goto IL_005b;
					IL_002f:
					num = num3 ^ ((int)num2 * -1411800419);
					continue;
					end_IL_0039:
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
					IL_00a3:
					int num5 = 697074744;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num5 ^ 0x3394B84C)) % 3)
						{
						case 1u:
							goto IL_0071;
						default:
							goto end_IL_0085;
						case 0u:
							break;
						case 2u:
							goto end_IL_0085;
						}
						goto IL_00a3;
						IL_0071:
						Monitor.Exit(gate);
						num5 = ((int)num2 * -996528648) ^ -727068963;
						continue;
						end_IL_0085:
						break;
					}
					break;
				}
			}
		}
		if (MayWait)
		{
			goto IL_00b4;
		}
		goto IL_011c;
		IL_011c:
		int num6 = 1504821618;
		goto IL_00f6;
		IL_00f6:
		SmoothRecipe smoothRecipe = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num6 ^ 0x3394B84C)) % 5)
			{
			case 4u:
				break;
			case 3u:
				gate = Gate;
				num6 = ((int)num2 * -380989446) ^ 0x23FA66A;
				continue;
			case 0u:
				goto IL_011c;
			case 1u:
				throw new CloudUnavailableException(_003CModule_003E.smethod_3<string>(264167736));
			default:
				lockTaken = false;
				try
				{
					Monitor.Enter(gate, ref lockTaken);
					while (true)
					{
						IL_0172:
						int num7 = 1034803561;
						while (true)
						{
							switch ((num2 = (uint)(num7 ^ 0x3394B84C)) % 3)
							{
							case 1u:
								goto IL_0140;
							default:
								goto end_IL_0154;
							case 2u:
								break;
							case 0u:
								goto end_IL_0154;
							}
							goto IL_0172;
							IL_0140:
							_smooth = smoothRecipe;
							num7 = ((int)num2 * -1683177070) ^ 0x727102B6;
							continue;
							end_IL_0154:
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
							IL_01b2:
							int num8 = 1154379260;
							while (true)
							{
								switch ((num2 = (uint)(num8 ^ 0x3394B84C)) % 3)
								{
								case 1u:
									goto IL_0180;
								default:
									goto end_IL_0194;
								case 2u:
									break;
								case 0u:
									goto end_IL_0194;
								}
								goto IL_01b2;
								IL_0180:
								Monitor.Exit(gate);
								num8 = ((int)num2 * -445776043) ^ -1487994762;
								continue;
								end_IL_0194:
								break;
							}
							break;
						}
					}
				}
				return smoothRecipe;
			}
			break;
		}
		goto IL_00b4;
		IL_00b4:
		smoothRecipe = Fetch(new RecipeAsk
		{
			Name = _003CModule_003E.smethod_2<string>(-369409280)
		}, free: true).Smooth ?? throw new CloudUnavailableException(_003CModule_003E.smethod_4<string>(-1503767617));
		num6 = 1146759533;
		goto IL_00f6;
	}

	public static PcRecipe PcCheck()
	{
		object gate = Gate;
		bool lockTaken = false;
		try
		{
			Monitor.Enter(gate, ref lockTaken);
			while (true)
			{
				IL_005b:
				int num = 775718114;
				while (true)
				{
					uint num2;
					int num3;
					switch ((num2 = (uint)(num ^ 0x250F95A7)) % 4)
					{
					case 1u:
					{
						int num4;
						if (_pcCheck == null)
						{
							num3 = -1594501964;
							num4 = -1594501964;
						}
						else
						{
							num3 = -257119525;
							num4 = -257119525;
						}
						goto IL_002f;
					}
					default:
						goto end_IL_0039;
					case 2u:
						break;
					case 0u:
						goto end_IL_0039;
					case 3u:
						return _pcCheck;
					}
					goto IL_005b;
					IL_002f:
					num = num3 ^ (int)(num2 * 964864043);
					continue;
					end_IL_0039:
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
					IL_00a3:
					int num5 = 1833038377;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num5 ^ 0x250F95A7)) % 3)
						{
						case 2u:
							goto IL_0071;
						default:
							goto end_IL_0085;
						case 0u:
							break;
						case 1u:
							goto end_IL_0085;
						}
						goto IL_00a3;
						IL_0071:
						Monitor.Exit(gate);
						num5 = ((int)num2 * -1061628023) ^ 0x16B2A73E;
						continue;
						end_IL_0085:
						break;
					}
					break;
				}
			}
		}
		if (MayWait)
		{
			goto IL_00b4;
		}
		goto IL_0119;
		IL_00f3:
		int num6;
		PcRecipe pcRecipe = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num6 ^ 0x250F95A7)) % 5)
			{
			case 3u:
				break;
			case 0u:
				gate = Gate;
				num6 = ((int)num2 * -1481285930) ^ 0x2CF7648D;
				continue;
			case 2u:
				goto IL_0119;
			case 1u:
				throw new CloudUnavailableException(_003CModule_003E.smethod_4<string>(854133197));
			default:
				lockTaken = false;
				try
				{
					Monitor.Enter(gate, ref lockTaken);
					_pcCheck = pcRecipe;
					return pcRecipe;
				}
				finally
				{
					if (lockTaken)
					{
						while (true)
						{
							IL_018c:
							int num7 = 1202074712;
							while (true)
							{
								switch ((num2 = (uint)(num7 ^ 0x250F95A7)) % 3)
								{
								case 2u:
									goto IL_015a;
								default:
									goto end_IL_016e;
								case 0u:
									break;
								case 1u:
									goto end_IL_016e;
								}
								goto IL_018c;
								IL_015a:
								Monitor.Exit(gate);
								num7 = ((int)num2 * -821206009) ^ 0x788D757E;
								continue;
								end_IL_016e:
								break;
							}
							break;
						}
					}
				}
			}
			break;
		}
		goto IL_00b4;
		IL_00b4:
		pcRecipe = Fetch(new RecipeAsk
		{
			Name = _003CModule_003E.smethod_3<string>(1093731442)
		}, free: true).PcCheck ?? throw new CloudUnavailableException(_003CModule_003E.smethod_5<string>(-369818536));
		num6 = 380240311;
		goto IL_00f3;
		IL_0119:
		num6 = 71788382;
		goto IL_00f3;
	}

	public static CoresRecipe Cores()
	{
		string leaseForCloud = TacLicense.LeaseForCloud;
		object gate = Gate;
		bool lockTaken = false;
		try
		{
			Monitor.Enter(gate, ref lockTaken);
			while (true)
			{
				IL_0094:
				int num = 135315592;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x7A7FCBE)) % 5)
					{
					case 3u:
					{
						int num5;
						int num6;
						if (_coresLease == leaseForCloud)
						{
							num5 = 131742897;
							num6 = 131742897;
						}
						else
						{
							num5 = 1547790687;
							num6 = 1547790687;
						}
						num = num5 ^ (int)(num2 * 1232033641);
						continue;
					}
					case 2u:
					{
						int num3;
						int num4;
						if (_cores == null)
						{
							num3 = -1485038079;
							num4 = -1485038079;
						}
						else
						{
							num3 = -875072336;
							num4 = -875072336;
						}
						num = num3 ^ ((int)num2 * -1372045112);
						continue;
					}
					default:
						goto end_IL_006e;
					case 0u:
						break;
					case 1u:
						goto end_IL_006e;
					case 4u:
						return _cores;
					}
					goto IL_0094;
					continue;
					end_IL_006e:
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
					IL_00dd:
					int num7 = 83593077;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num7 ^ 0x7A7FCBE)) % 3)
						{
						case 1u:
							goto IL_00ab;
						default:
							goto end_IL_00bf;
						case 2u:
							break;
						case 0u:
							goto end_IL_00bf;
						}
						goto IL_00dd;
						IL_00ab:
						Monitor.Exit(gate);
						num7 = ((int)num2 * -228804306) ^ -1494239357;
						continue;
						end_IL_00bf:
						break;
					}
					break;
				}
			}
		}
		if (MayWait)
		{
			goto IL_0107;
		}
		goto IL_0159;
		IL_0159:
		int num8 = 159069604;
		goto IL_0133;
		IL_0133:
		CoresRecipe coresRecipe = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num8 ^ 0x7A7FCBE)) % 5)
			{
			case 4u:
				gate = Gate;
				num8 = ((int)num2 * -1762897654) ^ 0x1A854F32;
				continue;
			case 3u:
				break;
			case 0u:
				goto IL_0159;
			case 1u:
				throw new CloudUnavailableException(_003CModule_003E.smethod_4<string>(854133197));
			default:
				lockTaken = false;
				try
				{
					Monitor.Enter(gate, ref lockTaken);
					while (true)
					{
						IL_01c9:
						int num9 = 253402591;
						while (true)
						{
							switch ((num2 = (uint)(num9 ^ 0x7A7FCBE)) % 4)
							{
							case 3u:
								_coresLease = leaseForCloud;
								num9 = ((int)num2 * -1660009345) ^ 0x33C3B771;
								continue;
							case 1u:
								_cores = coresRecipe;
								num9 = ((int)num2 * -531923841) ^ 0x287F875A;
								continue;
							default:
								goto end_IL_01a7;
							case 0u:
								break;
							case 2u:
								goto end_IL_01a7;
							}
							goto IL_01c9;
							continue;
							end_IL_01a7:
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
							IL_0209:
							int num10 = 1103322879;
							while (true)
							{
								switch ((num2 = (uint)(num10 ^ 0x7A7FCBE)) % 3)
								{
								case 1u:
									goto IL_01d7;
								default:
									goto end_IL_01eb;
								case 2u:
									break;
								case 0u:
									goto end_IL_01eb;
								}
								goto IL_0209;
								IL_01d7:
								Monitor.Exit(gate);
								num10 = (int)((num2 * 490001607) ^ 0x6D6BFB2A);
								continue;
								end_IL_01eb:
								break;
							}
							break;
						}
					}
				}
				return coresRecipe;
			}
			break;
		}
		goto IL_0107;
		IL_0107:
		coresRecipe = Fetch(new RecipeAsk
		{
			Name = _003CModule_003E.smethod_4<string>(698086564)
		}, free: false).Cores ?? throw new CloudUnavailableException(_003CModule_003E.smethod_2<string>(-1162852965));
		num8 = 38917918;
		goto IL_0133;
	}

	public static LibSpot? Picture(IReadOnlyList<LibFile> libs)
	{
		object gate = default;
		LibFile current = default;
		while (true)
		{
			int num = 1565838290;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x79543750)) % 3)
				{
				case 1u:
					goto IL_000f;
				case 0u:
					break;
				default:
				{
					bool lockTaken = false;
					try
					{
						Monitor.Enter(gate, ref lockTaken);
						while (true)
						{
							IL_00b9:
							int num3 = 204078899;
							while (true)
							{
								switch ((num2 = (uint)(num3 ^ 0x79543750)) % 4)
								{
								case 3u:
								{
									int num4;
									if (libs.All((LibFile l) => _picture.ContainsKey(l.Size)))
									{
										num3 = 384472406;
										num4 = 384472406;
									}
									else
									{
										num3 = 1107373037;
										num4 = 1107373037;
									}
									continue;
								}
								default:
									goto end_IL_0097;
								case 0u:
									break;
								case 1u:
									goto end_IL_0097;
								case 2u:
									return libs.Select((LibFile l) => _picture[l.Size]).FirstOrDefault((LibSpot s) => s != null);
								}
								goto IL_00b9;
								continue;
								end_IL_0097:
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
								IL_014e:
								int num5 = 1928639553;
								while (true)
								{
									switch ((num2 = (uint)(num5 ^ 0x79543750)) % 3)
									{
									case 1u:
										goto IL_011c;
									default:
										goto end_IL_0130;
									case 0u:
										break;
									case 2u:
										goto end_IL_0130;
									}
									goto IL_014e;
									IL_011c:
									Monitor.Exit(gate);
									num5 = ((int)num2 * -648611693) ^ -1125332937;
									continue;
									end_IL_0130:
									break;
								}
								break;
							}
						}
					}
					if (!MayWait)
					{
						num2 = 1656062342u;
						ThreadPool.QueueUserWorkItem((object? _) =>
						{
							try
							{
								Picture(libs);
							}
							catch
							{
							}
						});
						throw new CloudUnavailableException(_003CModule_003E.smethod_5<string>(-1961428191));
					}
					LibSpot picture = Fetch(new RecipeAsk
					{
						Name = _003CModule_003E.smethod_4<string>(1684743316),
						Libs = libs.ToList()
					}, free: true).Picture;
					gate = Gate;
					lockTaken = false;
					try
					{
						Monitor.Enter(gate, ref lockTaken);
						IEnumerator<LibFile> enumerator = libs.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0263:
								int num6;
								int num7;
								if (enumerator.MoveNext())
								{
									num6 = 1942316236;
									num7 = 1942316236;
								}
								else
								{
									num6 = 1483175352;
									num7 = 1483175352;
								}
								while (true)
								{
									switch ((num2 = (uint)(num6 ^ 0x79543750)) % 5)
									{
									case 4u:
										current = enumerator.Current;
										num6 = 1504376452;
										continue;
									case 1u:
										_picture[current.Size] = ((picture == null || picture.Size != current.Size) ? null : picture);
										num6 = 1539455447;
										continue;
									case 0u:
										num6 = 1942316236;
										continue;
									default:
										goto end_IL_0231;
									case 3u:
										break;
									case 2u:
										goto end_IL_0231;
									}
									goto IL_0263;
									continue;
									end_IL_0231:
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
									IL_02af:
									int num8 = 1741079662;
									while (true)
									{
										switch ((num2 = (uint)(num8 ^ 0x79543750)) % 3)
										{
										case 1u:
											goto IL_027c;
										default:
											goto end_IL_0291;
										case 2u:
											break;
										case 0u:
											goto end_IL_0291;
										}
										goto IL_02af;
										IL_027c:
										enumerator.Dispose();
										num8 = (int)((num2 * 986769722) ^ 0x1A816BDD);
										continue;
										end_IL_0291:
										break;
									}
									break;
								}
							}
						}
					}
					finally
					{
						if (lockTaken)
						{
							while (true)
							{
								IL_02ee:
								int num9 = 466951577;
								while (true)
								{
									switch ((num2 = (uint)(num9 ^ 0x79543750)) % 3)
									{
									case 2u:
										goto IL_02bc;
									default:
										goto end_IL_02d0;
									case 0u:
										break;
									case 1u:
										goto end_IL_02d0;
									}
									goto IL_02ee;
									IL_02bc:
									Monitor.Exit(gate);
									num9 = (int)(num2 * 1294633783) ^ -784167489;
									continue;
									end_IL_02d0:
									break;
								}
								break;
							}
						}
					}
					Action? changed = CloudRecipes.m_Changed;
					if (changed != null)
					{
						changed();
						num2 = 1333662623u;
					}
					return picture;
				}
				}
				break;
				IL_000f:
				gate = Gate;
				num = (int)(num2 * 1645535534) ^ -1916213638;
			}
		}
	}

	public static IReadOnlyDictionary<string, byte[]> PictureFiles()
	{
		string leaseForCloud = TacLicense.LeaseForCloud;
		object gate = default;
		IReadOnlyDictionary<string, byte[]> pictureFiles = default;
		FileBlob current = default;
		string name = default;
		byte[] array = default;
		while (true)
		{
			int num = -6729380;
			while (true)
			{
				Dictionary<string, byte[]> dictionary;
				int num16;
				uint num2;
				switch ((num2 = (uint)(num ^ -669970035)) % 3)
				{
				case 1u:
					goto IL_0008;
				case 2u:
					break;
				default:
					{
						bool lockTaken = false;
						try
						{
							Monitor.Enter(gate, ref lockTaken);
							while (true)
							{
								IL_00e7:
								int num3 = -1057936760;
								while (true)
								{
									switch ((num2 = (uint)(num3 ^ -669970035)) % 6)
									{
									case 5u:
										pictureFiles = _pictureFiles;
										num3 = (int)(num2 * 1868698259) ^ -857965594;
										continue;
									case 4u:
									{
										int num6;
										int num7;
										if (!(_pictureFilesLease == leaseForCloud))
										{
											num6 = -359299508;
											num7 = -359299508;
										}
										else
										{
											num6 = -1995238390;
											num7 = -1995238390;
										}
										num3 = num6 ^ ((int)num2 * -1267575561);
										continue;
									}
									case 3u:
									{
										int num4;
										int num5;
										if (_pictureFiles != null)
										{
											num4 = 1643864996;
											num5 = 1643864996;
										}
										else
										{
											num4 = 2005844693;
											num5 = 2005844693;
										}
										num3 = num4 ^ ((int)num2 * -1607652099);
										continue;
									}
									default:
										goto end_IL_00bd;
									case 0u:
										break;
									case 1u:
										goto end_IL_00bd;
									case 2u:
										return pictureFiles;
									}
									goto IL_00e7;
									continue;
									end_IL_00bd:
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
									IL_0129:
									int num8 = -1605509641;
									while (true)
									{
										switch ((num2 = (uint)(num8 ^ -669970035)) % 3)
										{
										case 1u:
											goto IL_00f7;
										default:
											goto end_IL_010b;
										case 0u:
											break;
										case 2u:
											goto end_IL_010b;
										}
										goto IL_0129;
										IL_00f7:
										Monitor.Exit(gate);
										num8 = (int)(num2 * 1897291257) ^ -1096754809;
										continue;
										end_IL_010b:
										break;
									}
									break;
								}
							}
						}
						if (!MayWait)
						{
							num2 = 425774195u;
							throw new InvalidOperationException(_003CModule_003E.smethod_2<string>(-279249429));
						}
						List<FileBlob>? obj = Fetch(new RecipeAsk
						{
							Name = _003CModule_003E.smethod_3<string>(-1587494003)
						}, free: true).Files ?? new List<FileBlob>();
						dictionary = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
						using (List<FileBlob>.Enumerator enumerator = obj.GetEnumerator())
						{
							while (true)
							{
								IL_0334:
								int num9;
								int num10;
								if (!enumerator.MoveNext())
								{
									num9 = -979513606;
									num10 = -979513606;
								}
								else
								{
									num9 = -630195507;
									num10 = -630195507;
								}
								while (true)
								{
									switch ((num2 = (uint)(num9 ^ -669970035)) % 14)
									{
									case 13u:
									{
										int num15;
										if (!lockTaken)
										{
											num9 = -849175181;
											num15 = -849175181;
										}
										else
										{
											num9 = -98995940;
											num15 = -98995940;
										}
										continue;
									}
									case 12u:
										current = enumerator.Current;
										num9 = -1339227395;
										continue;
									case 10u:
										lockTaken = false;
										num9 = -1286989118;
										continue;
									case 9u:
									{
										int num13;
										if (name == _003CModule_003E.smethod_2<string>(304823360))
										{
											num9 = -1576253629;
											num13 = -1576253629;
										}
										else
										{
											num9 = -127224543;
											num13 = -127224543;
										}
										continue;
									}
									case 7u:
										dictionary[current.Name] = array;
										num9 = -9621836;
										continue;
									case 6u:
									{
										name = current.Name;
										int num14;
										if (name == _003CModule_003E.smethod_4<string>(-2053600203))
										{
											num9 = -1576253629;
											num14 = -1576253629;
										}
										else
										{
											num9 = -676697336;
											num14 = -676697336;
										}
										continue;
									}
									case 5u:
									{
										array = Convert.FromBase64String(current.Data);
										int num12;
										if (!string.Equals(Convert.ToHexString(SHA256.HashData(array)), current.Sha256, StringComparison.OrdinalIgnoreCase))
										{
											num9 = -921031201;
											num12 = -921031201;
										}
										else
										{
											num9 = -1264759446;
											num12 = -1264759446;
										}
										continue;
									}
									case 3u:
										num9 = -630195507;
										continue;
									case 2u:
										lockTaken = true;
										num9 = -1286989118;
										continue;
									case 0u:
									{
										int num11;
										if (name == _003CModule_003E.smethod_4<string>(-236333332))
										{
											num9 = -1576253629;
											num11 = -1576253629;
										}
										else
										{
											num9 = -129076129;
											num11 = -129076129;
										}
										continue;
									}
									default:
										goto end_IL_02da;
									case 1u:
										break;
									case 4u:
										throw new TacException(_003CModule_003E.smethod_6<string>(960824865));
									case 8u:
										throw new TacException(_003CModule_003E.smethod_4<string>(-2131025536));
									case 11u:
										goto end_IL_02da;
									}
									goto IL_0334;
									continue;
									end_IL_02da:
									break;
								}
								break;
							}
						}
						if (dictionary.Count != 3)
						{
							goto IL_037b;
						}
						goto IL_03a2;
					}
					IL_0380:
					switch ((num2 = (uint)(num16 ^ -669970035)) % 4)
					{
					case 2u:
						break;
					case 0u:
						goto IL_03a2;
					case 1u:
						throw new TacException(_003CModule_003E.smethod_2<string>(-215596300));
					default:
					{
						bool lockTaken = false;
						try
						{
							Monitor.Enter(gate, ref lockTaken);
							while (true)
							{
								IL_0403:
								int num17 = -1953664528;
								while (true)
								{
									switch ((num2 = (uint)(num17 ^ -669970035)) % 3)
									{
									case 1u:
										goto IL_03cb;
									default:
										goto end_IL_03e5;
									case 0u:
										break;
									case 2u:
										goto end_IL_03e5;
									}
									goto IL_0403;
									IL_03cb:
									_pictureFiles = dictionary;
									_pictureFilesLease = leaseForCloud;
									num17 = (int)((num2 * 724998730) ^ 0xA515D92);
									continue;
									end_IL_03e5:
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
									IL_0443:
									int num18 = -1981350535;
									while (true)
									{
										switch ((num2 = (uint)(num18 ^ -669970035)) % 3)
										{
										case 1u:
											goto IL_0411;
										default:
											goto end_IL_0425;
										case 2u:
											break;
										case 0u:
											goto end_IL_0425;
										}
										goto IL_0443;
										IL_0411:
										Monitor.Exit(gate);
										num18 = ((int)num2 * -1940773177) ^ 0x439A7B90;
										continue;
										end_IL_0425:
										break;
									}
									break;
								}
							}
						}
						return dictionary;
					}
					}
					goto IL_037b;
					IL_03a2:
					gate = Gate;
					num16 = -2065357182;
					goto IL_0380;
					IL_037b:
					num16 = -1358871312;
					goto IL_0380;
				}
				break;
				IL_0008:
				gate = Gate;
				num = (int)((num2 * 1985707860) ^ 0x214DC49A);
			}
		}
	}

	public static (byte[] Program, string Ticket) CameraFix()
	{
		if (!MayWait)
		{
			uint num = 1699890322u;
			throw new InvalidOperationException(_003CModule_003E.smethod_4<string>(-121465010));
		}
		List<FileBlob>? obj = Fetch(new RecipeAsk
		{
			Name = _003CModule_003E.smethod_3<string>(-944152820)
		}, free: true).Files ?? new List<FileBlob>();
		byte[] array = null;
		string text = null;
		using (List<FileBlob>.Enumerator enumerator = obj.GetEnumerator())
		{
			byte[] array2 = default;
			FileBlob current = default;
			while (true)
			{
				IL_01bf:
				int num2;
				int num3;
				if (!enumerator.MoveNext())
				{
					num2 = -155042728;
					num3 = -155042728;
				}
				else
				{
					num2 = -1771887161;
					num3 = -1771887161;
				}
				while (true)
				{
					uint num;
					switch ((num = (uint)(num2 ^ -2039724076)) % 12)
					{
					case 11u:
					{
						int num6;
						int num7;
						if (string.Equals(Convert.ToHexString(SHA256.HashData(array2)), current.Sha256, StringComparison.OrdinalIgnoreCase))
						{
							num6 = -1349280115;
							num7 = -1349280115;
						}
						else
						{
							num6 = -378843181;
							num7 = -378843181;
						}
						num2 = num6 ^ (int)(num * 1161104217);
						continue;
					}
					case 10u:
						num2 = (int)(num * 980313809) ^ -112535677;
						continue;
					case 9u:
						text = Encoding.ASCII.GetString(array2);
						num2 = (int)((num * 923292308) ^ 0x466B9D01);
						continue;
					case 7u:
						current = enumerator.Current;
						array2 = Convert.FromBase64String(current.Data);
						num2 = -1699660745;
						continue;
					case 6u:
					{
						int num5;
						if (current.Name == _003CModule_003E.smethod_3<string>(-1945898212))
						{
							num2 = -1012310370;
							num5 = -1012310370;
						}
						else
						{
							num2 = -770746813;
							num5 = -770746813;
						}
						continue;
					}
					case 5u:
						num2 = -1771887161;
						continue;
					case 3u:
					{
						int num4;
						if (!(current.Name == _003CModule_003E.smethod_5<string>(973407803)))
						{
							num2 = -2030248256;
							num4 = -2030248256;
						}
						else
						{
							num2 = -861103079;
							num4 = -861103079;
						}
						continue;
					}
					case 2u:
						array = array2;
						num2 = (int)(num * 486884976) ^ -400602990;
						continue;
					default:
						goto end_IL_016d;
					case 1u:
						break;
					case 4u:
						throw new TacException(_003CModule_003E.smethod_5<string>(-704538319));
					case 8u:
						throw new TacException(_003CModule_003E.smethod_2<string>(-551856919));
					case 0u:
						goto end_IL_016d;
					}
					goto IL_01bf;
					continue;
					end_IL_016d:
					break;
				}
				break;
			}
		}
		if (array != null)
		{
			while (true)
			{
				int num8 = -627736000;
				while (true)
				{
					uint num;
					switch ((num = (uint)(num8 ^ -2039724076)) % 5)
					{
					case 3u:
						break;
					case 1u:
					{
						int num9;
						int num10;
						if (text != null)
						{
							num9 = 956873072;
							num10 = 956873072;
						}
						else
						{
							num9 = 2137904983;
							num10 = 2137904983;
						}
						num8 = num9 ^ ((int)num * -1676180318);
						continue;
					}
					case 4u:
						goto end_IL_0251;
					case 0u:
						goto end_IL_0277;
					default:
						return (Program: array, Ticket: text);
					}
					int num11;
					if (!text.StartsWith(_003CModule_003E.smethod_6<string>(-932993030), StringComparison.Ordinal))
					{
						num8 = -279543553;
						num11 = -279543553;
					}
					else
					{
						num8 = -1274213290;
						num11 = -1274213290;
					}
					continue;
					end_IL_0251:
					break;
				}
				continue;
				end_IL_0277:
				break;
			}
		}
		throw new TacException(_003CModule_003E.smethod_3<string>(-833029057));
	}

	public static string LaunchPicture(string resolution, int detail, bool beta = false)
	{
		object gate = Gate;
		bool lockTaken = false;
		Dictionary<string, string> dictionary;
		try
		{
			Monitor.Enter(gate, ref lockTaken);
			dictionary = _launch;
		}
		finally
		{
			if (lockTaken)
			{
				while (true)
				{
					IL_0051:
					int num = 607995896;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x1F6073D6)) % 3)
						{
						case 1u:
							goto IL_001f;
						default:
							goto end_IL_0033;
						case 2u:
							break;
						case 0u:
							goto end_IL_0033;
						}
						goto IL_0051;
						IL_001f:
						Monitor.Exit(gate);
						num = ((int)num2 * -381437479) ^ 0x33F5BC;
						continue;
						end_IL_0033:
						break;
					}
					break;
				}
			}
		}
		if (dictionary == null)
		{
			FileBlob fileBlob = default;
			while (true)
			{
				int num3 = 141148441;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num3 ^ 0x1F6073D6)) % 7)
					{
					case 6u:
						break;
					case 5u:
						goto IL_00a9;
					case 4u:
						gate = Gate;
						num3 = (int)(num2 * 1712216812) ^ -81300340;
						continue;
					case 1u:
					{
						int num4;
						int num5;
						if (MayWait)
						{
							num4 = -1175442993;
							num5 = -1175442993;
						}
						else
						{
							num4 = -1964478073;
							num5 = -1964478073;
						}
						num3 = num4 ^ ((int)num2 * -1507435372);
						continue;
					}
					case 3u:
						goto end_IL_013f;
					default:
						goto end_IL_016d;
					case 2u:
						throw new CloudUnavailableException(_003CModule_003E.smethod_5<string>(-1961428191));
					}
					byte[] array = Convert.FromBase64String(fileBlob.Data);
					if (string.Equals(Convert.ToHexString(SHA256.HashData(array)), fileBlob.Sha256, StringComparison.OrdinalIgnoreCase))
					{
						dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(array) ?? throw new TacException(_003CModule_003E.smethod_4<string>(45640168));
						num3 = 1054063741;
						continue;
					}
					throw new TacException(_003CModule_003E.smethod_5<string>(1639707930));
					IL_00a9:
					List<FileBlob>? files = Fetch(new RecipeAsk
					{
						Name = _003CModule_003E.smethod_5<string>(-2102826754)
					}, free: true).Files;
					object obj;
					if (files != null)
					{
						obj = files.FirstOrDefault((FileBlob f) => f.Name == _003CModule_003E.smethod_2<string>(-1919150243));
						if (obj != null)
						{
							fileBlob = (FileBlob)obj;
							num3 = 2039311901;
							continue;
						}
					}
					else
					{
						obj = null;
					}
					throw new CloudUnavailableException(_003CModule_003E.smethod_3<string>(932541839));
					continue;
					end_IL_013f:
					break;
				}
				continue;
				end_IL_016d:
				break;
			}
			lockTaken = false;
			try
			{
				Monitor.Enter(gate, ref lockTaken);
				_launch = dictionary;
			}
			finally
			{
				if (lockTaken)
				{
					while (true)
					{
						IL_01c2:
						int num6 = 256857874;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num6 ^ 0x1F6073D6)) % 3)
							{
							case 1u:
								goto IL_0190;
							default:
								goto end_IL_01a4;
							case 2u:
								break;
							case 0u:
								goto end_IL_01a4;
							}
							goto IL_01c2;
							IL_0190:
							Monitor.Exit(gate);
							num6 = ((int)num2 * -26920692) ^ 0x1170175D;
							continue;
							end_IL_01a4:
							break;
						}
						break;
					}
				}
			}
		}
		if (beta)
		{
			goto IL_0256;
		}
		goto IL_0291;
		IL_0291:
		string value = default;
		int num7;
		int num8;
		if (dictionary.TryGetValue(LaunchPictureProtocol.Key(resolution, detail), out value))
		{
			num7 = 1838889526;
			num8 = 1838889526;
		}
		else
		{
			num7 = 64339330;
			num8 = 64339330;
		}
		goto IL_025b;
		IL_025b:
		string value2 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num7 ^ 0x1F6073D6)) % 6)
			{
			case 5u:
			{
				int num9;
				int num10;
				if (!dictionary.TryGetValue(LaunchPictureProtocol.Key(resolution, detail, beta: true), out value2))
				{
					num9 = 16410966;
					num10 = 16410966;
				}
				else
				{
					num9 = 2095739732;
					num10 = 2095739732;
				}
				num7 = num9 ^ (int)(num2 * 1434560371);
				continue;
			}
			case 0u:
				break;
			case 3u:
				goto IL_0291;
			case 1u:
				return value2;
			case 4u:
				throw new TacException(_003CModule_003E.smethod_5<string>(-131457421));
			default:
				return value;
			}
			break;
		}
		goto IL_0256;
		IL_0256:
		num7 = 923882195;
		goto IL_025b;
	}

	public static void Warm()
	{
		if (Interlocked.Exchange(ref _warming, 1) != 1)
		{
			goto IL_0010;
		}
		goto IL_0025;
		IL_0025:
		int num = -1248026881;
		goto IL_002a;
		IL_002a:
		switch ((uint)(num ^ -1705337288) % 4u)
		{
		case 2u:
			break;
		case 0u:
			goto IL_0025;
		default:
			return;
		case 1u:
			return;
		case 3u:
			return;
		}
		goto IL_0010;
		IL_0010:
		ThreadPool.QueueUserWorkItem((object? _) =>
		{
			try
			{
				try
				{
					if (Link() != null)
					{
						while (true)
						{
							IL_0039:
							int num2 = -460154636;
							while (true)
							{
								uint num3;
								switch ((num3 = (uint)(num2 ^ -559924025)) % 3)
								{
								case 2u:
									goto IL_0009;
								default:
									goto end_IL_001c;
								case 0u:
									break;
								case 1u:
									goto end_IL_001c;
								}
								goto IL_0039;
								IL_0009:
								TacConfigStore.EnsureAdbEnabled();
								num2 = (int)((num3 * 1788973993) ^ 0x63ECED92);
								continue;
								end_IL_001c:
								break;
							}
							break;
						}
					}
				}
				catch
				{
				}
				try
				{
					Cores();
				}
				catch
				{
				}
				try
				{
					LaunchPicture(_003CModule_003E.smethod_4<string>(158093279), 2);
				}
				catch
				{
				}
			}
			finally
			{
				Interlocked.Exchange(ref _warming, 0);
			}
		});
		num = -356757619;
		goto IL_002a;
	}

	public static void ForgetPro()
	{
	}

	private static RecipeAnswer Fetch(RecipeAsk recipe, bool free)
	{
		string key = recipe.Name + _003CModule_003E.smethod_4<string>(1556362443) + (free ? _003CModule_003E.smethod_6<string>(126921838) : (TacLicense.LeaseForCloud ?? _003CModule_003E.smethod_2<string>(196668535)));
		long tickCount = Environment.TickCount64;
		Dictionary<string, (long, int, string, bool)> refused = Refused;
		bool lockTaken = false;
		try
		{
			Monitor.Enter(refused, ref lockTaken);
			(long, int, string, bool) value = default;
			while (true)
			{
				IL_00f4:
				int num = 1886368813;
				while (true)
				{
					uint num2;
					object ex;
					switch ((num2 = (uint)(num ^ 0x21656BFE)) % 6)
					{
					case 5u:
						if (!value.Item4)
						{
							num = ((int)num2 * -595786047) ^ 0x7BB6A0DB;
							continue;
						}
						ex = new CloudUnavailableException(value.Item3);
						goto IL_0116;
					case 3u:
					{
						int num5;
						int num6;
						if (Refused.TryGetValue(key, out value))
						{
							num5 = 607565585;
							num6 = 607565585;
						}
						else
						{
							num5 = 21582768;
							num6 = 21582768;
						}
						num = num5 ^ (int)(num2 * 1720882284);
						continue;
					}
					case 1u:
					{
						int num3;
						int num4;
						if (tickCount >= value.Item1)
						{
							num3 = -1860796358;
							num4 = -1860796358;
						}
						else
						{
							num3 = -1321021999;
							num4 = -1321021999;
						}
						num = num3 ^ ((int)num2 * -1777392086);
						continue;
					}
					default:
						goto end_IL_00ca;
					case 4u:
						break;
					case 0u:
						ex = new TacException(value.Item3);
						goto IL_0116;
					case 2u:
						goto end_IL_00ca;
						IL_0116:
						throw ex;
					}
					goto IL_00f4;
					continue;
					end_IL_00ca:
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
					IL_0150:
					int num7 = 1834229983;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num7 ^ 0x21656BFE)) % 3)
						{
						case 2u:
							goto IL_011e;
						default:
							goto end_IL_0132;
						case 0u:
							break;
						case 1u:
							goto end_IL_0132;
						}
						goto IL_0150;
						IL_011e:
						Monitor.Exit(refused);
						num7 = (int)(num2 * 241056190) ^ -1862848158;
						continue;
						end_IL_0132:
						break;
					}
					break;
				}
			}
		}
		try
		{
			CloudAsk cloudAsk = CloudClient.NewAsk(free);
			cloudAsk.Recipe = recipe;
			RecipeAnswer result = CloudClient.Require(CloudClient.Ask(cloudAsk)).Recipe ?? new RecipeAnswer();
			refused = Refused;
			lockTaken = false;
			try
			{
				Monitor.Enter(refused, ref lockTaken);
				Refused.Remove(key);
			}
			finally
			{
				if (lockTaken)
				{
					while (true)
					{
						IL_01d5:
						int num8 = 444021015;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num8 ^ 0x21656BFE)) % 3)
							{
							case 2u:
								goto IL_01a3;
							default:
								goto end_IL_01b7;
							case 0u:
								break;
							case 1u:
								goto end_IL_01b7;
							}
							goto IL_01d5;
							IL_01a3:
							Monitor.Exit(refused);
							num8 = ((int)num2 * -502915393) ^ -2076046365;
							continue;
							end_IL_01b7:
							break;
						}
						break;
					}
				}
			}
			return result;
		}
		catch (Exception ex2) when ((ex2 is CloudUnavailableException || ex2 is TacException) ? true : false)
		{
			refused = Refused;
			bool lockTaken2 = false;
			try
			{
				Monitor.Enter(refused, ref lockTaken2);
				int num13 = default;
				while (true)
				{
					IL_0311:
					int num9 = 378875458;
					while (true)
					{
						uint num2;
						int num12;
						switch ((num2 = (uint)(num9 ^ 0x21656BFE)) % 7)
						{
						case 6u:
							num12 = 1;
							goto IL_022a;
						case 5u:
						{
							if (!Refused.TryGetValue(key, out (long, int, string, bool) value2))
							{
								num9 = (int)((num2 * 296644843) ^ 0x79508AA0);
								continue;
							}
							num12 = value2.Item2 + 1;
							goto IL_022a;
						}
						case 3u:
							Refused.Clear();
							num9 = ((int)num2 * -258185408) ^ 0x13EB2B67;
							continue;
						case 2u:
							Refused[key] = (Environment.TickCount64 + RetryAfterMs(num13), num13, ex2.Message, ex2 is CloudUnavailableException);
							num9 = 530346113;
							continue;
						case 1u:
						{
							int num10;
							int num11;
							if (Refused.Count > 64)
							{
								num10 = 561305120;
								num11 = 561305120;
							}
							else
							{
								num10 = 1867064143;
								num11 = 1867064143;
							}
							num9 = num10 ^ (int)(num2 * 423037688);
							continue;
						}
						default:
							goto end_IL_02e3;
						case 0u:
							break;
						case 4u:
							goto end_IL_02e3;
							IL_022a:
							num13 = num12;
							num9 = 1243389141;
							continue;
						}
						goto IL_0311;
						continue;
						end_IL_02e3:
						break;
					}
					break;
				}
			}
			finally
			{
				if (lockTaken2)
				{
					while (true)
					{
						IL_0352:
						int num14 = 2092508123;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num14 ^ 0x21656BFE)) % 3)
							{
							case 2u:
								goto IL_0320;
							default:
								goto end_IL_0334;
							case 0u:
								break;
							case 1u:
								goto end_IL_0334;
							}
							goto IL_0352;
							IL_0320:
							Monitor.Exit(refused);
							num14 = (int)(num2 * 1286108243) ^ -562130095;
							continue;
							end_IL_0334:
							break;
						}
						break;
					}
				}
			}
			throw;
		}
	}

	internal static int RetryAfterMs(int failures)
	{
		if (failures > 1)
		{
			goto IL_0072;
		}
		goto IL_00fc;
		IL_0072:
		int num = 2085343157;
		goto IL_00b6;
		IL_00b6:
		int result = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ 0x3A303E17)) % 13)
			{
			case 12u:
				num = (int)((num2 * 1444488694) ^ 0x1875CB85);
				continue;
			case 11u:
				num = (int)(num2 * 1132407586) ^ -212391555;
				continue;
			case 10u:
				num = ((int)num2 * -1894825632) ^ 0x173EE627;
				continue;
			case 9u:
				num = ((int)num2 * -990394181) ^ 0x42E93;
				continue;
			case 8u:
				result = 15000;
				num = 295902346;
				continue;
			case 7u:
				goto IL_0058;
			case 6u:
				result = 300000;
				num = 812310183;
				continue;
			case 4u:
				break;
			case 3u:
				num = (int)(num2 * 830459847) ^ -1221999170;
				continue;
			case 1u:
				switch (failures)
				{
				case 2:
					break;
				case 3:
					goto IL_0058;
				default:
					goto IL_009c;
				case 4:
					goto IL_00ab;
				}
				goto case 8u;
			case 0u:
				goto IL_00ab;
			case 5u:
				goto IL_00fc;
			default:
				{
					return result;
				}
				IL_00ab:
				result = 120000;
				num = 1758854388;
				continue;
				IL_009c:
				num = (int)((num2 * 451552313) ^ 0x38FE4D45);
				continue;
				IL_0058:
				result = 45000;
				num = 1449011531;
				continue;
			}
			break;
		}
		goto IL_0072;
		IL_00fc:
		result = 5000;
		num = 1402600923;
		goto IL_00b6;
	}

	internal static void ForgetRefusalsForTests()
	{
		Dictionary<string, (long, int, string, bool)> refused = Refused;
		bool lockTaken = false;
		try
		{
			Monitor.Enter(refused, ref lockTaken);
			Refused.Clear();
		}
		finally
		{
			if (lockTaken)
			{
				while (true)
				{
					IL_0051:
					int num = 2112005846;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x2E030C57)) % 3)
						{
						case 1u:
							goto IL_0021;
						default:
							goto end_IL_0034;
						case 0u:
							break;
						case 2u:
							goto end_IL_0034;
						}
						goto IL_0051;
						IL_0021:
						Monitor.Exit(refused);
						num = (int)((num2 * 2058941043) ^ 0x63E537A2);
						continue;
						end_IL_0034:
						break;
					}
					break;
				}
			}
		}
	}

	static CloudRecipes()
	{
		while (true)
		{
			int num = 776141439;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x4E9CAC68)) % 3)
				{
				case 1u:
					goto IL_000c;
				case 0u:
					break;
				default:
					LinkFetch = new object();
					Refused = new Dictionary<string, (long, int, string, bool)>(StringComparer.Ordinal);
					return;
				}
				break;
				IL_000c:
				_picture = new Dictionary<long, LibSpot>();
				num = (int)((num2 * 1024457897) ^ 0x27C62F04);
			}
		}
	}
}
