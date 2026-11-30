@echo off
start "" "C:\Program Files\Unity\Hub\Editor\6000.3.29f1\Editor\Unity.exe" -force-d3d11 -projectPath "%~dp0." -executeMethod TechStoreMainUpgrade.OpenMain
