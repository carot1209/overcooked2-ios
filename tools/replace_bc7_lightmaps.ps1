param(
    [string]$AssetsDir = "C:\oc2\overcooked2-ios\unity\Assets"
)

$ErrorActionPreference = "Stop"
$files = Get-ChildItem $AssetsDir -Recurse -Filter "*.texture2D"
$replaced = 0

# 4x4 RGBA32 neutral lightmap (16 pixels * 4 bytes = 64 bytes; RGBM neutral soft light: 0x80808040 -> warm neutral, no blow-out)
$hexData = ("80808040" * 16)

foreach ($f in $files) {
    $name = [System.IO.Path]::GetFileNameWithoutExtension($f.Name)
    $yaml = @"
%YAML 1.1
%TAG !u! tag:unity3d.com,2011:
--- !u!28 &2800000
Texture2D:
  serializedVersion: 2
  m_ObjectHideFlags: 0
  m_PrefabParentObject: {fileID: 0}
  m_PrefabInternal: {fileID: 0}
  m_Name: $name
  m_ImageContentsHash:
    serializedVersion: 2
    Hash: 00000000000000000000000000000000
  m_ForcedFallbackFormat: 4
  m_DownscaleFallback: 0
  m_Width: 4
  m_Height: 4
  m_CompleteImageSize: 64
  m_TextureFormat: 4
  m_MipCount: 1
  m_IsReadable: 0
  m_AlphaIsTransparency: 0
  m_ImageCount: 1
  m_TextureDimension: 2
  m_TextureSettings:
    serializedVersion: 2
    m_FilterMode: 1
    m_Aniso: 1
    m_MipBias: 0
    m_WrapU: 1
    m_WrapV: 1
    m_WrapW: 1
  m_LightmapFormat: 6
  m_ColorSpace: 0
  image data: 64
  _typelessdata: $hexData
  m_StreamData:
    offset: 0
    size: 0
    path: 
"@
    [System.IO.File]::WriteAllText($f.FullName, $yaml)
    $replaced++
}

Write-Output "Replaced $replaced BC7 .texture2D lightmaps with iOS-compatible 4x4 RGBA32 lightmaps."
