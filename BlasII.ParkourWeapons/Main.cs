using MelonLoader;

namespace BlasII.ParkourWeapons;

internal class Main : MelonMod
{
    public static ParkourWeapons ParkourWeapons { get; private set; }

    public override void OnLateInitializeMelon()
    {
        ParkourWeapons = new ParkourWeapons();
    }

    /// <summary>Contador de FPS en pantalla (opcion ShowFps)</summary>
    public override void OnGUI()
    {
        Features.PerformanceOverlay.Draw();
    }
}
