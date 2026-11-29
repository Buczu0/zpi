# Sprint 05 — Czat w czasie rzeczywistym (Lab5)

## Metryka

| Pole | Wartość |
| --- | --- |
| Sprint | `sprint-05` / Lab5 |
| Data analizy | 2026-11-29, Europe/Warsaw |
| Etap | `ZAKONCZONY` |
| Wynik recenzji | `ZGODNE` |
| Wersja user stories | `US1`, zaakceptowana |
| Wersja kodu | `K2`, zaakceptowana i opublikowana |
| Źródło lokalne | `../Laboratorium/ZPI_N_Lab5.pdf` względem katalogu głównego repozytorium, 12 stron |
| SHA-256 | `421eb4a24e9b7279117250182201ac97ba9a46f6690232c6e0d917825ef221bf` |
| Podstawa | `main`, commit `843f933ff5f11727380107a064957000d09c4cea` po zamknięciu Lab4 |

## Zakres i stan projektu

Instrukcja na s. 3 i 12 opisuje dostarczanie wiadomości przez hub SignalR do wszystkich połączonych osób, jednej osoby lub grupy. Strony 4–11 pokazują formularz, uwierzytelnianie, modele odbiorców, relację użytkowników z grupami i połączenie klienta z hubem. Zadanie na s. 12 wymaga debugowania klienta i serwera, ze zwróceniem uwagi na Chrome Network i Sources. Zrzut na s. 12 ilustruje działanie w dwóch sesjach.

WebStore ma ASP.NET Core na .NET 10, React/Vite z TypeScript, Identity z identyfikatorami użytkowników typu `int`, uwierzytelnianie JWT i SQL Server. `/lab3` jest publiczne, a `/lab4` i jego API wymagają roli `Admin`. Lab5 dodaje dostępny dla zalogowanych czat `/chat` oraz hub i listy odbiorców. W projekcie pozostają aktualne ustawienia walidacji JWT i zaufania certyfikatu TLS.

## Ustalenia lidera

Decyzje otrzymano 2026-11-29 w strefie Europe/Warsaw.

| ID | Ustalenie | Odpowiedź lidera |
| --- | --- | --- |
| D01 | Czat `/chat` w istniejącym WebStore na .NET 10, z React/TypeScript/Vite i SignalR. Kontynuujemy dotychczasową aplikację z Lab3 i Lab4. | „Tak — `/chat` w obecnym WebStore” |
| D02 | Dostęp do czatu otrzymuje każde aktywne konto WebStore z ważnym JWT. Na liście odbiorców etykieta zawiera imię, nazwisko i ID. Odpowiedzi czatu pomijają adresy e-mail. Panel Lab4 zachowuje wymaganie roli `Admin`. | „Każde aktywne konto — etykiety bez e-maili” |
| D03 | Użytkownik widzi własne grupy. Serwer sprawdza członkostwo przy wysyłaniu, a odbiorcami są połączeni członkowie wybranej grupy. Członkostwo demonstracyjne przygotowuje się w bazie. | „Tak — wysyłanie tylko do własnych grup” |
| D04 | Wpis prywatny widzą nadawca i odbiorca w swoich aktywnych kartach. Czat dostarcza wiadomości do aktualnych połączeń. Lista wiadomości bieżącej karty jest ulotna. | „Pokaż prywatną odbiorcy i nadawcy” |
| D05 | Treść 1–1000 znaków po usunięciu skrajnych białych znaków. Interfejs wyświetla ją jako zwykły tekst. Brakujący, nieznany lub niedozwolony adresat daje czytelny błąd. | „Tak — treść 1–1000 znaków i czytelny błąd” |
| D06 | SignalR negocjuje transport. Sprawdzenia obejmują WebSocket i Long Polling, Chrome Network oraz Sources i punkt przerwania w debuggerze C#. | „Negocjacja — sprawdź WebSocket i Long Polling” |
| D07 | Próbę wykonujemy w osobnej bazie demonstracyjnej z trzema kontami i grupami o częściowo wspólnej obsadzie. Dostęp do kont jest konfigurowany przez środowisko. | „Tak — oddzielna baza i trzy konta demo” |
| D08 | Zaszyfrowany oryginał pozostaje w folderze Laboratorium. Oddanie do `Buczu0/zpi` na `main` obejmuje dokument sprintu z lokalizacją i SHA-256 źródła. | „PDF lokalnie, w repo tylko metryka i SHA-256” |

## Otwarte pytania i blokady

Brak.

## Akceptacja user stories

2026-11-29 (Europe/Warsaw), lider zaakceptował pełną wersję US1 (S05-US-001–010) i polecił rozpoczęcie implementacji: „Tak, akceptuję US1 sprintu-05. Rozpocznij implementację jako programista fullstack.”

## Akceptacja kodu K1

2026-11-29 (Europe/Warsaw), lider zaakceptował pełną dostawę K1 dla US1: „Tak, akceptuję kod K1 sprintu-05. Przejdź do recenzji.” Porównanie z wykazem przekazania potwierdziło commit bazowy i sumy SHA-256 wszystkich 26 plików.

## Akceptacja kodu K2

2026-11-29 (Europe/Warsaw), lider zaakceptował pełną dostawę K2 dla US1: „Tak, akceptuję kod K2 sprintu-05. Przejdź do ponownej recenzji.” Potwierdzono commit bazowy i sumy SHA-256 wszystkich 26 plików K2.

## User stories — US1

### S05-US-001 — Wejście do czatu WebStore

**Opis** Jako użytkownik WebStore chcę otworzyć czat z nawigacji albo bezpośrednio z adresu, aby dołączyć do rozmowy w tej samej aplikacji.

**Źródło** PDF s. 3–8, 12, D01 i D06. **Zależność** WebStore po Lab4.

- **S05-US-001-KA-01** Strona główna zawiera odnośnik „Czat”. Bezpośrednie wejście na `/chat` i odświeżenie prowadzą do właściwego widoku po uwierzytelnieniu. Nawigacja i etykiety czatu są po polsku.
- **S05-US-001-KA-02** Czat wysyła i odbiera wiadomości przez hub ASP.NET Core SignalR, dostępny pod `/chatHub`. Działa w kliencie udostępnianym przez ASP.NET Core i w Vite przez lokalne proxy HTTPS z walidacją certyfikatu.
- **S05-US-001-KA-03** Kontrola typów obejmuje komponenty czatu w React/TypeScript. Strona główna, publiczne `/lab3` oraz panel `/lab4` są dostępne z dotychczasowych tras i według dotychczasowych zasad dostępu.

### S05-US-002 — Logowanie i dostęp do odbiorców

**Opis** Jako zalogowany użytkownik chcę skorzystać z czatu na koncie WebStore i rozróżniać odbiorców po nazwie oraz ID, aby wysyłać wiadomości do odpowiednich osób.

**Źródło** PDF s. 5–7 i 9–12, D02 i D03. **Zależność** S05-US-001.

