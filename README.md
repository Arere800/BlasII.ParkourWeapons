# Parkour Weapons (Blasphemous 2)

Mejoras de movimiento para las armas de Blasphemous 2.

| Arma | Cambio |
|---|---|
| Sarmiento y Centella | Pogos ilimitados en el aire; cada pogo que acierta recarga el doble salto y el dash aereo |
| Ruego al Alba | El ataque en caida se cancela con el boton de curarse (recarga doble salto y dash) y se puede dirigir hacia los lados mientras cae |
| Embrujo | Enganche a enemigos lejanos: te jala hasta ellos, con invulnerabilidad y sin dano por contacto |

## Requisitos
- MelonLoader (instalado con el Blasphemous Mod Installer)
- Modding API

## Configuracion
Al abrir el juego por primera vez se crea `Modding\config\Parkour Weapons.cfg`.
Ahi se puede activar o desactivar cada funcion y cambiar distancias y tiempos.

## Compilar
1. Instalar el .NET SDK 8 (https://dotnet.microsoft.com/download).
2. En esta carpeta, ejecutar:
   ```
   dotnet build -c Release
   ```
3. El archivo `ParkourWeapons.dll` se copia solo a
   `Blasphemous 2\Modding\plugins`.
