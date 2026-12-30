using BlasII.ModdingAPI.Input;
using BlasII.ParkourWeapons.Features;
using HarmonyLib;
using Il2CppLightbug.Kinematic2D.Core;
using Il2CppLightbug.Kinematic2D.Implementation;
using Il2CppTGK.Game;
using Il2CppTGK.Game.Components.Attack;
using Il2CppTGK.Game.Components.Attack.Data;
using System;
using UnityEngine;

namespace BlasII.ParkourWeapons.Patches;

/// <summary>
/// Ruego al Alba, ataque en caida:
/// - Cancelar con un boton (por defecto el de curarse, que en el aire no se usa).
///   Funciona tanto en el ataque como en la fase de picada larga (detectada por velocidad).
///   Al cancelar, la velocidad vertical vuelve a cero y se pone la animacion de caida normal.
/// - Dirigir la picada hacia los lados con el movimiento horizontal.
/// </summary>
[HarmonyPatch(typeof(BladePlungeTransitionsLogic), nameof(BladePlungeTransitionsLogic.Update))]
class BladePlungeTransitionsLogic_Update_Patch
{
    private static PWConfig Config => Main.ParkourWeapons.Config;

    // El nombre del boton se convierte solo cuando cambia (no en cada frame)
    private static string _buttonName;
    private static ButtonType _button = ButtonType.Flask;

    private static ButtonType CancelButton
    {
        get
        {
            if (_buttonName != Config.BladePlungeCancelButton)
            {
                _buttonName = Config.BladePlungeCancelButton;
                _button = Enum.TryParse(_buttonName, true, out ButtonType button) ? button : ButtonType.Flask;
            }
            return _button;
        }
    }

    /// <summary>Indica si el ataque que se esta ejecutando es uno de los ataques en caida</summary>
    private static bool IsExecutingPlunge(BladePlungeTransitionsLogic logic)
    {
        var ability = logic.attackAbility;
        if (ability == null || !ability.isAttacking)
            return false;

        var executing = ability.executingAttack;
        if (executing == null || logic.plunges == null)
            return false;

        foreach (var plunge in logic.plunges)
        {
            if (plunge != null && plunge.GetInstanceID() == executing.GetInstanceID())
                return true;
        }
        return false;
    }

    // Tras cancelar, durante un instante se sigue frenando por si la picada vuelve a empujar
    private const float HOLD_TIME = 0.25f;
    private static float _holdLeft;
    // Indica si en el frame anterior se estaba dirigiendo la picada
    private static bool _steering;

    public static void Prefix(BladePlungeTransitionsLogic __instance)
    {
        if (!Config.BladePlungeCancel && !Config.BladePlungeSteer)
            return;

        long start = PerformanceOverlay.Start();
        try
        {
            Run(__instance);
        }
        finally
        {
            PerformanceOverlay.Stop(start);
        }
    }

    private static void Run(BladePlungeTransitionsLogic __instance)
    {
        var motor = PlayerCache.Motor;
        if (PlayerCache.Player == null || motor == null)
            return;
        var animators = PlayerCache.Animators;

        bool grounded = motor.IsGrounded;

        // En el suelo y sin nada pendiente no hay nada que hacer (es lo mas comun)
        if (grounded && _holdLeft <= 0 && !_steering)
            return;

        float velY = motor.Velocity.y;
        bool fastFall = !grounded && velY < -Config.BladePlungeFastFallSpeed;
        bool attackPlunge = __instance.currentlyPlunging || IsExecutingPlunge(__instance);

        // Fase de caida de la picada (no la preparacion ni el aterrizaje).
        // Leer la animacion es caro: solo si puede estar en picada
        bool fallingPhase = (attackPlunge || fastFall || _holdLeft > 0 || _steering || velY < -5f)
            && FallAnimation.ClipContains(PlayerCache.BodyAnimator, "PlungingStrike", "Loop");
        bool inPlunge = attackPlunge || fastFall || fallingPhase;

        // ---- Seguir frenando justo despues de cancelar
        if (_holdLeft > 0)
        {
            _holdLeft -= Time.deltaTime;
            if (velY < 0f && (fallingPhase || fastFall))
            {
                motor.ResetVelocityY();
                FallAnimation.Force(animators);
            }
        }

        // ---- Dirigir hacia los lados: solo mientras cae con la espada
        if (Config.BladePlungeSteer && fallingPhase && !grounded)
        {
            float horizontal = Main.ParkourWeapons.InputHandler.GetAxis(AxisType.MoveHorizontal);
            if (Mathf.Abs(horizontal) > 0.2f)
            {
                motor.SetVelocityX(Mathf.Sign(horizontal) * Config.BladePlungeSteerSpeed);
                _steering = true;
            }
        }
        else if (_steering)
        {
            // Al aterrizar (o salir de la caida) se queda clavado: sin velocidad lateral
            motor.ResetVelocityX();
            _steering = false;
        }

        // ---- Cancelar
        if (!Config.BladePlungeCancel || !Main.ParkourWeapons.InputHandler.GetButtonDown(CancelButton))
            return;

        // En el suelo (aterrizaje) no se cancela: ahi ya clavo la espada
        if (grounded || !inPlunge)
            return;

        var ability = __instance.attackAbility;
        var attack = ability?.executingAttack;
        if (ability != null && ability.isAttacking)
        {
            ability.EndAttack();
            __instance.OnAttackCanceled(attack);
        }
        __instance.currentlyPlunging = false;

        // Desde aqui cae con la gravedad normal y sin velocidad lateral residual
        motor.ResetVelocityY();
        if (_steering)
        {
            motor.ResetVelocityX();
            _steering = false;
        }

        int forced = FallAnimation.Force(animators);
        _holdLeft = HOLD_TIME;

        // Recargar doble salto y dash aereo
        if (Config.BladePlungeCancelRefreshesMovement)
        {
            var controller = RapierHelper.PlayerController;
            if (controller != null)
            {
                controller.ResetAirJumps();
                controller.ResetAirDash();
            }
        }

        ParkourWeapons.Debug($"Picada cancelada (velY={velY:0.0}, caida forzada en {forced} animadores)");
    }
}
