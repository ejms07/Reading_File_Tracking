#ifndef Arch
  #define Arch "x64"
#endif
#ifndef AppVersion
  #define AppVersion "2.2.0"
#endif
#define AppName "Reading File Tracker"
#define Publisher "Ernesto J. Martinez-Santiago"
#define ExeName "Reading_File_Tracking.exe"
#define Src "publish\win-" + Arch

[Setup]
AppId={{3F7C2B1E-6D84-4A9B-B5E0-71C4D2A8F6E3}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#Publisher}
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
AllowNoIcons=yes
LicenseFile=LICENSE.txt
SetupIconFile=ArmyAviationTracker_v2.ico
UninstallDisplayIcon={app}\{#ExeName}
OutputDir=installers
OutputBaseFilename=Reading_File_Tracker_v{#AppVersion}_win-{#Arch}_Setup
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
#if Arch == "arm64"
ArchitecturesAllowed=arm64
ArchitecturesInstallIn64BitMode=arm64
#else
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
#endif

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#Src}\{#ExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Src}\Reading_File_Tracker_User_Guide.html"; DestDir: "{app}"; Flags: ignoreversion

[Dirs]
Name: "{app}"; Permissions: users-modify

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#ExeName}"
Name: "{group}\User Guide"; Filename: "{app}\Reading_File_Tracker_User_Guide.html"
Name: "{group}\{cm:UninstallProgram,{#AppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#ExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#ExeName}"; Description: "{cm:LaunchProgram,{#AppName}}"; Flags: nowait postinstall skipifsilent
