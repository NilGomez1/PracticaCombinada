using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using System.IO;

public static class ConstructorFasePlataformas
{
    public enum EjeMovimiento { Horizontal, Vertical }
    public enum TipoRecompensa { SuperSalto, SuperVelocidad, EscudoInfrarrojo, BateriaVida, MonedasBonus, PuntosBonus }
    public enum TipoPatrulla { Horizontal, Vertical }
    public enum TipoColeccionable { PilaBateria, BotonMoneda }
    private const string SCENE_PATH = "Assets/Scenes/FasePlataformas.unity";
    private const string SPRITES_DIR = "Assets/Sprites/SofaWorld/";
    private const string PREFABS_DIR = "Assets/Prefabs/";

    [MenuItem("Juego/Construir FasePlataformas Desde Cero")]
    public static void ConstruirEscenaCompleta()
    {
        try
        {
            Debug.Log("[ConstructorFasePlataformas] Iniciando construcciÃ³n Ã©pica de 3 Zonas conectadas para FasePlataformas...");

            // 1. Asegurar directorios
            if (!Directory.Exists(PREFABS_DIR)) Directory.CreateDirectory(PREFABS_DIR);

            // 2. Crear una escena completamente nueva y limpia
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 3. Limpiar cualquier GameObject remanente
            GameObject[] rootObjects = scene.GetRootGameObjects();
            for (int i = rootObjects.Length - 1; i >= 0; i--)
            {
                Object.DestroyImmediate(rootObjects[i]);
            }

            // 4. Cargar Sprites
            Sprite sprMando = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "MandoJugador.png");
            Sprite sprSenial = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "SenialInfrarroja.png");
            Sprite sprOndaTV = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "ProyectilOndaTV.png");
            Sprite sprPelusa = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "PelusaEnemigo.png");
            Sprite sprPila = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "PilaColeccionable.png");
            Sprite sprBoton = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "BotonMoneda.png");
            Sprite sprCojin = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "CojinPlataforma.png");
            Sprite sprFondo = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "FondoSofa.png");
            Sprite sprMuelle = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "MuelleTrampolin.png");
            Sprite sprMeta = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "MetaSalidaSofa.png");
            Sprite sprGrapas = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "GrapaSofa.png");
            Sprite sprAcaro = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "AcaroVolador.png");

            // Sprites de Bloques, Enemigos y Trampas Especiales
            Sprite sprBloqueActivo = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "BloqueSorpresa_Activo.png");
            Sprite sprBloqueUsado = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "BloqueSorpresa_Usado.png");
            Sprite sprBloqueLadrillo = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "BloqueLadrillo.png");
            Sprite sprPelusaSaltarina = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "PelusaSaltarina.png");
            Sprite sprMigaDura = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "MigaDuraEnemigo.png");
            Sprite sprPalomita = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "PalomitaRodante.png");
            Sprite sprChapa = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "ChapaRodante.png");
            Sprite sprChapaVoladora = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "ChapaVoladora.png");
            Sprite sprChicle = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "ChiclePegajoso.png");
            Sprite sprAcaroEmboscador = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "AcaroEmboscador.png");
            Sprite sprClip = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "ClipCaida.png");
            Sprite sprAguja = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "AgujaSofa.png");
            Sprite sprCojinInestable = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "CojinInestable.png");
            Sprite sprCojinAplastador = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "CojinAplastador.png");
            Sprite sprCheckpoint = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "CheckpointSofa.png");
            Sprite sprCorrienteAire = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "CorrienteAire.png");
            Sprite sprReyPelusa = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES_DIR + "ReyPelusa.png");

            AudioClip clipRebote = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/Escupitajo.mp3");

            Font fontDefault = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (fontDefault == null) fontDefault = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (fontDefault == null)
            {
                var allFonts = Resources.FindObjectsOfTypeAll<Font>();
                if (allFonts != null && allFonts.Length > 0) fontDefault = allFonts[0];
            }

            // 5. Crear o actualizar Prefabs base
            GameObject prefabSenial = CrearPrefabSenial(sprSenial);
            GameObject prefabOndaTV = CrearPrefabOndaTV(sprOndaTV);
            GameObject prefabPelusa = CrearPrefabPelusa(sprPelusa);
            GameObject prefabPila = CrearPrefabPila(sprPila);
            GameObject prefabBoton = CrearPrefabBoton(sprBoton);
            GameObject prefabGrapas = CrearPrefabGrapas(sprGrapas);
            GameObject prefabAcaro = CrearPrefabAcaro(sprAcaro);

            // 6. Entorno y Fondo (Order in Layer = 0)
            GameObject rootEntorno = new GameObject("=== ENTORNO SOFA ===");
            GameObject rootFondo = new GameObject("Fondo");
            rootFondo.transform.SetParent(rootEntorno.transform);

            for (float x = -20f; x <= 225f; x += 12f)
            {
                for (float y = -10f; y <= 24f; y += 8f)
                {
                    GameObject bgTile = new GameObject($"Fondo_{x}_{y}");
                    bgTile.transform.SetParent(rootFondo.transform);
                    bgTile.transform.position = new Vector3(x, y, 0f);
                    bgTile.transform.localScale = new Vector3(12.5f, 8.5f, 1f);

                    var sr = bgTile.AddComponent<SpriteRenderer>();
                    sr.sprite = sprFondo;
                    sr.sortingOrder = 0;
                    sr.color = new Color(0.72f, 0.68f, 0.70f, 1f);
                }
            }

            // 7. Contenedores de elementos organizados
            GameObject rootPlataformas = new GameObject("=== PLATAFORMAS COJINES ===");
            GameObject rootMuelles = new GameObject("=== MUELLES TRAMPOLIN ===");
            GameObject rootBloques = new GameObject("=== BLOQUES INTERACTIVOS MARIO ===");
            GameObject rootPeligros = new GameObject("=== TRAMPAS Y PELIGROS ===");
            GameObject rootEnemigos = new GameObject("=== ECOSISTEMA BASURA SOFA ===");
            GameObject rootColeccionables = new GameObject("=== COLECCIONABLES ===");

            // =========================================================================
            // ZONA 1: LA SUPERFICIE DE LOS COJINES (X in [-5, 60])
            // Saltos amplios entre cojines gigantes, bloques sorpresa estilo Mario,
            // muelles de sofÃ¡ elÃ¡sticos, rutas altas secretas con pilas y monedas.
            // Checkpoint 1 al final de la zona.
            // =========================================================================
            CrearCojin(rootPlataformas, sprCojin, new Vector3(-3.5f, -1.2f, 0f), new Vector2(2.6f, 1.2f), "Z1_Cojin_Inicio");

            // Bloque ? Mario inicial: Puntos Bonus (altura holgada para pasar por debajo sin atascarse)
            CrearBloqueSorpresa(rootBloques, new Vector3(1.5f, 3.0f, 0f), TipoRecompensa.PuntosBonus, sprBloqueActivo, sprBloqueUsado, clipRebote, "Z1_Bloque_1_Bonus");

            CrearCojin(rootPlataformas, sprCojin, new Vector3(7.0f, 0.2f, 0f), new Vector2(2.1f, 1.2f), "Z1_Cojin_2");
            CrearCojin(rootPlataformas, sprCojin, new Vector3(11.0f, 1.2f, 0f), new Vector2(1.6f, 1.1f), "Z1_Cojin_Puente1");
            CrearCojin(rootPlataformas, sprCojin, new Vector3(15.0f, 2.2f, 0f), new Vector2(2.1f, 1.2f), "Z1_Cojin_3_Elevado");

            // Bloque ? Mario 2: BaterÃ­a de Vida
            CrearBloqueSorpresa(rootBloques, new Vector3(15.0f, 7.20f, 0f), TipoRecompensa.BateriaVida, sprBloqueActivo, sprBloqueUsado, clipRebote, "Z1_Bloque_2_Bateria");

            CrearCojin(rootPlataformas, sprCojin, new Vector3(22.5f, 0.5f, 0f), new Vector2(1.7f, 1.2f), "Z1_Cojin_4_Paso");

            // Trampas Zona 1
            InstanciarObjeto(prefabGrapas, rootPeligros, new Vector3(3.2f, -1.8f, 0f), "Z1_Grapas_Foso1");
            CrearAguja(rootPeligros, new Vector3(10.5f, -1.3f, 0f), sprAguja, "Z1_Aguja_Foso2");

            // Enemigos Zona 1
            InstanciarObjeto(prefabPelusa, rootEnemigos, new Vector3(7.0f, 1.6f, 0f), "Z1_Pelusa_Basica");
            CrearPelusaSaltarina(rootEnemigos, new Vector3(15.0f, 3.4f, 0f), sprPelusaSaltarina, false, "Z1_PelusaSaltarina_1");
            CrearPalomitaRodante(rootEnemigos, new Vector3(22.5f, 1.8f, 0f), sprPalomita, 2.4f, "Z1_Palomita_Rodante");
            InstanciarAcaro(prefabAcaro, rootEnemigos, new Vector3(18.8f, 2.2f, 0f), TipoPatrulla.Vertical, 1.6f, 1.8f, "Z1_Acaro_Patrulla");

            // TrampolÃ­n con Muelle hacia la BifurcaciÃ³n Alta + Checkpoint intermedio Z1
            CrearCojin(rootPlataformas, sprCojin, new Vector3(28.5f, -0.6f, 0f), new Vector2(2.1f, 1.2f), "Z1_Cojin_5_Muelle1");
            CrearCheckpoint(rootEntorno, new Vector3(27.0f, 0.7f, 0f), sprCheckpoint, "Checkpoint_0_MedioZ1");
            CrearMuelle(rootMuelles, sprMuelle, new Vector3(29.5f, 0.65f, 0f), 20.5f, clipRebote, "Z1_Muelle_1_GranSalto");

            // --- RUTA ALTA SECRETA ZONA 1 (Bloques rompibles más amplios y apoyo sólido cercano) ---
            CrearCojinInestable(rootPlataformas, new Vector3(33.5f, 7.2f, 0f), new Vector2(2.1f, 1.1f), sprCojinInestable, "Z1_CojinInestable_Alto");
            CrearBloqueLadrillo(rootBloques, new Vector3(35.5f, 9.2f, 0f), sprBloqueLadrillo, clipRebote, "Z1_Ladrillo_1");
            CrearBloqueSorpresa(rootBloques, new Vector3(35.5f, 11.0f, 0f), TipoRecompensa.SuperSalto, sprBloqueActivo, sprBloqueUsado, clipRebote, "Z1_Bloque_SuperSalto");
            CrearCojinInestable(rootPlataformas, new Vector3(38.5f, 7.6f, 0f), new Vector2(2.1f, 1.1f), sprCojinInestable, "Z1_CojinInestable_Alto2");
            CrearCojin(rootPlataformas, sprCojin, new Vector3(41.5f, 5.5f, 0f), new Vector2(1.8f, 1.1f), "Z1_Cojin_ApoyoAlto");

            // --- RUTA BAJA ZONA 1 ---
            CrearCojinMovil(rootPlataformas, sprCojin, new Vector3(35.5f, 3.8f, 0f), new Vector2(1.8f, 1.1f), EjeMovimiento.Horizontal, 2.5f, 1.6f, "Z1_CojinMovil_Abismo");
            CrearChiclePegajoso(rootPeligros, new Vector3(35.5f, 4.4f, 0f), sprChicle, "Z1_Chicle_Plataforma");
            CrearAguja(rootPeligros, new Vector3(32.0f, -2.0f, 0f), sprAguja, "Z1_Aguja_Fondo");
            CrearAguja(rootPeligros, new Vector3(39.0f, -2.0f, 0f), sprAguja, "Z1_Aguja_Fondo2");

            // Chapa Voladora y segundo muelle de enlace
            CrearChapaVoladora(rootEnemigos, new Vector3(37.0f, 6.2f, 0f), sprChapaVoladora, 2.8f, 2.2f, "Z1_ChapaVoladora_1");
            CrearCojin(rootPlataformas, sprCojin, new Vector3(44.0f, 2.8f, 0f), new Vector2(1.4f, 1.1f), "Z1_Cojin_Muelle2");
            CrearMuelle(rootMuelles, sprMuelle, new Vector3(45.0f, 4.05f, 0f), 19.5f, clipRebote, "Z1_Muelle_2");

            // Plataforma Cumbre y CHECKPOINT 1 (Superficie de los Cojines)
            CrearCojin(rootPlataformas, sprCojin, new Vector3(54.0f, 6.5f, 0f), new Vector2(2.6f, 1.3f), "Z1_Cojin_Checkpoint1");
            CrearCheckpoint(rootEntorno, new Vector3(54.0f, 7.8f, 0f), sprCheckpoint, "Checkpoint_1_Superficie");
            CrearBloqueSorpresa(rootBloques, new Vector3(56.5f, 10.66f, 0f), TipoRecompensa.BateriaVida, sprBloqueActivo, sprBloqueUsado, clipRebote, "Z1_Bloque_RecargaCheck1");

            // Coleccionables Zona 1
            InstanciarObjeto(prefabBoton, rootColeccionables, new Vector3(-1.5f, 0.2f, 0f), "Z1_Boton_1");
            InstanciarObjeto(prefabBoton, rootColeccionables, new Vector3(0.0f, 0.2f, 0f), "Z1_Boton_2");
            InstanciarObjeto(prefabBoton, rootColeccionables, new Vector3(6.0f, 1.6f, 0f), "Z1_Boton_3");
            InstanciarObjeto(prefabPila, rootColeccionables, new Vector3(11.0f, 2.6f, 0f), "Z1_Pila_Puente1");
            InstanciarObjeto(prefabPila, rootColeccionables, new Vector3(14.0f, 3.6f, 0f), "Z1_Pila_Elevada");
            InstanciarObjeto(prefabPila, rootColeccionables, new Vector3(28.0f, 1.6f, 0f), "Z1_Pila_PreMuelle");
            InstanciarObjeto(prefabBoton, rootColeccionables, new Vector3(29.5f, 5.5f, 0f), "Z1_Boton_Arco1");
            InstanciarObjeto(prefabBoton, rootColeccionables, new Vector3(31.5f, 8.2f, 0f), "Z1_Boton_Arco2");
            InstanciarObjeto(prefabPila, rootColeccionables, new Vector3(33.0f, 9.8f, 0f), "Z1_Pila_Apice");

            // =========================================================================
            // ZONA 2: LAS GRIETAS PROFUNDAS (ABISMO DEL SOFÃ) (X in [60, 135])
            // Tramo vertical y sombrÃ­o. Cojines inestables, clips que caen del techo,
            // corrientes de aire ascendente, Ã¡caros emboscadores, bloques de ladrillo
            // con atajos secretos y Cojines Aplastadores.
            // Checkpoint 2 al final de la grieta.
            // =========================================================================
            CrearCojin(rootPlataformas, sprCojin, new Vector3(61.0f, 4.5f, 0f), new Vector2(1.6f, 1.2f), "Z2_Cojin_EntradaGrieta");

            // Primer Peligro de Techo: Clips de papel oxidados que caen (salto acortado + apoyo sólido)
            CrearClipCaida(rootPeligros, new Vector3(67.5f, 9.5f, 0f), sprClip, "Z2_Clip_Caida_1");
            CrearCojinInestable(rootPlataformas, new Vector3(66.0f, 3.5f, 0f), new Vector2(2.1f, 1.1f), sprCojinInestable, "Z2_CojinInestable_1");
            CrearCojin(rootPlataformas, sprCojin, new Vector3(70.0f, 2.5f, 0f), new Vector2(1.7f, 1.1f), "Z2_Cojin_ApoyoGrieta1");

            // Ãcaro Emboscador en la oscuridad del hueco
            CrearAcaroEmboscador(rootEnemigos, new Vector3(71.5f, 2.0f, 0f), sprAcaroEmboscador, "Z2_AcaroEmboscador_1");

            // Corriente de Aire Ascendente 1 (Eleva al mando verticalmente en el abismo)
            CrearCorrienteAire(rootEntorno, new Vector3(73.5f, 2.8f, 0f), new Vector2(1.4f, 2.5f), sprCorrienteAire, 15.5f, "Z2_CorrienteAire_1");

            // Plataforma alta alcanzada con la corriente de aire
            CrearCojin(rootPlataformas, sprCojin, new Vector3(78.5f, 6.8f, 0f), new Vector2(1.6f, 1.2f), "Z2_Cojin_SalidaAire1");
            CrearBloqueSorpresa(rootBloques, new Vector3(78.5f, 10.90f, 0f), TipoRecompensa.SuperSalto, sprBloqueActivo, sprBloqueUsado, clipRebote, "Z2_Bloque_SuperSaltoCorriente");

            // Trampa de CojÃ­n Aplastador 1
            CrearCojinAplastador(rootPeligros, new Vector3(85.0f, 10.2f, 0f), 3.8f, sprCojinAplastador, "Z2_CojinAplastador_1");
            CrearCojin(rootPlataformas, sprCojin, new Vector3(85.0f, 4.2f, 0f), new Vector2(1.5f, 1.1f), "Z2_Cojin_BajoAplastador1");

            // Atajo con Pared de Ladrillos Rompibles
            CrearBloqueLadrillo(rootBloques, new Vector3(91.0f, 4.8f, 0f), sprBloqueLadrillo, clipRebote, "Z2_Ladrillo_Secreto1");
            CrearBloqueLadrillo(rootBloques, new Vector3(91.0f, 5.8f, 0f), sprBloqueLadrillo, clipRebote, "Z2_Ladrillo_Secreto2");
            CrearBloqueSorpresa(rootBloques, new Vector3(93.0f, 7.5f, 0f), TipoRecompensa.EscudoInfrarrojo, sprBloqueActivo, sprBloqueUsado, clipRebote, "Z2_Bloque_EscudoOculto");

            // Chicles pegajosos, Checkpoint intermedio Z2 y CojÃ­n MÃ³vil Vertical
            CrearCojin(rootPlataformas, sprCojin, new Vector3(97.0f, 3.2f, 0f), new Vector2(1.9f, 1.1f), "Z2_Cojin_PreVertical");
            CrearCheckpoint(rootEntorno, new Vector3(96.0f, 4.3f, 0f), sprCheckpoint, "Checkpoint_1_5_MedioZ2");
            InstanciarObjeto(prefabPila, rootColeccionables, new Vector3(97.0f, 5.4f, 0f), "Z2_Pila_MedioZ2");
            CrearChiclePegajoso(rootPeligros, new Vector3(97.0f, 3.85f, 0f), sprChicle, "Z2_Chicle_Suelo");
            CrearCojinMovil(rootPlataformas, sprCojin, new Vector3(103.0f, 4.0f, 0f), new Vector2(1.8f, 1.1f), EjeMovimiento.Vertical, 2.5f, 1.6f, "Z2_CojinMovil_Vertical");

            // Clip de caÃ­da 2 sobre el hueco
            CrearClipCaida(rootPeligros, new Vector3(105.5f, 11.0f, 0f), sprClip, "Z2_Clip_Caida_2");

            // Corriente de Aire Ascendente 2 sobre foso de agujas letales
            CrearCorrienteAire(rootEntorno, new Vector3(108.5f, 3.5f, 0f), new Vector2(1.5f, 2.8f), sprCorrienteAire, 16.5f, "Z2_CorrienteAire_2");
            CrearAguja(rootPeligros, new Vector3(107.0f, -0.5f, 0f), sprAguja, "Z2_Aguja_Foso1");
            CrearAguja(rootPeligros, new Vector3(109.5f, -0.5f, 0f), sprAguja, "Z2_Aguja_Foso2");

            // Miga dura en emboscada y Cojines inestables encadenados (más cercanos y con apoyo sólido)
            CrearCojinInestable(rootPlataformas, new Vector3(113.5f, 5.5f, 0f), new Vector2(2.1f, 1.1f), sprCojinInestable, "Z2_Inestable_Encadenado1");
            CrearCojinInestable(rootPlataformas, new Vector3(118.5f, 5.8f, 0f), new Vector2(2.1f, 1.1f), sprCojinInestable, "Z2_Inestable_Encadenado2");
            CrearCojin(rootPlataformas, sprCojin, new Vector3(122.0f, 5.4f, 0f), new Vector2(1.6f, 1.1f), "Z2_Cojin_ApoyoEncadenado");
            CrearMigaDura(rootEnemigos, new Vector3(120.0f, 9.5f, 0f), sprMigaDura, true, 1.2f, "Z2_MigaDura_Emboscada");
            CrearChapaVoladora(rootEnemigos, new Vector3(117.5f, 8.0f, 0f), sprChapaVoladora, 2.2f, 2.0f, "Z2_ChapaVoladora_2");

            // Salto con muelle hacia la salida de la grieta
            CrearCojin(rootPlataformas, sprCojin, new Vector3(125.5f, 5.0f, 0f), new Vector2(1.6f, 1.2f), "Z2_Cojin_MuelleGrieta");
            CrearMuelle(rootMuelles, sprMuelle, new Vector3(126.5f, 6.25f, 0f), 20.0f, clipRebote, "Z2_Muelle_SalidaGrieta");

            // Plataforma y CHECKPOINT 2 (Viga de Madera del ArmazÃ³n)
            CrearCojin(rootPlataformas, sprCojin, new Vector3(133.0f, 8.0f, 0f), new Vector2(2.6f, 1.3f), "Z2_Cojin_Checkpoint2");
            CrearCheckpoint(rootEntorno, new Vector3(133.0f, 9.3f, 0f), sprCheckpoint, "Checkpoint_2_Grietas");
            CrearBloqueSorpresa(rootBloques, new Vector3(135.5f, 12.16f, 0f), TipoRecompensa.BateriaVida, sprBloqueActivo, sprBloqueUsado, clipRebote, "Z2_Bloque_RecargaCheck2");

            // Coleccionables Zona 2
            InstanciarObjeto(prefabPila, rootColeccionables, new Vector3(73.5f, 8.5f, 0f), "Z2_Pila_CorrienteAire");
            InstanciarObjeto(prefabBoton, rootColeccionables, new Vector3(76.5f, 6.0f, 0f), "Z2_Boton_1");
            InstanciarObjeto(prefabBoton, rootColeccionables, new Vector3(84.0f, 5.8f, 0f), "Z2_Boton_2");
            InstanciarObjeto(prefabPila, rootColeccionables, new Vector3(92.0f, 5.5f, 0f), "Z2_Pila_SecretaLadrillo");
            InstanciarObjeto(prefabBoton, rootColeccionables, new Vector3(107.5f, 9.0f, 0f), "Z2_Boton_ArcoCorriente2");
            InstanciarObjeto(prefabBoton, rootColeccionables, new Vector3(121.0f, 7.5f, 0f), "Z2_Boton_Salida");

            // =========================================================================
            // ZONA 3: EL REINO DE LOS MUELLES ROTOS Y EL TRONO DE PELUSA (X in [135, 210])
            // Tramo final acrobÃ¡tico de resortes en cadena, plataformas mÃ³viles,
            // arena colosal del jefe (REY PELUSA GIGANTE) con barra de vida en pantalla,
            // y portal final del Despertar del Loro.
            // =========================================================================

            // TrampolÃ­n inicial Zona 3
            CrearCojin(rootPlataformas, sprCojin, new Vector3(138.0f, 6.2f, 0f), new Vector2(1.6f, 1.2f), "Z3_Cojin_MuelleAcrobatico1");
            CrearMuelle(rootMuelles, sprMuelle, new Vector3(139.0f, 7.45f, 0f), 21.0f, clipRebote, "Z3_Muelle_Acrobatico1");

            // Plataforma mÃ³vil horizontal sobre el gran vacÃ­o
            CrearCojinMovil(rootPlataformas, sprCojin, new Vector3(145.5f, 8.8f, 0f), new Vector2(1.8f, 1.1f), EjeMovimiento.Horizontal, 2.5f, 1.6f, "Z3_CojinMovil_1");
            CrearChapaRodante(rootEnemigos, new Vector3(145.5f, 9.8f, 0f), sprChapa, 2.8f, "Z3_ChapaRodante_Movil");

            // Segundo TrampolÃ­n encadenado en el aire
            CrearCojin(rootPlataformas, sprCojin, new Vector3(152.0f, 7.5f, 0f), new Vector2(1.6f, 1.2f), "Z3_Cojin_MuelleAcrobatico2");
            CrearMuelle(rootMuelles, sprMuelle, new Vector3(153.0f, 8.75f, 0f), 21.5f, clipRebote, "Z3_Muelle_Acrobatico2");

            // CojÃ­n con Chicle, Checkpoint Pre-Boss y puente hacia la Arena
            CrearCojin(rootPlataformas, sprCojin, new Vector3(160.0f, 10.0f, 0f), new Vector2(2.3f, 1.2f), "Z3_Cojin_AntecÃ¡mara");
            CrearCheckpoint(rootEntorno, new Vector3(158.8f, 11.2f, 0f), sprCheckpoint, "Checkpoint_3_PreBoss");
            CrearCojin(rootPlataformas, sprCojin, new Vector3(165.5f, 7.0f, 0f), new Vector2(1.8f, 1.1f), "Z3_Cojin_PuenteArena");
            CrearChiclePegajoso(rootPeligros, new Vector3(160.0f, 10.65f, 0f), sprChicle, "Z3_Chicle_AntecÃ¡mara");
            CrearPelusaSaltarina(rootEnemigos, new Vector3(161.0f, 11.8f, 0f), sprPelusaSaltarina, false, "Z3_PelusaSaltarina_Antecamara");
            CrearChapaVoladora(rootEnemigos, new Vector3(156.5f, 11.5f, 0f), sprChapaVoladora, 2.0f, 2.5f, "Z3_ChapaVoladora_3");

            // Bloque ? Mario: Recompensa de Onda de TV / Potenciador antes del Boss
            CrearBloqueSorpresa(rootBloques, new Vector3(163.5f, 14.10f, 0f), TipoRecompensa.BateriaVida, sprBloqueActivo, sprBloqueUsado, clipRebote, "Z3_Bloque_RecargaPreBoss");

            // --- ARENA DEL JEFE: EL TRONO DE PELUSA (X in [168, 196]) ---
            // Suelo sÃ³lido y continuo del coliseo del sofÃ¡
            CrearCojin(rootPlataformas, sprCojin, new Vector3(171.0f, 4.0f, 0f), new Vector2(2.6f, 1.3f), "Arena_Suelo_1");
            CrearCojin(rootPlataformas, sprCojin, new Vector3(178.0f, 4.0f, 0f), new Vector2(2.6f, 1.3f), "Arena_Suelo_2");
            CrearCojin(rootPlataformas, sprCojin, new Vector3(185.0f, 4.0f, 0f), new Vector2(2.6f, 1.3f), "Arena_Suelo_3");
            CrearCojin(rootPlataformas, sprCojin, new Vector3(192.0f, 4.0f, 0f), new Vector2(2.6f, 1.3f), "Arena_Suelo_4");

            // Plataformas elevadas en la arena para esquivar y realizar saltos aÃ©reos
            CrearCojin(rootPlataformas, sprCojin, new Vector3(173.0f, 8.0f, 0f), new Vector2(1.5f, 1.0f), "Arena_Plataforma_Izq");
            CrearCojin(rootPlataformas, sprCojin, new Vector3(189.0f, 8.0f, 0f), new Vector2(1.5f, 1.0f), "Arena_Plataforma_Der");
            CrearMuelle(rootMuelles, sprMuelle, new Vector3(173.0f, 9.15f, 0f), 17.0f, clipRebote, "Arena_Muelle_Esquive");

            // 8. Meta Final / Portal Despertar del Loro (Se activa tras vencer al Rey Pelusa)
            GameObject rootMeta = new GameObject("=== META DESPERTAR LORO ===");
            rootMeta.transform.position = new Vector3(203.5f, 5.5f, 0f);
            var srMeta = rootMeta.AddComponent<SpriteRenderer>();
            srMeta.sprite = sprMeta;
            srMeta.sortingOrder = 4;
            var colMeta = rootMeta.AddComponent<BoxCollider2D>();
            colMeta.isTrigger = true;
            colMeta.size = new Vector2(1.8f, 2.8f);
            rootMeta.AddComponent<Fase2_Mundo>().Configurar(TipoElemento.MetaSalida);

            // Plataforma final del portal
            CrearCojin(rootPlataformas, sprCojin, new Vector3(203.5f, 3.8f, 0f), new Vector2(2.6f, 1.4f), "Cojin_PlataformaMeta");

            // Instanciar al JEFE: REY PELUSA GIGANTE en el centro de la arena
            CrearReyPelusa(rootEnemigos, new Vector3(182.0f, 6.5f, 0f), sprReyPelusa, sprPelusa, rootMeta, prefabPila, "ReyPelusa_Boss");

            // Coleccionables Zona 3
            InstanciarObjeto(prefabBoton, rootColeccionables, new Vector3(142.0f, 10.5f, 0f), "Z3_Boton_1");
            InstanciarObjeto(prefabBoton, rootColeccionables, new Vector3(149.0f, 11.2f, 0f), "Z3_Boton_2");
            InstanciarObjeto(prefabPila, rootColeccionables, new Vector3(160.0f, 12.0f, 0f), "Z3_Pila_Antecamara");
            InstanciarObjeto(prefabBoton, rootColeccionables, new Vector3(173.0f, 10.5f, 0f), "Z3_Boton_Arena1");
            InstanciarObjeto(prefabBoton, rootColeccionables, new Vector3(189.0f, 10.5f, 0f), "Z3_Boton_Arena2");

            // 9. Zona de Muerte (Abismo inferior a lo largo de todo el nivel con captura inmediata de caÃ­das)
            GameObject rootZonaMuerte = new GameObject("=== ZONA MUERTE ===");
            rootZonaMuerte.transform.position = new Vector3(100f, -4.5f, 0f);
            var colMuerte = rootZonaMuerte.AddComponent<BoxCollider2D>();
            colMuerte.isTrigger = true;
            colMuerte.size = new Vector2(360f, 5.0f);
            rootZonaMuerte.AddComponent<Fase2_Mundo>().Configurar(TipoElemento.ZonaMuerte);

            // 10. Jugador: El Mando a Distancia (Order in Layer = 4)
            GameObject objMando = new GameObject("MandoJugador");
            objMando.tag = "Player";
            objMando.transform.position = new Vector3(-4.5f, 0.8f, 0f);

            var srMando = objMando.AddComponent<SpriteRenderer>();
            srMando.sprite = sprMando;
            srMando.sortingOrder = 4;

            var rbMando = objMando.AddComponent<Rigidbody2D>();
            rbMando.bodyType = RigidbodyType2D.Dynamic;
            rbMando.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rbMando.interpolation = RigidbodyInterpolation2D.Interpolate;
            rbMando.constraints = RigidbodyConstraints2D.FreezeRotation;
            rbMando.gravityScale = 2.6f;
            rbMando.mass = 1f;

            var matSinFriccion = ObtenerMaterialSinFriccion();
            rbMando.sharedMaterial = matSinFriccion;

            var colMando = objMando.AddComponent<CapsuleCollider2D>();
            colMando.size = new Vector2(0.85f, 2.40f);
            colMando.offset = Vector2.zero;
            colMando.direction = CapsuleDirection2D.Vertical;
            colMando.sharedMaterial = matSinFriccion;

            GameObject objPuntoDisparo = new GameObject("PuntoDisparo");
            objPuntoDisparo.transform.SetParent(objMando.transform);
            objPuntoDisparo.transform.localPosition = new Vector3(0.55f, 0.05f, 0f);

            GameObject objPuntoSuelo = new GameObject("PuntoSuelo");
            objPuntoSuelo.transform.SetParent(objMando.transform);
            objPuntoSuelo.transform.localPosition = new Vector3(0f, -1.20f, 0f);

            var scriptMando = objMando.AddComponent<Fase2_Player>();
            SerializedObject soMando = new SerializedObject(scriptMando);
            soMando.FindProperty("prefabSenial").objectReferenceValue = prefabSenial;
            soMando.FindProperty("prefabOndaTV").objectReferenceValue = prefabOndaTV;
            soMando.FindProperty("puntoDisparo").objectReferenceValue = objPuntoDisparo.transform;
            soMando.FindProperty("puntoSuelo").objectReferenceValue = objPuntoSuelo.transform;
            soMando.FindProperty("velocidadMax").floatValue = 8.5f;
            soMando.FindProperty("aceleracion").floatValue = 55f;
            soMando.FindProperty("deceleracion").floatValue = 50f;
            soMando.FindProperty("fuerzaSalto").floatValue = 15.5f;
            soMando.FindProperty("gravedadCaida").floatValue = 3.0f;
            soMando.FindProperty("gravedadSaltoCorto").floatValue = 4.5f;
            soMando.FindProperty("tiempoCoyote").floatValue = 0.20f;
            soMando.FindProperty("tiempoBufferSalto").floatValue = 0.15f;
            soMando.FindProperty("tamanioCajaSuelo").vector2Value = new Vector2(0.60f, 0.16f);
            soMando.FindProperty("vidasMax").intValue = 5;
            soMando.FindProperty("vidasActuales").intValue = 5;
            soMando.FindProperty("bateriaMax").floatValue = 200f;
            soMando.FindProperty("bateriaActual").floatValue = 200f;
            soMando.FindProperty("costeInfrarrojo").floatValue = 4f;
            soMando.FindProperty("costeOndaTV").floatValue = 12f;
            soMando.FindProperty("limitesXCamara").vector2Value = new Vector2(-5f, 212f);
            soMando.FindProperty("limitesYCamara").vector2Value = new Vector2(-3f, 20f);
            soMando.ApplyModifiedProperties();

            // 11. Cámara Principal (El seguimiento lo gestiona Fase2_Player)
            GameObject objCamara = new GameObject("Main Camera");
            objCamara.tag = "MainCamera";
            objCamara.transform.position = new Vector3(-3f, 1.8f, -10f);
            var cam = objCamara.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5.5f;
            cam.targetDisplay = 0;
            cam.cullingMask = ~0;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.12f, 0.08f, 0.09f, 1f);
            objCamara.AddComponent<AudioListener>();

            // 12. UI y Canvas (HUD de baterÃ­as, vidas, puntos, Barra Boss, Game Over y Victoria)
            ConstruirUI(fontDefault);

            // 13. Guardar escena
            EditorSceneManager.SaveScene(scene, SCENE_PATH);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[ConstructorFasePlataformas] Â¡FasePlataformas de 3 zonas y Boss construida con Ã©xito en " + SCENE_PATH + "!");
        }
        catch (System.Exception ex)
        {
            Debug.LogError("[ConstructorFasePlataformas] Error durante la construcciÃ³n: " + ex);
        }
    }

    #region MÃ©todos de ConstrucciÃ³n de Objetos y Prefabs

    private static PhysicsMaterial2D matSinFriccionShared;
    private static PhysicsMaterial2D ObtenerMaterialSinFriccion()
    {
        if (matSinFriccionShared == null)
        {
            matSinFriccionShared = new PhysicsMaterial2D("MaterialSofaSinFriccion")
            {
                friction = 0f,
                bounciness = 0f
            };
        }
        return matSinFriccionShared;
    }

    private static void CrearCojin(GameObject parent, Sprite sprite, Vector3 posicion, Vector2 escala, string nombre)
    {
        GameObject cojin = new GameObject(nombre);
        cojin.transform.SetParent(parent.transform);
        cojin.transform.position = posicion;
        cojin.transform.localScale = new Vector3(escala.x, escala.y, 1f);

        var sr = cojin.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 1;

        var rb = cojin.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;

        var col = cojin.AddComponent<BoxCollider2D>();
        col.size = new Vector2(3.75f, 1.25f);
        col.offset = Vector2.zero;
        col.isTrigger = false;
        col.sharedMaterial = ObtenerMaterialSinFriccion();
    }

    private static void CrearCojinMovil(GameObject parent, Sprite sprite, Vector3 posicion, Vector2 escala, EjeMovimiento eje, float dist, float vel, string nombre)
    {
        GameObject cojin = new GameObject(nombre);
        cojin.transform.SetParent(parent.transform);
        cojin.transform.position = posicion;
        cojin.transform.localScale = new Vector3(escala.x, escala.y, 1f);

        var sr = cojin.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 2;
        sr.color = new Color(0.88f, 0.42f, 0.35f, 1f);

        var rb = cojin.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.simulated = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        var col = cojin.AddComponent<BoxCollider2D>();
        col.size = new Vector2(3.75f, 1.25f);
        col.offset = Vector2.zero;
        col.isTrigger = false;
        col.sharedMaterial = ObtenerMaterialSinFriccion();

        var script = cojin.AddComponent<Fase2_Mundo>();
        Vector3 offset = eje == EjeMovimiento.Horizontal ? Vector3.right * dist : Vector3.up * dist;
        script.ConfigurarCojinMovil(offset, vel);
    }

    private static void CrearCojinInestable(GameObject parent, Vector3 posicion, Vector2 escala, Sprite sprite, string nombre)
    {
        GameObject cojin = new GameObject(nombre);
        cojin.transform.SetParent(parent.transform);
        cojin.transform.position = posicion;
        cojin.transform.localScale = new Vector3(escala.x, escala.y, 1f);

        var sr = cojin.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 2;

        var rb = cojin.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;

        var col = cojin.AddComponent<BoxCollider2D>();
        col.size = new Vector2(3.0f, 1.0f);
        col.offset = Vector2.zero;
        col.isTrigger = false;
        col.sharedMaterial = ObtenerMaterialSinFriccion();

        var script = cojin.AddComponent<Fase2_Mundo>();
        script.Configurar(TipoElemento.CojinInestable);
    }

    private static void CrearCojinAplastador(GameObject parent, Vector3 posicion, float bajada, Sprite sprite, string nombre)
    {
        GameObject cojin = new GameObject(nombre);
        cojin.transform.SetParent(parent.transform);
        cojin.transform.position = posicion;

        var sr = cojin.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 2;

        var col = cojin.AddComponent<BoxCollider2D>();
        col.size = new Vector2(2.6f, 1.4f);
        col.offset = Vector2.zero;
        col.isTrigger = false;
        col.sharedMaterial = ObtenerMaterialSinFriccion();

        var script = cojin.AddComponent<Fase2_Mundo>();
        script.ConfigurarCojinMovil(Vector3.down * bajada, 1.6f);
        script.Configurar(TipoElemento.CojinAplastador);
    }

    private static void CrearBloqueSorpresa(GameObject parent, Vector3 posicion, TipoRecompensa recompensa, Sprite spriteActivo, Sprite spriteUsado, AudioClip clip, string nombre)
    {
        GameObject bloque = new GameObject(nombre);
        bloque.transform.SetParent(parent.transform);
        bloque.transform.position = posicion;

        var sr = bloque.AddComponent<SpriteRenderer>();
        sr.sprite = spriteActivo;
        sr.sortingOrder = 4;

        var rb = bloque.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;

        var col = bloque.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1f, 1f);
        col.offset = Vector2.zero;
        col.isTrigger = false;
        col.sharedMaterial = ObtenerMaterialSinFriccion();

        var script = bloque.AddComponent<Fase2_Mundo>();
        script.Configurar(TipoElemento.BloqueSorpresa);
    }

    private static void CrearBloqueLadrillo(GameObject parent, Vector3 posicion, Sprite sprite, AudioClip clip, string nombre)
    {
        GameObject bloque = new GameObject(nombre);
        bloque.transform.SetParent(parent.transform);
        bloque.transform.position = posicion;

        var sr = bloque.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 4;

        var rb = bloque.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;

        var col = bloque.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1f, 1f);
        col.offset = Vector2.zero;
        col.isTrigger = false;
        col.sharedMaterial = ObtenerMaterialSinFriccion();

        var script = bloque.AddComponent<Fase2_Mundo>();
        script.Configurar(TipoElemento.BloqueLadrillo);
    }

    private static void CrearCorrienteAire(GameObject parent, Vector3 posicion, Vector2 escala, Sprite sprite, float fuerza, string nombre)
    {
        GameObject corriente = new GameObject(nombre);
        corriente.transform.SetParent(parent.transform);
        corriente.transform.position = posicion;
        corriente.transform.localScale = new Vector3(escala.x, escala.y, 1f);

        var sr = corriente.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 2;
        sr.color = new Color(1f, 1f, 1f, 0.75f);

        var col = corriente.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1.2f, 2.5f);
        col.offset = Vector2.zero;
        col.isTrigger = true;

        var script = corriente.AddComponent<Fase2_Mundo>();
        script.Configurar(TipoElemento.CorrienteAire);
    }

    private static void CrearPelusaSaltarina(GameObject parent, Vector3 posicion, Sprite sprite, bool haciaDerecha, string nombre)
    {
        GameObject pelusa = new GameObject(nombre);
        pelusa.tag = "Enemigo";
        pelusa.transform.SetParent(parent.transform);
        pelusa.transform.position = posicion;

        var sr = pelusa.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 4;

        var col = pelusa.AddComponent<CircleCollider2D>();
        col.radius = 0.45f;
        col.isTrigger = false;

        var script = pelusa.AddComponent<EnemigoUnificado>();
        script.Configurar(TipoEnemigo.PelusaSaltarina, 1, 1.9f, 1);
    }

    private static void CrearMigaDura(GameObject parent, Vector3 posicion, Sprite sprite, bool esEmboscada, float vel, string nombre)
    {
        GameObject miga = new GameObject(nombre);
        miga.tag = "Enemigo";
        miga.transform.SetParent(parent.transform);
        miga.transform.position = posicion;

        var sr = miga.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 4;

        var col = miga.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.9f, 0.9f);
        col.isTrigger = false;

        var script = miga.AddComponent<EnemigoUnificado>();
        script.Configurar(TipoEnemigo.MigaRodante, 2, vel, 1);
    }

    private static void CrearPalomitaRodante(GameObject parent, Vector3 posicion, Sprite sprite, float vel, string nombre)
    {
        GameObject palomita = new GameObject(nombre);
        palomita.tag = "Enemigo";
        palomita.transform.SetParent(parent.transform);
        palomita.transform.position = posicion;

        var sr = palomita.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 4;

        var col = palomita.AddComponent<CircleCollider2D>();
        col.radius = 0.45f;
        col.isTrigger = false;

        var script = palomita.AddComponent<EnemigoUnificado>();
        script.Configurar(TipoEnemigo.MigaRodante, 1, vel, 1);
    }

    private static void CrearChapaRodante(GameObject parent, Vector3 posicion, Sprite sprite, float vel, string nombre)
    {
        CrearPalomitaRodante(parent, posicion, sprite, vel, nombre);
    }

    private static void CrearChapaVoladora(GameObject parent, Vector3 posicion, Sprite sprite, float dist, float vel, string nombre)
    {
        GameObject chapa = new GameObject(nombre);
        chapa.tag = "Enemigo";
        chapa.transform.SetParent(parent.transform);
        chapa.transform.position = posicion;

        var sr = chapa.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 4;

        var col = chapa.AddComponent<CircleCollider2D>();
        col.radius = 0.45f;
        col.isTrigger = true;

        var script = chapa.AddComponent<EnemigoUnificado>();
        script.Configurar(TipoEnemigo.AcaroVolador, 1, vel, 1);
    }

    private static void CrearChiclePegajoso(GameObject parent, Vector3 posicion, Sprite sprite, string nombre)
    {
        GameObject chicle = new GameObject(nombre);
        chicle.tag = "Enemigo";
        chicle.transform.SetParent(parent.transform);
        chicle.transform.position = posicion;

        var sr = chicle.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 3;

        var col = chicle.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1.3f, 0.6f);
        col.offset = new Vector2(0f, 0.1f);
        col.isTrigger = true;

        var script = chicle.AddComponent<EnemigoUnificado>();
        script.Configurar(TipoEnemigo.ChiclePegajoso, 1, 0f, 1);
    }

    private static void CrearAcaroEmboscador(GameObject parent, Vector3 posicion, Sprite sprite, string nombre)
    {
        GameObject acaro = new GameObject(nombre);
        acaro.tag = "Enemigo";
        acaro.transform.SetParent(parent.transform);
        acaro.transform.position = posicion;

        var sr = acaro.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 4;

        var col = acaro.AddComponent<CircleCollider2D>();
        col.radius = 0.45f;
        col.isTrigger = false;

        var script = acaro.AddComponent<EnemigoUnificado>();
        script.Configurar(TipoEnemigo.AcaroEmboscador, 1, 0f, 1);
    }

    private static void CrearClipCaida(GameObject parent, Vector3 posicion, Sprite sprite, string nombre)
    {
        GameObject clip = new GameObject(nombre);
        clip.tag = "Enemigo";
        clip.transform.SetParent(parent.transform);
        clip.transform.position = posicion;

        var sr = clip.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 3;

        var col = clip.AddComponent<BoxCollider2D>();
        col.size = new Vector2(0.6f, 1.2f);
        col.offset = Vector2.zero;
        col.isTrigger = false;

        var script = clip.AddComponent<EnemigoUnificado>();
        script.Configurar(TipoEnemigo.ClipPeligro, 1, 0f, 1);
    }

    private static void CrearAguja(GameObject parent, Vector3 posicion, Sprite sprite, string nombre)
    {
        GameObject aguja = new GameObject(nombre);
        aguja.tag = "Enemigo";
        aguja.transform.SetParent(parent.transform);
        aguja.transform.position = posicion;

        var sr = aguja.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 2;

        var col = aguja.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(0.7f, 1.4f);
        col.offset = new Vector2(0f, 0.7f);

        var script = aguja.AddComponent<Fase2_Mundo>();
        script.Configurar(TipoElemento.PeligroGrapas);
    }

    private static void CrearReyPelusa(GameObject parent, Vector3 posicion, Sprite spriteRey, Sprite spriteMinion, GameObject portalMeta, GameObject prefabPila, string nombre)
    {
        GameObject rey = new GameObject(nombre);
        rey.tag = "Enemigo";
        rey.transform.SetParent(parent.transform);
        rey.transform.position = posicion;

        var sr = rey.AddComponent<SpriteRenderer>();
        sr.sprite = spriteRey;
        sr.sortingOrder = 4;

        var col = rey.AddComponent<CircleCollider2D>();
        col.radius = 1.3f;
        col.isTrigger = false;

        var script = rey.AddComponent<EnemigoUnificado>();
        script.Configurar(TipoEnemigo.ReyPelusaBoss, 12, 1.6f, 1);
    }

    private static void CrearCheckpoint(GameObject parent, Vector3 posicion, Sprite sprite, string nombre)
    {
        GameObject checkpoint = new GameObject(nombre);
        checkpoint.transform.SetParent(parent.transform);
        checkpoint.transform.position = posicion;

        var sr = checkpoint.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 4;

        var col = checkpoint.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1.2f, 1.8f);
        col.offset = new Vector2(0f, 0.9f);

        var script = checkpoint.AddComponent<Fase2_Mundo>();
        script.Configurar(TipoElemento.Checkpoint);
    }

    private static void CrearMuelle(GameObject parent, Sprite sprite, Vector3 posicion, float fuerza, AudioClip clip, string nombre)
    {
        GameObject muelle = new GameObject(nombre);
        muelle.transform.SetParent(parent.transform);
        muelle.transform.position = posicion;

        var sr = muelle.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 4;

        var col = muelle.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1.2f, 0.9f);
        col.offset = new Vector2(0f, 0.15f);

        var scriptMuelle = muelle.AddComponent<Fase2_Mundo>();
        scriptMuelle.ConfigurarMuelle(fuerza);
    }

    private static GameObject CrearPrefabSenial(Sprite sprite)
    {
        string path = PREFABS_DIR + "SenialInfrarroja.prefab";
        GameObject go = new GameObject("SenialInfrarroja");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 5;

        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.25f;

        var script = go.AddComponent<EnemigoUnificado>();
        script.ConfigurarProyectilJugador(1, 13.5f);

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static GameObject CrearPrefabOndaTV(Sprite sprite)
    {
        string path = PREFABS_DIR + "ProyectilOndaTV.prefab";
        GameObject go = new GameObject("ProyectilOndaTV");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 5;

        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.45f;

        var script = go.AddComponent<EnemigoUnificado>();
        script.ConfigurarProyectilJugador(3, 15f);

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static GameObject CrearPrefabPelusa(Sprite sprite)
    {
        string path = PREFABS_DIR + "PelusaEnemigo.prefab";
        GameObject go = new GameObject("PelusaEnemigo");
        go.tag = "Enemigo";

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 4;

        var col = go.AddComponent<CircleCollider2D>();
        col.radius = 0.45f;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        var script = go.AddComponent<EnemigoUnificado>();
        script.Configurar(TipoEnemigo.PelusaBasica, 1, 1.8f, 1);

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static GameObject CrearPrefabPila(Sprite sprite)
    {
        string path = PREFABS_DIR + "PilaColeccionable.prefab";
        GameObject go = new GameObject("PilaColeccionable");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 4;

        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.35f;

        var script = go.AddComponent<Fase2_Mundo>();
        script.ConfigurarColeccionable(60f, 100);

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static GameObject CrearPrefabBoton(Sprite sprite)
    {
        string path = PREFABS_DIR + "BotonMoneda.prefab";
        GameObject go = new GameObject("BotonMoneda");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 4;

        var col = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.35f;

        var script = go.AddComponent<Fase2_Mundo>();
        script.ConfigurarColeccionable(0f, 50);

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static GameObject CrearPrefabGrapas(Sprite sprite)
    {
        string path = PREFABS_DIR + "GrapaSofa.prefab";
        GameObject go = new GameObject("GrapaSofa");
        go.tag = "Enemigo";

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 2;

        var col = go.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1.4f, 0.65f);
        col.offset = new Vector2(0f, 0.15f);

        var script = go.AddComponent<Fase2_Mundo>();
        script.Configurar(TipoElemento.PeligroGrapas);

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static GameObject CrearPrefabAcaro(Sprite sprite)
    {
        string path = PREFABS_DIR + "AcaroVolador.prefab";
        GameObject go = new GameObject("AcaroVolador");
        go.tag = "Enemigo";

        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 4;

        var col = go.AddComponent<CircleCollider2D>();
        col.radius = 0.5f;

        var script = go.AddComponent<EnemigoUnificado>();
        script.Configurar(TipoEnemigo.AcaroVolador, 1, 1.5f, 1);

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static GameObject InstanciarObjeto(GameObject prefab, GameObject parent, Vector3 pos, string nombre)
    {
        GameObject instancia = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instancia.name = nombre;
        instancia.transform.SetParent(parent.transform);
        instancia.transform.position = pos;
        return instancia;
    }

    private static GameObject InstanciarAcaro(GameObject prefab, GameObject parent, Vector3 pos, TipoPatrulla tipo, float dist, float vel, string nombre)
    {
        GameObject instancia = InstanciarObjeto(prefab, parent, pos, nombre);
        var script = instancia.GetComponent<EnemigoUnificado>();
        if (script != null)
        {
            script.Configurar(TipoEnemigo.AcaroVolador, 1, vel, 1);
        }
        return instancia;
    }

    private static void ConstruirUI(Font font)
    {
        GameObject objCanvas = new GameObject("Canvas_SofaHUD");
        var canvas = objCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = objCanvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        objCanvas.AddComponent<GraphicRaycaster>();

        // Asegurar EventSystem con InputSystemUIInputModule en la escena
        if (Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject objES = new GameObject("EventSystem");
            objES.AddComponent<UnityEngine.EventSystems.EventSystem>();
            objES.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        GameObject objPanelHUD = new GameObject("Panel_HUD");
        objPanelHUD.transform.SetParent(objCanvas.transform, false);
        var rtHUD = objPanelHUD.AddComponent<RectTransform>();
        rtHUD.anchorMin = new Vector2(0, 1);
        rtHUD.anchorMax = new Vector2(1, 1);
        rtHUD.pivot = new Vector2(0.5f, 1);
        rtHUD.anchoredPosition = Vector2.zero;
        rtHUD.sizeDelta = new Vector2(0, 90);

        // 1. Indicador de Vidas del Mando
        GameObject objTextoVidas = new GameObject("TextoVidas");
        objTextoVidas.transform.SetParent(objPanelHUD.transform, false);
        var rtVidas = objTextoVidas.AddComponent<RectTransform>();
        rtVidas.anchorMin = new Vector2(0, 0.5f);
        rtVidas.anchorMax = new Vector2(0, 0.5f);
        rtVidas.pivot = new Vector2(0, 0.5f);
        rtVidas.anchoredPosition = new Vector2(30, 0);
        rtVidas.sizeDelta = new Vector2(250, 50);
        var txtVidas = objTextoVidas.AddComponent<Text>();
        txtVidas.font = font;
        txtVidas.fontSize = 26;
        txtVidas.fontStyle = FontStyle.Bold;
        txtVidas.color = new Color(1f, 0.35f, 0.45f, 1f);
        txtVidas.text = "VIDAS: â¤ï¸â¤ï¸â¤ï¸ (3)";

        // 2. Barra Visual de BaterÃ­a de Disparo
        GameObject objContenedorBarra = new GameObject("ContenedorBarraBateria");
        objContenedorBarra.transform.SetParent(objPanelHUD.transform, false);
        var rtCBar = objContenedorBarra.AddComponent<RectTransform>();
        rtCBar.anchorMin = new Vector2(0, 0.5f);
        rtCBar.anchorMax = new Vector2(0, 0.5f);
        rtCBar.pivot = new Vector2(0, 0.5f);
        rtCBar.anchoredPosition = new Vector2(290, 0);
        rtCBar.sizeDelta = new Vector2(190, 24);
        var imgBgBat = objContenedorBarra.AddComponent<Image>();
        imgBgBat.color = new Color(0.12f, 0.12f, 0.14f, 0.90f);

        GameObject objRellenoBateria = new GameObject("RellenoBateria");
        objRellenoBateria.transform.SetParent(objContenedorBarra.transform, false);
        var rtRellenoBat = objRellenoBateria.AddComponent<RectTransform>();
        rtRellenoBat.anchorMin = Vector2.zero;
        rtRellenoBat.anchorMax = Vector2.one;
        rtRellenoBat.sizeDelta = Vector2.zero;
        var imgFillBat = objRellenoBateria.AddComponent<Image>();
        imgFillBat.type = Image.Type.Filled;
        imgFillBat.fillMethod = Image.FillMethod.Horizontal;
        imgFillBat.fillOrigin = 0;
        imgFillBat.fillAmount = 1f;
        imgFillBat.color = new Color(0.2f, 1f, 0.4f, 1f);

        // 3. Texto con Porcentaje de BaterÃ­a y PowerUps
        GameObject objTextoBaterias = new GameObject("TextoBaterias");
        objTextoBaterias.transform.SetParent(objPanelHUD.transform, false);
        var rtBat = objTextoBaterias.AddComponent<RectTransform>();
        rtBat.anchorMin = new Vector2(0, 0.5f);
        rtBat.anchorMax = new Vector2(0, 0.5f);
        rtBat.pivot = new Vector2(0, 0.5f);
        rtBat.anchoredPosition = new Vector2(495, 0);
        rtBat.sizeDelta = new Vector2(480, 50);
        var txtBat = objTextoBaterias.AddComponent<Text>();
        txtBat.font = font;
        txtBat.fontSize = 24;
        txtBat.fontStyle = FontStyle.Bold;
        txtBat.color = new Color(0.2f, 1f, 0.4f, 1f);
        txtBat.text = "BATERÃA: ðŸ”‹ 100/100%";

        // 4. Cartel de Alerta Visual "Â¡SIN BATERÃA!"
        GameObject objAvisoSinBat = new GameObject("TextoAvisoSinBateria");
        objAvisoSinBat.transform.SetParent(objCanvas.transform, false);
        var rtAviso = objAvisoSinBat.AddComponent<RectTransform>();
        rtAviso.anchorMin = new Vector2(0.5f, 1f);
        rtAviso.anchorMax = new Vector2(0.5f, 1f);
        rtAviso.pivot = new Vector2(0.5f, 1f);
        rtAviso.anchoredPosition = new Vector2(0, -95);
        rtAviso.sizeDelta = new Vector2(700, 50);
        var txtAvisoBat = objAvisoSinBat.AddComponent<Text>();
        txtAvisoBat.font = font;
        txtAvisoBat.fontSize = 30;
        txtAvisoBat.fontStyle = FontStyle.Bold;
        txtAvisoBat.alignment = TextAnchor.MiddleCenter;
        txtAvisoBat.color = new Color(1f, 0.22f, 0.22f, 1f);
        txtAvisoBat.text = "Â¡SIN BATERÃA! BUSCA PILAS ðŸ”‹";
        objAvisoSinBat.SetActive(false);

        // 5. PuntuaciÃ³n
        GameObject objTextoPuntos = new GameObject("TextoPuntuacion");
        objTextoPuntos.transform.SetParent(objPanelHUD.transform, false);
        var rtPts = objTextoPuntos.AddComponent<RectTransform>();
        rtPts.anchorMin = new Vector2(1, 0.5f);
        rtPts.anchorMax = new Vector2(1, 0.5f);
        rtPts.pivot = new Vector2(1, 0.5f);
        rtPts.anchoredPosition = new Vector2(-30, 0);
        rtPts.sizeDelta = new Vector2(300, 50);
        var txtPts = objTextoPuntos.AddComponent<Text>();
        txtPts.font = font;
        txtPts.fontSize = 28;
        txtPts.fontStyle = FontStyle.Bold;
        txtPts.alignment = TextAnchor.MiddleRight;
        txtPts.color = new Color(1f, 0.85f, 0.2f, 1f);
        txtPts.text = "PUNTOS: 000000";

        // Panel Barra de Vida del Boss (Rey Pelusa)
        GameObject objPanelBoss = new GameObject("Panel_BossBar");
        objPanelBoss.transform.SetParent(objCanvas.transform, false);
        var rtPB = objPanelBoss.AddComponent<RectTransform>();
        rtPB.anchorMin = new Vector2(0.5f, 1f);
        rtPB.anchorMax = new Vector2(0.5f, 1f);
        rtPB.pivot = new Vector2(0.5f, 1f);
        rtPB.anchoredPosition = new Vector2(0f, -80f);
        rtPB.sizeDelta = new Vector2(550, 65);

        GameObject objTxtNomBoss = new GameObject("TextoNombreBoss");
        objTxtNomBoss.transform.SetParent(objPanelBoss.transform, false);
        var rtNomB = objTxtNomBoss.AddComponent<RectTransform>();
        rtNomB.anchorMin = new Vector2(0f, 0.55f);
        rtNomB.anchorMax = new Vector2(1f, 1f);
        rtNomB.sizeDelta = Vector2.zero;
        var txtNomB = objTxtNomBoss.AddComponent<Text>();
        txtNomB.font = font;
        txtNomB.fontSize = 20;
        txtNomB.fontStyle = FontStyle.Bold;
        txtNomB.alignment = TextAnchor.MiddleCenter;
        txtNomB.color = new Color(1f, 0.9f, 0.4f, 1f);
        txtNomB.text = "ðŸ‘‘ REY PELUSA GIGANTE";

        GameObject objBgBar = new GameObject("FondoBarraBoss");
        objBgBar.transform.SetParent(objPanelBoss.transform, false);
        var rtBgBar = objBgBar.AddComponent<RectTransform>();
        rtBgBar.anchorMin = new Vector2(0f, 0f);
        rtBgBar.anchorMax = new Vector2(1f, 0.50f);
        rtBgBar.sizeDelta = Vector2.zero;
        var imgBgBar = objBgBar.AddComponent<Image>();
        imgBgBar.color = new Color(0.12f, 0.08f, 0.1f, 0.92f);

        GameObject objRellenoBar = new GameObject("RellenoBarraBoss");
        objRellenoBar.transform.SetParent(objBgBar.transform, false);
        var rtRelleno = objRellenoBar.AddComponent<RectTransform>();
        rtRelleno.anchorMin = Vector2.zero;
        rtRelleno.anchorMax = Vector2.one;
        rtRelleno.sizeDelta = Vector2.zero;
        var imgFill = objRellenoBar.AddComponent<Image>();
        imgFill.type = Image.Type.Filled;
        imgFill.fillMethod = Image.FillMethod.Horizontal;
        imgFill.fillOrigin = 0;
        imgFill.fillAmount = 1f;
        imgFill.color = new Color(0.95f, 0.22f, 0.35f, 1f);

        GameObject objTxtVidaBoss = new GameObject("TextoVidaBoss");
        objTxtVidaBoss.transform.SetParent(objBgBar.transform, false);
        var rtVB = objTxtVidaBoss.AddComponent<RectTransform>();
        rtVB.anchorMin = Vector2.zero;
        rtVB.anchorMax = Vector2.one;
        rtVB.sizeDelta = Vector2.zero;
        var txtVB = objTxtVidaBoss.AddComponent<Text>();
        txtVB.font = font;
        txtVB.fontSize = 16;
        txtVB.fontStyle = FontStyle.Bold;
        txtVB.alignment = TextAnchor.MiddleCenter;
        txtVB.color = Color.white;
        txtVB.text = "12 / 12 PS";

        objPanelBoss.SetActive(false);

        // Panel Game Over
        GameObject objPanelGameOver = new GameObject("Panel_GameOver");
        objPanelGameOver.transform.SetParent(objCanvas.transform, false);
        var rtGO = objPanelGameOver.AddComponent<RectTransform>();
        rtGO.anchorMin = Vector2.zero;
        rtGO.anchorMax = Vector2.one;
        rtGO.sizeDelta = Vector2.zero;
        var imgGO = objPanelGameOver.AddComponent<Image>();
        imgGO.color = new Color(0.08f, 0.05f, 0.06f, 0.94f);

        GameObject objTextoGO = new GameObject("TextoGameOver");
        objTextoGO.transform.SetParent(objPanelGameOver.transform, false);
        var rtTxtGO = objTextoGO.AddComponent<RectTransform>();
        rtTxtGO.anchoredPosition = new Vector2(0, 110);
        rtTxtGO.sizeDelta = new Vector2(800, 80);
        var txtGO = objTextoGO.AddComponent<Text>();
        txtGO.font = font;
        txtGO.fontSize = 54;
        txtGO.fontStyle = FontStyle.Bold;
        txtGO.alignment = TextAnchor.MiddleCenter;
        txtGO.color = new Color(0.95f, 0.22f, 0.25f, 1f);
        txtGO.text = "Â¡BATERÃA AGOTADA!";

        GameObject objSubGO = new GameObject("SubtextoGameOver");
        objSubGO.transform.SetParent(objPanelGameOver.transform, false);
        var rtSubGO = objSubGO.AddComponent<RectTransform>();
        rtSubGO.anchoredPosition = new Vector2(0, 45);
        rtSubGO.sizeDelta = new Vector2(800, 45);
        var txtSubGO = objSubGO.AddComponent<Text>();
        txtSubGO.font = font;
        txtSubGO.fontSize = 26;
        txtSubGO.alignment = TextAnchor.MiddleCenter;
        txtSubGO.color = new Color(0.85f, 0.85f, 0.85f, 1f);
        txtSubGO.text = "El mando quedÃ³ atrapado entre los cojines...";

        GameObject objPuntosGO = new GameObject("TextoPuntosGameOver");
        objPuntosGO.transform.SetParent(objPanelGameOver.transform, false);
        var rtPtsGO = objPuntosGO.AddComponent<RectTransform>();
        rtPtsGO.anchoredPosition = new Vector2(0, -10);
        rtPtsGO.sizeDelta = new Vector2(500, 40);
        var txtPtsGO = objPuntosGO.AddComponent<Text>();
        txtPtsGO.font = font;
        txtPtsGO.fontSize = 24;
        txtPtsGO.alignment = TextAnchor.MiddleCenter;
        txtPtsGO.color = new Color(1f, 0.85f, 0.2f, 1f);
        txtPtsGO.text = "PuntuaciÃ³n: 0";

        // BotÃ³n Reiniciar
        GameObject objBtnReiniciar = new GameObject("BotonReiniciar");
        objBtnReiniciar.transform.SetParent(objPanelGameOver.transform, false);
        var rtBtnR = objBtnReiniciar.AddComponent<RectTransform>();
        rtBtnR.anchoredPosition = new Vector2(-130, -90);
        rtBtnR.sizeDelta = new Vector2(220, 55);
        var imgBtnR = objBtnReiniciar.AddComponent<Image>();
        imgBtnR.color = new Color(0.22f, 0.65f, 0.35f, 1f);
        var btnReiniciar = objBtnReiniciar.AddComponent<Button>();

        GameObject objTxtBtnR = new GameObject("TextoBotonReiniciar");
        objTxtBtnR.transform.SetParent(objBtnReiniciar.transform, false);
        var rtTxtBtnR = objTxtBtnR.AddComponent<RectTransform>();
        rtTxtBtnR.sizeDelta = rtBtnR.sizeDelta;
        var txtBtnR = objTxtBtnR.AddComponent<Text>();
        txtBtnR.font = font;
        txtBtnR.fontSize = 22;
        txtBtnR.alignment = TextAnchor.MiddleCenter;
        txtBtnR.color = Color.white;
        txtBtnR.text = "REINTENTAR";

        // BotÃ³n MenÃº
        GameObject objBtnMenu = new GameObject("BotonMenu");
        objBtnMenu.transform.SetParent(objPanelGameOver.transform, false);
        var rtBtnM = objBtnMenu.AddComponent<RectTransform>();
        rtBtnM.anchoredPosition = new Vector2(130, -90);
        rtBtnM.sizeDelta = new Vector2(220, 55);
        var imgBtnM = objBtnMenu.AddComponent<Image>();
        imgBtnM.color = new Color(0.4f, 0.45f, 0.55f, 1f);
        var btnMenu = objBtnMenu.AddComponent<Button>();

        GameObject objTxtBtnM = new GameObject("TextoBotonMenu");
        objTxtBtnM.transform.SetParent(objBtnMenu.transform, false);
        var rtTxtBtnM = objTxtBtnM.AddComponent<RectTransform>();
        rtTxtBtnM.sizeDelta = rtBtnM.sizeDelta;
        var txtBtnM = objTxtBtnM.AddComponent<Text>();
        txtBtnM.font = font;
        txtBtnM.fontSize = 22;
        txtBtnM.alignment = TextAnchor.MiddleCenter;
        txtBtnM.color = Color.white;
        txtBtnM.text = "MENÃš PRINCIPAL";

        // Panel Victoria / Despertar
        GameObject objPanelVictoria = new GameObject("Panel_Victoria");
        objPanelVictoria.transform.SetParent(objCanvas.transform, false);
        var rtVic = objPanelVictoria.AddComponent<RectTransform>();
        rtVic.anchorMin = Vector2.zero;
        rtVic.anchorMax = Vector2.one;
        rtVic.sizeDelta = Vector2.zero;
        var imgVic = objPanelVictoria.AddComponent<Image>();
        imgVic.color = new Color(0.05f, 0.12f, 0.15f, 0.95f);

        GameObject objTextoVic = new GameObject("TextoVictoria");
        objTextoVic.transform.SetParent(objPanelVictoria.transform, false);
        var rtTxtVic = objTextoVic.AddComponent<RectTransform>();
        rtTxtVic.anchoredPosition = new Vector2(0, 110);
        rtTxtVic.sizeDelta = new Vector2(900, 80);
        var txtVic = objTextoVic.AddComponent<Text>();
        txtVic.font = font;
        txtVic.fontSize = 52;
        txtVic.fontStyle = FontStyle.Bold;
        txtVic.alignment = TextAnchor.MiddleCenter;
        txtVic.color = new Color(0.2f, 0.95f, 0.5f, 1f);
        txtVic.text = "Â¡EL LORO DESPIERTA!";

        GameObject objSubVic = new GameObject("SubtextoVictoria");
        objSubVic.transform.SetParent(objPanelVictoria.transform, false);
        var rtSubVic = objSubVic.AddComponent<RectTransform>();
        rtSubVic.anchoredPosition = new Vector2(0, 45);
        rtSubVic.sizeDelta = new Vector2(900, 45);
        var txtSubVic = objSubVic.AddComponent<Text>();
        txtSubVic.font = font;
        txtSubVic.fontSize = 24;
        txtSubVic.alignment = TextAnchor.MiddleCenter;
        txtSubVic.color = new Color(0.9f, 0.95f, 1f, 1f);
        txtSubVic.text = "El mando escapÃ³ del sofÃ¡ y el loro recobrÃ³ el conocimiento con Ã©xito.";

        GameObject objPtsVic = new GameObject("TextoPuntosVictoria");
        objPtsVic.transform.SetParent(objPanelVictoria.transform, false);
        var rtPtsVic = objPtsVic.AddComponent<RectTransform>();
        rtPtsVic.anchoredPosition = new Vector2(0, -10);
        rtPtsVic.sizeDelta = new Vector2(600, 40);
        var txtPtsVic = objPtsVic.AddComponent<Text>();
        txtPtsVic.font = font;
        txtPtsVic.fontSize = 26;
        txtPtsVic.fontStyle = FontStyle.Bold;
        txtPtsVic.alignment = TextAnchor.MiddleCenter;
        txtPtsVic.color = new Color(1f, 0.88f, 0.2f, 1f);
        txtPtsVic.text = "PuntuaciÃ³n Final: 0 Pts";

        // BotÃ³n Jugar de Nuevo (Fase 1)
        GameObject objBtnJugarDeNuevo = new GameObject("BotonJugarDeNuevo");
        objBtnJugarDeNuevo.transform.SetParent(objPanelVictoria.transform, false);
        var rtBtnJ = objBtnJugarDeNuevo.AddComponent<RectTransform>();
        rtBtnJ.anchoredPosition = new Vector2(-140, -90);
        rtBtnJ.sizeDelta = new Vector2(240, 55);
        var imgBtnJ = objBtnJugarDeNuevo.AddComponent<Image>();
        imgBtnJ.color = new Color(0.18f, 0.65f, 0.85f, 1f);
        var btnJugar = objBtnJugarDeNuevo.AddComponent<Button>();

        GameObject objTxtBtnJ = new GameObject("TextoBotonJugar");
        objTxtBtnJ.transform.SetParent(objBtnJugarDeNuevo.transform, false);
        var rtTxtBtnJ = objTxtBtnJ.AddComponent<RectTransform>();
        rtTxtBtnJ.sizeDelta = rtBtnJ.sizeDelta;
        var txtBtnJ = objTxtBtnJ.AddComponent<Text>();
        txtBtnJ.font = font;
        txtBtnJ.fontSize = 22;
        txtBtnJ.alignment = TextAnchor.MiddleCenter;
        txtBtnJ.color = Color.white;
        txtBtnJ.text = "JUGAR DE NUEVO";

        // BotÃ³n MenÃº Victoria
        GameObject objBtnMenuVic = new GameObject("BotonMenuVictoria");
        objBtnMenuVic.transform.SetParent(objPanelVictoria.transform, false);
        var rtBtnMV = objBtnMenuVic.AddComponent<RectTransform>();
        rtBtnMV.anchoredPosition = new Vector2(140, -90);
        rtBtnMV.sizeDelta = new Vector2(240, 55);
        var imgBtnMV = objBtnMenuVic.AddComponent<Image>();
        imgBtnMV.color = new Color(0.4f, 0.45f, 0.55f, 1f);
        var btnMenuVic = objBtnMenuVic.AddComponent<Button>();

        GameObject objTxtBtnMV = new GameObject("TextoBotonMenuVic");
        objTxtBtnMV.transform.SetParent(objBtnMenuVic.transform, false);
        var rtTxtBtnMV = objTxtBtnMV.AddComponent<RectTransform>();
        rtTxtBtnMV.sizeDelta = rtBtnMV.sizeDelta;
        var txtBtnMV = objTxtBtnMV.AddComponent<Text>();
        txtBtnMV.font = font;
        txtBtnMV.fontSize = 22;
        txtBtnMV.alignment = TextAnchor.MiddleCenter;
        txtBtnMV.color = Color.white;
        txtBtnMV.text = "MENÃš PRINCIPAL";

        objPanelVictoria.SetActive(false);

        // Conectar GameManager (como panel de interfaz para no destruir el Canvas al venir de otra escena)
        var uiManager = objCanvas.AddComponent<GameManager>();
        SerializedObject soUI = new SerializedObject(uiManager);
        soUI.FindProperty("esPanelInterfaz").boolValue = true;
        soUI.FindProperty("panelHUDSofa").objectReferenceValue = objPanelHUD;
        soUI.FindProperty("videoFinalVictoria").objectReferenceValue = AssetDatabase.LoadAssetAtPath<UnityEngine.Video.VideoClip>("Assets/Sprites/final8.mp4");
        soUI.FindProperty("textoVidasSofa").objectReferenceValue = txtVidas;
        soUI.FindProperty("textoBateriaSofa").objectReferenceValue = txtBat;
        soUI.FindProperty("rellenoBateriaSofa").objectReferenceValue = imgFillBat;
        soUI.FindProperty("textoAvisoSinBateria").objectReferenceValue = txtAvisoBat;
        soUI.FindProperty("textoPuntosSofa").objectReferenceValue = txtPts;
        soUI.FindProperty("panelVidaBoss").objectReferenceValue = objPanelBoss;
        soUI.FindProperty("textoNombreBoss").objectReferenceValue = txtNomB;
        soUI.FindProperty("imagenRellenoBoss").objectReferenceValue = imgFill;
        soUI.FindProperty("panelGameOver").objectReferenceValue = objPanelGameOver;
        soUI.FindProperty("textoPuntosGameOver").objectReferenceValue = txtPtsGO;
        soUI.FindProperty("botonReintentar").objectReferenceValue = btnReiniciar;
        soUI.FindProperty("botonMenuGameOver").objectReferenceValue = btnMenu;
        soUI.FindProperty("panelVictoria").objectReferenceValue = objPanelVictoria;
        soUI.FindProperty("textoPuntosVictoria").objectReferenceValue = txtPtsVic;
        soUI.FindProperty("botonJugarDeNuevoVictoria").objectReferenceValue = btnJugar;
        soUI.FindProperty("botonMenuVictoria").objectReferenceValue = btnMenuVic;
        soUI.ApplyModifiedProperties();
    }

    #endregion
}


