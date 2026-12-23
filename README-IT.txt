DEEPDELVE 3 - PROGETTO WINDOWS

Questa app apre gioco.html in una finestra Windows tramite Microsoft Edge WebView2.
Il gioco mantiene il multiplayer PeerJS presente nel file HTML; le funzioni online richiedono Internet.

COMPILAZIONE AUTOMATICA (consigliata):
1. Copia la cartella Deepdelve3-Windows e la cartella .github nella radice del tuo repository GitHub.
2. Fai commit e push su GitHub.
3. Apri il repository -> Actions -> Build Deepdelve 3 Windows EXE.
4. Al termine apri il run completato e scarica l'artifact "Deepdelve3-Windows-x64".
5. Estrai lo ZIP: contiene Deepdelve3.Windows.exe e gioco.html. Tieni i due file nella stessa cartella.

COMPILAZIONE MANUALE SU WINDOWS:
Requisiti: .NET 8 SDK, WebView2 Runtime e connessione Internet.
Apri PowerShell nella cartella Deepdelve3-Windows ed esegui:
  dotnet restore
  dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true
L'output è in bin\Release\net8.0-windows\win-x64\publish\.

NOTE:
- Questo pacchetto contiene il sorgente e la compilazione automatica; l'EXE non è ancora stato compilato né testato in questa sessione.
- WebView2 Runtime resta necessario sul PC destinatario.
- gioco.html deve stare accanto all'EXE.
- PeerJS richiede Internet per il multiplayer.
