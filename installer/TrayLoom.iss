#define AppVersion GetVersionNumbersString("..\dist\TrayLoom\TrayLoom.exe")
[Setup]
AppId={{36F3F05D-6C3B-4B5F-9B9D-4288ED04F68B}
AppName=TrayLoom
AppVersion={#AppVersion}
VersionInfoVersion={#AppVersion}
AppPublisher=Beonyst
AppPublisherURL=https://github.com/Beonyst/TrayLoom
AppSupportURL=https://github.com/Beonyst/TrayLoom/issues
AppUpdatesURL=https://github.com/Beonyst/TrayLoom/releases/latest
DefaultDirName={localappdata}\Programs\TrayLoom
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.22000
WizardStyle=modern
DisableProgramGroupPage=yes
AllowNoIcons=yes
UninstallDisplayIcon={app}\TrayLoom.exe
SetupIconFile=..\App\loom.ico
OutputDir=..\dist
OutputBaseFilename=TrayLoom-Setup-x64
Compression=lzma2/fast
SolidCompression=yes
CloseApplications=yes
RestartApplications=no
SetupLogging=yes
UsePreviousTasks=no

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"; InfoBeforeFile: "Privacy.en.txt"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"; InfoBeforeFile: "Privacy.ru.txt"

[CustomMessages]
english.StartAtLogin=Start TrayLoom in the notification area when I sign in to Windows
russian.StartAtLogin=Запускать TrayLoom в трее при входе в Windows

[Tasks]
Name: "autostart"; Description: "{cm:StartAtLogin}"; Check: DefaultStartAtLogin
Name: "autostart"; Description: "{cm:StartAtLogin}"; Flags: unchecked; Check: not DefaultStartAtLogin
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; Flags: unchecked

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "TrayLoom"; ValueData: """{app}\TrayLoom.exe"" --quiet"; Tasks: autostart

[Files]
Source: "..\dist\TrayLoom\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{userprograms}\TrayLoom"; Filename: "{app}\TrayLoom.exe"
Name: "{userdesktop}\TrayLoom"; Filename: "{app}\TrayLoom.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\TrayLoom.exe"; Description: "{cm:LaunchProgram,TrayLoom}"; Flags: nowait postinstall skipifsilent

[Code]
const
  RunKey = 'Software\Microsoft\Windows\CurrentVersion\Run';

function DefaultStartAtLogin: Boolean;
begin
  { Read the current app preference rather than a stale wizard selection. }
  Result := (GetPreviousData('LoginTask', '') = '') or
    RegValueExists(HKCU, RunKey, 'TrayLoom');
end;

procedure RegisterPreviousData(PreviousDataKey: Integer);
begin
  SetPreviousData(PreviousDataKey, 'LoginTask', '1');
end;

procedure RemoveOwnStartup;
var
  Command: String;
begin
  if RegQueryStringValue(HKCU, RunKey, 'TrayLoom', Command) then
    if CompareText(Command, '"' + ExpandConstant('{app}\TrayLoom.exe') + '" --quiet') = 0 then
      RegDeleteValue(HKCU, RunKey, 'TrayLoom');
end;

procedure CurStepChanged(Step: TSetupStep);
begin
  if (Step = ssPostInstall) and not WizardIsTaskSelected('autostart') then
    RemoveOwnStartup;
end;

procedure CurUninstallStepChanged(Step: TUninstallStep);
begin
  if Step = usPostUninstall then RemoveOwnStartup;
end;
