namespace PanelLoop.Core.Tac;

public sealed class PcItem
{
	public required string Id { get; init; }

	public required string Title { get; init; }

	public required string Detail { get; init; }

	public PcState State { get; set; } = PcState.Unknown;

	public string Note { get; set; } = "";

	public string? Fix { get; set; }

	public string? Manual { get; set; }

	public bool Critical { get; init; }

	public bool Stuck { get; set; }

	public string Confirm { get; init; } = "";

	public bool Ready
	{
		get
		{
			PcState state = State;
			if (state != PcState.Ok)
			{
				goto IL_000a;
			}
			goto IL_0075;
			IL_000a:
			int num = 1410533671;
			goto IL_004c;
			IL_004c:
			bool result = default;
			while (true)
			{
				uint num2;
				switch ((num2 = (uint)(num ^ 0x7E6CF4F9)) % 6)
				{
				case 5u:
					break;
				case 4u:
					num = ((int)num2 * -1411764620) ^ -649438039;
					continue;
				case 2u:
				{
					int num3;
					int num4;
					if (state != PcState.Info)
					{
						num3 = -218423080;
						num4 = -218423080;
					}
					else
					{
						num3 = -692107736;
						num4 = -692107736;
					}
					num = num3 ^ ((int)num2 * -1606490560);
					continue;
				}
				case 1u:
					result = false;
					num = 159194945;
					continue;
				case 3u:
					goto IL_0075;
				default:
					return result;
				}
				break;
			}
			goto IL_000a;
			IL_0075:
			result = true;
			num = 864952379;
			goto IL_004c;
		}
	}
}
