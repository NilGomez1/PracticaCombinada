using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public enum RolFase1
{
    NaveLoro,
    BossAbuelo
}

/// <summary>
/// Script 2/5: Controlador completo de la Fase 1 (FaseEspacial).
/// - Rol NaveLoro: vuelo 2D del loro con el mando en las patas (ControlesJuego), disparo visible hasta
///   el borde de pantalla, power-ups de curación/cadencia/escudo, daño, invulnerabilidad y respawn.
/// - Rol BossAbuelo: scroll de cámara (Z = -10), oleadas estructuradas y predecibles en orden claro
///   (Oleada 1 cojines en escalera, Oleada 2 cuchillos rectos por carriles, Oleada 3 chanclas en abanico)
///   con pausas claras entre oleadas, patrones progresivos del jefe en 3 fases, impacto fiable con
///   Polygon Collider 2D + destello visual y transición limpia a FasePlataformas al derrotarlo.
/// </summary>
public class Fase1_Manager : MonoBehaviour
{
    public static Fase1_Manager NaveInstancia { get; private set; }
    public static Fase1_Manager BossInstancia { get; private set; }

    [Header("Rol en Fase 1")]
    [SerializeField] private RolFase1 rol = RolFase1.NaveLoro;

    [Header("Nave Loro - Salud y Movimiento")]
    [SerializeField] private int saludMaxima = 4;
    [SerializeField] private int saludActual = 4;
    [SerializeField] private float tiempoInvulnerabilidad = 1.0f;
    [SerializeField] private bool escudoActivo = false;
    [SerializeField] private float velocidadBase = 8.5f;
    [SerializeField] private float paddingX = 0.8f;
    [SerializeField] private float paddingY = 0.8f;

    [Header("Nave Loro - Disparo y Power-Ups Acumulables")]
    [SerializeField] private GameObject prefabProyectil;
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private float cadenciaDisparo = 0.2f;
    [SerializeField] private bool permitirDisparoContinuo = true;
    [SerializeField] private int danioDisparo = 1;
    [SerializeField] [Range(1, 5)] private int maxStacksMejora = 3;
    [SerializeField] private float duracionBaseMejora = 7.0f;
    [SerializeField] [Range(0f, 0.5f)] private float escaladoPotenciaPorOleada = 0.15f;
    [SerializeField] private AudioClip clipDisparo;
    [SerializeField] private AudioClip clipDanio;

    [Header("BossAbuelo - Cámara y Oleadas Estructuradas")]
    [SerializeField] private float velocidadCamara = 3.5f;
    [SerializeField] private bool moverCamara = true;
    [SerializeField] private GameObject prefabCojin;
    [SerializeField] private GameObject prefabCuchillo;
    [SerializeField] private GameObject prefabChancla;
    [SerializeField] private GameObject prefabPowerUpVida;
    [SerializeField] private GameObject prefabPowerUpCadencia;
    [SerializeField] private float intervaloSpawnOleadas = 2.2f;

    [Header("BossAbuelo - Combate y Puntos de Lanzamiento")]
    [SerializeField] private Transform puntoDisparoSuperior;
    [SerializeField] private Transform puntoDisparoMedio;
    [SerializeField] private Transform puntoDisparoInferior;
    [SerializeField] private Transform puntoDisparoFrontal;
    [SerializeField] private int vidaMaximaBoss = 75;
    [SerializeField] private int vidaBoss = 75;
    [SerializeField] [Range(1.1f, 2.5f)] private float multiplicadorVidaFase2 = 1.4f;
    [SerializeField] private int bonusVidaFijoFase2 = 0;
    [SerializeField] private int puntosPorImpacto = 25;
    [SerializeField] private int puntosPorDerrota = 2500;
    [SerializeField] private float posXActivacion = 115.5f;
    [SerializeField] private float posXObjetivoCombate = 122.5f;
    [SerializeField] private float duracionEntrada = 2.2f;
    [SerializeField] private float velocidadOscilacion = 1.8f;
    [SerializeField] private float amplitudOscilacion = 1.4f;
    [SerializeField] private float inclinacionMaxZ = 6.0f;

    [Header("Efectos Compartidos")]
    [SerializeField] private GameObject prefabExplosion;

    private Camera camara;
    private SpriteRenderer spriteRenderer;
    private SpriteRenderer[] renderers;
    private Collider2D col2D;
    private Rigidbody2D rb2D;
    private AudioSource audioSource;
    private ControlesJuego controles;

    // Estado Nave Loro + Mejoras Permanentes de Partida (Cadencia) y Escudo hasta recibir golpe
    private float velocidadActual = 8.5f;
    private float cadenciaBasePartida = 0.2f;
    private float temporizadorDisparo = 0f;
    private int stacksCadencia = 0;
    private float bonoCadenciaAcumulado = 0f;
    private int stacksVelocidad = 0;
    private float tiempoVelocidad = 0f;
    private int stacksEscudo = 0;
    private float timerRefrescoEstadoUI = 0f;
    private bool invulnerable = false;
    private bool derrotado = false;
    private GameObject auraEscudoObj;
    private SpriteRenderer auraEscudoRenderer;
    private float pulsoEscudo = 1f;
    private static Sprite spriteAuraEscudoCache;

    // Estado BossAbuelo y Oleadas
    private bool activado = false;
    private bool enCombate = false;
    private bool enTransicionFaseBoss = false;
    private float faseOscilacionBoss = 0f;
    private int faseBoss = 1;
    private int vidaMaximaFaseActual = 75;
    private int oleadaActual = 1;
    private float posYInicial = 0f;
    private Coroutine rutinaOleadasRuta;
    private Coroutine rutinaPatronesBoss;
    private Coroutine rutinaFlashBoss;
    private readonly List<GameObject> ataquesActivos = new List<GameObject>();

    public RolFase1 Rol => rol;
    public int SaludActual => saludActual;
    public int VidaBoss => vidaBoss;
    public bool EnCombate => enCombate;
    public bool PuedeRecibirDanioBoss => rol == RolFase1.BossAbuelo && !derrotado && !enTransicionFaseBoss && (enCombate || activado);

    private void Awake()
    {
        camara = Camera.main;
        col2D = GetComponent<Collider2D>();
        rb2D = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        renderers = GetComponentsInChildren<SpriteRenderer>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (rol == RolFase1.NaveLoro)
        {
            NaveInstancia = this;
            controles = new ControlesJuego();
            saludActual = saludMaxima;
            velocidadActual = velocidadBase;
        }
        else
        {
            BossInstancia = this;
            faseBoss = 1;
            vidaMaximaFaseActual = Mathf.Max(1, vidaMaximaBoss);
            vidaBoss = vidaMaximaFaseActual;
            posYInicial = transform.position.y;

            // Garantizar detección de impacto fiable con PolygonCollider2D y Kinematic Rigidbody2D
            if (!CompareTag("Enemigo")) tag = "Enemigo";
            if (col2D != null)
            {
                col2D.enabled = true;
                col2D.isTrigger = true;
            }
            if (rb2D != null)
            {
                rb2D.bodyType = RigidbodyType2D.Kinematic;
                rb2D.useFullKinematicContacts = true;
                rb2D.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                rb2D.sleepMode = RigidbodySleepMode2D.NeverSleep;
            }
        }
    }

