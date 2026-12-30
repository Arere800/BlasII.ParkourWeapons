using System.Diagnostics;
using UnityEngine;

namespace BlasII.ParkourWeapons.Features;

/// <summary>
/// Contador de FPS en pantalla (opcion ShowFps). Muestra tambien cuanto tiempo
/// usa este mod en cada frame, para saber si afecta al rendimiento.
/// Los valores se promedian cada medio segundo para que se puedan leer.
/// </summary>
internal static class PerformanceOverlay
{
    private const float SAMPLE_TIME = 0.5f;

    // Acumulados del periodo actual
    private static float _time;
    private static int _frames;
    private static float _worstFrame;
    private static double _modTicks;

    // Valores mostrados
    private static float _fps;
    private static float _frameMs;
    private static float _worstMs;
    private static float _modMs;

    private static bool _keyFailed;
    private static KeyCode _toggleKey = KeyCode.None;
    private static string _toggleKeyName;

    private static GUIStyle _style;
    private static GUIStyle _shadow;

    private static PWConfig Config => Main.ParkourWeapons.Config;

    /// <summary>Marca de tiempo para medir un bloque de codigo del mod</summary>
    public static long Start() => Stopwatch.GetTimestamp();

    /// <summary>Suma al tiempo del mod lo que paso desde Start()</summary>
    public static void Stop(long start) => _modTicks += Stopwatch.GetTimestamp() - start;

    /// <summary>Llamar una vez por frame</summary>
    public static void Update()
    {
        CheckToggleKey();
        if (!Config.ShowFps)
        {
            _modTicks = 0;
            return;
        }

        float dt = Time.unscaledDeltaTime;
        _time += dt;
        _frames++;
        if (dt > _worstFrame)
            _worstFrame = dt;

        if (_time < SAMPLE_TIME)
            return;

        _fps = _frames / _time;
        _frameMs = _time / _frames * 1000f;
        _worstMs = _worstFrame * 1000f;
        _modMs = (float)(_modTicks * 1000.0 / Stopwatch.Frequency / _frames);

        _time = 0;
        _frames = 0;
        _worstFrame = 0;
        _modTicks = 0;
    }

    /// <summary>Tecla para mostrar u ocultar el contador (FpsToggleKey, vacio = sin tecla)</summary>
    private static void CheckToggleKey()
    {
        if (_keyFailed || string.IsNullOrEmpty(Config.FpsToggleKey))
            return;

        if (_toggleKeyName != Config.FpsToggleKey)
        {
            _toggleKeyName = Config.FpsToggleKey;
            if (!System.Enum.TryParse(_toggleKeyName, true, out _toggleKey))
                _toggleKey = KeyCode.None;
        }
        if (_toggleKey == KeyCode.None)
            return;

        try
        {
            if (Input.GetKeyDown(_toggleKey))
                Config.ShowFps = !Config.ShowFps;
        }
        catch
        {
            // Si el juego no permite leer el teclado asi, se deja de intentar
            _keyFailed = true;
        }
    }

    /// <summary>Dibuja el contador (se llama desde OnGUI)</summary>
    public static void Draw()
    {
        if (Main.ParkourWeapons?.Config == null || !Config.ShowFps || _frames == 0 && _fps == 0)
            return;

        if (_style == null)
        {
            _style = new GUIStyle(GUI.skin.label) { fontSize = 18, richText = true };
            _shadow = new GUIStyle(_style);
            _shadow.normal.textColor = Color.black;
        }

        string color = _fps >= 55 ? "#7CFC7C" : _fps >= 30 ? "#FFD966" : "#FF6B6B";
        string text = $"<color={color}><b>{_fps:0} FPS</b></color>  {_frameMs:0.0} ms  (peor {_worstMs:0.0} ms)\n" +
                      $"Parkour Weapons: {_modMs:0.000} ms";
        string plain = $"{_fps:0} FPS  {_frameMs:0.0} ms  (peor {_worstMs:0.0} ms)\nParkour Weapons: {_modMs:0.000} ms";

        var rect = new Rect(12, 12, 520, 60);
        GUI.Label(new Rect(rect.x + 2, rect.y + 2, rect.width, rect.height), plain, _shadow);
        GUI.Label(rect, text, _style);
    }
}
