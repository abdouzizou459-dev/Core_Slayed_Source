namespace PanelLoop.Core.Tac;

public sealed class TacScaleState
{
	public string LibPath { get; init; } = "";

	public string Abi { get; init; } = "";

	public uint Inode { get; init; }

	public long LibSize { get; init; }

	public TacScalePreset Preset { get; init; }

	public int QualityLevel { get; init; }

	public float ContentScale { get; init; }

	public int BufferWidth { get; init; }

	public int BufferHeight { get; init; }

	public bool Supported { get; init; }

	public string Note { get; init; } = "";
}
