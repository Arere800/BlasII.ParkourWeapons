namespace BlasII.ParkourWeapons;

/// <summary>
/// Opciones del mod. Se guardan en Modding\config\Parkour Weapons.cfg
/// </summary>
public class PWConfig
{
    // ---------- Sarmiento y Centella (estoque) ----------

    /// <summary>Permite mas pogos seguidos en el aire</summary>
    public bool RapierExtraPogos { get; set; } = true;

    /// <summary>Cuantos pogos seguidos se permiten (el juego trae 2)</summary>
    public int RapierMaxPogos { get; set; } = 999;

    /// <summary>Cada pogo que acierta recarga el doble salto y el dash aereo</summary>
    public bool RapierPogoRefreshesMovement { get; set; } = true;

    /// <summary>El rebote del pogo tiene siempre la fuerza maxima (no importa la velocidad de caida)</summary>
    public bool RapierConstantPogoForce { get; set; } = true;

    /// <summary>La Cruz de Plata ya no da impulso hacia arriba ni cuenta como pogo</summary>
    public bool RapierAirCrossNoImpulse { get; set; } = true;

    // ---------- Ruego al Alba ----------

    /// <summary>Permite cancelar el ataque en caida (y la picada larga) con un boton</summary>
    public bool BladePlungeCancel { get; set; } = true;

    /// <summary>Boton para cancelar: Flask (curarse), Jump, Dash, Attack, Prayer, WeaponArt...</summary>
    public string BladePlungeCancelButton { get; set; } = "Flask";

    /// <summary>Velocidad de caida a partir de la cual se considera picada (para la fase larga)</summary>
    public float BladePlungeFastFallSpeed { get; set; } = 20f;

    /// <summary>Al cancelar la picada se recargan el doble salto y el dash aereo</summary>
    public bool BladePlungeCancelRefreshesMovement { get; set; } = true;

    /// <summary>Permite dirigir la picada hacia los lados con el movimiento horizontal</summary>
    public bool BladePlungeSteer { get; set; } = true;

    /// <summary>Velocidad lateral al dirigir la picada</summary>
    public float BladePlungeSteerSpeed { get; set; } = 6f;

    // ---------- Embrujo (latigo) ----------

    /// <summary>Embrujo puede engancharse a enemigos lejanos y jalar al personaje</summary>
    public bool WhipEnemyGrapple { get; set; } = true;

    /// <summary>Hasta esta distancia se usa el agarre con ataque original</summary>
    public float WhipAttackRange { get; set; } = 6f;

    /// <summary>Alcance maximo del enganche (tambien afecta a los puntos normales)</summary>
    public float WhipGrappleRange { get; set; } = 9f;

    /// <summary>Distancia horizontal a la que el tiron se detiene antes del enemigo</summary>
    public float WhipStopDistance { get; set; } = 1.5f;

    /// <summary>Segundos que se espera antes de forzar la animacion de caida si se atasca</summary>
    public float WhipStuckAnimTime { get; set; } = 0.1f;

    /// <summary>Segundos extra de invulnerabilidad y sin dano por contacto despues de terminar el tiron</summary>
    public float WhipContactProtectionExtra { get; set; } = 0.23f;

    // ---------- Rendimiento ----------

    /// <summary>Muestra los FPS y el tiempo que usa el mod en cada frame (arriba a la izquierda)</summary>
    public bool ShowFps { get; set; } = false;

    /// <summary>Tecla para mostrar u ocultar los FPS (nombre de tecla de Unity, por ejemplo F10). Vacio = sin tecla</summary>
    public string FpsToggleKey { get; set; } = "F10";

    // ---------- Depuracion ----------

    /// <summary>Escribe en el log de MelonLoader lo que va haciendo el mod</summary>
    public bool DebugLog { get; set; } = false;
}
