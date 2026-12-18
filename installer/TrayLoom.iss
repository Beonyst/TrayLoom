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

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"; InfoBeforeFile: "Privacy.en.txt"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"; InfoBeforeFile: "Privacy.ru.txt"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; Flags: unchecked

[Files]
Source: "..\dist\TrayLoom\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{userprograms}\TrayLoom"; Filename: "{app}\TrayLoom.exe"
Name: "{userdesktop}\TrayLoom"; Filename: "{app}\TrayLoom.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\TrayLoom.exe"; Description: "{cm:LaunchProgram,TrayLoom}"; Flags: nowait postinstall skipifsilent

[Code]
procedure CurUninstallStepChanged(Step: TUninstallStep);
var
  Command: String;
  Key: String;
begin
  if Step <> usPostUninstall then Exit;
  Key := 'Software\Microsoft\Windows\CurrentVersion\Run';
  if RegQueryStringValue(HKCU, Key, 'TrayLoom', Command) then
    if CompareText(Command, '"' + ExpandConstant('{app}\TrayLoom.exe') + '" --quiet') = 0 then
      RegDeleteValue(HKCU, Key, 'TrayLoom');
end;
