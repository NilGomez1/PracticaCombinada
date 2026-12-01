using System.IO;
using UnityEditor;
using UnityEngine;

public static class GeneradorSpritesSofa
{
    private const string CARPETA_SPRITES = "Assets/Sprites/SofaWorld";

    [MenuItem("Juego/Generar Sprites Sofa")]
    public static void GenerarTodo()
    {
        if (!Directory.Exists(CARPETA_SPRITES))
        {
            Directory.CreateDirectory(CARPETA_SPRITES);
        }

        GenerarMandoJugador();
        GenerarSenialInfrarroja();
        GenerarPelusaEnemigo();
        GenerarPilaColeccionable();
        GenerarBotonMoneda();
        GenerarCojinPlataforma();
        GenerarFondoSofa();
        GenerarMuelleTrampolin();
        GenerarMetaSalida();
        GenerarGrapaSofa();
        GenerarAcaroVolador();
        GenerarBloqueSorpresaActivo();
        GenerarBloqueSorpresaUsado();
        GenerarPelusaSaltarina();
        GenerarMigaDuraEnemigo();
        GenerarChapaRodante();
        GenerarAgujaSofa();
        GenerarCojinInestable();
        GenerarCojinAplastador();
        GenerarCheckpointSofa();

        AssetDatabase.Refresh();
        Debug.Log("[GeneradorSpritesSofa] ¡Todos los sprites del mundo del sofá generados con éxito!");
    }

    private static void GuardarTexturaComoSprite(Texture2D tex, string nombreArchivo, int pixelsPerUnit = 32)
    {
        string ruta = $"{CARPETA_SPRITES}/{nombreArchivo}";
        byte[] bytes = tex.EncodeToPNG();
        File.WriteAllBytes(ruta, bytes);
        AssetDatabase.ImportAsset(ruta, ImportAssetOptions.ForceUpdate);

        TextureImporter importer = AssetImporter.GetAtPath(ruta) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.filterMode = FilterMode.Point; // Estilo nítido y legible
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
    }

    private static void GenerarMandoJugador()
    {
        int w = 48, h = 96;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color vacio = new Color(0, 0, 0, 0);

        Color cuerpo = new Color(0.12f, 0.13f, 0.16f, 1f);
        Color borde = new Color(0.06f, 0.07f, 0.09f, 1f);
        Color botonRojo = new Color(0.92f, 0.22f, 0.24f, 1f);
        Color botonGris = new Color(0.28f, 0.30f, 0.36f, 1f);
        Color botonAzul = new Color(0.20f, 0.60f, 0.90f, 1f);
        Color botonVerde = new Color(0.18f, 0.80f, 0.44f, 1f);
        Color blanco = Color.white;
        Color pupila = new Color(0.08f, 0.10f, 0.15f, 1f);
        Color ledInfrarrojo = new Color(1f, 0.15f, 0.35f, 1f);

        for (int x = 0; x < w; x++)
        {
            for (int y = 0; y < h; y++)
            {
                tex.SetPixel(x, y, vacio);
            }
        }

        // Cuerpo del mando con esquinas redondeadas
        for (int x = 4; x < w - 4; x++)
        {
            for (int y = 4; y < h - 8; y++)
            {
                bool esBorde = (x <= 5 || x >= w - 6 || y <= 5 || y >= h - 9);
                tex.SetPixel(x, y, esBorde ? borde : cuerpo);
            }
        }

        // Diodo emisor infrarrojo en la parte superior
        for (int x = w / 2 - 3; x <= w / 2 + 3; x++)
        {
            for (int y = h - 8; y < h - 2; y++)
            {
                tex.SetPixel(x, y, ledInfrarrojo);
            }
        }

        // Ojos vivos de dibujo animado (el mando tiene vida en el sueño)
        int ojoY = 70;
        // Ojo izquierdo
        DibujarRect(tex, 10, ojoY, 10, 10, blanco);
        DibujarRect(tex, 14, ojoY + 2, 4, 6, pupila);
        tex.SetPixel(16, ojoY + 6, blanco); // Brillo

        // Ojo derecho
        DibujarRect(tex, 28, ojoY, 10, 10, blanco);
        DibujarRect(tex, 32, ojoY + 2, 4, 6, pupila);
        tex.SetPixel(34, ojoY + 6, blanco); // Brillo

        // Pequeña boca sonriente
        for (int x = 20; x <= 28; x++)
        {
            tex.SetPixel(x, 64, pupila);
        }
        tex.SetPixel(19, 65, pupila);
        tex.SetPixel(29, 65, pupila);

        // Botón Power (rojo)
        DibujarRect(tex, 8, 54, 7, 6, botonRojo);
        // Botón Mute (azul)
        DibujarRect(tex, w - 15, 54, 7, 6, botonAzul);

        // D-Pad central (cruceta)
        int padX = w / 2 - 2, padY = 38;
        DibujarRect(tex, padX - 5, padY, 11, 4, botonGris);
        DibujarRect(tex, padX - 1, padY - 4, 4, 12, botonGris);
        DibujarRect(tex, padX - 1, padY, 4, 4, botonVerde); // Botón OK central

        // Teclado numérico inferior
        for (int fila = 0; fila < 3; fila++)
        {
            for (int col = 0; col < 3; col++)
            {
                int bx = 11 + col * 10;
                int by = 10 + fila * 7;
                DibujarRect(tex, bx, by, 7, 4, botonGris);
            }
        }

        tex.Apply();
        GuardarTexturaComoSprite(tex, "MandoJugador.png", 32);
    }

