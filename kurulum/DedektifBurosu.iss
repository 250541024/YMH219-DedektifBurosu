; Kurulum dosyasını Inno Setup 6 ile üretir. Önce program yayımlanır:
;   dotnet publish src/DedektifBurosu.UI -c Release -r win-x64 --self-contained true -p:SatelliteResourceLanguages=tr -o yayin
; Sonra: ISCC.exe kurulum\DedektifBurosu.iss

#define Ad "Dedektif Bürosu Vaka Otomasyonu"
#ifndef Yayin
  #define Yayin "..\yayin"
#endif

[Setup]
AppId={{6B0E3B52-6C0B-4C52-9E0D-7D25F0A1B219}
AppName={#Ad}
AppVersion=1.0
AppPublisher=Berkay Tatar
DefaultDirName={autopf}\DedektifBurosu
DefaultGroupName={#Ad}
DisableProgramGroupPage=yes
DisableWelcomePage=no
; Yönetici izni istemez; program yalnızca bu kullanıcıya kurulur.
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
OutputDir=..\yayin-kurulum
OutputBaseFilename=DedektifBurosu-Setup
SetupIconFile=..\src\DedektifBurosu.UI\DedektifBurosu.ico
UninstallDisplayIcon={app}\DedektifBurosu.UI.exe
WizardStyle=modern
Compression=lzma2
SolidCompression=yes

[Languages]
Name: "tr"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "{#Yayin}\*"; DestDir: "{app}"; Excludes: "*.pdb"; Flags: ignoreversion recursesubdirs

[Icons]
Name: "{group}\{#Ad}"; Filename: "{app}\DedektifBurosu.UI.exe"
Name: "{autodesktop}\{#Ad}"; Filename: "{app}\DedektifBurosu.UI.exe"; Tasks: masaustu

[Run]
Filename: "{app}\DedektifBurosu.UI.exe"; Description: "{cm:LaunchProgram,{#Ad}}"; Flags: nowait postinstall skipifsilent
