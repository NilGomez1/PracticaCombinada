using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Animations;
using System.IO;

public static class ConfiguradorVisualBossYLoro
{
    private const string SCENE_ESPACIAL = "Assets/Scenes/FaseEspacial.unity";
    private const string BOSS_SPRITES_DIR = "Assets/Sprites/Boss/";
    private const string ANIM_BOSS_DIR = "Assets/Animations/Boss/";
    private const string ANIM_LORO_DIR = "Assets/Animations/Loro/";

    [MenuItem("Juego/Configurar Visual Boss y Mando en Loro")]
    public static void ConfigurarTodo()
    {
        Debug.Log("[ConfiguradorVisual] Iniciando configuración de animación del Boss y Mando en patas del Loro...");

        // 1. Configurar Textures Importers para los Sprites del Boss
        ConfigurarImportersBoss();

        // 2. Configurar Texture Importer para MandoEnPatas
        ConfigurarImporterMandoPatas();

        // 3. Crear/Actualizar Animation Clips del Boss (Idle y Ataque)
        AnimationClip clipIdle = ConfigurarClipBossIdle();
        AnimationClip clipAtaque = ConfigurarClipBossAtaque();

        // 4. Configurar AnimatorController del Boss
        ConfigurarAnimatorControllerBoss(clipIdle, clipAtaque);

        // 5. Modificar la escena FaseEspacial
        ConfigurarEscenaFaseEspacial();

        // 6. Actualizar animación del loro para acompañar el mando con sutil bamboleo
        ConfigurarAnimacionLoro();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[ConfiguradorVisual] ¡Configuración completada con éxito!");
    }

    private static void ConfigurarImportersBoss()
    {
        string[] spriteFiles = Directory.GetFiles(BOSS_SPRITES_DIR, "Boss_*.png");
        foreach (string file in spriteFiles)
        {
            string unityPath = file.Replace("\\", "/");
            TextureImporter importer = AssetImporter.GetAtPath(unityPath) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100;
                importer.spritePivot = new Vector2(0.5f, 0.5f);
                importer.filterMode = FilterMode.Bilinear;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }
        }

