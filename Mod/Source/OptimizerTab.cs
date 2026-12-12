using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace ColonistWorkOptimizer {
    public sealed class OptimizerTab : MainTabWindow {
        private List<WorkerSnapshot> snapshot;
        private RecommendationResult result;
        private Map previewMap;
        private Vector2 scrollPosition;
        private string status;
        private int skippedWorkers;
        private List<Card> cards;

        private sealed class Card {
            public WorkerSnapshot Worker;
            public List<Archetype> Roles;
            public List<Recommendation> Changes;

            public float Height => 118f + Math.Max(1, Roles.Count) * 26f + Math.Max(1, Changes.Count) * 30f;
        }

        public override Vector2 RequestedTabSize => new Vector2(850f, 600f);

        public override void DoWindowContents(Rect rect) {
            Widgets.Label(new Rect(0f, 0f, rect.width, 48f), "CWO_Intro".Translate());

            if (Widgets.ButtonText(new Rect(0f, 55f, 180f, 32f), "CWO_Generate".Translate()))
                Generate();
            if (Widgets.ButtonText(new Rect(190f, 55f, 180f, 32f), "CWO_Apply".Translate()))
                Apply();

            var messages = new List<string>();
            if (status != null)
                messages.Add(status);
            if (WorkTabActive())
                messages.Add("CWO_WorkTabBlocked".Translate());
            else if (Find.PlaySettings != null && !Find.PlaySettings.useWorkPriorities)
                messages.Add("CWO_ManualRequired".Translate());
            if (result != null && result.MissingMaintenance)
                messages.Add("CWO_MaintenanceWarning".Translate());
            if (result != null && skippedWorkers > 0)
                messages.Add("CWO_SkippedWorkers".Translate(skippedWorkers));
            float resultsTop = 100f + messages.Count * 28f;
            for (int i = 0; i < messages.Count; i++)
                Widgets.Label(new Rect(0f, 100f + i * 28f, rect.width, 28f), messages[i]);

            if (result == null) {
                Widgets.Label(new Rect(0f, resultsTop, rect.width, 30f), "CWO_Empty".Translate());
                return;
            }
            var view = new Rect(0f, resultsTop, rect.width, Math.Max(0f, rect.height - resultsTop));
            float contentWidth = Math.Max(0f, view.width - 20f);
            int columns = contentWidth >= 620f ? 2 : 1;
            float cardWidth = (contentWidth - (columns - 1) * 12f) / columns;
            float contentHeight = 0f;
            for (int i = 0; i < cards.Count; i += columns)
                contentHeight += cards.Skip(i).Take(columns).Max(card => card.Height) + 12f;
            var content = new Rect(0f, 0f, contentWidth, contentHeight);
            Widgets.BeginScrollView(view, ref scrollPosition, content);
            var pawns = previewMap.mapPawns.FreeColonistsSpawned.ToDictionary(pawn => pawn.ThingID);
            var workTypes = DefDatabase<WorkTypeDef>.AllDefsListForReading.ToDictionary(work => work.defName);
            float y = 0f;
            for (int i = 0; i < cards.Count; i += columns) {
                var row = cards.Skip(i).Take(columns).ToList();
                for (int column = 0; column < row.Count; column++) {
                    Pawn pawn;
                    pawns.TryGetValue(row[column].Worker.Id, out pawn);
                    DrawCard(new Rect(column * (cardWidth + 12f), y, cardWidth, row[column].Height),
                        row[column], pawn, workTypes);
                }
                y += row.Max(card => card.Height) + 12f;
            }
            Widgets.EndScrollView();
            if (cards.Count == 0)
                Widgets.Label(new Rect(0f, resultsTop, rect.width, 30f), "CWO_NoColonists".Translate());
        }

        private static void DrawCard(Rect rect, Card card, Pawn pawn, Dictionary<string, WorkTypeDef> workTypes) {
            Widgets.DrawBoxSolidWithOutline(rect, new Color(0.13f, 0.13f, 0.13f, 0.96f),
                new Color(0.38f, 0.38f, 0.38f), 1);
            float x = rect.x + 10f;
            float width = rect.width - 20f;
            float y = rect.y + 8f;
            var portrait = new Rect(x, y, 48f, 48f);
            if (pawn != null)
                Widgets.DrawTextureFitted(portrait, PortraitsCache.Get(pawn, new Vector2(48f, 48f), Rot4.South), 1f);
            else
                Widgets.DrawTextureFitted(portrait, OptimizerIcons.For(""), 1f);
            Widgets.Label(new Rect(x + 58f, y + 10f, width - 58f, 30f), pawn == null ? card.Worker.Id : pawn.LabelShort);
            y += 54f;
            Widgets.Label(new Rect(x, y, width, 24f), "CWO_Archetypes".Translate());
            y += 24f;
            if (card.Roles.Count == 0) {
                Widgets.Label(new Rect(x + 28f, y, width - 28f, 26f), "CWO_NoArchetype".Translate());
                y += 26f;
            }
            foreach (var role in card.Roles) {
                WorkTypeDef work;
                workTypes.TryGetValue(role.SourceId, out work);
                var line = new Rect(x, y, width, 26f);
                Widgets.DrawTextureFitted(new Rect(x, y + 2f, 22f, 22f), OptimizerIcons.ForRole(role), 1f);
                Widgets.Label(new Rect(x + 28f, y, width - 28f, 26f), ("CWO_Role_" + role.Name).Translate());
                string source = work == null ? SkillName(role.SourceId) : work.labelShort;
                string key = role.SkillBased && role.Specialist ? "CWO_RoleSkillSpecialistTip"
                    : role.Specialist ? "CWO_RoleWorkSpecialistTip" : "CWO_RoleBasicTip";
                TooltipHandler.TipRegion(line, new TipSignal(key.Translate(source, role.Score.ToString("0.#"))));
                y += 26f;
            }
            Widgets.Label(new Rect(x, y, width, 24f), "CWO_Priorities".Translate());
            y += 24f;
            if (card.Changes.Count == 0)
                Widgets.Label(new Rect(x + 28f, y, width - 28f, 30f), "CWO_CardNoChanges".Translate());
            foreach (var change in card.Changes) {
                WorkTypeDef work;
                workTypes.TryGetValue(change.WorkId, out work);
                string name = work == null ? change.WorkId : work.labelShort;
                var line = new Rect(x, y, width, 30f);
                Widgets.DrawHighlightIfMouseover(line);
                Widgets.DrawTextureFitted(new Rect(x, y + 3f, 22f, 22f), OptimizerIcons.For(change.WorkId, work), 1f);
                Widgets.Label(new Rect(x + 28f, y, Math.Max(0f, width - 105f), 30f), name);
                Widgets.Label(new Rect(x + width - 70f, y, 70f, 30f), $"{change.Original} → {change.Proposed}");
                var evidence = card.Worker.Work.First(item => item.Id == change.WorkId);
                string explanation = change.Reason == "CWO_Skill"
                    ? "CWO_SkillTip".Translate(evidence.Score.ToString("0.#"))
                    : "CWO_MaintenanceTip".Translate();
                TooltipHandler.TipRegion(line, new TipSignal(name + ": " + explanation));
                y += 30f;
            }
        }

        private static string SkillName(string id) {
            var skill = DefDatabase<SkillDef>.GetNamedSilentFail(id);
            return skill == null ? id : skill.label;
        }

        private void Generate() {
            previewMap = Find.CurrentMap;
            if (previewMap == null) {
                snapshot = null;
                result = null;
                cards = null;
                status = "CWO_NoMap".Translate();
                return;
            }
            snapshot = Capture(previewMap);
            skippedWorkers = previewMap.mapPawns.FreeColonistsSpawned.Count - snapshot.Count;
            result = Recommendations.Generate(snapshot);
            cards = snapshot.Select(worker => new Card {
                Worker = worker,
                Roles = Archetypes.ForWorker(worker, snapshot),
                Changes = result.Changes.Where(change => change.WorkerId == worker.Id).ToList()
            }).ToList();
            scrollPosition = Vector2.zero;
            status = null;
        }

        private void Apply() {
            if (WorkTabActive()) {
                status = null;
                return;
            }
            if (Find.PlaySettings == null || !Find.PlaySettings.useWorkPriorities) {
                status = Find.PlaySettings == null ? "CWO_NoMap".Translate() : null;
                return;
            }
            if (result == null || previewMap == null || Find.CurrentMap != previewMap ||
                !Recommendations.SnapshotsEqual(snapshot, Capture(previewMap))) {
                status = "CWO_Stale".Translate();
                return;
            }

            var pawns = previewMap.mapPawns.FreeColonistsSpawned.ToDictionary(pawn => pawn.ThingID);
            var workTypes = DefDatabase<WorkTypeDef>.AllDefsListForReading.ToDictionary(work => work.defName);
            foreach (var change in result.Changes)
                pawns[change.WorkerId].workSettings.SetPriority(workTypes[change.WorkId], change.Proposed);
            snapshot = null;
            result = null;
            cards = null;
            status = "CWO_Applied".Translate();
        }

        private static bool WorkTabActive() {
            return ModsConfig.IsActive("Fluffy.WorkTab");
        }

        private static List<WorkerSnapshot> Capture(Map map) {
            var workTypes = DefDatabase<WorkTypeDef>.AllDefsListForReading
                .Where(work => work.VisibleCurrently)
                .OrderBy(work => work.defName, StringComparer.Ordinal).ToList();
            var workers = new List<WorkerSnapshot>();
            foreach (var pawn in map.mapPawns.FreeColonistsSpawned.OrderBy(pawn => pawn.ThingID, StringComparer.Ordinal)) {
                if (pawn.workSettings == null || !pawn.workSettings.Initialized || pawn.skills == null)
                    continue;
                var worker = new WorkerSnapshot { Id = pawn.ThingID };
                foreach (var skillName in new[] { "Melee", "Shooting", "Social" }) {
                    var skill = DefDatabase<SkillDef>.GetNamedSilentFail(skillName);
                    if (skill == null)
                        continue;
                    var record = pawn.skills.GetSkill(skill);
                    worker.Skills.Add(new SkillSnapshot {
                        Id = skillName,
                        Capable = !record.TotallyDisabled,
                        RoleScore = record.Level * Archetypes.PassionMultiplier((int)record.passion)
                    });
                }
                foreach (var work in workTypes) {
                    var skills = work.relevantSkills;
                    bool hasSkills = skills != null && skills.Count > 0;
                    float score = hasSkills
                        ? skills.Select(skill => {
                            var record = pawn.skills.GetSkill(skill);
                            return record.Level * (1f + 0.25f * (int)record.passion);
                        }).Average()
                        : 0f;
                    worker.Work.Add(new WorkSnapshot {
                        Id = work.defName,
                        Capable = !pawn.WorkTypeIsDisabled(work),
                        HasSkills = hasSkills,
                        Score = score,
                        RoleScore = hasSkills
                            ? skills.Average(skill => (float)pawn.skills.GetSkill(skill).Level)
                                * skills.Max(skill => Archetypes.PassionMultiplier((int)pawn.skills.GetSkill(skill).passion))
                            : 0f,
                        Priority = pawn.workSettings.GetPriority(work)
                    });
                }
                workers.Add(worker);
            }
            return workers;
        }

    }
}
