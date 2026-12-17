using System;
using System.Collections.Generic;
using System.Linq;

namespace QuestLoader.Core
{
    /// <summary>One thing the player must do for a task.</summary>
    public sealed class Objective
    {
        public Objective(string text, bool done)
        {
            Text = text;
            Done = done;
        }

        public string Text { get; }
        public bool Done { get; }
    }

    /// <summary>A task the player has accepted and not yet finished.</summary>
    public sealed class ActiveTask
    {
        /// <summary>The location of a task that is not tied to one map.</summary>
        public const string AnyLocation = "any";

        public const string AnyLocationTag = "Any map";

        public ActiveTask(string name, string locationId, string description, IReadOnlyList<Objective> objectives)
        {
            Name = name;
            LocationId = locationId;
            Description = description;
            Objectives = objectives;
        }

        public string Name { get; }
        public string LocationId { get; }
        public string Description { get; }
        public IReadOnlyList<Objective> Objectives { get; }

        public bool IsAnyLocation => string.Equals(LocationId, AnyLocation, StringComparison.OrdinalIgnoreCase);

        /// <summary>The chip shown next to the task's name, or null for none.</summary>
        public string? Tag => IsAnyLocation ? AnyLocationTag : null;

        /// <summary>True when the player has opened this task in the list.</summary>
        public bool Expanded { get; set; }
    }

    public static class TaskList
    {
        /// <summary>Tasks for this map first, then tasks that can be done anywhere. Each group is sorted by name.</summary>
        public static IReadOnlyList<ActiveTask> For(IEnumerable<ActiveTask> tasks, string locationId) =>
            tasks
                .Where(t => t.IsAnyLocation || SameMap(t.LocationId, locationId))
                .OrderBy(t => t.IsAnyLocation)
                .ThenBy(t => t.Name, StringComparer.CurrentCultureIgnoreCase)
                .ToList();

        // Factory (day and night) and Ground Zero (low and high level) each have two ids.
        private static bool SameMap(string a, string b) =>
            string.Equals(Normalise(a), Normalise(b), StringComparison.OrdinalIgnoreCase);

        private static string Normalise(string id)
        {
            if (id.StartsWith("factory4_", StringComparison.OrdinalIgnoreCase)) return "factory4";
            if (id.StartsWith("Sandbox", StringComparison.OrdinalIgnoreCase)) return "Sandbox";
            return id;
        }
    }
}
