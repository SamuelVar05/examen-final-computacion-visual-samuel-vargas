# Ejercicio 2 - Exploración Espacial Interactiva en Unity

## Autor

Samuel Josué Vargas Castro - samvargasca@unal.edu.co

## Descripción

Este ejercicio consiste en la creación de una escena 3D interactiva inspirada en una exploración lunar. El usuario controla un astronauta en tercera persona que puede desplazarse por una superficie simulando el terreno de la Luna, observar el entorno mediante una cámara interactiva, realizar acciones como caminar, saltar y bailar, e interactuar con elementos de la escena.

---

## ¿Qué problema o propósito aborda el ejercicio?

El objetivo de este ejercicio es aplicar conceptos fundamentales de gráficos por computador y desarrollo de entornos tridimensionales interactivos, incluyendo:

- Modelado y organización jerárquica de objetos.
- Aplicación de transformaciones geométricas.
- Configuración de cámaras en tercera persona.
- Uso de materiales PBR.
- Implementación de iluminación realista.
- Integración de animaciones.
- Desarrollo de mecanismos de interacción con el usuario.

La temática elegida fue una exploración lunar debido a que permite integrar de forma natural todos los elementos solicitados en el enunciado.

---

## Herramientas, librerías y motores utilizados

- Unity 6
- C#
- Unity Input System
- Character Controller de Unity
- Animator Controller de Unity
- Materiales PBR
- Modelo 3D de astronauta obtenido desde Mixamo
- Animaciones obtenidas desde Mixamo
- Texturas PBR para la superficie lunar
- Skybox espacial para ambientación del entorno

---

## Estructura de la escena

La escena está compuesta por:

- Terreno lunar generado mediante un Terrain de Unity.
- Cráteres de distintos tamaños distribuidos sobre la superficie.
- Skybox espacial con estrellas.
- Iluminación direccional simulando la luz solar.
- Personaje principal (astronauta).
- Cámara en tercera persona.
- Elementos interactivos presentes en la superficie.

Ejemplo de jerarquía utilizada:

```text
Astronaut
├── CameraPivot
│   └── Main Camera
└── AstronautModel
```

### Generación procedural de cráteres

La superficie lunar fue generada utilizando un Terrain de Unity modificado mediante scripting. Se implementó un algoritmo que genera cráteres de manera procedural seleccionando posiciones aleatorias sobre el terreno y aplicando deformaciones circulares de distintos radios y profundidades.

Esto permitió obtener una distribución más natural de los cráteres, evitando la colocación manual de cada uno de ellos y mejorando el realismo de la superficie lunar.

```csharp
using UnityEngine;

[RequireComponent(typeof(Terrain))]
public class MoonTerrainGenerator : MonoBehaviour
{
    [Header("Terreno")]
    public int terrainSize = 500;
    public int heightmapResolution = 513;

    [Header("Ruido base")]
    public float noiseScale = 0.02f;
    public float noiseStrength = 0.01f;

    [Header("Cr�teres")]
    public int craterCount = 150;
    public int minCraterRadius = 2;
    public int maxCraterRadius = 25;
    public float minDepth = 0.005f;
    public float maxDepth = 0.03f;
    public float rimHeight = 0.005f;

    private Terrain terrain;
    private TerrainData terrainData;

    private void Start()
    {
        terrain = GetComponent<Terrain>();
        terrainData = terrain.terrainData;

        ConfigureTerrain();
        GenerateMoonSurface();
    }

    private void ConfigureTerrain()
    {
        terrainData.heightmapResolution = heightmapResolution;
        terrainData.size = new Vector3(
            terrainSize,
            100,
            terrainSize
        );
    }

    private void GenerateMoonSurface()
    {
        int resolution = terrainData.heightmapResolution;

        float[,] heights = new float[
            resolution,
            resolution
        ];

        GenerateBaseNoise(heights, resolution);

        for (int i = 0; i < craterCount; i++)
        {
            CreateCrater(
                heights,
                resolution
            );
        }

        terrainData.SetHeights(
            0,
            0,
            heights
        );
    }

    private void GenerateBaseNoise(
        float[,] heights,
        int resolution
    )
    {
        for (int y = 0; y < resolution; y++)
        {
            for (int x = 0; x < resolution; x++)
            {
                float nx = x * noiseScale;
                float ny = y * noiseScale;

                heights[y, x] =
                    Mathf.PerlinNoise(nx, ny)
                    * noiseStrength;
            }
        }
    }

    private void CreateCrater(
        float[,] heights,
        int resolution
    )
    {
        int centerX = Random.Range(
            maxCraterRadius,
            resolution - maxCraterRadius
        );

        int centerY = Random.Range(
            maxCraterRadius,
            resolution - maxCraterRadius
        );

        int radius = Random.Range(
            minCraterRadius,
            maxCraterRadius
        );

        float depth = Random.Range(
            minDepth,
            maxDepth
        );

        int outerRadius = Mathf.RoundToInt(
            radius * 1.25f
        );

        for (int y = centerY - outerRadius;
             y <= centerY + outerRadius;
             y++)
        {
            for (int x = centerX - outerRadius;
                 x <= centerX + outerRadius;
                 x++)
            {
                if (
                    x < 0 ||
                    x >= resolution ||
                    y < 0 ||
                    y >= resolution
                )
                {
                    continue;
                }

                float distance = Vector2.Distance(
                    new Vector2(x, y),
                    new Vector2(centerX, centerY)
                );

                if (distance < radius)
                {
                    float t = distance / radius;

                    float depression =
                        Mathf.Cos(
                            t * Mathf.PI * 0.5f
                        );

                    heights[y, x] -=
                        depression * depth;
                }
                else if (distance < outerRadius)
                {
                    float t =
                        (distance - radius)
                        /
                        (outerRadius - radius);

                    float rim =
                        Mathf.Cos(
                            t * Mathf.PI * 0.5f
                        );

                    heights[y, x] +=
                        rim * rimHeight;
                }
            }
        }
    }
}
```

