using System;

namespace PanelLoop.Core.Tac;

public sealed class RecoveryPoint
{
	public DateTime Created { get; set; }

	public string Version { get; set; } = "";

	public int? Uid { get; set; }

	public string? ActiveSav { get; set; }

	public string? KeymapProfile { get; set; }

	public int DataFiles { get; set; }

	public long DataBytes { get; set; }

	public int ObbFiles { get; set; }

	public long ObbBytes { get; set; }
}
