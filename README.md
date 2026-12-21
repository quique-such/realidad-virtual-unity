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

## El proyecto de Unity

En `BasicVR/` está la parte propia del proyecto: la escena, los scripts, las animaciones y la configuración. Los modelos 3D son de terceros y sus licencias no permiten publicarlos aquí, así que **la escena no se ve completa hasta que los añades**.

1. Clona el repo y, antes de abrir Unity, coloca estos modelos con el mismo nombre que su fichero `.meta`:

   | Modelo | Dónde va |
   |---|---|
   | [Mono](https://free3d.com/3d-model/spider-monkey-v1--803509.html) | `Assets/Spider_Monkey_v1_L2…/` |
   | [Cerdo](https://www.cgtrader.com/products/pig-animal-9b5f7462-2c91-4cdc-b38d-0fbaf84c9f3d) | `Assets/Scenes/`, y sus texturas en `Assets/Textures/` |
   | [Llama](https://www.cgtrader.com/free-3d-models/animals/mammal/llama-5be9695a-6a82-4697-bf74-c1bae875dbe8) | `Assets/`, y sus texturas en `Assets/Textures/` |

2. Abre `BasicVR/` con Unity 2022.3 (se hizo con la 2022.3.5f1).
3. Importa la mazmorra desde la Asset Store: [GameDev Polygon Kit – Dark Dungeon (Free Edition)](https://assetstore.unity.com/packages/3d/environments/dungeons/gamedev-polygon-kit-dark-dungeon-free-edition-308144).
4. Abre la escena `Assets/Demo Scene/El castillo del mono.unity`. Sin gafas, se maneja con el simulador de XR Interaction Toolkit.

El personaje de la entrada (`concha.fbx`) tampoco está incluido.

| Script | Qué hace |
|---|---|
| `scripts/palanca.cs` | Al accionar la palanca con el mando, abre la puerta de entrada |
| `scripts/puertascript.cs` | Sube la puerta de entrada poco a poco |
| `DoorProximityTrigger.cs`, `scripts/proximidad.cs` | Abren las puertas entre salas cuando se acerca el jugador |

## Contenido

| Fichero | Qué es |
|---|---|
| `BasicVR/` | Proyecto de Unity, sin los modelos de terceros |
| `Memoria VR.pdf` | Memoria: entorno, storyboards y recursos utilizados |
| `boceto.png, cerdo.png, mono.png` | Plano de la mazmorra y bocetos de los personajes |
| `docs/` | Imágenes del README: la cabecera, sacada del vídeo de la escena, y los bocetos recortados |

---

Taller de Realidad Virtual en equipo, 3.º del Grado en Tecnología Digital y Multimedia (UPV). Forma parte de mi [portfolio](https://quique-such.github.io/portafolio/).
