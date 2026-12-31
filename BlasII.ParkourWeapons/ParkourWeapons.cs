using BlasII.ModdingAPI;
using BlasII.ParkourWeapons.Features;

namespace BlasII.ParkourWeapons;

/// <summary>
/// Mod principal: carga la configuracion y reparte el trabajo entre las funciones
/// </summary>
public class ParkourWeapons : BlasIIMod
{
    internal ParkourWeapons() : base(ModInfo.MOD_ID, ModInfo.MOD_NAME, ModInfo.MOD_AUTHOR, ModInfo.MOD_VERSION) { }

    /// <summary>Configuracion actual</summary>
    public PWConfig Config { get; private set; }

    internal WhipGrapple WhipGrapple { get; } = new();

    protected override void OnInitialize()
    {
        Config = ConfigHandler.Load<PWConfig>();
        ModLog.Info($"Parkour Weapons {ModInfo.MOD_VERSION} cargado");
    }

    protected override void OnUpdate()
    {
        PerformanceOverlay.Update();
        long start = PerformanceOverlay.Start();
        try
        {
            if (!PlayerCache.Update())
                return;

            // Aprender la animacion de caida normal de cada arma (solo tiene sentido en el aire)
            var motor = PlayerCache.Motor;
            if (motor == null || !motor.IsGrounded)
                FallAnimation.Learn(PlayerCache.Animators);

            if (Config.WhipEnemyGrapple)
                WhipGrapple.Tick();
        }
        finally
        {
            PerformanceOverlay.Stop(start);
        }
    }

    protected override void OnSceneLoaded(string sceneName)
    {
        PlayerCache.Clear();
        WhipGrapple.OnSceneChanged();
    }

    protected override void OnSceneUnloaded(string sceneName)
    {
        WhipGrapple.OnSceneChanged();
    }
}
