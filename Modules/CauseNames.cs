namespace DeathRecap.Modules
{
    using System;
    using System.Collections.Generic;
    using System.Text.RegularExpressions;
    using DamageType = Exiled.API.Enums.DamageType;

    public static class CauseNames
    {
        private static readonly Regex WordBoundary = new("(?<=[a-z0-9])(?=[A-Z])", RegexOptions.Compiled);

        // Keyed by name: EXILED resets the whole translation file when an enum key in it no longer exists.
        public static Dictionary<string, string> BuildDefaults()
        {
            return new Dictionary<string, string>
            {
                ["Firearm"] = "a firearm",
                ["E11Sr"] = "the E-11 SR",
                ["Crossvec"] = "the Crossvec",
                ["Logicer"] = "the Logicer",
                ["Revolver"] = "the Revolver",
                ["Shotgun"] = "the Shotgun",
                ["AK"] = "the AK",
                ["Com15"] = "the COM-15",
                ["Com18"] = "the COM-18",
                ["Com45"] = "the COM-45",
                ["Fsp9"] = "the FSP-9",
                ["ParticleDisruptor"] = "the Particle Disruptor",
                ["Frmg0"] = "the FR-MG-0",
                ["A7"] = "the A7",
                ["Jailbird"] = "the Jailbird",
                ["JailbirdCharged"] = "a Jailbird charge",
                ["MicroHid"] = "the Micro H.I.D.",
                ["Scp127"] = "SCP-127",
                ["Explosion"] = "an explosion",
                ["ExplosionGrenade"] = "a grenade",
                ["ExplosionScp018"] = "SCP-018",
                ["ExplosionCola"] = "an exploding cola",
                ["ExplosionPinkCandy"] = "pink candy",
                ["ExplosionDisruptor"] = "the Particle Disruptor",
                ["ExplosionJailbird"] = "an exploding Jailbird",
                ["Scp018"] = "SCP-018",
                ["Scp207"] = "an SCP-207 overdose",
                ["Falldown"] = "a fall",
                ["Warhead"] = "the Alpha Warhead",
                ["Decontamination"] = "decontamination",
                ["Asphyxiation"] = "suffocation",
                ["Poison"] = "poison",
                ["Bleeding"] = "bleeding",
                ["Tesla"] = "a Tesla gate",
                ["Recontainment"] = "recontainment",
                ["Crushed"] = "being crushed",
                ["FemurBreaker"] = "the femur breaker",
                ["PocketDimension"] = "the pocket dimension",
                ["FriendlyFireDetector"] = "friendly fire",
                ["SeveredHands"] = "severed hands",
                ["SeveredEyes"] = "severed eyes",
                ["Hypothermia"] = "hypothermia",
                ["CardiacArrest"] = "cardiac arrest",
                ["Strangled"] = "being strangled",
                ["Marshmallow"] = "a marshmallow",
                ["Scp1507"] = "SCP-1507",
                ["Scp956"] = "SCP-956",
                ["SnowBall"] = "a snowball",
                ["GrayCandy"] = "gray candy",
                ["Scp1509"] = "SCP-1509",
                ["Scp049"] = "SCP-049's touch",
                ["Scp096"] = "SCP-096's rage",
                ["Scp096GateKill"] = "a gate torn open by SCP-096",
                ["Scp096Charge"] = "SCP-096's charge",
                ["Scp173"] = "a neck snap",
                ["Scp939"] = "SCP-939's bite",
                ["Scp939Claw"] = "SCP-939's claws",
                ["Scp939Lunge"] = "SCP-939's lunge",
                ["Scp953"] = "SCP-953",
                ["Scp953Slash"] = "SCP-953's claws",
                ["Scp953Pounce"] = "SCP-953's pounce",
                ["Scp953Grappled"] = "SCP-953's grip",
                ["Scp0492"] = "zombie claws",
                ["Scp106"] = "SCP-106",
                ["Scp3114"] = "SCP-3114",
                ["Scp"] = "an SCP attack",
                ["Silent"] = "unknown causes",
                ["Custom"] = "unknown causes",
                ["Unknown"] = "unknown causes",
            };
        }

        public static string Get(DamageType type)
        {
            string cause = type.ToString();
            string match = string.Empty;
            string? name = null;

            foreach (KeyValuePair<string, string> entry in Plugin.Instance!.Translation.DamageTypeNames)
            {
                if (entry.Key.Length > match.Length && cause.StartsWith(entry.Key, StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(entry.Value))
                    (match, name) = (entry.Key, entry.Value);
            }

            return name ?? WordBoundary.Replace(cause, " ");
        }
    }
}