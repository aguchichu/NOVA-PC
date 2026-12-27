; NOVA PC installer definition for Inno Setup 6
#define AppName "NOVA PC"
#define AppVersion "0.1.0"
#define AppPublisher "NOVA PC"
#define PublishDir "..\publish\"

[Setup]
AppId={{D6B8A7A1-3B4C-4D1D-9F8E-0A9B4C3D2E10}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={autopf}\NOVA PC
DefaultGroupName=NOVA PC
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
OutputDir=..\dist
OutputBaseFilename=NOVA-PC-Setup
SetupIconFile=
UninstallDisplayIcon={app}\NOVA.exe
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
DisableProgramGroupPage=yes

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Crear acceso directo en el escritorio"; GroupDescription: "Accesos directos:"; Flags: unchecked

[Files]
Source: "{#PublishDir}*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\NOVA PC"; Filename: "{app}\NOVA.exe"
Name: "{autodesktop}\NOVA PC"; Filename: "{app}\NOVA.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\NOVA.exe"; Description: "Iniciar NOVA PC"; Flags: postinstall nowait skipifsilent
