using System.Collections;
using UnityEngine;

public enum TipoEnemigo
{
    // Proyectiles del jugador, Power-Ups y efectos (0..6)
    MisilJugador,         // 0: Proyectil del loro (visible hasta el borde derecho de pantalla)
    ProyectilInfrarrojo,  // 1: Señal infrarroja del mando en Fase 2
    ProyectilOndaTV,      // 2: Onda TV perforante del mando en Fase 2
    PowerUpCuracion,      // 3: Power-up de curación en Fase 1
    PowerUpCadencia,      // 4: Power-up de cadencia rápida en Fase 1
    PowerUpEscudo,        // 5: Power-up de escudo en Fase 1
    ExplosionVisual,      // 6: Efecto de explosión que escala, desvanece y se destruye

    // Enemigos de Fase 1 (7..9)
    CojinVolador,         // 7: Cojín volador con trayectoria ondulada
    CuchilloRecto,        // 8: Cuchillo volando recto sin girar
    ChanclaGiratoria,     // 9: Chancla voladora girando continuamente

    // Basura de sofá y guardián de Fase 2 (10..18)
    PelusaBasica,         // 10: Pelusa patrullando horizontalmente
    PelusaSaltarina,      // 11: Pelusa con saltos periódicos
    MigaRodante,          // 12: Miga/palomita/chapa rodante
    ChiclePegajoso,       // 13: Chicle peligroso estático/pulsante
    MonedaEnemiga,        // 14: Moneda antigua hostil rodante
    AcaroVolador,         // 15: Ácaro con vuelo oscilante
    AcaroEmboscador,      // 16: Ácaro que cae en picado cuando pasa el mando
    ClipPeligro,          // 17: Clip metálico que cae desde arriba
    ReyPelusaBoss,        // 18: Mini-jefe guardián final del sofá
    ChincheSofa           // 19: Nuevo bicho/chinche de grieta de sofá (patrulla + embestida corta)
}

/// <summary>
/// Script 5/5: Controlador unificado para todos los enemigos de Fase 1 (cojines, cuchillos rectos sin girar,
/// chanclas girando), basura de sofá y guardián de Fase 2 (pelusas, migas rodantes, chicles, monedas,
/// ácaros, clips y mini-jefe final), además de proyectiles del jugador con detección anti-túnel,
/// power-ups y explosiones.
/// </summary>
public class EnemigoUnificado : MonoBehaviour
{
    [Header("Tipo de Enemigo / Proyectil")]
    [SerializeField] private TipoEnemigo tipo = TipoEnemigo.PelusaBasica;

    [Header("Salud y Puntuación")]
    [SerializeField] private int vida = 1;
    [SerializeField] private int danioAlJugador = 1;
    [SerializeField] private int puntosAlMorir = 50;

    [Header("Escalado de Vida por Oleada / Tramo")]
    [SerializeField] private bool escalarVidaPorOleada = true;
    [SerializeField] [Range(0f, 1.0f)] private float incrementoVidaPorOleada = 0.15f;
    [SerializeField] private int bonusVidaFijoPorOleada = 0;
    [SerializeField] private float multiplicadorVidaMaximo = 1.75f;

    [Header("Cinemática y Movimiento")]
    [SerializeField] private float velocidad = 4.0f;
    [SerializeField] private Vector2 direccion = Vector2.left;
    [SerializeField] private float rangoPatrulla = 4.0f;
    [SerializeField] private float velocidadRotacion = 360f;
    [SerializeField] private float amplitudOnda = 1.2f;
    [SerializeField] private float frecuenciaOnda = 3.0f;

    [Header("Efectos y Drops (Solo al Morir)")]
    [SerializeField] private GameObject prefabExplosion;
    [SerializeField] [Range(0f, 1f)] private float probabilidadDrop = 0.22f;
    [SerializeField] [Range(0.1f, 1f)] private float topeProbabilidadDrop = 0.45f;
    [SerializeField] private GameObject prefabDrop;
    [SerializeField] private GameObject prefabDropSecundario;

