using UnityEngine;
using UnityEngine.SceneManagement;

namespace StormSurvival
{
    public enum StormMode { Title, Playing, Paused, Crafting, Failed, Won, Story, FieldGuide }

    [System.Flags]
    internal enum TrailheadAction { None = 0, Timber = 1, Stone = 2, Water = 4, Food = 8, Campfire = 16 }

    public sealed class StormGame : MonoBehaviour
    {
        public GameObject[] trees, rocks;
        public GameObject playerTemplate, foodTemplate, waterTemplate, fuelTemplate;
        public GameObject generatorTemplate, spotlightTemplate, lanternTemplate, mineTemplate, miningRockTemplate;
        public Generator RescueGenerator { get; set; }
        public Texture2D groundTexture, woodTexture;
        public Material surfaceMaterial, glowMaterial, particleMaterial;
        public Material crawlspaceStoneMaterial;
        public AudioClip templateMusic;
        [Range(0.03f, 0.25f)] public float sensitivity = 0.10f;
        [Range(0f, 1f)] public float volume = 0.65f;
        public static StormGame Instance { get; private set; }
        public SurvivalState Needs { get; private set; } = new SurvivalState();
        public StormRunLayout RunLayout { get; private set; }
        public StormMode Mode { get; private set; } = StormMode.Story;
        public bool Running => Mode == StormMode.Playing;
        public StormWorld World { get; private set; }
        public StormPlayer Player { get; private set; }
        public StormUI UI { get; private set; }
        public StormAudio Audio { get; private set; }
        public StormWeather Weather { get; private set; }
        public float Elapsed { get; private set; }
        public int Retries { get; private set; }
        public int WoodGathered { get; private set; }
        public string Notice { get; private set; }
        public string FailureReason { get; private set; }
        public float NoticeUntil { get; private set; }
        public string CheckpointName { get; private set; } = "Forest trailhead";
        public bool Sheltered { get; private set; }
        public bool Warming { get; private set; }
        private Vector3 checkpoint = new Vector3(0, 0.2f, 3);
        private StormInteractable checkpointFire;
        private float waterCooldown;
        private int introActionFrame = -1;
        private const string LightCampfireObjective = "Hold E to light the campfire and save a checkpoint.";
        private static StormRunLayout previousLayout;
        private TrailheadAction trailheadCompleted;

        internal TrailheadAction CurrentTrailheadAction
        {
            get
            {
                if (Player == null || Player.transform.position.z >= StormWorld.CrouchBarrierZ) return TrailheadAction.None;
                if ((trailheadCompleted & TrailheadAction.Timber) == 0) return TrailheadAction.Timber;
                if ((trailheadCompleted & TrailheadAction.Stone) == 0) return TrailheadAction.Stone;
                if ((trailheadCompleted & TrailheadAction.Water) == 0) return TrailheadAction.Water;
                if ((trailheadCompleted & TrailheadAction.Food) == 0) return TrailheadAction.Food;
                return Needs.FirstFire ? TrailheadAction.None : TrailheadAction.Campfire;
            }
        }

        internal void RecordTrailheadAction(TrailheadAction action)
        {
            if (Running) trailheadCompleted |= action;
        }

        private StormLookoutGate PendingLookoutGate => Needs.BridgeBuilt && Player != null && Player.transform.position.z >= 236f &&
            World.LookoutGate is { IsOpen: false } gate ? gate : null;

        private StormBackcountry PendingBackcountry => Needs.BridgeBuilt && Player != null && Player.transform.position.z >= 236f &&
            World.LookoutGate is { IsOpen: true } && World.Backcountry is { RelayReady: false } backcountry ? backcountry : null;