    private void OnEnable()
    {
        if (rol == RolFase1.NaveLoro)
        {
            if (controles == null) controles = new ControlesJuego();
            controles.Jugador.Enable();
        }
    }

    private void OnDisable()
    {
        if (controles != null) controles.Jugador.Disable();
    }

    private void OnDestroy()
    {
        if (controles != null)
        {
            controles.Jugador.Disable();
            controles.Dispose();
            controles = null;
        }
        if (NaveInstancia == this) NaveInstancia = null;
        if (BossInstancia == this) BossInstancia = null;
    }

    private void Start()
    {
        if (camara == null) camara = Camera.main;

        if (rol == RolFase1.NaveLoro)
        {
            stacksCadencia = 0;
            bonoCadenciaAcumulado = 0f;
            stacksVelocidad = 0;
            tiempoVelocidad = 0f;
            stacksEscudo = escudoActivo ? 1 : 0;

            if (GameManager.Instancia != null)
            {
                saludMaxima = 4 + GameManager.Instancia.BonusVidaPermanente;
                saludActual = saludMaxima;
                danioDisparo = 1 + GameManager.Instancia.BonusDanioPermanente;
                velocidadActual = velocidadBase + GameManager.Instancia.BonusVelocidadPermanente;
                cadenciaBasePartida = Mathf.Max(0.12f, cadenciaDisparo - GameManager.Instancia.ReduccionCadenciaPermanente);

                // Sincronizar mejoras acumuladas de la partida activa (0 al iniciar partida nueva o volver del menú)
                stacksCadencia = GameManager.Instancia.StacksCadenciaPartida;
                bonoCadenciaAcumulado = GameManager.Instancia.BonoCadenciaPartida;
                stacksEscudo = GameManager.Instancia.StacksEscudoPartida;
                escudoActivo = stacksEscudo > 0;
            }
            else
            {
                cadenciaBasePartida = Mathf.Max(0.12f, cadenciaDisparo);
                stacksCadencia = 0;
                bonoCadenciaAcumulado = 0f;
                stacksEscudo = escudoActivo ? 1 : 0;
            }

            CrearAuraVisualEscudo();
            ActualizarVisualEscudo();
            ActualizarHUDNave();
            ActualizarEstadoMejorasUI();
        }
        else
        {
            oleadaActual = 1;
            if (camara != null)
            {
                Vector3 posCam = camara.transform.position;
                posCam.z = -10f;
                camara.transform.position = posCam;
                camara.transform.rotation = Quaternion.identity;
            }
            GarantizarOrientacionBossHaciaElLoro();

            // Iniciar secuencia estructurada de oleadas previas al combate con el Boss
            rutinaOleadasRuta = StartCoroutine(RutinaOleadasEstructuradas());
        }
    }

    private void Update()
    {
        if (derrotado) return;

        if (rol == RolFase1.NaveLoro)
        {
            ActualizarNaveLoro();
        }
        else
        {
            ActualizarCamaraYMovimientoBoss();
        }
    }

    #region Lógica de Nave Loro y Mejoras Permanentes / Escudo

    private int ObtenerOleadaActual()
    {
        if (BossInstancia != null) return Mathf.Max(1, BossInstancia.oleadaActual);
        if (GameManager.Instancia != null) return Mathf.Max(1, GameManager.Instancia.OleadaAlcanzada);
        return 1;
    }

    private void ActualizarNaveLoro()
    {
        bool estadoCambio = false;

        // La cadencia y el escudo NO caducan por temporizador: la cadencia dura toda la partida y el escudo hasta recibir golpe
        if (tiempoVelocidad > 0f)
        {
            tiempoVelocidad -= Time.deltaTime;
            if (tiempoVelocidad <= 0f)
            {
                tiempoVelocidad = 0f;
                stacksVelocidad = 0;
                estadoCambio = true;
            }
        }

        if (estadoCambio)
        {
            ActualizarEstadoMejorasUI();
        }
        else if (tiempoVelocidad > 0f)
        {
            timerRefrescoEstadoUI += Time.deltaTime;
            if (timerRefrescoEstadoUI >= 0.25f)
            {
                timerRefrescoEstadoUI = 0f;
                ActualizarEstadoMejorasUI();
            }
        }

        // Pulso visual continuo del aura del escudo mientras esté activo
        if (auraEscudoObj != null && auraEscudoObj.activeSelf)
        {
            pulsoEscudo = Mathf.MoveTowards(pulsoEscudo, 1f, Time.deltaTime * 2.2f);
            float respiracion = 1f + Mathf.Sin(Time.time * 4.5f) * 0.05f;
            float escalaAura = 1.65f * pulsoEscudo * respiracion;
            auraEscudoObj.transform.localScale = new Vector3(escalaAura, escalaAura, 1f);
        }

        Vector2 entrada = Vector2.zero;
        bool boostActivo = false;
        bool disparar = false;

        if (controles != null)
        {
            entrada = controles.Jugador.Movimiento.ReadValue<Vector2>();
            boostActivo = controles.Jugador.Boost.IsPressed();
            disparar = permitirDisparoContinuo
                ? controles.Jugador.Disparar.IsPressed()
                : controles.Jugador.Disparar.WasPressedThisFrame();
        }

        int oleada = ObtenerOleadaActual();
        float factorOleada = 1f + (oleada - 1) * escaladoPotenciaPorOleada;
        float multVelocidadStacks = 1f + stacksVelocidad * (0.12f * factorOleada);
        float multBoost = boostActivo ? 1.35f : 1f;
        transform.position += new Vector3(entrada.x, entrada.y, 0f) * (velocidadActual * multVelocidadStacks * multBoost * Time.deltaTime);
        RestringirALimitesCamara();

        temporizadorDisparo -= Time.deltaTime;
        // Cadencia permanente acumulada durante la partida con tope controlado (>= 0.08s)
        float cadenciaActual = Mathf.Max(0.08f, cadenciaBasePartida * (1f - Mathf.Clamp(bonoCadenciaAcumulado, 0f, 0.62f)));
        if (disparar && temporizadorDisparo <= 0f)
        {
            DispararMisilLoro(oleada);
            temporizadorDisparo = cadenciaActual;
        }
    }

