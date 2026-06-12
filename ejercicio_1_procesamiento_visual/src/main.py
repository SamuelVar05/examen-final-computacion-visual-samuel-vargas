import cv2
import os


def main():
    # Rutas
    input_path = "data/image.jpg"
    output_dir = "resultados"

    os.makedirs(output_dir, exist_ok=True)

    # 1. Cargar imagen
    image = cv2.imread(input_path)

    if image is None:
        print(f"Error: No se pudo cargar la imagen '{input_path}'")
        return

    cv2.imwrite(
        os.path.join(output_dir, "original.png"),
        image
    )

    # 2. Escala de grises
    gray = cv2.cvtColor(
        image,
        cv2.COLOR_BGR2GRAY
    )

    cv2.imwrite(
        os.path.join(output_dir, "grises.png"),
        gray
    )

    # 3. Conversión a HSV
    hsv = cv2.cvtColor(
        image,
        cv2.COLOR_BGR2HSV
    )

    cv2.imwrite(
        os.path.join(output_dir, "hsv.png"),
        hsv
    )

    # 4. Suavizado Gaussiano
    blurred = cv2.GaussianBlur(
        gray,
        (5, 5),
        0
    )

    cv2.imwrite(
        os.path.join(output_dir, "suavizado.png"),
        blurred
    )

    # 5. Detección de bordes
    edges = cv2.Canny(
        blurred,
        100,
        200
    )

    cv2.imwrite(
        os.path.join(output_dir, "bordes.png"),
        edges
    )

    # 6. Segmentación con Otsu
    _, segmented = cv2.threshold(
        blurred,
        0,
        255,
        cv2.THRESH_BINARY + cv2.THRESH_OTSU
    )

    cv2.imwrite(
        os.path.join(output_dir, "segmentacion.png"),
        segmented
    )

    print("Procesamiento completado.")
    print(f"Resultados guardados en: {output_dir}")


if __name__ == "__main__":
    main()