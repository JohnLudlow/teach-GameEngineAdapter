$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
Add-Type @'
using System;
using System.Runtime.InteropServices;
public static class SmokeWindow {
 [StructLayout(LayoutKind.Sequential)] public struct Rect { public int Left, Top, Right, Bottom; }
 [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out Rect r);
 [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern IntPtr FindWindow(string c, string title);
 [DllImport("user32.dll")] public static extern bool MoveWindow(IntPtr h, int x, int y, int w, int height, bool repaint);
 [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
 public delegate bool Callback(IntPtr h, IntPtr p);
 [DllImport("user32.dll")] public static extern bool EnumWindows(Callback c, IntPtr p);
 [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, System.Text.StringBuilder s, int n);
 public static IntPtr Scene() {
  IntPtr found = IntPtr.Zero;
  EnumWindows((h,p) => { var s = new System.Text.StringBuilder(1024); GetWindowText(h,s,1024); if(s.ToString().StartsWith("Stride net10 smoke - DTO cube")) found=h; return true; }, IntPtr.Zero);
  return found;
 }
}
'@
$null = [SmokeWindow]::SetProcessDPIAware()
$exe = Join-Path $PSScriptRoot 'bin/Release/net10.0/win-x64/StrideSmoke.exe'
$p = Start-Process $exe -ArgumentList '--interactive' -WorkingDirectory (Split-Path $exe) -PassThru
try {
 Start-Sleep -Seconds 15
 $p.Refresh()
 $handle = [SmokeWindow]::Scene()
 if ($p.HasExited -or $handle -eq 0) { throw 'Smoke has no live scene window' }
 $null = [SmokeWindow]::MoveWindow($handle, 50, 50, 900, 600, $true)
 Start-Sleep -Seconds 3
 $rect = New-Object SmokeWindow+Rect
 if (-not [SmokeWindow]::GetWindowRect($handle, [ref]$rect)) { throw 'GetWindowRect failed' }
 $bitmap = New-Object System.Drawing.Bitmap(($rect.Right-$rect.Left), ($rect.Bottom-$rect.Top))
 $graphics = [System.Drawing.Graphics]::FromImage($bitmap)
 try {
  $graphics.CopyFromScreen($rect.Left, $rect.Top, 0, 0, $bitmap.Size)
  $bitmap.Save((Join-Path $PSScriptRoot 'scene.png'), [System.Drawing.Imaging.ImageFormat]::Png)
 } finally { $graphics.Dispose(); $bitmap.Dispose() }
 Write-Output "Captured owned window PID=$($p.Id) to scene.png"
} finally {
 if (-not $p.HasExited) { $null = $p.CloseMainWindow(); if (-not $p.WaitForExit(5000)) { $p.Kill() } }
}
