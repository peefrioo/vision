$fx="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
$meta=Get-ChildItem "C:\Program Files (x86)\Windows Kits\10\UnionMetadata\10.*\Windows.winmd" | Sort-Object FullName | Select-Object -Last 1
New-Item outputs -ItemType Directory -Force | Out-Null
& "$fx\csc.exe" /nologo /codepage:65001 /target:winexe /out:App\Vision.exe /r:"$fx\WPF\System.Speech.dll" /r:System.Runtime.dll /r:System.Runtime.WindowsRuntime.dll /r:System.Security.dll /r:"$($meta.FullName)" Vision.cs
