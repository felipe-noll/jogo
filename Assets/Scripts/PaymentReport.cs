using UnityEngine;

[System.Serializable]
public class PaymentReport
{
    // Recompensas
    public int cavitiesBroken;
    public int cavitiesFilled;
    public int tartarCleaned;
    public float valCavityBroken;
    public float valCavityFilled;
    public float valTartarClean;

    // Penalidades
    public int teethBroken;
    public int tartarBroken;
    public int excessMassa;
    public int tongueHits;
    public int gumHits;
    public float penTeethBroken;
    public float penTartarBroken;
    public float penWrongMassa;
    public float penTongue;
    public float penGum;

    public float TotalReward =>
        cavitiesBroken * valCavityBroken +
        cavitiesFilled * valCavityFilled +
        tartarCleaned * valTartarClean;

    public float TotalPenalty =>
        teethBroken * penTeethBroken +
        tartarBroken * penTartarBroken +
        excessMassa * penWrongMassa +
        tongueHits * penTongue +
        gumHits * penGum;

    public float FinalPayment => TotalReward - TotalPenalty;
}