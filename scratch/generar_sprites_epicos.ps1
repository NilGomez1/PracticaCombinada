Add-Type -AssemblyName System.Drawing

$spritesDir = "Assets/Sprites/SofaWorld"
if (!(Test-Path $spritesDir)) {
    New-Item -ItemType Directory -Path $spritesDir -Force | Out-Null
}

function Save-SpriteMeta($pngPath, $guid, $name) {
    $metaPath = "$pngPath.meta"
    if (Test-Path $metaPath) { return }
    $meta = @"
fileFormatVersion: 2
guid: $guid
TextureImporter:
  internalIDToNameTable: []
  externalObjects: {}
  serializedVersion: 13
  mipmaps:
    mipMapMode: 0
    enableMipMap: 0
    sRGBTexture: 1
    linearTexture: 0
    fadeOut: 0
    borderMipMap: 0
    mipMapsPreserveCoverage: 0
    alphaTestReferenceValue: 0.5
    mipMapFadeDistanceStart: 1
    mipMapFadeDistanceEnd: 3
  bumpmap:
    convertToNormalMap: 0
    externalNormalMap: 0
    heightScale: 0.25
    normalMapFilter: 0
    flipGreenChannel: 0
  isReadable: 0
  streamingMipmaps: 0
  streamingMipmapsPriority: 0
  vTOnly: 0
  ignoreMipmapLimit: 0
  grayScaleToAlpha: 0
  generateCubemap: 6
  cubemapConvolution: 0
  seamlessCubemap: 0
  textureFormat: 1
  maxTextureSize: 2048
  textureSettings:
    serializedVersion: 2
    filterMode: 0
    aniso: 1
    mipBias: 0
    wrapU: 1
    wrapV: 1
    wrapW: 1
  nPOTScale: 0
  lightmap: 0
  compressionQuality: 50
  spriteMode: 1
  spriteExtrude: 1
  spriteMeshType: 1
  alignment: 0
  spritePivot: {x: 0.5, y: 0.5}
  spritePixelsToUnits: 32
  spriteBorder: {x: 0, y: 0, z: 0, w: 0}
  spriteGenerateFallbackPhysicsShape: 1
  alphaUsage: 1
  alphaIsTransparency: 1
  spriteTessellationMethod: 0
  spriteTessellationDetail: -1
  textureType: 8
  textureShape: 1
  singleChannelComponent: 0
  flipbookRows: 1
  flipbookColumns: 1
  maxTextureSizeSet: 0
  compressionQualitySet: 0
  textureFormatSet: 0
  ignorePngGamma: 0
  applyGammaDecoding: 0
  cookieLightType: 0
  platformSettings:
  - serializedVersion: 4
    buildTarget: DefaultTexturePlatform
    maxTextureSize: 2048
    resizeAlgorithm: 0
    textureFormat: -1
    textureCompression: 0
    compressionQuality: 50
    crunchedCompression: 0
    allowsAlphaSplitting: 0
    overridden: 0
    ignorePlatformSupport: 0
    androidETC2FallbackOverride: 0
    forceMaximumCompressionQuality_BC6H_BC7: 0
  spritePackingTag: 
  pVRTCCompressorQuality: 2
  etcCompressionFormat: 2
  etcJp8CompressionFormat: 0
  etcJp8FallbackFormat: 0
  etcJp8Quality: 0
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"@
    [System.IO.File]::WriteAllText($metaPath, $meta)
}

function New-GuidNoHyphen {
    return [System.Guid]::NewGuid().ToString("N")
}

