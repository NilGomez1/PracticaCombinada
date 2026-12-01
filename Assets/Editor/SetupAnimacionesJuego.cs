using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Generador automático de clips de animación y Animator Controllers para el loro,
/// los enemigos, el Boss y los proyectiles en Unity 2D.
/// </summary>
public static class SetupAnimacionesJuego
{
    private const string RUTA_ANIMACIONES = "Assets/Animations";

    [MenuItem("Juego/Reconfigurar Animaciones")]
    public static void ConfigurarTodo()
    {
        Debug.Log("[SetupAnimaciones] Iniciando configuración de animaciones 2D...");

        AsegurarDirectorios();

        // 1. Animación del Loro (Nave)
        ConfigurarAnimacionLoro();

        // 2. Animaciones de Enemigos
        ConfigurarAnimacionCojin();
        ConfigurarAnimacionCuchillo();
        ConfigurarAnimacionChancla();

        // 3. Animación del Boss (Abuelo)
        ConfigurarAnimacionBoss();

        // 4. Animación del Proyectil (Pipa / Misil)
        ConfigurarAnimacionMisil();

        // 5. Animación de Explosión
        ConfigurarAnimacionExplosion();

        // 6. Asignar Animators en la escena FaseEspacial
        ConfigurarEscenaFaseEspacial();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[SetupAnimaciones] ¡Todas las animaciones y controladores configurados con éxito!");
    }

    private static void AsegurarDirectorios()
    {
        string[] carpetas = {
            RUTA_ANIMACIONES,
            $"{RUTA_ANIMACIONES}/Loro",
            $"{RUTA_ANIMACIONES}/Enemigos",
            $"{RUTA_ANIMACIONES}/Boss",
            $"{RUTA_ANIMACIONES}/Proyectiles",
            $"{RUTA_ANIMACIONES}/Efectos"
        };

        foreach (var carpeta in carpetas)
        {
            if (!AssetDatabase.IsValidFolder(carpeta))
            {
                string parent = Path.GetDirectoryName(carpeta).Replace('\\', '/');
                string name = Path.GetFileName(carpeta);
                AssetDatabase.CreateFolder(parent, name);
            }
        }
    }

    private static List<Sprite> ObtenerSpritesOrdenados(string texturePath, string prefix = "")
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(texturePath);
        var sprites = assets.OfType<Sprite>().ToList();

        if (!string.IsNullOrEmpty(prefix))
        {
            sprites = sprites.Where(s => s.name.StartsWith(prefix)).ToList();
        }