- **S05-US-002-KA-01** Gość na `/chat` dostaje formularz logowania. Prawidłowe dane istniejącego konta przez `POST /api/AccountApi/Login` otwierają czat także bez roli Admin. Błędne dane pokazują komunikat i pozwalają ponowić logowanie.
- **S05-US-002-KA-02** Listy odbiorców i połączenie z hubem wymagają ważnego JWT. Próba dostępu bez ważnego tokenu jest odrzucana bez zwracania listy i bez dołączenia do czatu. Konto bez roli Admin nadal jest odrzucane przez chronione API Lab4.
- **S05-US-002-KA-03** Lista osób zwraca identyfikatory oraz wyświetlane imiona i nazwiska aktywnych kont. Identyfikator rozróżnia konta o tej samej nazwie. Lista i metadane wiadomości pomijają e-maile kont i dane uwierzytelniające.
- **S05-US-002-KA-04** Serwer ustala autora wiadomości na podstawie konta z ważnego tokenu i rekordu w bazie. Treść żądania nie pozwala zmienić autora. Hub i listy odbiorców odrzucają sesję wskazującą nieistniejące lub niedostępne konto.

### S05-US-003 — Pisanie i wyświetlanie wiadomości

**Opis** Jako uczestnik chcę wpisać wiadomość i wybrać sposób wysyłania, aby wiedzieć, kto może zobaczyć mój wpis.

**Źródło** PDF s. 6–7, 9 i 12, D04–D05. **Zależności** S05-US-001 i S05-US-002.

- **S05-US-003-KA-01** Widok pokazuje pole treści, wybór „Wszyscy”, „Osoba” lub „Grupa”, potrzebną listę adresatów, przycisk wysyłania i listę odebranych wpisów. W trybie osoby lub grupy wysyłanie wymaga wyboru adresata.
- **S05-US-003-KA-02** Przeglądarka i serwer stosują limit 1–1000 znaków po usunięciu skrajnych białych znaków. Próby pustej treści, samych białych znaków i 1001 znaków nie dostarczają wiadomości. Treść o długości 1 i 1000 znaków jest przyjmowana.
- **S05-US-003-KA-03** Wpis odebrany przez klienta pokazuje autora, treść i rodzaj adresata. Tekst zawierający znaki `<`, `>` i `&` jest widoczny jako tekst i nie jest interpretowany jako HTML.
- **S05-US-003-KA-04** Po zaakceptowaniu wysłania formularz czyści treść. Błąd walidacji, brak adresata albo odrzucone wysłanie pokazuje polski komunikat i umożliwia poprawienie wpisu bez utraty treści.

### S05-US-004 — Wiadomości do wszystkich

**Opis** Jako uczestnik chcę wysłać wiadomość do wszystkich obecnych w czacie, aby przekazać informację całej połączonej społeczności.

**Źródło** PDF s. 2–3, 6 i 12, D04. **Zależność** S05-US-003.

- **S05-US-004-KA-01** Gdy trzy różne konta są połączone z hubem, wysłanie w trybie „Wszyscy” pokazuje po jednym wpisie w ich aktywnych kartach, także u nadawcy, bez przeładowania strony.
- **S05-US-004-KA-02** Konto offline albo osoba otwierająca czat później nie otrzymuje wcześniejszej wiadomości. Kolejne wysłanie dociera do aktualnych połączeń.

### S05-US-005 — Wiadomości prywatne

**Opis** Jako uczestnik chcę wysłać wiadomość prywatną do wskazanej osoby, aby tylko ona i ja mogli przeczytać wpis.

**Źródło** PDF s. 3, 6–7 i 12, D02, D04 i D05. **Zależność** S05-US-003.

- **S05-US-005-KA-01** Gdy A wybierze konto B po ID, wpis pojawia się raz w każdej aktywnej karcie A i B. Połączone konto C nie widzi wiadomości.
- **S05-US-005-KA-02** Nieznany lub niedozwolony identyfikator osoby jest odrzucany przez hub. Nadawca dostaje komunikat, a pozostali uczestnicy nie otrzymują wpisu.
- **S05-US-005-KA-03** Gdy znany odbiorca jest offline, jego późniejsze zalogowanie nie odtwarza wpisu. Widok nadawcy odróżnia wysłanie od potwierdzenia odbioru i nie deklaruje odebrania wiadomości przez niepołączoną osobę.

### S05-US-006 — Wiadomości do własnej grupy

**Opis** Jako członek grupy chcę wysłać wiadomość do tej grupy, aby rozmawiać z jej uczestnikami.

**Źródło** PDF s. 3, 6–7 i 9–12, D03–D05. **Zależności** S05-US-003 oraz istniejąca baza kont Identity.

- **S05-US-006-KA-01** SQL Server przechowuje grupy i członkostwo powiązane z istniejącymi kontami Identity. Ta sama para konto–grupa występuje najwyżej raz. Migracja zachowuje dotychczasowe konta i dane biznesowe.
- **S05-US-006-KA-02** API listy grup zwraca bieżącemu użytkownikowi tylko jego grupy z ID i nazwą. Konto bez grup widzi czytelny stan pusty i może nadal używać trybu „Wszyscy” i wiadomości prywatnych.
- **S05-US-006-KA-03** Dla grupy A+B wysłanie przez A pojawia się w połączonych kartach A i B. Karta C spoza grupy nie otrzymuje wpisu, także gdy C należy wraz z B do innej grupy.
- **S05-US-006-KA-04** Każde wysłanie do grupy sprawdza członkostwo nadawcy po stronie serwera. Użycie identyfikatora obcej albo nieistniejącej grupy daje błąd i nie dostarcza wpisu żadnej karcie.

### S05-US-007 — Stan połączenia i sesji

**Opis** Jako uczestnik chcę wiedzieć, czy czat jest połączony i móc wrócić do rozmowy po przerwie, aby nie pomylić wpisanego tekstu z wiadomością przyjętą przez serwer.

**Źródło** PDF s. 3, 6–8 i 11–12, D02, D03, D04 i D06. **Zależności** S05-US-002 i S05-US-006.

- **S05-US-007-KA-01** Interfejs pokazuje stan łączenia, aktywnego połączenia, ponownego łączenia i rozłączenia. Wysyłanie jest dostępne przy aktywnym połączeniu. Przerwa zachowuje wpisywaną treść.
- **S05-US-007-KA-02** Po krótkiej kontrolowanej przerwie SignalR próbuje połączyć się ponownie. Po powrocie serwer odtwarza członkostwo, a karta otrzymuje kolejną wiadomość do właściwej grupy dokładnie raz. Stan rozłączenia umożliwia ponowienie, gdy automatyczne próby dobiegną końca.
- **S05-US-007-KA-03** Krótka przerwa i ponowne połączenie nie odtwarzają wiadomości nadanych w trakcie niedostępności. Po pełnym odświeżeniu lista wiadomości jest pusta.
- **S05-US-007-KA-04** Wylogowanie, wyjście z widoku czatu oraz wygaśnięcie tokenu kończą odbiór i wysyłanie dla danej sesji. Po wygaśnięciu aplikacja wymaga ponownego logowania. Nowa sesja nie otrzymuje wpisów ze starej.

### S05-US-008 — Powtarzalne dane demonstracyjne

**Opis techniczny** Przygotować odrębne środowisko do sprawdzenia dostarczania i izolacji trzech rodzajów wiadomości.

**Źródło** PDF s. 9–10 i 12, D07. **Zależność** Migracja grup z S05-US-006.

