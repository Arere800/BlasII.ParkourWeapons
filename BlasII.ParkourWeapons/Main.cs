using MelonLoader;

namespace BlasII.ParkourWeapons;

internal class Main : MelonMod
{
    public static ParkourWeapons ParkourWeapons { get; private set; }

    public override void OnLateInitializeMelon()
    {
        ParkourWeapons = new ParkourWeapons();
    }
}
