# Downloads BWF official player headshots from img.bwfbadminton.com into the mod portraits folder.
# Source pattern (from bwfbadminton.com player pages):
#   https://img.bwfbadminton.com/image/upload/.../assets/players/hero/{bwfId}.png
$ErrorActionPreference = "Continue"

$outDir = Join-Path $env:LOCALAPPDATA "DropShotPureBadminton\library\dropshot-bwf-top20\portraits"
$catalogDir = Join-Path (Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)) "catalog\mods\dropshot-bwf-top20\portraits"
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
New-Item -ItemType Directory -Force -Path $catalogDir | Out-Null

$ua = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/122.0.0.0 Safari/537.36"
$headers = @{
  "User-Agent" = $ua
  "Referer" = "https://bwfbadminton.com/"
  "Accept" = "image/avif,image/webp,image/apng,image/*,*/*;q=0.8"
}

# DropShot id -> BWF numeric player id (from bwfbadminton.com/player/{id}/...)
$map = [ordered]@{
  "bwf_ms_01" = 64032   # Kunlavut Vitidsarn
  "bwf_ms_02" = 72885   # Christo Popov
  "bwf_ms_03" = 91554   # Anders Antonsen
  "bwf_ms_04" = 94151   # Victor Lai
  "bwf_ms_05" = 34810   # Chou Tien-chen
  "bwf_ms_06" = 94580   # Alex Lanier
  "bwf_ms_07" = 57945   # Shi Yuqi
  "bwf_ms_08" = 73442   # Jonatan Christie
  "bwf_ms_09" = 62063   # Kodai Naraoka
  "bwf_ms_10" = 58089   # Alwi Farhan
  "bwf_ms_11" = 68870   # Lakshya Sen
  "bwf_ms_12" = 76115   # Loh Kean Yew
  "bwf_ms_13" = 61628   # Toma Junior Popov
  "bwf_ms_14" = 86114   # Lin Chun-yi
  "bwf_ms_15" = 97174   # Koki Watanabe
  "bwf_ms_16" = 86672   # Yushi Tanaka
  "bwf_ms_17" = 95476   # Li Shifeng
  "bwf_ms_18" = 85845   # Panitchaphon Teeraratsakul
  "bwf_ms_19" = 94780   # Lee Cheuk Yiu
  "bwf_ms_20" = 60321   # Moh. Zaki Ubaidillah
  "bwf_ws_01" = 87442   # An Se-young
  "bwf_ws_02" = 96312   # Akane Yamaguchi
  "bwf_ws_03" = 61854   # Wang Zhiyi
  "bwf_ws_04" = 78778   # Chen Yufei
  "bwf_ws_05" = 35642   # Ratchanok Intanon
  "bwf_ws_06" = 73173   # P. V. Sindhu
  "bwf_ws_07" = 84062   # Pornpawee Chochuwong
  "bwf_ws_08" = 82070   # Tomoka Miyazaki
  "bwf_ws_09" = 76890   # Putri Kusuma Wardani
  "bwf_ws_10" = 96713   # Nozomi Okuhara
  "bwf_ws_11" = 92967   # Han Yue
  "bwf_ws_12" = 85302   # Line Christophersen
  "bwf_ws_13" = 70930   # Kim Ga-eun
  "bwf_ws_14" = 99069   # Sim Yu-jin
  "bwf_ws_15" = 84523   # Michelle Li
  "bwf_ws_16" = 96725   # Lin Hsiang-ti
  "bwf_ws_17" = 76079   # Riko Gunji
  "bwf_ws_18" = 68479   # Hina Akechi
  "bwf_ws_19" = 63437   # Line Kjærsfeldt
  "bwf_ws_20" = 99042   # Tanvi Sharma
}

function Get-BwfUrls([int]$bwfId) {
  # Official profile thumbs from bwfbadminton.com player pages, e.g.
  # https://img.bwfbadminton.com/image/upload/t_96_player_profile/.../assets/players/thumbnail/68870.png
  @(
    "https://img.bwfbadminton.com/image/upload/t_96_player_profile/assets/players/thumbnail/$bwfId.png",
    "https://img.bwfbadminton.com/image/upload/assets/players/thumbnail/$bwfId.png",
    "https://img.bwfbadminton.com/image/upload/t_96_player_profile/assets/players/hero/$bwfId.png",
    "https://img.bwfbadminton.com/image/upload/assets/players/hero/$bwfId.png"
  )
}

$ok = 0
$fail = 0
foreach ($id in $map.Keys) {
  $bwfId = [int]$map[$id]
  $destLib = Join-Path $outDir ($id + ".png")
  $destCat = Join-Path $catalogDir ($id + ".png")

  # Remove old wiki jpg leftovers for this id
  Get-ChildItem -Path $outDir, $catalogDir -Filter ($id + ".*") -ErrorAction SilentlyContinue |
    Where-Object { $_.Extension -match '\.(jpg|jpeg|webp|png)$' } |
    Remove-Item -Force -ErrorAction SilentlyContinue

  $saved = $false
  foreach ($url in (Get-BwfUrls $bwfId)) {
    try {
      Invoke-WebRequest -Uri $url -OutFile $destLib -Headers $headers -UseBasicParsing -TimeoutSec 40
      $size = (Get-Item $destLib).Length
      if ($size -lt 1000) { throw "File too small ($size bytes)" }
      Copy-Item $destLib $destCat -Force
      Write-Host "OK  $id  BWF:$bwfId  $size bytes"
      $saved = $true
      $ok++
      break
    }
    catch {
      # try next url variant
    }
  }

  if (-not $saved) {
    Write-Host "FAIL $id  BWF:$bwfId"
    $fail++
  }

  Start-Sleep -Milliseconds 250
}

Write-Host ""
Write-Host "Done. ok=$ok fail=$fail"
Write-Host "Portraits: $outDir"
Write-Host "Restart Pure Badminton, then reopen Player selection."
