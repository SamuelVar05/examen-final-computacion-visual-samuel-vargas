# Procesamiento Visual e IA

## Autor

Samuel Josué Vargas Castro - samvargasca@unal.edu.co

## Descripción

Este proyecto implementa una tubería básica de procesamiento de imágenes utilizando OpenCV en Python. El objetivo es aplicar una secuencia de transformaciones visuales sobre una imagen de entrada y generar resultados intermedios y finales que permitan comparar el efecto de cada etapa del procesamiento.

Las operaciones realizadas son:

1. Carga de una imagen.
2. Conversión a escala de grises.
3. Conversión al espacio de color HSV.
4. Aplicación de suavizado mediante filtro Gaussiano.
5. Detección de bordes mediante el algoritmo Canny.
6. Segmentación de la imagen utilizando umbralización automática de Otsu.
7. Almacenamiento de todos los resultados generados.

---

## Herramientas utilizadas

- Python 3.10+
- OpenCV
- NumPy

---

## Estructura del proyecto

```text
ejercicio_1_procesamiento_visual/
├── data/
│   └── imagen.jpg
├── resultados/
│   ├── original.png
│   ├── grises.png
│   ├── hsv.png
│   ├── suavizado.png
│   ├── bordes.png
│   └── segmentacion.png
├── src/
│   └── main.py
├── requirements.txt
└── README.md
```

---

## Creación del entorno virtual

### Windows

```bash
python -m venv venv
venv\Scripts\activate
```

### Linux / macOS

```bash
python3 -m venv venv
source venv/bin/activate
```

---

## Instalación de dependencias

Con el entorno virtual activado:

```bash
pip install -r requirements.txt
```

Contenido del archivo `requirements.txt`:

```text
opencv-python
numpy
```

---

## Ejecución

Desde la raíz del proyecto:

```bash
python src/main.py
```

Al finalizar, las imágenes procesadas serán almacenadas automáticamente dentro de la carpeta `resultados`.

---

## Descripción del procesamiento

### 1. Imagen original

Se carga la imagen de entrada utilizando OpenCV.

### 2. Escala de grises

La imagen se convierte a una representación monocromática para simplificar etapas posteriores de análisis.

### 3. Espacio de color HSV

Se genera una segunda representación de color utilizando el espacio HSV (Hue, Saturation, Value), ampliamente utilizado en tareas de segmentación y análisis de color.

### 4. Suavizado Gaussiano

Se aplica un filtro Gaussiano con kernel de tamaño 5×5 para reducir ruido y pequeñas variaciones de intensidad.

### 5. Detección de bordes

Se utiliza el detector de bordes Canny con umbrales de 100 y 200 para identificar contornos relevantes dentro de la imagen.

### 6. Segmentación

Se emplea el método de Otsu para calcular automáticamente un umbral óptimo que permita separar regiones de interés del fondo.

---

## Parámetros utilizados

| Operación | Parámetros |
|------------|------------|
| Gaussian Blur | Kernel (5,5), Sigma = 0 |
| Canny | Threshold1 = 100, Threshold2 = 200 |
| Segmentación | Otsu Threshold |

---

## Resultados obtenidos

### Imagen original

![Original](resultados/original.png)

### Escala de grises

![Grises](resultados/grises.png)

### Espacio HSV

![HSV](resultados/hsv.png)

### Suavizado

![Suavizado](resultados/suavizado.png)

### Detección de bordes

![Bordes](resultados/bordes.png)

### Segmentación

![Segmentación](resultados/segmentacion.png)

---

## Dificultades encontradas

La principal dificultad consistió en seleccionar parámetros adecuados para la detección de bordes y la segmentación, ya que estos pueden variar dependiendo de las características de la imagen de entrada. Para mitigarlo se emplearon valores estándar para Canny y el método automático de Otsu para la segmentación.

---

## Verificación realizada

Se verificó manualmente cada imagen generada para asegurar que las transformaciones aplicadas correspondieran correctamente a la etapa de procesamiento descrita.

---

## Uso de IA

Se utilizó asistencia basada en inteligencia artificial para apoyar la documentación del proyecto y discutir alternativas de implementación. Todo el código generado fue revisado, ejecutado y validado manualmente antes de su entrega.