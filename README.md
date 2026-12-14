# Realidad virtual con Unity: el castillo del mono

[![Tecnologías](https://skillicons.dev/icons?i=unity,cs)](https://skillicons.dev)

Experiencia de realidad virtual ambientada en una mazmorra medieval gobernada por animales, desarrollada en Unity.

![La mazmorra vista con el simulador de VR de Unity](docs/preview.jpg)

## Qué hace

- Escena explorable con mecánicas de movimiento en VR.
- Integración de modelos y animaciones 3D en el entorno.
- Storyboards y bocetos previos de los personajes.

## Interacciones

- **Puerta de entrada:** está cerrada hasta que el jugador acciona con el mando la palanca de al lado, y entonces sube despacio.
- **Puertas entre salas:** se abren solas al acercarse, con colliders que detectan al jugador.
- **Mono:** recorre y salta alrededor de una mesa, animado con keyframes.
- **Personaje de la entrada:** una mujer a la que los animales obligan a hacer sentadillas. Su animación sale de una captura de movimiento real, aplicada en Blender a un modelo con rigging automático.

## Bocetos

| | | |
|---|---|---|
| ![Plano de la mazmorra](docs/boceto.jpg) | ![Boceto del mono](docs/mono.jpg) | ![Boceto del cerdo](docs/cerdo.jpg) |
| Plano de la mazmorra | Mono | Cerdo |

## Contenido

| Fichero | Qué es |
|---|---|
| `Memoria VR.pdf` | Memoria: entorno, storyboards y recursos utilizados |
| `boceto.png, cerdo.png, mono.png` | Plano de la mazmorra y bocetos de los personajes |
| `docs/` | Imágenes del README: la cabecera, sacada del vídeo de la escena, y los bocetos recortados |

> Este repo recoge la memoria y los bocetos; el proyecto de Unity no está incluido.

---

Taller de Realidad Virtual en equipo, 3.º del Grado en Tecnología Digital y Multimedia (UPV). Forma parte de mi [portfolio](https://quique-such.github.io/portafolio/).
