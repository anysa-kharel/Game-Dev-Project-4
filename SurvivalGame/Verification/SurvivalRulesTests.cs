using System;
using StormSurvival;
public static class SurvivalRulesTests
{
    private static int checks;
    private static void Check(bool result, string name)
    { if (!result) throw new Exception("FAILED: " + name); checks++; }
    private static bool Near(float a,float b) => Math.Abs(a-b)<.001f;
    private static void Step(SurvivalState state, float seconds, bool sheltered, bool nearFire, float storm,
        bool torchHeld = true)
    {
        float hunger = 1000f, thirst = 1000f;
        state.Step(seconds, sheltered, nearFire, storm, torchHeld, false, ref hunger, ref thirst);
    }

    public static void Main()
    {
        var s=new SurvivalState {Wood=2,Stone=2};
        Check(!s.BuildCampfire()&&s.Wood==2&&s.Stone==2,"Missing wood: campfire transaction unchanged");
        s.Wood=3;s.Stone=1;
        Check(!s.BuildCampfire()&&s.Wood==3&&s.Stone==1,"Missing stone: campfire transaction unchanged");
        s.Stone=2;
        Check(s.BuildCampfire()&&s.FirstFire&&s.Wood==0&&s.Stone==0,"Campfire consumes exact costs");
        Check(!s.SpendWood(-2)&&s.Wood==0,"Negative spending rejected");
        Check(!s.CraftTorch()&&!s.HasTorch,"Cannot craft without supplies");
        s.Wood=2;s.Cloth=0;
        Check(!s.CraftTorch()&&s.Wood==2,"Missing cloth preserves wood");
        s.Cloth=1;
        Check(s.CraftTorch()&&s.HasTorch&&s.Wood==0&&s.Cloth==0&&Near(s.TorchFuel,180),"Torch consumes exact costs");
        s.Wood=1;s.TorchFuel=240;
        Check(!s.CraftTorch()&&s.Wood==1,"Full torch cannot waste wood");
        s.TorchFuel=200;s.TorchLit=true;
        Check(s.CraftTorch()&&Near(s.TorchFuel,240)&&s.Wood==0&&s.TorchLit,"Rewrap caps fuel and preserves lit state");
        Step(s,10,false,false,.5f,true);
        Check(Near(s.TorchFuel,230),"Held torch consumes fuel");
        Step(s,10,false,false,.5f,false);
        Check(Near(s.TorchFuel,230),"Stowed torch conserves fuel");
        s.TorchFuel=1;Step(s,2,false,false,.5f,true);
        Check(Near(s.TorchFuel,0)&&!s.TorchLit,"Exhausted torch extinguishes");
        s.Warmth=10;Step(s,3,true,false,1);
        Check(Near(s.Warmth,12.7f),"Shelter slowly restores warmth");
        s.Warmth=10;Step(s,3,false,true,1);
        Check(Near(s.Warmth,40),"Fire rapidly restores warmth");
        var exposed=new SurvivalState {Warmth=80};
        var held=new SurvivalState {Warmth=80,TorchLit=true,TorchFuel=180};
        var stowed=new SurvivalState {Warmth=80,TorchLit=true,TorchFuel=180};
        Step(exposed,10,false,false,1);Step(held,10,false,false,1,true);Step(stowed,10,false,false,1,false);
        Check(held.Warmth>exposed.Warmth&&Near(stowed.Warmth,exposed.Warmth),"Only held torch reduces heat loss");
        s.Warmth=0;s.Health=10;Step(s,2,false,false,1);
        Check(Near(s.Health,5.9f)&&s.HealthThreat==SurvivalThreat.Cold,"Severe cold damages health");
        Step(s,3,false,false,1);Check(!s.Alive&&Near(s.Health,0),"Health cannot fall below zero");
        s.Wood=9;s.Stone=5;s.Cloth=3;s.BridgeBuilt=true;s.Recover();
        Check(Near(s.Health,100)&&Near(s.Warmth,90)&&Near(s.Stamina,100)&&s.HealthThreat==SurvivalThreat.None,"Retry restores needs");
        Check(s.Wood==9&&s.Stone==5&&s.Cloth==3&&s.BridgeBuilt,"Retry retains inventory and opened route");
        s.Wood=0;s.Stone=0;s.TorchFuel=0;s.Recover();
        Check(s.Wood>=3&&s.Stone>=2&&s.TorchFuel>=120,"Retry provides recovery supplies");
        s.Rescued=true;float warmth=s.Warmth,fuel=s.TorchFuel;Step(s,100,false,false,1);
        Check(Near(s.Warmth,warmth)&&Near(s.TorchFuel,fuel),"Rescue stops survival decay");
        s.Rescued=false;Step(s,0,false,false,1);Step(s,-1,false,false,1);
        Check(Near(s.Warmth,warmth)&&Near(s.TorchFuel,fuel),"Zero or negative elapsed time ignored");
        s.Damage(-1);Check(Near(s.Health,100),"Negative damage cannot heal");
        s.Damage(1000);Check(!s.Alive&&Near(s.Health,0),"Large damage is clamped");
        CheckExertionAndHealth();
        Console.WriteLine("PASS: "+checks+" survival rule assertions.");
    }

    private static void CheckExertionAndHealth()
    {
        float hunger = 800f, thirst = 650f;
        var walker = new SurvivalState();
        walker.Step(2f, false, false, .5f, false, false, ref hunger, ref thirst);
        Check(Near(hunger, 793.4f) && Near(thirst, 640.5f), "Walking uses the forest food and water rates");
        Check(Near(walker.Health, 80f), "Healthy needs leave health stable");

        hunger = 800f;
        thirst = 650f;
        var runner = new SurvivalState();
        runner.Step(2f, false, false, .5f, false, true, ref hunger, ref thirst);
        Check(Near(hunger, 792.08f) && Near(thirst, 638.6f) && Near(runner.Stamina, 58f),
            "Sprinting spends stamina and increases food and water use");

        var cold = new SurvivalState { Warmth = 15f };
        Step(cold, 1f, false, false, .5f);
        Check(cold.Warmth > 0f && cold.Health < 80f && cold.HealthThreat == SurvivalThreat.Cold,
            "Low warmth starts health loss before freezing");

        hunger = 135f;
        thirst = 650f;
        walker.Step(1f, true, false, .5f, false, false, ref hunger, ref thirst);
        Check(hunger > 0f && walker.Health < 80f && walker.HealthThreat == SurvivalThreat.Hunger,
            "Low hunger starts health loss before empty");
        hunger = 650f;
        thirst = 135f;
        float health = walker.Health;
        walker.Step(1f, true, false, .5f, false, false, ref hunger, ref thirst);
        Check(thirst > 0f && walker.Health < health && walker.HealthThreat == SurvivalThreat.Thirst,
            "Low thirst starts health loss before empty");

        var camp = new SurvivalState { Health = 70f, Warmth = 70f };
        Step(camp, 5f, true, true, 1f);
        Check(Near(camp.Health, 74.25f) && camp.RecoveringHealth, "Warm, fed and hydrated player heals at camp");
        var combined = new SurvivalState { Warmth = 0f };
        hunger = thirst = 0f;
        combined.Step(1f, false, false, 1f, false, false, ref hunger, ref thirst);
        Check(Near(combined.Health, 77.3f), "Overlapping health damage is capped");
    }
}