---

## Transformaciones aplicadas

Durante el desarrollo se utilizaron:

### Traslación

- Movimiento del astronauta sobre la superficie lunar mediante teclado.

### Rotación

- Orientación automática del personaje según la dirección de desplazamiento.
- Ajustes de cámara para visualizar correctamente el entorno.

### Escala

- Ajuste de tamaño del astronauta importado.
- Escalado de elementos del terreno y objetos decorativos.

---

## Materiales e iluminación

Para representar la superficie lunar se utilizaron materiales PBR que incluyen:

- Albedo (Color Base)
- Normal Map
- Roughness / Smoothness

La iluminación se implementó mediante una Directional Light que simula la iluminación solar en el espacio, generando sombras visibles en los cráteres y resaltando el relieve del terreno.

---

## Cámara interactiva

Se implementó una cámara en tercera persona asociada al personaje principal mediante un objeto pivote.

La cámara permite:

- Seguir al astronauta durante la exploración.
- Mantener una perspectiva adecuada del entorno.
- Facilitar la observación de los cráteres y demás elementos de la escena.

---

## Animaciones implementadas

El astronauta incorpora las siguientes animaciones:

- Caminata (Walk)
- Baile (Dance)

Las animaciones fueron gestionadas mediante un Animator Controller y transiciones entre estados.

---

## Interacción del usuario

Se implementaron las siguientes interacciones:

| Tecla | Acción |
|--------|--------|
| W | Avanzar |
| S | Retroceder |
| A | Desplazarse a la izquierda |
| D | Desplazarse a la derecha |
| Espacio | Saltar |
| B | Ejecutar animación de baile |

Además, el personaje puede interactuar con elementos presentes en la superficie lunar.

---

## ¿Cómo se ejecuta la solución?

1. Abrir el proyecto en Unity.
2. Cargar la escena principal.
3. Presionar el botón **Play**.
4. Utilizar las teclas **WASD** para desplazarse.
5. Utilizar **Espacio** para saltar.
6. Utilizar la tecla **B** para ejecutar la animación de baile.

---

## Resultados obtenidos

Se obtuvo una escena 3D funcional que permite:

- Explorar una superficie lunar.
- Navegar mediante una cámara en tercera persona.
- Observar un entorno ambientado con iluminación espacial.
- Utilizar animaciones integradas al personaje.
- Interactuar con elementos de la escena.
- Demostrar el uso combinado de geometría, materiales, iluminación y animación en Unity.

---

## Dificultades encontradas y soluciones aplicadas

### Integración del modelo 3D

El modelo del astronauta importado desde Mixamo presentaba diferencias entre el origen del modelo y la posición esperada por el controlador del personaje.

**Solución:** se ajustó la posición local del modelo respecto al objeto padre hasta alinear correctamente los pies con el Character Controller.

### Sistema de entrada

Inicialmente se produjo un conflicto entre el sistema Input Manager clásico y el nuevo Input System de Unity.

**Solución:** se modificó el controlador para utilizar exclusivamente Unity Input System.

### Configuración de animaciones

Las animaciones importadas no se reproducían correctamente debido a la configuración del Animator Controller y la asignación de clips.

**Solución:** se configuraron los modelos como Humanoid y se asociaron correctamente los clips de animación a los estados correspondientes.

### Materiales del terreno

La aplicación de materiales PBR sobre el Terrain requirió adaptar las texturas importadas a Terrain Layers.

**Solución:** se crearon Terrain Layers específicas utilizando las texturas de albedo y mapas normales disponibles.

---

## Prompts de IA utilizados

Durante el desarrollo se utilizaron herramientas de inteligencia artificial como apoyo para:

- Resolución de errores de configuración en Unity.
- Implementación del controlador en tercera persona.
- Configuración de animaciones mediante Animator Controller.
- Aplicación de materiales PBR.
- Generación de documentación técnica.

Todos los resultados generados fueron revisados y adaptados manualmente antes de ser incorporados al proyecto.

---

## Verificación manual realizada por el estudiante

Se verificaron manualmente los siguientes aspectos:

- Movimiento del astronauta.
- Rotación del personaje.
- Funcionamiento del salto.
- Correcta reproducción de animaciones.
- Seguimiento de la cámara.
- Aplicación de materiales PBR.
- Funcionamiento de la iluminación.
- Interacción mediante teclado.
- Colisiones con el terreno.
- Navegación por los cráteres generados.

---

## Evidencia de funcionamiento

Como evidencia principal se adjunta un video corto (o GIF) donde se muestra:

- La escena 3D construida.
- La navegación mediante la cámara.
- El desplazamiento del astronauta.
- Las animaciones implementadas.
- Las interacciones del usuario.
- La interacción entre los elementos presentes en la escena.
- El funcionamiento general del entorno de exploración lunar.

## Capturas de pantalla

### Vista general de la escena

![Vista general](./media/environment.jpg)

### Exploración lunar

Se adjunta el video del astronauta explorando en:

`./media/demo.mp4`

## Video demostrativo

Enlace a almacenamiento externo debido a tamaño:

https://drive.google.com/file/d/152MZENlZDMYm344PipDv8EUyigVBFU42/view?usp=sharing


### Animaciones del personaje

![Animaciones](./media/surface.jpg)