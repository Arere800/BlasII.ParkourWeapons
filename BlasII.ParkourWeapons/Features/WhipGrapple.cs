using BlasII.ModdingAPI;
using Il2CppTGK.Game.Components.Abilities;
using Il2CppTGK.Game.Components.Attack;
using Il2CppTGK.Game.Components.Geo;
using System.Collections.Generic;
using UnityEngine;

namespace BlasII.ParkourWeapons.Features;

/// <summary>
/// Embrujo: enganche a enemigos.
/// - Cerca (hasta WhipAttackRange): agarre con ataque original.
/// - Lejos (hasta WhipGrappleRange): el punto del enemigo se trata como un punto
///   normal de enganche y el personaje es jalado hasta quedar a WhipStopDistance.
/// - Durante el tiron: invulnerabilidad y sin dano por contacto (hasta un poco despues).
/// - Si la animacion se queda atascada al terminar, se fuerza la animacion de caida.
/// </summary>
internal class WhipGrapple
{
    private const string ENEMY_POINT_PREFIX = "ENXX";
    private const int CONTACT_REQUEST_ID = 770011;
    private const float REFRESH_TIME = 0.5f;
    private const float MAX_END_WAIT = 1.5f;
    private const float POINT_GRACE = 0.3f;

    // Cache de objetos de la escena
    private AttractorHitPoint[] _points = new AttractorHitPoint[0];
    private AttractorAbility _ability;
    private AttractorAimAbility _aim;
    private int _configuredAimId;
    private float _refreshLeft;

    // Posiciones originales de los puntos de llegada de los enemigos
    private readonly Dictionary<int, Vector3> _originalPoints = new();

    // Estado del ciclo de tiron
    private bool _dodging;
    private bool _contactOn;
    private float _contactLeft;
    private bool _enemyPull;
    private bool _waitingEnd;
    private float _sinceEnd;
    private float _stuck;
    private float _pointGrace;

    private PWConfig Config => Main.ParkourWeapons.Config;

    /// <summary>Al cambiar de escena se limpia todo</summary>
    public void OnSceneChanged()
    {
        StopProtection();
        _points = new AttractorHitPoint[0];
        _ability = null;
        _aim = null;
        _configuredAimId = 0;
        _refreshLeft = 0;
        _originalPoints.Clear();
        _enemyPull = false;
        _waitingEnd = false;
        _pointGrace = 0;
    }

    public void Tick()
    {
        var player = PlayerCache.Player;
        if (player == null)
            return;

        RefreshCache();
        if (_ability == null || !_ability.isActiveAndEnabled)
        {
            // Embrujo no esta equipado: no dejar protecciones activas
            if (_dodging || _contactOn)
                StopProtection();
            return;
        }

        var playerPos = player.transform.position;
        var animators = PlayerCache.Animators;
        // Solo hace falta mirar las animaciones mientras se espera el final del tiron
        string stuckClip = _waitingEnd ? ReadAnimators(animators) : null;

        UpdateEnemyPoints(playerPos);
        UpdateCycle(animators, stuckClip);
    }

    // ---------------------------------------------------------------- cache

    private void RefreshCache()
    {
        // Buscar en la escena es caro: solo cada REFRESH_TIME, este o no equipado Embrujo
        _refreshLeft -= Time.deltaTime;
        if (_refreshLeft > 0)
            return;
        _refreshLeft = REFRESH_TIME;

        _points = Object.FindObjectsOfType<AttractorHitPoint>();
        _ability = Object.FindObjectOfType<AttractorAbility>();
        _aim = Object.FindObjectOfType<AttractorAimAbility>();

        // Alcances del apuntado (una vez por instancia)
        if (_aim != null && _aim.GetInstanceID() != _configuredAimId)
        {
            _configuredAimId = _aim.GetInstanceID();
            _aim.distance = Config.WhipGrappleRange;
            _aim.distanceForEnemies = Config.WhipAttackRange;
            ParkourWeapons.Debug($"Embrujo: alcance enganche={Config.WhipGrappleRange}, ataque={Config.WhipAttackRange}");
        }
    }

    // ---------------------------------------------------------------- animacion

    private static bool IsStuckClip(string clip)
    {
        return (clip.Contains("Flying") && !clip.Contains("ToFalling")) || clip.Contains("WhipPull");
    }

    /// <summary>Devuelve el primer animador atascado en el tiron (o null)</summary>
    private static string ReadAnimators(Animator[] animators)
    {
        foreach (var animator in animators)
        {
            if (!animator.isActiveAndEnabled)
                continue;
            string clip = FallAnimation.CurrentClip(animator);
            if (IsStuckClip(clip))
                return animator.name + ":" + clip;
        }
        return null;
    }