- **S05-US-008-KA-01** Udokumentowany, jawnie uruchamiany krok w środowisku Development przygotowuje osobną bazę z trzema aktywnymi kontami A, B i C. Co najmniej jedno konto bez roli Admin loguje się do czatu.
- **S05-US-008-KA-02** Baza ma grupę z A i B oraz grupę z B i C. Ponowne wykonanie kroku nie duplikuje kont, grup ani członkostwa. Porównanie z bazą używaną przez poprzednie laboratoria potwierdza, że jej dane są zachowane.
- **S05-US-008-KA-03** Skrypt lub konfiguracja otrzymuje dostęp do kont i sekrety z ustawień lokalnych. Repozytorium zawiera instrukcję ustawienia wartości, a testy i demonstracja korzystają z odrębnej bazy.

### S05-US-009 — Debugowanie klienta i serwera

**Opis techniczny** Prześledzić drogę jednej wiadomości od kliknięcia w React, przez metodę huba w C#, po pojawienie się tekstu u odbiorcy.

**Źródło** Zadanie PDF na s. 12, transporty na s. 3 i 6, D06. **Zależności** S05-US-004–008.

- **S05-US-009-KA-01** Domyślny klient negocjuje transport. W Chrome DevTools Network udokumentowano negocjację i wysłanie oraz odbiór wiadomości przy WebSocket. Druga próba, w środowisku z ograniczeniem do Long Polling, potwierdza pobieranie odpowiedzi i dostarczenie wiadomości tym transportem.
- **S05-US-009-KA-02** W Chrome DevTools Sources w przebiegu deweloperskim punkt przerwania w kodzie TypeScript pozwala odczytać treść, tryb i identyfikator adresata. Po serwerowej stronie debugger C# zatrzymuje wykonanie w metodzie huba i pozwala sprawdzić rzeczywiste konto autora oraz zbiór uprawnionych odbiorców.
- **S05-US-009-KA-03** Raport podaje kroki odtworzenia, użyty transport, miejsce zatrzymania klienta i serwera oraz obserwowany wynik. Przykłady i dowody posługują się danymi demonstracyjnymi. Tokeny, hasła i dane sesji nie są utrwalane w raporcie.

### S05-US-010 — Regresja i oddanie sprintu

**Opis techniczny** Potwierdzić działanie scenariuszy Lab5 i przyjmowanych dotąd zachowań WebStore, a następnie udokumentować oddanie.

**Źródło** PDF s. 12, zasady ZPI, D01–D08. **Zależności** S05-US-001–009.

- **S05-US-010-KA-01** README podaje sposób uruchomienia WebStore, migracji i demonstracji w trzech osobnych sesjach. Kontrola TypeScript, kompilacja i regresja wcześniejszych laboratoriów przechodzą.
- **S05-US-010-KA-02** Testy integracyjne oraz próby przeglądarkowe obejmują trzy rodzaje dostawy, odrzucane żądania, izolację odbiorców, oba transporty i utratę połączenia. Programista wykonuje sprawdzenia, a recenzent powtarza je po akceptacji kodu.
- **S05-US-010-KA-03** Po pozytywnej recenzji identyfikator na `origin/main` potwierdza oddanie kodu i dokumentacji. Metryka zawiera ścieżkę lokalnego PDF i SHA-256. Chroniony oryginał pozostaje w folderze Laboratorium, zgodnie z D08.

## Pokrycie instrukcji PDF

| Źródło | Pokrycie |
| --- | --- |
| S. 2–3 — SignalR, hub, transporty i trzy rodzaje dostawy | S05-US-001, S05-US-004–007, S05-US-009. |
| S. 3–8 — przykładowy szablon, formularz, sposób logowania i proxy | S05-US-001–003 i S05-US-007. D01, D02 i D06 dostosowują konfigurację do WebStore. |
| S. 9–11 — encje, migracja, dane i listy odbiorców | S05-US-002, S05-US-006 i S05-US-008. Dane demonstracyjne korzystają z osobnej bazy. |
| S. 11–12 — wysyłka i zrzut dwóch sesji | S05-US-003–007. D03 i D04 określają granicę grupy oraz widoczność wiadomości prywatnej. |
| S. 12, zadanie 4 — śledzenie działania klienta i serwera | S05-US-009–010. |

## Implementacja K1

Programista fullstack, 2026-11-29 (Europe/Warsaw). Zakres realizacji obejmuje zaakceptowane US1. Oddanie na GitHub stanowi kryterium końca sprintu po pozytywnej recenzji.

| User stories | Zmiana |
| --- | --- |
| S05-US-001–003 | Nawigacja i widok `/chat` w React/TypeScript. Logowanie przez istniejące API, JWT w pamięci karty, lista osób i grup z `GET /api/chat/recipients`. Walidacja treści w formularzu i hubie oraz komunikaty po polsku. |
| S05-US-004–006 | Hub `/chatHub` ustala autora z `sub` w JWT. Wysyła wpis do aktywnych połączeń odpowiednich kont. Przy wysyłce grupowej pobiera aktualne członkostwo z SQL Server i sprawdza uprawnienia nadawcy. Migracja dodaje tabele grup i członkostwa z kluczem złożonym. |
| S05-US-007 | Automatyczne ponowne łączenie i ponowienie ręczne po rozłączeniu, odświeżenie listy odbiorców, zachowanie szkicu oraz zakończenie połączenia przy wyjściu, wylogowaniu lub wygaśnięciu sesji. |
| S05-US-008 | Jawne przygotowanie trzech kont i dwóch grup w wydzielonej bazie demonstracyjnej. Seed sprawdza środowisko i nazwę bazy przed migracją. Dane logowania pochodzą ze środowiska. |
| S05-US-009–010 | Instrukcje uruchomienia, diagnostyki i weryfikacji w README. Testy rzeczywistego pipeline ASP.NET Core oraz SignalR, próby Chrome i debugowanie C#. |

### Uruchomienie

Instrukcje, polecenia PowerShell i ustawienia lokalne są w sekcji „Czat Lab5” w `README.md`. Typowe uruchomienie używa `https://localhost:7080/chat`. Przy odtwarzaniu w Vite certyfikat HTTPS serwera przekazuje się przez `WEBSTORE_DEV_CA_FILE`. Próby programisty używały odrębnych portów 7480 i 5279, ponieważ na 7080 działała instancja Lab4. Uruchomiono seed w osobnej bazie z losowym sufiksem i powtórzono go przy restarcie. Te same trzy konta logowały się ponownie, a listy grup zachowały skład.

### Sprawdzenia programisty

| Sprawdzenie | Wynik |
| --- | --- |
| `dotnet build WebStore.sln --no-restore` | Kompilacja .NET oraz `npm run typecheck` i build Vite przeszły. Vite zgłosił ostrzeżenie o wielkości istniejącego pakietu tabeli Lab4. |
| `dotnet test WebStore.sln --no-build --no-restore` | 136/136, bez pominięć. Pięć przypadków Lab5 obejmuje migrację z danymi z Lab4, odmowę uruchomienia seeda w obcej bazie, dostęp i aktywność kont oraz dostawę i walidację tymi samymi scenariuszami przez WebSocket i Long Polling. |
| `dotnet ef migrations has-pending-model-changes --project WebStore.DAL --no-build` | Brak zmian modelu poza zarejestrowanymi migracjami. |
| Chrome, ASP.NET Core | Nawigacja ma odnośnik „Czat”, trasy Lab3 i Lab4 otwierają swoje widoki. Wejście na `/chat`, logowanie, wiadomość i wylogowanie działają w zbudowanym kliencie. |
| Chrome, Vite, WebSocket | Potwierdzono błędne i poprawne logowanie, dostawę do wszystkich, izolację prywatną i grupową, dostawę do dodatkowej karty nadawcy, zwykły tekst `<>&`, walidację pustej i za długiej treści. Po kontrolowanym restarcie serwera szkic pozostał, a nowa wiadomość grupowa przyszła raz. Po ponownym wejściu i zalogowaniu lista zaczęła się od zera. |
| Chrome, Vite, Long Polling | Z wymuszonym Long Polling przeszły wszystkie trzy tryby i izolacja odbiorców. W osobnej konfiguracji z jednominutowym JWT nastąpił powrót do logowania po wygaśnięciu. Ponowne logowanie otworzyło pustą listę wiadomości. |
| Audyt zależności | `npm audit --omit=dev --audit-level=high` oraz `dotnet list WebStore.sln package --vulnerable --include-transitive --no-restore` nie zgłosiły znanych podatności. |

