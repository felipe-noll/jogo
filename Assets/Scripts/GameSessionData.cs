using UnityEngine;

public static class GameSessionData
{
    public static PaymentReport LastReport;
    public static float PlayerMoney = 0f;
    public static string NextLevelScene = "5";

    // --- VARIÁVEIS DE UPGRADES ---
    public static bool DrillUpgraded = false;
    public static bool CuretteUpgraded = false;
    public static bool HasAnnihilatorTool = false;
    public static bool IsInCavity = false;

    public static void ProcessPayment(PaymentReport report)
    {
        LastReport = report;
        // NÃO soma PlayerMoney aqui — o dinheiro já foi somado em tempo real
        // durante a fase via AddMoney(). Aqui só guardamos o report para exibir.
    }
    public static void ResetData()
    {
        PlayerMoney = 0f;
        LastReport = null;
        NextLevelScene = "Level_2";

        DrillUpgraded = false;
        CuretteUpgraded = false;
        HasAnnihilatorTool = false;
        IsInCavity = false;

        Debug.Log("Dados do jogo resetados (Novo Jogo).");
    }
    public static void AddMoney(float amount)
    {
        PlayerMoney += amount;
    }
}