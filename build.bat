@echo off
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
"%CSC%" /target:winexe /win32icon:Spam.ico /out:Spam.exe /reference:"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Windows.Forms.dll" /reference:"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\System.Drawing.dll" Spam.cs
echo.
if %ERRORLEVEL%==0 (echo Derleme tamam: Spam.exe) else (echo Derleme BASARISIZ)
pause
