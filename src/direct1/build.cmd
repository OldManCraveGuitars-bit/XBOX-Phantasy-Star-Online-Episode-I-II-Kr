@echo off
setlocal
pushd "%~dp0" || exit /b 1
if not exist "..\..\out" mkdir "..\..\out"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ /target:winexe /platform:x64 /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /resource:..\patch.gz,patch.gz /resource:layout.gz,layout.gz /out:..\..\out\PSO-XBOX-KR-v0.93-Direct1.exe ..\Engine.cs Direct.cs Window.cs
set "result=%errorlevel%"
popd
exit /b %result%