    private Vector3 posInicial;
    private Vector3 posBaseMovimiento;
    private Rigidbody2D rb;
    private Collider2D col2D;
    private SpriteRenderer spriteRenderer;
    private bool mirandoDerecha = false;
    private float cooldownGiro = 0f;
    private float desplazamientoVolador = 0f;
    private float signoVolador = 1f;
    private float temporizadorSalto = 0f;
    private bool emboscadaDisparada = false;
    private bool yaImpactado = false;
    private bool yaMuerto = false;
    private bool escaladoAplicado = false;
    private int vidaBaseOriginal = 1;
    private int vidaMaximaInicial = 1;
    private Coroutine rutinaFlash;
    private readonly System.Collections.Generic.HashSet<GameObject> objetivosImpactados = new System.Collections.Generic.HashSet<GameObject>();

    public TipoEnemigo Tipo => tipo;
    public int DanioAlJugador => danioAlJugador;
    public int Vida => vida;
    public bool YaImpactado => yaImpactado;
    public bool YaMuerto => yaMuerto;
    public bool EsProyectilJugador => tipo == TipoEnemigo.MisilJugador ||
                                      tipo == TipoEnemigo.ProyectilInfrarrojo ||
                                      tipo == TipoEnemigo.ProyectilOndaTV;
    public bool EsPowerUp => tipo == TipoEnemigo.PowerUpCuracion ||
                             tipo == TipoEnemigo.PowerUpCadencia ||
                             tipo == TipoEnemigo.PowerUpEscudo;
    public bool EsEnemigoTerrestre => tipo == TipoEnemigo.PelusaBasica ||
                                      tipo == TipoEnemigo.PelusaSaltarina ||
                                      tipo == TipoEnemigo.MigaRodante ||
                                      tipo == TipoEnemigo.MonedaEnemiga ||
                                      tipo == TipoEnemigo.ReyPelusaBoss ||
                                      tipo == TipoEnemigo.ChincheSofa;

    private void Awake()
    {
        posInicial = transform.position;
        posBaseMovimiento = posInicial;
        rb = GetComponent<Rigidbody2D>();
        col2D = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        vidaBaseOriginal = Mathf.Max(1, vida);
        vidaMaximaInicial = vidaBaseOriginal;

        // Garantizar contactos cinemáticos continuos en proyectiles del jugador para que nunca atraviesen al Boss, mosquitos ni paredes
        if (EsProyectilJugador && rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.useFullKinematicContacts = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
            rb.constraints |= RigidbodyConstraints2D.FreezeRotation;
        }
        else if (EsEnemigoTerrestre)
        {
            // Enemigos terrestres/de plataforma: collider sólido + Dynamic Continuous + FreezeRotation Z para no atravesar paredes ni suelos
            if (col2D != null) col2D.isTrigger = false;
            if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
            if (rb.gravityScale <= 0f) rb.gravityScale = 2.2f;
            rb.constraints |= RigidbodyConstraints2D.FreezeRotation;

            mirandoDerecha = direccion.x > 0f;
            direccion = mirandoDerecha ? Vector2.right : Vector2.left;
        }
        else if (tipo == TipoEnemigo.AcaroVolador || tipo == TipoEnemigo.AcaroEmboscador)
        {
            // Asegurar Rigidbody2D cinemático continuo en mosquitos/ácaros voladores para detección 100% fiable de disparos y paredes
            if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.useFullKinematicContacts = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
            rb.gravityScale = 0f;
            rb.constraints |= RigidbodyConstraints2D.FreezeRotation;
        }
        else if (tipo == TipoEnemigo.CojinVolador || tipo == TipoEnemigo.CuchilloRecto || tipo == TipoEnemigo.ChanclaGiratoria)
        {
            if (rb != null)
            {
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
                rb.constraints |= RigidbodyConstraints2D.FreezeRotation;
            }
        }
    }

