using System;
using System.Collections.Generic;
using System.Linq;

namespace SteadyAchievements.Core;

// Locking achievements again: which of the asked ones can be locked, and the stat values that do it.
internal static class Relock {
	// Unlocked, not server-protected achievements among the asked ones; Protected counts the asked ones only servers may change
	internal static (List<AchievementDef> Targets, int Protected) Pick(IEnumerable<AchievementDef> schema, IEnumerable<string> apiNames) {
		ArgumentNullException.ThrowIfNull(schema);
		ArgumentNullException.ThrowIfNull(apiNames);

		HashSet<string> wanted = new(apiNames, StringComparer.Ordinal);
		List<AchievementDef> asked = schema.Where(a => wanted.Contains(a.ApiName) && a.Unlocked).ToList();

		return (asked.Where(static a => !a.Protected).ToList(), asked.Count(static a => a.Protected));
	}

	// New values of the achievement stats: each target's bit cleared, every other bit kept. Progress stats are left alone.
	internal static Dictionary<uint, uint> Writes(IEnumerable<AchievementDef> targets, IReadOnlyDictionary<uint, uint> values) {
		ArgumentNullException.ThrowIfNull(targets);
		ArgumentNullException.ThrowIfNull(values);

		Dictionary<uint, uint> writes = [];

		foreach (AchievementDef def in targets) {
			uint current = writes.TryGetValue(def.StatId, out uint written) ? written : values.GetValueOrDefault(def.StatId);
			writes[def.StatId] = current & ~(1u << def.Bit);
		}

		return writes;
	}
}
