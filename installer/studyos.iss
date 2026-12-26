; ============================================================
; Study OS — Inno Setup 6 kurulum betiği
; Kullanıcıya özel kurulum (admin yetkisi gerekmez).
; Derleme:  iscc installer\studyos.iss
; Çıktı:    dist\StudyOS-Setup-<sürüm>.exe
; ============================================================

#define MyAppName "Study OS"
#define MyAppVersion "0.9.0"
#define MyAppPublisher "Study OS"
#define MyAppURL "https://github.com/SavasYt01/Study-OS"
#define MyAppExeName "StudyOS.exe"

[Setup]
AppId={{A7E5C3D1-9B42-4F8E-B61D-0C5E8A2F7D94}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}/issues
DefaultDirName={localappdata}\Programs\StudyOS
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=..\dist
OutputBaseFilename=StudyOS-Setup-{#MyAppVersion}
SetupIconFile=..\src\StudyOS.App\Assets\StudyOS.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}
Compression=lzma2/max
SolidCompression=yes
LZMANumBlockThreads=4
WizardStyle=modern
VersionInfoVersion={#MyAppVersion}.0
VersionInfoProductVersion={#MyAppVersion}.0
VersionInfoProductName={#MyAppName}
VersionInfoProductTextVersion={#MyAppVersion}
VersionInfoCompany={#MyAppPublisher}
VersionInfoDescription={#MyAppName} Kurulum Programı
LicenseFile=..\LICENSE
ShowLanguageDialog=auto
SetupLogging=yes

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "Masaüstü kısayolu oluştur"; GroupDescription: "Ek kısayollar:"; Flags: unchecked

[Files]
; Self-contained tek dosya yayın; native kitaplıklar exe içinde paketlenir.
Source: "..\publish\StudyOS\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{#MyAppName} Kaldır"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{#MyAppName} uygulamasını şimdi başlat"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; Kurulum artıkları (varsa) temizlenir; kullanıcı verileri KORUNUR:
; %LOCALAPPDATA%\StudyOS altındaki veritabanı bilinçli olarak silinmez.
Type: filesandordirs; Name: "{app}\*.tmp"
