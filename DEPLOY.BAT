@ECHO OFF

SET DISTVER=Release_1.3.1
SET BCFG=Release


SET OUTDIRBASE=..\..\Tools\DependencyMgmt
SET OUTDIR=%OUTDIRBASE%\%DISTVER%

IF NOT EXIST "%OUTDIR%" MKDIR "%OUTDIR%"


SET SRCDIR=UserInterface.WinApp\bin\%BCFG%

XCOPY /DYS %SRCDIR%\*.dll %OUTDIR%\.
XCOPY /DYS %SRCDIR%\SharpSvn.xml %OUTDIR%\.
XCOPY /DYS %SRCDIR%\Layers.xml %OUTDIR%\.
XCOPY /DYS %SRCDIR%\*.UIApp.exe %OUTDIR%\.
XCOPY /DYS %SRCDIR%\*.UIApp.exe.config %OUTDIR%\.


SET SRCDIR=UserInterface.ConsoleApp\bin\%BCFG%

XCOPY /DYS %SRCDIR%\*.dll %OUTDIR%\.
XCOPY /DYS %SRCDIR%\*.App.exe %OUTDIR%\.
XCOPY /DYS %SRCDIR%\*.App.exe.config %OUTDIR%\.


REM PAUSE