    private static void GenerarSenialInfrarroja()
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color vacio = new Color(0, 0, 0, 0);
        Color colorCentro = new Color(1f, 0.2f, 0.35f, 1f);
        Color colorOnda = new Color(0.2f, 0.9f, 1f, 0.9f);

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                float dx = x - size * 0.3f;
                float dy = y - size * 0.5f;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                if (dist < 4f)
                {
                    tex.SetPixel(x, y, colorCentro);
                }
                else if (Mathf.Abs(dist - 8f) < 1.5f && dx > 0)
                {
                    tex.SetPixel(x, y, colorOnda);
                }
                else if (Mathf.Abs(dist - 13f) < 1.5f && dx > 0)
                {
                    tex.SetPixel(x, y, colorOnda);
                }
                else
                {
                    tex.SetPixel(x, y, vacio);
                }
            }
        }

        tex.Apply();
        GuardarTexturaComoSprite(tex, "SenialInfrarroja.png", 32);
    }

    private static void GenerarPelusaEnemigo()
    {
        int size = 48;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color vacio = new Color(0, 0, 0, 0);
        Color pelusaCuerpo = new Color(0.55f, 0.58f, 0.62f, 1f);
        Color pelusaSombra = new Color(0.40f, 0.42f, 0.46f, 1f);
        Color pelusaBorde = new Color(0.28f, 0.30f, 0.34f, 1f);
        Color ojoBlanco = Color.white;
        Color ojoPupila = new Color(0.85f, 0.15f, 0.15f, 1f); // Ojos enfadados rojos

        float centro = size * 0.5f;
        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                float dx = x - centro;
                float dy = y - centro;
                float angulo = Mathf.Atan2(dy, dx);
                // Forma irregular con bultitos de pelusa
                float radioIrregular = 16f + 3f * Mathf.Sin(angulo * 7f) + 2f * Mathf.Cos(angulo * 4f);
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                if (dist <= radioIrregular)
                {
                    if (dist > radioIrregular - 2f)
                    {
                        tex.SetPixel(x, y, pelusaBorde);
                    }
                    else if (dy < -4f)
                    {
                        tex.SetPixel(x, y, pelusaSombra);
                    }
                    else
                    {
                        tex.SetPixel(x, y, pelusaCuerpo);
                    }
                }
                else
                {
                    tex.SetPixel(x, y, vacio);
                }
            }
        }

        // Ojos enfadados
        DibujarRect(tex, 14, 24, 7, 7, ojoBlanco);
        DibujarRect(tex, 27, 24, 7, 7, ojoBlanco);
        DibujarRect(tex, 17, 25, 4, 4, ojoPupila);
        DibujarRect(tex, 30, 25, 4, 4, ojoPupila);

        // Cejas amenazantes
        for (int i = 0; i < 7; i++)
        {
            tex.SetPixel(14 + i, 31 - i / 2, pelusaBorde);
            tex.SetPixel(27 + i, 28 + i / 2, pelusaBorde);
        }

        tex.Apply();
        GuardarTexturaComoSprite(tex, "PelusaEnemigo.png", 32);
    }

    private static void GenerarPilaColeccionable()
    {
        int w = 32, h = 56;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color vacio = new Color(0, 0, 0, 0);
        Color cuerpoPila = new Color(0.18f, 0.80f, 0.44f, 1f); // Verde batería
        Color doradoPila = new Color(0.95f, 0.77f, 0.06f, 1f);
        Color bornePila = new Color(0.75f, 0.78f, 0.82f, 1f);
        Color sombra = new Color(0.12f, 0.55f, 0.30f, 1f);

        for (int x = 0; x < w; x++)
        {
            for (int y = 0; y < h; y++)
            {
                tex.SetPixel(x, y, vacio);
            }
        }

        // Borne positivo superior
        DibujarRect(tex, w / 2 - 4, h - 8, 8, 6, bornePila);

        // Cuerpo de la pila
        for (int x = 4; x < w - 4; x++)
        {
            for (int y = 4; y < h - 8; y++)
            {
                if (y > h - 18)
                {
                    tex.SetPixel(x, y, doradoPila);
                }
                else
                {
                    tex.SetPixel(x, y, (x > w - 8) ? sombra : cuerpoPila);
                }
            }
        }

        // Símbolo de rayo blanco de energía
        int cx = w / 2;
        DibujarRect(tex, cx - 2, 26, 4, 8, Color.white);
        DibujarRect(tex, cx - 5, 22, 10, 4, Color.white);
        DibujarRect(tex, cx - 2, 14, 4, 8, Color.white);

        tex.Apply();
        GuardarTexturaComoSprite(tex, "PilaColeccionable.png", 32);
    }

    private static void GenerarBotonMoneda()
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color vacio = new Color(0, 0, 0, 0);
        Color oro = new Color(0.95f, 0.77f, 0.06f, 1f);
        Color oroBrillo = new Color(1f, 0.90f, 0.40f, 1f);
        Color oroSombra = new Color(0.78f, 0.55f, 0.04f, 1f);
        Color agujero = new Color(0.40f, 0.28f, 0.02f, 1f);

        float centro = size * 0.5f;
        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                float dx = x - centro;
                float dy = y - centro;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                if (dist <= 13f)
                {
                    if (dist > 11f)
                    {
                        tex.SetPixel(x, y, (dx < 0 && dy > 0) ? oroBrillo : oroSombra);
                    }
                    else
                    {
                        tex.SetPixel(x, y, oro);
                    }
                }
                else
                {
                    tex.SetPixel(x, y, vacio);
                }
            }
        }

        // 4 agujeros de botón de camisa perdido
        tex.SetPixel(13, 13, agujero);
        tex.SetPixel(13, 18, agujero);
        tex.SetPixel(18, 13, agujero);
        tex.SetPixel(18, 18, agujero);

        tex.Apply();
        GuardarTexturaComoSprite(tex, "BotonMoneda.png", 32);
    }

    private static void GenerarCojinPlataforma()
    {
        int w = 128, h = 48;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color telaCojin = new Color(0.72f, 0.30f, 0.25f, 1f); // Terciopelo rojo/granate de sofá
        Color telaLuz = new Color(0.85f, 0.40f, 0.35f, 1f);
        Color telaSombra = new Color(0.50f, 0.18f, 0.15f, 1f);
        Color costura = new Color(0.92f, 0.70f, 0.50f, 1f); // Hilo de costura
        Color vacio = new Color(0, 0, 0, 0);

        for (int x = 0; x < w; x++)
        {
            for (int y = 0; y < h; y++)
            {
                tex.SetPixel(x, y, vacio);
            }
        }

        // Forma mullida con extremos redondeados
        for (int x = 4; x < w - 4; x++)
        {
            for (int y = 4; y < h - 4; y++)
            {
                float factorCurva = Mathf.Sin((float)(x - 4) / (w - 8) * Mathf.PI);
                int alturaTope = (int)(h - 6 + factorCurva * 3f);
                if (y > alturaTope) continue;

                if (y >= alturaTope - 3)
                {
                    tex.SetPixel(x, y, telaLuz);
                }
                else if (y <= 7)
                {
                    tex.SetPixel(x, y, telaSombra);
                }
                else
                {
                    tex.SetPixel(x, y, telaCojin);
                }

                // Línea de costura en el centro
                if (y == h / 2 && x % 4 != 0)
                {
                    tex.SetPixel(x, y, costura);
                }
            }
        }

        tex.Apply();
        GuardarTexturaComoSprite(tex, "CojinPlataforma.png", 32);
    }

    private static void GenerarFondoSofa()
    {
        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color telaFondo = new Color(0.18f, 0.10f, 0.12f, 1f); // Oscuridad cálida entre cojines
        Color telaFondo2 = new Color(0.15f, 0.08f, 0.10f, 1f);
        Color costuraTenue = new Color(0.24f, 0.14f, 0.16f, 1f);

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                bool patron = ((x / 16) + (y / 16)) % 2 == 0;
                Color col = patron ? telaFondo : telaFondo2;
                if (x % 32 == 0 || y % 32 == 0)
                {
                    col = costuraTenue;
                }
                tex.SetPixel(x, y, col);
            }
        }

        tex.Apply();
        GuardarTexturaComoSprite(tex, "FondoSofa.png", 32);
    }

    private static void GenerarMuelleTrampolin()
    {
        int w = 40, h = 60;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color vacio = new Color(0, 0, 0, 0);
        Color metalLuz = new Color(0.90f, 0.92f, 0.95f, 1f);
        Color metalSombra = new Color(0.45f, 0.48f, 0.52f, 1f);
        Color baseTela = new Color(0.60f, 0.20f, 0.18f, 1f);

        for (int x = 0; x < w; x++)
        {
            for (int y = 0; y < h; y++)
            {
                tex.SetPixel(x, y, vacio);
            }
        }

        // Base y plataforma superior
        DibujarRect(tex, 4, 0, w - 8, 6, baseTela);
        DibujarRect(tex, 2, h - 8, w - 4, 8, metalLuz);

        // Espiral de alambre de acero del muelle
        for (int y = 6; y < h - 8; y++)
        {
            float fase = (float)(y - 6) / (h - 14) * Mathf.PI * 6f;
            int xCentro = (int)(w * 0.5f + Mathf.Sin(fase) * 10f);
            DibujarRect(tex, xCentro - 3, y, 6, 2, (Mathf.Cos(fase) > 0) ? metalLuz : metalSombra);
        }

        tex.Apply();
        GuardarTexturaComoSprite(tex, "MuelleTrampolin.png", 32);
    }

    private static void GenerarMetaSalida()
    {
        int w = 64, h = 96;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color vacio = new Color(0, 0, 0, 0);
        Color luzExterior = new Color(1f, 0.95f, 0.70f, 0.95f);
        Color haloDorado = new Color(0.95f, 0.65f, 0.15f, 0.8f);
        Color marcoCojin = new Color(0.40f, 0.15f, 0.12f, 1f);

        for (int x = 0; x < w; x++)
        {
            for (int y = 0; y < h; y++)
            {
                float dx = (x - w * 0.5f) / (w * 0.4f);
                float dy = (y - h * 0.5f) / (h * 0.45f);
                float dist = dx * dx + dy * dy;

                if (dist <= 0.6f)
                {
                    tex.SetPixel(x, y, luzExterior);
                }
                else if (dist <= 1.0f)
                {
                    tex.SetPixel(x, y, haloDorado);
                }
                else if (dist <= 1.25f)
                {
                    tex.SetPixel(x, y, marcoCojin);
                }
                else
                {
                    tex.SetPixel(x, y, vacio);
                }
            }
        }

        tex.Apply();
        GuardarTexturaComoSprite(tex, "MetaSalidaSofa.png", 32);
    }

    private static void GenerarGrapaSofa()
    {
        int w = 48, h = 24;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color vacio = new Color(0, 0, 0, 0);
        Color madera = new Color(0.35f, 0.20f, 0.12f, 1f);
        Color aceroLuz = new Color(0.92f, 0.94f, 0.98f, 1f);
        Color aceroSombra = new Color(0.40f, 0.44f, 0.48f, 1f);
        Color puntaOxido = new Color(0.85f, 0.35f, 0.20f, 1f);

        for (int x = 0; x < w; x++)
        {
            for (int y = 0; y < h; y++)
            {
                tex.SetPixel(x, y, vacio);
            }
        }

        // Listón de madera de la estructura del sofá en la base
        DibujarRect(tex, 0, 0, w, 5, madera);

        // 3 grapas afiladas puntiagudas clavadas en la madera
        int[] posX = { 8, 24, 40 };
        foreach (int px in posX)
        {
            // Pata izquierda
            for (int y = 5; y < 18; y++)
            {
                tex.SetPixel(px - 3, y, aceroLuz);
                tex.SetPixel(px - 2, y, aceroSombra);
            }
            // Pata derecha
            for (int y = 5; y < 18; y++)
            {
                tex.SetPixel(px + 2, y, aceroSombra);
                tex.SetPixel(px + 3, y, aceroLuz);
            }
            // Barra superior afilada con filo oxidado
            for (int x = px - 4; x <= px + 4; x++)
            {
                tex.SetPixel(x, 18, aceroLuz);
                tex.SetPixel(x, 19, (x == px - 4 || x == px + 4) ? puntaOxido : aceroLuz);
            }
            // Puntas filosas
            tex.SetPixel(px - 4, 20, puntaOxido);
            tex.SetPixel(px + 4, 20, puntaOxido);
        }

        tex.Apply();
        GuardarTexturaComoSprite(tex, "GrapaSofa.png", 32);
    }

    private static void GenerarAcaroVolador()
    {
        int size = 40;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color vacio = new Color(0, 0, 0, 0);
        Color cuerpo = new Color(0.45f, 0.32f, 0.50f, 1f); // Pelusa morada oscura
        Color cuerpoLuz = new Color(0.60f, 0.45f, 0.65f, 1f);
        Color ala = new Color(0.85f, 0.90f, 1f, 0.65f);
        Color ojoRojo = new Color(1f, 0.15f, 0.20f, 1f);
        Color ojoPupila = new Color(0.2f, 0f, 0f, 1f);
        Color antena = new Color(0.30f, 0.20f, 0.35f, 1f);

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                tex.SetPixel(x, y, vacio);
            }
        }

        float centroX = size * 0.5f;
        float centroY = 16f;

        // Alas traslúcidas
        DibujarRect(tex, 6, 20, 10, 8, ala);
        DibujarRect(tex, 24, 20, 10, 8, ala);

        // Cuerpo esponjoso de ácaro/pelusa
        for (int x = 8; x < size - 8; x++)
        {
            for (int y = 6; y < 26; y++)
            {
                float dx = (x - centroX) / 10f;
                float dy = (y - centroY) / 8f;
                if (dx * dx + dy * dy <= 1f)
                {
                    tex.SetPixel(x, y, (dy > 0.2f) ? cuerpoLuz : cuerpo);
                }
            }
        }

        // Antenas
        tex.SetPixel(15, 26, antena);
        tex.SetPixel(14, 28, antena);
        tex.SetPixel(13, 30, antena);
        tex.SetPixel(24, 26, antena);
        tex.SetPixel(25, 28, antena);
        tex.SetPixel(26, 30, antena);

        // Ojos amenazantes
        DibujarRect(tex, 14, 15, 4, 4, ojoRojo);
        tex.SetPixel(16, 16, ojoPupila);
        DibujarRect(tex, 22, 15, 4, 4, ojoRojo);
        tex.SetPixel(24, 16, ojoPupila);

        tex.Apply();
        GuardarTexturaComoSprite(tex, "AcaroVolador.png", 32);
    }

    private static void GenerarBloqueSorpresaActivo()
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color vacio = new Color(0, 0, 0, 0);
        Color borde = new Color(0.70f, 0.45f, 0.05f, 1f);
        Color fondo = new Color(0.96f, 0.72f, 0.16f, 1f);
        Color sombra = new Color(0.85f, 0.58f, 0.10f, 1f);
        Color brillo = new Color(1f, 0.88f, 0.45f, 1f);
        Color blanco = Color.white;
        Color remache = new Color(0.55f, 0.35f, 0.05f, 1f);

        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                tex.SetPixel(x, y, vacio);

        // Bloque con bisel
        for (int x = 2; x < size - 2; x++)
        {
            for (int y = 2; y < size - 2; y++)
            {
                bool esBorde = (x == 2 || x == size - 3 || y == 2 || y == size - 3);
                bool esBiselSup = (y >= size - 5);
                bool esBiselInf = (y <= 5);
                Color c = esBorde ? borde : (esBiselSup ? brillo : (esBiselInf ? sombra : fondo));
                tex.SetPixel(x, y, c);
            }
        }

        // Remaches en las 4 esquinas
        tex.SetPixel(5, 5, remache);
        tex.SetPixel(size - 6, 5, remache);
        tex.SetPixel(5, size - 6, remache);
        tex.SetPixel(size - 6, size - 6, remache);

        // Símbolo de interrogación (?) estilo Mario en el centro
        // Punto inferior
        DibujarRect(tex, 15, 7, 3, 3, blanco);
        // Tallo
        DibujarRect(tex, 15, 12, 3, 4, blanco);
        // Arco derecho
        DibujarRect(tex, 17, 16, 3, 4, blanco);
        // Techo
        DibujarRect(tex, 13, 20, 6, 3, blanco);
        // Arco izquierdo
        DibujarRect(tex, 12, 17, 3, 3, blanco);

        tex.Apply();
        GuardarTexturaComoSprite(tex, "BloqueSorpresa_Activo.png", 32);
    }

    private static void GenerarBloqueSorpresaUsado()
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color vacio = new Color(0, 0, 0, 0);
        Color borde = new Color(0.25f, 0.22f, 0.20f, 1f);
        Color fondo = new Color(0.42f, 0.38f, 0.36f, 1f);
        Color sombra = new Color(0.32f, 0.28f, 0.26f, 1f);
        Color brillo = new Color(0.55f, 0.50f, 0.48f, 1f);
        Color remache = new Color(0.20f, 0.18f, 0.16f, 1f);

        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                tex.SetPixel(x, y, vacio);

        for (int x = 2; x < size - 2; x++)
        {
            for (int y = 2; y < size - 2; y++)
            {
                bool esBorde = (x == 2 || x == size - 3 || y == 2 || y == size - 3);
                bool esBiselSup = (y >= size - 5);
                bool esBiselInf = (y <= 5);
                Color c = esBorde ? borde : (esBiselSup ? brillo : (esBiselInf ? sombra : fondo));
                tex.SetPixel(x, y, c);
            }
        }

        // Remaches gastados
        DibujarRect(tex, 5, 5, 2, 2, remache);
        DibujarRect(tex, size - 7, 5, 2, 2, remache);
        DibujarRect(tex, 5, size - 7, 2, 2, remache);
        DibujarRect(tex, size - 7, size - 7, 2, 2, remache);

        // Cuadrado hundido central apagado
        DibujarRect(tex, 11, 11, 10, 10, sombra);
        DibujarRect(tex, 12, 12, 8, 8, fondo);

        tex.Apply();
        GuardarTexturaComoSprite(tex, "BloqueSorpresa_Usado.png", 32);
    }

    private static void GenerarPelusaSaltarina()
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color vacio = new Color(0, 0, 0, 0);
        Color cuerpo = new Color(0.42f, 0.48f, 0.62f, 1f);
        Color luz = new Color(0.58f, 0.65f, 0.80f, 1f);
        Color sombra = new Color(0.30f, 0.35f, 0.46f, 1f);
        Color blanco = Color.white;
        Color pupila = new Color(0.1f, 0.12f, 0.18f, 1f);
        Color rubor = new Color(0.85f, 0.45f, 0.55f, 0.8f);

        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                tex.SetPixel(x, y, vacio);

        float cx = 16f, cy = 16f;

        // Mechones y cuerpo elástico
        for (int x = 4; x < size - 4; x++)
        {
            for (int y = 5; y < size - 4; y++)
            {
                float dx = (x - cx) / 10f;
                float dy = (y - cy) / 9.5f;
                if (dx * dx + dy * dy <= 1f)
                {
                    tex.SetPixel(x, y, (dy > 0.2f) ? luz : ((dy < -0.3f) ? sombra : cuerpo));
                }
            }
        }

        // Mechones de pelusa exteriores
        tex.SetPixel(5, 16, luz);
        tex.SetPixel(4, 18, luz);
        tex.SetPixel(26, 16, luz);
        tex.SetPixel(27, 18, luz);
        tex.SetPixel(16, 27, luz);
        tex.SetPixel(14, 28, luz);

        // Ojos saltones vivaces
        DibujarRect(tex, 10, 15, 5, 6, blanco);
        DibujarRect(tex, 17, 15, 5, 6, blanco);
        DibujarRect(tex, 12, 16, 3, 4, pupila);
        DibujarRect(tex, 19, 16, 3, 4, pupila);
        tex.SetPixel(13, 19, blanco);
        tex.SetPixel(20, 19, blanco);

        // Rubor
        DibujarRect(tex, 8, 12, 3, 2, rubor);
        DibujarRect(tex, 22, 12, 3, 2, rubor);

        // Patitas elásticas
        DibujarRect(tex, 10, 3, 4, 3, sombra);
        DibujarRect(tex, 18, 3, 4, 3, sombra);

        tex.Apply();
        GuardarTexturaComoSprite(tex, "PelusaSaltarina.png", 32);
    }

    private static void GenerarMigaDuraEnemigo()
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color vacio = new Color(0, 0, 0, 0);
        Color costra = new Color(0.68f, 0.42f, 0.16f, 1f);
        Color migaLuz = new Color(0.88f, 0.65f, 0.32f, 1f);
        Color chip = new Color(0.35f, 0.18f, 0.08f, 1f);
        Color ojoRojo = new Color(0.95f, 0.15f, 0.15f, 1f);
        Color blanco = Color.white;

        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                tex.SetPixel(x, y, vacio);

        // Silueta asimétrica y afilada de trozo de galleta endurecida
        for (int x = 5; x < size - 5; x++)
        {
            for (int y = 5; y < size - 5; y++)
            {
                // Forma romboide dentada
                int anchoPermitido = 11 - Mathf.Abs(y - 15);
                if (Mathf.Abs(x - 16) <= anchoPermitido + (x % 3 == 0 ? 1 : 0))
                {
                    bool borde = (Mathf.Abs(x - 16) >= anchoPermitido);
                    tex.SetPixel(x, y, borde ? costra : migaLuz);
                }
            }
        }

        // Puntos afilados de costra y chips duros
        tex.SetPixel(16, 27, costra);
        tex.SetPixel(15, 28, costra);
        tex.SetPixel(4, 15, costra);
        tex.SetPixel(27, 16, costra);
        DibujarRect(tex, 10, 8, 3, 3, chip);
        DibujarRect(tex, 20, 10, 3, 3, chip);
        DibujarRect(tex, 14, 21, 3, 2, chip);

        // Ojos afilados enfadados
        DibujarRect(tex, 10, 16, 4, 3, ojoRojo);
        tex.SetPixel(12, 17, blanco);
        DibujarRect(tex, 18, 16, 4, 3, ojoRojo);
        tex.SetPixel(20, 17, blanco);

        // Ceño fruncido
        tex.SetPixel(9, 20, costra);
        tex.SetPixel(10, 19, costra);
        tex.SetPixel(11, 19, costra);
        tex.SetPixel(20, 19, costra);
        tex.SetPixel(21, 19, costra);
        tex.SetPixel(22, 20, costra);

        tex.Apply();
        GuardarTexturaComoSprite(tex, "MigaDuraEnemigo.png", 32);
    }

    private static void GenerarChapaRodante()
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color vacio = new Color(0, 0, 0, 0);
        Color metal = new Color(0.82f, 0.85f, 0.90f, 1f);
        Color sombraMetal = new Color(0.50f, 0.54f, 0.60f, 1f);
        Color rojoChapa = new Color(0.85f, 0.18f, 0.20f, 1f);
        Color rojoOscuro = new Color(0.60f, 0.10f, 0.12f, 1f);
        Color blanco = Color.white;

        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                tex.SetPixel(x, y, vacio);

        float cx = 15.5f, cy = 15.5f;

        // Dientes ondulados perimetrales de la chapa
        for (int x = 2; x < size - 2; x++)
        {
            for (int y = 2; y < size - 2; y++)
            {
                float dist = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                float angle = Mathf.Atan2(y - cy, x - cx);
                float ripple = Mathf.Sin(angle * 16f) * 1.0f;

                if (dist <= 13f + ripple)
                {
                    if (dist > 10.5f)
                    {
                        tex.SetPixel(x, y, (x + y) % 2 == 0 ? metal : sombraMetal);
                    }
                    else if (dist > 9.5f)
                    {
                        tex.SetPixel(x, y, metal);
                    }
                    else
                    {
                        tex.SetPixel(x, y, (y > 15) ? rojoChapa : rojoOscuro);
                    }
                }
            }
        }

        // Espiral / Estrella blanca en el centro
        DibujarRect(tex, 14, 14, 4, 4, blanco);
        tex.SetPixel(15, 18, blanco);
        tex.SetPixel(16, 18, blanco);
        tex.SetPixel(15, 13, blanco);
        tex.SetPixel(16, 13, blanco);
        tex.SetPixel(13, 15, blanco);
        tex.SetPixel(18, 16, blanco);

        tex.Apply();
        GuardarTexturaComoSprite(tex, "ChapaRodante.png", 32);
    }

    private static void GenerarAgujaSofa()
    {
        int w = 24, h = 48;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color vacio = new Color(0, 0, 0, 0);
        Color acero = new Color(0.80f, 0.84f, 0.90f, 1f);
        Color aceroOscuro = new Color(0.45f, 0.48f, 0.55f, 1f);
        Color brillo = Color.white;
        Color hiloRojo = new Color(0.90f, 0.20f, 0.25f, 1f);

        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
                tex.SetPixel(x, y, vacio);

        int cx = w / 2;

        // Cuerpo largo de la aguja con punta afilada en la parte superior
        for (int y = 10; y < h - 4; y++)
        {
            float ancho = Mathf.Lerp(1.2f, 3.0f, (float)(h - y) / h);
            int iAncho = Mathf.RoundToInt(ancho);

            for (int x = cx - iAncho; x <= cx + iAncho; x++)
            {
                bool esBrillo = (x == cx);
                tex.SetPixel(x, y, esBrillo ? brillo : acero);
            }
        }

        // Punta afilada superior
        tex.SetPixel(cx, h - 3, brillo);
        tex.SetPixel(cx, h - 2, brillo);
        tex.SetPixel(cx, h - 1, brillo);

        // Ojo de la aguja en la parte inferior
        for (int y = 4; y <= 9; y++)
        {
            tex.SetPixel(cx - 2, y, aceroOscuro);
            tex.SetPixel(cx + 2, y, aceroOscuro);
        }
        tex.SetPixel(cx - 1, 3, aceroOscuro);
        tex.SetPixel(cx, 3, aceroOscuro);
        tex.SetPixel(cx + 1, 3, aceroOscuro);

        // Hilo rojo colgando del ojo
        tex.SetPixel(cx, 6, hiloRojo);
        tex.SetPixel(cx - 1, 5, hiloRojo);
        tex.SetPixel(cx - 2, 4, hiloRojo);
        tex.SetPixel(cx - 3, 2, hiloRojo);
        tex.SetPixel(cx - 4, 1, hiloRojo);
        tex.SetPixel(cx - 5, 0, hiloRojo);

        tex.Apply();
        GuardarTexturaComoSprite(tex, "AgujaSofa.png", 32);
    }

    private static void GenerarCojinInestable()
    {
        int w = 48, h = 24;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color vacio = new Color(0, 0, 0, 0);
        Color tela = new Color(0.78f, 0.65f, 0.40f, 1f); // Mostaza envejecida
        Color sombra = new Color(0.55f, 0.45f, 0.28f, 1f);
        Color luz = new Color(0.90f, 0.78f, 0.52f, 1f);
        Color costuraRota = new Color(0.28f, 0.20f, 0.12f, 1f);
        Color hiloDeshilachado = new Color(0.95f, 0.88f, 0.70f, 1f);

        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
                tex.SetPixel(x, y, vacio);

        for (int x = 3; x < w - 3; x++)
        {
            for (int y = 3; y < h - 3; y++)
            {
                bool esBorde = (x <= 4 || x >= w - 5 || y <= 4 || y >= h - 5);
                Color c = esBorde ? sombra : (y >= h - 7 ? luz : tela);
                tex.SetPixel(x, y, c);
            }
        }

        // Grieta / Desgarro en zigzag en el centro
        for (int y = 6; y < h - 5; y++)
        {
            int zigzag = Mathf.RoundToInt(Mathf.Sin(y * 1.8f) * 3f);
            tex.SetPixel(w / 2 + zigzag, y, costuraRota);
            tex.SetPixel(w / 2 + zigzag + 1, y, hiloDeshilachado);
        }

        // Hilos sueltos
        tex.SetPixel(w / 2 - 2, 2, hiloDeshilachado);
        tex.SetPixel(w / 2 - 3, 1, hiloDeshilachado);
        tex.SetPixel(w / 2 + 4, 2, hiloDeshilachado);

        tex.Apply();
        GuardarTexturaComoSprite(tex, "CojinInestable.png", 32);
    }

    private static void GenerarCojinAplastador()
    {
        int size = 48;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color vacio = new Color(0, 0, 0, 0);
        Color terciopelo = new Color(0.48f, 0.15f, 0.22f, 1f); // Burdeos denso
        Color terciopeloLuz = new Color(0.62f, 0.22f, 0.30f, 1f);
        Color terciopeloOscuro = new Color(0.28f, 0.08f, 0.12f, 1f);
        Color botonCapitone = new Color(0.18f, 0.05f, 0.08f, 1f);
        Color amarilloPeligro = new Color(0.96f, 0.78f, 0.12f, 1f);
        Color negroPeligro = new Color(0.15f, 0.12f, 0.12f, 1f);

        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                tex.SetPixel(x, y, vacio);

        // Bloque pesado
        for (int x = 3; x < size - 3; x++)
        {
            for (int y = 8; y < size - 3; y++)
            {
                bool esBorde = (x <= 4 || x >= size - 5 || y >= size - 5);
                tex.SetPixel(x, y, esBorde ? terciopeloOscuro : (y >= size - 8 ? terciopeloLuz : terciopelo));
            }
        }

        // Franja inferior con rayas de advertencia (chevron de peligro)
        for (int x = 3; x < size - 3; x++)
        {
            for (int y = 3; y <= 7; y++)
            {
                bool rayaAmarilla = ((x + y) / 4) % 2 == 0;
                tex.SetPixel(x, y, rayaAmarilla ? amarilloPeligro : negroPeligro);
            }
        }

        // Botones capitoné pesados
        DibujarRect(tex, 14, 28, 4, 4, botonCapitone);
        DibujarRect(tex, 30, 28, 4, 4, botonCapitone);
        DibujarRect(tex, 22, 18, 4, 4, botonCapitone);

        tex.Apply();
        GuardarTexturaComoSprite(tex, "CojinAplastador.png", 32);
    }

    private static void GenerarCheckpointSofa()
    {
        int w = 32, h = 48;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color vacio = new Color(0, 0, 0, 0);
        Color soporte = new Color(0.35f, 0.38f, 0.44f, 1f);
        Color soporteOscuro = new Color(0.20f, 0.22f, 0.26f, 1f);
        Color luzLed = new Color(0.25f, 0.95f, 0.65f, 1f);
        Color brilloLed = Color.white;
        Color baseSofa = new Color(0.55f, 0.25f, 0.30f, 1f);

        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
                tex.SetPixel(x, y, vacio);

        int cx = w / 2;

        // Base redonda apoyada en el cojín
        DibujarRect(tex, 6, 2, 20, 6, baseSofa);
        DibujarRect(tex, 8, 8, 16, 4, soporteOscuro);

        // Mástil transmisor
        for (int y = 12; y < 34; y++)
        {
            tex.SetPixel(cx - 2, y, soporteOscuro);
            tex.SetPixel(cx - 1, y, soporte);
            tex.SetPixel(cx, y, soporte);
            tex.SetPixel(cx + 1, y, soporteOscuro);
        }

        // Cúpula LED receptora
        for (int x = 8; x < w - 8; x++)
        {
            for (int y = 34; y < h - 4; y++)
            {
                float dx = (x - cx) / 6f;
                float dy = (y - 39f) / 5f;
                if (dx * dx + dy * dy <= 1f)
                {
                    tex.SetPixel(x, y, luzLed);
                }
            }
        }

        // Brillo central de la bombilla LED
        DibujarRect(tex, cx - 2, 38, 4, 3, brilloLed);

        tex.Apply();
        GuardarTexturaComoSprite(tex, "CheckpointSofa.png", 32);
    }

    private static void DibujarRect(Texture2D tex, int x0, int y0, int ancho, int alto, Color col)
    {
        for (int x = x0; x < x0 + ancho; x++)
        {
            for (int y = y0; y < y0 + alto; y++)
            {
                if (x >= 0 && x < tex.width && y >= 0 && y < tex.height)
                {
                    tex.SetPixel(x, y, col);
                }
            }
        }
    }
}