# 1. PalomitaRodante.png (32x32)
$bmp = New-Object System.Drawing.Bitmap 32, 32
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(0,0,0,0))
$cornGold = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 235, 175, 45))
$cornDark = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 180, 115, 25))
$cornWhite = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 255, 250, 230))
$eyeBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 30, 25, 20))
$g.FillEllipse($cornDark, 2, 3, 27, 26)
$g.FillEllipse($cornGold, 4, 4, 23, 23)
# Palomita hinchada blanca
$g.FillEllipse($cornWhite, 6, 5, 12, 12)
$g.FillEllipse($cornWhite, 14, 7, 11, 11)
$g.FillEllipse($cornWhite, 10, 14, 13, 11)
# Ojos traviesos rodantes
$g.FillEllipse($eyeBrush, 9, 11, 4, 4)
$g.FillEllipse($eyeBrush, 17, 11, 4, 4)
$g.FillRectangle([System.Drawing.Brushes]::White, 10, 11, 1, 1)
$g.FillRectangle([System.Drawing.Brushes]::White, 18, 11, 1, 1)
$bmp.Save("$spritesDir/PalomitaRodante.png", [System.Drawing.Imaging.ImageFormat]::Png)
Save-SpriteMeta "$spritesDir/PalomitaRodante.png" (New-GuidNoHyphen) "PalomitaRodante"
$bmp.Dispose(); $g.Dispose()

# 2. ChiclePegajoso.png (32x20)
$bmp = New-Object System.Drawing.Bitmap 32, 20
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(0,0,0,0))
$gumPink = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 245, 80, 140))
$gumDark = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 180, 40, 95))
$gumLuz = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 255, 140, 185))
$g.FillEllipse($gumDark, 1, 3, 30, 16)
$g.FillEllipse($gumPink, 3, 4, 26, 13)
# Burbuja / brillo
$g.FillEllipse($gumLuz, 6, 6, 10, 6)
$g.FillEllipse([System.Drawing.Brushes]::White, 8, 7, 3, 2)
# Ojos pegajosos adormilados
$g.FillRectangle($eyeBrush, 12, 10, 4, 2)
$g.FillRectangle($eyeBrush, 19, 10, 4, 2)
$bmp.Save("$spritesDir/ChiclePegajoso.png", [System.Drawing.Imaging.ImageFormat]::Png)
Save-SpriteMeta "$spritesDir/ChiclePegajoso.png" (New-GuidNoHyphen) "ChiclePegajoso"
$bmp.Dispose(); $g.Dispose()

# 3. ChapaVoladora.png (32x32)
$bmp = New-Object System.Drawing.Bitmap 32, 32
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(0,0,0,0))
$rustMetal = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 180, 100, 60))
$rustDark = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 110, 50, 30))
$wingBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(180, 200, 230, 255))
# Alitas de polvo / pelusa en los laterales
$g.FillEllipse($wingBrush, 0, 8, 10, 6)
$g.FillEllipse($wingBrush, 22, 8, 10, 6)
# Cuerpo circular de chapa oxidada
$g.FillEllipse($rustDark, 4, 4, 24, 24)
$g.FillEllipse($rustMetal, 6, 6, 20, 20)
# Hendidura y remaches
$g.FillEllipse($rustDark, 11, 11, 10, 10)
$g.FillRectangle([System.Drawing.Brushes]::Yellow, 12, 14, 3, 3)
$g.FillRectangle([System.Drawing.Brushes]::Yellow, 17, 14, 3, 3)
$bmp.Save("$spritesDir/ChapaVoladora.png", [System.Drawing.Imaging.ImageFormat]::Png)
Save-SpriteMeta "$spritesDir/ChapaVoladora.png" (New-GuidNoHyphen) "ChapaVoladora"
$bmp.Dispose(); $g.Dispose()

