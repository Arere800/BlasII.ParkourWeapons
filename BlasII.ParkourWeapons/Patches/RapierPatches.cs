using HarmonyLib;
using Il2CppLightbug.Kinematic2D.Implementation;
using Il2CppTGK.Game.Components.Attack;
using UnityEngine;

namespace BlasII.ParkourWeapons.Patches;

/// <summary>
/// Utilidades compartidas para el estoque
/// </summary>
internal static class RapierHelper
{
    private static PlayerControllerRef _playerController;

    /// <summary>El HitJump del estoque vive en el objeto "rapier_attacks(Clone)"</summary>
    public static bool IsRapier(HitJump hitJump) => hitJump.gameObject.name.Contains("rapier");

    /// <summary>Aplica el maximo de pogos de la configuracion</summary>
    public static void ApplyMaxPogos(HitJump hitJump)
    {
        var config = Main.ParkourWeapons.Config;
        if (!config.RapierExtraPogos || !IsRapier(hitJump))
            return;

        if (hitJump.maxImpulses != config.RapierMaxPogos)
            hitJump.maxImpulses = config.RapierMaxPogos;
    }

    /// <summary>Referencia al controlador del jugador, que tiene las recargas</summary>
    public static PlayerControllerRef PlayerController
    {
        get
        {
            if (_playerController == null)
            {
                var found = Resources.FindObjectsOfTypeAll<PlayerControllerRef>();
                if (found.Length > 0)
                    _playerController = found[0];
            }
            return _playerController;
        }
    }
}

/// <summary>
/// Al crearse el componente, aplica el maximo de pogos
/// </summary>
[HarmonyPatch(typeof(HitJump), nameof(HitJump.Awake))]
class HitJump_Awake_Patch
{
    public static void Postfix(HitJump __instance) => RapierHelper.ApplyMaxPogos(__instance);
}

/// <summary>
/// Cada vez que un golpe con rebote acierta:
/// - vuelve a aplicar el maximo de pogos (por si el juego lo cambio)
/// - si es el estoque, recarga el doble salto y el dash aereo
/// </summary>
[HarmonyPatch(typeof(HitJump), nameof(HitJump.OnAttackHit))]
class HitJump_OnAttackHit_Patch
{
    public static void Postfix(HitJump __instance)
    {
        RapierHelper.ApplyMaxPogos(__instance);

        if (!Main.ParkourWeapons.Config.RapierPogoRefreshesMovement || !RapierHelper.IsRapier(__instance))
            return;

        var controller = RapierHelper.PlayerController;
        if (controller == null)
            return;

        controller.ResetAirJumps();
        controller.ResetAirDash();
        ParkourWeapons.Debug("Pogo: doble salto y dash aereo recargados");
    }
}
