#define AppName "Tech Store Simulator"
#define AppVersion "1.0.0"
#define AppPublisher "Group 3"
#define AppExeName "TechStoreSimulator.exe"

[Setup]
AppId={{B0D7B8C4-9072-41C7-8D65-071C85A96043}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={autopf}\Tech Store Simulator
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
OutputDir=Build\Installer
OutputBaseFilename=TechStoreSimulator-Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesInstallIn64BitMode=x64
UninstallDisplayIcon={app}\{#AppExeName}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"

[Files]
Source: "TechStoreSimulator-Windows-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExeName}"; WorkingDir: "{app}"
Name: "{autodesktop}\TechStoreSimulator - Unity icon"; Filename: "{userdesktop}\TechStoreSimulator.bat"; WorkingDir: "{app}"; IconFilename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExeName}"; Description: "Launch {#AppName}"; Flags: postinstall nowait skipifsilent

[Code]
procedure CurStepChanged(CurStep: TSetupStep);
var
  LauncherPath, LauncherContents: string;
begin
  if CurStep = ssPostInstall then
  begin
    LauncherPath := ExpandConstant('{userdesktop}\TechStoreSimulator.bat');
    LauncherContents := '@echo off' + #13#10 +
      'start "" /D "' + ExpandConstant('{app}') + '" "' +
      ExpandConstant('{app}\{#AppExeName}') + '"' + #13#10;
    if not SaveStringToFile(LauncherPath, LauncherContents, False) then
      MsgBox('Could not create TechStoreSimulator.bat on the desktop.', mbError, MB_OK);
  end;
end;