### Ślad debugowania

Próby wykonywano z danymi demonstracyjnymi w Chrome 158. W panelu Network negocjacja `POST /chatHub/negotiate` zwróciła 200. Dla transportu WebSocket nastąpiło przełączenie protokołu (101), a ramki klienta i serwera pokazały `SendMessage` i `ReceiveMessage`. Dla uruchomienia z `Chat:LongPollingOnly=true` żądania `GET /chatHub` zwracały 200 po negocjacji i dostarczały wpisy.

W Sources punkt przerwania przy wywołaniu `send` w `ChatApp.tsx` z mapą źródłową Vite pokazał tryb `person`, treść próby i ID Bartka. W VS Code punkt przerwania w `ChatHub.SendMessage` przy `Clients.Users` zatrzymał wykonanie przed dostawą. Odczytano ID autora i dwuelementową listę odbiorców, zawierającą ID wybranego Bartka. Po wznowieniu wiadomość wyświetliła się u nadawcy i odbiorcy. Kroki do powtórzenia próby są w README.

### Identyfikacja dostawy K1

Commit bazowy `843f933ff5f11727380107a064957000d09c4cea`. Dostawa jest w katalogu roboczym. Usunięte pliki: brak.

| Plik | SHA-256 |
| --- | --- |
| README.md | 4c8c095567dd6142a63ccb22f6b3efbb61724e30bbc562326a4f7273a4942359 |
| WebStore.DAL/EF/ApplicationDbContext.cs | fd3f913280e2862dda4aa80d90542433a96bfc9a4d41475c92bd48493da36fc6 |
| WebStore.DAL/Migrations/20261129144903_AddChatGroups.cs | 754708c56e09be1e1bb21ee323e0dea60d7d73bdfa3515fb7c0bcfcf1328e1ca |
| WebStore.DAL/Migrations/20261129144903_AddChatGroups.Designer.cs | 7b310209e9cc51fa8f71cfa3278c87a8d31e7ee35022dc11ed1bd355a959f20a |
| WebStore.DAL/Migrations/ApplicationDbContextModelSnapshot.cs | bc918b5552a863a9d02c1dcce2add8e53631b7d60440d9bf96f27f882a87451b |
| WebStore.Model/DataModels/ChatGroup.cs | 671738f97f0862d17a754b1ab59e3d92aef42ade63f5f90e00d556f0c469819b |
| WebStore.Model/DataModels/ChatGroupMember.cs | fe9686e95d355c6df6d7417731beb13d4ef3d9c11bfff2a24c252165b4265592 |
| WebStore.Tests/IntegrationTests/ApiConfigurationTests.cs | 42aa9964d1d070ca43f56d180755ce8ba1ab3ae9f5ef8cc95af5e85aaa5f47f4 |
| WebStore.Tests/IntegrationTests/ChatTests.cs | dbfe276069ccd479a57ff1515ab20b146426673531e2bd74a1f9815d0bdc9250 |
| WebStore.Tests/packages.lock.json | 2a171057bc2545a3465ec1b94475c12b2030f0621ed750355f7b24557a599603 |
| WebStore.Tests/WebStore.Tests.csproj | c84c2c4cea3f21ab4db936862accdb6e1bf87b58677d1a63cf988ebc1d767b85 |
| WebStore.Web/Api/ApiDocumentFilter.cs | a5b4305136ab91efbddf3a0510af0709d3f818de915666dd3c4ae395fb4f7273 |
| WebStore.Web/Chat/ChatAudience.cs | 51a88adfb6e7d00c0e0d615c3a9f8cf1ca9453ead3186fa61e9a3f7f841f5156 |
| WebStore.Web/Chat/ChatHub.cs | 5a703cc44655625562041f5a320c70390c1fb1e60522b0ee81d30e8fdb494999 |
| WebStore.Web/ClientApp/package-lock.json | 28a9d4681a17077a4e49f0002d3b83a01f6ad0be582cb48e85319890fd3ec36d |
| WebStore.Web/ClientApp/package.json | bdbc9161eee3f030c7a5315942750e411fdfecb5f6f5f768b8f9894f052da922 |
| WebStore.Web/ClientApp/src/chat/chat.css | 832594aad7175f320a8c3d2b9d4362f1cf8a7c287559e21eb02e2aab27031a7b |
| WebStore.Web/ClientApp/src/chat/ChatApp.tsx | 5120bfc8e819bf3cb4a4070beef6a70368d6accd8a5c07f6ab1ed4e4ae2b2788 |
| WebStore.Web/ClientApp/src/chat/useChatConnection.ts | 71d9c5972c494b3ffb24e10d5ab1837b478e989897d18d85f0aa454fb78a67c6 |
| WebStore.Web/ClientApp/src/main.jsx | a9d9d9dc1a702cade42e5d5f4d337ce19c09a01f50c9d26e1196afde68365dbb |
| WebStore.Web/ClientApp/tsconfig.json | d1b94c0d4a82dfb1609e422684a1caffb313316d3649da747540f841ce3c1e8e |
| WebStore.Web/ClientApp/vite.config.js | 87c91abd6941a2495863bb129571b514ab2554183ea8917aad42452aab2ad888 |
| WebStore.Web/Configuration/ApiConfiguration.cs | 35298cc37676de3238fcec7b4f69b1f680ddb6ac8a9eb70b0b1af4e14a3e4743 |
| WebStore.Web/Configuration/ChatDemoData.cs | 28e0c65ee1af8a1342b07abb57beb36c2d1d595f211abd05c32aab7bec9be23c |
| WebStore.Web/Controllers/ChatController.cs | aeaeaf3e283fd2f4fe48cbd119e8813fd436759a91eb78593e157e56ab08b4e1 |
| WebStore.Web/Program.cs | 8f5631f90624497eedd660280a7cacc4267a905e1021239d2b4390256c044e3d |

## Recenzja K1

2026-11-29, Europe/Warsaw. Sprawdzono zaakceptowane US1 i K1 na podstawie commita `843f933ff5f11727380107a064957000d09c4cea`. Zgodne są 26/26 skrótów plików dostawy oraz SHA-256 oryginału PDF.

**Wynik `WYMAGA_POPRAWEK`.** Spośród 33 kryteriów 31 jest spełnionych. S05-US-007-KA-04 jest niespełnione. S05-US-010-KA-03 czeka na pozytywną recenzję i publikację poprawionej wersji.

