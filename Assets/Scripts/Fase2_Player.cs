using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Script 3/5: Controlador del Mando a Distancia en la Fase 2 (FasePlataformas).
/// Usa exclusivamente ControlesJuego (New Input System), movimiento responsivo, salto con coyote/buffer,
/// sistema de vidas propias, sistema de batería (disparar gasta batería y requiere pilas),
/// detección limpia de suelo, cámara seguidora (Z = -10) y desbloqueo garantizado tras golpes o caídas.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Fase2_Player : MonoBehaviour
{
    public static Fase2_Player Instancia { get; private set; }

    [Header("Movimiento Horizontal")]
    [SerializeField] private float velocidadMax = 8.5f;
    [SerializeField] private float aceleracion = 55f;
    [SerializeField] private float deceleracion = 50f;

    [Header("Salto Preciso")]
    [SerializeField] private float fuerzaSalto = 15.5f;
    [SerializeField] private float gravedadCaida = 3.0f;
    [SerializeField] private float gravedadSaltoCorto = 4.5f;
    [SerializeField] private float tiempoCoyote = 0.20f;
    [SerializeField] private float tiempoBufferSalto = 0.15f;

    [Header("Detección de Suelo")]
    [SerializeField] private Transform puntoSuelo;
    [SerializeField] private Vector2 tamanioCajaSuelo = new Vector2(0.80f, 0.22f);
    [SerializeField] private LayerMask capaSuelo = ~0;

    [Header("Disparos y Sistema de Batería")]
    [SerializeField] private GameObject prefabSenial;
    [SerializeField] private GameObject prefabOndaTV;
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private float cadenciaDisparo = 0.22f;
    [SerializeField] private float bateriaMax = 200f;
    [SerializeField] private float bateriaActual = 200f;
    [SerializeField] private float costeInfrarrojo = 4f;
    [SerializeField] private float costeOndaTV = 12f;
    [SerializeField] [Range(1, 5)] private int maxStacksSobrecarga = 3;
    [SerializeField] private float duracionBaseSobrecarga = 6.0f;

    [Header("Vidas y Daño")]
    [SerializeField] private int vidasMax = 5;
    [SerializeField] private int vidasActuales = 5;
    [SerializeField] private float tiempoInvulnerabilidad = 1.5f;

    [Header("Cámara Seguidora Integrada")]
    [SerializeField] private bool controlarCamara = true;
    [SerializeField] private Vector3 offsetCamara = new Vector3(2f, 1.5f, -10f);
    [SerializeField] private float suavizadoCamara = 0.15f;
    [SerializeField] private Vector2 limitesXCamara = new Vector2(-5f, 212f);
    [SerializeField] private Vector2 limitesYCamara = new Vector2(-3f, 20f);

    private Rigidbody2D rb;
    private Collider2D col;
    private SpriteRenderer spriteRenderer;
    private ControlesJuego controles;
    private Camera camara;

    private float inputX = 0f;
    private bool mirandoDerecha = true;
    private bool enSuelo = false;
    private float contadorCoyote = 0f;
    private float contadorBufferSalto = 0f;
    private float temporizadorDisparo = 0f;
    private int stacksSobrecarga = 0;
    private float tiempoSobrecarga = 0f;
    private float timerRefrescoHUD = 0f;
    private bool invulnerable = false;
    private bool muerto = false;
    private Vector3 velocidadCamaraRef = Vector3.zero;
    private Vector3 puntoCheckpoint;
    private int pilasRecogidas = 0;
    private int monedasRecogidas = 0;

    public float BateriaActual => bateriaActual;
    public float BateriaMax => bateriaMax;
    public int VidasActuales => vidasActuales;
    public bool EnSuelo => enSuelo;

    private void Awake()
    {
        Instancia = this;
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        camara = Camera.main;

        // Físicas 2D fluidas sin fricción lateral para evitar atascos en bordes
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.gravityScale = 2.6f;

        PhysicsMaterial2D matSinFriccion = new PhysicsMaterial2D("MandoSinFriccion")
        {
            friction = 0f,
            bounciness = 0f
        };
        col.sharedMaterial = matSinFriccion;
        rb.sharedMaterial = matSinFriccion;

        controles = new ControlesJuego();
        puntoCheckpoint = transform.position;
    }

    private void OnEnable()
    {
        if (controles == null) controles = new ControlesJuego();
        controles.Jugador.Enable();
        controles.Jugador.Saltar.performed += OnSaltoRealizado;
        controles.Jugador.Disparar.performed += OnDisparoRealizado;
    }

    private void OnDisable()
    {
        if (controles != null)
        {
            controles.Jugador.Saltar.performed -= OnSaltoRealizado;
            controles.Jugador.Disparar.performed -= OnDisparoRealizado;
            controles.Jugador.Disable();
        }
    }

    private void OnDestroy()
    {
        if (controles != null)
        {
            controles.Jugador.Saltar.performed -= OnSaltoRealizado;
            controles.Jugador.Disparar.performed -= OnDisparoRealizado;
            controles.Jugador.Disable();
            controles.Dispose();
            controles = null;
        }
        if (Instancia == this) Instancia = null;
    }

    private void OnSaltoRealizado(InputAction.CallbackContext ctx)
    {
        if (!muerto) contadorBufferSalto = tiempoBufferSalto;
    }

    private void OnDisparoRealizado(InputAction.CallbackContext ctx)
    {
        if (muerto) return;
        // Evitar que Espacio (salto) dispare y gaste batería accidentalmente en Fase 2
        if (ctx.control != null && ctx.control.name == "space") return;
        IntentarDispararInfrarrojo();
    }

    private void Start()
    {
        Time.timeScale = 1f;
        stacksSobrecarga = 0;
        tiempoSobrecarga = 0f;

        if (camara == null) camara = Camera.main;
        if (camara != null)
        {
            Vector3 cPos = camara.transform.position;
            cPos.z = -10f;
            camara.transform.position = cPos;
            camara.transform.rotation = Quaternion.identity;
        }

        if (GameManager.Instancia != null)
        {
            vidasActuales = Mathf.Clamp(GameManager.Instancia.Vidas, 1, Mathf.Max(vidasMax, GameManager.Instancia.Vidas));
            if (GameManager.Instancia.TieneCheckpoint)
            {
                puntoCheckpoint = GameManager.Instancia.UltimoCheckpoint;
                transform.position = puntoCheckpoint;
            }
        }
        else
        {
            vidasActuales = vidasMax;
        }

        ActualizarHUD();
    }

    private float proteccionPisotazoTimer = 0f;

    private void Update()
    {
        if (muerto) return;

        if (proteccionPisotazoTimer > 0f) proteccionPisotazoTimer -= Time.deltaTime;

        if (tiempoSobrecarga > 0f)
        {
            tiempoSobrecarga -= Time.deltaTime;
            if (tiempoSobrecarga <= 0f)
            {
                tiempoSobrecarga = 0f;
                stacksSobrecarga = 0;
                ActualizarHUD();
            }
            else
            {
                timerRefrescoHUD += Time.deltaTime;
                if (timerRefrescoHUD >= 0.3f)
                {
                    timerRefrescoHUD = 0f;
                    ActualizarHUD();
                }
            }
        }

        if (controles != null)
        {
            inputX = controles.Jugador.Movimiento.ReadValue<Vector2>().x;
        }

        // Atajo de Onda TV (Q / X) con New Input System
        if (Keyboard.current != null && (Keyboard.current.qKey.wasPressedThisFrame || Keyboard.current.xKey.wasPressedThisFrame))
        {
            IntentarDispararOndaTV();
        }

        VerificarSuelo();

        if (enSuelo) contadorCoyote = tiempoCoyote;
        else contadorCoyote -= Time.deltaTime;

        if (contadorBufferSalto > 0f)
        {
            contadorBufferSalto -= Time.deltaTime;
            if (contadorCoyote > 0f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
                contadorBufferSalto = 0f;
                contadorCoyote = 0f;
            }
        }

        if (inputX > 0.05f && !mirandoDerecha) Voltear(true);
        else if (inputX < -0.05f && mirandoDerecha) Voltear(false);

        temporizadorDisparo -= Time.deltaTime;
        if (Keyboard.current != null && Keyboard.current.leftCtrlKey.isPressed && temporizadorDisparo <= 0f)
        {
            IntentarDispararInfrarrojo();
        }
    }

    private void FixedUpdate()
    {
        if (muerto) return;

        float multVel = 1f + stacksSobrecarga * 0.08f;
        float velXObjetivo = inputX * velocidadMax * multVel;
        float tasa = Mathf.Abs(velXObjetivo) > 0.01f ? aceleracion : deceleracion;
        float nuevaVelX = Mathf.MoveTowards(rb.linearVelocity.x, velXObjetivo, tasa * Time.fixedDeltaTime);

        float nuevaVelY = rb.linearVelocity.y;
        bool saltoMantenido = controles != null && controles.Jugador.Saltar.IsPressed();
        if (nuevaVelY < 0f)
        {
            nuevaVelY += Physics2D.gravity.y * (gravedadCaida - 1f) * Time.fixedDeltaTime;
        }
        else if (nuevaVelY > 0f && !saltoMantenido)
        {
            nuevaVelY += Physics2D.gravity.y * (gravedadSaltoCorto - 1f) * Time.fixedDeltaTime;
        }

        rb.linearVelocity = new Vector2(nuevaVelX, Mathf.Max(nuevaVelY, -18f));
    }

    private void LateUpdate()
    {
        if (!controlarCamara) return;
        if (camara == null) camara = Camera.main;
        if (camara == null) return;

        Vector3 posObjetivo = transform.position + offsetCamara;
        posObjetivo.x = Mathf.Clamp(posObjetivo.x, limitesXCamara.x, limitesXCamara.y);
        posObjetivo.y = Mathf.Clamp(posObjetivo.y, limitesYCamara.x, limitesYCamara.y);
        posObjetivo.z = -10f;

        camara.transform.position = Vector3.SmoothDamp(camara.transform.position, posObjetivo, ref velocidadCamaraRef, suavizadoCamara);
        Vector3 posFinal = camara.transform.position;
        posFinal.z = -10f;
        camara.transform.position = posFinal;
    }

    private void VerificarSuelo()
    {
        Vector2 origen = puntoSuelo != null ? (Vector2)puntoSuelo.position : (Vector2)transform.position + Vector2.down * 1.15f;
        int mascara = capaSuelo.value != 0 ? capaSuelo.value : Physics2D.AllLayers;
        Collider2D[] hits = Physics2D.OverlapBoxAll(origen, tamanioCajaSuelo, 0f, mascara);
        enSuelo = false;
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i] != null && hits[i].gameObject != gameObject && !hits[i].isTrigger)
            {
                enSuelo = true;
                break;
            }
        }
    }

    private void Voltear(bool derecha)
    {
        mirandoDerecha = derecha;
        if (spriteRenderer != null) spriteRenderer.flipX = !derecha;
    }

    public void ImpulsarMuelle(float fuerza)
    {
        if (muerto) return;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(fuerza, 14f));
        contadorCoyote = 0f;
        contadorBufferSalto = 0f;
    }

    #region Disparo y Batería

    private Vector3 ObtenerPuntoDisparo()
    {
        Vector3 spawnPos;
        if (puntoDisparo != null)
        {
            Vector3 local = puntoDisparo.localPosition;
            float offsetX = mirandoDerecha ? Mathf.Abs(local.x) : -Mathf.Abs(local.x);
            spawnPos = transform.position + new Vector3(offsetX, local.y, 0f);
        }
        else
        {
            spawnPos = transform.position + (mirandoDerecha ? Vector3.right : Vector3.left) * 0.6f;
        }
        spawnPos.z = 0f;
        return spawnPos;
    }

    public void IntentarDispararInfrarrojo()
    {
        if (temporizadorDisparo > 0f || prefabSenial == null) return;

        if (bateriaActual < costeInfrarrojo)
        {
            Debug.Log("[Fase2_Player] ¡Batería agotada! Recoge pilas para recargar.");
            if (GameManager.UIActual != null) GameManager.UIActual.MostrarAvisoBateria("¡BATERÍA AGOTADA! Necesitas pilas.");
            return;
        }

        bateriaActual -= costeInfrarrojo;
        float multCad = Mathf.Max(0.55f, 1f - stacksSobrecarga * 0.14f);
        temporizadorDisparo = cadenciaDisparo * multCad;

        Vector3 spawnPos = ObtenerPuntoDisparo();
        GameObject proj = Instantiate(prefabSenial, spawnPos, Quaternion.identity);

        int danio = 1 + (stacksSobrecarga >= 2 ? 1 : 0);
        var entidad = proj.GetComponent<EnemigoUnificado>();
        if (entidad != null)
        {
            entidad.ConfigurarProyectilJugador(danio, 15f, mirandoDerecha ? Vector2.right : Vector2.left);
        }

        ActualizarHUD();
    }

    public void IntentarDispararOndaTV()
    {
        if (temporizadorDisparo > 0f || prefabOndaTV == null) return;

        if (bateriaActual < costeOndaTV)
        {
            Debug.Log("[Fase2_Player] Batería insuficiente para Onda TV.");
            if (GameManager.UIActual != null) GameManager.UIActual.MostrarAvisoBateria("¡Batería insuficiente para Onda TV!");
            return;
        }

        bateriaActual -= costeOndaTV;
        float multCad = Mathf.Max(0.6f, 1f - stacksSobrecarga * 0.12f);
        temporizadorDisparo = cadenciaDisparo * 1.5f * multCad;

        Vector3 spawnPos = ObtenerPuntoDisparo();
        GameObject proj = Instantiate(prefabOndaTV, spawnPos, Quaternion.identity);

        int danio = 3 + (stacksSobrecarga >= 2 ? 1 : 0);
        var entidad = proj.GetComponent<EnemigoUnificado>();
        if (entidad != null)
        {
            entidad.ConfigurarProyectilJugador(danio, 12f, mirandoDerecha ? Vector2.right : Vector2.left);
        }

        ActualizarHUD();
    }

    public void RecargarBateria(float cantidad)
    {
        // Escalado ligero por tramo avanzado del sofá + acumulación de Sobrecarga del Mando
        int tramo = transform.position.x >= 65f ? 3 : (transform.position.x >= 30f ? 2 : 1);
        float recargaEscalada = cantidad * (1f + (tramo - 1) * 0.15f);
        bateriaActual = Mathf.Min(bateriaMax, bateriaActual + recargaEscalada);
        pilasRecogidas++;

        stacksSobrecarga = Mathf.Min(maxStacksSobrecarga, stacksSobrecarga + 1);
        tiempoSobrecarga = duracionBaseSobrecarga + (tramo - 1) * 1.0f;

        if (GameManager.Instancia != null) GameManager.Instancia.RegistrarPila();
        ActualizarHUD();
    }

    public void RecogerMoneda(int puntos = 100)
    {
        monedasRecogidas++;
        GameManager.AsegurarInstancia();
        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.RegistrarMoneda();
            GameManager.Instancia.SumarPuntos(puntos);
        }
        ActualizarHUD();
    }

    public void AplicarRecompensaCaja(int puntos, float recargaBateriaExtra, int curarVidaSiFalta, bool aplicarSobrecarga)
    {
        GameManager.AsegurarInstancia();
        int puntosFinales = Mathf.Max(100, puntos);
        if (GameManager.Instancia != null)
        {
            GameManager.Instancia.SumarPuntos(puntosFinales);
        }

        int tramo = transform.position.x >= 65f ? 3 : (transform.position.x >= 30f ? 2 : 1);
        bool curoVida = false;
        if (curarVidaSiFalta > 0 && vidasActuales < vidasMax)
        {
            int curaReal = Mathf.Min(curarVidaSiFalta, vidasMax - vidasActuales);
            vidasActuales += curaReal;
            curoVida = curaReal > 0;
            if (GameManager.Instancia != null) GameManager.Instancia.SumarVida(curaReal);
        }

        // Aumento acumulable de capacidad máxima de batería al encontrar objetos escondidos del sofá
        bateriaMax = Mathf.Min(300f, bateriaMax + 20f);
        float recargaReal = Mathf.Max(0f, recargaBateriaExtra) * (1f + (tramo - 1) * 0.15f);
        if (recargaReal > 0f)
        {
            bateriaActual = Mathf.Min(bateriaMax, bateriaActual + recargaReal);
        }

        if (aplicarSobrecarga)
        {
            stacksSobrecarga = Mathf.Min(maxStacksSobrecarga, stacksSobrecarga + 1);
            tiempoSobrecarga = duracionBaseSobrecarga + (tramo - 1) * 1.0f;
        }

        ActualizarHUD();

        if (GameManager.UIActual != null)
        {
            string detalle = curoVida
                ? $"¡CAJA DE MEJORA: +{puntosFinales} PTS, +1 VIDA y +{Mathf.RoundToInt(recargaReal)} BATERÍA!"
                : $"¡CAJA DE MEJORA: +{puntosFinales} PTS, +{Mathf.RoundToInt(recargaReal)} BATERÍA y SOBRECARGA x{stacksSobrecarga}!";
            GameManager.UIActual.MostrarAvisoBateria(detalle, new Color(0.32f, 1f, 0.56f, 1f));
        }
    }

    #endregion

    #region Checkpoints, Caídas y Daño (Sin Bloqueo de Movimiento)

    public void RegistrarCheckpoint(Vector3 pos)
    {
        puntoCheckpoint = pos;
        if (GameManager.Instancia != null) GameManager.Instancia.GuardarCheckpoint(pos);
    }

    public void CaerEnZonaMuerte()
    {
        if (muerto) return;
        RecibirDanio(1);
        if (!muerto)
        {
            ReaparecerEnCheckpoint();
        }
    }

    public void PausarParaVictoria()
    {
        muerto = true;
        invulnerable = true;
        StopAllCoroutines();
        if (rb != null) rb.linearVelocity = Vector2.zero;
        if (controles != null) controles.Jugador.Disable();
    }

    public void ReaparecerEnCheckpoint()
    {
        Time.timeScale = 1f;
        rb.linearVelocity = Vector2.zero;
        transform.position = puntoCheckpoint + Vector3.up * 0.6f;
        if (controles != null) controles.Jugador.Enable();
        StartCoroutine(RutinaInvulnerabilidad(1.4f));
    }

    public void RecibirDanio(int danio)
    {
        if (invulnerable || muerto || proteccionPisotazoTimer > 0f) return;

        vidasActuales = Mathf.Max(0, vidasActuales - danio);
        if (GameManager.Instancia != null) GameManager.Instancia.RestarVida(danio);
        ActualizarHUD();

        if (vidasActuales <= 0)
        {
            muerto = true;
            StopAllCoroutines();
            stacksSobrecarga = 0;
            tiempoSobrecarga = 0f;
            rb.linearVelocity = Vector2.zero;
            if (controles != null) controles.Jugador.Disable();
            if (GameManager.Instancia != null) GameManager.Instancia.MostrarGameOver();
            else if (GameManager.UIActual != null) GameManager.UIActual.MostrarGameOverUI(0);
        }
        else
        {
            StartCoroutine(RutinaInvulnerabilidad(tiempoInvulnerabilidad));
        }
    }

    private IEnumerator RutinaInvulnerabilidad(float duracion)
    {
        invulnerable = true;
        float t = 0f;
        while (t < duracion)
        {
            if (spriteRenderer != null) spriteRenderer.color = new Color(1f, 1f, 1f, 0.3f);
            yield return new WaitForSeconds(0.1f);
            if (spriteRenderer != null) spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(0.1f);
            t += 0.2f;
        }
        if (spriteRenderer != null) spriteRenderer.color = Color.white;
        invulnerable = false;
    }

    private void ActualizarHUD()
    {
        if (GameManager.UIActual != null)
        {
            int pts = GameManager.Instancia != null ? GameManager.Instancia.Puntuacion : 0;
            string infoSobrecarga = (stacksSobrecarga > 0 && tiempoSobrecarga > 0f)
                ? $"SOBRECARGA x{stacksSobrecarga} ({Mathf.CeilToInt(tiempoSobrecarga)}s)"
                : "";
            GameManager.UIActual.ActualizarHUDSofa(bateriaActual, bateriaMax, vidasActuales, pilasRecogidas, monedasRecogidas, pts, infoSobrecarga);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var enemigo = other.GetComponent<EnemigoUnificado>();
        if (enemigo == null || enemigo.EsProyectilJugador || enemigo.EsPowerUp ||
            enemigo.Tipo == TipoEnemigo.ExplosionVisual || enemigo.YaMuerto) return;

        // Permitir eliminar mosquitos / ácaros voladores saltándoles encima con rebote y protección breve
        bool cayendo = rb != null && rb.linearVelocity.y <= 0.6f;
        bool porEncima = transform.position.y > enemigo.transform.position.y + 0.28f;

        if (cayendo && porEncima)
        {
            proteccionPisotazoTimer = 0.28f;
            int danioPisotazo = enemigo.Tipo == TipoEnemigo.ReyPelusaBoss ? 1 : Mathf.Max(2, enemigo.Vida);
            enemigo.RecibirDanio(danioPisotazo);
            if (rb != null)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(fuerzaSalto * 0.82f, 11.5f));
            }
            contadorCoyote = 0f;
            contadorBufferSalto = 0f;
            return;
        }

        RecibirDanio(enemigo.DanioAlJugador);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        var enemigo = collision.gameObject.GetComponent<EnemigoUnificado>();
        if (enemigo == null || enemigo.EsProyectilJugador || enemigo.EsPowerUp ||
            enemigo.Tipo == TipoEnemigo.ExplosionVisual || enemigo.YaMuerto) return;

        bool pisotazo = false;
        foreach (var contacto in collision.contacts)
        {
            if (contacto.normal.y > 0.45f)
            {
                pisotazo = true;
                break;
            }
        }
        if (!pisotazo && rb != null && rb.linearVelocity.y <= 0.4f && transform.position.y > enemigo.transform.position.y + 0.45f)
        {
            pisotazo = true;
        }

        if (pisotazo)
        {
            proteccionPisotazoTimer = 0.28f;
            int danioPisotazo = enemigo.Tipo == TipoEnemigo.ReyPelusaBoss ? 1 : 2;
            enemigo.RecibirDanio(danioPisotazo);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(fuerzaSalto * 0.80f, 11.2f));
            contadorCoyote = 0f;
            contadorBufferSalto = 0f;
        }
        else
        {
            RecibirDanio(enemigo.DanioAlJugador);
        }
    }

    #endregion
}
