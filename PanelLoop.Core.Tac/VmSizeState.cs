namespace PanelLoop.Core.Tac;

public sealed class VmSizeState
{
	public long? Mode { get; init; }

	public VmSize? Custom { get; init; }

	public VmSize? InUse { get; init; }

	public VmSize High { get; init; } = new VmSize(8, 12);

	public VmSize Mid { get; init; } = new VmSize(4, 6);

	public VmSize Low { get; init; } = new VmSize(2, 3);

	public VmSize Max { get; init; } = new VmSize(4, 6);

	public bool ChangedByPanelLoop { get; init; }
}
