@echo off
setlocal
pushd "%~dp0" || exit /b 1
if not exist "..\out" mkdir "..\out"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /optimize+ /target:winexe /platform:x64 /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.IO.Compression.dll /resource:layout.gz,layout.gz /resource:priority.bin,priority.bin /resource:patch.gz,patch.gz /resource:npc.gz,npc.gz /out:..\out\PSO-XBOX-KR-v0.94.exe Patcher.cs Engine.cs Direct.cs DashboardIcon.cs DataPriority.cs NpcMaps.cs
set "result=%errorlevel%"
popd
exit /b %result%