    private void RestringirALimitesCamara()
    {
        if (camara == null) camara = Camera.main;
        if (camara == null) return;

        float vertExtent = camara.orthographicSize;
        float horizExtent = vertExtent * Screen.width / Mathf.Max(1, Screen.height);

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, camara.transform.position.x - horizExtent + paddingX, camara.transform.position.x + horizExtent - paddingX);
        pos.y = Mathf.Clamp(pos.y, camara.transform.position.y - vertExtent + paddingY, camara.transform.position.y + vertExtent - paddingY);
        pos.z = 0f;
        transform.position = pos;
    }

    private void DispararMisilLoro(int oleada)
    {
        if (prefabProyectil == null) return;

        Vector3 spawnPos = puntoDisparo != null ? puntoDisparo.position : transform.position + Vector3.right * 0.8f;
        spawnPos.z = 0f;
        GameObject misil = Instantiate(prefabProyectil, spawnPos, Quaternion.identity);

        // El daño escala al acumular cadencia permanente y avanzar de oleada
        int bonusDanioStacks = stacksCadencia >= 2 ? 1 : 0;
        if (stacksCadencia >= 4 && oleada >= 3) bonusDanioStacks += 1;
        int danioFinal = danioDisparo + bonusDanioStacks;

        var entidad = misil.GetComponent<EnemigoUnificado>();
        if (entidad != null)
        {
            entidad.ConfigurarProyectilJugador(danioFinal, 16f, Vector2.right);
        }

        if (audioSource != null && clipDisparo != null) audioSource.PlayOneShot(clipDisparo);
    }

    public void RecibirDanioNave(int danio)
    {
        if (invulnerable || derrotado) return;

        // Escudo activo hasta recibir golpe: absorbe el daño y consume una carga con feedback visual claro
        if (stacksEscudo > 0 || escudoActivo)
        {
            stacksEscudo = Mathf.Max(0, stacksEscudo - 1);
            escudoActivo = stacksEscudo > 0;
            pulsoEscudo = 1.45f;

            if (GameManager.Instancia != null)
            {
                GameManager.Instancia.RegistrarMejorasPartida(stacksCadencia, bonoCadenciaAcumulado, stacksEscudo);
            }

            // Destello cian de absorción/rotura de escudo
            if (prefabExplosion != null)
            {
                GameObject rotura = Instantiate(prefabExplosion, transform.position, Quaternion.identity);
                rotura.transform.localScale *= 0.85f;
                var srRotura = rotura.GetComponent<SpriteRenderer>();
                if (srRotura != null) srRotura.color = new Color(0.30f, 0.94f, 1f, 0.95f);
            }

            ActualizarVisualEscudo();
            StartCoroutine(RutinaInvulnerabilidadNave(0.65f));
            ActualizarHUDNave(stacksEscudo > 0
                ? $"¡ESCUDO ABSORBIÓ GOLPE! (QUEDAN x{stacksEscudo})"
                : "¡ESCUDO ROTO! (DAÑO ABSORBIDO)");
            ActualizarEstadoMejorasUI();
            return;
        }

        saludActual = Mathf.Max(0, saludActual - danio);
        if (audioSource != null && clipDanio != null) audioSource.PlayOneShot(clipDanio);
        ActualizarHUDNave();

        if (saludActual <= 0)
        {
            derrotado = true;
            invulnerable = false;
            StopAllCoroutines();
            stacksCadencia = 0;
            bonoCadenciaAcumulado = 0f;
            stacksVelocidad = 0;
            tiempoVelocidad = 0f;
            stacksEscudo = 0;
            escudoActivo = false;
            ActualizarVisualEscudo();

            if (controles != null) controles.Jugador.Disable();
            if (col2D != null) col2D.enabled = false;
            SetRenderersActivos(false);

            if (prefabExplosion != null) Instantiate(prefabExplosion, transform.position, Quaternion.identity);

            // Detener oleadas y patrones del jefe de inmediato al entrar en Game Over
            if (BossInstancia != null) BossInstancia.DetenerAccionPorGameOver();

            ActualizarEstadoMejorasUI();

            // Game Over directo sin reaparición automática (resetea mejoras de partida en GameManager)
            if (GameManager.Instancia != null)
            {
                GameManager.Instancia.MostrarGameOver();
            }
            else if (GameManager.UIActual != null)
            {
                GameManager.UIActual.MostrarGameOverUI(0);
            }
        }
        else
        {
            StartCoroutine(RutinaInvulnerabilidadNave(tiempoInvulnerabilidad));
        }
    }

    public void DetenerAccionPorGameOver()
    {
        derrotado = true;
        enCombate = false;
        moverCamara = false;
        StopAllCoroutines();
        rutinaOleadasRuta = null;
        rutinaPatronesBoss = null;
    }

    private IEnumerator RutinaInvulnerabilidadNave(float duracion)
    {
        invulnerable = true;
        float t = 0f;
        while (t < duracion)
        {
            SetAlphaRenderers(0.3f);
            yield return new WaitForSeconds(0.1f);
            SetAlphaRenderers(1f);
            yield return new WaitForSeconds(0.1f);
            t += 0.2f;
        }
        SetAlphaRenderers(1f);
        invulnerable = false;
    }

    public void AplicarPowerUp(TipoEnemigo tipoPowerUp)
    {
        int oleada = ObtenerOleadaActual();
        float duracionEscalada = duracionBaseMejora + (oleada - 1) * 0.8f;
        int puntosEscalados = 50 + (oleada - 1) * 25;

        if (tipoPowerUp == TipoEnemigo.PowerUpCuracion)
        {
            int curacion = 1 + Mathf.FloorToInt(oleada * 0.5f);
            if (saludActual < saludMaxima)
            {
                saludActual = Mathf.Min(saludMaxima, saludActual + curacion);
                ActualizarHUDNave($"¡CURACIÓN +{curacion} (OLEADA {oleada})!");
            }
            else
            {
                // Si ya tiene vida al máximo, acumula velocidad temporal para que la mejora siempre sume valor
                stacksVelocidad = Mathf.Min(maxStacksMejora, stacksVelocidad + 1);
                tiempoVelocidad = duracionEscalada;
                ActualizarHUDNave($"¡VIDA LLENA -> VELOCIDAD x{stacksVelocidad}!");
            }
        }
        else if (tipoPowerUp == TipoEnemigo.PowerUpCadencia)
        {
            // Cadencia PERMANENTE durante toda la partida, acumulable y escalada por oleada con tope sano (62%)
            int topeStacksCadencia = Mathf.Max(5, maxStacksMejora);
            stacksCadencia = Mathf.Min(topeStacksCadencia, stacksCadencia + 1);
            float incrementoOleada = 0.12f + (oleada - 1) * 0.02f;
            bonoCadenciaAcumulado = Mathf.Min(0.62f, bonoCadenciaAcumulado + incrementoOleada);

            int pctTotal = Mathf.RoundToInt(bonoCadenciaAcumulado * 100f);
            string extraDmg = stacksCadencia >= 2 ? " +DAÑO" : "";
            ActualizarHUDNave($"¡CADENCIA PERMANENTE x{stacksCadencia} (+{pctTotal}%{extraDmg})!");
        }
        else if (tipoPowerUp == TipoEnemigo.PowerUpEscudo)
        {
            // Escudo PERMANENTE hasta recibir un golpe (acumulable hasta 3 cargas) + pulso visual claro
            int topeEscudo = Mathf.Max(3, maxStacksMejora);
            stacksEscudo = Mathf.Min(topeEscudo, stacksEscudo + 1);
            escudoActivo = true;
            pulsoEscudo = 1.4f;
            ActualizarVisualEscudo();
            ActualizarHUDNave($"¡ESCUDO ACTIVO (x{stacksEscudo}) — ABSORBE GOLPE!");
        }

        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.RegistrarMejorasPartida(stacksCadencia, bonoCadenciaAcumulado, stacksEscudo);
            GameManager.Instancia.SumarPuntos(puntosEscalados);
        }
        ActualizarEstadoMejorasUI();
    }

    private void CrearAuraVisualEscudo()
    {
        if (auraEscudoObj != null) return;

        if (spriteAuraEscudoCache == null)
        {
            const int tam = 96;
            Texture2D tex = new Texture2D(tam, tam, TextureFormat.RGBA32, false);
            float centro = (tam - 1) * 0.5f;
            float radioExt = centro;
            for (int y = 0; y < tam; y++)
            {
                for (int x = 0; x < tam; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(centro, centro)) / radioExt;
                    float alpha = 0f;
                    if (dist <= 1f)
                    {
                        if (dist >= 0.78f)
                        {
                            // Borde energético brillante
                            float t = 1f - Mathf.Abs(dist - 0.89f) / 0.11f;
                            alpha = Mathf.Clamp01(t) * 0.92f;
                        }
                        else
                        {
                            // Relleno translúcido suave
                            alpha = Mathf.Lerp(0.06f, 0.22f, dist / 0.78f);
                        }
                    }
                    tex.SetPixel(x, y, new Color(0.28f, 0.92f, 1f, alpha));
                }
            }
            tex.Apply();
            spriteAuraEscudoCache = Sprite.Create(tex, new Rect(0, 0, tam, tam), new Vector2(0.5f, 0.5f), 64f);
        }

        auraEscudoObj = new GameObject("AuraEscudoLoro");
        auraEscudoObj.transform.SetParent(transform, false);
        auraEscudoObj.transform.localPosition = Vector3.zero;
        auraEscudoObj.transform.localScale = new Vector3(1.65f, 1.65f, 1f);

        auraEscudoRenderer = auraEscudoObj.AddComponent<SpriteRenderer>();
        auraEscudoRenderer.sprite = spriteAuraEscudoCache;
        auraEscudoRenderer.sortingOrder = spriteRenderer != null ? spriteRenderer.sortingOrder + 2 : 10;
        auraEscudoObj.SetActive(false);
    }

    private void ActualizarVisualEscudo()
    {
        if (auraEscudoObj == null) return;
        bool visible = !derrotado && (stacksEscudo > 0 || escudoActivo);
        auraEscudoObj.SetActive(visible);
        if (visible && auraEscudoRenderer != null)
        {
            auraEscudoRenderer.color = stacksEscudo >= 2
                ? new Color(0.55f, 0.98f, 1f, 0.98f)
                : new Color(0.28f, 0.92f, 1f, 0.86f);
        }
    }

    public void ActualizarEstadoMejorasUI()
    {
        if (GameManager.UIActual == null) return;
        int oleada = ObtenerOleadaActual();

        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        if (stacksEscudo > 0)
        {
            sb.Append($"ESCUDO ACTIVO x{stacksEscudo}");
        }
        if (stacksCadencia > 0)
        {
            if (sb.Length > 0) sb.Append("  |  ");
            int pct = Mathf.RoundToInt(bonoCadenciaAcumulado * 100f);
            string dmgTag = stacksCadencia >= 2 ? " +DAÑO" : "";
            sb.Append($"CADENCIA x{stacksCadencia} (+{pct}% PERM{dmgTag})");
        }
        if (stacksVelocidad > 0 && tiempoVelocidad > 0f)
        {
            if (sb.Length > 0) sb.Append("  |  ");
            sb.Append($"VEL x{stacksVelocidad} ({Mathf.CeilToInt(tiempoVelocidad)}s)");
        }

        GameManager.UIActual.ActualizarEstadoMejorasEspacial(oleada, sb.ToString(), stacksEscudo > 0, stacksCadencia);
    }

    private void ActualizarHUDNave(string mensajeHito = "")
    {
        if (GameManager.UIActual != null)
        {
            int vidas = GameManager.Instancia != null ? GameManager.Instancia.Vidas : 3;
            int puntos = GameManager.Instancia != null ? GameManager.Instancia.Puntuacion : 0;
            float norm = saludMaxima > 0 ? (float)saludActual / saludMaxima : 1f;
            GameManager.UIActual.ActualizarHUDEspacial(vidas, puntos, norm, mensajeHito, saludActual, saludMaxima, stacksEscudo);
        }
    }

    private void SetRenderersActivos(bool activo)
    {
        if (renderers == null) return;
        for (int i = 0; i < renderers.Length; i++) if (renderers[i] != null) renderers[i].enabled = activo;
    }

    private void SetAlphaRenderers(float a)
    {
        if (renderers == null) return;
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null)
            {
                Color c = renderers[i].color;
                c.a = a;
                renderers[i].color = c;
            }
        }
    }

    #endregion

    #region Oleadas Estructuradas en Ruta (Orden Claro con Pausas)

    private float ObtenerSpawnXDerecha()
    {
        if (camara == null) camara = Camera.main;
        if (camara == null) return transform.position.x + 10f;
        float horizExtent = camara.orthographicSize * Screen.width / Mathf.Max(1, Screen.height);
        return camara.transform.position.x + horizExtent + 1.5f;
    }

    private IEnumerator RutinaOleadasEstructuradas()
    {
        yield return new WaitForSeconds(1.2f);
        int numeroOleada = 0;

        while (!activado && !derrotado)
        {
            numeroOleada++;
            oleadaActual = numeroOleada;
            int indiceCiclo = (numeroOleada - 1) % 5;
            // Ritmo interno ligeramente más exigente en ciclos avanzados sin saturar ni inflar vidas
            float multRitmo = Mathf.Max(0.78f, 1f - ((numeroOleada - 1) / 5) * 0.1f);
            float bonusVel = Mathf.Min(1.6f, ((numeroOleada - 1) / 5) * 0.65f);

            if (GameManager.Instancia != null) GameManager.Instancia.RegistrarOleada(numeroOleada);
            if (NaveInstancia != null) NaveInstancia.ActualizarEstadoMejorasUI();

            if (indiceCiclo == 0)
            {
                // OLEADA 1 — Escalera Mixta (Cojines ondulados en escalera + Cuchillos rápidos en los huecos)
                if (GameManager.UIActual != null) GameManager.UIActual.MostrarBannerOleada($"OLEADA {numeroOleada}: ESCALERA MIXTA");
                float[] alturasCojin = { 2.6f, 0.9f, -0.9f, -2.6f };
                for (int i = 0; i < alturasCojin.Length && !activado && !derrotado; i++)
                {
                    InstanciarEnemigoRuta(prefabCojin, alturasCojin[i], Vector2.left * (6.4f + bonusVel));
                    if (i == 1)
                    {
                        InstanciarEnemigoRuta(prefabCuchillo, 1.7f, Vector2.left * (11.2f + bonusVel));
                    }
                    else if (i == 2)
                    {
                        InstanciarEnemigoRuta(prefabCuchillo, -1.7f, Vector2.left * (11.2f + bonusVel));
                    }
                    yield return new WaitForSeconds(0.42f * multRitmo);
                }
            }
            else if (indiceCiclo == 1)
            {
                // OLEADA 2 — Carriles Alternos (Cuchillos por carriles + Chanclas escolta en ángulo)
                if (GameManager.UIActual != null) GameManager.UIActual.MostrarBannerOleada($"OLEADA {numeroOleada}: CARRILES Y ESCOLTA");
                float[] salvaA = { 2.6f, 0.0f, -2.6f };
                for (int i = 0; i < salvaA.Length && !activado && !derrotado; i++)
                {
                    InstanciarEnemigoRuta(prefabCuchillo, salvaA[i], Vector2.left * (11.4f + bonusVel));
                }
                if (!activado && !derrotado)
                {
                    InstanciarEnemigoRuta(prefabChancla, 1.4f, new Vector2(-1f, -0.11f).normalized * (7.2f + bonusVel));
                    InstanciarEnemigoRuta(prefabChancla, -1.4f, new Vector2(-1f, 0.11f).normalized * (7.2f + bonusVel));
                }
                yield return new WaitForSeconds(1.0f * multRitmo);

                if (!activado && !derrotado)
                {
                    InstanciarEnemigoRuta(prefabCuchillo, 1.3f, Vector2.left * (11.6f + bonusVel));
                    InstanciarEnemigoRuta(prefabCuchillo, -1.3f, Vector2.left * (11.6f + bonusVel));
                    InstanciarEnemigoRuta(prefabChancla, 0.0f, Vector2.left * (7.5f + bonusVel));
                }
            }
            else if (indiceCiclo == 2)
            {
                // OLEADA 3 — Pinza y Abanico (Pinza de Cojines convergentes + Abanico angular de Chanclas)
                if (GameManager.UIActual != null) GameManager.UIActual.MostrarBannerOleada($"OLEADA {numeroOleada}: PINZA Y ABANICO");
                if (!activado && !derrotado)
                {
                    InstanciarEnemigoRuta(prefabCojin, 2.7f, new Vector2(-1f, -0.06f).normalized * (6.5f + bonusVel));
                    InstanciarEnemigoRuta(prefabCojin, -2.7f, new Vector2(-1f, 0.06f).normalized * (6.5f + bonusVel));
                }
                yield return new WaitForSeconds(0.45f * multRitmo);

                if (!activado && !derrotado)
                {
                    InstanciarEnemigoRuta(prefabChancla, 0.0f, new Vector2(-1f, 0.18f).normalized * (7.4f + bonusVel));
                    InstanciarEnemigoRuta(prefabChancla, 0.0f, Vector2.left * (7.6f + bonusVel));
                    InstanciarEnemigoRuta(prefabChancla, 0.0f, new Vector2(-1f, -0.18f).normalized * (7.4f + bonusVel));
                }
                yield return new WaitForSeconds(0.45f * multRitmo);

                if (!activado && !derrotado)
                {
                    InstanciarEnemigoRuta(prefabCojin, 1.5f, Vector2.left * (6.6f + bonusVel));
                    InstanciarEnemigoRuta(prefabCojin, -1.5f, Vector2.left * (6.6f + bonusVel));
                }
            }
            else if (indiceCiclo == 3)
            {
                // OLEADA 4 — Asalto Zig-Zag (Trío combinado escalonado: Chanclas + Cojines + Cuchillos)
                if (GameManager.UIActual != null) GameManager.UIActual.MostrarBannerOleada($"OLEADA {numeroOleada}: ASALTO ZIG-ZAG");
                if (!activado && !derrotado)
                {
                    InstanciarEnemigoRuta(prefabChancla, 2.2f, new Vector2(-1f, -0.1f).normalized * (7.4f + bonusVel));
                    InstanciarEnemigoRuta(prefabCuchillo, -2.2f, Vector2.left * (11.5f + bonusVel));
                }
                yield return new WaitForSeconds(0.55f * multRitmo);

                if (!activado && !derrotado)
                {
                    InstanciarEnemigoRuta(prefabCojin, 0.0f, Vector2.left * (6.7f + bonusVel));
                    InstanciarEnemigoRuta(prefabCuchillo, 2.6f, Vector2.left * (11.6f + bonusVel));
                    InstanciarEnemigoRuta(prefabCuchillo, -2.6f, Vector2.left * (11.6f + bonusVel));
                }
                yield return new WaitForSeconds(0.55f * multRitmo);

                if (!activado && !derrotado)
                {
                    InstanciarEnemigoRuta(prefabChancla, -2.0f, new Vector2(-1f, 0.1f).normalized * (7.4f + bonusVel));
                    InstanciarEnemigoRuta(prefabCojin, 2.0f, Vector2.left * (6.7f + bonusVel));
                    InstanciarEnemigoRuta(prefabCuchillo, 0.0f, Vector2.left * (11.8f + bonusVel));
                }
            }
            else
            {
                // OLEADA 5 — Formación de Élite (V Mixta con Chanclas en ángulo y alas de Cojín + Barrido de Cuchillos)
                if (GameManager.UIActual != null) GameManager.UIActual.MostrarBannerOleada($"OLEADA {numeroOleada}: FORMACIÓN DE ÉLITE");
                if (!activado && !derrotado)
                {
                    InstanciarEnemigoRuta(prefabChancla, 0.0f, Vector2.left * (7.6f + bonusVel));
                }
                yield return new WaitForSeconds(0.32f * multRitmo);

                if (!activado && !derrotado)
                {
                    InstanciarEnemigoRuta(prefabCojin, 1.6f, Vector2.left * (6.6f + bonusVel));
                    InstanciarEnemigoRuta(prefabCojin, -1.6f, Vector2.left * (6.6f + bonusVel));
                }
                yield return new WaitForSeconds(0.32f * multRitmo);

                if (!activado && !derrotado)
                {
                    InstanciarEnemigoRuta(prefabChancla, 2.9f, new Vector2(-1f, -0.13f).normalized * (7.5f + bonusVel));
                    InstanciarEnemigoRuta(prefabChancla, -2.9f, new Vector2(-1f, 0.13f).normalized * (7.5f + bonusVel));
                }
                yield return new WaitForSeconds(0.85f * multRitmo);

                if (!activado && !derrotado)
                {
                    InstanciarEnemigoRuta(prefabCuchillo, 1.8f, Vector2.left * (11.8f + bonusVel));
                    InstanciarEnemigoRuta(prefabCuchillo, 0.0f, Vector2.left * (11.8f + bonusVel));
                    InstanciarEnemigoRuta(prefabCuchillo, -1.8f, Vector2.left * (11.8f + bonusVel));
                }
            }

            // Pausa clara entre oleadas para respirar, esquivar y reposicionarse
            float pausa = Mathf.Max(2.15f, intervaloSpawnOleadas);
            yield return new WaitForSeconds(pausa);
        }
    }

    private void InstanciarEnemigoRuta(GameObject prefab, float y, Vector2 vel)
    {
        if (prefab == null) return;
        Vector3 pos = new Vector3(ObtenerSpawnXDerecha(), y, 0f);
        GameObject obj = Instantiate(prefab, pos, Quaternion.identity);
        var e = obj.GetComponent<EnemigoUnificado>();
        if (e != null)
        {
            e.ConfigurarProyectilEnemigo(vel);
            e.AplicarEscaladoPorOleada(oleadaActual);
            e.AsegurarDropsAlMorir(prefabPowerUpVida, prefabPowerUpCadencia);
        }
    }

    #endregion

    #region Lógica de BossAbuelo (Patrones Progresivos y Daño Fiable)

    private void ActualizarCamaraYMovimientoBoss()
    {
        if (moverCamara)
        {
            if (camara == null) camara = Camera.main;
            if (camara != null)
            {
                if (camara.transform.position.x < posXActivacion)
                {
                    camara.transform.position += Vector3.right * (velocidadCamara * Time.deltaTime);
                    Vector3 posCam = camara.transform.position;
                    posCam.z = -10f;
                    camara.transform.position = posCam;
                }
                else if (!activado)
                {
                    activado = true;
                    if (rutinaOleadasRuta != null) StopCoroutine(rutinaOleadasRuta);
                    StartCoroutine(RutinaEntradaBoss());
                }
            }
        }

        if (enCombate)
        {
            GarantizarOrientacionBossHaciaElLoro();

            // Fase 2 (<= 50% vida) acelera suavemente el movimiento vertical e inclinación sin alterar escala ni collider
            float multVel = faseBoss >= 2 ? 1.48f : 1.0f;
            float multAmp = faseBoss >= 2 ? 1.25f : 1.0f;
            float multInc = faseBoss >= 2 ? 1.35f : 1.0f;

            faseOscilacionBoss += Time.deltaTime * (velocidadOscilacion * multVel);
            float offsetY = Mathf.Sin(faseOscilacionBoss) * (amplitudOscilacion * multAmp);
            transform.position = new Vector3(posXObjetivoCombate, posYInicial + offsetY, 0f);

            float inclinacionZ = Mathf.Cos(faseOscilacionBoss) * (inclinacionMaxZ * multInc);
            transform.rotation = Quaternion.Euler(0f, 0f, inclinacionZ);
        }
    }

    private void GarantizarOrientacionBossHaciaElLoro()
    {
        // Señor.png mira nativamente hacia la izquierda (hacia el loro); flipX = false y escala constante
        if (spriteRenderer != null) spriteRenderer.flipX = false;
        transform.localScale = Vector3.one;
    }

    private IEnumerator RutinaEntradaBoss()
    {
        moverCamara = false;
        faseBoss = 1;
        vidaMaximaFaseActual = Mathf.Max(1, vidaMaximaBoss);
        vidaBoss = vidaMaximaFaseActual;

        Vector3 posInicio = transform.position;
        Vector3 posDestino = new Vector3(posXObjetivoCombate, posYInicial, 0f);

        if (GameManager.UIActual != null)
        {
            GameManager.UIActual.MostrarBannerOleada("¡JEFE FINAL: EL ABUELO — FASE 1 / 2!");
            GameManager.UIActual.ConfigurarBarraBoss("EL ABUELO", vidaBoss, vidaMaximaFaseActual, true, 1);
        }

        float t = 0f;
        while (t < duracionEntrada && !derrotado)
        {
            t += Time.deltaTime;
            float norm = Mathf.SmoothStep(0f, 1f, t / duracionEntrada);
            transform.position = Vector3.Lerp(posInicio, posDestino, norm);
            yield return null;
        }

        if (!derrotado)
        {
            transform.position = posDestino;
            faseOscilacionBoss = 0f;
            enCombate = true;
            rutinaPatronesBoss = StartCoroutine(RutinaPatronesBoss());
        }
    }

    private IEnumerator RutinaPatronesBoss()
    {
        yield return new WaitForSeconds(0.8f);
        int pasoPatronFase1 = 0;
        int pasoPatronFase2 = 0;

        while (enCombate && !derrotado)
        {
            if (enTransicionFaseBoss)
            {
                yield return null;
                continue;
            }

            ataquesActivos.RemoveAll(item => item == null);

            Transform pSup = puntoDisparoSuperior ?? transform;
            Transform pMed = puntoDisparoMedio ?? puntoDisparoFrontal ?? transform;
            Transform pInf = puntoDisparoInferior ?? transform;
            Transform pFront = puntoDisparoFrontal ?? pMed;

            if (faseBoss == 1)
            {
                // FASE 1 DEL BOSS (como la versión anterior): ritmo claro, medido y oleadas estructuradas
                pasoPatronFase1++;
                int patron = (pasoPatronFase1 - 1) % 3;
                if (patron == 0)
                {
                    // Escalera de 3 cojines ondulados
                    DispararAtaqueBoss(prefabCojin, new Vector3(pFront.position.x, 2.2f, 0f), Vector2.left * 6.3f);
                    yield return new WaitForSeconds(0.36f);
                    if (!enCombate || enTransicionFaseBoss) continue;
                    DispararAtaqueBoss(prefabCojin, new Vector3(pFront.position.x, 0.0f, 0f), Vector2.left * 6.3f);
                    yield return new WaitForSeconds(0.36f);
                    if (!enCombate || enTransicionFaseBoss) continue;
                    DispararAtaqueBoss(prefabCojin, new Vector3(pFront.position.x, -2.2f, 0f), Vector2.left * 6.3f);
                }
                else if (patron == 1)
                {
                    // Salva alterna de cuchillos rectos por carriles
                    DispararAtaqueBoss(prefabCuchillo, new Vector3(pFront.position.x, 2.3f, 0f), Vector2.left * 10.4f);
                    DispararAtaqueBoss(prefabCuchillo, new Vector3(pFront.position.x, 0.0f, 0f), Vector2.left * 10.4f);
                    DispararAtaqueBoss(prefabCuchillo, new Vector3(pFront.position.x, -2.3f, 0f), Vector2.left * 10.4f);
                    yield return new WaitForSeconds(0.75f);
                    if (!enCombate || enTransicionFaseBoss) continue;
                    DispararAtaqueBoss(prefabCuchillo, new Vector3(pSup.position.x, 1.2f, 0f), Vector2.left * 10.6f);
                    DispararAtaqueBoss(prefabCuchillo, new Vector3(pInf.position.x, -1.2f, 0f), Vector2.left * 10.6f);
                }
                else
                {
                    // Abanico moderado de 3 chanclas giratorias
                    DispararAtaqueBoss(prefabChancla, pSup.position, new Vector2(-1f, 0.16f).normalized * 7.2f);
                    DispararAtaqueBoss(prefabChancla, pFront.position, Vector2.left * 7.4f);
                    DispararAtaqueBoss(prefabChancla, pInf.position, new Vector2(-1f, -0.16f).normalized * 7.2f);
                }
                yield return new WaitForSeconds(1.80f);
            }
            else
            {
                // FASE 2 DEL BOSS (más vida y oleadas más complejas: 4 formaciones tácticas combinadas)
                pasoPatronFase2++;
                int patron = (pasoPatronFase2 - 1) % 4;
                if (patron == 0)
                {
                    // Patrón 1: Pinza convergente de cojines + Salva alterna de cuchillos y chancla central
                    DispararAtaqueBoss(prefabCojin, new Vector3(pFront.position.x, 2.6f, 0f), new Vector2(-1f, -0.08f).normalized * 7.0f);
                    DispararAtaqueBoss(prefabCojin, new Vector3(pFront.position.x, -2.6f, 0f), new Vector2(-1f, 0.08f).normalized * 7.0f);
                    DispararAtaqueBoss(prefabCuchillo, new Vector3(pFront.position.x, 2.2f, 0f), Vector2.left * 12.0f);
                    DispararAtaqueBoss(prefabCuchillo, new Vector3(pFront.position.x, 0.0f, 0f), Vector2.left * 12.2f);
                    DispararAtaqueBoss(prefabCuchillo, new Vector3(pFront.position.x, -2.2f, 0f), Vector2.left * 12.0f);
                    yield return new WaitForSeconds(0.45f);
                    if (!enCombate) break;
                    DispararAtaqueBoss(prefabCuchillo, new Vector3(pFront.position.x, 1.1f, 0f), Vector2.left * 12.2f);
                    DispararAtaqueBoss(prefabCuchillo, new Vector3(pFront.position.x, -1.1f, 0f), Vector2.left * 12.2f);
                    DispararAtaqueBoss(prefabChancla, new Vector3(pFront.position.x, 0.0f, 0f), Vector2.left * 8.4f);
                }
                else if (patron == 1)
                {
                    // Patrón 2: Doble abanico cruzado de chanclas + cojines escolta interiores
                    DispararAtaqueBoss(prefabChancla, new Vector3(pFront.position.x, 0.0f, 0f), new Vector2(-1f, 0.20f).normalized * 8.1f);
                    DispararAtaqueBoss(prefabChancla, new Vector3(pFront.position.x, 0.0f, 0f), Vector2.left * 8.4f);
                    DispararAtaqueBoss(prefabChancla, new Vector3(pFront.position.x, 0.0f, 0f), new Vector2(-1f, -0.20f).normalized * 8.1f);
                    yield return new WaitForSeconds(0.48f);
                    if (!enCombate) break;
                    DispararAtaqueBoss(prefabCojin, new Vector3(pFront.position.x, 1.5f, 0f), Vector2.left * 6.9f);
                    DispararAtaqueBoss(prefabCojin, new Vector3(pFront.position.x, -1.5f, 0f), Vector2.left * 6.9f);
                    DispararAtaqueBoss(prefabChancla, new Vector3(pFront.position.x, 2.7f, 0f), new Vector2(-1f, -0.14f).normalized * 8.2f);
                    DispararAtaqueBoss(prefabChancla, new Vector3(pFront.position.x, -2.7f, 0f), new Vector2(-1f, 0.14f).normalized * 8.2f);
                }
                else if (patron == 2)
                {
                    // Patrón 3: Asalto Zig-Zag combinado en 3 tiempos (Chanclas + Cuchillos + Cojines)
                    DispararAtaqueBoss(prefabChancla, new Vector3(pFront.position.x, 2.4f, 0f), new Vector2(-1f, -0.11f).normalized * 8.1f);
                    DispararAtaqueBoss(prefabCuchillo, new Vector3(pFront.position.x, -2.2f, 0f), Vector2.left * 12.2f);
                    yield return new WaitForSeconds(0.38f);
                    if (!enCombate) break;
                    DispararAtaqueBoss(prefabCojin, new Vector3(pFront.position.x, 0.0f, 0f), Vector2.left * 7.0f);
                    DispararAtaqueBoss(prefabCuchillo, new Vector3(pFront.position.x, 2.5f, 0f), Vector2.left * 12.2f);
                    DispararAtaqueBoss(prefabCuchillo, new Vector3(pFront.position.x, -2.5f, 0f), Vector2.left * 12.2f);
                    yield return new WaitForSeconds(0.38f);
                    if (!enCombate) break;
                    DispararAtaqueBoss(prefabChancla, new Vector3(pFront.position.x, -2.2f, 0f), new Vector2(-1f, 0.11f).normalized * 8.1f);
                    DispararAtaqueBoss(prefabCojin, new Vector3(pFront.position.x, 2.1f, 0f), Vector2.left * 7.0f);
                    DispararAtaqueBoss(prefabCuchillo, new Vector3(pFront.position.x, 0.0f, 0f), Vector2.left * 12.4f);
                }
                else
                {
                    // Patrón 4: Formación en V mixta + Barrido rápido de 3 cuchillos
                    DispararAtaqueBoss(prefabChancla, new Vector3(pFront.position.x, 0.0f, 0f), Vector2.left * 8.4f);
                    yield return new WaitForSeconds(0.24f);
                    if (!enCombate) break;
                    DispararAtaqueBoss(prefabCojin, new Vector3(pFront.position.x, 1.5f, 0f), Vector2.left * 7.0f);
                    DispararAtaqueBoss(prefabCojin, new Vector3(pFront.position.x, -1.5f, 0f), Vector2.left * 7.0f);
                    yield return new WaitForSeconds(0.24f);
                    if (!enCombate) break;
                    DispararAtaqueBoss(prefabChancla, new Vector3(pFront.position.x, 2.8f, 0f), new Vector2(-1f, -0.14f).normalized * 8.2f);
                    DispararAtaqueBoss(prefabChancla, new Vector3(pFront.position.x, -2.8f, 0f), new Vector2(-1f, 0.14f).normalized * 8.2f);
                    yield return new WaitForSeconds(0.55f);
                    if (!enCombate) break;
                    DispararAtaqueBoss(prefabCuchillo, new Vector3(pFront.position.x, 1.8f, 0f), Vector2.left * 12.4f);
                    DispararAtaqueBoss(prefabCuchillo, new Vector3(pFront.position.x, 0.0f, 0f), Vector2.left * 12.4f);
                    DispararAtaqueBoss(prefabCuchillo, new Vector3(pFront.position.x, -1.8f, 0f), Vector2.left * 12.4f);
                }
                yield return new WaitForSeconds(1.22f);
            }
        }
    }

    private void DispararAtaqueBoss(GameObject prefab, Vector3 pos, Vector2 velocidad)
    {
        if (prefab == null) return;
        pos.z = 0f;
        GameObject proj = Instantiate(prefab, pos, Quaternion.identity);
        ataquesActivos.Add(proj);

        var entidad = proj.GetComponent<EnemigoUnificado>();
        if (entidad != null)
        {
            entidad.ConfigurarProyectilEnemigo(velocidad);
            // Escalado moderado sin inflar la vida de los proyectiles/enemigos normales
            int nivelEscalado = faseBoss >= 2 ? Mathf.Min(Mathf.Max(oleadaActual, 3), 4) : Mathf.Min(Mathf.Max(oleadaActual, 1), 3);
            entidad.AplicarEscaladoPorOleada(nivelEscalado);
            entidad.AsegurarDropsAlMorir(prefabPowerUpVida, prefabPowerUpCadencia);
        }
    }

    public void RecibirDanioBoss(int danio, Vector3? puntoImpacto = null)
    {
        if (derrotado || enTransicionFaseBoss || (!enCombate && !activado)) return;

        vidaBoss = Mathf.Max(0, vidaBoss - danio);
        if (GameManager.Instancia != null) GameManager.Instancia.SumarPuntos(puntosPorImpacto);

        if (GameManager.UIActual != null)
        {
            GameManager.UIActual.ActualizarVidaBoss(vidaBoss, vidaMaximaFaseActual, faseBoss, "EL ABUELO");
        }

        // Destello visual limpio de impacto (sin quedarse rojo atascado ante disparos rápidos)
        if (rutinaFlashBoss != null) StopCoroutine(rutinaFlashBoss);
        rutinaFlashBoss = StartCoroutine(FlashDanioBoss());

        // Chispa breve en el punto del impacto
        if (prefabExplosion != null && puntoImpacto.HasValue)
        {
            GameObject chispa = Instantiate(prefabExplosion, puntoImpacto.Value, Quaternion.identity);
            chispa.transform.localScale *= 0.42f;
        }

        if (vidaBoss <= 0)
        {
            if (faseBoss == 1)
            {
                // Completada Fase 1 -> Activar Fase 2 con reserva ampliada de vida y oleadas más complejas
                faseBoss = 2;
                StartCoroutine(RutinaTransicionFase2Boss());
                return;
            }

            // Derrota definitiva al vaciar la vida de Fase 2
            derrotado = true;
            enCombate = false;
            enTransicionFaseBoss = false;
            if (rutinaPatronesBoss != null) StopCoroutine(rutinaPatronesBoss);
            if (GameManager.UIActual != null) GameManager.UIActual.OcultarBarraBoss();
            if (GameManager.Instancia != null) GameManager.Instancia.SumarPuntos(puntosPorDerrota);
            StartCoroutine(RutinaDerrotaBoss());
        }
    }

    private IEnumerator RutinaTransicionFase2Boss()
    {
        enTransicionFaseBoss = true;
        GarantizarOrientacionBossHaciaElLoro();

        // Calcular la reserva ampliada de vida para Fase 2 (ej. 75 * 1.4 = 105 HP)
        int nuevaVidaMaxFase2 = Mathf.Max(
            vidaMaximaBoss + 20,
            Mathf.RoundToInt(vidaMaximaBoss * multiplicadorVidaFase2) + bonusVidaFijoFase2
        );
        vidaMaximaFaseActual = nuevaVidaMaxFase2;
        vidaBoss = 0;

        if (GameManager.UIActual != null)
        {
            GameManager.UIActual.MostrarBannerOleada($"¡FASE 2 DEL ABUELO! ¡+{nuevaVidaMaxFase2} HP Y OLEADAS COMBINADAS!");
            GameManager.UIActual.ConfigurarBarraBoss("EL ABUELO", 0, vidaMaximaFaseActual, true, 2);
        }

        // Relleno visual progresivo de la barra de Fase 2 + estallido de furia manteniendo escala constante y collider
        float duracionRecarga = 0.85f;
        float t = 0f;
        float timerChispa = 0f;
        while (t < duracionRecarga && !derrotado)
        {
            t += Time.deltaTime;
            timerChispa += Time.deltaTime;
            float n = Mathf.Clamp01(t / duracionRecarga);
            vidaBoss = Mathf.RoundToInt(Mathf.Lerp(0f, vidaMaximaFaseActual, n));

            if (GameManager.UIActual != null)
            {
                GameManager.UIActual.ActualizarVidaBoss(vidaBoss, vidaMaximaFaseActual, 2, "EL ABUELO");
            }

            if (spriteRenderer != null)
            {
                bool pulso = Mathf.FloorToInt(t * 14f) % 2 == 0;
                spriteRenderer.color = pulso ? new Color(1f, 0.35f, 0.15f, 1f) : new Color(1f, 0.84f, 0.78f, 1f);
            }

            if (timerChispa >= 0.24f && prefabExplosion != null)
            {
                timerChispa = 0f;
                Vector3 off = new Vector3(Random.Range(-1.1f, 1.1f), Random.Range(-1.3f, 1.3f), 0f);
                GameObject aura = Instantiate(prefabExplosion, transform.position + off, Quaternion.identity);
                aura.transform.localScale *= 0.72f;
            }

            yield return null;
        }

        if (!derrotado)
        {
            vidaBoss = vidaMaximaFaseActual;
            if (spriteRenderer != null) spriteRenderer.color = new Color(1f, 0.84f, 0.78f, 1f);
            if (GameManager.UIActual != null)
            {
                GameManager.UIActual.ConfigurarBarraBoss("EL ABUELO", vidaBoss, vidaMaximaFaseActual, true, 2);
            }
            enTransicionFaseBoss = false;
        }
    }

    private IEnumerator FlashDanioBoss()
    {
        Color colorBaseFase = faseBoss >= 2 ? new Color(1f, 0.84f, 0.78f, 1f) : Color.white;
        if (spriteRenderer != null)
        {
            spriteRenderer.color = new Color(1f, 0.25f, 0.25f, 1f);
            yield return new WaitForSeconds(0.06f);
            spriteRenderer.color = new Color(1f, 0.85f, 0.85f, 1f);
            yield return new WaitForSeconds(0.05f);
            spriteRenderer.color = colorBaseFase;
        }
        rutinaFlashBoss = null;
    }

    public void PausarParaTransicionVictoria()
    {
        derrotado = true;
        invulnerable = true;
        if (controles != null) controles.Jugador.Disable();
        if (col2D != null) col2D.enabled = false;
    }

    private IEnumerator RutinaDerrotaBoss()
    {
        if (NaveInstancia != null) NaveInstancia.PausarParaTransicionVictoria();
        for (int i = 0; i < ataquesActivos.Count; i++)
        {
            if (ataquesActivos[i] != null) Destroy(ataquesActivos[i]);
        }
        ataquesActivos.Clear();

        if (GameManager.UIActual != null) GameManager.UIActual.MostrarBannerOleada("¡ABUELO DERROTADO!");

        for (int i = 0; i < 6; i++)
        {
            Vector3 offset = new Vector3(Random.Range(-1.6f, 1.6f), Random.Range(-1.8f, 1.8f), 0f);
            if (prefabExplosion != null) Instantiate(prefabExplosion, transform.position + offset, Quaternion.identity);
            yield return new WaitForSeconds(0.26f);
        }

        if (spriteRenderer != null) spriteRenderer.enabled = false;
        if (col2D != null) col2D.enabled = false;

        yield return new WaitForSeconds(0.75f);

        // Secuencia narrativa post-boss: Intro4 -> Intro5 -> Intro6 -> Vídeo -> FasePlataformas
        if (GameManager.UIActual != null && GameManager.UIActual.IniciarSecuenciaTransicionPostBoss())
        {
            yield break;
        }

        if (GameManager.Instancia != null) GameManager.Instancia.CargarFasePlataformas();
        else UnityEngine.SceneManagement.SceneManager.LoadScene("FasePlataformas");
    }

    #endregion

    #region Colisiones (Trigger 2D)

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (derrotado) return;

        if (rol == RolFase1.NaveLoro)
        {
            var entidad = other.GetComponent<EnemigoUnificado>();
            if (entidad != null)
            {
                if (entidad.EsProyectilJugador || entidad.Tipo == TipoEnemigo.ExplosionVisual) return;

                if (entidad.EsPowerUp)
                {
                    AplicarPowerUp(entidad.Tipo);
                    Destroy(entidad.gameObject);
                    return;
                }

                if (!invulnerable)
                {
                    RecibirDanioNave(entidad.DanioAlJugador);
                    entidad.ImpactarYDestruir();
                }
                return;
            }

            if (!invulnerable)
            {
                var otro = other.GetComponent<Fase1_Manager>();
                if (otro != null && otro.Rol == RolFase1.BossAbuelo)
                {
                    RecibirDanioNave(1);
                }
            }
        }
        else // RolFase1.BossAbuelo
        {
            var entidad = other.GetComponent<EnemigoUnificado>();
            if (entidad != null && entidad.EsProyectilJugador && !entidad.YaImpactado && PuedeRecibirDanioBoss)
            {
                Vector3 punto = other.transform.position;
                entidad.ImpactarYDestruir();
                RecibirDanioBoss(entidad.DanioAlJugador, punto);
            }
        }
    }

    #endregion
}
