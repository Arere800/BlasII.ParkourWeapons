using Il2CppLightbug.Kinematic2D.Core;
using Il2CppLightbug.Kinematic2D.Implementation;
using Il2CppTGK.Game;
using UnityEngine;

namespace BlasII.ParkourWeapons.Features;

/// <summary>
/// Guarda las referencias del jugador para no buscarlas en cada frame
/// (buscar componentes es caro en IL2CPP).
/// </summary>
internal static class PlayerCache
{
    private const float REFRESH_TIME = 2f;

    private static int _playerId;
    private static float _refreshLeft;

    public static GameObject Player { get; private set; }
    public static Animator[] Animators { get; private set; } = new Animator[0];
    public static CharacterMotor2D Motor { get; private set; }

    /// <summary>Animador del cuerpo (para saber en que animacion esta el personaje)</summary>
    public static Animator BodyAnimator { get; private set; }

    /// <summary>Actualiza las referencias si hace falta. Devuelve false si no hay jugador</summary>
    public static bool Update()
    {
        var player = CoreCache.PlayerSpawn?.PlayerInstance;
        if (player == null)
        {
            Clear();
            return false;
        }

        _refreshLeft -= Time.deltaTime;
        int id = player.GetInstanceID();
        // Solo se busca al cambiar de personaje o cada REFRESH_TIME (antes, si faltaba el motor, se buscaba cada frame)
        if (id != _playerId || _refreshLeft <= 0)
        {
            _playerId = id;
            _refreshLeft = REFRESH_TIME;

            Player = player.gameObject;
            Animators = player.GetComponentsInChildren<Animator>();
            BodyAnimator = null;
            foreach (var animator in Animators)
            {
                if (animator.name == "armor_indexed")
                    BodyAnimator = animator;
            }

            var controller = player.GetComponentInChildren<CharacterController2D>();
            Motor = controller != null ? controller.characterMotor : null;
        }
        return true;
    }

    public static void Clear()
    {
        _playerId = 0;
        _refreshLeft = 0;
        Player = null;
        Animators = new Animator[0];
        BodyAnimator = null;
        Motor = null;
    }
}