# 4. AcaroEmboscador.png (32x32)
$bmp = New-Object System.Drawing.Bitmap 32, 32
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(0,0,0,0))
$bugBody = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 75, 45, 80))
$bugLegs = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 45, 25, 50))
$bugLuz = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 120, 75, 130))
$bugGlow = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 255, 40, 60))
# Patas afiladas de araña/ácaro
$g.FillRectangle($bugLegs, 2, 4, 5, 3)
$g.FillRectangle($bugLegs, 25, 4, 5, 3)
$g.FillRectangle($bugLegs, 1, 14, 6, 3)
$g.FillRectangle($bugLegs, 25, 14, 6, 3)
$g.FillRectangle($bugLegs, 3, 24, 5, 4)
$g.FillRectangle($bugLegs, 24, 24, 5, 4)
# Cuerpo de ácaro
$g.FillEllipse($bugBody, 6, 6, 20, 20)
$g.FillEllipse($bugLuz, 9, 8, 14, 13)
# Ojos carmesí que brillan en la oscuridad
$g.FillRectangle($bugGlow, 10, 12, 4, 4)
$g.FillRectangle($bugGlow, 18, 12, 4, 4)
$g.FillRectangle([System.Drawing.Brushes]::White, 11, 13, 2, 2)
$g.FillRectangle([System.Drawing.Brushes]::White, 19, 13, 2, 2)
$bmp.Save("$spritesDir/AcaroEmboscador.png", [System.Drawing.Imaging.ImageFormat]::Png)
Save-SpriteMeta "$spritesDir/AcaroEmboscador.png" (New-GuidNoHyphen) "AcaroEmboscador"
$bmp.Dispose(); $g.Dispose()

# 5. ClipCaida.png (24x36)
$bmp = New-Object System.Drawing.Bitmap 24, 36
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(0,0,0,0))
$clipMetal = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 200, 215, 235))
$clipDark = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 100, 115, 135))
# Clip alargado hacia abajo en punta
$g.FillRectangle($clipDark, 9, 2, 6, 32)
$g.FillRectangle($clipMetal, 10, 3, 4, 30)
$g.FillRectangle([System.Drawing.Brushes]::White, 11, 4, 2, 25)
# Curvas superior e inferior
$g.FillRectangle($clipMetal, 5, 2, 8, 4)
$g.FillRectangle($clipMetal, 11, 30, 8, 4)
$g.FillRectangle($clipDark, 5, 6, 4, 20)
$bmp.Save("$spritesDir/ClipCaida.png", [System.Drawing.Imaging.ImageFormat]::Png)
Save-SpriteMeta "$spritesDir/ClipCaida.png" (New-GuidNoHyphen) "ClipCaida"
$bmp.Dispose(); $g.Dispose()

# 6. BloqueLadrillo.png (32x32)
$bmp = New-Object System.Drawing.Bitmap 32, 32
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(0,0,0,0))
$brickBrown = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 165, 80, 50))
$brickDark = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 95, 40, 20))
$brickLuz = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 215, 115, 75))
$g.FillRectangle($brickDark, 2, 2, 28, 28)
# Dos filas de ladrillo con costura
$g.FillRectangle($brickBrown, 3, 3, 12, 12)
$g.FillRectangle($brickLuz, 4, 4, 10, 3)
$g.FillRectangle($brickBrown, 17, 3, 12, 12)
$g.FillRectangle($brickLuz, 18, 4, 10, 3)
$g.FillRectangle($brickBrown, 3, 17, 26, 12)
$g.FillRectangle($brickLuz, 4, 18, 24, 3)
$bmp.Save("$spritesDir/BloqueLadrillo.png", [System.Drawing.Imaging.ImageFormat]::Png)
Save-SpriteMeta "$spritesDir/BloqueLadrillo.png" (New-GuidNoHyphen) "BloqueLadrillo"
$bmp.Dispose(); $g.Dispose()

# 7. CorrienteAire.png (32x64)
$bmp = New-Object System.Drawing.Bitmap 32, 64
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(0,0,0,0))
$windBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(120, 180, 230, 255))
$dustBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(190, 220, 245, 255))
# Ondas de aire verticales
for ($y = 4; $y -lt 60; $y += 12) {
    $xOff = [Math]::Sin($y * 0.4) * 6
    $g.FillEllipse($windBrush, [int](12 + $xOff), $y, 8, 14)
    $g.FillEllipse($dustBrush, [int](14 + $xOff), $y + 4, 4, 4)
}
$bmp.Save("$spritesDir/CorrienteAire.png", [System.Drawing.Imaging.ImageFormat]::Png)
Save-SpriteMeta "$spritesDir/CorrienteAire.png" (New-GuidNoHyphen) "CorrienteAire"
$bmp.Dispose(); $g.Dispose()

