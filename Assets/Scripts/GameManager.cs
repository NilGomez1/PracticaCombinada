using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// Script 1/5: Gestor Global Persistente (DontDestroyOnLoad) e Interfaz Moderna Unificada.
/// - Cuando esPanelInterfaz == false: actúa como singleton persistente (flujo global, vidas, puntuación,
///   checkpoints, mejoras, carga de escenas, Time.timeScale = 1f y protección de cámara Display 1).
/// - Cuando esPanelInterfaz == true: estiliza y controla de forma responsiva el HUD de la escena activa
///   (Menú Principal, corazones y barra de vida del jugador, barra suave del Boss con contador numérico,
///   marcador de puntos, barra visual de batería del mando, Game Over y Victoria) sin NullReferenceException.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }
    public static GameManager UIActual { get; private set; }

    [Header("Modo del Componente")]
    [Tooltip("Activar solo en Canvas de UI (Menú, HUD). Desactivar en el GameManager global persistente.")]
    [SerializeField] private bool esPanelInterfaz = false;

    [Header("Configuración de Partida (Global)")]
    [SerializeField] private int vidasIniciales = 3;
    [SerializeField] private int vidas = 3;
    [SerializeField] private int puntuacion = 0;

    [Header("Checkpoints y Progreso de Fase")]
    [SerializeField] private Vector3 ultimoCheckpoint = Vector3.zero;
    [SerializeField] private bool tieneCheckpoint = false;
    [SerializeField] private int oleadaAlcanzada = 1;

    [Header("Estadísticas de Sesión")]
    [SerializeField] private int enemigosDerrotados = 0;
    [SerializeField] private int monedasRecogidas = 0;
    [SerializeField] private int pilasRecogidas = 0;

    [Header("Mejoras Permanentes")]
    [SerializeField] private int puntosDisponibles = 0;
    [SerializeField] private int nivelVidaExtra = 0;
    [SerializeField] private int nivelDanioExtra = 0;
    [SerializeField] private int nivelCadenciaExtra = 0;
    [SerializeField] private int nivelDropExtra = 0;

    [Header("UI - Menú Principal")]
    [SerializeField] private Button botonJugar;
    [SerializeField] private Button botonSalir;

    [Header("UI - Fase 1 (Espacial)")]
    [SerializeField] private GameObject panelHUDEspacial;
    [SerializeField] private Text textoPuntuacionEspacial;
    [SerializeField] private Text textoVidasEspacial;
    [SerializeField] private Text textoHitosEspacial;
    [SerializeField] private Text textoEstadoMejorasEspacial;
    [SerializeField] private Image barraVidaNave;

    [Header("UI - Barra de Vida del Boss")]
    [SerializeField] private GameObject panelVidaBoss;
    [SerializeField] private Slider sliderVidaBoss;
    [SerializeField] private Image imagenRellenoBoss;
    [SerializeField] private Text textoNombreBoss;
    [SerializeField] private Text textoFaseBoss;
    [SerializeField] private Text textoVidaNumericaBoss;

    [Header("UI - Fase 2 (Sofá / Mando)")]
    [SerializeField] private GameObject panelHUDSofa;
    [SerializeField] private Text textoVidasSofa;
    [SerializeField] private Image rellenoBateriaSofa;
    [SerializeField] private Text textoBateriaSofa;
    [SerializeField] private Text textoAvisoSinBateria;
    [SerializeField] private Text textoPuntosSofa;
    [SerializeField] private Text textoPilasSofa;
    [SerializeField] private Text textoMonedasSofa;

    [Header("UI - Game Over")]
    [SerializeField] private GameObject panelGameOver;
    [SerializeField] private Text textoPuntosGameOver;
    [SerializeField] private Text textoOleadaGameOver;
    [SerializeField] private Button botonReintentar;
    [SerializeField] private Button botonMenuGameOver;

    [Header("UI - Victoria")]
    [SerializeField] private GameObject panelVictoria;
    [SerializeField] private Text textoPuntosVictoria;
    [SerializeField] private Button botonJugarDeNuevoVictoria;
    [SerializeField] private Button botonMenuVictoria;

    [Header("UI - Secuencia de Introducción (Intro1 -> Intro2 -> Intro3)")]
    [SerializeField] private Sprite[] diapositivasIntro;

    [Header("UI - Transición Post-Boss (Intro5 -> Intro4 -> Intro6 -> Vídeo)")]
    [SerializeField] private Sprite[] diapositivasTransicionBoss;
    [SerializeField] private VideoClip videoTransicionBoss;
    [SerializeField] private Sprite[] framesVideoTransicion;
    [SerializeField] [Range(6f, 60f)] private float fpsVideoTransicion = 16f;

    [Header("UI - Secuencia Final tras Fase 2 (final8 -> Pantalla Final)")]
    [SerializeField] private VideoClip videoFinalVictoria;
    [SerializeField] private Sprite[] framesFinal8;
    [SerializeField] [Range(6f, 60f)] private float fpsFinal8 = 16f;
    [SerializeField] private Sprite imagenFinal9;

    [Header("Audio - Música de Fondo Persistente")]
    [SerializeField] private AudioClip musicaGeneral;
    [SerializeField] private AudioClip musicaMenu;
    [SerializeField] private AudioClip musicaFaseEspacial;
    [SerializeField] private AudioClip musicaFasePlataformas;
    [SerializeField] [Range(0f, 1f)] private float volumenMusica = 0.32f;
    [SerializeField] private bool usarMusicaProceduralSiFaltaClip = true;

    public const int NIVEL_MAXIMO_MEJORAS = 5;

    public int Vidas => vidas;
    public int VidasIniciales => vidasIniciales;
    public int Puntuacion => puntuacion;
    public int PuntosDisponibles => puntosDisponibles;
    public int OleadaAlcanzada => oleadaAlcanzada;
    public int EnemigosDerrotados => enemigosDerrotados;
    public int MonedasRecogidas => monedasRecogidas;
    public int PilasRecogidas => pilasRecogidas;
    public bool TieneCheckpoint => tieneCheckpoint;
    public Vector3 UltimoCheckpoint => ultimoCheckpoint;

    public int BonusVidaPermanente => nivelVidaExtra;
    public int BonusDanioPermanente => nivelDanioExtra;
    public float ReduccionCadenciaPermanente => nivelCadenciaExtra * 0.02f;
    public float BonusVelocidadPermanente => nivelCadenciaExtra * 0.8f;
    public float BonusProbabilidadDrop => nivelDropExtra * 0.05f;

    public System.Action<int> OnVidasCambiadas;
    public System.Action<int> OnPuntuacionCambiada;

    private bool cargandoEscena = false;
    private float temporizadorAvisoBateria = 0f;
    private float temporizadorBannerEspacial = 0f;
    private AudioSource musicaSource;
    private AudioClip clipMusicaProcedural;

    // Estado de mejoras del loro durante la partida activa (se reinicia en nueva partida / reintento / menú)
    private int stacksCadenciaPartida = 0;
    private float bonoCadenciaPartida = 0f;
    private int stacksEscudoPartida = 0;

    public int StacksCadenciaPartida => stacksCadenciaPartida;
    public float BonoCadenciaPartida => bonoCadenciaPartida;
    public int StacksEscudoPartida => stacksEscudoPartida;

    // Estado de las secuencias narrativas (Intro1..3 al jugar y Intro4..6 + Vídeo tras el Boss)
    private static readonly string[] RutasIntroOrdenadas = { "Intro/Intro1", "Intro/Intro2", "Intro/Intro3" };
    private static readonly string[][] RutasPostBossOrdenadas =
    {
        new[] { "Intro/Intro5_2", "Intro/Intro5" },
        new[] { "Intro/Intro4_2", "Intro/Intro4" },
        new[] { "Intro/Intro6_2", "Intro/Intro6" }
    };
    private Sprite[] spritesIntroActivos;
    private Sprite[] framesVideoActivos;
    private float fpsVideoActivo = 16f;
    private GameObject panelIntroHistoria;
    private Image imagenDiapositivaIntro;
    private RawImage rawImageVideoTransicion;
    private AspectRatioFitter aspectFitterVideo;
    private GameObject botonSiguienteIntroObj;
    private Text textoContadorIntro;
    private Text textoBotonSiguienteIntro;
    private VideoPlayer videoPlayerTransicion;
    private AudioSource audioSourceVideoTransicion;
    private RenderTexture renderTextureVideo;
    private bool introActiva = false;
    private bool modoTransicionPostBoss = false;
    private bool modoFinalVictoria = false;
    private bool reproduciendoVideoTransicion = false;
    private bool reproduciendoFramesVideo = false;
    private int indiceIntroActual = 0;
    private int indiceFrameVideoActual = 0;
    private int puntosVictoriaPendientes = 0;
    private float temporizadorFrameVideo = 0f;
    private float cooldownInputIntro = 0f;
    private float alphaFadeIntro = 1f;

    // Suavizado de barras de UI y feedback de daño en barra del Boss
    private Image imagenRellenoDanioBoss;
    private Image fondoPanelBoss;
    private Color colorFondoPanelBossBase = new Color(0.08f, 0.05f, 0.10f, 0.86f);
    private float fillBossActual = 1f;
    private float fillBossDanioTrail = 1f;
    private float esperaTrailBoss = 0f;
    private float flashBarraBossTimer = 0f;
    private float pulsoBarraBoss = 1f;
    private float fillNaveActual = 1f;
    private float fillNaveObjetivo = 1f;
    private float fillBateriaActual = 1f;
    private float fillBateriaObjetivo = 1f;

    private static Sprite spriteBlancoUI;

    #region Arranque Seguro y Protección de Cámara 2D

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void RegistrarProteccionGlobal()
    {
        SceneManager.sceneLoaded -= OnEscenaCargadaGlobal;
        SceneManager.sceneLoaded += OnEscenaCargadaGlobal;
        Time.timeScale = 1f;
        AsegurarInstancia();
        AsegurarCamaraDisplay1();
        AsegurarEventSystem();
    }

    private static void OnEscenaCargadaGlobal(Scene escena, LoadSceneMode modo)
    {
        Time.timeScale = 1f;
        AsegurarInstancia();
        if (Instancia != null)
        {
            Instancia.cargandoEscena = false;
            Instancia.ActualizarMusicaPorEscena(escena.name);
        }
        AsegurarCamaraDisplay1();
        AsegurarEventSystem();
    }

    public static void AsegurarEventSystem()
    {
        EventSystem[] todos = Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include);
        EventSystem principal = null;
        for (int i = 0; i < todos.Length; i++)
        {
            if (todos[i] == null) continue;
            if (principal == null)
            {
                principal = todos[i];
                if (!principal.gameObject.activeSelf) principal.gameObject.SetActive(true);
                principal.enabled = true;
            }
            else
            {
                Object.Destroy(todos[i].gameObject);
            }
        }

        if (principal == null)
        {
            GameObject esObj = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            principal = esObj.GetComponent<EventSystem>();
        }

        var legacyModule = principal.GetComponent<StandaloneInputModule>();
        if (legacyModule != null) Object.Destroy(legacyModule);

        var uiModule = principal.GetComponent<InputSystemUIInputModule>();
        if (uiModule == null) uiModule = principal.gameObject.AddComponent<InputSystemUIInputModule>();
        uiModule.enabled = true;
    }

    public static void AsegurarInstancia()
    {
        if (Instancia != null) return;
        GameManager[] todos = Object.FindObjectsByType<GameManager>(FindObjectsInactive.Include);
        for (int i = 0; i < todos.Length; i++)
        {
            if (todos[i] != null && !todos[i].esPanelInterfaz)
            {
                if (!todos[i].gameObject.activeSelf) todos[i].gameObject.SetActive(true);
                Instancia = todos[i];
                return;
            }
        }
        GameObject gmObj = new GameObject("GameManager");
        gmObj.AddComponent<GameManager>();
    }

    public static void AsegurarCamaraDisplay1()
    {
        Camera cam = Camera.main;
        if (cam == null) cam = Object.FindAnyObjectByType<Camera>(FindObjectsInactive.Include);

        if (cam == null)
        {
            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            camObj.transform.position = new Vector3(0f, 0f, -10f);
            cam = camObj.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.12f, 0.14f, 0.22f, 1f);
        }

        if (!cam.gameObject.activeSelf) cam.gameObject.SetActive(true);
        cam.enabled = true;
        if (!cam.CompareTag("MainCamera")) cam.tag = "MainCamera";
        cam.targetDisplay = 0;
        if (cam.targetTexture != null) cam.targetTexture = null;
        if (cam.cullingMask == 0) cam.cullingMask = ~0;
        cam.orthographic = true;

        Vector3 pos = cam.transform.position;
        if (pos.z > -1f) { pos.z = -10f; cam.transform.position = pos; }

        AudioListener listenerPrincipal = cam.GetComponent<AudioListener>();
        if (listenerPrincipal == null) listenerPrincipal = cam.gameObject.AddComponent<AudioListener>();
        listenerPrincipal.enabled = true;

        AudioListener[] todosListeners = Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Include);
        for (int i = 0; i < todosListeners.Length; i++)
        {
            if (todosListeners[i] != null && todosListeners[i] != listenerPrincipal)
            {
                todosListeners[i].enabled = false;
            }
        }
    }

    private static Sprite ObtenerSpriteBlancoUI()
    {
        if (spriteBlancoUI == null)
        {
            Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white });
            tex.Apply();
            spriteBlancoUI = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f));
        }
        return spriteBlancoUI;
    }

    private static Font ObtenerFuenteSegura()
    {
        Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
        return f;
    }

    #endregion

    #region Ciclo de Vida

    private void Awake()
    {
        if (esPanelInterfaz)
        {
            UIActual = this;
            InicializarUI();
            return;
        }

        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
        Time.timeScale = 1f;

        CargarProgresoPermanente();
        vidas = Mathf.Max(1, vidasIniciales + nivelVidaExtra);
        InicializarMusicaPersistente();
        ActualizarMusicaPorEscena(SceneManager.GetActiveScene().name);
    }

    private void Start()
    {
        if (!esPanelInterfaz) return;

        AsegurarInstancia();
        if (Instancia != null)
        {
            Instancia.OnPuntuacionCambiada += ActualizarPuntosGlobalesUI;
            Instancia.OnVidasCambiadas += ActualizarVidasGlobalesUI;
            ActualizarPuntosGlobalesUI(Instancia.Puntuacion);
            ActualizarVidasGlobalesUI(Instancia.Vidas);
        }
    }

    private void OnDestroy()
    {
        LimpiarRecursosVideoTransicion();
        if (esPanelInterfaz && Instancia != null)
        {
            Instancia.OnPuntuacionCambiada -= ActualizarPuntosGlobalesUI;
            Instancia.OnVidasCambiadas -= ActualizarVidasGlobalesUI;
        }
        if (UIActual == this) UIActual = null;
    }

    private void Update()
    {
        if (!esPanelInterfaz) return;

        float dt = Time.unscaledDeltaTime;

        // Secuencias narrativas (Intro1..3 al jugar o Intro4..6 + Vídeo tras derrotar al Boss)
        if (introActiva)
        {
            if (cooldownInputIntro > 0f) cooldownInputIntro -= dt;

            Keyboard kb = Keyboard.current;
            if (kb != null && cooldownInputIntro <= 0f && kb.escapeKey.wasPressedThisFrame)
            {
                SaltarIntroEIniciarJuego();
                return;
            }

            if (reproduciendoFramesVideo)
            {
                if (framesVideoActivos == null || framesVideoActivos.Length == 0)
                {
                    AlCompletarReproduccionVideoOFrames();
                    return;
                }
                temporizadorFrameVideo += dt;
                float intervalo = 1f / Mathf.Max(1f, fpsVideoActivo);
                while (temporizadorFrameVideo >= intervalo)
                {
                    temporizadorFrameVideo -= intervalo;
                    indiceFrameVideoActual++;
                    if (indiceFrameVideoActual >= framesVideoActivos.Length)
                    {
                        AlCompletarReproduccionVideoOFrames();
                        return;
                    }
                    if (imagenDiapositivaIntro != null && framesVideoActivos[indiceFrameVideoActual] != null)
                    {
                        imagenDiapositivaIntro.sprite = framesVideoActivos[indiceFrameVideoActual];
                    }
                }
                return;
            }

            if (reproduciendoVideoTransicion)
            {
                return;
            }

            if (imagenDiapositivaIntro != null && alphaFadeIntro < 1f)
            {
                alphaFadeIntro = Mathf.MoveTowards(alphaFadeIntro, 1f, dt * 4.5f);
                imagenDiapositivaIntro.color = new Color(1f, 1f, 1f, alphaFadeIntro);
            }

            if (kb != null && cooldownInputIntro <= 0f)
            {
                if (kb.spaceKey.wasPressedThisFrame ||
                    kb.enterKey.wasPressedThisFrame ||
                    kb.numpadEnterKey.wasPressedThisFrame ||
                    kb.rightArrowKey.wasPressedThisFrame ||
                    kb.dKey.wasPressedThisFrame)
                {
                    AvanzarDiapositivaIntro();
                    return;
                }
            }
            return;
        }

        // Efecto de barra secundaria de daño, destello y latido en la barra del Boss
        if (panelVidaBoss != null && panelVidaBoss.activeInHierarchy)
        {
            if (imagenRellenoDanioBoss != null)
            {
                if (esperaTrailBoss > 0f)
                {
                    esperaTrailBoss -= dt;
                }
                else if (fillBossDanioTrail > fillBossActual)
                {
                    fillBossDanioTrail = Mathf.MoveTowards(fillBossDanioTrail, fillBossActual, dt * 0.65f);
                    imagenRellenoDanioBoss.fillAmount = fillBossDanioTrail;
                }
            }

            if (flashBarraBossTimer > 0f)
            {
                flashBarraBossTimer -= dt;
                if (fondoPanelBoss != null)
                {
                    fondoPanelBoss.color = flashBarraBossTimer > 0f
                        ? new Color(0.55f, 0.14f, 0.16f, 0.94f)
                        : colorFondoPanelBossBase;
                }
            }

            if (pulsoBarraBoss > 1f)
            {
                pulsoBarraBoss = Mathf.MoveTowards(pulsoBarraBoss, 1f, dt * 0.35f);
                panelVidaBoss.transform.localScale = Vector3.one * pulsoBarraBoss;
            }
        }

        // Suavizado fluido de la barra de salud de la Nave
        if (barraVidaNave != null)
        {
            fillNaveActual = Mathf.MoveTowards(fillNaveActual, fillNaveObjetivo, dt * 2.5f);
            barraVidaNave.fillAmount = fillNaveActual;
        }

        // Suavizado fluido de la barra de batería del Mando
        if (rellenoBateriaSofa != null)
        {
            fillBateriaActual = Mathf.MoveTowards(fillBateriaActual, fillBateriaObjetivo, dt * 2.8f);
            rellenoBateriaSofa.fillAmount = fillBateriaActual;
        }

        if (temporizadorAvisoBateria > 0f)
        {
            temporizadorAvisoBateria -= Time.deltaTime;
            if (temporizadorAvisoBateria <= 0f && textoAvisoSinBateria != null)
            {
                textoAvisoSinBateria.gameObject.SetActive(false);
            }
        }

        if (temporizadorBannerEspacial > 0f)
        {
            temporizadorBannerEspacial -= Time.deltaTime;
            if (temporizadorBannerEspacial <= 0f && textoHitosEspacial != null)
            {
                textoHitosEspacial.text = "";
            }
        }
    }

    #endregion

    #region Estado Global (Vidas, Puntuación, Checkpoints)

    public void SumarPuntuacion(int cantidad)
    {
        if (esPanelInterfaz && Instancia != null) { Instancia.SumarPuntuacion(cantidad); return; }
        puntuacion += cantidad;
        puntosDisponibles += cantidad;
        OnPuntuacionCambiada?.Invoke(puntuacion);
        GuardarProgresoPermanente();
    }

    public void SumarPuntos(int cantidad) => SumarPuntuacion(cantidad);

    public void RestarVida(int cantidad = 1)
    {
        if (esPanelInterfaz && Instancia != null) { Instancia.RestarVida(cantidad); return; }
        vidas = Mathf.Max(0, vidas - cantidad);
        OnVidasCambiadas?.Invoke(vidas);

        if (vidas <= 0)
        {
            MostrarGameOver();
        }
    }

    public void SumarVida(int cantidad = 1)
    {
        if (esPanelInterfaz && Instancia != null) { Instancia.SumarVida(cantidad); return; }
        vidas += cantidad;
        OnVidasCambiadas?.Invoke(vidas);
    }

    public void RegistrarOleada(int oleada) => oleadaAlcanzada = oleada;
    public void RegistrarEnemigoDerrotado() => enemigosDerrotados++;
    public void RegistrarMoneda() => monedasRecogidas++;
    public void RegistrarPila() => pilasRecogidas++;

    public void GuardarCheckpoint(Vector3 posicion)
    {
        if (esPanelInterfaz && Instancia != null) { Instancia.GuardarCheckpoint(posicion); return; }
        ultimoCheckpoint = posicion;
        tieneCheckpoint = true;
    }

    public void ResetearCheckpoint()
    {
        if (esPanelInterfaz && Instancia != null) { Instancia.ResetearCheckpoint(); return; }
        tieneCheckpoint = false;
        ultimoCheckpoint = Vector3.zero;
    }

    #endregion

    #region Carga de Escenas y Botones de Interfaz

    public void Jugar()
    {
        if (introActiva || cargandoEscena) return;
        Time.timeScale = 1f;
        AsegurarCamaraDisplay1();

        // Al pulsar Jugar en el Menú Principal, mostrar primero la secuencia Intro1.jpg -> Intro2.jpg -> Intro3.jpg
        if (esPanelInterfaz && SceneManager.GetActiveScene().name == "MenuPrincipal")
        {
            if (IniciarSecuenciaIntro()) return;
        }

        IniciarFaseEspacialDirecto();
    }

    public void IniciarFaseEspacialDirecto()
    {
        LimpiarRecursosVideoTransicion();
        introActiva = false;
        modoTransicionPostBoss = false;
        modoFinalVictoria = false;
        reproduciendoVideoTransicion = false;
        reproduciendoFramesVideo = false;
        framesVideoActivos = null;
        if (panelIntroHistoria != null) panelIntroHistoria.SetActive(false);
        Time.timeScale = 1f;
        AsegurarCamaraDisplay1();
        AsegurarInstancia();
        if (Instancia != null) Instancia.IniciarNuevaPartida("FaseEspacial");
        else SceneManager.LoadScene("FaseEspacial");
    }

    private Sprite CargarSpriteDesdeRecursos(params string[] rutasCandidatas)
    {
        for (int i = 0; i < rutasCandidatas.Length; i++)
        {
            string ruta = rutasCandidatas[i];
            if (string.IsNullOrEmpty(ruta)) continue;
            Sprite spr = Resources.Load<Sprite>(ruta);
            if (spr != null) return spr;

            Texture2D tex = Resources.Load<Texture2D>(ruta);
            if (tex != null)
            {
                return Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            }
        }
        return null;
    }

    private Sprite[] CargarDiapositivasIntroOrdenadas()
    {
        // Respetar orden estricto Intro1.jpg -> Intro2.jpg -> Intro3.jpg
        Sprite[] resultado = new Sprite[RutasIntroOrdenadas.Length];
        int validas = 0;

        for (int i = 0; i < RutasIntroOrdenadas.Length; i++)
        {
            Sprite spr = (diapositivasIntro != null && i < diapositivasIntro.Length && diapositivasIntro[i] != null)
                ? diapositivasIntro[i]
                : CargarSpriteDesdeRecursos(RutasIntroOrdenadas[i]);

            if (spr != null)
            {
                resultado[validas] = spr;
                validas++;
            }
        }

        if (validas == 0) return null;
        if (validas == resultado.Length) return resultado;

        Sprite[] recortado = new Sprite[validas];
        System.Array.Copy(resultado, recortado, validas);
        return recortado;
    }

    private Sprite[] CargarDiapositivasTransicionBoss()
    {
        // Respetar orden estricto Intro4(_2).jpg -> Intro5(_2).jpg -> Intro6(_2).jpg
        Sprite[] resultado = new Sprite[RutasPostBossOrdenadas.Length];
        int validas = 0;

        for (int i = 0; i < RutasPostBossOrdenadas.Length; i++)
        {
            Sprite spr = (diapositivasTransicionBoss != null && i < diapositivasTransicionBoss.Length && diapositivasTransicionBoss[i] != null)
                ? diapositivasTransicionBoss[i]
                : CargarSpriteDesdeRecursos(RutasPostBossOrdenadas[i]);

            if (spr != null)
            {
                resultado[validas] = spr;
                validas++;
            }
        }

        if (validas == 0) return null;
        if (validas == resultado.Length) return resultado;

        Sprite[] recortado = new Sprite[validas];
        System.Array.Copy(resultado, recortado, validas);
        return recortado;
    }

    private bool TieneContenidoVideoPostBoss()
    {
        return (framesVideoTransicion != null && framesVideoTransicion.Length > 0) || videoTransicionBoss != null;
    }

    private bool IniciarSecuenciaIntro()
    {
        spritesIntroActivos = CargarDiapositivasIntroOrdenadas();
        if (spritesIntroActivos == null || spritesIntroActivos.Length == 0) return false;

        modoTransicionPostBoss = false;
        modoFinalVictoria = false;
        reproduciendoVideoTransicion = false;
        reproduciendoFramesVideo = false;
        framesVideoActivos = null;
        ConstruirPanelIntroHistoria();
        indiceIntroActual = 0;
        introActiva = true;
        Time.timeScale = 1f;

        if (rawImageVideoTransicion != null) rawImageVideoTransicion.gameObject.SetActive(false);
        if (imagenDiapositivaIntro != null) imagenDiapositivaIntro.gameObject.SetActive(true);
        if (botonSiguienteIntroObj != null) botonSiguienteIntroObj.SetActive(true);

        panelIntroHistoria.SetActive(true);
        panelIntroHistoria.transform.SetAsLastSibling();
        MostrarDiapositivaIntro(0);
        return true;
    }

    public bool IniciarSecuenciaTransicionPostBoss()
    {
        if (introActiva || cargandoEscena) return false;

        spritesIntroActivos = CargarDiapositivasTransicionBoss();
        bool tieneImagenes = spritesIntroActivos != null && spritesIntroActivos.Length > 0;
        bool tieneVideo = TieneContenidoVideoPostBoss();
        if (!tieneImagenes && !tieneVideo) return false;

        modoTransicionPostBoss = true;
        modoFinalVictoria = false;
        reproduciendoVideoTransicion = false;
        reproduciendoFramesVideo = false;
        framesVideoActivos = null;
        ConstruirPanelIntroHistoria();
        indiceIntroActual = 0;
        introActiva = true;
        Time.timeScale = 1f;
        AsegurarCamaraDisplay1();

        panelIntroHistoria.SetActive(true);
        panelIntroHistoria.transform.SetAsLastSibling();

        if (tieneImagenes)
        {
            if (rawImageVideoTransicion != null) rawImageVideoTransicion.gameObject.SetActive(false);
            if (imagenDiapositivaIntro != null) imagenDiapositivaIntro.gameObject.SetActive(true);
            if (botonSiguienteIntroObj != null) botonSiguienteIntroObj.SetActive(true);
            MostrarDiapositivaIntro(0);
        }
        else
        {
            IniciarEtapaVideoPostBoss();
        }

        return true;
    }

    private Sprite ObtenerSpriteFinal9()
    {
        return imagenFinal9 != null ? imagenFinal9 : CargarSpriteDesdeRecursos("Intro/final9", "final9");
    }

    public bool IniciarSecuenciaFinalVictoria(int puntosFinales)
    {
        if (introActiva || cargandoEscena) return false;

        bool tieneFrames8 = framesFinal8 != null && framesFinal8.Length > 0;
        bool tieneVideo8 = videoFinalVictoria != null;

        if (!tieneFrames8 && !tieneVideo8) return false;

        puntosVictoriaPendientes = puntosFinales;
        modoTransicionPostBoss = false;
        modoFinalVictoria = true;
        reproduciendoVideoTransicion = false;
        reproduciendoFramesVideo = false;
        framesVideoActivos = null;
        ConstruirPanelIntroHistoria();
        indiceIntroActual = 0;
        introActiva = true;
        Time.timeScale = 1f;
        AsegurarCamaraDisplay1();

        if (panelVictoria != null) panelVictoria.SetActive(false);
        panelIntroHistoria.SetActive(true);
        panelIntroHistoria.transform.SetAsLastSibling();

        if (tieneFrames8)
        {
            ReproducirSecuenciaFramesUI(framesFinal8, fpsFinal8, "FINAL   |   Esc o Saltar para ver el resultado");
        }
        else
        {
            reproduciendoVideoTransicion = true;
            cooldownInputIntro = 0.45f;
            if (botonSiguienteIntroObj != null) botonSiguienteIntroObj.SetActive(false);
            if (textoContadorIntro != null)
            {
                textoContadorIntro.text = "FINAL   |   Esc o Saltar para ver el resultado";
            }
            PrepararYReproducirVideoPlayer(videoFinalVictoria);
        }

        return true;
    }

    private void ReproducirSecuenciaFramesUI(Sprite[] frames, float fps, string textoBarra)
    {
        reproduciendoFramesVideo = true;
        reproduciendoVideoTransicion = false;
        framesVideoActivos = frames;
        fpsVideoActivo = Mathf.Clamp(fps, 1f, 60f);
        indiceFrameVideoActual = 0;
        temporizadorFrameVideo = 0f;
        cooldownInputIntro = 0.45f;

        if (rawImageVideoTransicion != null) rawImageVideoTransicion.gameObject.SetActive(false);
        if (imagenDiapositivaIntro != null)
        {
            imagenDiapositivaIntro.gameObject.SetActive(true);
            imagenDiapositivaIntro.preserveAspect = true;
            imagenDiapositivaIntro.color = Color.white;
            if (frames.Length > 0 && frames[0] != null) imagenDiapositivaIntro.sprite = frames[0];
        }
        if (botonSiguienteIntroObj != null) botonSiguienteIntroObj.SetActive(false);
        if (textoContadorIntro != null) textoContadorIntro.text = textoBarra;
    }

    private void MostrarImagenFinal9()
    {
        LimpiarRecursosVideoTransicion();
        reproduciendoVideoTransicion = false;
        reproduciendoFramesVideo = false;
        framesVideoActivos = null;

        Sprite sprFinal9 = ObtenerSpriteFinal9();
        if (sprFinal9 == null)
        {
            FinalizarSecuenciaActual();
            return;
        }

        spritesIntroActivos = new[] { sprFinal9 };
        indiceIntroActual = 0;
        cooldownInputIntro = 0.25f;
        alphaFadeIntro = 0.05f;

        if (rawImageVideoTransicion != null) rawImageVideoTransicion.gameObject.SetActive(false);
        if (imagenDiapositivaIntro != null)
        {
            imagenDiapositivaIntro.gameObject.SetActive(true);
            imagenDiapositivaIntro.preserveAspect = true;
            imagenDiapositivaIntro.sprite = sprFinal9;
            imagenDiapositivaIntro.color = new Color(1f, 1f, 1f, alphaFadeIntro);
        }
        if (botonSiguienteIntroObj != null) botonSiguienteIntroObj.SetActive(true);
        if (textoContadorIntro != null)
        {
            textoContadorIntro.text = "FINAL (2 / 2)   |   Clic / Espacio: Continuar   |   Esc: Saltar";
        }
        if (textoBotonSiguienteIntro != null)
        {
            textoBotonSiguienteIntro.text = "FINALIZAR ▶";
        }
    }

    private void AlCompletarReproduccionVideoOFrames()
    {
        // Al terminar final8 pasa directamente a la pantalla dedicada de Final del Juego (sin final9.jpg)
        FinalizarSecuenciaActual();
    }

    private void ConstruirPanelIntroHistoria()
    {
        if (panelIntroHistoria != null) return;

        Sprite spr = ObtenerSpriteBlancoUI();
        Font font = ObtenerFuenteSegura();

        // Fondo oscuro cinematográfico a pantalla completa (mantiene Main Camera activa en Display 1)
        panelIntroHistoria = CrearPanelEstilizado("PanelIntroHistoria", transform,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, Vector2.zero, new Color(0.03f, 0.04f, 0.07f, 1f), spr);
        var rtPanel = panelIntroHistoria.GetComponent<RectTransform>();
        rtPanel.offsetMin = Vector2.zero;
        rtPanel.offsetMax = Vector2.zero;

        // Imagen principal respetando relación de aspecto original (preserveAspect = true)
        GameObject imgObj = new GameObject("ImagenDiapositivaIntro", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        imgObj.transform.SetParent(panelIntroHistoria.transform, false);
        RectTransform rtImg = imgObj.GetComponent<RectTransform>();
        rtImg.anchorMin = Vector2.zero;
        rtImg.anchorMax = Vector2.one;
        rtImg.offsetMin = new Vector2(18f, 18f);
        rtImg.offsetMax = new Vector2(-18f, -18f);

        imagenDiapositivaIntro = imgObj.GetComponent<Image>();
        imagenDiapositivaIntro.preserveAspect = true;
        imagenDiapositivaIntro.color = Color.white;

        // Permitir avanzar haciendo clic en cualquier parte de la viñeta
        Button btnPantalla = imgObj.GetComponent<Button>();
        btnPantalla.transition = Selectable.Transition.None;
        btnPantalla.onClick.AddListener(AvanzarDiapositivaIntro);

        // Superficie de vídeo a pantalla completa con AspectRatioFitter (oculta hasta reproducir vídeo)
        GameObject videoContObj = new GameObject("ContenedorVideoTransicion", typeof(RectTransform));
        videoContObj.transform.SetParent(panelIntroHistoria.transform, false);
        RectTransform rtContVid = videoContObj.GetComponent<RectTransform>();
        rtContVid.anchorMin = Vector2.zero;
        rtContVid.anchorMax = Vector2.one;
        rtContVid.offsetMin = new Vector2(12f, 12f);
        rtContVid.offsetMax = new Vector2(-12f, -12f);

        GameObject rawObj = new GameObject("RawImageVideoTransicion", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage), typeof(AspectRatioFitter));
        rawObj.transform.SetParent(videoContObj.transform, false);
        RectTransform rtRaw = rawObj.GetComponent<RectTransform>();
        rtRaw.anchorMin = Vector2.zero;
        rtRaw.anchorMax = Vector2.one;
        rtRaw.offsetMin = Vector2.zero;
        rtRaw.offsetMax = Vector2.zero;

        rawImageVideoTransicion = rawObj.GetComponent<RawImage>();
        rawImageVideoTransicion.color = Color.white;
        aspectFitterVideo = rawObj.GetComponent<AspectRatioFitter>();
        aspectFitterVideo.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
        aspectFitterVideo.aspectRatio = 16f / 9f;
        rawObj.SetActive(false);

        // Barra superior izquierda: contador (1 / 3) + ayuda de controles (deja libre el cuadro de diálogo inferior)
        GameObject pillInfo = CrearPanelEstilizado("HUD_IntroContador", panelIntroHistoria.transform,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(24f, -20f), new Vector2(560f, 54f), new Color(0.05f, 0.06f, 0.12f, 0.84f), spr);
        textoContadorIntro = CrearTextoEstilizado("TextoContadorIntro", pillInfo.transform,
            "HISTORIA  1 / 3   |   Clic / Espacio: Siguiente   |   Esc: Saltar",
            20, new Color(0.96f, 0.94f, 0.88f, 1f), TextAnchor.MiddleLeft, font);
        var rtCont = textoContadorIntro.rectTransform;
        rtCont.offsetMin = new Vector2(18f, 0f);
        rtCont.offsetMax = new Vector2(-14f, 0f);

        // Botón superior derecho: SALTAR
        GameObject btnSaltarObj = CrearPanelEstilizado("BotonSaltarIntro", panelIntroHistoria.transform,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
            new Vector2(-246f, -20f), new Vector2(185f, 54f), new Color(0.18f, 0.20f, 0.28f, 0.92f), spr);
        Button btnSaltar = btnSaltarObj.AddComponent<Button>();
        btnSaltar.targetGraphic = btnSaltarObj.GetComponent<Image>();
        btnSaltar.onClick.AddListener(SaltarIntroEIniciarJuego);
        CrearTextoEstilizado("TextoSaltarIntro", btnSaltarObj.transform,
            "SALTAR ⏭", 22, new Color(0.92f, 0.94f, 0.98f, 1f), TextAnchor.MiddleCenter, font);

        // Botón superior derecho: SIGUIENTE / VER ESCENA / ¡A VOLAR!
        botonSiguienteIntroObj = CrearPanelEstilizado("BotonSiguienteIntro", panelIntroHistoria.transform,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
            new Vector2(-24f, -20f), new Vector2(206f, 54f), new Color(0.94f, 0.56f, 0.14f, 0.96f), spr);
        Button btnSig = botonSiguienteIntroObj.AddComponent<Button>();
        btnSig.targetGraphic = botonSiguienteIntroObj.GetComponent<Image>();
        btnSig.onClick.AddListener(AvanzarDiapositivaIntro);
        textoBotonSiguienteIntro = CrearTextoEstilizado("TextoSiguienteIntro", botonSiguienteIntroObj.transform,
            "SIGUIENTE ▶", 23, Color.white, TextAnchor.MiddleCenter, font);
    }

    private void MostrarDiapositivaIntro(int indice)
    {
        if (spritesIntroActivos == null || indice < 0 || indice >= spritesIntroActivos.Length)
        {
            if (modoTransicionPostBoss && TieneContenidoVideoPostBoss())
            {
                IniciarEtapaVideoPostBoss();
            }
            else
            {
                FinalizarSecuenciaActual();
            }
            return;
        }

        indiceIntroActual = indice;
        cooldownInputIntro = 0.25f;
        alphaFadeIntro = 0.05f;

        if (imagenDiapositivaIntro != null)
        {
            imagenDiapositivaIntro.sprite = spritesIntroActivos[indiceIntroActual];
            imagenDiapositivaIntro.color = new Color(1f, 1f, 1f, alphaFadeIntro);
        }

        int total = spritesIntroActivos.Length;
        bool esUltima = indiceIntroActual >= total - 1;

        if (textoContadorIntro != null)
        {
            string prefijo = modoTransicionPostBoss ? "TRANSICIÓN" : "HISTORIA";
            textoContadorIntro.text = $"{prefijo}  {indiceIntroActual + 1} / {total}   |   Clic / Espacio: Siguiente   |   Esc: Saltar";
        }
        if (textoBotonSiguienteIntro != null)
        {
            if (!esUltima)
            {
                textoBotonSiguienteIntro.text = "SIGUIENTE ▶";
            }
            else if (modoTransicionPostBoss)
            {
                textoBotonSiguienteIntro.text = TieneContenidoVideoPostBoss() ? "VER ESCENA ▶" : "¡AL SOFÁ! ▶";
            }
            else
            {
                textoBotonSiguienteIntro.text = "¡A VOLAR! ▶";
            }
        }
    }

    private void IniciarEtapaVideoPostBoss()
    {
        cooldownInputIntro = 0.25f;

        // Prioridad 1: Secuencia de sprites de fotogramas si fue asignada en el Inspector
        if (framesVideoTransicion != null && framesVideoTransicion.Length > 0)
        {
            ReproducirSecuenciaFramesUI(framesVideoTransicion, fpsVideoTransicion, "ESCENA DEL SOFÁ   |   Esc o Saltar para ir a la Fase 2");
            return;
        }

        // Prioridad 2: Reproducir VideoClip (Intro7.mp4) con AudioSource + RenderTexture en pantalla completa
        if (videoTransicionBoss != null)
        {
            reproduciendoVideoTransicion = true;
            reproduciendoFramesVideo = false;
            framesVideoActivos = null;

            if (botonSiguienteIntroObj != null) botonSiguienteIntroObj.SetActive(false);
            if (textoContadorIntro != null)
            {
                textoContadorIntro.text = "ESCENA DEL SOFÁ   |   Esc o Saltar para ir a la Fase 2";
            }

            PrepararYReproducirVideoPlayer(videoTransicionBoss);
            return;
        }

        FinalizarSecuenciaActual();
    }

    private void PrepararYReproducirVideoPlayer(VideoClip clip)
    {
        LimpiarRecursosVideoTransicion();

        int ancho = clip.width > 0 ? (int)clip.width : 1280;
        int alto = clip.height > 0 ? (int)clip.height : 720;
        renderTextureVideo = new RenderTexture(ancho, alto, 0, RenderTextureFormat.ARGB32);
        renderTextureVideo.Create();

        if (rawImageVideoTransicion != null)
        {
            rawImageVideoTransicion.texture = renderTextureVideo;
            if (aspectFitterVideo != null && alto > 0)
            {
                aspectFitterVideo.aspectRatio = (float)ancho / alto;
            }
        }

        if (audioSourceVideoTransicion == null)
        {
            audioSourceVideoTransicion = gameObject.GetComponent<AudioSource>();
            if (audioSourceVideoTransicion == null) audioSourceVideoTransicion = gameObject.AddComponent<AudioSource>();
        }
        audioSourceVideoTransicion.playOnAwake = false;
        audioSourceVideoTransicion.spatialBlend = 0f;
        audioSourceVideoTransicion.volume = 1f;

        if (videoPlayerTransicion == null)
        {
            videoPlayerTransicion = gameObject.GetComponent<VideoPlayer>();
            if (videoPlayerTransicion == null) videoPlayerTransicion = gameObject.AddComponent<VideoPlayer>();
        }

        videoPlayerTransicion.playOnAwake = false;
        videoPlayerTransicion.isLooping = false;
        videoPlayerTransicion.waitForFirstFrame = true;
        videoPlayerTransicion.skipOnDrop = true;
        videoPlayerTransicion.source = VideoSource.VideoClip;
        videoPlayerTransicion.clip = clip;
        videoPlayerTransicion.renderMode = VideoRenderMode.RenderTexture;
        videoPlayerTransicion.targetTexture = renderTextureVideo;
        videoPlayerTransicion.audioOutputMode = VideoAudioOutputMode.AudioSource;
        videoPlayerTransicion.EnableAudioTrack(0, true);
        videoPlayerTransicion.SetTargetAudioSource(0, audioSourceVideoTransicion);

        videoPlayerTransicion.prepareCompleted += AlPrepararVideoTransicion;
        videoPlayerTransicion.loopPointReached += AlTerminarVideoTransicion;
        videoPlayerTransicion.errorReceived += AlErrorVideoTransicion;
        videoPlayerTransicion.Prepare();
    }

    private void AlPrepararVideoTransicion(VideoPlayer vp)
    {
        if (!reproduciendoVideoTransicion || vp == null) return;

        if (aspectFitterVideo != null && vp.height > 0)
        {
            aspectFitterVideo.aspectRatio = (float)vp.width / vp.height;
        }
        if (imagenDiapositivaIntro != null) imagenDiapositivaIntro.gameObject.SetActive(false);
        if (rawImageVideoTransicion != null) rawImageVideoTransicion.gameObject.SetActive(true);

        vp.Play();
    }

    private void AlTerminarVideoTransicion(VideoPlayer vp)
    {
        if (!reproduciendoVideoTransicion) return;
        AlCompletarReproduccionVideoOFrames();
    }

    private void AlErrorVideoTransicion(VideoPlayer vp, string mensaje)
    {
        Debug.LogWarning("[GameManager] Error reproduciendo vídeo de transición: " + mensaje);
        AlCompletarReproduccionVideoOFrames();
    }

    private void LimpiarRecursosVideoTransicion()
    {
        if (videoPlayerTransicion != null)
        {
            videoPlayerTransicion.prepareCompleted -= AlPrepararVideoTransicion;
            videoPlayerTransicion.loopPointReached -= AlTerminarVideoTransicion;
            videoPlayerTransicion.errorReceived -= AlErrorVideoTransicion;
            if (videoPlayerTransicion.isPlaying) videoPlayerTransicion.Stop();
            videoPlayerTransicion.targetTexture = null;
        }
        if (rawImageVideoTransicion != null)
        {
            rawImageVideoTransicion.texture = null;
            rawImageVideoTransicion.gameObject.SetActive(false);
        }
        if (renderTextureVideo != null)
        {
            renderTextureVideo.Release();
            Destroy(renderTextureVideo);
            renderTextureVideo = null;
        }
    }

    private void FinalizarSecuenciaActual()
    {
        bool eraPostBoss = modoTransicionPostBoss;
        bool eraFinalVictoria = modoFinalVictoria;
        LimpiarRecursosVideoTransicion();
        introActiva = false;
        modoTransicionPostBoss = false;
        modoFinalVictoria = false;
        reproduciendoVideoTransicion = false;
        reproduciendoFramesVideo = false;
        framesVideoActivos = null;
        if (panelIntroHistoria != null) panelIntroHistoria.SetActive(false);

        Time.timeScale = 1f;
        AsegurarCamaraDisplay1();

        if (eraFinalVictoria)
        {
            if (panelVictoria != null) panelVictoria.SetActive(false);
            Time.timeScale = 1f;
            if (Instancia != null) Instancia.CargarMenuPrincipal();
            else SceneManager.LoadScene("MenuPrincipal");
        }
        else if (eraPostBoss)
        {
            AsegurarInstancia();
            if (Instancia != null) Instancia.CargarFasePlataformas();
            else SceneManager.LoadScene("FasePlataformas");
        }
        else
        {
            IniciarFaseEspacialDirecto();
        }
    }

    public void AvanzarDiapositivaIntro()
    {
        if (!introActiva || reproduciendoVideoTransicion || reproduciendoFramesVideo || cooldownInputIntro > 0f) return;

        int siguiente = indiceIntroActual + 1;
        if (spritesIntroActivos != null && siguiente < spritesIntroActivos.Length)
        {
            MostrarDiapositivaIntro(siguiente);
        }
        else if (modoTransicionPostBoss && TieneContenidoVideoPostBoss())
        {
            IniciarEtapaVideoPostBoss();
        }
        else
        {
            FinalizarSecuenciaActual();
        }
    }

    public void SaltarIntroEIniciarJuego()
    {
        if (!introActiva) return;
        FinalizarSecuenciaActual();
    }

    public void Salir()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void Reintentar()
    {
        Time.timeScale = 1f;
        if (UIActual != null)
        {
            if (UIActual.panelGameOver != null) UIActual.panelGameOver.SetActive(false);
            if (UIActual.panelVictoria != null) UIActual.panelVictoria.SetActive(false);
        }
        AsegurarInstancia();
        if (Instancia != null) Instancia.ReiniciarFaseActual();
        else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void IrAlMenu()
    {
        Time.timeScale = 1f;
        AsegurarInstancia();
        if (Instancia != null) Instancia.CargarMenuPrincipal();
        else SceneManager.LoadScene("MenuPrincipal");
    }

    public void RegistrarMejorasPartida(int stacksCad, float bonoCad, int stacksEsc)
    {
        if (esPanelInterfaz && Instancia != null) { Instancia.RegistrarMejorasPartida(stacksCad, bonoCad, stacksEsc); return; }
        stacksCadenciaPartida = Mathf.Max(0, stacksCad);
        bonoCadenciaPartida = Mathf.Clamp(bonoCad, 0f, 0.65f);
        stacksEscudoPartida = Mathf.Max(0, stacksEsc);
    }

    public void ResetearMejorasPartida()
    {
        if (esPanelInterfaz && Instancia != null) { Instancia.ResetearMejorasPartida(); return; }
        stacksCadenciaPartida = 0;
        bonoCadenciaPartida = 0f;
        stacksEscudoPartida = 0;
    }

    public void IniciarNuevaPartida(string nombreEscena = "FaseEspacial")
    {
        Time.timeScale = 1f;
        cargandoEscena = false;
        vidas = Mathf.Max(1, vidasIniciales + nivelVidaExtra);
        puntuacion = 0;
        enemigosDerrotados = 0;
        monedasRecogidas = 0;
        pilasRecogidas = 0;
        oleadaAlcanzada = 1;
        ResetearMejorasPartida();
        ResetearCheckpoint();
        CargarEscenaSegura(nombreEscena);
    }

    public void CargarFasePlataformas()
    {
        if (esPanelInterfaz && Instancia != null) { Instancia.CargarFasePlataformas(); return; }
        if (cargandoEscena) return;
        cargandoEscena = true;
        Time.timeScale = 1f;
        ResetearCheckpoint();
        if (vidas <= 0) vidas = Mathf.Max(1, vidasIniciales + nivelVidaExtra);
        CargarEscenaSegura("FasePlataformas");
    }

    public void CargarMenuPrincipal(string nombreMenu = "MenuPrincipal")
    {
        if (esPanelInterfaz && Instancia != null) { Instancia.CargarMenuPrincipal(nombreMenu); return; }
        Time.timeScale = 1f;
        cargandoEscena = false;
        ResetearMejorasPartida();
        ResetearCheckpoint();
        CargarEscenaSegura(nombreMenu);
    }

    public void ReiniciarFaseActual()
    {
        if (esPanelInterfaz && Instancia != null) { Instancia.ReiniciarFaseActual(); return; }
        Time.timeScale = 1f;
        cargandoEscena = false;
        introActiva = false;
        modoTransicionPostBoss = false;
        modoFinalVictoria = false;
        ResetearCheckpoint();
        ResetearMejorasPartida();
        vidas = Mathf.Max(1, vidasIniciales + nivelVidaExtra);
        Scene escenaActual = SceneManager.GetActiveScene();
        if (escenaActual.name == "FaseEspacial")
        {
            oleadaAlcanzada = 1;
        }
        SceneManager.LoadScene(escenaActual.buildIndex);
    }

    public void MostrarGameOver()
    {
        if (esPanelInterfaz && Instancia != null) { Instancia.MostrarGameOver(); return; }
        ResetearMejorasPartida();
        if (UIActual != null) UIActual.MostrarGameOverUI(puntuacion);
        else Time.timeScale = 0f;
    }

    public void MostrarVictoria()
    {
        if (esPanelInterfaz && Instancia != null) { Instancia.MostrarVictoria(); return; }
        if (UIActual != null)
        {
            if (UIActual.IniciarSecuenciaFinalVictoria(puntuacion)) return;
            UIActual.MostrarVictoriaUI(puntuacion);
        }
        else
        {
            Time.timeScale = 0f;
        }
    }

    private void CargarEscenaSegura(string nombreEscena)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscena);
    }

    #endregion

    #region Construcción y Estilizado Moderno de HUD (Responsivo)

    private void InicializarUI()
    {
        // Garantizar CanvasScaler responsivo en 1920x1080
        var scaler = GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }

        AutoDetectarComponentesUI();

        string escena = SceneManager.GetActiveScene().name;
        if (escena == "FaseEspacial")
        {
            EstilizarHUDEspacialModerno();
        }
        else if (escena == "FasePlataformas")
        {
            EstilizarHUDSofaModerno();
        }

        // Asegurar barra del Boss + crear barra secundaria de daño (trail dorado) justo detrás del relleno principal
        if (imagenRellenoBoss != null)
        {
            Sprite sprBlanco = ObtenerSpriteBlancoUI();
            if (imagenRellenoBoss.sprite == null) imagenRellenoBoss.sprite = sprBlanco;
            imagenRellenoBoss.type = Image.Type.Filled;
            imagenRellenoBoss.fillMethod = Image.FillMethod.Horizontal;
            imagenRellenoBoss.fillOrigin = (int)Image.OriginHorizontal.Left;

            if (imagenRellenoDanioBoss == null && imagenRellenoBoss.transform.parent != null)
            {
                GameObject trailObj = new GameObject("RellenoDanioTrailBoss", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                trailObj.transform.SetParent(imagenRellenoBoss.transform.parent, false);
                trailObj.transform.SetSiblingIndex(imagenRellenoBoss.transform.GetSiblingIndex());

                RectTransform rtOrig = imagenRellenoBoss.rectTransform;
                RectTransform rtTrail = trailObj.GetComponent<RectTransform>();
                rtTrail.anchorMin = rtOrig.anchorMin;
                rtTrail.anchorMax = rtOrig.anchorMax;
                rtTrail.pivot = rtOrig.pivot;
                rtTrail.anchoredPosition = rtOrig.anchoredPosition;
                rtTrail.sizeDelta = rtOrig.sizeDelta;

                imagenRellenoDanioBoss = trailObj.GetComponent<Image>();
                imagenRellenoDanioBoss.sprite = sprBlanco;
                imagenRellenoDanioBoss.type = Image.Type.Filled;
                imagenRellenoDanioBoss.fillMethod = Image.FillMethod.Horizontal;
                imagenRellenoDanioBoss.fillOrigin = (int)Image.OriginHorizontal.Left;
                imagenRellenoDanioBoss.color = new Color(1f, 0.90f, 0.38f, 0.95f);
                imagenRellenoDanioBoss.fillAmount = 1f;
            }
        }

        if (panelVidaBoss != null)
        {
            fondoPanelBoss = panelVidaBoss.GetComponent<Image>();
            if (fondoPanelBoss != null) colorFondoPanelBossBase = fondoPanelBoss.color;
        }

        AsegurarEventSystem();
        ConectarBotonesUI();

        if (panelGameOver != null) panelGameOver.SetActive(false);
        if (panelVictoria != null) panelVictoria.SetActive(false);
        if (panelVidaBoss != null) panelVidaBoss.SetActive(false);
        if (textoAvisoSinBateria != null) textoAvisoSinBateria.gameObject.SetActive(false);
    }

    private void EstilizarHUDEspacialModerno()
    {
        Sprite spr = ObtenerSpriteBlancoUI();
        Font font = ObtenerFuenteSegura();

        // 1. Tarjeta superior izquierda moderna para Vidas + Barra de salud del loro
        GameObject tarjetaVida = CrearPanelEstilizado("HUD_TarjetaVidaLoro", transform,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
            new Vector2(24f, -20f), new Vector2(440f, 88f), new Color(0.06f, 0.08f, 0.16f, 0.78f), spr);
        tarjetaVida.transform.SetAsFirstSibling();

        if (textoVidasEspacial != null)
        {
            textoVidasEspacial.transform.SetParent(tarjetaVida.transform, false);
            var rt = textoVidasEspacial.rectTransform;
            rt.anchorMin = new Vector2(0f, 0.5f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.offsetMin = new Vector2(16f, 2f);
            rt.offsetMax = new Vector2(-16f, -6f);
            textoVidasEspacial.fontSize = 24;
            textoVidasEspacial.fontStyle = FontStyle.Bold;
            textoVidasEspacial.alignment = TextAnchor.MiddleLeft;
            textoVidasEspacial.color = new Color(1f, 0.94f, 0.94f, 1f);
        }

        // Barra de salud de la nave debajo de los corazones
        if (barraVidaNave == null)
        {
            GameObject fondoBarra = CrearPanelEstilizado("FondoBarraSaludLoro", tarjetaVida.transform,
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 12f), new Vector2(-32f, 20f), new Color(0.15f, 0.16f, 0.24f, 0.95f), spr);
            GameObject relleno = CrearPanelEstilizado("RellenoBarraSaludLoro", fondoBarra.transform,
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(-4f, -4f), new Color(0.22f, 0.88f, 0.48f, 1f), spr);
            barraVidaNave = relleno.GetComponent<Image>();
            barraVidaNave.type = Image.Type.Filled;
            barraVidaNave.fillMethod = Image.FillMethod.Horizontal;
            barraVidaNave.fillOrigin = (int)Image.OriginHorizontal.Left;
            barraVidaNave.fillAmount = 1f;
        }

        // 2. Tarjeta superior derecha para Puntuación
        GameObject tarjetaPuntos = CrearPanelEstilizado("HUD_TarjetaPuntos", transform,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
            new Vector2(-24f, -20f), new Vector2(340f, 64f), new Color(0.06f, 0.08f, 0.16f, 0.78f), spr);
        tarjetaPuntos.transform.SetAsFirstSibling();

        if (textoPuntuacionEspacial != null)
        {
            textoPuntuacionEspacial.transform.SetParent(tarjetaPuntos.transform, false);
            var rt = textoPuntuacionEspacial.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(16f, 4f);
            rt.offsetMax = new Vector2(-16f, -4f);
            textoPuntuacionEspacial.fontSize = 26;
            textoPuntuacionEspacial.fontStyle = FontStyle.Bold;
            textoPuntuacionEspacial.alignment = TextAnchor.MiddleRight;
            textoPuntuacionEspacial.color = new Color(1f, 0.86f, 0.30f, 1f);
        }

        // 3. Banner limpio de Oleadas / Power-ups centrado bajo la zona superior
        if (textoHitosEspacial != null)
        {
            var rt = textoHitosEspacial.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -112f);
            rt.sizeDelta = new Vector2(780f, 44f);
            textoHitosEspacial.fontSize = 26;
            textoHitosEspacial.fontStyle = FontStyle.Bold;
            textoHitosEspacial.alignment = TextAnchor.MiddleCenter;
            textoHitosEspacial.color = new Color(0.45f, 0.96f, 1f, 1f);
        }

        // 3b. Indicador limpio de Oleada actual y Mejoras Acumuladas debajo de la tarjeta de salud
        if (textoEstadoMejorasEspacial == null)
        {
            var tPw = BuscarHijo("TextoPowerUp");
            if (tPw != null) textoEstadoMejorasEspacial = tPw.GetComponent<Text>();
        }
        if (textoEstadoMejorasEspacial != null)
        {
            var rt = textoEstadoMejorasEspacial.rectTransform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(24f, -114f);
            rt.sizeDelta = new Vector2(680f, 36f);
            textoEstadoMejorasEspacial.fontSize = 20;
            textoEstadoMejorasEspacial.fontStyle = FontStyle.Bold;
            textoEstadoMejorasEspacial.alignment = TextAnchor.MiddleLeft;
            textoEstadoMejorasEspacial.color = new Color(0.75f, 0.96f, 1f, 1f);
            textoEstadoMejorasEspacial.text = "OLEADA 1";
        }

        // 4. Mejorar PanelVidaBoss (centrado arriba sin pisar tarjetas laterales)
        if (panelVidaBoss != null)
        {
            var rt = panelVidaBoss.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0.5f, 1f);
                rt.anchorMax = new Vector2(0.5f, 1f);
                rt.pivot = new Vector2(0.5f, 1f);
                rt.anchoredPosition = new Vector2(0f, -18f);
                rt.sizeDelta = new Vector2(760f, 84f);
            }
            var imgBg = panelVidaBoss.GetComponent<Image>();
            if (imgBg != null)
            {
                if (imgBg.sprite == null) imgBg.sprite = spr;
                imgBg.color = new Color(0.08f, 0.05f, 0.10f, 0.86f);
            }
            if (textoVidaNumericaBoss == null)
            {
                var tNum = BuscarHijo("TextoVidaNumerica");
                if (tNum != null) textoVidaNumericaBoss = tNum.GetComponent<Text>();
            }
            if (textoVidaNumericaBoss != null)
            {
                textoVidaNumericaBoss.fontSize = 18;
                textoVidaNumericaBoss.fontStyle = FontStyle.Bold;
                textoVidaNumericaBoss.color = Color.white;
            }
            if (font != null && textoNombreBoss != null && textoNombreBoss.font == null) textoNombreBoss.font = font;
        }
    }

    private void EstilizarHUDSofaModerno()
    {
        Sprite spr = ObtenerSpriteBlancoUI();
        Font font = ObtenerFuenteSegura();

        // Estilizar barra superior del HUD del sofá (oculta textos viejos mal anclados y alinea todo en 3 bloques limpios)
        if (panelHUDSofa != null)
        {
            var rtBar = panelHUDSofa.GetComponent<RectTransform>();
            if (rtBar != null)
            {
                rtBar.anchorMin = new Vector2(0f, 1f);
                rtBar.anchorMax = new Vector2(1f, 1f);
                rtBar.pivot = new Vector2(0.5f, 1f);
                rtBar.anchoredPosition = Vector2.zero;
                rtBar.sizeDelta = new Vector2(0f, 92f);
            }
            var imgBar = panelHUDSofa.GetComponent<Image>();
            if (imgBar != null)
            {
                if (imgBar.sprite == null) imgBar.sprite = spr;
                imgBar.color = new Color(0.07f, 0.06f, 0.11f, 0.82f);
            }

            // Ocultar elementos heredados del constructor para evitar solapamientos
            for (int i = 0; i < panelHUDSofa.transform.childCount; i++)
            {
                var hijo = panelHUDSofa.transform.GetChild(i);
                if (hijo != null) hijo.gameObject.SetActive(false);
            }
        }

        // Ocultar aviso legacy si existe en la raíz del Canvas
        var avisoLegacy = transform.Find("TextoAvisoSinBateria");
        if (avisoLegacy != null) avisoLegacy.gameObject.SetActive(false);

        Transform padreHUD = panelHUDSofa != null ? panelHUDSofa.transform : transform;

        // 1. Izquierda: Vidas del mando con corazones claros
        GameObject bloqueVidas = CrearPanelEstilizado("HUD_BloqueVidasSofa", padreHUD,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(24f, 0f), new Vector2(300f, 62f), new Color(0.14f, 0.10f, 0.18f, 0.90f), spr);
        textoVidasSofa = CrearTextoEstilizado("Texto_VidasMando", bloqueVidas.transform,
            "VIDAS: ♥ ♥ ♥ ♥ ♥", 24, new Color(1f, 0.36f, 0.42f, 1f), TextAnchor.MiddleCenter, font);

        // 2. Centro-Izquierda: Indicador visual + Barra de Batería del mando
        GameObject bloqueBateria = CrearPanelEstilizado("HUD_BloqueBateriaSofa", padreHUD,
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(344f, 0f), new Vector2(430f, 62f), new Color(0.10f, 0.14f, 0.22f, 0.90f), spr);

        // Reubicar textoBateriaSofa como etiqueta superior limpia dentro del bloque de batería
        if (textoBateriaSofa != null)
        {
            textoBateriaSofa.gameObject.SetActive(true);
            textoBateriaSofa.transform.SetParent(bloqueBateria.transform, false);
            var rt = textoBateriaSofa.rectTransform;
            rt.anchorMin = new Vector2(0f, 0.52f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.offsetMin = new Vector2(14f, 0f);
            rt.offsetMax = new Vector2(-14f, -2f);
            textoBateriaSofa.fontSize = 20;
            textoBateriaSofa.fontStyle = FontStyle.Bold;
            textoBateriaSofa.alignment = TextAnchor.MiddleLeft;
            textoBateriaSofa.color = new Color(0.45f, 0.95f, 1f, 1f);
        }
        else
        {
            textoBateriaSofa = CrearTextoEstilizado("Texto_BateriaMando", bloqueBateria.transform,
                "BATERÍA: 100%", 20, new Color(0.45f, 0.95f, 1f, 1f), TextAnchor.MiddleLeft, font);
        }

        // Barra visual de relleno de batería
        GameObject fondoBat = CrearPanelEstilizado("FondoBarraBateria", bloqueBateria.transform,
            new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0f, 8f), new Vector2(-28f, 20f), new Color(0.05f, 0.07f, 0.12f, 0.95f), spr);
        GameObject rellenoBat = CrearPanelEstilizado("RellenoBarraBateria", fondoBat.transform,
            new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(-4f, -4f), new Color(0.18f, 0.88f, 0.98f, 1f), spr);
        rellenoBateriaSofa = rellenoBat.GetComponent<Image>();
        rellenoBateriaSofa.type = Image.Type.Filled;
        rellenoBateriaSofa.fillMethod = Image.FillMethod.Horizontal;
        rellenoBateriaSofa.fillOrigin = (int)Image.OriginHorizontal.Left;
        rellenoBateriaSofa.fillAmount = 1f;

        // 3. Derecha: Marcador de Puntuación bien alineado
        GameObject bloquePuntos = CrearPanelEstilizado("HUD_BloquePuntosSofa", padreHUD,
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
            new Vector2(-24f, 0f), new Vector2(360f, 62f), new Color(0.14f, 0.12f, 0.08f, 0.90f), spr);
        if (textoPuntosSofa != null)
        {
            textoPuntosSofa.gameObject.SetActive(true);
            textoPuntosSofa.transform.SetParent(bloquePuntos.transform, false);
            var rt = textoPuntosSofa.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(14f, 4f);
            rt.offsetMax = new Vector2(-14f, -4f);
            textoPuntosSofa.fontSize = 25;
            textoPuntosSofa.fontStyle = FontStyle.Bold;
            textoPuntosSofa.alignment = TextAnchor.MiddleRight;
            textoPuntosSofa.color = new Color(1f, 0.86f, 0.28f, 1f);
        }

        // 4. Aviso flotante de Batería Agotada (siempre fuera de PanelGameOver para verse al jugar!)
        GameObject avisoObj = CrearPanelEstilizado("HUD_AvisoSinBateria", transform,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0f, -108f), new Vector2(620f, 48f), new Color(0.65f, 0.08f, 0.12f, 0.90f), spr);
        textoAvisoSinBateria = CrearTextoEstilizado("Texto_AvisoBateriaHUD", avisoObj.transform,
            "¡BATERÍA AGOTADA! Recoge pilas.", 22, Color.white, TextAnchor.MiddleCenter, font);
        avisoObj.SetActive(false);

        // 5. Barra superior del Boss de Fase 2 (Rey Pelusa) oculta hasta el encuentro
        if (panelVidaBoss == null)
        {
            panelVidaBoss = CrearPanelEstilizado("PanelVidaBossSofa", transform,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -104f), new Vector2(660f, 76f), new Color(0.10f, 0.06f, 0.14f, 0.88f), spr);
            textoNombreBoss = CrearTextoEstilizado("TextoNombreBossSofa", panelVidaBoss.transform,
                "REY PELUSA", 22, new Color(1f, 0.80f, 0.35f, 1f), TextAnchor.UpperLeft, font,
                new Vector2(18f, -6f), new Vector2(-220f, -36f));
            textoFaseBoss = CrearTextoEstilizado("TextoFaseBossSofa", panelVidaBoss.transform,
                "GUARDIÁN DEL SOFÁ", 18, new Color(0.95f, 0.55f, 0.55f, 1f), TextAnchor.UpperRight, font,
                new Vector2(220f, -8f), new Vector2(-18f, -36f));
            GameObject fondoB = CrearPanelEstilizado("FondoBarraBossSofa", panelVidaBoss.transform,
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 10f), new Vector2(-36f, 24f), new Color(0.16f, 0.10f, 0.14f, 0.95f), spr);
            GameObject rellenoB = CrearPanelEstilizado("RellenoBarraBossSofa", fondoB.transform,
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(-4f, -4f), new Color(0.92f, 0.26f, 0.30f, 1f), spr);
            imagenRellenoBoss = rellenoB.GetComponent<Image>();
            imagenRellenoBoss.type = Image.Type.Filled;
            imagenRellenoBoss.fillMethod = Image.FillMethod.Horizontal;
            imagenRellenoBoss.fillOrigin = (int)Image.OriginHorizontal.Left;
            textoVidaNumericaBoss = CrearTextoEstilizado("TextoVidaNumBossSofa", fondoB.transform,
                "20 / 20", 17, Color.white, TextAnchor.MiddleCenter, font);
            panelVidaBoss.SetActive(false);
        }
    }

    private static GameObject CrearPanelEstilizado(string nombre, Transform padre, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size, Color color, Sprite spr)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(padre, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Image img = go.GetComponent<Image>();
        img.sprite = spr;
        img.color = color;
        img.raycastTarget = false;
        return go;
    }

    private static Text CrearTextoEstilizado(string nombre, Transform padre, string contenido, int tam, Color color, TextAnchor alineacion, Font font, Vector2? offsetMin = null, Vector2? offsetMax = null)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(Outline));
        go.transform.SetParent(padre, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = offsetMin ?? new Vector2(12f, 4f);
        rt.offsetMax = offsetMax ?? new Vector2(-12f, -4f);
        Text txt = go.GetComponent<Text>();
        txt.text = contenido;
        txt.font = font;
        txt.fontSize = tam;
        txt.fontStyle = FontStyle.Bold;
        txt.alignment = alineacion;
        txt.color = color;
        txt.raycastTarget = false;
        Outline outline = go.GetComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.85f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);
        return txt;
    }

    private Transform BuscarHijo(params string[] nombres)
    {
        Transform[] todos = GetComponentsInChildren<Transform>(true);
        for (int i = 0; i < todos.Length; i++)
        {
            for (int j = 0; j < nombres.Length; j++)
            {
                if (todos[i].name == nombres[j] || todos[i].name.StartsWith(nombres[j]))
                {
                    return todos[i];
                }
            }
        }
        return null;
    }

    private void AutoDetectarComponentesUI()
    {
        if (botonJugar == null) { var t = BuscarHijo("BotonJugar", "Boton_JUGAR"); if (t != null) botonJugar = t.GetComponent<Button>(); }
        if (botonSalir == null) { var t = BuscarHijo("BotonSalir", "Boton_SALIR"); if (t != null) botonSalir = t.GetComponent<Button>(); }

        if (textoPuntuacionEspacial == null) { var t = BuscarHijo("TextoPuntuacion"); if (t != null) textoPuntuacionEspacial = t.GetComponent<Text>(); }
        if (textoVidasEspacial == null) { var t = BuscarHijo("TextoVida"); if (t != null) textoVidasEspacial = t.GetComponent<Text>(); }
        if (textoHitosEspacial == null) { var t = BuscarHijo("TextoHitos"); if (t != null) textoHitosEspacial = t.GetComponent<Text>(); }

        if (panelVidaBoss == null) { var t = BuscarHijo("PanelVidaBoss"); if (t != null) panelVidaBoss = t.gameObject; }
        if (imagenRellenoBoss == null) { var t = BuscarHijo("RellenoBarra"); if (t != null) imagenRellenoBoss = t.GetComponent<Image>(); }
        if (textoNombreBoss == null) { var t = BuscarHijo("TextoNombreBoss"); if (t != null) textoNombreBoss = t.GetComponent<Text>(); }
        if (textoFaseBoss == null) { var t = BuscarHijo("TextoFase"); if (t != null) textoFaseBoss = t.GetComponent<Text>(); }
        if (textoVidaNumericaBoss == null) { var t = BuscarHijo("TextoVidaNumerica"); if (t != null) textoVidaNumericaBoss = t.GetComponent<Text>(); }

        if (panelHUDSofa == null) { var t = BuscarHijo("PanelHUD"); if (t != null) panelHUDSofa = t.gameObject; }
        if (textoPuntosSofa == null) { var t = BuscarHijo("Texto_PUNTUACIÓN", "TextoPuntosSofa"); if (t != null) textoPuntosSofa = t.GetComponent<Text>(); }
        if (textoBateriaSofa == null) { var t = BuscarHijo("Texto_BATERÍAS", "TextoBateriaSofa"); if (t != null) textoBateriaSofa = t.GetComponent<Text>(); }

        if (panelGameOver == null) { var t = BuscarHijo("PanelGameOver", "Panel_GameOver"); if (t != null) panelGameOver = t.gameObject; }
        if (panelVictoria == null) { var t = BuscarHijo("PanelVictoria", "Panel_Victoria"); if (t != null) panelVictoria = t.gameObject; }
        if (textoPuntosGameOver == null) { var t = BuscarHijo("TextoPuntuacionFinal", "Texto_PUNTOS OBT"); if (t != null) textoPuntosGameOver = t.GetComponent<Text>(); }
        if (textoOleadaGameOver == null) { var t = BuscarHijo("TextoOleadaFinal"); if (t != null) textoOleadaGameOver = t.GetComponent<Text>(); }
        if (botonReintentar == null) { var t = BuscarHijo("BotonReintentar", "BotonReiniciar", "Boton_REINTENTAR", "Reintentar"); if (t != null) botonReintentar = t.GetComponent<Button>(); }
        if (botonMenuGameOver == null) { var t = BuscarHijo("BotonMenuPrincipal", "BotonMenu", "Boton_MENÚ PRINCIPAL", "Boton_MENU"); if (t != null) botonMenuGameOver = t.GetComponent<Button>(); }
        if (botonJugarDeNuevoVictoria == null) { var t = BuscarHijo("Boton_VOLVER A JUGAR", "BotonJugarDeNuevo"); if (t != null) botonJugarDeNuevoVictoria = t.GetComponent<Button>(); }
        if (botonMenuVictoria == null) { var t = BuscarHijo("BotonMenuVictoria"); if (t != null) botonMenuVictoria = t.GetComponent<Button>(); }
    }

    private void ConectarBotonesUI()
    {
        AutoDetectarComponentesUI();
        PrepararBoton(botonJugar, Jugar);
        PrepararBoton(botonSalir, Salir);
        PrepararBoton(botonReintentar, Reintentar);
        PrepararBoton(botonMenuGameOver, IrAlMenu);
        PrepararBoton(botonJugarDeNuevoVictoria, Jugar);
        PrepararBoton(botonMenuVictoria, IrAlMenu);
    }

    private static void PrepararBoton(Button btn, UnityEngine.Events.UnityAction accion)
    {
        if (btn == null) return;
        btn.interactable = true;
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(accion);
        var img = btn.GetComponent<Image>();
        if (img != null) img.raycastTarget = true;
        var textos = btn.GetComponentsInChildren<Text>(true);
        for (int i = 0; i < textos.Length; i++)
        {
            if (textos[i] != null) textos[i].raycastTarget = false;
        }
    }

    private static string FormatearCorazones(int actuales, int maximos)
    {
        int total = Mathf.Clamp(Mathf.Max(actuales, maximos), 1, 8);
        int llenos = Mathf.Clamp(actuales, 0, total);
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        for (int i = 0; i < total; i++)
        {
            if (i > 0) sb.Append(' ');
            sb.Append(i < llenos ? '♥' : '♡');
        }
        return sb.ToString();
    }

    public void ActualizarHUDEspacial(int vidasAct, int puntosAct, float saludNaveNorm, string mensaje = "", int saludActualNave = -1, int saludMaxNave = 4, int cargasEscudo = 0)
    {
        if (textoVidasEspacial != null)
        {
            int actual = saludActualNave >= 0 ? saludActualNave : vidasAct;
            int max = saludActualNave >= 0 ? saludMaxNave : 4;
            string corazones = FormatearCorazones(actual, max);
            string sufijoEscudo = cargasEscudo > 0 ? $"  [ESCUDO x{cargasEscudo}]" : "";
            textoVidasEspacial.text = $"SALUD: {corazones}  ({Mathf.Max(0, actual)}/{max}){sufijoEscudo}";
            textoVidasEspacial.color = cargasEscudo > 0 ? new Color(0.55f, 0.96f, 1f, 1f) : new Color(1f, 0.94f, 0.94f, 1f);
        }
        if (textoPuntuacionEspacial != null) textoPuntuacionEspacial.text = "PUNTOS: " + puntosAct.ToString("D5");
        if (barraVidaNave != null)
        {
            fillNaveObjetivo = Mathf.Clamp01(saludNaveNorm);
            barraVidaNave.color = cargasEscudo > 0
                ? new Color(0.24f, 0.88f, 1f, 1f)
                : (fillNaveObjetivo > 0.5f ? new Color(0.22f, 0.88f, 0.48f, 1f) : (fillNaveObjetivo > 0.25f ? new Color(0.98f, 0.78f, 0.18f, 1f) : new Color(0.95f, 0.24f, 0.24f, 1f)));
        }
        if (textoHitosEspacial != null && !string.IsNullOrEmpty(mensaje))
        {
            textoHitosEspacial.text = mensaje;
            temporizadorBannerEspacial = 2.8f;
        }
    }

    public void MostrarBannerOleada(string titulo)
    {
        if (textoHitosEspacial != null)
        {
            textoHitosEspacial.text = titulo;
            temporizadorBannerEspacial = 2.8f;
        }
    }

    public void ActualizarEstadoMejorasEspacial(int oleada, string resumenMejoras, bool escudoOn = false, int stacksCad = 0)
    {
        if (textoEstadoMejorasEspacial == null) return;
        string textoOleada = $"OLEADA {Mathf.Max(1, oleada)}";
        textoEstadoMejorasEspacial.text = string.IsNullOrEmpty(resumenMejoras)
            ? textoOleada
            : $"{textoOleada}  |  {resumenMejoras}";
        textoEstadoMejorasEspacial.color = escudoOn
            ? new Color(0.45f, 0.96f, 1f, 1f)
            : (stacksCad > 0 ? new Color(1f, 0.88f, 0.35f, 1f) : new Color(0.86f, 0.90f, 0.98f, 1f));
    }

    public void ActualizarPuntosGlobalesUI(int puntosAct)
    {
        if (textoPuntuacionEspacial != null) textoPuntuacionEspacial.text = "PUNTOS: " + puntosAct.ToString("D5");
        if (textoPuntosSofa != null) textoPuntosSofa.text = "PUNTOS: " + puntosAct.ToString("D5");
    }

    public void ActualizarVidasGlobalesUI(int vidasAct)
    {
        if (textoVidasSofa != null) textoVidasSofa.text = "VIDAS: " + FormatearCorazones(vidasAct, 3);
    }

    public void ConfigurarBarraBoss(string nombre, int vidaActual, int vidaMax, bool visible, int faseInicial = 1)
    {
        if (panelVidaBoss != null)
        {
            panelVidaBoss.SetActive(visible);
            panelVidaBoss.transform.localScale = Vector3.one;
        }
        if (fondoPanelBoss != null) fondoPanelBoss.color = colorFondoPanelBossBase;
        if (textoNombreBoss != null) textoNombreBoss.text = nombre;

        bool enFase2 = faseInicial >= 2;
        if (textoFaseBoss != null)
        {
            textoFaseBoss.text = enFase2 ? "¡FASE 2 / 2 - FURIOSO!" : "FASE 1 / 2";
            textoFaseBoss.color = enFase2 ? new Color(1f, 0.36f, 0.28f, 1f) : new Color(1f, 0.88f, 0.35f, 1f);
        }

        int vidaSegura = Mathf.Max(0, vidaActual);
        float norm = Mathf.Clamp01((float)vidaSegura / Mathf.Max(1, vidaMax));
        int pct = Mathf.RoundToInt(norm * 100f);
        if (textoVidaNumericaBoss != null) textoVidaNumericaBoss.text = $"{vidaSegura} / {vidaMax}  ({pct}%)";

        fillBossActual = norm;
        fillBossDanioTrail = norm;
        esperaTrailBoss = 0f;
        flashBarraBossTimer = 0f;
        pulsoBarraBoss = 1f;

        if (sliderVidaBoss != null) { sliderVidaBoss.maxValue = vidaMax; sliderVidaBoss.value = vidaSegura; }
        if (imagenRellenoBoss != null)
        {
            imagenRellenoBoss.fillAmount = norm;
            imagenRellenoBoss.color = enFase2
                ? new Color(0.96f, 0.40f, 0.14f, 1f)
                : new Color(0.18f, 0.82f, 0.44f, 1f);
        }
        if (imagenRellenoDanioBoss != null) imagenRellenoDanioBoss.fillAmount = norm;
    }

    public void ActualizarVidaBoss(int vidaActual, int vidaMax, int fase = 1, string nombreOpcional = null)
    {
        if (panelVidaBoss != null && !panelVidaBoss.activeSelf) panelVidaBoss.SetActive(true);
        if (!string.IsNullOrEmpty(nombreOpcional) && textoNombreBoss != null) textoNombreBoss.text = nombreOpcional;

        int vidaSegura = Mathf.Max(0, vidaActual);
        float norm = Mathf.Clamp01((float)vidaSegura / Mathf.Max(1, vidaMax));
        int pct = Mathf.RoundToInt(norm * 100f);
        bool enFase2 = fase >= 2;

        if (sliderVidaBoss != null) { sliderVidaBoss.maxValue = vidaMax; sliderVidaBoss.value = vidaSegura; }
        if (textoFaseBoss != null)
        {
            textoFaseBoss.text = enFase2 ? "¡FASE 2 / 2 - FURIOSO!" : "FASE 1 / 2";
            textoFaseBoss.color = enFase2 ? new Color(1f, 0.36f, 0.28f, 1f) : new Color(1f, 0.88f, 0.35f, 1f);
        }
        if (textoVidaNumericaBoss != null) textoVidaNumericaBoss.text = $"{vidaSegura} / {vidaMax}  ({pct}%)";

        // Bajada INMEDIATA de la barra principal + rastro dorado de daño; si sube (recarga Fase 2), acompaña sin glitch
        if (norm < fillBossActual)
        {
            if (fillBossDanioTrail < fillBossActual) fillBossDanioTrail = fillBossActual;
            esperaTrailBoss = 0.14f;
            flashBarraBossTimer = 0.09f;
            pulsoBarraBoss = 1.035f;
        }
        else if (norm > fillBossActual)
        {
            fillBossDanioTrail = norm;
            esperaTrailBoss = 0f;
        }

        fillBossActual = norm;
        if (imagenRellenoBoss != null)
        {
            imagenRellenoBoss.fillAmount = norm;
            imagenRellenoBoss.color = !enFase2
                ? (norm > 0.45f ? new Color(0.18f, 0.82f, 0.44f, 1f) : new Color(0.95f, 0.74f, 0.16f, 1f))
                : (norm > 0.35f ? new Color(0.96f, 0.40f, 0.14f, 1f) : new Color(0.92f, 0.16f, 0.20f, 1f));
        }
        if (imagenRellenoDanioBoss != null) imagenRellenoDanioBoss.fillAmount = fillBossDanioTrail;
    }

    public void OcultarBarraBoss()
    {
        flashBarraBossTimer = 0f;
        pulsoBarraBoss = 1f;
        if (fondoPanelBoss != null) fondoPanelBoss.color = colorFondoPanelBossBase;
        if (panelVidaBoss != null)
        {
            panelVidaBoss.transform.localScale = Vector3.one;
            panelVidaBoss.SetActive(false);
        }
    }

    public void ActualizarHUDSofa(float bateriaActual, float bateriaMax, int vidasAct, int pilas, int monedas, int puntosAct, string infoMejora = "")
    {
        if (textoVidasSofa != null) textoVidasSofa.text = "VIDAS: " + FormatearCorazones(vidasAct, 3);
        fillBateriaObjetivo = bateriaMax > 0f ? Mathf.Clamp01(bateriaActual / bateriaMax) : 0f;
        if (rellenoBateriaSofa != null)
        {
            rellenoBateriaSofa.color = fillBateriaObjetivo > 0.4f
                ? new Color(0.18f, 0.88f, 0.98f, 1f)
                : (fillBateriaObjetivo > 0.2f ? new Color(0.98f, 0.78f, 0.16f, 1f) : new Color(0.95f, 0.22f, 0.24f, 1f));
        }
        if (textoBateriaSofa != null)
        {
            string baseBat = $"BATERÍA: {Mathf.RoundToInt(bateriaActual)}%  |  PILAS: {pilas}";
            textoBateriaSofa.text = string.IsNullOrEmpty(infoMejora) ? baseBat : $"{baseBat}  |  {infoMejora}";
        }
        if (textoPilasSofa != null) textoPilasSofa.text = "PILAS: " + pilas;
        if (textoMonedasSofa != null) textoMonedasSofa.text = "MONEDAS: " + monedas;
        if (textoPuntosSofa != null) textoPuntosSofa.text = "PUNTOS: " + puntosAct.ToString("D5");
    }

    public void MostrarAvisoBateria(string mensaje = "¡BATERÍA AGOTADA! Necesitas pilas.", Color? colorOpcional = null)
    {
        if (textoAvisoSinBateria != null)
        {
            textoAvisoSinBateria.text = mensaje;
            textoAvisoSinBateria.color = colorOpcional ?? new Color(1f, 0.85f, 0.25f, 1f);
            GameObject contenedor = textoAvisoSinBateria.transform.parent != null && textoAvisoSinBateria.transform.parent.name == "HUD_AvisoSinBateria"
                ? textoAvisoSinBateria.transform.parent.gameObject
                : textoAvisoSinBateria.gameObject;
            contenedor.SetActive(true);
            textoAvisoSinBateria.gameObject.SetActive(true);
            temporizadorAvisoBateria = 2.4f;
        }
    }

    public void MostrarGameOverUI(int puntosFinales)
    {
        Time.timeScale = 0f;
        AsegurarEventSystem();
        if (panelGameOver != null)
        {
            panelGameOver.SetActive(true);
            panelGameOver.transform.SetAsLastSibling();
            var textos = panelGameOver.GetComponentsInChildren<Text>(true);
            for (int i = 0; i < textos.Length; i++)
            {
                if (textos[i] != null) textos[i].raycastTarget = false;
            }
        }
        ConectarBotonesUI();
        if (textoPuntosGameOver != null) textoPuntosGameOver.text = "PUNTUACIÓN FINAL: " + puntosFinales.ToString("D5");
        if (textoOleadaGameOver != null && Instancia != null) textoOleadaGameOver.text = "OLEADA ALCANZADA: #" + Instancia.OleadaAlcanzada;
    }

    public void MostrarVictoriaUI(int puntosFinales)
    {
        Time.timeScale = 1f;
        if (panelVictoria != null) panelVictoria.SetActive(false);
    }

    #endregion

    #region Música de Fondo Persistente

    private void InicializarMusicaPersistente()
    {
        if (esPanelInterfaz) return;

        if (musicaSource == null)
        {
            musicaSource = GetComponent<AudioSource>();
            if (musicaSource == null) musicaSource = gameObject.AddComponent<AudioSource>();
        }

        musicaSource.playOnAwake = false;
        musicaSource.loop = true;
        musicaSource.spatialBlend = 0f;
        musicaSource.volume = volumenMusica;
        musicaSource.ignoreListenerPause = true;
    }

    public void ActualizarMusicaPorEscena(string nombreEscena)
    {
        if (esPanelInterfaz || musicaSource == null) return;

        AudioClip objetivo = null;
        if (nombreEscena == "MenuPrincipal") objetivo = musicaMenu;
        else if (nombreEscena == "FaseEspacial") objetivo = musicaFaseEspacial;
        else if (nombreEscena == "FasePlataformas") objetivo = musicaFasePlataformas;

        if (objetivo == null) objetivo = musicaGeneral;
        if (objetivo == null && usarMusicaProceduralSiFaltaClip)
        {
            objetivo = ObtenerMusicaProcedural();
        }

        musicaSource.volume = volumenMusica;
        if (objetivo == null) return;

        if (musicaSource.clip != objetivo)
        {
            musicaSource.clip = objetivo;
            musicaSource.Play();
        }
        else if (!musicaSource.isPlaying)
        {
            musicaSource.Play();
        }
    }

    private AudioClip ObtenerMusicaProcedural()
    {
        if (clipMusicaProcedural != null) return clipMusicaProcedural;

        const int sampleRate = 22050;
        const float duracion = 8.0f;
        int totalSamples = Mathf.RoundToInt(sampleRate * duracion);
        float[] datos = new float[totalSamples];

        // Progresión retro suave en La menor (Am - F - C - G) a 120 BPM
        float[] notasBase = { 220.0f, 174.61f, 261.63f, 196.0f };
        float[] arpegio = { 1f, 1.2f, 1.5f, 2f };

        for (int i = 0; i < totalSamples; i++)
        {
            float t = (float)i / sampleRate;
            int compas = Mathf.Clamp((int)(t / 2.0f), 0, notasBase.Length - 1);
            int paso = (int)(t * 4.0f) % arpegio.Length;
            float fBajo = notasBase[compas] * 0.5f;
            float fArp = notasBase[compas] * arpegio[paso];
            float env = Mathf.Exp(-((t * 4.0f) % 1.0f) * 3.5f);

            float ondaBajo = Mathf.Sin(2f * Mathf.PI * fBajo * t) * 0.14f;
            float ondaArp = Mathf.Sin(2f * Mathf.PI * fArp * t) * 0.08f * env;
            datos[i] = Mathf.Clamp(ondaBajo + ondaArp, -0.45f, 0.45f);
        }

        clipMusicaProcedural = AudioClip.Create("MusicaFondoProcedural", totalSamples, 1, sampleRate, false);
        clipMusicaProcedural.SetData(datos, 0);
        return clipMusicaProcedural;
    }

    #endregion

    #region Persistencia Local

    public void GuardarProgresoPermanente()
    {
        PlayerPrefs.SetInt("GM_PuntosDisponibles", puntosDisponibles);
        PlayerPrefs.SetInt("GM_NivelVidaExtra", nivelVidaExtra);
        PlayerPrefs.SetInt("GM_NivelDanioExtra", nivelDanioExtra);
        PlayerPrefs.SetInt("GM_NivelCadenciaExtra", nivelCadenciaExtra);
        PlayerPrefs.SetInt("GM_NivelDropExtra", nivelDropExtra);
        PlayerPrefs.Save();
    }

    public void CargarProgresoPermanente()
    {
        puntosDisponibles = PlayerPrefs.GetInt("GM_PuntosDisponibles", 0);
        nivelVidaExtra = PlayerPrefs.GetInt("GM_NivelVidaExtra", 0);
        nivelDanioExtra = PlayerPrefs.GetInt("GM_NivelDanioExtra", 0);
        nivelCadenciaExtra = PlayerPrefs.GetInt("GM_NivelCadenciaExtra", 0);
        nivelDropExtra = PlayerPrefs.GetInt("GM_NivelDropExtra", 0);
    }

    #endregion
}