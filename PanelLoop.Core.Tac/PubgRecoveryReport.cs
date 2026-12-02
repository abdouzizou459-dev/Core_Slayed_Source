using System.Collections.Generic;

namespace PanelLoop.Core.Tac;

public sealed class PubgRecoveryReport
{
	public PubgHealth State { get; init; }

	public bool Live { get; init; }

	public bool? Installed { get; init; }

	public long DataBytes { get; init; }

	public long ObbBytes { get; init; }

	public int? Uid { get; init; }

	public int? DataOwner { get; init; }

	public int? RecordedUid { get; init; }

	public string Version { get; init; } = "";

	public string Headline { get; init; } = "";

	public List<string> Evidence { get; } = new List<string>();

	public long SurvivingBytes => DataBytes + ObbBytes;
}
