using System;

namespace StormSurvival
{
    internal enum SurvivalThreat { None, Cold, Hunger, Thirst }

    // Engine-independent rules: inventory transactions and survival needs live here.
    [Serializable]
    public sealed class SurvivalState
    {
        internal const float WarmthWarning = 30f;
        internal const float HungerWarning = 280f;
        internal const float ThirstWarning = 320f;
        internal const float JumpCost = 16f;
        internal const float HealthRiskFraction = .20f;
        private const float MaxHealthLossPerSecond = 2.7f;

        public float Health = 80f, Warmth = 55f, Stamina = 100f;
        public int Wood, Stone, Cloth;
        public bool HasPickaxe, HasTorch, TorchLit, FirstFire, BridgeBuilt, Rescued;
        public float TorchFuel;
        public bool Alive => Health > 0f;
        internal SurvivalThreat HealthThreat { get; private set; }
        internal bool RecoveringHealth { get; private set; }

        public bool SpendWood(int amount)
        {
            if (amount < 0 || Wood < amount) return false;
            Wood -= amount; return true;
        }

        public bool BuildCampfire()
        {
            if (Wood < 3 || Stone < 2) return false;
            Wood -= 3; Stone -= 2; FirstFire = true; return true;
        }

        public bool CraftTorch()
        {
            if (HasTorch)
            {
                if (TorchFuel >= 239f || !SpendWood(1)) return false;
                TorchFuel = Math.Min(240f, TorchFuel + 120f); return true;
            }
            if (Wood < 2 || Cloth < 1) return false;
            Wood -= 2; Cloth--; HasTorch = true; TorchFuel = 180f; return true;
        }

        public void Step(float seconds, bool sheltered, bool nearFire, float storm, bool torchHeld, bool sprinting,
            ref float hunger, ref float thirst)
        {
            if (seconds <= 0f || !Alive || Rescued) return;
            storm = Math.Max(0f, Math.Min(1f, storm));
            if (TorchLit && torchHeld)
            {
                TorchFuel = Math.Max(0f, TorchFuel - seconds);
                if (TorchFuel <= 0f) TorchLit = false;
            }

            float exertion = sprinting ? 1.2f : 1f;
            hunger = Math.Max(0f, hunger - 3.3f * exertion * seconds);
            thirst = Math.Max(0f, thirst - 4.75f * exertion * seconds);
            float warmthChange = nearFire ? 10f : sheltered ? .9f :
                -(.48f + storm * .68f) * (TorchLit && torchHeld ? .54f : 1f);
            Warmth = Clamp(Warmth + seconds * warmthChange);

            float coldPressure = NeedPressure(Warmth, HealthRiskFraction * 100f);
            float hungerPressure = NeedPressure(hunger, HealthRiskFraction * 1000f);
            float thirstPressure = NeedPressure(thirst, HealthRiskFraction * 1000f);
            float staminaRecovery = nearFire || sheltered ? 14f : 11.5f;
            float fatigue = Math.Max(coldPressure, Math.Max(hungerPressure, thirstPressure));
            Stamina = Clamp(Stamina + seconds * (sprinting ? -21f : staminaRecovery * (1f - .25f * fatigue)));

            float coldLoss = nearFire ? 0f : coldPressure * (sheltered ? .9f : 2.05f);
            float hungerLoss = hungerPressure * .8f;
            float thirstLoss = thirstPressure * 1.15f;
            float loss = Math.Min(MaxHealthLossPerSecond, coldLoss + hungerLoss + thirstLoss);
            HealthThreat = SurvivalThreat.None;
            RecoveringHealth = false;
            if (loss > 0f)
            {
                HealthThreat = coldLoss >= hungerLoss && coldLoss >= thirstLoss ? SurvivalThreat.Cold :
                    thirstLoss >= hungerLoss ? SurvivalThreat.Thirst : SurvivalThreat.Hunger;
                Damage(loss * seconds);
            }
            else if (nearFire && Warmth >= 60f && hunger >= 400f && thirst >= 400f && Health < 100f)
            {
                Health = Clamp(Health + .85f * seconds);
                RecoveringHealth = Health < 100f;
            }
        }

        private static float NeedPressure(float value, float threshold) => Math.Max(0f, 1f - Math.Max(0f, value) / threshold);

        public void Recover()
        {
            Health = 100f; Warmth = 90f; Stamina = 100f;
            HealthThreat = SurvivalThreat.None;
            RecoveringHealth = false;
            Wood = Math.Max(Wood, 3); Stone = Math.Max(Stone, 2);
            if (HasTorch) TorchFuel = Math.Max(TorchFuel, 120f);
        }

        public void Damage(float amount) { Health = Clamp(Health - Math.Max(0, amount)); }
        public static float Clamp(float value) => Math.Max(0f, Math.Min(100f, value));
    }
}
