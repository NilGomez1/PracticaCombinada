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

# 1. BloqueSorpresa_Activo.png (32x32)
$bmp = New-Object System.Drawing.Bitmap 32, 32
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(0,0,0,0))
$goldBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 245, 185, 40))
$borderBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 180, 115, 15))
$whiteBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 255, 255, 255))
$rivetBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 140, 90, 10))

$g.FillRectangle($borderBrush, 2, 2, 28, 28)
$g.FillRectangle($goldBrush, 4, 4, 24, 24)
# Rivets
$g.FillRectangle($rivetBrush, 5, 5, 2, 2)
$g.FillRectangle($rivetBrush, 25, 5, 2, 2)
$g.FillRectangle($rivetBrush, 5, 25, 2, 2)
$g.FillRectangle($rivetBrush, 25, 25, 2, 2)
# Question mark
$g.FillRectangle($whiteBrush, 11, 8, 10, 3)
$g.FillRectangle($whiteBrush, 18, 11, 3, 4)
$g.FillRectangle($whiteBrush, 14, 15, 4, 3)
$g.FillRectangle($whiteBrush, 14, 18, 4, 3)
$g.FillRectangle($whiteBrush, 14, 23, 4, 3)
$bmp.Save("$spritesDir/BloqueSorpresa_Activo.png", [System.Drawing.Imaging.ImageFormat]::Png)
Save-SpriteMeta "$spritesDir/BloqueSorpresa_Activo.png" (New-GuidNoHyphen) "BloqueSorpresa_Activo"
$bmp.Dispose(); $g.Dispose()

# 2. BloqueSorpresa_Usado.png (32x32)
$bmp = New-Object System.Drawing.Bitmap 32, 32
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(0,0,0,0))
$grayBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 105, 95, 90))
$grayDarkBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 60, 55, 50))
$grayInnerBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 80, 72, 68))
$g.FillRectangle($grayDarkBrush, 2, 2, 28, 28)
$g.FillRectangle($grayBrush, 4, 4, 24, 24)
$g.FillRectangle($grayDarkBrush, 5, 5, 2, 2)
$g.FillRectangle($grayDarkBrush, 25, 5, 2, 2)
$g.FillRectangle($grayDarkBrush, 5, 25, 2, 2)
$g.FillRectangle($grayDarkBrush, 25, 25, 2, 2)
$g.FillRectangle($grayInnerBrush, 10, 10, 12, 12)
$bmp.Save("$spritesDir/BloqueSorpresa_Usado.png", [System.Drawing.Imaging.ImageFormat]::Png)
Save-SpriteMeta "$spritesDir/BloqueSorpresa_Usado.png" (New-GuidNoHyphen) "BloqueSorpresa_Usado"
$bmp.Dispose(); $g.Dispose()

# 3. PelusaSaltarina.png (32x32)
$bmp = New-Object System.Drawing.Bitmap 32, 32
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(0,0,0,0))
$dustBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 110, 125, 160))
$dustLuzBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 150, 170, 205))
$blackBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 25, 30, 45))
$blushBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 220, 110, 140))
$g.FillEllipse($dustBrush, 4, 5, 24, 23)
$g.FillEllipse($dustLuzBrush, 7, 6, 18, 12)
# Eyes
$g.FillEllipse($whiteBrush, 8, 10, 7, 8)
$g.FillEllipse($whiteBrush, 17, 10, 7, 8)
$g.FillEllipse($blackBrush, 11, 12, 4, 5)
$g.FillEllipse($blackBrush, 18, 12, 4, 5)
$g.FillRectangle($whiteBrush, 12, 13, 2, 2)
$g.FillRectangle($whiteBrush, 19, 13, 2, 2)
# Cheeks & feet
$g.FillRectangle($blushBrush, 6, 17, 4, 2)
$g.FillRectangle($blushBrush, 22, 17, 4, 2)
$g.FillRectangle($dustBrush, 9, 26, 4, 4)
$g.FillRectangle($dustBrush, 19, 26, 4, 4)
$bmp.Save("$spritesDir/PelusaSaltarina.png", [System.Drawing.Imaging.ImageFormat]::Png)
Save-SpriteMeta "$spritesDir/PelusaSaltarina.png" (New-GuidNoHyphen) "PelusaSaltarina"
$bmp.Dispose(); $g.Dispose()