        public string Objective
        {
            get
            {
                if (PendingLookoutGate is StormLookoutGate gate) return gate.Objective;
                if (PendingBackcountry is StormBackcountry backcountry) return backcountry.Objective;
                switch (CurrentTrailheadAction)
                {
                    case TrailheadAction.Timber:
                        return Player.Inventory.selected == 2
                            ? "Left-click the marked timber to gather wood."
                            : "Press 1 for the pickaxe, then left-click the marked timber.";
                    case TrailheadAction.Stone: return "Left-click the marked rock with the pickaxe to gather stone.";
                    case TrailheadAction.Water: return "Press E at the small pond to drink water.";
                    case TrailheadAction.Food: return "Press E at the marked food ration to eat.";
                    case TrailheadAction.Campfire:
                        return Needs.Wood >= 3 && Needs.Stone >= 2
                            ? LightCampfireObjective
                            : "Gather 3 wood and 2 stone to light the campfire and save a checkpoint.";
                }
                if (!Needs.HasPickaxe) return "Select the pickaxe with 1.";
                if (!Needs.FirstFire)
                    return Needs.Wood >= 3 && Needs.Stone >= 2
                        ? LightCampfireObjective
                        : "Gather 3 wood and 2 stone with the pickaxe.";
                if (!Needs.HasTorch) return "Press Tab to craft a torch: 2 wood + 1 cloth.";
                if (!Needs.TorchLit) return "Light your torch at a burning campfire. Rewrap it if its fuel is empty.";
                if (!Needs.BridgeBuilt) return "Follow the trail through the logging camp. Mine the marked bridge obstruction at the river.";
                if (Player != null && Player.transform.position.z < 176f) return "Cross the trunk bridge. Warm up at the far-bank camp.";
                if (Player != null && Player.transform.position.z < 236f)
                    return "Reach the lookout. Take cover or cross the exposed shortcut during a lull.";
                if (RescueGenerator == null || RescueGenerator.CurrentFuel <= 0f)
                    return Player.FuelCup.HoldingNow > 0 ? "Use R with the fuel cup at the summit generator." : "Press 2 for the fuel cup, then E at the red fuel tank.";
                if (!RescueGenerator.Toggled) return "Press E at the refilled generator to power the lookout.";
                if (World.Searchlight != null && !World.Searchlight.Aligned)
                    return "Use E at the spotlight to aim at the clearing marked by three amber lamps.";
                return "Light the rescue beacon with 6 wood and a burning torch.";
            }
        }

        public Vector3 ObjectivePosition
        {
            get
            {
                if (PendingLookoutGate is StormLookoutGate gate) return gate.ScalePosition;
                if (PendingBackcountry is StormBackcountry backcountry) return backcountry.ObjectivePosition;
                if (World.TryGetTrailheadMarker(CurrentTrailheadAction, out var marker)) return marker;
                if (!Needs.FirstFire || !Needs.HasTorch) return new Vector3(-5, 0, 24);
                if (!Needs.TorchLit) return World.NearestFire(Player.transform.position).transform.position;
                if (!Needs.BridgeBuilt) return new Vector3(2, 0, 125);
                if (Player.transform.position.z >= 236f)
                {
                    if (RescueGenerator != null && RescueGenerator.CurrentFuel <= 0f && Player.FuelCup.HoldingNow <= 0 && World.RescueFuel != null)
                        return World.RescueFuel.transform.position;
                    if (RescueGenerator != null && (!RescueGenerator.Toggled || RescueGenerator.CurrentFuel <= 0f))
                        return RescueGenerator.transform.position;
                    if (World.Searchlight != null && !World.Searchlight.Aligned)
                        return World.Searchlight.transform.position;
                }
                if (Player.transform.position.z < 236f) return new Vector3(0f, StormWorld.Height(236f), 236f);
                return World.RescueBeacon.transform.position;
            }
        }

        private void Awake()
        {
            Instance = this; TemplatePrefs.Enabled = false;
            RunLayout = CreateRunLayout();
            Needs.HasPickaxe = true; Needs.Cloth = 1;
            Time.timeScale = 1f; Application.targetFrameRate = 90;
            Audio = gameObject.AddComponent<StormAudio>(); Audio.Initialize(this);
            World = gameObject.AddComponent<StormWorld>(); World.Build(this);
            Player = World.CreatePlayer();
            Weather = gameObject.AddComponent<StormWeather>(); Weather.Initialize(this);
            UI = gameObject.AddComponent<StormUI>(); UI.Build(this);
            SetMode(StormMode.Story);
        }

