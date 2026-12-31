using HarmonyLib;
using Il2CppLightbug.Kinematic2D.Implementation;
using Il2CppTGK.Game.Components.Attack;
using Il2CppTGK.Game.Components.Attack.Data;
using UnityEngine;

namespace BlasII.ParkourWeapons.Patches;

/// <summary>
/// Utilidades compartidas para el estoque
/// </summary>
internal static class RapierHelper
{
    private static PlayerControllerRef _playerController;

    // Resultado guardado por objeto: leer el nombre en cada golpe crea texto temporal
    private static readonly System.Collections.Generic.Dictionary<int, bool> _isRapier = new();

    /// <summary>El HitJump del estoque vive en el objeto "rapier_attacks(Clone)"</summary>
    public static bool IsRapier(HitJump hitJump)
    {
        int id = hitJump.GetInstanceID();
        if (!_isRapier.TryGetValue(id, out bool rapier))
        {
            rapier = hitJump.gameObject.name.Contains("rapier");
            _isRapier[id] = rapier;
        }
        return rapier;
    }

    /// <summary>Aplica el maximo de pogos de la configuracion</summary>
    public static void ApplyMaxPogos(HitJump hitJump)
    {
        var config = Main.ParkourWeapons.Config;
        if (!config.RapierExtraPogos || !IsRapier(hitJump))
            return;

        if (hitJump.maxImpulses != config.RapierMaxPogos)
            hitJump.maxImpulses = config.RapierMaxPogos;
    }

    /// <summary>Id del pogo normal (Air Quick Slash Down, tambien sus versiones de Verdadera Destreza)</summary>
    public const string POGO_ID = "WPN02_M03D";

    /// <summary>Id de la Cruz de Plata (Air Cross)</summary>
    public const string AIR_CROSS_ID = "WPN02_M13";

    /// <summary>Devuelve el id del ataque que acerto (o cadena vacia)</summary>
    public static string GetAttackId(AttackInfo info)
    {
        try
        {
            return info?.attackID != null ? info.attackID.name : string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    private static int _rapierAttacksId;

    /// <summary>Hace que el rebote del estoque use siempre la velocidad maxima</summary>
    public static void ApplyMaxRebound(HitJump hitJump)
    {
        if (!Main.ParkourWeapons.Config.RapierConstantPogoForce)
            return;

        var attacks = hitJump.GetComponent<RapierAttacks>();
        if (attacks == null || attacks.GetInstanceID() == _rapierAttacksId)
            return;

        _rapierAttacksId = attacks.GetInstanceID();
        attacks.reboundMinSpeed = attacks.reboundMaxSpeed;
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
/// Antes de aplicar el rebote:
/// - Cruz de Plata: se anula su impulso (opcional)
/// - Pogo normal: se quita la velocidad de caida para que el rebote tenga siempre la misma fuerza
/// </summary>
[HarmonyPatch(typeof(HitJump), nameof(HitJump.OnAttackHit))]
class HitJump_OnAttackHit_Prefix_Patch
{
    public static bool Prefix(HitJump __instance, AttackInfo attackInfo)
    {
        if (!RapierHelper.IsRapier(__instance))
            return true;

        var config = Main.ParkourWeapons.Config;
        string id = RapierHelper.GetAttackId(attackInfo);

        if (id == RapierHelper.AIR_CROSS_ID)
        {
            if (config.RapierAirCrossNoImpulse)
            {
                return false;
            }
            return true;
        }

        if (id == RapierHelper.POGO_ID && config.RapierConstantPogoForce)
        {
            RapierHelper.ApplyMaxRebound(__instance);
            RapierHelper.PlayerController?.ResetVelocityY();
        }
        return true;
    }
}

/// <summary>
/// Cada vez que un pogo acierta:
/// - vuelve a aplicar el maximo de pogos (por si el juego lo cambio)
/// - recarga el doble salto y el dash aereo
/// La Cruz de Plata no cuenta como pogo.
/// </summary>
[HarmonyPatch(typeof(HitJump), nameof(HitJump.OnAttackHit))]
class HitJump_OnAttackHit_Patch
{
    public static void Postfix(HitJump __instance, AttackInfo attackInfo)
    {
        if (!RapierHelper.IsRapier(__instance))
            return;

        if (RapierHelper.GetAttackId(attackInfo) == RapierHelper.AIR_CROSS_ID)
            return;

        RapierHelper.ApplyMaxPogos(__instance);

        if (!Main.ParkourWeapons.Config.RapierPogoRefreshesMovement)
            return;

        var controller = RapierHelper.PlayerController;
        if (controller == null)
            return;

        controller.ResetAirJumps();
        controller.ResetAirDash();
    }
}