# 4. MigaDuraEnemigo.png (32x32)
$bmp = New-Object System.Drawing.Bitmap 32, 32
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(0,0,0,0))
$crumbBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 220, 160, 80))
$crustBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 170, 105, 40))
$chipBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 90, 45, 20))
$redEyeBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 235, 40, 40))
$points = [System.Drawing.Point[]]@(
    (New-Object System.Drawing.Point 16, 3),
    (New-Object System.Drawing.Point 28, 10),
    (New-Object System.Drawing.Point 26, 23),
    (New-Object System.Drawing.Point 18, 29),
    (New-Object System.Drawing.Point 6, 26),
    (New-Object System.Drawing.Point 3, 13)
)
$g.FillPolygon($crustBrush, $points)
$g.FillEllipse($crumbBrush, 6, 6, 20, 18)
$g.FillRectangle($chipBrush, 9, 10, 3, 3)
$g.FillRectangle($chipBrush, 20, 18, 4, 3)
$g.FillRectangle($chipBrush, 14, 22, 3, 2)
# Angry eyes
$g.FillRectangle($redEyeBrush, 9, 12, 5, 4)
$g.FillRectangle($redEyeBrush, 18, 12, 5, 4)
$g.FillRectangle($whiteBrush, 11, 13, 2, 2)
$g.FillRectangle($whiteBrush, 20, 13, 2, 2)
$bmp.Save("$spritesDir/MigaDuraEnemigo.png", [System.Drawing.Imaging.ImageFormat]::Png)
Save-SpriteMeta "$spritesDir/MigaDuraEnemigo.png" (New-GuidNoHyphen) "MigaDuraEnemigo"
$bmp.Dispose(); $g.Dispose()

# 5. ChapaRodante.png (32x32)
$bmp = New-Object System.Drawing.Bitmap 32, 32
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(0,0,0,0))
$metalBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 210, 215, 230))
$metalDark = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 130, 140, 155))
$capRed = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 215, 45, 50))
$capDarkRed = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 150, 25, 30))
$g.FillEllipse($metalDark, 2, 2, 28, 28)
$g.FillEllipse($metalBrush, 4, 4, 24, 24)
$g.FillEllipse($capDarkRed, 6, 6, 20, 20)
$g.FillEllipse($capRed, 7, 7, 18, 18)
$g.FillEllipse($whiteBrush, 13, 13, 6, 6)
$g.FillRectangle($whiteBrush, 15, 8, 2, 16)
$g.FillRectangle($whiteBrush, 8, 15, 16, 2)
$bmp.Save("$spritesDir/ChapaRodante.png", [System.Drawing.Imaging.ImageFormat]::Png)
Save-SpriteMeta "$spritesDir/ChapaRodante.png" (New-GuidNoHyphen) "ChapaRodante"
$bmp.Dispose(); $g.Dispose()

# 6. AgujaSofa.png (24x48)
$bmp = New-Object System.Drawing.Bitmap 24, 48
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(0,0,0,0))
$steelBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 205, 215, 230))
$steelDark = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 115, 125, 140))
$threadBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 230, 50, 65))
$needlePts = [System.Drawing.Point[]]@(
    (New-Object System.Drawing.Point 12, 1),
    (New-Object System.Drawing.Point 14, 38),
    (New-Object System.Drawing.Point 10, 38)
)
$g.FillPolygon($steelBrush, $needlePts)
$g.FillRectangle($whiteBrush, 11, 2, 2, 30)
$g.FillEllipse($steelDark, 9, 36, 6, 8)
$g.FillEllipse($steelBrush, 10, 37, 4, 6)
# Eyelet
$g.FillRectangle($blackBrush, 11, 38, 2, 4)
# Red thread
$g.FillRectangle($threadBrush, 11, 39, 2, 2)
$g.FillRectangle($threadBrush, 8, 41, 4, 2)
$g.FillRectangle($threadBrush, 6, 43, 3, 2)
$g.FillRectangle($threadBrush, 4, 45, 3, 3)
$bmp.Save("$spritesDir/AgujaSofa.png", [System.Drawing.Imaging.ImageFormat]::Png)
Save-SpriteMeta "$spritesDir/AgujaSofa.png" (New-GuidNoHyphen) "AgujaSofa"
$bmp.Dispose(); $g.Dispose()