    private void Start()
    {
        posInicial = transform.position;
        posBaseMovimiento = posInicial;
        vidaMaximaInicial = Mathf.Max(vidaMaximaInicial, vida);

        if (tipo == TipoEnemigo.ExplosionVisual)
        {
            danioAlJugador = 0;
            StartCoroutine(RutinaExplosionVisual());
            return;
        }

        // Si es un enemigo de Fase 2 colocado en la escena, escalar automáticamente según su tramo (X)
        if (!escaladoAplicado && escalarVidaPorOleada && !EsProyectilJugador && !EsPowerUp)
        {
            bool esEnemigoSofa = (int)tipo >= (int)TipoEnemigo.PelusaBasica && tipo != TipoEnemigo.ReyPelusaBoss;
            if (esEnemigoSofa)
            {
                int tramo = transform.position.x >= 65f ? 3 : (transform.position.x >= 30f ? 2 : 1);
                AplicarEscaladoPorOleada(tramo);
            }
            else if (GameManager.Instancia != null && GameManager.Instancia.OleadaAlcanzada > 1)
            {
                AplicarEscaladoPorOleada(GameManager.Instancia.OleadaAlcanzada);
            }
        }

        if (tipo == TipoEnemigo.CuchilloRecto)
        {
            transform.rotation = Quaternion.identity;
        }

        if (tipo == TipoEnemigo.ProyectilInfrarrojo || tipo == TipoEnemigo.ProyectilOndaTV)
        {
            Destroy(gameObject, 3.5f);
        }
    }

    /// <summary>
    /// Escala de forma progresiva y equilibrada la vida del enemigo según la oleada o tramo actual.
    /// </summary>
    public void AplicarEscaladoPorOleada(int oleada)
    {
        if (!escalarVidaPorOleada || EsProyectilJugador || EsPowerUp || tipo == TipoEnemigo.ExplosionVisual) return;

        int oleadaSegura = Mathf.Max(1, oleada);
        float mult = Mathf.Min(multiplicadorVidaMaximo, 1f + (oleadaSegura - 1) * incrementoVidaPorOleada);
        int vidaEscalada = Mathf.Max(vidaBaseOriginal, Mathf.RoundToInt(vidaBaseOriginal * mult) + (oleadaSegura - 1) * bonusVidaFijoPorOleada);

        vida = vidaEscalada;
        vidaMaximaInicial = vidaEscalada;
        escaladoAplicado = true;
    }