### Środowisko i wykonane próby

- `dotnet test WebStore.sln --no-restore --logger 'console;verbosity=minimal'` wykonało kontrolę TypeScript, build Vite i .NET oraz 136/136 testów bez pominięć. Vite zgłosił istniejące ostrzeżenie o wielkości pakietu tabeli Lab4.
- W Chrome 158 sprawdzono klienta udostępnianego przez ASP.NET Core i klienta Vite z lokalnym proxy HTTPS oraz zaufanym certyfikatem. Użyto wydzielonych portów i baz SQL Server LocalDB. Oddzielne sesje przeglądarki odpowiadały kontom A, B i C, a dodatkowa karta temu samemu kontu A.
- Próby obejmowały cały przebieg od logowania przez wybór adresata po wyświetlenie wpisów. Przerwano działanie serwera, a w jednej karcie dodatkowo wstrzymano połączenia z hubem do wyczerpania prób automatycznych. Po przywróceniu łączności ręczne ponowienie zachowało szkic i odebrało tylko nowy wpis.
- Dwa uruchomienia seeda dały 3 konta, 2 grupy, 4 członkostwa i 0 przypisań ról. Przed i po próbie odczytowo porównano bazę ostatniego podglądu Lab4. Liczebności, liczba wpisów w historii migracji i sumy kontrolne wybranych danych użytkowników, adresów i sklepów były zgodne.

### Kryteria akceptacji

| Kryterium | Wynik | Dowód |
| --- | --- | --- |
| S05-US-001-KA-01 | `SPEŁNIONE` | Strona główna miała link „Czat”. Bezpośrednie wejście i pełne odświeżenie otworzyły polski formularz logowania. Po zalogowaniu wyświetliła się rozmowa. |
| S05-US-001-KA-02 | `SPEŁNIONE` | Klient z ASP.NET Core wysłał i odebrał wiadomość. Vite użył `/chatHub` przez proxy z włączoną walidacją TLS i eksportowanym certyfikatem. |
| S05-US-001-KA-03 | `SPEŁNIONE` | `tsc --noEmit` objęło katalog `src/chat`. Strona główna, publiczny Lab3 oraz formularz logowania do Lab4 otworzyły się w Chrome. Testy HTTP potwierdziły ochronę API Lab4. |
| S05-US-002-KA-01 | `SPEŁNIONE` | Błędne dane dały polski komunikat. Powtórzenie z poprawnymi danymi otworzyło czat konta bez roli Admin. |
| S05-US-002-KA-02 | `SPEŁNIONE` | Testy HTTP odrzuciły anonimowe żądanie listy i negocjacji oraz wadliwy JWT. Konto bez Admin otrzymało 403 z API produktów. |
| S05-US-002-KA-03 | `SPEŁNIONE` | Lista i wpisy pokazały imię, nazwisko i ID konta. Sprawdzono projekcję DTO oraz odpowiedź HTTP. Etykieta zawiera ID przy każdej nazwie, a pola z danymi uwierzytelniającymi są pominięte. |
| S05-US-002-KA-04 | `SPEŁNIONE` | W debuggerze autor pochodził z konta wskazanego w JWT. Wywołanie huba przyjmuje tryb, docelowe ID i treść. Próba z zablokowanym kontem dała 401 dla listy i negocjacji. Brak konta skutkuje tą samą odmową w kodzie. |
| S05-US-003-KA-01 | `SPEŁNIONE` | Chrome pokazał formularz i tryby „Wszyscy”, „Osoba”, „Grupa”. Próba bez wybranej osoby dała „Wybierz odbiorcę.” |
| S05-US-003-KA-02 | `SPEŁNIONE` | Przez formularz i w testach huba odrzucono pustą treść, białe znaki i 1001 znaków. Treści z 1 i 1000 znaków oraz przycięte `<>&` dostarczono. |
| S05-US-003-KA-03 | `SPEŁNIONE` | Wpis miał autora i oznaczenie trybu. Znaki `<>&` wyświetliły się jako tekst, z zakodowaną reprezentacją w DOM. |
| S05-US-003-KA-04 | `SPEŁNIONE` | Poprawne nadanie wyczyściło pole. Błąd długości i brak odbiorcy zachowały tekst. Kod obsługi odmowy huba pokazuje polski błąd i zachowuje szkic. |
| S05-US-004-KA-01 | `SPEŁNIONE` | Wiadomość ogólna dotarła raz do wszystkich trzech kont i dodatkowej karty nadawcy bez przeładowania strony. |
| S05-US-004-KA-02 | `SPEŁNIONE` | Karta założona po wysyłce otworzyła pustą listę. Kolejny wpis dotarł do aktualnych połączeń w próbach Chrome i testach huba. |
| S05-US-005-KA-01 | `SPEŁNIONE` | A wybrał B po ID. Obie karty A i karta B wyświetliły po jednym wpisie. Lista C pozostała bez wpisu prywatnego. |
| S05-US-005-KA-02 | `SPEŁNIONE` | Hub odrzucił próbę do nieznanego ID. Następny poprawny wpis potwierdził, że w kolejkach odbiorców nie pojawiła się odrzucona treść. |
| S05-US-005-KA-03 | `SPEŁNIONE` | Po zamknięciu karty B nadawca zobaczył własny wpis i komunikat o dostawie do aktualnych połączeń. Nowe logowanie B otworzyło pustą listę. |
| S05-US-006-KA-01 | `SPEŁNIONE` | Test na SQL Server zastosował migrację po schemacie Lab4 i porównał dotychczasowe konta oraz produkty. Klucz `(GroupId, UserId)` wymusza unikalność członkostwa. |
| S05-US-006-KA-02 | `SPEŁNIONE` | A widział wyłącznie grupę A+B. Po odłączeniu C od grupy w bazie próby Chrome pokazały „Brak grup” i skuteczną wysyłkę ogólną oraz prywatną. |
| S05-US-006-KA-03 | `SPEŁNIONE` | Wiadomość do A+B pojawiła się w kartach członków, a konto C z grupy B+C jej nie otrzymało. |
| S05-US-006-KA-04 | `SPEŁNIONE` | Test huba odrzucił próbę A do grupy B+C oraz próbę po usunięciu członkostwa. Dla nieistniejącej grupy zapytanie zwraca pustą listę i uruchamia tę samą odmowę. |
| S05-US-007-KA-01 | `SPEŁNIONE` | Sprawdzono etykiety stanów, blokadę przycisku po utracie łączności i zachowanie pola tekstu. |
| S05-US-007-KA-02 | `SPEŁNIONE` | Po restarcie serwera doszło do automatycznego połączenia i pojedynczej dostawy grupowej. Osobna próba doprowadziła do wyczerpania prób i potwierdziła działanie „Połącz ponownie”. |
| S05-US-007-KA-03 | `SPEŁNIONE` | Podczas kontrolowanej niedostępności A konto B wysłało wpis do grupy. Po ręcznym ponowieniu A otrzymał tylko nową wiadomość. Pełne odświeżenie otworzyło pustą listę po logowaniu. |
| S05-US-007-KA-04 | `NIESPEŁNIONE` | Wylogowanie i naturalne wygaśnięcie JWT zadziałały. Wyjście do strony głównej i powrót z historii w Long Polling przywróciły sesję, stare wpisy i wiadomość nadaną podczas nieobecności. Usterka S05-K1-U01. |
| S05-US-008-KA-01 | `SPEŁNIONE` | Krok z README utworzył wydzieloną bazę z trzema kontami bez Admin. Wszystkie trzy otworzyły czat. |
| S05-US-008-KA-02 | `SPEŁNIONE` | Kolejne uruchomienie zachowało liczbę kont, grup oraz członkostw A+B i B+C. Porównanie bazy ostatniego podglądu Lab4 potwierdziło zachowanie sprawdzonych danych. |
| S05-US-008-KA-03 | `SPEŁNIONE` | README opisuje dane z ustawień procesu. W próbach przekazano losowe hasła i klucze przez środowisko, a każda próba używała własnej bazy. |
| S05-US-009-KA-01 | `SPEŁNIONE` | Chrome Network pokazał negocjację 200 i WebSocket 101 z ramkami nadania i odbioru. Osobna próba Long Polling pokazała żądania POST i GET 200 z dostawą. |
| S05-US-009-KA-02 | `SPEŁNIONE` | W module TSX z mapą źródłową odczytano tryb `person`, treść i docelowe ID. Osobna próba w debuggerze C# przy `Clients.Users` pokazała autora i dwóch odbiorców, zgodnych z rozmową A–B. |
| S05-US-009-KA-03 | `SPEŁNIONE` | Ślad prób oraz README wskazują transport, miejsca punktów przerwania i kroki. Zapis ograniczono do danych demonstracyjnych i wyniku. |
| S05-US-010-KA-01 | `SPEŁNIONE` | README opisuje uruchomienie, migrację i trzy sesje. Kontrola typów, kompilacja i regresja przeszły. |
| S05-US-010-KA-02 | `SPEŁNIONE` | Niezależnie uruchomiono 136 testów, próby przeglądarkowe dla obu transportów i trzech trybów oraz próby odrzucania i przywracania łączności. |
| S05-US-010-KA-03 | `NIEZWERYFIKOWANE` | PDF, jego lokalizacja i SHA-256 są zgodne. Potwierdzenie oddania na `origin/main` czeka na pozytywną recenzję poprawionej wersji. |

