using System.Collections.Generic;
using UnityEngine;

namespace BlasII.ParkourWeapons.Features;

/// <summary>
/// Aprende el estado de "caida normal" de cada animador del personaje
/// (para cada arma, porque cada una tiene su propio controlador de animacion)
/// y permite forzarlo cuando una animacion se queda atascada.
/// </summary>
internal static class FallAnimation
{
    private static readonly Dictionary<long, int> _fallStates = new();

    private static long Key(Animator animator)
    {
        var controller = animator.runtimeAnimatorController;
        long controllerId = controller == null ? 0 : controller.GetInstanceID();
        return ((long)animator.GetInstanceID() << 32) ^ controllerId;
    }

    // Nombre de la animacion de cada estado, para no pedirlo al juego cada vez
    // (pedir la lista de clips crea objetos temporales que despues hay que limpiar)
    private static readonly Dictionary<long, string> _clipNames = new();

    public static string CurrentClip(Animator animator)
    {
        var controller = animator.runtimeAnimatorController;
        long controllerId = controller == null ? 0 : controller.GetInstanceID();
        int state = animator.GetCurrentAnimatorStateInfo(0).fullPathHash;
        long key = (controllerId << 32) ^ (uint)state;

        if (_clipNames.TryGetValue(key, out string name))
            return name;

        var clips = animator.GetCurrentAnimatorClipInfo(0);
        name = clips.Length > 0 ? clips[0].clip.name : string.Empty;
        if (name.Length > 0)
            _clipNames[key] = name;  // si aun no tiene clip se vuelve a preguntar despues
        return name;
    }

    /// <summary>Se llama cada frame: guarda el estado cuando el personaje cae normalmente</summary>
    private const float LEARN_INTERVAL = 0.1f;
    private static float _learnLeft;

    public static void Learn(Animator[] animators)
    {
        // No hace falta revisarlo en cada frame
        _learnLeft -= Time.deltaTime;
        if (_learnLeft > 0)
            return;
        _learnLeft = LEARN_INTERVAL;

        foreach (var animator in animators)
        {
            if (!animator.isActiveAndEnabled)
                continue;

            // Ya se conoce la caida de este animador con esta arma: no hace falta leer su animacion
            long key = Key(animator);
            if (_fallStates.ContainsKey(key))
                continue;

            string clip = CurrentClip(animator);
            if (!IsNormalFall(clip))
                continue;

            _fallStates[key] = animator.GetCurrentAnimatorStateInfo(0).fullPathHash;
        }
    }

    /// <summary>Animacion de caida normal (sin ataque ni picada)</summary>
    private static bool IsNormalFall(string clip)
    {
        if (clip.Contains("jump_VerticalFalling"))
            return true;
        return clip.Contains("Falling") && !clip.Contains("ToFalling") && !clip.Contains("Plung")
            && !clip.Contains("Attack") && !clip.Contains("Strike");
    }

    /// <summary>Indica si la animacion de un animador contiene todos los textos</summary>
    public static bool ClipContains(Animator animator, params string[] parts)
    {
        if (animator == null || !animator.isActiveAndEnabled)
            return false;
        string clip = CurrentClip(animator);
        foreach (var part in parts)
        {
            if (!clip.Contains(part))
                return false;
        }
        return true;
    }

    /// <summary>Indica si algun animador esta en una animacion cuyo nombre contiene todos los textos</summary>
    public static bool AnyClipContains(Animator[] animators, params string[] parts)
    {
        foreach (var animator in animators)
        {
            if (!animator.isActiveAndEnabled)
                continue;
            string clip = CurrentClip(animator);
            bool all = true;
            foreach (var part in parts)
            {
                if (!clip.Contains(part)) { all = false; break; }
            }
            if (all)
                return true;
        }
        return false;
    }

    /// <summary>Pone todos los animadores en la caida normal. Devuelve cuantos pudo cambiar</summary>
    public static int Force(Animator[] animators)
    {
        int count = 0;
        foreach (var animator in animators)
        {
            if (!animator.isActiveAndEnabled)
                continue;
            if (_fallStates.TryGetValue(Key(animator), out int state))
            {
                animator.Play(state, 0, 0f);
                count++;
            }
        }
        return count;
    }

    /// <summary>Texto con la animacion actual de cada animador (para el registro)</summary>
    public static string Describe(Animator[] animators)
    {
        var parts = new List<string>();
        foreach (var animator in animators)
        {
            if (animator.isActiveAndEnabled && (animator.name == "weapon" || animator.name == "armor_indexed"))
                parts.Add(animator.name + "=" + CurrentClip(animator));
        }
        return string.Join(", ", parts);
    }
}
