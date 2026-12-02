using System.Collections.Generic;
using UnityEngine;

public class PatientSession : MonoBehaviour
{
    public LevelData levelData;
    public VoxelWorld world;

    // Estado
    private HashSet<Vector3Int> needsRepair = new();
    private Dictionary<Vector3Int, VoxelRegion> originalRegion = new();
    private HashSet<Vector3Int> filledCavities = new();
    private HashSet<Vector3Int> cleanedTartar = new();
    private HashSet<Vector3Int> cavityRewarded = new();
    private HashSet<Vector3Int> massaRewarded = new();

    private int tongueDamage;
    private int gumDamage;
    private int excessMassa;
    private int tartarBroken;

    private int tartarTotal;
    private int cavityTotal;

    private int teethBroken;
    public bool SessionEnded { get; private set; }

    // --- Propriedades públicas lidas pelo PaymentCalculator ---
    public int CleanedTartarCount => cleanedTartar.Count;
    public int FilledCavitiesCount => filledCavities.Count;
    public int TartarTotalCount => tartarTotal;
    public int CavityTotalCount => cavityTotal;
    public int TongueDamageCount => tongueDamage;
    public int GumDamageCount => gumDamage;
    public int ExcessMassaCount => excessMassa;
    public int TartarBrokenCount => tartarBroken;
    public int TeethBroken => teethBroken;
    public int CavitiesBrokenCount => cavityRewarded.Count;
    public int CavitiesFilledCount => massaRewarded.Count;
    public IReadOnlyDictionary<Vector3Int, VoxelRegion> OriginalRegion => originalRegion;

    void Start()
    {
        world.OnVoxelBroken += HandleBreak;
        world.OnVoxelPlaced += HandlePlace;
        world.OnVoxelCleaned += HandleClean;
        CountInitialTargets();
    }

    void OnDestroy()
    {
        if (world == null) return;
        world.OnVoxelBroken -= HandleBreak;
        world.OnVoxelPlaced -= HandlePlace;
        world.OnVoxelCleaned -= HandleClean;
    }

    void CountInitialTargets()
    {
        var s = world.Regions.Size;
        for (int x = 0; x < s.x; x++)
            for (int y = 0; y < s.y; y++)
                for (int z = 0; z < s.z; z++)
                {
                    var r = world.Regions.Get(new Vector3Int(x, y, z));
                    if (r == VoxelRegion.Tartar) tartarTotal++;
                    else if (r == VoxelRegion.Cavity) cavityTotal++;
                }
        Debug.Log($"[PatientSession] Tártaro={tartarTotal}, Cáries={cavityTotal}");
    }

    void HandleBreak(Vector3Int pos, byte _)
    {
        if (SessionEnded) return;
        var r = world.Regions.Get(pos);
        Vector3 center = WorldCenter(pos);

        switch (r)
        {
            case VoxelRegion.Tooth:
                AddMoney(-levelData.penaltyBreakTooth, center);
                teethBroken++;
                if (needsRepair.Add(pos)) originalRegion[pos] = r;
                break;

            case VoxelRegion.Cavity:
                if (cavityRewarded.Add(pos))
                    AddMoney(levelData.rewardBreakCavity, center);
                if (needsRepair.Add(pos)) originalRegion[pos] = r;
                filledCavities.Remove(pos);
                break;

            case VoxelRegion.Tongue:
                AddMoney(-levelData.penaltyTongueHit, center);
                ScreenEffects.Instance?.OnPlayerHurt();
                tongueDamage++;
                if (needsRepair.Add(pos)) originalRegion[pos] = r;
                break;

            case VoxelRegion.Gum:
                AddMoney(-levelData.penaltyGumHit, center);
                ScreenEffects.Instance?.OnPlayerHurt();
                gumDamage++;
                if (needsRepair.Add(pos)) originalRegion[pos] = r;
                break;

            case VoxelRegion.Tartar:
                AddMoney(-levelData.penaltyBreakTartar, center);
                cleanedTartar.Remove(pos);
                tartarBroken++;
                break;
        }
    }

    void HandlePlace(Vector3Int pos, byte _)
    {
        if (SessionEnded) return;
        Vector3 center = WorldCenter(pos);

        if (needsRepair.Contains(pos))
        {
            var original = originalRegion[pos];
            needsRepair.Remove(pos);
            originalRegion.Remove(pos);

            if (original == VoxelRegion.Cavity)
            {
                filledCavities.Add(pos);
                if (massaRewarded.Add(pos))
                    AddMoney(levelData.rewardPlaceMassa, center);
            }
        }
        else
        {
            excessMassa++;
            AddMoney(-levelData.penaltyWrongMassa, center);
        }
    }

    void HandleClean(Vector3Int pos, byte _, byte __)
    {
        if (SessionEnded) return;
        if (world.Regions.Get(pos) == VoxelRegion.Tartar)
        {
            if (cleanedTartar.Add(pos))
                AddMoney(levelData.rewardCleanTartar, WorldCenter(pos));
        }
    }

    Vector3 WorldCenter(Vector3Int pos) => world.transform.TransformPoint(
        new Vector3(pos.x + 0.5f, pos.y + 0.5f, pos.z + 0.5f) * world.BlockSize);

    void AddMoney(float amount, Vector3 worldPos)
    {
        GameSessionData.AddMoney(amount);
        if (FloatingTextManager.Instance == null) return;

        string sign = amount >= 0 ? "+" : "-";
        string txt = $"{sign}{Mathf.Abs(amount):F0}$";
        Color color = amount >= 0 ? new Color(0.3f, 1f, 0.3f) : new Color(1f, 0.3f, 0.3f);
        FloatingTextManager.Instance.Show(txt, color, worldPos + Vector3.up * 0.02f);
    }

    public void FinishAndShowReport(System.Action<PaymentReport> onReport)
    {
        if (SessionEnded) return;
        SessionEnded = true;
        var report = PaymentCalculator.Calculate(this, levelData);
        onReport?.Invoke(report);
    }
}