### Usterka S05-K1-U01 — powrót z historii przywraca sesję i wiadomości

Powiązanie z S05-US-007-KA-04. Karta po opuszczeniu czatu może pozostać odbiorcą. Po powrocie dostępne są wpisy poprzedniej sesji, w tym wiadomości wysłane po wyjściu z czatu.

1. Uruchomić zbudowany klient przez ASP.NET Core w Development z ustawieniem `Chat:LongPollingOnly=true` i osobną bazą demonstracyjną.
2. Zalogować konta A i B w osobnych kartach. Wysłać wiadomość do wszystkich, by karta B zawierała wpis.
3. W karcie B kliknąć „WebStore”, przechodząc na stronę główną. W karcie A wysłać prywatną wiadomość do B.
4. W karcie B użyć „Wstecz” przed wygaśnięciem JWT.

**Oczekiwane.** Opuszczenie widoku kończy sesję czatu w karcie B. Powrót pokazuje logowanie, a po ponownym logowaniu lista jest pusta.

**Rzeczywiste w Chrome 158.** `pageshow.persisted` miało wartość `true`. Karta wróciła do rozmowy z poprzedniej sesji i wyświetliła nową prywatną wiadomość nadaną podczas pobytu na stronie głównej. Efekt w `useChatConnection.ts` zatrzymuje połączenie przy demontażu komponentu, a przywrócenie dokumentu z pamięci historii zachowało ten komponent.

## Implementacja K2

Programista fullstack, 2026-11-29 (Europe/Warsaw). K2 realizuje poprawkę S05-K1-U01 dla S05-US-007-KA-04. Akceptacja z sekcji „Akceptacja kodu K1” dotyczy poprzedniej wersji.

`ChatApp.tsx` czyści sesję i pokazuje formularz logowania synchronicznie przy `pagehide`. Wyjście anuluje również trwające logowanie, więc opóźniona odpowiedź nie przywraca sesji. `useChatConnection.ts` przy tym samym zdarzeniu zatrzymuje połączenie SignalR, usuwa nasłuchiwanie wiadomości i anuluje pobieranie listy odbiorców. Powtórne sprzątanie korzysta z tego samego mechanizmu. Rozmowa i szkic są stanem zamykanego widoku.

### Próba Wstecz w Chrome

Uruchomiono zbudowanego klienta z ASP.NET Core w Chrome 158, na odrębnym porcie 7491 i w tymczasowej bazie demonstracyjnej, z `Chat:LongPollingOnly=true`. Network pokazał negocjację, żądania GET i POST huba. Sprawdzenie wykorzystało rzeczywistą nawigację w historii dokumentów.

1. Zalogowano A i B, a dla konta B otwarto drugą kartę. Wiadomość ogólna dotarła do wszystkich kart. W pierwszej karcie B wpisano szkic.
2. Pierwsza karta B przeszła do strony głównej odnośnikiem „WebStore”. W czasie tej przerwy A wysłał prywatny wpis do B. Wpis pokazał się w aktywnej karcie B.
3. „Wstecz” przywróciło dokument z pamięci historii (`pageshow.persisted === true`). Już przy `pageshow` widoczny był formularz logowania, a liczba zapisanych wpisów w widoku wynosiła zero. Przed logowaniem karta nie rozpoczęła negocjacji połączenia. Próbę powtórzono z tym samym wynikiem.
4. Po nowym logowaniu pierwsza karta B miała pustą listę i pusty szkic. Obie aktywne karty B odebrały po jednym egzemplarzu kolejnej wiadomości prywatnej.

### Testy i regresja

| Sprawdzenie | Wynik |
| --- | --- |
| Kompilacja i testy `dotnet test WebStore.sln --no-restore --logger 'console;verbosity=minimal'` | TypeScript, Vite i .NET przeszły. Wynik 136/136 testów, bez pominięć. Vite zgłosił istniejące ostrzeżenie o rozmiarze pakietu tabeli Lab4. |
| Logowanie w trakcie opuszczania strony | Wyjście przy wstrzymanej odpowiedzi logowania anulowało próbę. Po użyciu „Wstecz” formularz był gotowy do nowego logowania. |
| Jawne wylogowanie i naturalne wygaśnięcie | Wymagały ponownego logowania. Po ponownym wejściu lista rozmowy była pusta. Próbę wygaśnięcia wykonano z jednominutowym JWT tylko w środowisku testowym. |
| Utrata połączenia bez opuszczenia strony | Restart serwera spowodował automatyczne ponowne połączenie. Szkic pozostał w polu, a kolejny wpis dotarł raz. |

Testowe procesy zatrzymano i usunięto wydzieloną bazę używaną do próby Chrome.

### Identyfikacja dostawy K2

Commit bazowy `843f933ff5f11727380107a064957000d09c4cea`. Dostawa jest w katalogu roboczym. Względem K1 zmieniono `ChatApp.tsx` i `useChatConnection.ts`. Usunięte pliki: brak.