# 7. CojinInestable.png (48x24)
$bmp = New-Object System.Drawing.Bitmap 48, 24
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(0,0,0,0))
$cushionWarn = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 200, 165, 100))
$cushionBorder = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 140, 115, 70))
$tearBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 70, 50, 30))
$threadLight = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 245, 230, 180))
$g.FillRectangle($cushionBorder, 2, 2, 44, 20)
$g.FillRectangle($cushionWarn, 4, 4, 40, 16)
# Torn zigzag line
for ($y = 4; $y -le 19; $y += 2) {
    $xOff = [Math]::Sin($y * 1.5) * 4
    $g.FillRectangle($tearBrush, [int](24 + $xOff), $y, 3, 2)
    $g.FillRectangle($threadLight, [int](25 + $xOff), $y, 1, 1)
}
$bmp.Save("$spritesDir/CojinInestable.png", [System.Drawing.Imaging.ImageFormat]::Png)
Save-SpriteMeta "$spritesDir/CojinInestable.png" (New-GuidNoHyphen) "CojinInestable"
$bmp.Dispose(); $g.Dispose()

# 8. CojinAplastador.png (48x48)
$bmp = New-Object System.Drawing.Bitmap 48, 48
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(0,0,0,0))
$crushVelvet = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 125, 40, 55))
$crushDark = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 70, 20, 30))
$hazardYellow = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 245, 200, 30))
$hazardBlack = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 40, 30, 30))
$g.FillRectangle($crushDark, 2, 2, 44, 44)
$g.FillRectangle($crushVelvet, 4, 4, 40, 34)
# Tufted buttons
$g.FillEllipse($crushDark, 12, 12, 6, 6)
$g.FillEllipse($crushDark, 30, 12, 6, 6)
$g.FillEllipse($crushDark, 21, 24, 6, 6)
# Hazard bottom stripe
for ($x = 4; $x -lt 44; $x += 4) {
    $brush = if ((($x / 4) % 2) -eq 0) { $hazardYellow } else { $hazardBlack }
    $g.FillRectangle($brush, $x, 38, 4, 6)
}
$bmp.Save("$spritesDir/CojinAplastador.png", [System.Drawing.Imaging.ImageFormat]::Png)
Save-SpriteMeta "$spritesDir/CojinAplastador.png" (New-GuidNoHyphen) "CojinAplastador"
$bmp.Dispose(); $g.Dispose()

# 9. CheckpointSofa.png (32x48)
$bmp = New-Object System.Drawing.Bitmap 32, 48
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(0,0,0,0))
$poleBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 90, 100, 115))
$baseBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 140, 65, 80))
$cyanLed = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 60, 240, 170))
$g.FillRectangle($baseBrush, 6, 38, 20, 8)
$g.FillRectangle($poleBrush, 14, 16, 4, 22)
$g.FillEllipse($cyanLed, 8, 4, 16, 16)
$g.FillEllipse($whiteBrush, 13, 8, 6, 6)
$bmp.Save("$spritesDir/CheckpointSofa.png", [System.Drawing.Imaging.ImageFormat]::Png)
Save-SpriteMeta "$spritesDir/CheckpointSofa.png" (New-GuidNoHyphen) "CheckpointSofa"
$bmp.Dispose(); $g.Dispose()

Write-Output "Todos los sprites de SofaWorld generados con éxito."
