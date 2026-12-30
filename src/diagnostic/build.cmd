@echo off
setlocal
pushd "%~dp0" || exit /b 1
if not exist "..\..\out" mkdir "..\..\out"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ /target:winexe /platform:x64 /r:System.Drawing.dll /r:System.Windows.Forms.dll /codepage:65001 /resource:refs.txt,refs.txt /out:..\..\out\PSO-TDATA-Check.exe Check.cs
set "result=%errorlevel%"
popd
exit /b %result%