        // Configurar SeñorLanzar Izquierda.png
        string leftPath = "Assets/Sprites/SeñorLanzar Izquierda.png";
        TextureImporter leftImporter = AssetImporter.GetAtPath(leftPath) as TextureImporter;
        if (leftImporter != null)
        {
            leftImporter.textureType = TextureImporterType.Sprite;
            leftImporter.spritePixelsPerUnit = 100;
            leftImporter.filterMode = FilterMode.Bilinear;
            leftImporter.alphaIsTransparency = true;
            leftImporter.mipmapEnabled = false;
            leftImporter.SaveAndReimport();
        }
    }

    private static void ConfigurarImporterMandoPatas()
    {
        string path = "Assets/Sprites/MandoEnPatas.png";
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 32;
            importer.spritePivot = new Vector2(0.5f, 0.5f);
            importer.filterMode = FilterMode.Point;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
        }
    }

    private static AnimationClip ConfigurarClipBossIdle()
    {
        string path = ANIM_BOSS_DIR + "BossIdle.anim";
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, path);
        }

        clip.frameRate = 1f;

        EditorCurveBinding spriteBinding = new EditorCurveBinding
        {
            type = typeof(SpriteRenderer),
            path = "Señor_0",
            propertyName = "m_Sprite"
        };

        // Asignar el sprite estático anterior original: Assets/Sprites/Señor.png
        Sprite spriteSenor = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Señor.png");

        ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[]
        {
            new ObjectReferenceKeyframe
            {
                time = 0f,
                value = spriteSenor
            }
        };

        AnimationUtility.SetObjectReferenceCurve(clip, spriteBinding, keyframes);

        // Asegurar flipX desactivado (0f) porque Señor.png mira nativamente hacia la izquierda (hacia la nave)
        clip.SetCurve("Señor_0", typeof(SpriteRenderer), "m_FlipX", AnimationCurve.Constant(0f, 1f, 0f));

        // Rotación estática y neutral
        clip.SetCurve("Señor_0", typeof(Transform), "localEulerAnglesRaw.x", AnimationCurve.Constant(0f, 1f, 0f));
        clip.SetCurve("Señor_0", typeof(Transform), "localEulerAnglesRaw.y", AnimationCurve.Constant(0f, 1f, 0f));
        clip.SetCurve("Señor_0", typeof(Transform), "localEulerAnglesRaw.z", AnimationCurve.Constant(0f, 1f, 0f));

        // Bloqueo estricto de escala (1, 1, 1) para que jamás se reduzca ni deforme entre poses
        clip.SetCurve("Señor_0", typeof(Transform), "m_LocalScale.x", AnimationCurve.Constant(0f, 1f, 1f));
        clip.SetCurve("Señor_0", typeof(Transform), "m_LocalScale.y", AnimationCurve.Constant(0f, 1f, 1f));
        clip.SetCurve("Señor_0", typeof(Transform), "m_LocalScale.z", AnimationCurve.Constant(0f, 1f, 1f));

        // Activar bucle continuo
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        EditorUtility.SetDirty(clip);
        return clip;
    }

    private static AnimationClip ConfigurarClipBossAtaque()
    {
        string path = ANIM_BOSS_DIR + "BossAtaque.anim";
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, path);
        }

        clip.frameRate = 12f; // 12 FPS para golpe y lanzamiento ágil

        EditorCurveBinding spriteBinding = new EditorCurveBinding
        {
            type = typeof(SpriteRenderer),
            path = "Señor_0",
            propertyName = "m_Sprite"
        };

        Sprite[] attackSprites = new Sprite[6];
        for (int i = 0; i < 6; i++)
        {
            attackSprites[i] = AssetDatabase.LoadAssetAtPath<Sprite>($"{BOSS_SPRITES_DIR}Boss_Ataque_{i}.png");
        }

        ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[6];
        float frameDuration = 1f / 12f;
        for (int i = 0; i < 6; i++)
        {
            keyframes[i] = new ObjectReferenceKeyframe
            {
                time = i * frameDuration,
                value = attackSprites[i]
            };
        }

        AnimationUtility.SetObjectReferenceCurve(clip, spriteBinding, keyframes);

        // Curva de rotación en Z para ataque potente (mirando hacia la izquierda):
        // Arqueo hacia atrás (alza el brazo hacia la derecha, -12°) y latigazo hacia adelante (lanza a la izquierda, +16°)
        AnimationCurve rotZAtk = new AnimationCurve();
        rotZAtk.AddKey(new Keyframe(0f, 0f, 0f, -80f));
        rotZAtk.AddKey(new Keyframe(frameDuration * 1.5f, -12f, 0f, 0f));     // Arqueo hacia atrás (alza el brazo)
        rotZAtk.AddKey(new Keyframe(frameDuration * 3.0f, 16f, 90f, 90f));    // Latigazo hacia adelante (arroja proyectil)
        rotZAtk.AddKey(new Keyframe(frameDuration * 4.5f, 6f, -35f, -35f));   // Inercia tras el lanzamiento
        rotZAtk.AddKey(new Keyframe(frameDuration * 6.0f, 0f, 0f, 0f));       // Retorno perfecto a reposo

        clip.SetCurve("Señor_0", typeof(Transform), "localEulerAnglesRaw.x", AnimationCurve.Constant(0f, frameDuration * 6f, 0f));
        clip.SetCurve("Señor_0", typeof(Transform), "localEulerAnglesRaw.y", AnimationCurve.Constant(0f, frameDuration * 6f, 0f));
        clip.SetCurve("Señor_0", typeof(Transform), "localEulerAnglesRaw.z", rotZAtk);

        // Bloqueo estricto de escala (1, 1, 1) y flipX constante en 0f (mira nativamente a la izquierda)
        clip.SetCurve("Señor_0", typeof(SpriteRenderer), "m_FlipX", AnimationCurve.Constant(0f, frameDuration * 6f, 0f));
        clip.SetCurve("Señor_0", typeof(Transform), "m_LocalScale.x", AnimationCurve.Constant(0f, frameDuration * 6f, 1f));
        clip.SetCurve("Señor_0", typeof(Transform), "m_LocalScale.y", AnimationCurve.Constant(0f, frameDuration * 6f, 1f));
        clip.SetCurve("Señor_0", typeof(Transform), "m_LocalScale.z", AnimationCurve.Constant(0f, frameDuration * 6f, 1f));

        // Sin bucle: se reproduce una vez y regresa a Idle
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = false;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        EditorUtility.SetDirty(clip);
        return clip;
    }

    private static void ConfigurarAnimatorControllerBoss(AnimationClip clipIdle, AnimationClip clipAtaque)
    {
        string path = ANIM_BOSS_DIR + "BossAbueloController.controller";
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (controller == null)
        {
            controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        }

        // Asegurar parámetro 'Atacar' de tipo Trigger
        bool hasAtacarTrigger = false;
        foreach (var param in controller.parameters)
        {
            if (param.name == "Atacar" && param.type == AnimatorControllerParameterType.Trigger)
            {
                hasAtacarTrigger = true;
                break;
            }
        }
        if (!hasAtacarTrigger)
        {
            controller.AddParameter("Atacar", AnimatorControllerParameterType.Trigger);
        }

        var rootStateMachine = controller.layers[0].stateMachine;

        // Buscar o crear estados Idle y Ataque
        AnimatorState stateIdle = null;
        AnimatorState stateAtaque = null;

        foreach (var childState in rootStateMachine.states)
        {
            if (childState.state.name == "Idle") stateIdle = childState.state;
            else if (childState.state.name == "Ataque") stateAtaque = childState.state;
        }

        if (stateIdle == null) stateIdle = rootStateMachine.AddState("Idle");
        if (stateAtaque == null) stateAtaque = rootStateMachine.AddState("Ataque");

        stateIdle.motion = clipIdle;
        stateAtaque.motion = clipAtaque;

        rootStateMachine.defaultState = stateIdle;

        // Limpiar transiciones existentes y reconfigurar limpias
        stateIdle.transitions = new AnimatorStateTransition[0];
        stateAtaque.transitions = new AnimatorStateTransition[0];

        // Transición Idle -> Ataque
        var transIdleToAtk = stateIdle.AddTransition(stateAtaque);
        transIdleToAtk.hasExitTime = false;
        transIdleToAtk.duration = 0.05f;
        transIdleToAtk.AddCondition(AnimatorConditionMode.If, 0, "Atacar");

        // Transición Ataque -> Idle
        var transAtkToIdle = stateAtaque.AddTransition(stateIdle);
        transAtkToIdle.hasExitTime = true;
        transAtkToIdle.exitTime = 0.95f;
        transAtkToIdle.duration = 0.05f;

        // Transición Ataque -> Ataque (por si se encadenan ataques rápidos sin quedarse congelado)
        var transAtkToAtk = stateAtaque.AddTransition(stateAtaque);
        transAtkToAtk.hasExitTime = false;
        transAtkToAtk.duration = 0.05f;
        transAtkToAtk.AddCondition(AnimatorConditionMode.If, 0, "Atacar");

        EditorUtility.SetDirty(controller);
    }

    private static void ConfigurarEscenaFaseEspacial()
    {
        var scene = EditorSceneManager.OpenScene(SCENE_ESPACIAL, OpenSceneMode.Single);

        // 1. Configurar Jefe y Señor_0
        GameObject objBoss = GameObject.Find("BossAbuelo");
        if (objBoss != null)
        {
            objBoss.transform.localScale = Vector3.one;
            objBoss.transform.localRotation = Quaternion.identity;

            Transform trSenor = objBoss.transform.Find("Señor_0");
            if (trSenor != null)
            {
                // Escala uniforme constante
                trSenor.localScale = Vector3.one;
                trSenor.localPosition = Vector3.zero;

                var sr = trSenor.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Señor.png");
                    sr.flipX = false; // Falso porque Señor.png mira nativamente hacia la izquierda (hacia la nave)
                    sr.sortingOrder = 4;
                }

                // Eliminar collider secundario del hijo para no duplicar impactos ni alterar el PolygonCollider2D del padre al girar
                var colSecundario = trSenor.GetComponent<Collider2D>();
                if (colSecundario != null)
                {
                    Object.DestroyImmediate(colSecundario);
                }
            }

            // Asegurar PolygonCollider2D con la silueta exacta mirando a la izquierda
            var poly = objBoss.GetComponent<PolygonCollider2D>();
            if (poly != null)
            {
                poly.points = new Vector2[]
                {
                    new Vector2(0.205f, 2.18f),
                    new Vector2(0.165f, 2.13f),
                    new Vector2(0.315f, 2.13f),
                    new Vector2(0.265f, 2.10f),
                    new Vector2(0.525f, 1.93f),
                    new Vector2(0.615f, 1.71f),
                    new Vector2(0.585f, 1.52f),
                    new Vector2(0.685f, 1.33f),
                    new Vector2(0.485f, 0.97f),
                    new Vector2(0.235f, 0.87f),
                    new Vector2(0.265f, 0.46f),
                    new Vector2(0.445f, -0.15f),
                    new Vector2(0.435f, -0.37f),
                    new Vector2(0.325f, -0.57f),
                    new Vector2(0.285f, -1.56f),
                    new Vector2(0.435f, -1.61f),
                    new Vector2(0.485f, -1.75f),
                    new Vector2(0.315f, -1.81f),
                    new Vector2(0.055f, -1.78f),
                    new Vector2(0.045f, -1.89f),
                    new Vector2(0.245f, -2.00f),
                    new Vector2(0.265f, -2.10f),
                    new Vector2(0.185f, -2.16f),
                    new Vector2(-0.115f, -2.16f),
                    new Vector2(-0.385f, -2.11f),
                    new Vector2(-0.435f, -2.05f),
                    new Vector2(-0.425f, -1.26f),
                    new Vector2(-0.565f, -0.57f),
                    new Vector2(-0.695f, -0.34f),
                    new Vector2(-0.695f, 0.43f),
                    new Vector2(-0.555f, 0.89f),
                    new Vector2(-0.325f, 1.20f),
                    new Vector2(-0.375f, 1.20f),
                    new Vector2(-0.415f, 1.29f),
                    new Vector2(-0.435f, 1.26f),
                    new Vector2(-0.535f, 1.49f),
                    new Vector2(-0.555f, 1.67f),
                    new Vector2(-0.425f, 1.94f),
                    new Vector2(-0.085f, 2.17f),
                    new Vector2(-0.065f, 2.13f)
                };
            }

            // Asegurar Animator
            var anim = objBoss.GetComponent<Animator>();
            if (anim == null) anim = objBoss.AddComponent<Animator>();
            anim.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ANIM_BOSS_DIR + "BossAbueloController.controller");

            // Asegurar configuración en script Fase1_Manager
            var scriptBoss = objBoss.GetComponent<Fase1_Manager>();
            if (scriptBoss != null)
            {
                SerializedObject soBoss = new SerializedObject(scriptBoss);
                soBoss.ApplyModifiedProperties();
            }
        }

        // 2. Configurar el Mando en las Patas del Loro (Nave)
        GameObject objNave = GameObject.Find("Nave");
        if (objNave != null)
        {
            Transform trMando = objNave.transform.Find("MandoEnPatas");
            GameObject goMando;
            if (trMando == null)
            {
                goMando = new GameObject("MandoEnPatas");
                goMando.transform.SetParent(objNave.transform, false);
            }
            else
            {
                goMando = trMando.gameObject;
            }

            // Posición exacta en las garras/patas del loro
            // En coordenadas locales de Nave (escala ~0.396), las patas están en (-0.4, -1.15, 0)
            goMando.transform.localPosition = new Vector3(-0.4f, -1.15f, 0f);
            goMando.transform.localRotation = Quaternion.Euler(0f, 0f, -15f); // Inclinación natural hacia adelante
            goMando.transform.localScale = new Vector3(1.15f, 1.15f, 1f);

            var srMando = goMando.GetComponent<SpriteRenderer>();
            if (srMando == null) srMando = goMando.AddComponent<SpriteRenderer>();

            srMando.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/MandoEnPatas.png");
            srMando.sortingOrder = 5; // En capa 5, visible en las garras sin interferir con el loro (4) ni con fondo (0)

            // Asegurarse de que NO tenga ningún collider para no interferir con disparos ni impactos
            var col = goMando.GetComponent<Collider2D>();
            if (col != null) Object.DestroyImmediate(col);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void ConfigurarAnimacionLoro()
    {
        string path = ANIM_LORO_DIR + "LoroVuelo.anim";
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null) return;

        // Añadir una curva de rebote sutil para MandoEnPatas acompañando el aleteo
        AnimationCurve curveX = new AnimationCurve();
        AnimationCurve curveY = new AnimationCurve();
        AnimationCurve curveRotZ = new AnimationCurve();

        // Ciclo de 0.75 segundos en 9 frames
        // Aleteo hacia arriba (el loro sube ligeramente, el mando cuelga levemente hacia abajo)
        // Aleteo hacia abajo (el loro empuja con fuerza, el mando sube y se orienta hacia adelante)
        curveX.AddKey(0f, -0.40f);
        curveX.AddKey(0.25f, -0.42f);
        curveX.AddKey(0.45f, -0.38f);
        curveX.AddKey(0.75f, -0.40f);

        curveY.AddKey(0f, -1.15f);
        curveY.AddKey(0.25f, -1.22f); // Descenso leve por inercia
        curveY.AddKey(0.45f, -1.08f); // Impulso al batir alas
        curveY.AddKey(0.75f, -1.15f);

        curveRotZ.AddKey(0f, -15f);
        curveRotZ.AddKey(0.25f, -12f);
        curveRotZ.AddKey(0.45f, -18f);
        curveRotZ.AddKey(0.75f, -15f);

        clip.SetCurve("MandoEnPatas", typeof(Transform), "m_LocalPosition.x", curveX);
        clip.SetCurve("MandoEnPatas", typeof(Transform), "m_LocalPosition.y", curveY);
        clip.SetCurve("MandoEnPatas", typeof(Transform), "m_LocalPosition.z", AnimationCurve.Constant(0f, 0.75f, 0f));

        clip.SetCurve("MandoEnPatas", typeof(Transform), "localEulerAnglesRaw.x", AnimationCurve.Constant(0f, 0.75f, 0f));
        clip.SetCurve("MandoEnPatas", typeof(Transform), "localEulerAnglesRaw.y", AnimationCurve.Constant(0f, 0.75f, 0f));
        clip.SetCurve("MandoEnPatas", typeof(Transform), "localEulerAnglesRaw.z", curveRotZ);

        // Escala constante asegurada para que nunca se deforme ni encoja
        clip.SetCurve("MandoEnPatas", typeof(Transform), "m_LocalScale.x", AnimationCurve.Constant(0f, 0.75f, 1.15f));
        clip.SetCurve("MandoEnPatas", typeof(Transform), "m_LocalScale.y", AnimationCurve.Constant(0f, 0.75f, 1.15f));
        clip.SetCurve("MandoEnPatas", typeof(Transform), "m_LocalScale.z", AnimationCurve.Constant(0f, 0.75f, 1f));

        EditorUtility.SetDirty(clip);
    }
}
