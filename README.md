# Examen Final - Computación Gráfica

## Autor

**Samuel Josué Vargas Castro**  
samvargasca@unal.edu.co

---

## Descripción General

Este repositorio contiene la solución desarrollada para el Examen Final de Computación Gráfica. El examen está compuesto por dos ejercicios enfocados en diferentes áreas de la computación visual:

1. Procesamiento de Imágenes.
2. Exploración Espacial Interactiva en 3D.

Cada ejercicio fue desarrollado de forma independiente, aplicando conceptos relacionados con visión por computador, procesamiento digital de imágenes, gráficos por computador, animación e interacción.

---

## Estructura del Repositorio

```text
.
├── ejercicio1/
│   ├── README.md
│   ├── requirements.txt
│   ├── src/
│   ├── data/
│   └── results/
│
├── ejercicio2/
│   ├── README.md
│   ├── src/
│   ├── media/
│   └── build/
│
└── README.md
```

---

# Ejercicio 1 - Procesamiento de Imágenes

## Objetivo

Desarrollar una solución de procesamiento digital de imágenes utilizando técnicas clásicas de visión por computador para transformar, analizar y extraer información relevante de una imagen de entrada.

## Temas Aplicados

- Conversión de espacios de color.
- Filtrado y suavizado.
- Detección de bordes.
- Segmentación de imágenes.
- Operaciones morfológicas.
- Visualización de resultados.

## Herramientas Utilizadas

- Python
- OpenCV
- NumPy
- Matplotlib

## Resultados

Se implementó una cadena de procesamiento que permite visualizar las diferentes etapas aplicadas sobre la imagen original, facilitando el análisis del efecto de cada transformación.

Para más detalles consultar:

```text
ejercicio1/README.md
```

---

# Ejercicio 2 - Exploración Espacial Interactiva

## Objetivo

Desarrollar una escena tridimensional interactiva inspirada en una exploración lunar, integrando modelado, navegación, materiales avanzados, iluminación, animaciones e interacción con el usuario.

## Características Implementadas

- Terreno lunar generado con Unity Terrain.
- Generación procedural de cráteres.
- Skybox espacial.
- Materiales PBR.
- Cámara en tercera persona.
- Personaje controlable.
- Animaciones de caminata y baile.
- Interacción mediante teclado.
- Navegación libre sobre el entorno.

## Herramientas Utilizadas

- Unity 6
- C#
- Unity Input System
- Animator Controller
- Character Controller
- Mixamo
- Materiales PBR

## Resultados

Se construyó una experiencia interactiva de exploración lunar donde el usuario puede recorrer el entorno, observar los cráteres generados y visualizar animaciones del personaje.

Para más detalles consultar:

```text
ejercicio2/README.md
```

---

# Tecnologías Utilizadas

| Tecnología | Uso |
|------------|-----|
| Python | Procesamiento de imágenes |
| OpenCV | Visión por computador |
| NumPy | Manipulación numérica |
| Matplotlib | Visualización |
| Unity 6 | Desarrollo 3D |
| C# | Programación de la escena |
| Mixamo | Modelos y animaciones |
| Git | Control de versiones |

---

# Ejecución de los Proyectos

## Ejercicio 1

Ingresar al directorio correspondiente:

```bash
cd ejercicio_1_procesamiento_visual
```

Crear entorno virtual:

```bash
python -m venv .venv
```

Activar entorno virtual:

### Windows

```bash
.venv\Scripts\activate
```

### Linux / macOS

```bash
source .venv/bin/activate
```

Instalar dependencias:

```bash
pip install -r requirements.txt
```

Ejecutar:

```bash
python src/main.py
```

---

## Ejercicio 2

1. Abrir el proyecto en Unity 6.
2. Cargar la escena principal.
3. Presionar **Play**.
4. Utilizar las teclas **WASD** para desplazarse.
5. Utilizar **Espacio** para saltar.
6. Utilizar la tecla **B** para ejecutar la animación de baile.

---

# Uso de Inteligencia Artificial

Durante el desarrollo de ambos ejercicios se utilizaron herramientas de inteligencia artificial como apoyo para:

- Resolución de problemas técnicos.
- Depuración de errores.
- Diseño de soluciones.
- Configuración de Unity.
- Generación de documentación técnica.

Todas las soluciones propuestas fueron revisadas y verificadas manualmente antes de ser incorporadas a los proyectos.

---

# Verificación Manual

## Ejercicio 1

- Correcta carga de imágenes.
- Funcionamiento de filtros.
- Detección de bordes.
- Segmentación de objetos.
- Visualización de resultados.

## Ejercicio 2

- Movimiento del personaje.
- Funcionamiento de la cámara.
- Aplicación de materiales.
- Iluminación de la escena.
- Reproducción de animaciones.
- Interacción mediante teclado.
- Navegación sobre el terreno.
- Generación procedural de cráteres.

---

# Evidencias

Las evidencias de funcionamiento se encuentran dentro de los directorios correspondientes a cada ejercicio e incluyen:

- Capturas de pantalla.
- GIFs demostrativos.
- Videos de ejecución.
- Resultados generados por los programas.

---

# Conclusiones

La realización de este examen permitió aplicar de manera práctica conceptos fundamentales de procesamiento digital de imágenes y gráficos por computador. A través de ambos ejercicios se integraron técnicas de análisis visual, modelado tridimensional, animación e interacción, consolidando los conocimientos adquiridos durante el curso y demostrando la capacidad de desarrollar soluciones funcionales utilizando herramientas modernas de computación gráfica.