| Plik | SHA-256 |
| --- | --- |
| README.md | 4c8c095567dd6142a63ccb22f6b3efbb61724e30bbc562326a4f7273a4942359 |
| WebStore.DAL/EF/ApplicationDbContext.cs | fd3f913280e2862dda4aa80d90542433a96bfc9a4d41475c92bd48493da36fc6 |
| WebStore.DAL/Migrations/20261129144903_AddChatGroups.cs | 754708c56e09be1e1bb21ee323e0dea60d7d73bdfa3515fb7c0bcfcf1328e1ca |
| WebStore.DAL/Migrations/20261129144903_AddChatGroups.Designer.cs | 7b310209e9cc51fa8f71cfa3278c87a8d31e7ee35022dc11ed1bd355a959f20a |
| WebStore.DAL/Migrations/ApplicationDbContextModelSnapshot.cs | bc918b5552a863a9d02c1dcce2add8e53631b7d60440d9bf96f27f882a87451b |
| WebStore.Model/DataModels/ChatGroup.cs | 671738f97f0862d17a754b1ab59e3d92aef42ade63f5f90e00d556f0c469819b |
| WebStore.Model/DataModels/ChatGroupMember.cs | fe9686e95d355c6df6d7417731beb13d4ef3d9c11bfff2a24c252165b4265592 |
| WebStore.Tests/IntegrationTests/ApiConfigurationTests.cs | 42aa9964d1d070ca43f56d180755ce8ba1ab3ae9f5ef8cc95af5e85aaa5f47f4 |
| WebStore.Tests/IntegrationTests/ChatTests.cs | dbfe276069ccd479a57ff1515ab20b146426673531e2bd74a1f9815d0bdc9250 |
| WebStore.Tests/packages.lock.json | 2a171057bc2545a3465ec1b94475c12b2030f0621ed750355f7b24557a599603 |
| WebStore.Tests/WebStore.Tests.csproj | c84c2c4cea3f21ab4db936862accdb6e1bf87b58677d1a63cf988ebc1d767b85 |
| WebStore.Web/Api/ApiDocumentFilter.cs | a5b4305136ab91efbddf3a0510af0709d3f818de915666dd3c4ae395fb4f7273 |
| WebStore.Web/Chat/ChatAudience.cs | 51a88adfb6e7d00c0e0d615c3a9f8cf1ca9453ead3186fa61e9a3f7f841f5156 |
| WebStore.Web/Chat/ChatHub.cs | 5a703cc44655625562041f5a320c70390c1fb1e60522b0ee81d30e8fdb494999 |
| WebStore.Web/ClientApp/package-lock.json | 28a9d4681a17077a4e49f0002d3b83a01f6ad0be582cb48e85319890fd3ec36d |
| WebStore.Web/ClientApp/package.json | bdbc9161eee3f030c7a5315942750e411fdfecb5f6f5f768b8f9894f052da922 |
| WebStore.Web/ClientApp/src/chat/chat.css | 832594aad7175f320a8c3d2b9d4362f1cf8a7c287559e21eb02e2aab27031a7b |
| WebStore.Web/ClientApp/src/chat/ChatApp.tsx | 62dce0bfdaeef5270eff55958d76c0fc847f391a57e22535e44b05dc3d417bf4 |
| WebStore.Web/ClientApp/src/chat/useChatConnection.ts | 5ece127d8fc0b898a5149260e9fc4fee50dd75bd3224180b75907f4b9fcab5f2 |
| WebStore.Web/ClientApp/src/main.jsx | a9d9d9dc1a702cade42e5d5f4d337ce19c09a01f50c9d26e1196afde68365dbb |
| WebStore.Web/ClientApp/tsconfig.json | d1b94c0d4a82dfb1609e422684a1caffb313316d3649da747540f841ce3c1e8e |
| WebStore.Web/ClientApp/vite.config.js | 87c91abd6941a2495863bb129571b514ab2554183ea8917aad42452aab2ad888 |
| WebStore.Web/Configuration/ApiConfiguration.cs | 35298cc37676de3238fcec7b4f69b1f680ddb6ac8a9eb70b0b1af4e14a3e4743 |
| WebStore.Web/Configuration/ChatDemoData.cs | 28e0c65ee1af8a1342b07abb57beb36c2d1d595f211abd05c32aab7bec9be23c |
| WebStore.Web/Controllers/ChatController.cs | aeaeaf3e283fd2f4fe48cbd119e8813fd436759a91eb78593e157e56ab08b4e1 |
| WebStore.Web/Program.cs | 8f5631f90624497eedd660280a7cacc4267a905e1021239d2b4390256c044e3d |

## Ponowna recenzja K2

2026-11-29, Europe/Warsaw. Recenzent sprawdził zaakceptowane US1 i K2. Zgodne były 26/26 skrótów plików oraz SHA-256 lokalnego PDF. Dwie zmiany względem K1 obejmują cykl życia sesji i połączenia w przeglądarce.

**Wynik `ZGODNE`.** K2 spełnia wszystkie 33 kryteria US1. Usterka S05-K1-U01 została zamknięta, a zdalna gałąź potwierdziła oddanie.

### Wykonane sprawdzenia

- `dotnet test WebStore.sln --no-restore --logger 'console;verbosity=minimal'` przebudowało .NET i klienta, wykonało kontrolę TypeScript i dało 136/136 testów bez pominięć. Vite zgłosił istniejące ostrzeżenie o rozmiarze pakietu tabeli Lab4.
- Sprawdzono Chrome 158 z klientem udostępnionym przez ASP.NET Core oraz z Vite i proxy HTTPS weryfikującym certyfikat. Użyto oddzielnych sesji i tymczasowych baz demonstracyjnych. Uruchomienia seeda w tej samej bazie dały 3 konta, 2 grupy i 4 członkostwa.
- W Long Polling potwierdzono trzy tryby dostawy i izolację odbiorców. Po „Wstecz” ustalono `pageshow.persisted === true`, obecność logowania i zero wpisów. Wylogowanie oraz naturalne wygaśnięcie testowego JWT także prowadziły do ponownego logowania.
- W WebSocket powtórzono trzy tryby i izolację odbiorców, sprawdzono ramki w Network, punkt przerwania w Sources oraz automatyczne i ręczne ponowienie połączenia. Po ponowieniu szkic został zachowany, a karta dostała tylko nową wiadomość grupową.
- Przy ocenie migracji, izolacji od bazy Lab4 i punktu przerwania C# uwzględniono dowody niezależnej recenzji K1. Powtórzono testy automatyczne, a sumy plików tych obszarów potwierdziły ich zgodność z K1. Procesy recenzji zatrzymano, a jej bazy i pliki tymczasowe usunięto.

### Kryteria akceptacji K2

