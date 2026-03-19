@echo off
REM ===================================================
REM Cleanup Script - Don dep Project Artifacts
REM ===================================================
REM Xoa cac file build khong can thiet
REM Giu lai source code va publish output

setlocal enabledelayedexpansion
color 0A
title Cleanup Tool - Don dep Project

echo.
echo ===================================================
echo DON DEP PROJECT ARTIFACTS
echo ===================================================
echo.
echo Dang kiem tra va xoa cac folder khong can thiet...
echo.

REM Dem so folder da xoa
set count=0

REM ===== XOA BIN\DEBUG =====
if exist "bin\Debug" (
    echo [DELETING] bin\Debug
    rmdir /s /q "bin\Debug" 2>nul
    if !errorlevel! equ 0 (
        echo          [SUCCESS]
        set /a count+=1
    ) else (
        echo          [ERROR - Skip]
    )
)
echo.

REM ===== XOA OBJ =====
if exist "obj" (
    echo [DELETING] obj
    rmdir /s /q "obj" 2>nul
    if !errorlevel! equ 0 (
        echo          [SUCCESS]
        set /a count+=1
    ) else (
        echo          [ERROR - Skip]
    )
)
echo.

REM ===== XOA .VS CACHE =====
if exist ".vs" (
    echo [DELETING] .vs (Visual Studio cache)
    rmdir /s /q ".vs" 2>nul
    if !errorlevel! equ 0 (
        echo          [SUCCESS]
        set /a count+=1
    ) else (
        echo          [ERROR - Skip]
    )
)
echo.

REM ===== XOA *.USER FILES =====
if exist "*.user" (
    echo [DELETING] *.user files
    for /f %%f in ('dir /b *.user 2^>nul') do (
        del "%%f" 2>nul
        echo          [DELETE] %%f
        set /a count+=1
    )
)
echo.

REM ===== XOA BIN\RELEASE\DEBUG (neu co) =====
if exist "bin\Release\net8.0-windows\debug" (
    echo [DELETING] bin\Release\net8.0-windows\debug
    rmdir /s /q "bin\Release\net8.0-windows\debug" 2>nul
    if !errorlevel! equ 0 (
        echo          [SUCCESS]
        set /a count+=1
    )
)
echo.

REM ===== GIAM THUOC =====
echo ===================================================
echo CLEANUP HOAN TAT
echo ===================================================
echo.
echo [INFO] Tong items da xoa: %count%
echo.
echo [GIỮ LẠI] Source Code:
echo          - Form1.cs
echo          - Form1.Designer.cs
echo          - Form1.resx
echo          - Program.cs
echo          - app.manifest
echo.
echo [GIỮ LẠI] Project Files:
echo          - frmboottosafemode.csproj
echo          - frmboottosafemode.sln
echo.
echo [GIỮ LẠI] Publish Output:
echo          - bin\Release\net8.0-windows\publish\frmboottosafemode.exe (173MB)
echo.
echo [DOCUMENTATION]:
echo          - README.md
echo          - cleanup.bat
echo.
echo ===================================================
echo Dung luong da giam trang thom!
echo ===================================================
echo.
pause
