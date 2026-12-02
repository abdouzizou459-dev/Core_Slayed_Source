using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;

namespace PanelLoop.Core.Tac;

public sealed class JobProgress
{
	public sealed record Step(string Title, double Weight)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			while (true)
			{
				int num = -489197055;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1503620248)) % 5)
					{
					case 3u:
						stringBuilder.Append('}');
						num = -1491050391;
						continue;
					case 1u:
					{
						stringBuilder.Append(_003CModule_003E.smethod_6<string>(-114342190));
						stringBuilder.Append(_003CModule_003E.smethod_2<string>(1779300031));
						int num3;
						if (!PrintMembers(stringBuilder))
						{
							num = -306574582;
							num3 = -306574582;
						}
						else
						{
							num = -1318269131;
							num3 = -1318269131;
						}
						continue;
					}
					case 0u:
						stringBuilder.Append(' ');
						num = ((int)num2 * -1394058389) ^ -620911915;
						continue;
					case 2u:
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
				int num = 912374250;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x57EC258F)) % 4)
					{
					case 1u:
						builder.Append(_003CModule_003E.smethod_2<string>(38599681));
						num = 159138103;
						continue;
					case 0u:
						builder.Append((object?)Title);
						num = (int)((num2 * 1232027169) ^ 0x5B8300E1);
						continue;
					case 3u:
						break;
					default:
						builder.Append(_003CModule_003E.smethod_5<string>(630837528));
						builder.Append(Weight.ToString());
						return true;
					}
					break;
				}
			}
		}

		[CompilerGenerated]
		public bool Equals(Step? other)
		{
			if ((object)this != other)
			{
				while (true)
				{
					int num = 1856835223;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x30313D44)) % 7)
						{
						case 6u:
						{
							int num7;
							int num8;
							if (!EqualityComparer<string>.Default.Equals(Title__BackingField, other.Title__BackingField))
							{
								num7 = -612784096;
								num8 = -612784096;
							}
							else
							{
								num7 = -654945790;
								num8 = -654945790;
							}
							num = num7 ^ (int)(num2 * 924816879);
							continue;
						}
						case 2u:
						{
							int num5;
							int num6;
							if ((object)other == null)
							{
								num5 = -706043749;
								num6 = -706043749;
							}
							else
							{
								num5 = -231926472;
								num6 = -231926472;
							}
							num = num5 ^ ((int)num2 * -1425549689);
							continue;
						}
						case 1u:
						{
							int num3;
							int num4;
							if (EqualityContract == other.EqualityContract)
							{
								num3 = 28540276;
								num4 = 28540276;
							}
							else
							{
								num3 = 1914365964;
								num4 = 1914365964;
							}
							num = num3 ^ ((int)num2 * -1533422238);
							continue;
						}
						case 3u:
							break;
						case 0u:
							return EqualityComparer<double>.Default.Equals(Weight__BackingField, other.Weight__BackingField);
						case 5u:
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
	}

	private readonly Step[] _steps;

	private readonly double[] _fraction;

	private readonly StageStatus[] _status;

	private readonly object _gate = new object();

	[CompilerGenerated]
	private Action<int, StageStatus, string>? m_StepChanged;

	[CompilerGenerated]
	private Action<double, string>? m_Overall;

	public IReadOnlyList<string> Titles => _steps.Select((Step s) => s.Title).ToList();

	public int Running
	{
		get
		{
			object gate = _gate;
			bool lockTaken = false;
			int result = default;
			try
			{
				Monitor.Enter(gate, ref lockTaken);
				while (true)
				{
					IL_004a:
					int num = 1686494066;
					while (true)
					{
						uint num2;
						switch ((num2 = (uint)(num ^ 0x134307C9)) % 3)
						{
						case 1u:
							goto IL_0013;
						default:
							goto end_IL_002d;
						case 2u:
							break;
						case 0u:
							goto end_IL_002d;
						}
						goto IL_004a;
						IL_0013:
						result = Array.IndexOf(_status, StageStatus.Running);
						num = (int)(num2 * 1815172877) ^ -1859111110;
						continue;
						end_IL_002d:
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
						IL_0088:
						int num3 = 824895485;
						while (true)
						{
							uint num2;
							switch ((num2 = (uint)(num3 ^ 0x134307C9)) % 3)
							{
							case 1u:
								goto IL_0058;
							default:
								goto end_IL_006b;
							case 2u:
								break;
							case 0u:
								goto end_IL_006b;
							}
							goto IL_0088;
							IL_0058:
							Monitor.Exit(gate);
							num3 = (int)(num2 * 356476685) ^ -1919259677;
							continue;
							end_IL_006b:
							break;
						}
						break;
					}
				}
			}
			return result;
		}
	}

	public event Action<int, StageStatus, string>? StepChanged
	{
		[CompilerGenerated]
		add
		{
			Action<int, StageStatus, string> action = this.m_StepChanged;
			Action<int, StageStatus, string> value2 = default;
			Action<int, StageStatus, string> action2 = default;
			while (true)
			{
				int num = 1858095439;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ 0x713A0343)) % 5)
					{
					case 4u:
						value2 = (Action<int, StageStatus, string>)Delegate.Combine(action2, value);
						num = ((int)num2 * -798517450) ^ -630614074;
						continue;
					case 2u:
						action2 = action;
						num = 902669624;
						continue;
					case 0u:
					{
						action = Interlocked.CompareExchange(ref this.m_StepChanged, value2, action2);
						int num3;
						int num4;
						if ((object)action != action2)
						{
							num3 = -1792277189;
							num4 = -1792277189;
						}
						else
						{
							num3 = -1473678609;
							num4 = -1473678609;
						}
						num = num3 ^ ((int)num2 * -386731988);
						continue;
					}
					default:
						return;
					case 3u:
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
			Action<int, StageStatus, string> action = this.m_StepChanged;
			Action<int, StageStatus, string> action2 = default;
			while (true)
			{
				int num = -1595456892;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -1132511495)) % 5)
					{
					case 4u:
						action2 = action;
						num = -1951934227;
						continue;
					case 1u:
					{
						Action<int, StageStatus, string> value2 = (Action<int, StageStatus, string>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref this.m_StepChanged, value2, action2);
						num = ((int)num2 * -1845867307) ^ 0x755E58F9;
						continue;
					}
					case 0u:
					{
						int num3;
						int num4;
						if ((object)action == action2)
						{
							num3 = -1966166417;
							num4 = -1966166417;
						}
						else
						{
							num3 = -1382260808;
							num4 = -1382260808;
						}
						num = num3 ^ (int)(num2 * 1617914039);
						continue;
					}
					default:
						return;
					case 3u:
						break;
					case 2u:
						return;
					}
					break;
				}
			}
		}
	}

	public event Action<double, string>? Overall
	{
		[CompilerGenerated]
		add
		{
			Action<double, string> action = this.m_Overall;
			Action<double, string> action2 = default;
			Action<double, string> value2 = default;
			while (true)
			{
				int num = -15604201;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -577460351)) % 5)
					{
					case 4u:
					{
						int num3;
						int num4;
						if ((object)action == action2)
						{
							num3 = 1383536736;
							num4 = 1383536736;
						}
						else
						{
							num3 = 915044726;
							num4 = 915044726;
						}
						num = num3 ^ ((int)num2 * -440051805);
						continue;
					}
					case 2u:
						action2 = action;
						value2 = (Action<double, string>)Delegate.Combine(action2, value);
						num = -1060857332;
						continue;
					case 1u:
						action = Interlocked.CompareExchange(ref this.m_Overall, value2, action2);
						num = (int)(num2 * 85244892) ^ -1998147962;
						continue;
					default:
						return;
					case 3u:
						break;
					case 0u:
						return;
					}
					break;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			Action<double, string> action = this.m_Overall;
			Action<double, string> action2 = default;
			while (true)
			{
				int num = -593910637;
				while (true)
				{
					uint num2;
					switch ((num2 = (uint)(num ^ -2018214503)) % 4)
					{
					case 3u:
					{
						Action<double, string> value2 = (Action<double, string>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref this.m_Overall, value2, action2);
						int num3;
						int num4;
						if ((object)action == action2)
						{
							num3 = -809830303;
							num4 = -809830303;
						}
						else
						{
							num3 = -1162540382;
							num4 = -1162540382;
						}
						num = num3 ^ (int)(num2 * 1178068191);
						continue;
					}
					case 2u:
						action2 = action;
						num = -188464266;
						continue;
					default:
						return;
					case 0u:
						break;
					case 1u:
						return;
					}
					break;
				}
			}
		}
	}

	public JobProgress(params Step[] steps)
	{
		while (true)
		{
			int num = 353569342;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7FB8B8D8)) % 3)
				{
				case 1u:
					goto IL_0013;
				case 2u:
					break;
				default:
					_status = new StageStatus[steps.Length];
					return;
				}
				break;
				IL_0013:
				_steps = steps;
				_fraction = new double[steps.Length];
				num = (int)(num2 * 1142097891) ^ -757515284;
			}
		}
	}

	public void Start(int step, string note = "")
	{
		Set(step, StageStatus.Running, note, 0.0);
	}

	public void Update(int step, string note, double? fraction = null)
	{
		Set(step, StageStatus.Running, note, fraction);
	}

	public void Done(int step, string note = "")
	{
		Set(step, StageStatus.Done, note, 1.0);
	}

	public void Skip(int step, string note = "")
	{
		Set(step, StageStatus.Skipped, note, 1.0);
	}

	public void Fail(int step, string note)
	{
		Set(step, StageStatus.Failed, note, null);
	}

	public void Stop(string reason)
	{
		int running = Running;
		if (running >= 0)
		{
			goto IL_0027;
		}
		goto IL_00ca;
		IL_0027:
		int num = -55840872;
		goto IL_0099;
		IL_0099:
		int num3 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -187857017)) % 8)
			{
			case 7u:
				Fail(running, reason);
				num = ((int)num2 * -6739738) ^ 0x1930B960;
				continue;
			case 4u:
				break;
			case 3u:
				num3++;
				num = -1271790410;
				continue;
			case 2u:
				goto IL_0039;
			case 1u:
				goto IL_005c;
			case 0u:
				Skip(num3);
				num = (int)(num2 * 1730719148) ^ -1098998260;
				continue;
			default:
				return;
			case 5u:
				goto IL_00ca;
			case 6u:
				return;
			}
			break;
			IL_005c:
			int num4;
			if (num3 >= _steps.Length)
			{
				num = -1412701079;
				num4 = -1412701079;
			}
			else
			{
				num = -52224603;
				num4 = -52224603;
			}
			continue;
			IL_0039:
			int num5;
			if (_status[num3] != StageStatus.Pending)
			{
				num = -1360478964;
				num5 = -1360478964;
			}
			else
			{
				num = -829157945;
				num5 = -829157945;
			}
		}
		goto IL_0027;
		IL_00ca:
		num3 = 0;
		num = -1271790410;
		goto IL_0099;
	}

	public IDisposable Ticking(int step, Func<TimeSpan, (string Note, double? Fraction)> describe)
	{
		DateTime started = DateTime.UtcNow;
		return new Timer((object? _) =>
		{
			try
			{
				if (_status[step] != StageStatus.Running)
				{
					goto IL_0015;
				}
				goto IL_0039;
				IL_0015:
				int num = -2006470135;
				goto IL_001a;
				IL_001a:
				switch ((uint)(num ^ -1671832896) % 4u)
				{
				case 2u:
					break;
				default:
					return;
				case 0u:
					goto IL_0039;
				case 1u:
					return;
				case 3u:
					return;
				}
				goto IL_0015;
				IL_0039:
				var (note, fraction) = describe(DateTime.UtcNow - started);
				Update(step, note, fraction);
				num = -1007119861;
				goto IL_001a;
			}
			catch
			{
			}
		}, null, 1000, 1000);
	}

	public static string Took(TimeSpan t)
	{
		if (!(t.TotalSeconds < 60.0))
		{
			goto IL_0084;
		}
		goto IL_00ba;
		IL_0084:
		int num = -407654907;
		goto IL_0089;
		IL_0089:
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = default;
		while (true)
		{
			uint num2;
			switch ((num2 = (uint)(num ^ -692961858)) % 8)
			{
			case 6u:
				defaultInterpolatedStringHandler.AppendFormatted(t.Seconds, _003CModule_003E.smethod_6<string>(-646813616));
				num = -755273679;
				continue;
			case 4u:
				defaultInterpolatedStringHandler.AppendLiteral(_003CModule_003E.smethod_4<string>(1636843645));
				num = -1685463856;
				continue;
			case 3u:
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
				num = ((int)num2 * -1333824107) ^ -327620669;
				continue;
			case 2u:
				defaultInterpolatedStringHandler.AppendFormatted((int)t.TotalMinutes);
				num = (int)((num2 * 1256178738) ^ 0x7B595476);
				continue;
			case 0u:
				break;
			case 1u:
				goto IL_00ba;
			default:
				defaultInterpolatedStringHandler2.AppendFormatted((int)t.TotalSeconds);
				defaultInterpolatedStringHandler2.AppendLiteral(_003CModule_003E.smethod_2<string>(1317861091));
				return defaultInterpolatedStringHandler2.ToStringAndClear();
			case 7u:
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			break;
		}
		goto IL_0084;
		IL_00ba:
		defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(2, 1);
		num = -1719898437;
		goto IL_0089;
	}

	public static double Eased(TimeSpan elapsed, TimeSpan typical)
	{
		return Math.Min(0.95, elapsed.TotalSeconds / (elapsed.TotalSeconds + typical.TotalSeconds));
	}

	private void Set(int step, StageStatus status, string note, double? fraction)
	{
		if (step < 0)
		{
			return;
		}
		object gate = default;
		double num5 = default;
		double num6 = default;
		int num7 = default;
		double valueOrDefault = default;
		while (true)
		{
			int num = -1518522945;
			while (true)
			{
				double arg;
				int num15;
				uint num2;
				int num16;
				switch ((num2 = (uint)(num ^ -7949271)) % 5)
				{
				case 4u:
				{
					int num13;
					int num14;
					if (step >= _steps.Length)
					{
						num13 = 1672514286;
						num14 = 1672514286;
					}
					else
					{
						num13 = 608148431;
						num14 = 608148431;
					}
					num = num13 ^ (int)(num2 * 776162599);
					continue;
				}
				case 1u:
					gate = _gate;
					num = -1303286133;
					continue;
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
							IL_0270:
							int num3 = -767818658;
							while (true)
							{
								double num4;
								switch ((num2 = (uint)(num3 ^ -7949271)) % 14)
								{
								case 12u:
									num5 = 0.0;
									num3 = (int)(num2 * 169284298) ^ -1373618119;
									continue;
								case 11u:
									num6 = 0.0;
									num3 = -1544336771;
									continue;
								case 10u:
									if (!(num6 <= 0.0))
									{
										num3 = (int)((num2 * 1893733252) ^ 0x35F4D734);
										continue;
									}
									num4 = 1.0;
									goto IL_0287;
								case 9u:
									num6 += _steps[num7].Weight;
									num5 += _steps[num7].Weight * ((_status[num7] == StageStatus.Done) ? 1.0 : _fraction[num7]);
									num3 = -1525794993;
									continue;
								case 8u:
									num7++;
									num3 = -934234267;
									continue;
								case 7u:
									_fraction[step] = Math.Clamp(valueOrDefault, 0.0, 1.0);
									num3 = ((int)num2 * -1422660334) ^ 0x64AF45C;
									continue;
								case 6u:
									num3 = ((int)num2 * -1535639093) ^ 0x4881E155;
									continue;
								case 4u:
								{
									int num11;
									if (num7 < _steps.Length)
									{
										num3 = -695853010;
										num11 = -695853010;
									}
									else
									{
										num3 = -1847487023;
										num11 = -1847487023;
									}
									continue;
								}
								case 3u:
								{
									int num10;
									if (_status[num7] != StageStatus.Skipped)
									{
										num3 = -2020225296;
										num10 = -2020225296;
									}
									else
									{
										num3 = -1525794993;
										num10 = -1525794993;
									}
									continue;
								}
								case 2u:
									valueOrDefault = fraction.GetValueOrDefault();
									num3 = ((int)num2 * -1647555434) ^ -1808648352;
									continue;
								case 1u:
								{
									_status[step] = status;
									int num8;
									int num9;
									if (fraction.HasValue)
									{
										num8 = 1352897498;
										num9 = 1352897498;
									}
									else
									{
										num8 = 687672519;
										num9 = 687672519;
									}
									num3 = num8 ^ (int)(num2 * 1152051591);
									continue;
								}
								case 0u:
									num7 = 0;
									num3 = (int)((num2 * 243774826) ^ 0x29B438C9);
									continue;
								case 13u:
									break;
								default:
									{
										num4 = num5 / num6;
										goto IL_0287;
									}
									IL_0287:
									arg = num4;
									goto end_IL_0225;
								}
								goto IL_0270;
								continue;
								end_IL_0225:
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
								IL_02c1:
								int num12 = -444412772;
								while (true)
								{
									switch ((num2 = (uint)(num12 ^ -7949271)) % 3)
									{
									case 1u:
										goto IL_028f;
									default:
										goto end_IL_02a3;
									case 0u:
										break;
									case 2u:
										goto end_IL_02a3;
									}
									goto IL_02c1;
									IL_028f:
									Monitor.Exit(gate);
									num12 = ((int)num2 * -1525191455) ^ -1823390019;
									continue;
									end_IL_02a3:
									break;
								}
								break;
							}
						}
					}
					Action<int, StageStatus, string>? action = this.m_StepChanged;
					if (action == null)
					{
						goto IL_02df;
					}
					action(step, status, note);
					goto IL_031c;
				}
				case 3u:
					return;
					IL_031c:
					num15 = -1319902508;
					goto IL_02fa;
					IL_02fa:
					switch ((num2 = (uint)(num15 ^ -7949271)) % 4)
					{
					case 1u:
						break;
					case 3u:
						goto IL_031c;
					default:
						this.m_Overall?.Invoke(arg, "");
						return;
					case 2u:
						this.m_Overall?.Invoke(arg, (note.Length > 0) ? (_steps[step].Title + _003CModule_003E.smethod_2<string>(891440621) + note) : _steps[step].Title);
						return;
					}
					goto IL_02df;
					IL_02df:
					if (status == StageStatus.Running)
					{
						num15 = -904364693;
						num16 = -904364693;
					}
					else
					{
						num15 = -1875727599;
						num16 = -1875727599;
					}
					goto IL_02fa;
				}
				break;
			}
		}
	}
}
