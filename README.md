# Por qué una plataforma móvil te lleva con ella

Recreación propia en Unity de cómo una plataforma móvil arrastra al personaje, con una estética inspirada en los
plataformas de Super Mario. Proyecto en desarrollo.

**Así se puede hacer, no es el código del juego.** Proyecto de divulgación sin relación con Nintendo; no incluye
ningún recurso oficial.

## Qué muestra
Cuatro formas de resolverlo y los fallos de cada una: no hacer nada, el rozamiento, colgar al personaje de la
plataforma y heredar su desplazamiento. Las capas de debug dibujan lo que no se ve: qué detecta que estás encima,
las velocidades y los rastros.

## Cómo probarlo
1. Clona el repositorio y ábrelo con Unity 6000.6.8f1.
2. Abre `Assets/_Project/Scenes/Course.unity` (recorrido) o `Lab.unity` (una plataforma para comparar) y pulsa Play.

## Controles
| Acción | Entrada |
|---|---|
| Moverse / saltar | A y D / Espacio |
| Modo: nada, rozamiento, colgado, desplazamiento heredado | F1 / F2 / F3 / F4 |
| Conservar la velocidad al saltar | J |
| Tipo de plataforma (`Lab`) | T |
| Velocidad de la plataforma | - / + |
| Repetir / cámara lenta / ocultar el texto | R / M / H |
| Capas de debug: todas / una a una | Tab / 4-7 |
| Flecha de la suma de velocidades | 8 |

## Estructura
- `Assets/_Project/Scripts`: código (Domain, Application, Presentation e Infrastructure).
- `Assets/_Project/Tests`: pruebas en EditMode.
- `Assets/_Project/Scenes`: las dos escenas.

## Licencia
MIT, consulta [LICENSE](LICENSE).