| Kryterium | Wynik | Dowód |
| --- | --- | --- |
| S05-US-001-KA-01 | `SPEŁNIONE` | Nawigację „Czat” potwierdzono w recenzji K1. Bezpośrednie wejście i pełne odświeżenie K2 pokazały polski formularz, a po logowaniu rozmowę. |
| S05-US-001-KA-02 | `SPEŁNIONE` | Zbudowany klient wysyłał przez `/chatHub` w ASP.NET Core. Klient Vite wysyłał przez proxy HTTPS z zaufanym certyfikatem. |
| S05-US-001-KA-03 | `SPEŁNIONE` | Kontrola TypeScript obejmuje czat. Pliki nawigacji, widoki Lab3 i Lab4 są zgodne z K1. Powtórzono regresję HTTP ochrony Lab4. |
| S05-US-002-KA-01 | `SPEŁNIONE` | Chrome pokazał błąd logowania i przyjął poprawne dane konta bez roli Admin. |
| S05-US-002-KA-02 | `SPEŁNIONE` | Testy HTTP potwierdziły 401 dla listy i negocjacji bez ważnego JWT oraz 403 w API produktów bez roli Admin. |
| S05-US-002-KA-03 | `SPEŁNIONE` | Etykieta osoby zawiera imię, nazwisko i ID. Projekcję oraz odpowiedzi bez e-maila i danych uwierzytelniających sprawdzono w testach HTTP i przeglądzie DTO. |
| S05-US-002-KA-04 | `SPEŁNIONE` | Hub ustala autora z tokenu i bazy. Testy odrzuciły zablokowane konto. Brak rekordu uruchamia tę samą odmowę w kodzie. |
| S05-US-003-KA-01 | `SPEŁNIONE` | Formularz K2 obsłużył wszystkie tryby i listy adresatów. Walidację braku wyboru sprawdzono w K1, a odpowiadający jej fragment formularza pozostał identyczny. |
| S05-US-003-KA-02 | `SPEŁNIONE` | Chrome odrzucił białe znaki, a testy huba WebSocket i Long Polling sprawdziły również pustą treść, 1001 znaków i poprawne granice 1 oraz 1000. |
| S05-US-003-KA-03 | `SPEŁNIONE` | Chrome wyświetlił autora, rodzaj adresata i literalne `<>&`. Reprezentacja w DOM miała zakodowane znaki. |
| S05-US-003-KA-04 | `SPEŁNIONE` | Przebieg poprawnego nadania, odmowy i zachowania szkicu sprawdzono w K1. K2 utrzymuje obsługę formularza i przechodzi ponowione testy walidacji oraz dostawy. |
| S05-US-004-KA-01 | `SPEŁNIONE` | W obu transportach trzy różne konta zobaczyły po jednym wpisie ogólnym. |
| S05-US-004-KA-02 | `SPEŁNIONE` | Testy dwóch transportów oraz próby nowych połączeń potwierdziły stan ulotny i dostawę kolejnych wiadomości do aktualnych kart. |
| S05-US-005-KA-01 | `SPEŁNIONE` | A i aktywne karty B otrzymały prywatny wpis raz. Połączone C go nie otrzymało. |
| S05-US-005-KA-02 | `SPEŁNIONE` | Powtórzone testy huba odrzuciły nieznane ID i potwierdziły brak odrzuconego wpisu w następnym odczycie. |
| S05-US-005-KA-03 | `SPEŁNIONE` | Ponowione testy na obu transportach sprawdziły prywatną wiadomość do nieobecnego B i jego późniejsze połączenie. UI zachowuje komunikat ograniczający dostawę do aktualnych połączeń. |
| S05-US-006-KA-01 | `SPEŁNIONE` | Powtórzony test SQL potwierdził zachowanie kont i produktów przy migracji. Ograniczenie klucza złożonego jest zgodne z K1. |
| S05-US-006-KA-02 | `SPEŁNIONE` | API zwraca grupy bieżącego użytkownika. Przypadek konta bez grup zweryfikowano w recenzji K1 i potwierdzono zgodność jego obsługi w K2. |
| S05-US-006-KA-03 | `SPEŁNIONE` | A+B otrzymali wiadomość grupową w obu transportach. C z grupy B+C otrzymał tylko wpis ogólny. |
| S05-US-006-KA-04 | `SPEŁNIONE` | Ponowione testy odrzuciły obcą grupę i odebranie uprawnienia w trakcie sesji. Nieistniejąca grupa prowadzi do tej samej odmowy. |
| S05-US-007-KA-01 | `SPEŁNIONE` | Obserwowano etykiety stanów, blokadę wysyłania podczas rozłączenia i zachowany szkic. |
| S05-US-007-KA-02 | `SPEŁNIONE` | Restart serwera uruchomił automatyczne łączenie. Po wyczerpaniu prób w osobnym scenariuszu „Połącz ponownie” przywróciło dostawę grupową. |
| S05-US-007-KA-03 | `SPEŁNIONE` | Po ponowieniu karta otrzymała tylko wpis nadany po przywróceniu połączenia. Po pełnym odświeżeniu i logowaniu lista była pusta. |
| S05-US-007-KA-04 | `SPEŁNIONE` | Long Polling przy „Wstecz” przywrócił dokument z pamięci historii z formularzem logowania. Nowa rozmowa miała pustą listę i szkic. Wylogowanie i wygaśnięcie JWT przeszły. |
| S05-US-008-KA-01 | `SPEŁNIONE` | Wydzielony seed z README przygotował trzy działające konta bez roli Admin. |
| S05-US-008-KA-02 | `SPEŁNIONE` | Restart seeda pozostawił 3 konta, 2 grupy i 4 członkostwa. Dowód zachowania bazy Lab4 z recenzji K1 dotyczy tego samego seeda i migracji. |
| S05-US-008-KA-03 | `SPEŁNIONE` | Próby korzystały z wydzielonych baz i lokalnych wartości środowiska, zgodnie z README. |
| S05-US-009-KA-01 | `SPEŁNIONE` | Chrome Network potwierdził negocjację, WebSocket 101 z ramkami wysłania i odbioru oraz osobną dostawę przez GET i POST przy Long Polling. |
| S05-US-009-KA-02 | `SPEŁNIONE` | W K2 punkt przerwania w TSX pokazał treść, tryb i ID. Punkt przerwania C# z recenzji K1 dotyczy huba o tej samej sumie SHA-256. |
| S05-US-009-KA-03 | `SPEŁNIONE` | README i wyniki prób opisują kroki, transporty, miejsca zatrzymania i zaobserwowaną dostawę przy użyciu danych demonstracyjnych. |
| S05-US-010-KA-01 | `SPEŁNIONE` | README opisuje uruchomienie i migrację. Build, TypeScript i 136 testów przeszły. |
| S05-US-010-KA-02 | `SPEŁNIONE` | Niezależna regresja pokryła trzy rodzaje dostawy w obu transportach, izolację, odrzucane żądania i utratę połączenia. |
| S05-US-010-KA-03 | `SPEŁNIONE` | `git ls-remote origin refs/heads/main` potwierdziło commit `2efe767cd7bb6b98204a71898691e5dbd8a0cbe6` z 26 zweryfikowanymi plikami dostawy i raportem sprintu. Oryginał PDF ma zgodną lokalizację oraz SHA-256 i pozostaje w folderze Laboratorium. |

### Ponowne sprawdzenie S05-K1-U01

Przy Long Polling konto B miało dwie aktywne karty. Pierwsza przeszła z rozmowy na stronę główną. A nadał prywatny wpis do B, który odebrała druga karta. „Wstecz” przywróciło pierwszy dokument z pamięci historii. Już w `pageshow` widoczny był formularz logowania, liczba wpisów wynosiła zero i karta nie rozpoczęła nowej negocjacji przed zalogowaniem. Po zalogowaniu rozmowa i szkic były puste, a nowa wiadomość prywatna pojawiła się po jednym razie w każdej połączonej karcie B.

## Stan przekazania

Sprint-05 zakończono po ponownej recenzji i publikacji K2 na `origin/main`. [Commit dostawy K2](https://github.com/Buczu0/zpi/commit/2efe767cd7bb6b98204a71898691e5dbd8a0cbe6).