    private IEnumerator RutinaExplosionVisual()
    {
        Vector3 escalaIni = transform.localScale;
        Vector3 escalaFin = escalaIni * 2.2f;
        Color colIni = new Color(1f, 0.78f, 0.25f, 1f);
        Color colFin = new Color(1f, 0.2f, 0.1f, 0f);
        float duracion = 0.35f;
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float n = Mathf.Clamp01(t / duracion);
            transform.localScale = Vector3.Lerp(escalaIni, escalaFin, n);
            if (spriteRenderer != null) spriteRenderer.color = Color.Lerp(colIni, colFin, n);
            yield return null;
        }
        Destroy(gameObject);
    }

    private void Update()
    {
        if (tipo == TipoEnemigo.ExplosionVisual) return;

        switch (tipo)
        {
            case TipoEnemigo.MisilJugador:
                Vector3 posAnt = transform.position;
                Vector3 posNueva = posAnt + Vector3.right * (velocidad * Time.deltaTime);
                transform.position = posNueva;

                // Barrido anti-túnel para garantizar impacto 100% fiable contra el BossAbuelo y enemigos desde cualquier altura
                if (!yaImpactado)
                {
                    ComprobarImpactoBarrido(posAnt, posNueva);
                }

                // Visible hasta superar claramente el borde derecho de la pantalla
                if (!yaImpactado && Camera.main != null)
                {
                    float horiz = Camera.main.orthographicSize * Screen.width / Mathf.Max(1, Screen.height);
                    if (transform.position.x > Camera.main.transform.position.x + horiz + 1.5f)
                    {
                        Destroy(gameObject);
                    }
                }
                return;

            case TipoEnemigo.ProyectilInfrarrojo:
            case TipoEnemigo.ProyectilOndaTV:
                Vector3 posAntSofa = transform.position;
                Vector3 posNuevaSofa = posAntSofa + (Vector3)direccion * (velocidad * Time.deltaTime);
                transform.position = posNuevaSofa;
                if (!yaImpactado)
                {
                    ComprobarImpactoBarrido(posAntSofa, posNuevaSofa);
                }
                return;

            case TipoEnemigo.CuchilloRecto:
                transform.rotation = Quaternion.identity; // Recto sin girar
                Vector3 nextCuchillo = transform.position + (Vector3)direccion * (velocidad * Time.deltaTime);
                if (HayObstaculoSolidoEn(nextCuchillo, 0.28f))
                {
                    Destroy(gameObject);
                    return;
                }
                transform.position = nextCuchillo;
                break;

            case TipoEnemigo.CojinVolador:
                float waveY = Mathf.Sin(Time.time * frecuenciaOnda) * amplitudOnda;
                Vector3 nextBaseCojin = posBaseMovimiento + (Vector3)direccion * (velocidad * Time.deltaTime);
                Vector3 nextCojin = new Vector3(nextBaseCojin.x, nextBaseCojin.y + waveY, 0f);
                nextCojin = RebotarEnLimitesVerticalesEspaciales(nextCojin, ref nextBaseCojin);
                if (HayObstaculoSolidoEn(nextCojin, 0.45f))
                {
                    direccion = new Vector2(direccion.x, -direccion.y);
                }
                else
                {
                    posBaseMovimiento = nextBaseCojin;
                    transform.position = nextCojin;
                }
                break;

            case TipoEnemigo.ChanclaGiratoria:
                Vector3 nextChancla = transform.position + (Vector3)direccion * (velocidad * Time.deltaTime);
                Vector3 dummyBase = nextChancla;
                nextChancla = RebotarEnLimitesVerticalesEspaciales(nextChancla, ref dummyBase);
                if (HayObstaculoSolidoEn(nextChancla, 0.38f))
                {
                    direccion = new Vector2(direccion.x, -direccion.y);
                }
                else
                {
                    transform.position = nextChancla;
                }
                transform.Rotate(0f, 0f, velocidadRotacion * Time.deltaTime);
                break;

            case TipoEnemigo.PowerUpCuracion:
            case TipoEnemigo.PowerUpCadencia:
            case TipoEnemigo.PowerUpEscudo:
                float bob = Mathf.Sin(Time.time * 3f) * 0.4f;
                transform.position += Vector3.left * (velocidad * Time.deltaTime);
                transform.position = new Vector3(transform.position.x, posInicial.y + bob, 0f);
                break;

            case TipoEnemigo.PelusaBasica:
                PatrullarHorizontal();
                break;

            case TipoEnemigo.PelusaSaltarina:
                PatrullarHorizontal();
                temporizadorSalto += Time.deltaTime;
                if (temporizadorSalto >= 1.8f)
                {
                    if (rb != null) rb.linearVelocity = new Vector2(rb.linearVelocity.x, 8.5f);
                    temporizadorSalto = 0f;
                }
                break;

            case TipoEnemigo.MigaRodante:
            case TipoEnemigo.MonedaEnemiga:
                PatrullarHorizontal();
                transform.Rotate(0f, 0f, (mirandoDerecha ? -velocidadRotacion : velocidadRotacion) * Time.deltaTime);
                break;

            case TipoEnemigo.ChiclePegajoso:
                float pulso = 1f + Mathf.Sin(Time.time * 4f) * 0.08f;
                transform.localScale = new Vector3(pulso, 2f - pulso, 1f);
                break;

            case TipoEnemigo.AcaroVolador:
                MoverAcaroSinAtravesarParedes();
                break;

            case TipoEnemigo.AcaroEmboscador:
            case TipoEnemigo.ClipPeligro:
                if (!emboscadaDisparada && Fase2_Player.Instancia != null)
                {
                    float distX = Mathf.Abs(Fase2_Player.Instancia.transform.position.x - transform.position.x);
                    if (distX < 2.5f && Fase2_Player.Instancia.transform.position.y < transform.position.y)
                    {
                        emboscadaDisparada = true;
                        if (col2D != null) col2D.isTrigger = false;
                        if (rb != null)
                        {
                            rb.bodyType = RigidbodyType2D.Dynamic;
                            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                            rb.constraints |= RigidbodyConstraints2D.FreezeRotation;
                            rb.gravityScale = 3f;
                        }
                    }
                }
                break;

            case TipoEnemigo.ReyPelusaBoss:
                PatrullarHorizontal();
                temporizadorSalto += Time.deltaTime;
                if (temporizadorSalto >= 2.4f)
                {
                    if (rb != null) rb.linearVelocity = new Vector2(rb.linearVelocity.x, 10.5f);
                    temporizadorSalto = 0f;
                }
                break;

            case TipoEnemigo.ChincheSofa:
                PatrullarChincheSofa();
                break;
        }

        // Limpiar entidades espaciales cuando salen por el borde izquierdo de cámara
        bool esEspacial = tipo == TipoEnemigo.CojinVolador ||
                          tipo == TipoEnemigo.CuchilloRecto ||
                          tipo == TipoEnemigo.ChanclaGiratoria ||
                          EsPowerUp;
        if (esEspacial && Camera.main != null)
        {
            float horiz = Camera.main.orthographicSize * Screen.width / Mathf.Max(1, Screen.height);
            if (transform.position.x < Camera.main.transform.position.x - horiz - 3f)
            {
                Destroy(gameObject);
            }
        }
    }

    private Vector3 RebotarEnLimitesVerticalesEspaciales(Vector3 posObjetivo, ref Vector3 baseMov)
    {
        if (Camera.main == null) return posObjetivo;
        float margen = 0.55f;
        float minY = Camera.main.transform.position.y - Camera.main.orthographicSize + margen;
        float maxY = Camera.main.transform.position.y + Camera.main.orthographicSize - margen;

        if (posObjetivo.y > maxY)
        {
            posObjetivo.y = maxY;
            baseMov.y = Mathf.Min(baseMov.y, maxY);
            if (direccion.y > 0f) direccion = new Vector2(direccion.x, -Mathf.Abs(direccion.y));
        }
        else if (posObjetivo.y < minY)
        {
            posObjetivo.y = minY;
            baseMov.y = Mathf.Max(baseMov.y, minY);
            if (direccion.y < 0f) direccion = new Vector2(direccion.x, Mathf.Abs(direccion.y));
        }
        return posObjetivo;
    }

    private void MoverAcaroSinAtravesarParedes()
    {
        Vector2 eje = direccion.sqrMagnitude > 0.0001f ? direccion.normalized : Vector2.right;
        float paso = signoVolador * velocidad * Time.deltaTime;
        float mitadRango = Mathf.Max(0.5f, rangoPatrulla * 0.5f);
        float nuevoDesp = desplazamientoVolador + paso;

        if (nuevoDesp > mitadRango)
        {
            nuevoDesp = mitadRango;
            signoVolador = -1f;
        }
        else if (nuevoDesp < -mitadRango)
        {
            nuevoDesp = -mitadRango;
            signoVolador = 1f;
        }

        Vector3 posCandidata = posInicial + new Vector3(eje.x * nuevoDesp, eje.y * nuevoDesp, 0f);
        if (HayObstaculoSolidoEn(posCandidata, 0.55f))
        {
            signoVolador = -signoVolador;
            return;
        }

        desplazamientoVolador = nuevoDesp;
        transform.position = posCandidata;
        if (spriteRenderer != null) spriteRenderer.flipX = (eje.x * signoVolador) > 0f;
    }

    private bool EsObstaculoSolidoMundo(Collider2D col)
    {
        if (col == null || col.gameObject == gameObject || col.isTrigger) return false;
        if (col.GetComponent<Fase2_Player>() != null) return false;
        if (col.GetComponent<Fase1_Manager>() != null) return false;
        if (col.GetComponent<EnemigoUnificado>() != null) return false;
        return true;
    }

    private bool HayObstaculoSolidoEn(Vector3 pos, float radio)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(pos, radio);
        for (int i = 0; i < hits.Length; i++)
        {
            if (EsObstaculoSolidoMundo(hits[i])) return true;
        }
        return false;
    }

    private void ComprobarImpactoBarrido(Vector3 desde, Vector3 hasta)
    {
        Vector2 delta = (Vector2)(hasta - desde);
        float dist = delta.magnitude;
        float radio = tipo == TipoEnemigo.ProyectilOndaTV ? 0.52f : (tipo == TipoEnemigo.ProyectilInfrarrojo ? 0.36f : 0.22f);

        if (dist > 0.0001f)
        {
            RaycastHit2D[] impactos = Physics2D.CircleCastAll(desde, radio, delta / dist, dist);
            for (int i = 0; i < impactos.Length; i++)
            {
                if (ProcesarImpactoProyectil(impactos[i].collider, impactos[i].point)) return;
            }
        }
        else
        {
            Collider2D[] overlaps = Physics2D.OverlapCircleAll(hasta, radio);
            for (int i = 0; i < overlaps.Length; i++)
            {
                if (ProcesarImpactoProyectil(overlaps[i], hasta)) return;
            }
        }
    }

    private bool ProcesarImpactoProyectil(Collider2D col, Vector3 puntoImpacto)
    {
        if (yaImpactado || col == null || col.gameObject == gameObject) return false;

        GameObject objetivo = col.gameObject;
        if (objetivosImpactados.Contains(objetivo)) return false;

        var boss = col.GetComponent<Fase1_Manager>();
        if (boss != null && boss.PuedeRecibirDanioBoss)
        {
            objetivosImpactados.Add(objetivo);
            ImpactarYDestruir();
            boss.RecibirDanioBoss(danioAlJugador, puntoImpacto);
            return yaImpactado;
        }

        var enemigo = col.GetComponent<EnemigoUnificado>();
        if (enemigo != null && !enemigo.EsProyectilJugador && !enemigo.EsPowerUp &&
            enemigo.Tipo != TipoEnemigo.ExplosionVisual && !enemigo.YaMuerto)
        {
            objetivosImpactados.Add(objetivo);
            enemigo.RecibirDanio(danioAlJugador);
            if (tipo != TipoEnemigo.ProyectilOndaTV)
            {
                yaImpactado = true;
                Destroy(gameObject);
                return true;
            }
            return false;
        }

        // Detener disparos al impactar contra paredes, bloques o plataformas sólidas (no atraviesan muros)
        if (EsObstaculoSolidoMundo(col))
        {
            yaImpactado = true;
            if (prefabExplosion != null)
            {
                GameObject chispa = Instantiate(prefabExplosion, puntoImpacto, Quaternion.identity);
                chispa.transform.localScale *= 0.35f;
            }
            Destroy(gameObject);
            return true;
        }

        return false;
    }

    private void InvertirDireccionPatrulla()
    {
        if (cooldownGiro > 0f) return;
        mirandoDerecha = !mirandoDerecha;
        direccion = mirandoDerecha ? Vector2.right : Vector2.left;
        if (spriteRenderer != null) spriteRenderer.flipX = mirandoDerecha;
        cooldownGiro = 0.14f;
    }

    private bool HayParedDelante()
    {
        float dirX = mirandoDerecha ? 1f : -1f;
        float extX = col2D != null ? col2D.bounds.extents.x : 0.5f;
        float extY = col2D != null ? col2D.bounds.extents.y * 0.65f : 0.35f;
        Vector2 origen = col2D != null ? (Vector2)col2D.bounds.center : (Vector2)transform.position;
        Vector2 tamCaja = new Vector2(0.12f, Mathf.Max(0.2f, extY * 2f));
        float dist = extX + 0.16f;

        RaycastHit2D[] hits = Physics2D.BoxCastAll(origen, tamCaja, 0f, new Vector2(dirX, 0f), dist);
        for (int i = 0; i < hits.Length; i++)
        {
            if (EsObstaculoSolidoMundo(hits[i].collider)) return true;
        }
        return false;
    }

    private bool HaySueloDelante()
    {
        float dirX = mirandoDerecha ? 1f : -1f;
        float extX = col2D != null ? col2D.bounds.extents.x : 0.5f;
        float baseY = col2D != null ? col2D.bounds.min.y : transform.position.y - 0.5f;
        Vector2 origen = new Vector2(transform.position.x + dirX * (extX + 0.18f), baseY + 0.12f);

        RaycastHit2D[] hits = Physics2D.RaycastAll(origen, Vector2.down, 0.55f);
        for (int i = 0; i < hits.Length; i++)
        {
            if (EsObstaculoSolidoMundo(hits[i].collider)) return true;
        }
        return false;
    }

    private void PatrullarHorizontal()
    {
        if (cooldownGiro > 0f) cooldownGiro -= Time.deltaTime;

        float despX = transform.position.x - posInicial.x;
        bool fueraRangoDer = despX > rangoPatrulla * 0.5f && mirandoDerecha;
        bool fueraRangoIzq = despX < -rangoPatrulla * 0.5f && !mirandoDerecha;
        bool enSueloAprox = rb == null || Mathf.Abs(rb.linearVelocity.y) < 0.35f;

        if (fueraRangoDer || fueraRangoIzq || HayParedDelante() || (enSueloAprox && !HaySueloDelante()))
        {
            InvertirDireccionPatrulla();
        }

        if (rb != null && rb.bodyType == RigidbodyType2D.Dynamic)
        {
            rb.linearVelocity = new Vector2(direccion.x * velocidad, rb.linearVelocity.y);
        }
        else
        {
            transform.position += (Vector3)direccion * (velocidad * Time.deltaTime);
        }
    }

    private void PatrullarChincheSofa()
    {
        if (cooldownGiro > 0f) cooldownGiro -= Time.deltaTime;

        bool enSueloAprox = rb == null || Mathf.Abs(rb.linearVelocity.y) < 0.35f;
        bool embistiendo = false;

        // Detecta al mando cerca en la misma plataforma para hacer una embestida rápida respetando paredes y bordes
        if (Fase2_Player.Instancia != null)
        {
            float dx = Fase2_Player.Instancia.transform.position.x - transform.position.x;
            float dy = Mathf.Abs(Fase2_Player.Instancia.transform.position.y - transform.position.y);
            if (Mathf.Abs(dx) < 5.5f && dy < 2.2f)
            {
                bool jugadorDerecha = dx > 0f;
                if (jugadorDerecha != mirandoDerecha && cooldownGiro <= 0f)
                {
                    mirandoDerecha = jugadorDerecha;
                    direccion = mirandoDerecha ? Vector2.right : Vector2.left;
                    if (spriteRenderer != null) spriteRenderer.flipX = mirandoDerecha;
                    cooldownGiro = 0.25f;
                }
                embistiendo = true;
            }
        }

        float despX = transform.position.x - posInicial.x;
        bool fueraRangoDer = !embistiendo && despX > rangoPatrulla * 0.5f && mirandoDerecha;
        bool fueraRangoIzq = !embistiendo && despX < -rangoPatrulla * 0.5f && !mirandoDerecha;

        if (fueraRangoDer || fueraRangoIzq || HayParedDelante() || (enSueloAprox && !HaySueloDelante()))
        {
            InvertirDireccionPatrulla();
            embistiendo = false;
        }

        float velActual = embistiendo ? velocidad * 1.65f : velocidad;
        if (spriteRenderer != null && rutinaFlash == null)
        {
            spriteRenderer.color = embistiendo ? new Color(1f, 0.72f, 0.55f, 1f) : Color.white;
        }

        // Pequeño saltito ágil ocasional al embestir en suelo firme
        if (embistiendo && enSueloAprox)
        {
            temporizadorSalto += Time.deltaTime;
            if (temporizadorSalto >= 1.45f)
            {
                if (rb != null) rb.linearVelocity = new Vector2(rb.linearVelocity.x, 6.2f);
                temporizadorSalto = 0f;
            }
        }

        if (rb != null && rb.bodyType == RigidbodyType2D.Dynamic)
        {
            rb.linearVelocity = new Vector2(direccion.x * velActual, rb.linearVelocity.y);
        }
        else
        {
            transform.position += (Vector3)direccion * (velActual * Time.deltaTime);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        ProcesarColisionSolida(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        ProcesarColisionSolida(collision);
    }

    private void ProcesarColisionSolida(Collision2D collision)
    {
        if (yaMuerto || !EsObstaculoSolidoMundo(collision.collider)) return;

        if (EsEnemigoTerrestre)
        {
            for (int i = 0; i < collision.contactCount; i++)
            {
                Vector2 normal = collision.GetContact(i).normal;
                // Si impacta lateralmente contra una pared, bloque o borde sólido, invierte dirección sin atascarse
                if (Mathf.Abs(normal.x) > 0.55f && normal.x * direccion.x < -0.1f)
                {
                    InvertirDireccionPatrulla();
                    break;
                }
            }
        }
        else if ((tipo == TipoEnemigo.AcaroEmboscador || tipo == TipoEnemigo.ClipPeligro) && emboscadaDisparada)
        {
            // Al chocar con suelo/pared sólida tras caer en picado, se detiene y destruye limpiamente
            if (prefabExplosion != null) Instantiate(prefabExplosion, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }

    public void RecibirDanio(int danio)
    {
        if (yaMuerto || tipo == TipoEnemigo.ExplosionVisual) return;

        vida -= danio;

        if (rutinaFlash != null) StopCoroutine(rutinaFlash);
        rutinaFlash = StartCoroutine(FlashDanio());

        if (tipo == TipoEnemigo.ReyPelusaBoss && GameManager.UIActual != null)
        {
            int faseRey = (float)vida / Mathf.Max(1, vidaMaximaInicial) <= 0.5f ? 2 : 1;
            GameManager.UIActual.ActualizarVidaBoss(Mathf.Max(0, vida), vidaMaximaInicial, faseRey, "REY PELUSA");
        }

        if (vida <= 0)
        {
            yaMuerto = true; // Impide duplicar drops o puntos si recibe dos impactos en el mismo frame

            if (tipo == TipoEnemigo.ReyPelusaBoss && GameManager.UIActual != null)
            {
                GameManager.UIActual.OcultarBarraBoss();
            }

            if (prefabExplosion != null)
            {
                Instantiate(prefabExplosion, transform.position, Quaternion.identity);
            }

            SoltarMejoraAlMorir();

            if (GameManager.Instancia != null)
            {
                GameManager.Instancia.SumarPuntos(puntosAlMorir);
                GameManager.Instancia.RegistrarEnemigoDerrotado();
            }
            Destroy(gameObject);
        }
    }

    private void SoltarMejoraAlMorir()
    {
        if (EsProyectilJugador || EsPowerUp || tipo == TipoEnemigo.ExplosionVisual) return;
        if (prefabDrop == null && prefabDropSecundario == null) return;

        float bonus = GameManager.Instancia != null ? GameManager.Instancia.BonusProbabilidadDrop : 0f;
        float chanceFinal = tipo == TipoEnemigo.ReyPelusaBoss ? 1f : Mathf.Min(topeProbabilidadDrop, Mathf.Clamp01(probabilidadDrop + bonus));

        if (Random.value <= chanceFinal)
        {
            GameObject elegido;
            if (prefabDrop != null && prefabDropSecundario != null)
            {
                elegido = Random.value < 0.5f ? prefabDrop : prefabDropSecundario;
            }
            else
            {
                elegido = prefabDrop != null ? prefabDrop : prefabDropSecundario;
            }

            if (elegido != null)
            {
                Vector3 posDrop = new Vector3(transform.position.x, transform.position.y, 0f);
                Instantiate(elegido, posDrop, Quaternion.identity);
            }
        }
    }

    public void AsegurarDropsAlMorir(GameObject primario, GameObject secundario = null)
    {
        if (prefabDrop == null && primario != null) prefabDrop = primario;
        if (prefabDropSecundario == null && secundario != null) prefabDropSecundario = secundario;
    }

    private IEnumerator FlashDanio()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.08f);
            spriteRenderer.color = Color.white;
        }
        rutinaFlash = null;
    }

    public void ImpactarYDestruir()
    {
        if (yaImpactado) return;
        if (tipo != TipoEnemigo.ProyectilOndaTV)
        {
            yaImpactado = true;
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (yaImpactado || tipo == TipoEnemigo.ExplosionVisual) return;

        if (EsProyectilJugador)
        {
            ProcesarImpactoProyectil(other, transform.position);
        }
    }

    public void Configurar(TipoEnemigo nuevoTipo, int nuevaVida, float nuevaVel, int danio)
    {
        tipo = nuevoTipo;
        vida = nuevaVida;
        vidaMaximaInicial = Mathf.Max(1, nuevaVida);
        velocidad = nuevaVel;
        danioAlJugador = danio;
    }

    public void ConfigurarProyectilJugador(int danio, float vel, Vector2? dir = null)
    {
        danioAlJugador = danio;
        velocidad = vel;
        if (dir.HasValue) direccion = dir.Value;
    }

    public void ConfigurarProyectilEnemigo(Vector2 vel)
    {
        velocidad = vel.magnitude;
        direccion = vel.normalized;
    }
}
