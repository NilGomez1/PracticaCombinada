using System.Collections;
using UnityEngine;

public enum TipoElemento
{
    BloqueSorpresa,   // 0: Bloque estilo Mario (rebote al golpear desde abajo + recompensa/pila/puntos)
    BloqueLadrillo,   // 1: Bloque decorativo / sólido interactivo
    MuelleTrampolin,  // 2: Muelle elástico de sofá con impulso alto y fiable
    PilaBateria,      // 3: Pila coleccionable que recarga la batería del mando
    MonedaBoton,      // 4: Botón/moneda coleccionable que suma puntos
    Checkpoint,       // 5: Punto de guardado intermedio
    ZonaMuerte,       // 6: Zona de abismo/grieta con daño y respawn limpio al checkpoint
    CojinMovil,       // 7: Plataforma móvil entre dos puntos
    CojinInestable,   // 8: Plataforma que tiembla y cae tras pisarla
    CojinAplastador,  // 9: Trampa vertical periódica
    PeligroGrapas,    // 10: Grapas punzantes que hieren al mando
    CorrienteAire,    // 11: Corriente ascendente de polvo/aire
    MetaSalida        // 12: Meta final del sofá (Victoria)
}

/// <summary>
/// Script 4/5: Controlador universal de todos los elementos del entorno del sofá en Fase 2
/// configurable mediante el desplegable TipoElemento en el Inspector.
/// </summary>
public class Fase2_Mundo : MonoBehaviour
{
    [Header("Tipo de Elemento del Sofá")]
    [SerializeField] private TipoElemento tipo = TipoElemento.PilaBateria;

    [Header("Bloques Estilo Mario")]
    [SerializeField] private GameObject prefabRecompensa;
    [SerializeField] private int puntosRecompensa = 200;
    [SerializeField] private float alturaReboteBloque = 0.35f;
    [SerializeField] private Sprite spriteUsado;
    [SerializeField] private Color colorUsado = new Color(0.6f, 0.6f, 0.6f, 1f);

    [Header("Muelle Trampolín")]
    [SerializeField] private float fuerzaImpulso = 19.5f;

    [Header("Coleccionables (Pilas / Monedas)")]
    [SerializeField] private float recargaBateria = 60f;
    [SerializeField] private int puntosMoneda = 100;
    [SerializeField] private float amplitudFlotacion = 0.15f;
    [SerializeField] private float velocidadFlotacion = 3.5f;

    [Header("Plataformas Móviles y Trampas")]
    [SerializeField] private Vector3 offsetMovimiento = new Vector3(4f, 0f, 0f);
    [SerializeField] private float velocidadMovimiento = 0.5f;
    [SerializeField] private float tiempoEsperaInestable = 1.35f;
    [SerializeField] private float fuerzaCorriente = 25f;

    private Vector3 posInicial;
    private SpriteRenderer spriteRenderer;
    private Collider2D col2D;
    private bool bloqueUsado = false;
    private bool activado = false;

    public TipoElemento Tipo => tipo;

    private void Awake()
    {
        posInicial = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
        col2D = GetComponent<Collider2D>();
    }

    private void Start()
    {
        posInicial = transform.position;
    }

