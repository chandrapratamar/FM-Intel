#ifndef Payload
  #error Pass the staged release directory as /DPayload=...
#endif
#ifndef ReleaseOutput
  #error Pass the output directory as /DReleaseOutput=...
#endif

[Setup]
AppId={{BD7902CD-3A8A-46A2-A529-10DD0155EAA6}
AppName=FM Intel
AppVersion=0.3.0
DefaultDirName={autopf32}\Steam\steamapps\common\Football Manager 27
DirExistsWarning=no
DisableDirPage=no
DisableProgramGroupPage=yes
UsePreviousAppDir=yes
UninstallFilesDir={app}\BepInEx\FMIntel\Uninstall
UninstallDisplayName=FM Intel
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
CloseApplications=no
RestartApplications=no
OutputDir={#ReleaseOutput}
OutputBaseFilename=FM-Intel-0.3.0-Windows-x64-Setup
Compression=lzma2/fast
SolidCompression=yes
SetupLogging=yes

[Files]
Source: "{#Payload}\BepInEx\FMIntel\*"; DestDir: "{app}\BepInEx\FMIntel"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "{#Payload}\BepInEx\plugins\FMIntel.WebViewProbe\*"; DestDir: "{app}\BepInEx\plugins\FMIntel.WebViewProbe"; Flags: ignoreversion
Source: "{#Payload}\BepInEx\plugins\MCPFM\FootballManager.Plugin.dll"; DestDir: "{app}\BepInEx\plugins\MCPFM"; Flags: ignoreversion; Check: InstallBridge

[UninstallDelete]
Type: files; Name: "{app}\BepInEx\FMIntel\managed-bridge.txt"

[Code]
const
  RuntimeKey = 'SOFTWARE\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}';
var
  OwnsBridge: Boolean;

function HasWebView2: Boolean;
var
  Version: String;
begin
  Result := (RegQueryStringValue(HKLM32, RuntimeKey, 'pv', Version) and
            (Version <> '') and (Version <> '0.0.0.0')) or
            (RegQueryStringValue(HKCU32, RuntimeKey, 'pv', Version) and
            (Version <> '') and (Version <> '0.0.0.0'));
end;

function GameRunning: Boolean;
var
  Locator, Service, Processes: Variant;
begin
  Result := False;
  try
    Locator := CreateOleObject('WbemScripting.SWbemLocator');
    Service := Locator.ConnectServer('.', 'root\CIMV2');
    Processes := Service.ExecQuery('SELECT ProcessId FROM Win32_Process WHERE Name = ''fm.exe''');
    Result := Processes.Count > 0;
  except
    Log('Could not query running FM27 processes.');
  end;
end;

function NextButtonClick(CurPageID: Integer): Boolean;
var
  Folder: String;
  ErrorCode: Integer;
begin
  Result := True;
  if CurPageID <> wpSelectDir then
    Exit;
  Folder := AddBackslash(WizardDirValue);
  if not FileExists(Folder + 'fm.exe') then begin
    MsgBox('Select the Football Manager 27 folder that contains fm.exe.', mbError, MB_OK);
    Result := False;
  end else if not FileExists(Folder + 'BepInEx\core\BepInEx.Unity.IL2CPP.dll') then begin
    if MsgBox('Install BepInEx 6 for Windows x64 IL2CPP in this game folder first. Open the tested BepInEx release?', mbInformation, MB_YESNO) = IDYES then
      ShellExec('open', 'https://builds.bepinex.dev/projects/bepinex_be/791', '', '', SW_SHOWNORMAL, ewNoWait, ErrorCode);
    Result := False;
  end else if not HasWebView2 then begin
    if MsgBox('FM Intel needs Microsoft Edge WebView2 Evergreen Runtime. Open Microsoft''s download page?', mbInformation, MB_YESNO) = IDYES then
      ShellExec('open', 'https://developer.microsoft.com/microsoft-edge/webview2/#download-section', '', '', SW_SHOWNORMAL, ewNoWait, ErrorCode);
    Result := False;
  end;
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  GameDir: String;
begin
  Result := '';
  GameDir := ExpandConstant('{app}');
  if not FileExists(GameDir + '\fm.exe') then begin
    Result := 'Select the Football Manager 27 folder that contains fm.exe.';
    Exit;
  end;
  if not FileExists(GameDir + '\BepInEx\core\BepInEx.Unity.IL2CPP.dll') then begin
    Result := 'Install BepInEx 6 for Windows x64 IL2CPP before installing FM Intel.';
    Exit;
  end;
  if not HasWebView2 then begin
    Result := 'Install Microsoft Edge WebView2 Evergreen Runtime before installing FM Intel.';
    Exit;
  end;
  if GameRunning then begin
    Result := 'Close Football Manager 27 before installing or updating FM Intel.';
    Exit;
  end;
  OwnsBridge := FileExists(GameDir + '\BepInEx\FMIntel\managed-bridge.txt') or
    not FileExists(GameDir + '\BepInEx\plugins\MCPFM\FootballManager.Plugin.dll');
end;

function InstallBridge: Boolean;
begin
  Result := OwnsBridge;
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if (CurStep = ssPostInstall) and OwnsBridge then
    SaveStringToFile(ExpandConstant('{app}\BepInEx\FMIntel\managed-bridge.txt'), 'Managed by FM Intel Setup', False);
end;

function InitializeUninstall: Boolean;
begin
  Result := not GameRunning;
  if not Result then
    MsgBox('Close Football Manager 27 before uninstalling FM Intel.', mbError, MB_OK);
end;
