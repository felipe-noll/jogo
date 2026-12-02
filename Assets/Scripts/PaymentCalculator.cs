using UnityEngine;

public static class PaymentCalculator
{
    public static PaymentReport Calculate(PatientSession s, LevelData d)
    {
        var r = new PaymentReport();

        r.cavitiesBroken = s.CavitiesBrokenCount;
        r.cavitiesFilled = s.CavitiesFilledCount;
        r.tartarCleaned = s.CleanedTartarCount;

        r.teethBroken = s.TeethBroken;
        r.tartarBroken = s.TartarBrokenCount;
        r.excessMassa = s.ExcessMassaCount;
        r.tongueHits = s.TongueDamageCount;
        r.gumHits = s.GumDamageCount;

        r.valCavityBroken = d.rewardBreakCavity;
        r.valCavityFilled = d.rewardPlaceMassa;
        r.valTartarClean = d.rewardCleanTartar;

        r.penTeethBroken = d.penaltyBreakTooth;
        r.penTartarBroken = d.penaltyBreakTartar;
        r.penWrongMassa = d.penaltyWrongMassa;
        r.penTongue = d.penaltyTongueHit;
        r.penGum = d.penaltyGumHit;

        return r;
    }
}