# 8. ReyPelusa.png (64x64)
$bmp = New-Object System.Drawing.Bitmap 64, 64
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(0,0,0,0))
$kingDust = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 90, 95, 125))
$kingDark = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 50, 52, 75))
$kingLuz = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 140, 150, 185))
$crownGold = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 255, 210, 30))
$crownRuby = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 230, 30, 60))
# Silueta gigante de pelusa
$g.FillEllipse($kingDark, 4, 12, 56, 50)
$g.FillEllipse($kingDust, 7, 14, 50, 45)
$g.FillEllipse($kingLuz, 12, 16, 40, 25)
# Corona de chapa dorada con pinchos
$crownPts = [System.Drawing.Point[]]@(
    (New-Object System.Drawing.Point 18, 18),
    (New-Object System.Drawing.Point 21, 6),
    (New-Object System.Drawing.Point 27, 13),
    (New-Object System.Drawing.Point 32, 4),
    (New-Object System.Drawing.Point 37, 13),
    (New-Object System.Drawing.Point 43, 6),
    (New-Object System.Drawing.Point 46, 18)
)
$g.FillPolygon($crownGold, $crownPts)
$g.FillRectangle($crownRuby, 30, 12, 4, 4)
# Ojos dorados del rey
$g.FillEllipse([System.Drawing.Brushes]::Yellow, 18, 26, 10, 12)
$g.FillEllipse([System.Drawing.Brushes]::Yellow, 36, 26, 10, 12)
$g.FillEllipse([System.Drawing.Brushes]::Black, 22, 29, 6, 7)
$g.FillEllipse([System.Drawing.Brushes]::Black, 40, 29, 6, 7)
$g.FillRectangle([System.Drawing.Brushes]::White, 23, 30, 2, 2)
$g.FillRectangle([System.Drawing.Brushes]::White, 41, 30, 2, 2)
# Cejas enfadadas
$g.FillRectangle($kingDark, 16, 23, 13, 4)
$g.FillRectangle($kingDark, 35, 23, 13, 4)
# Boca con dientes de grapas
$g.FillRectangle($kingDark, 24, 44, 16, 6)
$g.FillRectangle([System.Drawing.Brushes]::White, 26, 43, 3, 3)
$g.FillRectangle([System.Drawing.Brushes]::White, 31, 43, 3, 3)
$g.FillRectangle([System.Drawing.Brushes]::White, 36, 43, 3, 3)
$bmp.Save("$spritesDir/ReyPelusa.png", [System.Drawing.Imaging.ImageFormat]::Png)
Save-SpriteMeta "$spritesDir/ReyPelusa.png" (New-GuidNoHyphen) "ReyPelusa"
$bmp.Dispose(); $g.Dispose()

# 9. ProyectilOndaTV.png (32x32)
$bmp = New-Object System.Drawing.Bitmap 32, 32
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(0,0,0,0))
$waveCyan = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 30, 230, 255))
$waveWhite = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 240, 255, 255))
# Tres arcos de señal de TV
$g.DrawArc((New-Object System.Drawing.Pen($waveCyan, 3)), 2, 4, 12, 24, -70, 140)
$g.DrawArc((New-Object System.Drawing.Pen($waveWhite, 3)), 10, 6, 10, 20, -70, 140)
$g.DrawArc((New-Object System.Drawing.Pen($waveCyan, 3)), 18, 9, 8, 14, -70, 140)
$bmp.Save("$spritesDir/ProyectilOndaTV.png", [System.Drawing.Imaging.ImageFormat]::Png)
Save-SpriteMeta "$spritesDir/ProyectilOndaTV.png" (New-GuidNoHyphen) "ProyectilOndaTV"
$bmp.Dispose(); $g.Dispose()

Write-Output "Todos los nuevos sprites epicos de SofaWorld generados con exito."