    private static void ForceFall(Animator[] animators)
    {
        int count = FallAnimation.Force(animators);
        ParkourWeapons.Debug($"Embrujo: animacion de caida forzada en {count} animadores");
    }

    // ---------------------------------------------------------------- puntos

    private void UpdateEnemyPoints(Vector3 playerPos)
    {
        foreach (var point in _points)
        {
            if (point == null || point.attractPoint == null || !point.name.StartsWith(ENEMY_POINT_PREFIX))
                continue;

            var target = point.attractPoint;
            int id = target.GetInstanceID();
            if (!_originalPoints.TryGetValue(id, out var original))
            {
                original = target.localPosition;
                _originalPoints[id] = original;
            }

            var basePos = target.parent != null ? target.parent.TransformPoint(original) : target.position;
            var toPlayer = playerPos - basePos;
            toPlayer.z = 0;

            bool attack = toPlayer.magnitude <= Config.WhipAttackRange;
            point.isEnemyAttractor = attack;

            if (attack)
            {
                target.localPosition = original;
            }
            else
            {
                float side = toPlayer.x >= 0 ? 1f : -1f;
                target.position = basePos + new Vector3(side * Config.WhipStopDistance, 0f, 0f);
                point.overShootDistance = 0f;
            }
        }
    }

    // ---------------------------------------------------------------- ciclo

    private void UpdateCycle(Animator[] animators, string stuckClip)
    {
        // Proteccion de contacto residual tras terminar el ciclo
        if (_contactLeft > 0 && !_enemyPull && !_waitingEnd)
        {
            _contactLeft -= Time.deltaTime;
            if (_contactLeft <= 0)
                SetContactProtection(false);
        }

        var current = _ability.attractorPoint;
        if (current != null)
        {
            if (current.name.StartsWith(ENEMY_POINT_PREFIX))
            {
                _enemyPull = true;
                _waitingEnd = false;
                _contactLeft = 0;
                SetContactProtection(true);

                // Invulnerabilidad total (como Tiento a tus Cabellos Espinados):
                // se renueva cada frame y dura un poco mas al terminar el tiron
                if (_ability.attackReceiver != null)
                    _ability.attackReceiver.ApplyInvincibilityTime(Config.WhipContactProtectionExtra);
            }
            else
            {
                _pointGrace = POINT_GRACE;
            }
            SetDodging(true);
            return;
        }

        if (_enemyPull)
        {
            _enemyPull = false;
            _waitingEnd = true;
            _sinceEnd = 0;
            _stuck = 0;
        }

        if (_waitingEnd)
        {
            _sinceEnd += Time.deltaTime;
            if (stuckClip != null)
            {
                _stuck += Time.deltaTime;
                if (_stuck >= Config.WhipStuckAnimTime)
                {
                    ForceFall(animators);
                    EndCycle();
                }
            }
            else if (_sinceEnd > 0.05f)
            {
                EndCycle();
            }

            if (_waitingEnd && _sinceEnd > MAX_END_WAIT)
                EndCycle();
            return;
        }

        if (_pointGrace > 0)
        {
            _pointGrace -= Time.deltaTime;
            if (_pointGrace <= 0)
                SetDodging(false);
        }
    }

    private void EndCycle()
    {
        _waitingEnd = false;
        SetDodging(false);
        _contactLeft = Config.WhipContactProtectionExtra;
        if (_contactLeft <= 0)
            SetContactProtection(false);
    }

    // ---------------------------------------------------------------- protecciones

    private void SetDodging(bool value)
    {
        if (value == _dodging || _ability == null)
            return;
        _ability.SetDodging(value);
        _dodging = value;
    }

    private void SetContactProtection(bool value)
    {
        if (value == _contactOn || _ability == null || _ability.attackReceiver == null)
            return;

        if (value)
            _ability.attackReceiver.AddIgnoreContactDamageRequest(CONTACT_REQUEST_ID);
        else
            _ability.attackReceiver.RemoveIgnoreContactDamageRequest(CONTACT_REQUEST_ID);

        _contactOn = value;
        ParkourWeapons.Debug($"Embrujo: sin dano por contacto = {value}");
    }

    /// <summary>Quita invulnerabilidad y proteccion si quedaron activas</summary>
    private void StopProtection()
    {
        try
        {
            if (_ability != null)
            {
                SetDodging(false);
                SetContactProtection(false);
            }
        }
        catch (System.Exception e)
        {
            ModLog.Warn("Embrujo: no se pudo limpiar la proteccion: " + e.Message);
        }
        _dodging = false;
        _contactOn = false;
        _contactLeft = 0;
        _enemyPull = false;
        _waitingEnd = false;
    }
}
