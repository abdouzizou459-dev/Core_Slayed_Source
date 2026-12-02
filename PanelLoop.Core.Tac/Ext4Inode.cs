using System;

namespace PanelLoop.Core.Tac;

public sealed class Ext4Inode
{
	public uint Number { get; init; }

	public ushort Mode { get; init; }

	public long Size { get; init; }

	public uint Flags { get; init; }

	public byte[] BlockTree { get; init; } = Array.Empty<byte>();

	public uint MTime { get; init; }

	public bool IsDirectory => (Mode & 0xF000) == 16384;
}