    private void Update()
    {
        switch (tipo)
        {
            case TipoElemento.PilaBateria:
            case TipoElemento.MonedaBoton:
                float offsetY = Mathf.Sin(Time.time * velocidadFlotacion) * amplitudFlotacion;
                transform.position = posInicial + new Vector3(0f, offsetY, 0f);
                break;

            case TipoElemento.CojinMovil:
                float factor = Mathf.PingPong(Time.time * velocidadMovimiento, 1f);
                transform.position = Vector3.Lerp(posInicial, posInicial + offsetMovimiento, factor);
                break;

            case TipoElemento.CojinAplastador:
                float ciclo = Mathf.PingPong(Time.time * velocidadMovimiento, 1f);
                float curva = Mathf.Pow(ciclo, 3f);
                transform.position = Vector3.Lerp(posInicial, posInicial + offsetMovimiento, curva);
                break;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        var mando = collision.gameObject.GetComponent<Fase2_Player>();
        if (mando == null) return;

        switch (tipo)
        {
            case TipoElemento.BloqueSorpresa:
            case TipoElemento.BloqueLadrillo:
                if (bloqueUsado) break;
                foreach (var contacto in collision.contacts)
                {
                    bool golpeDesdeAbajo = mando.transform.position.y < transform.position.y - 0.1f && Mathf.Abs(contacto.normal.y) > 0.45f;
                    if (golpeDesdeAbajo || contacto.normal.y > 0.5f)
                    {
                        GolpearBloqueDesdeAbajo(mando);
                        break;
                    }
                }
                break;

            case TipoElemento.MuelleTrampolin:
                foreach (var contacto in collision.contacts)
                {
                    if (contacto.normal.y < -0.35f || mando.transform.position.y >= transform.position.y - 0.15f)
                    {
                        mando.ImpulsarMuelle(fuerzaImpulso);
                        StartCoroutine(EfectoCompresionMuelle());
                        break;
                    }
                }
                break;

            case TipoElemento.CojinInestable:
                if (!activado) StartCoroutine(RutinaHundimientoCojin());
                break;

            case TipoElemento.PeligroGrapas:
                mando.RecibirDanio(1);
                break;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var mando = other.GetComponent<Fase2_Player>();
        if (mando == null) return;

        switch (tipo)
        {
            case TipoElemento.PilaBateria:
                mando.RecargarBateria(recargaBateria);
                GameManager.AsegurarInstancia();
                if (GameManager.Instancia != null) GameManager.Instancia.SumarPuntos(puntosMoneda > 0 ? puntosMoneda : 50);
                Destroy(gameObject);
                break;

            case TipoElemento.MonedaBoton:
                mando.RecogerMoneda(puntosMoneda);
                Destroy(gameObject);
                break;

            case TipoElemento.MuelleTrampolin:
                mando.ImpulsarMuelle(fuerzaImpulso);
                StartCoroutine(EfectoCompresionMuelle());
                break;

            case TipoElemento.Checkpoint:
                if (!activado)
                {
                    activado = true;
                    mando.RegistrarCheckpoint(transform.position);
                    if (spriteRenderer != null) spriteRenderer.color = Color.green;
                }
                break;

            case TipoElemento.ZonaMuerte:
                mando.CaerEnZonaMuerte();
                break;

            case TipoElemento.PeligroGrapas:
                mando.RecibirDanio(1);
                break;

            case TipoElemento.MetaSalida:
                if (!activado)
                {
                    activado = true;
                    mando.PausarParaVictoria();
                    GameManager.AsegurarInstancia();
                    if (GameManager.Instancia != null)
                    {
                        GameManager.Instancia.SumarPuntos(1000);
                        GameManager.Instancia.MostrarVictoria();
                    }
                    else if (GameManager.UIActual != null)
                    {
                        GameManager.UIActual.MostrarVictoriaUI(1000);
                    }
                }
                break;
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (tipo == TipoElemento.CorrienteAire)
        {
            var rb = other.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.AddForce(Vector2.up * (fuerzaCorriente * Time.deltaTime), ForceMode2D.Impulse);
            }
        }
    }

    private void GolpearBloqueDesdeAbajo(Fase2_Player mando)
    {
        if (bloqueUsado) return;
        bloqueUsado = true; // Marcado como usado inmediatamente para evitar recompensas infinitas

        StartCoroutine(RutinaReboteBloque());

        // Entregar siempre resultado real y visible: puntos + curación (si falta vida) / batería + Sobrecarga
        int puntosCaja = puntosRecompensa > 0 ? puntosRecompensa : 200;
        float bateriaCaja = recargaBateria > 0f ? recargaBateria : 35f;
        if (mando != null)
        {
            mando.AplicarRecompensaCaja(puntosCaja, bateriaCaja, 1, true);
        }
        else
        {
            GameManager.AsegurarInstancia();
            if (GameManager.Instancia != null) GameManager.Instancia.SumarPuntos(puntosCaja);
        }

        if (spriteRenderer != null)
        {
            if (spriteUsado != null) spriteRenderer.sprite = spriteUsado;
            spriteRenderer.color = colorUsado;
        }
    }

    private IEnumerator RutinaReboteBloque()
    {
        Vector3 posOriginal = posInicial;
        Vector3 posRebote = posOriginal + Vector3.up * alturaReboteBloque;
        float duracion = 0.12f;
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(posOriginal, posRebote, t / duracion);
            yield return null;
        }
        t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            transform.position = Vector3.Lerp(posRebote, posOriginal, t / duracion);
            yield return null;
        }
        transform.position = posOriginal;
    }

    private IEnumerator EfectoCompresionMuelle()
    {
        Vector3 escalaOrig = transform.localScale;
        transform.localScale = new Vector3(escalaOrig.x * 1.25f, escalaOrig.y * 0.6f, escalaOrig.z);
        yield return new WaitForSeconds(0.12f);
        transform.localScale = escalaOrig;
    }

    private IEnumerator RutinaHundimientoCojin()
    {
        activado = true;
        float t = 0f;
        while (t < tiempoEsperaInestable)
        {
            t += Time.deltaTime;
            transform.position = posInicial + new Vector3(Random.Range(-0.08f, 0.08f), 0f, 0f);
            yield return null;
        }
        if (col2D != null) col2D.enabled = false;
        if (spriteRenderer != null) spriteRenderer.color = new Color(1f, 1f, 1f, 0.2f);
        yield return new WaitForSeconds(1.8f);
        transform.position = posInicial;
        if (col2D != null) col2D.enabled = true;
        if (spriteRenderer != null) spriteRenderer.color = Color.white;
        activado = false;
    }

    public void Configurar(TipoElemento nuevoTipo) => tipo = nuevoTipo;
    public void ConfigurarMuelle(float impulso) { tipo = TipoElemento.MuelleTrampolin; fuerzaImpulso = impulso; }
    public void ConfigurarCojinMovil(Vector3 offset, float vel) { tipo = TipoElemento.CojinMovil; offsetMovimiento = offset; velocidadMovimiento = vel; }
    public void ConfigurarColeccionable(float recarga, int puntos) { recargaBateria = recarga; puntosMoneda = puntos; }
}