        private static StormRunLayout CreateRunLayout()
        {
            StormRunLayout next;
            do
            {
                next = new StormRunLayout(Random.Range(1, int.MaxValue));
            }
            while (previousLayout != null &&
                next.StashFoodSite == previousLayout.StashFoodSite &&
                next.SpareFuelSite == previousLayout.SpareFuelSite);

            previousLayout = next;
            return next;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (Mode == StormMode.Playing) SetMode(StormMode.Paused);
                else if (Mode == StormMode.Crafting || Mode == StormMode.Paused) SetMode(StormMode.Playing);
            }
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                if (Mode == StormMode.Playing) SetMode(StormMode.Crafting);
                else if (Mode == StormMode.Crafting) SetMode(StormMode.Playing);
            }
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) AdvanceIntroduction();
            if (Input.GetKeyDown(KeyCode.R) && Mode == StormMode.Failed) Retry();
            if (!Running) return;
            Elapsed += Time.deltaTime;
            waterCooldown -= Time.deltaTime;
            Sheltered = World.IsSheltered(Player.transform.position);
            Warming = World.NearBurningFire(Player.transform.position);
            var stats = Player.Stats;
            Needs.Health = stats.Health * .1f;
            Needs.Step(Time.deltaTime, Sheltered, Warming, Weather.Intensity, Player.Inventory.selected == 0,
                Player.Controller.IsRunning, ref stats.Hunger, ref stats.Thirst);
            Vector3 position = Player.transform.position;
            string failure = null;
            if (waterCooldown <= 0f && TryGetFloodedShore(position, out float shore))
            {
                waterCooldown = 3f;
                Needs.Damage(24f);
                Needs.Warmth = SurvivalState.Clamp(Needs.Warmth - 22f);
                failure = "The flood took the last of your strength.";
                Player.Teleport(new Vector3(0, StormWorld.Height(shore) + 0.2f, shore));
                Audio.Play("water", position, 0.8f);
                Toast("The current swept you ashore. You lost health and warmth. Find a campfire.", 7f);
            }
            if (position.y < -12f)
            {
                Needs.Damage(100f);
                failure = "The fall was too far.";
            }
            stats.Health = Needs.Health * 10f;
            if (!Needs.Alive) Fail(failure ?? (Needs.HealthThreat switch
            {
                SurvivalThreat.Cold => "You succumbed to the cold.",
                SurvivalThreat.Hunger => "Hunger drained the last of your strength.",
                SurvivalThreat.Thirst => "You succumbed to dehydration.",
                _ => null
            }));
        }

        private void LateUpdate()
        {
            var arrow = World.TrailheadArrow;
            if (Running && World.TryGetTrailheadMarker(CurrentTrailheadAction, out var marker))
                arrow.ShowAt(marker, Player.View);
            else
                arrow.Hide();
        }

        private bool TryGetFloodedShore(Vector3 position, out float shore)
        {
            if (position.z > 129f && position.z < 143f && position.y < -.45f)
            {
                shore = Needs.BridgeBuilt && position.z > 136f ? 146f : 126f;
                return true;
            }
            if (position.z > StormWorld.WashoutStart && position.z < StormWorld.WashoutEnd &&
                position.y < StormWorld.WashoutBankHeight - .65f)
            {
                float midpoint = (StormWorld.WashoutStart + StormWorld.WashoutEnd) * .5f;
                shore = World.Backcountry.CrossingReady && position.z > midpoint ? StormWorld.WashoutEnd + 2f : StormWorld.WashoutStart - 2f;
                return true;
            }
            shore = 0f;
            return false;
        }

        internal void FailFromWolf()
        {
            if (!Running || Needs.Rescued) return;

            Needs.Damage(100f);
            Player.Stats.Health = 0f;
            Player.Shake(.24f);
            Audio.Play("wolf bite", Player.transform.position, .8f);
            Fail("The wolf caught you.");
        }

        private void Fail(string reason = null)
        {
            FailureReason = reason;
            Audio.Play("failure", Player.transform.position, .7f);
            SetMode(StormMode.Failed);
        }

        internal void AdvanceIntroduction()
        {
            if (introActionFrame == Time.frameCount) return;
            StormMode next;
            switch (Mode)
            {
                case StormMode.Story: next = StormMode.FieldGuide; break;
                case StormMode.FieldGuide: next = StormMode.Title; break;
                case StormMode.Title: next = StormMode.Playing; break;
                default: return;
            }

            // Return can also submit a focused Canvas button in the same frame.
            introActionFrame = Time.frameCount;
            if (next == StormMode.Playing) Begin();
            else SetMode(next);
        }

        public void Begin()
        {
            SetMode(StormMode.Playing);
            Toast("Follow the floating arrow for your first supplies.", 5f);
        }
        public void SetMode(StormMode mode)
        {
            Mode = mode;
            if (Player != null) Player.SetInput(Running);
            Time.timeScale = Running ? 1f : 0f;
            Cursor.lockState = Running ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !Running;
            if (UI != null) UI.RefreshMode();
        }
        public void CraftTorch()
        {
            bool already = Needs.HasTorch;
            if (!Needs.CraftTorch()) { Toast("Need " + (already ? "1 wood and room for fuel." : "2 wood + 1 cloth.")); if (UI != null) UI.RefreshMode(); return; }
            Player.Inventory.selected = 0; Player.Inventory.Refresh();
            Audio.Play("craft", Player.transform.position, 0.5f);
            Toast(already ? "Torch rewrapped: two more minutes of fuel." : "Torch crafted. Hold E at a lit campfire to light it.", 6f);
            UI.RefreshMode();
        }
        public void SetCheckpoint(StormInteractable fire)
        {
            checkpointFire = fire;
            checkpoint = fire.transform.position + new Vector3(0, 0.2f, -4f);
            checkpoint.y = StormWorld.Height(checkpoint.z) + 0.2f;
            CheckpointName = fire.label;
            Audio.Play("checkpoint", checkpoint, 0.5f);
            Toast("CHECKPOINT SAVED  /  " + CheckpointName + "\nRest by the fire to warm up.", 7f);
        }
        public void Retry()
        {
            Retries++; FailureReason = null; Needs.Recover(); Player.Stats.Health = 1000;
            Player.Stats.Hunger = Mathf.Max(600, Player.Stats.Hunger); Player.Stats.Thirst = Mathf.Max(800, Player.Stats.Thirst);
            if (checkpointFire != null) checkpointFire.fuel = Mathf.Max(checkpointFire.fuel, 100f);
            Player.Teleport(checkpoint); Player.ResetMotion();
            foreach (var wolf in World.Wolves) wolf.ResetEncounter();
            SetMode(StormMode.Playing);
            Toast("Restored at " + CheckpointName + ". Supplies and opened routes retained.", 6f);
        }
        public void Win()
        {
            if (!Running || Needs.Rescued) return;
            Needs.Rescued = true; Audio.Play("success", Player.transform.position, 0.8f);
            Toast("The beacon is burning. Your rescue signal is through.", 5f);
            StartCoroutine(CompleteRescue());
        }
        private System.Collections.IEnumerator CompleteRescue()
        { yield return new WaitForSeconds(2.5f); SetMode(StormMode.Won); }
        public void Restart() { Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
        public void AddWood(int amount) { Needs.Wood += amount; WoodGathered += amount; Audio.Play("collect", Player.transform.position, 0.4f); Toast("+" + amount + " wood  /  " + Needs.Wood + " carried"); }
        public void Toast(string message, float seconds = 4f) { Notice = message; NoticeUntil = Time.unscaledTime + seconds; }
        private void OnApplicationFocus(bool focused) { if (!focused && Running) SetMode(StormMode.Paused); }
        private void OnDestroy() { TemplatePrefs.Enabled = true; Time.timeScale = 1f; Cursor.lockState = CursorLockMode.None; Cursor.visible = true; if (Instance == this) Instance = null; }
    }
}
