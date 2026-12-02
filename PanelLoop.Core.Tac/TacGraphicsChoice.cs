using System;

namespace PanelLoop.Core.Tac;

public sealed class TacGraphicsChoice
{
	public int BattleFps { get; set; } = 8;

	public int LobbyFps { get; set; } = 8;

	public int BattleQuality { get; set; } = 2;

	public int LobbyQuality { get; set; } = 2;

	public TacGraphicsChoice Clamped()
	{
		return new TacGraphicsChoice
		{
			BattleFps = Math.Clamp(BattleFps, 2, 8),
			LobbyFps = Math.Clamp(LobbyFps, 2, 8),
			BattleQuality = Math.Clamp(BattleQuality, 1, 6),
			LobbyQuality = Math.Clamp(LobbyQuality, 1, 6)
		};
	}
}