        // Ordenar numéricamente por el sufijo final (ej. nombre_0, nombre_1, ... nombre_10)
        return sprites.OrderBy(s => {
            string[] partes = s.name.Split('_');
            if (partes.Length > 1 && int.TryParse(partes[partes.Length - 1], out int index))
            {
                return index;
            }
            return 0;
        }).ToList();
    }

    private static AnimationClip CrearClipDeSprites(string path, List<Sprite> sprites, float fps, bool loop, string childPath = "")
    {
        if (sprites == null || sprites.Count == 0)
        {
            Debug.LogWarning($"[SetupAnimaciones] No se encontraron sprites para '{path}'.");
            return null;
        }

        AnimationClip clip = new AnimationClip();
        clip.frameRate = fps;

        EditorCurveBinding binding = new EditorCurveBinding
        {
            type = typeof(SpriteRenderer),
            path = childPath ?? "",
            propertyName = "m_Sprite"
        };

        float frameInterval = 1f / fps;
        ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[sprites.Count];

        for (int i = 0; i < sprites.Count; i++)
        {
            keyframes[i] = new ObjectReferenceKeyframe
            {
                time = i * frameInterval,
                value = sprites[i]
            };
        }

        AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);

        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    #region 1. Loro (Nave)
    private static void ConfigurarAnimacionLoro()
    {
        string clipPath = $"{RUTA_ANIMACIONES}/Loro/LoroVuelo.anim";
        string controllerPath = $"{RUTA_ANIMACIONES}/Loro/LoroController.controller";

        var sprites = ObtenerSpritesOrdenados("Assets/Sprites/loro_JC.png");
        AnimationClip clipVuelo = CrearClipDeSprites(clipPath, sprites, 12f, true);

        if (clipVuelo != null)
        {
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            controller.layers[0].stateMachine.defaultState = controller.layers[0].stateMachine.AddState("LoroVuelo");
            controller.layers[0].stateMachine.defaultState.motion = clipVuelo;
            Debug.Log("[SetupAnimaciones] LoroController y LoroVuelo creados con 9 frames de vuelo continuo.");
        }
    }
    #endregion

    #region 2. Enemigos
    private static void ConfigurarAnimacionCojin()
    {
        string clipPath = $"{RUTA_ANIMACIONES}/Enemigos/CojinMovimiento.anim";
        string controllerPath = $"{RUTA_ANIMACIONES}/Enemigos/CojinController.controller";

        var sprites = ObtenerSpritesOrdenados("Assets/Sprites/cokinSF.png");
        AnimationClip clip = CrearClipDeSprites(clipPath, sprites, 20f, true);

        if (clip != null)
        {
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            controller.layers[0].stateMachine.defaultState = controller.layers[0].stateMachine.AddState("CojinMovimiento");
            controller.layers[0].stateMachine.defaultState.motion = clip;

            AsignarAnimatorAPrefab("Assets/Prefabs/CojinEnemigo.prefab", controller);
            Debug.Log("[SetupAnimaciones] CojinController asignado a CojinEnemigo.prefab.");
        }
    }

    private static void ConfigurarAnimacionCuchillo()
    {
        string clipPath = $"{RUTA_ANIMACIONES}/Enemigos/CuchilloMovimiento.anim";
        string controllerPath = $"{RUTA_ANIMACIONES}/Enemigos/CuchilloController.controller";

        // El cuchillo se mantiene recto y frontal (sin girar sobre sí mismo)
        var sprites = ObtenerSpritesOrdenados("Assets/Sprites/cuchilloSF.png");
        var spriteRecto = sprites.Take(1).ToList();
        AnimationClip clip = CrearClipDeSprites(clipPath, spriteRecto, 1f, true);

        if (clip != null)
        {
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            controller.layers[0].stateMachine.defaultState = controller.layers[0].stateMachine.AddState("CuchilloMovimiento");
            controller.layers[0].stateMachine.defaultState.motion = clip;

            AsignarAnimatorAPrefab("Assets/Prefabs/CuchilloEnemigo.prefab", controller);
            Debug.Log("[SetupAnimaciones] Cuchillo configurado con animación visual recta sin rotación.");
        }
    }

    private static void ConfigurarAnimacionChancla()
    {
        // La chancla funciona girando mediante su script ChanclaBehavior (velocidadGiro en eje Z).
        // Se desvincula/elimina el Animator continuo para evitar conflictos de rotación.
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/EnemigoChancla.prefab");
        if (prefab != null)
        {
            Animator anim = prefab.GetComponent<Animator>();
            if (anim != null)
            {
                Object.DestroyImmediate(anim, true);
                EditorUtility.SetDirty(prefab);
            }
            Debug.Log("[SetupAnimaciones] Animator continuo retirado de EnemigoChancla.prefab para giro por script.");
        }
    }
    #endregion

    #region 3. Boss (Abuelo)
    private static void ConfigurarAnimacionBoss()
    {
        string clipIdlePath = $"{RUTA_ANIMACIONES}/Boss/BossIdle.anim";
        string clipAtaquePath = $"{RUTA_ANIMACIONES}/Boss/BossAtaque.anim";
        string controllerPath = $"{RUTA_ANIMACIONES}/Boss/BossAbueloController.controller";

        // Clip Idle: Señor_0 en el hijo "Señor_0" con escala constante uniforme (sin deformaciones)
        var spritesIdle = ObtenerSpritesOrdenados("Assets/Sprites/Señor.png");
        AnimationClip clipIdle = CrearClipDeSprites(clipIdlePath, spritesIdle, 1f, true, "Señor_0");

        if (clipIdle != null)
        {
            // Limpiar cualquier curva de escala residual para garantizar escala constante uniforme
            clipIdle.ClearCurves();
            // Re-asignar los sprites tras limpiar curvas
            var binding = new EditorCurveBinding
            {
                type = typeof(SpriteRenderer),
                path = "Señor_0",
                propertyName = "m_Sprite"
            };
            ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[spritesIdle.Count];
            for (int i = 0; i < spritesIdle.Count; i++)
            {
                keyframes[i] = new ObjectReferenceKeyframe { time = 0f, value = spritesIdle[i] };
            }
            AnimationUtility.SetObjectReferenceCurve(clipIdle, binding, keyframes);
            EditorUtility.SetDirty(clipIdle);
        }

        // Clip Ataque: SeñorLanzar Izquierda_0 a SeñorLanzar Izquierda_5 en el hijo "Señor_0" manteniendo escala uniforme constante
        var spritesAtaque = ObtenerSpritesOrdenados("Assets/Sprites/SeñorLanzar Izquierda.png");
        AnimationClip clipAtaque = CrearClipDeSprites(clipAtaquePath, spritesAtaque, 12f, false, "Señor_0");

        if (clipAtaque != null)
        {
            // Limpiar cualquier curva de escala para que no altere el tamaño ni deforme el collider
            clipAtaque.ClearCurves();
            var binding = new EditorCurveBinding
            {
                type = typeof(SpriteRenderer),
                path = "Señor_0",
                propertyName = "m_Sprite"
            };
            float interval = 1f / 12f;
            ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[spritesAtaque.Count];
            for (int i = 0; i < spritesAtaque.Count; i++)
            {
                keyframes[i] = new ObjectReferenceKeyframe { time = i * interval, value = spritesAtaque[i] };
            }
            AnimationUtility.SetObjectReferenceCurve(clipAtaque, binding, keyframes);
            EditorUtility.SetDirty(clipAtaque);
        }

        // Controller con transición por Trigger "Atacar"
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        controller.AddParameter("Atacar", AnimatorControllerParameterType.Trigger);

        var sm = controller.layers[0].stateMachine;
        var stateIdle = sm.AddState("Idle");
        stateIdle.motion = clipIdle;
        sm.defaultState = stateIdle;

        var stateAtaque = sm.AddState("Ataque");
        stateAtaque.motion = clipAtaque;

        var transAtaque = stateIdle.AddTransition(stateAtaque);
        transAtaque.AddCondition(AnimatorConditionMode.If, 0, "Atacar");
        transAtaque.hasExitTime = false;
        transAtaque.duration = 0.05f;

        var transVuelta = stateAtaque.AddTransition(stateIdle);
        transVuelta.hasExitTime = true;
        transVuelta.exitTime = 1.0f;
        transVuelta.duration = 0.1f;

        Debug.Log("[SetupAnimaciones] BossAbueloController configurado con escala constante y sin deformaciones.");
    }
    #endregion

    #region 4. Proyectiles y Efectos
    private static void ConfigurarAnimacionMisil()
    {
        string clipPath = $"{RUTA_ANIMACIONES}/Proyectiles/MisilVuelo.anim";
        string controllerPath = $"{RUTA_ANIMACIONES}/Proyectiles/MisilController.controller";

        var sprites = ObtenerSpritesOrdenados("Assets/Sprites/pipa.png");
        AnimationClip clip = CrearClipDeSprites(clipPath, sprites, 24f, true);

        if (clip != null)
        {
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            controller.layers[0].stateMachine.defaultState = controller.layers[0].stateMachine.AddState("MisilVuelo");
            controller.layers[0].stateMachine.defaultState.motion = clip;

            AsignarAnimatorAPrefab("Assets/Prefabs/Misil.prefab", controller);
            Debug.Log("[SetupAnimaciones] MisilController asignado a Misil.prefab.");
        }
    }

    private static void ConfigurarAnimacionExplosion()
    {
        string clipPath = $"{RUTA_ANIMACIONES}/Efectos/ExplosionAnim.anim";
        string controllerPath = $"{RUTA_ANIMACIONES}/Efectos/ExplosionController.controller";

        AnimationClip clip = new AnimationClip();
        clip.frameRate = 30f;

        // Curva de escala expansiva
        AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0f, 0.7f, 0.35f, 2.3f);
        clip.SetCurve("", typeof(Transform), "m_LocalScale.x", scaleCurve);
        clip.SetCurve("", typeof(Transform), "m_LocalScale.y", scaleCurve);
        clip.SetCurve("", typeof(Transform), "m_LocalScale.z", scaleCurve);

        // Curva de desvanecimiento alfa
        AnimationCurve alphaCurve = new AnimationCurve(
            new Keyframe(0f, 1f),
            new Keyframe(0.2f, 0.9f),
            new Keyframe(0.35f, 0f)
        );
        clip.SetCurve("", typeof(SpriteRenderer), "m_Color.a", alphaCurve);

        // Desactivar Loop para reproducir una sola vez y autodestruirse
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = false;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        AssetDatabase.CreateAsset(clip, clipPath);

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        controller.layers[0].stateMachine.defaultState = controller.layers[0].stateMachine.AddState("Explosion");
        controller.layers[0].stateMachine.defaultState.motion = clip;

        AsignarAnimatorAPrefab("Assets/Prefabs/Explosion.prefab", controller);
        Debug.Log("[SetupAnimaciones] ExplosionController asignado a Explosion.prefab.");
    }
    #endregion

    private static void AsignarAnimatorAPrefab(string prefabPath, RuntimeAnimatorController controller)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        if (prefab == null) return;

        Animator anim = prefab.GetComponent<Animator>();
        if (anim == null)
        {
            anim = prefab.AddComponent<Animator>();
        }

        anim.runtimeAnimatorController = controller;
        anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;

        EditorUtility.SetDirty(prefab);
    }

    private static void ConfigurarEscenaFaseEspacial()
    {
        string scenePath = "Assets/Scenes/FaseEspacial.unity";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        bool dirty = false;

        // 1. Nave (Loro)
        GameObject nave = GameObject.Find("Nave");
        if (nave != null)
        {
            Animator anim = nave.GetComponent<Animator>();
            if (anim == null) anim = nave.AddComponent<Animator>();

            RuntimeAnimatorController loroController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                $"{RUTA_ANIMACIONES}/Loro/LoroController.controller");

            if (loroController != null)
            {
                anim.runtimeAnimatorController = loroController;
                anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                dirty = true;
                Debug.Log("[SetupAnimaciones] Animator asignado al loro 'Nave' en FaseEspacial.");
            }
        }

        // 2. BossAbuelo
        GameObject boss = GameObject.Find("BossAbuelo");
        if (boss != null)
        {
            Animator anim = boss.GetComponent<Animator>();
            if (anim == null) anim = boss.AddComponent<Animator>();

            RuntimeAnimatorController bossController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                $"{RUTA_ANIMACIONES}/Boss/BossAbueloController.controller");

            if (bossController != null)
            {
                anim.runtimeAnimatorController = bossController;
                anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                dirty = true;
                Debug.Log("[SetupAnimaciones] Animator asignado a 'BossAbuelo' en FaseEspacial.");
            }
        }

        if (dirty)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
    }
}
