@echo off
setlocal
set "game=%~dp0builds\windows\Summoners-Legend"
if not exist "%game%.exe" goto missing
if not exist "%game%.pck" goto missing
if not exist "%~dp0builds\windows\data_ScrollsAndSlots.M0_windows_x86_64\ScrollsAndSlots.M0.dll" goto missing
start "" /D "%~dp0builds\windows" "%game%.exe" %*
if not errorlevel 1 exit /b 0
echo Could not launch Summoner's Legend.
goto failed

:missing
echo The Windows build is incomplete. Follow the build steps in README.md.
:failed
pause
exit /b 1
