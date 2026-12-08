using System;
using System.Collections.Generic;

namespace SteadyAchievements.IPC;

// Shapes returned by the IPC API and used by the /steady/ panel.

public sealed class StatusDto {
	public string Bot { get; init; } = "";
	public bool Connected { get; init; }
	public bool Enabled { get; init; }
	public bool Simulation { get; init; }
	public bool AutoPlay { get; init; }
	public IReadOnlyList<uint> AutoPlaying { get; init; } = [];
	public bool InWindow { get; init; }
	public string ActiveHours { get; init; } = "";
	public string TimeZone { get; init; } = "";
	public string LocalTime { get; init; } = "";
	public int UnlocksToday { get; init; }
	public int MaxPerDay { get; init; }
	public bool TrimmedRuntime { get; init; }
	public string PluginVersion { get; init; } = "";
	public IReadOnlyList<GameDto> Games { get; init; } = [];
	public IReadOnlyList<GameDto> Completed { get; init; } = [];
	public IReadOnlyList<PlayingDto> Playing { get; init; } = [];
	public IReadOnlyList<HistoryDto> History { get; init; } = [];
}

public sealed class GameDto {
	public uint AppId { get; init; }
	public string Name { get; init; } = "";
	public int Done { get; init; }
	public int Simulated { get; init; }
	public int Skipped { get; init; }
	public int Planned { get; init; }
	public int Total { get; init; }
	public int Protected { get; init; }
	public int UnlockedBefore { get; init; }
	public int SkippedRare { get; init; }
	public long ActiveMinutes { get; init; }
	public long BudgetMinutes { get; init; }
	public string? NextName { get; init; }
	public double? NextPercent { get; init; }
	public long? NextInMinutes { get; init; }
	public DateTime? NextEtaUtc { get; init; }
	public DateTime? EndEtaUtc { get; init; }
	public DateTime CreatedUtc { get; init; }
	public DateTime? CompletedUtc { get; init; }
	public bool Playing { get; init; }
	public bool InSlot { get; init; }
	public string Header { get; init; } = "";
	public string Capsule { get; init; } = "";
}

public sealed class PlayingDto {
	public uint AppId { get; init; }
	public string Name { get; init; } = "";
	public bool Eligible { get; init; }
	public bool InSlot { get; init; }

	// Eligible, but its plan has nothing left to unlock
	public bool Finished { get; init; }

	public string Status { get; init; } = "";

	// Machine-readable reason (a Verdict name or "Playtime") so the panel can translate it
	public string Reason { get; init; } = "";
	public double ReasonValue { get; init; }

	public string Capsule { get; init; } = "";
}

public sealed class HistoryDto {
	public DateTime Utc { get; init; }
	public string Kind { get; init; } = "";
	public uint AppId { get; init; }
	public string Game { get; init; } = "";
	public string Achievement { get; init; } = "";
	public double Percent { get; init; }
	public int Count { get; init; }
}

// Whether an app would get achievements if ASF played it (the idle page and the game picker)
public sealed class EligibilityDto {
	public uint AppId { get; init; }
	public bool Eligible { get; init; }

	// Eligible, but its plan has nothing left to unlock (only known for games that have a plan)
	public bool Finished { get; init; }

	public string Status { get; init; } = "";

	// Machine-readable reason (a Verdict name or "Playtime") so the panel can translate it
	public string Reason { get; init; } = "";
	public double ReasonValue { get; init; }
}

public sealed class LibraryGameDto {
	public uint AppId { get; init; }
	public string Name { get; init; } = "";
	public long PlaytimeMinutes { get; init; }

	// Steam says the game has stats or achievements
	public bool HasStats { get; init; }

	public string Capsule { get; init; } = "";
}

public sealed class GameDetailDto {
	public uint AppId { get; init; }
	public string Name { get; init; } = "";
	public IReadOnlyList<AchievementDto> Achievements { get; init; } = [];
}

public sealed class AchievementDto {
	public string ApiName { get; init; } = "";
	public string Name { get; init; } = "";
	public string Description { get; init; } = "";
	public double? Percent { get; init; }

	// unlocked | protected | done | simulated | skipped | planned | rare | none
	public string State { get; init; } = "";

	public DateTime? FinishedUtc { get; init; }
	public DateTime? EtaUtc { get; init; }
	public string Icon { get; init; } = "";
	public bool Hidden { get; init; }

	// What Steam holds right now, whatever the plan says; UnlockedUtc is Steam's own unlock time
	public bool Unlocked { get; init; }
	public DateTime? UnlockedUtc { get; init; }

	// Only the game's servers may change it, so it can be neither unlocked nor locked here
	public bool Protected { get; init; }
}

// Achievements of one game to lock again on Steam
public sealed class LockRequest {
	public IReadOnlyList<string> ApiNames { get; init; } = [];

	// Rebuild the game's plan afterwards, so the plugin unlocks them again slowly
	public bool Replan { get; init; } = true;
}

public sealed class LockResultDto {
	// Locked now, as read back from Steam
	public int Locked { get; init; }

	// Asked for, but Steam still reports them unlocked
	public int StillUnlocked { get; init; }

	// Asked for, but server-only (never touched)
	public int Protected { get; init; }

	public bool Replanned { get; init; }
}

