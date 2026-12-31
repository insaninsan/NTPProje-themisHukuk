; Themis kurulum betiği (NSIS). Kullanımı: kurulum/hazirla.sh
Unicode true
!include "MUI2.nsh"

!define AD "Themis"
!define SURUM "1.0.0"
!define KAYIT "Software\Microsoft\Windows\CurrentVersion\Uninstall\${AD}"

Name "${AD}"
OutFile "${CIKTI}"
; Kullanıcı klasörüne kurulur, yönetici izni gerekmez.
RequestExecutionLevel user
InstallDir "$LOCALAPPDATA\Programs\${AD}"
InstallDirRegKey HKCU "${KAYIT}" "InstallLocation"
SetCompressor /SOLID lzma

VIProductVersion "${SURUM}.0"
VIAddVersionKey "ProductName" "${AD}"
VIAddVersionKey "FileDescription" "Themis Hukuk Bürosu Dava Takip Sistemi Kurulumu"
VIAddVersionKey "FileVersion" "${SURUM}"
VIAddVersionKey "LegalCopyright" "Nesne Tabanlı Programlama dönem projesi"

!define MUI_ABORTWARNING
!define MUI_FINISHPAGE_RUN
!define MUI_FINISHPAGE_RUN_FUNCTION Baslat

!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "Turkish"

Function Baslat
  SetOutPath "$INSTDIR\uygulama"
  ExecShell "open" "$INSTDIR\uygulama\Themis.Web.exe"
FunctionEnd

Section "Themis"
  ; Dosyalar ayrı bir alt klasöre konur; kaldırırken yalnızca bu klasör silinir.
  SetOutPath "$INSTDIR\uygulama"
  File /r "${KAYNAK}/*"

  FileOpen $0 "$INSTDIR\uygulama\kurulu.txt" w
  FileWrite $0 "${SURUM}"
  FileClose $0

  CreateShortcut "$SMPROGRAMS\${AD}.lnk" "$INSTDIR\uygulama\Themis.Web.exe"
  CreateShortcut "$DESKTOP\${AD}.lnk" "$INSTDIR\uygulama\Themis.Web.exe"

  WriteUninstaller "$INSTDIR\kaldir.exe"
  WriteRegStr HKCU "${KAYIT}" "DisplayName" "${AD}"
  WriteRegStr HKCU "${KAYIT}" "DisplayVersion" "${SURUM}"
  WriteRegStr HKCU "${KAYIT}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKCU "${KAYIT}" "UninstallString" '"$INSTDIR\kaldir.exe"'
  WriteRegDWORD HKCU "${KAYIT}" "NoModify" 1
  WriteRegDWORD HKCU "${KAYIT}" "NoRepair" 1
SectionEnd

; Kayıtlar (%LOCALAPPDATA%\Themis\veri) bilerek silinmez.
Section "Uninstall"
  RMDir /r "$INSTDIR\uygulama"
  Delete "$INSTDIR\kaldir.exe"
  RMDir "$INSTDIR"
  Delete "$SMPROGRAMS\${AD}.lnk"
  Delete "$DESKTOP\${AD}.lnk"
  DeleteRegKey HKCU "${KAYIT}"
SectionEnd
