# Sprint 02 — Web API aplikacji WebStore

## Metryka

| Pole | Wartość |
| --- | --- |
| Sprint | `sprint-02` / Lab2 |
| Data rozpoczęcia analizy | 2026-11-21, strefa `Europe/Warsaw` |
| Etap | `ZAKONCZONY` |
| Aktywna rola | Brak |
| Wersja user stories | `US1` — komplet S02-US-001–010, 40 kryteriów; zaakceptowana 2026-11-21 |
| Wersja kodu | `K2` — zaakceptowana i opublikowana 2026-11-21, wynik recenzji `ZGODNE` |
| Źródło wymagań | `wymagania funkcjonalne/sprint-02/ZPI_N_Lab2.pdf`, 13 stron |
| SHA-256 źródła | `a9167746574a787dd57be907114bb211ac9df457268afd0ad2e4f56c1874d72c` |
| Pochodzenie źródła | Kopia pliku wskazanego przez lidera: `../Laboratorium/ZPI_N_Lab2.pdf`; oryginał zachowany. |
| Podstawa kodu | `main`, commit `20963dc78759fb607c536b6c133bf02135df9d97`; zaakceptowana dostawa K2 sprintu-01 |
| Commit kodu K2 | `7bfdd0371b57a82521c88c63b23e0c1631b1648f` na `origin/main` |

Przeczytano wszystkie strony PDF oraz obejrzano tabele i ilustracje na s. 3 i 9–12, w tym konfigurację proxy, widoki Swaggera, logowanie i nagłówek Bearer. Numeracja źródeł oznacza strony PDF liczone od 1.

## Ustalenia i akceptacje lidera

Polecenie lidera z 2026-11-21: „Przeanalizuj czy zostało wykonane Lab1- sprint01 i jeśli się zgada to przejdziemy do Lab2 czyli sprintem02, więc wykonaj to dla mnie”. Obejmuje kontrolę Lab1 i rozpoczęcie kolejnego sprintu zgodnie z sekwencją projektu; nie zastępuje akceptacji nowych user stories.

Kontrola wejścia została zakończona przez recenzenta przed przejściem do analizy: K2 ma 80/80 zgodnych sum plików, niezmieniony PDF Lab1, kompilację bez błędów i ostrzeżeń oraz świeży wynik 83/83 testów, w tym 6 SQL Server. Dosłano końcowy raport; zdalne `main` wskazuje `20963dc78759fb607c536b6c133bf02135df9d97`. Szczegóły są w [raporcie sprintu-01](../sprint-01/sprint.md). Wynik Lab1 pozostaje `ZGODNE` dla jego zaakceptowanego zakresu, z udokumentowanymi odstępstwami od przykładów PDF.

Obowiązują wcześniejsze ustalenia projektu: język polski, .NET 10 i React/Vite, poprawiony AutoMapper z kluczem w środowisku, repozytorium `Buczu0/zpi` oraz gałąź `main`.

Decyzje otrzymane 2026-11-21 (Europe/Warsaw), lider: użytkownik projektu. Zastępują niejednoznaczne wskazania PDF i są włączone do zakresu US1.

| ID | Obowiązujące rozstrzygnięcie | Dokładna odpowiedź lidera |
| --- | --- | --- |
| D01 | Zakres: JWT, pięć biznesowych API, Swagger i testy; bez nowych ekranów React. | „Tak — API, Swagger i testy; bez nowych ekranów (zalecane)” |
| D02 | DELETE wyłącznie produktu bez powiązań ProductStock i OrderProduct. Pozostałe zasoby nie mają DELETE. | „Usuwanie tylko produktów bez powiązań; pozostałe zasoby bez DELETE (zalecane)” |
| D03 | Wszystkie operacje pięciu biznesowych API dostępne wyłącznie dla roli Identity `Admin`. Inne role i użytkownicy bez tej roli nie mają dostępu. | „Tylko rola Admin; pozostali bez dostępu w tym sprincie (zalecane)” |
| D04 | Doprecyzowania P01–P06 są zaakceptowane, w tym kontrakt logowania/HTTP, baza, konto lokalne, HTTPS i operacje przypisań. | „Akceptuję P01–P06 jako doprecyzowania wymagań (zalecane)” |

**Akceptacja P01–P06: otrzymana** w powyższej odpowiedzi. **Akceptacja US1: otrzymana 2026-11-21 (Europe/Warsaw), lider: użytkownik projektu.** Dokładna wiadomość: „Akceptuję US1 sprintu-02. Rozpocznij implementację jako programista fullstack.” Zakres: S02-US-001–010, wszystkie 40 kryteriów, D01–D04 i P01–P06.

**Akceptacja K1** — 2026-11-21 (Europe/Warsaw), lider projektu. Dokładna wiadomość: „Tak, akceptuję kod K1 sprintu-02. Przejdź do recenzji.” Decyzja obejmuje dostawę opisaną bazowym commitem i manifestem 35 plików w tym raporcie.

**Akceptacja K2** — 2026-11-21 (Europe/Warsaw), lider projektu. Dokładna wiadomość: „Tak, akceptuję kod K2 sprintu-02. Przejdź do ponownej recenzji.” Decyzja obejmuje dostawę z manifestu 36 plików.

## Wnioski z PDF i stan aplikacji

Wymagany rezultat Lab2 to kontrolery HTTP wykorzystujące autonomiczne usługi Lab1, logowanie z tokenem JWT oraz dokumentacja i możliwość wywołań w Swaggerze. Zadanie na s. 13 wymienia `OrderApiController`, `InvoiceApiController`, `StoreApiController` i `AddressApiController`, poza pokazanymi wcześniej `AccountApiController` i `ProductApiController`. Kontrolery przyjmują i walidują dane, wywołują usługi i zwracają odpowiedź; reguły biznesowe pozostają w usługach.

| Obszar | Stan po Lab1 | Praca dla Lab2 |
| --- | --- | --- |
| Pięć usług, VM, DI i reguły domenowe | Istnieją, zaakceptowane i przetestowane | Wykorzystać przez kontrolery, zachować reguły i regresje. |
| Identity i model użytkowników | Istnieją; brak publicznego logowania i kont startowych | Dostarczyć logowanie e-mailem, JWT i lokalne konto Admin według D03/P02/P03. |
| API i obsługa błędów HTTP | Brak biznesowych kontrolerów | Dodać sześć kontrolerów konkretnych i wspólną bazę. |
| Usuwanie produktu | Nie istnieje; powiązania blokują usuwanie w SQL | Rozszerzyć usługę i API o usunięcie produktu bez powiązań, zgodnie z D02/P05. |
| Swagger i JWT | Nie są skonfigurowane | Dodać dokumentację API, tokeny i weryfikację dostępu. |
| React/Vite | Polska strona startowa, bez proxy | Zachować stronę bez nowych ekranów; wydzielić `/api` i `/swagger` od obsługi SPA. |
| Testy | 83 testy, w tym 6 SQL | Dodać scenariusze HTTP i uwierzytelniania; zachować wszystkie dotychczasowe. |

Instrukcje klikania w Postmanie oraz zrzuty przykładowych kont nie są zgodą na zmianę ustawień komputera, wyłączenie weryfikacji certyfikatów ani utworzenie kont z pokazanym hasłem. `WeatherForecast.cs` i `WeatherForecastController.cs` wskazane do usunięcia na s. 3 już nie występują w projekcie. Omówienie metod HTTP na s. 3 nie oznacza obowiązku dodania PATCH, HEAD, TRACE lub CONNECT do każdego zasobu.

## Otwarte pytania i blokady

Brak.

## Uzgodnione doprecyzowania — P01–P06

### P01 — kontynuacja środowiska i uruchomienie

Zachowujemy .NET 10, React/Vite i obecne usługi. Zależności JWT, NewtonsoftJson i Swagger dobiera programista w wersjach zgodnych z .NET 10 oraz utrwala w plikach lock. NewtonsoftJson pozostaje zgodny z instrukcją; odpowiedzi korzystają z VM zamiast serializacji grafu encji. Plik i klasa ustawień mają jednolitą nazwę `JwtOptionsVm`.

Uzgodnione odstępstwo od s. 4: zachować bazę `WebStore` i klucz konfiguracji `ConnectionStrings:WebStore`, bez zmiany nazwy na `{imię_nazwisko}AppDb` ani ponownego tworzenia schematu. Ewentualne zmiany schematu wymagają nowej migracji. Konfiguracja środowiskowa bazy i AutoMappera działa nadal.

Serwer otrzymuje profil HTTPS na `https://localhost:7080` z lokalnym certyfikatem deweloperskim; HTTP na 5080 przekierowuje do HTTPS. Instrukcja opisuje przygotowanie certyfikatu, nie wyłącza globalnej weryfikacji TLS. React produkcyjny i API są pod wspólnym adresem; Vite przekazuje `/api` i `/swagger` do tego serwera. Nie wprowadzamy ogólnego zezwolenia CORS dla dowolnych originów.

### P02 — kontrakt logowania i tokenu

`POST /api/AccountApi/Login` przyjmuje formularz `multipart/form-data` z polami `Login` i `Password`, zgodnie z przykładami Swaggera. **Login oznacza e-mail** wyszukiwany przez Identity. Uzgodnione ograniczenia z przykładu: Login 6–50 znaków i poprawny adres e-mail, Password 6–100 znaków; oba pola wymagane. Przy wyszukiwaniu e-maila ignorowane są zewnętrzne spacje i wielkość liter, hasło nie jest modyfikowane. Logowanie nie wymaga zgodności UserName z e-mailem.

Poprawne dane dają 200 i obiekt `access_token` oraz `expires_in`. Dla zgodności z PDF `expires_in` oznacza **datę wygaśnięcia w UTC w ISO 8601 z końcowym Z**, a nie liczbę sekund. Niepoprawny formularz daje 400, nieistniejące konto i błędne hasło ten sam komunikat 401. Konta z niejednoznacznym, powtórzonym e-mailem nie otrzymują tokenu; lokalne przygotowanie konta kontroluje unikalność i zgłasza konflikt bez zmiany istniejących użytkowników.

Token ćwiczeniowy jest podpisany HS256, zawiera identyfikator użytkownika (`sub`), e-mail/nazwę, role Identity, `iss`, `aud`, `iat`, `nbf`, `exp` i `jti`. Domyślna ważność wynosi 20 minut; czas pochodzi z UTC. Weryfikowane są podpis, wystawca, odbiorca i ważność, z tolerancją czasu 0 sekund. To uzgodnione doprecyzowanie względem przykładu wyłączającego część walidacji i dopuszczającego dodatkowe 5 minut. Brak odświeżania tokenu i publicznej rejestracji w tym sprincie.

Logowanie wydaje wyłącznie token, bez ustanawiania sesji cookie. API rozpoznaje `Authorization: Bearer …`; nie przekierowuje do strony logowania. Hasła, tokeny i klucz podpisu nie trafiają do logów. Klucz jest dostarczany przez `JwtOptions__SecretKey`, losowy i mający co najmniej 32 bajty po kodowaniu UTF-8; nie kopiujemy klucza przykładowego z PDF. Brak wymaganych ustawień lub niepoprawna konfiguracja powoduje czytelny błąd startu bez ujawnienia sekretów.

### P03 — lokalne konto umożliwiające sprawdzenie

Ponieważ Lab1 nie dostarcza kont aplikacji, uzgodniono jawne, opcjonalne przygotowanie jednego konta w środowisku Development, włączane przez `Bootstrap__Enabled=true`. E-mail i hasło pochodzą ze zmiennych `Bootstrap__Email` i `Bootstrap__Password`, imię i nazwisko z `Bootstrap__FirstName` i `Bootstrap__LastName`. Nowe konto ma UserName równy e-mailowi, datę rejestracji w UTC oraz typ bazowy `User`; otrzymuje rolę Identity `Admin` zgodnie z D03.

Uruchomienie z wyłączoną opcją nie tworzy kont ani ról. Ponowne przygotowanie nie duplikuje konta, nie resetuje hasła i nie podnosi uprawnień napotkanego innego konta; kolizja zgłasza problem. Środowisko Production odrzuca włączone przygotowanie. Nie ma hasła domyślnego, stałego konta demonstracyjnego ani sekretów w Git. Dla nowych kont zachowujemy istniejącą domyślną politykę haseł Identity; walidacja logowania nie zmienia tej polityki. Automatyczne testy otrzymują odizolowane konta i bazy.

### P04 — trasy, odpowiedzi i granice odpowiedzialności

Zachowujemy nazwy kontrolerów z zadania i ścieżki wynikające z `api/[controller]`: `/api/ProductApi`, `/api/OrderApi`, `/api/InvoiceApi`, `/api/StoreApi`, `/api/AddressApi`. Nie kopiujemy rozbieżnych ścieżek `/api/SubjectApi` i `/api/Address` ze zrzutów, które ilustrują wywołania innych przykładów.

Każdy zasób ma `GET` listy, `GET /{id}` oraz `POST` i `PUT` pod adresem głównym, zgodnie ze strukturą przykładu. POST przyjmuje Id null/0 i tworzy; dodatnie Id w POST jest odrzucane. PUT wymaga dodatniego Id w ciele i aktualizuje istniejący rekord; null/0 jest odrzucane. To uzgodnione rozdzielenie operacji HTTP, bez zmiany kontraktu AddOrUpdate w istniejących usługach. W tym sprincie brak publicznych predykatów, filtrów wyszukiwania i paginacji; listy są uporządkowane jak w Lab1.

| Sytuacja | Uzgodniona odpowiedź |
| --- | --- |
| Lista lub istniejący rekord | 200 + odpowiedni VM; lista bez danych to `[]` |
| Utworzenie | 201 + VM i Location prowadzący do GET utworzonego rekordu |
| Aktualizacja | 200 + aktualny VM |
| Usunięcie produktu | 204 bez treści; brak rekordu 404; konflikt powiązań 409 |
| Brak rekordu odczytu/aktualizacji albo wskazanej referencji | 404 |
| Nieprawidłowy JSON, brak wymaganych danych, Id <= 0 w ścieżce, błędy wartości | 400 |
| Konflikt reguły domenowej, np. edycja zafakturowanego zamówienia | 409 |
| Brak/nieprawidłowy/wygasły token | 401; chroniony zasób zwraca wyzwanie Bearer |
| Poprawny token użytkownika bez roli Admin na biznesowym API | 403 |
| Nieoczekiwana awaria | 500 z ogólnym komunikatem, szczegóły dostępne tylko w logach serwera |

Błędy mają format ProblemDetails / ValidationProblemDetails z opisami po polsku; nie ujawniają stosu wywołań ani danych połączenia. Dla 204 brak body; nie wymuszamy JSON na pustych odpowiedziach uwierzytelniania. Nieznana ścieżka `/api/*` zwraca odpowiedź HTTP 404, a nie stronę React. Identyfikator nieliczbowy nie pasuje do trasy i daje 404. Usługi zachowują reguły i wyjątki Lab1, warstwa HTTP tłumaczy je na odpowiedzi bez dublowania obliczeń domenowych.

### P05 — uzupełniające operacje istniejących usług

Udostępniamy również istniejące przypisania, zgodnie z zaakceptowanym doprecyzowaniem zadania z s. 13:

- `PUT /api/StoreApi/{storeId}/employees/{employeeId}` wywołuje AssignEmployee i zwraca 204; brak/niewłaściwy typ pracownika lub brak sklepu daje 404, niepoprawne ID 400.
- `PUT /api/AddressApi/customer/{customerId}/defaults` przyjmuje `billingAddressId` i `shippingAddressId` jako opcjonalne ID, wywołuje SetCustomerAddresses i zwraca 200 + CustomerAddressesVm. Null czyści wskazanie; cudzy adres daje 409, brakujący 404, bez częściowych zmian.

Podstawowe VM i reguły P01–P09 Lab1 pozostają w mocy. Zgodnie z D02 dodajemy `DELETE /api/ProductApi/{id}`: usunięcie blokuje każdy rekord ProductStock (również z ilością 0) lub OrderProduct; Supplier i Category są referencjami produktu i nie blokują usunięcia samego produktu. Usługa usuwa tylko produkt, atomowo; powiązania i historia pozostają nienaruszone. Pozostałe zasoby nie mają DELETE. Nie wprowadzamy ukrywania produktów ani zmian reguł usuwania innych encji.

### P06 — zakres Swaggera, sprawdzeń i oddania

Swagger w Development jest dostępny pod `/swagger/index.html`, dokument pod `/swagger/v1/swagger.json`, opis `WebStore API v1`; obsługuje schemat Bearer i wykonanie scenariusza login → token → zasób. Dokumentacja przedstawia modele, wymagane pola, odpowiedzi i właściwe zabezpieczenia. W Production Swagger jest wyłączony. Instrukcja podaje sposób sprawdzenia również klientem HTTP bez obowiązku instalacji Postmana.

Testy HTTP sprawdzają rzeczywisty przebieg routingu, walidacji, uwierzytelniania, autoryzacji i usług; nie ograniczają się do bezpośredniego wywołania metod kontrolerów. Obejmują wszystkie operacje w zaakceptowanym zakresie, błędne formularze/JSON, brak danych, brak rekordu, konflikty, token z błędnym podpisem/wystawcą/odbiorcą, wygaśnięcie oraz Admin i użytkowników bez tej roli. Testy relacyjne i usuwania używają własnych baz SQL, zachowując izolację Lab1. Wszystkie dotychczasowe 83 testy muszą nadal przechodzić.

Po akceptacji US1 następują implementacja, akceptacja kodu, recenzja i dopiero oddanie do istniejącego `origin/main`, bez force push. Instrukcja uruchomienia opisuje ustawienia i przykładowe wywołania bez rzeczywistych sekretów.

Podstawy techniczne uzgodnionych poprawek: [walidacja JWT i odpowiedzi 401/403 — Microsoft](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0), [odpowiedzi kontrolerów — Microsoft](https://learn.microsoft.com/en-us/aspnet/core/web-api/action-return-types?view=aspnetcore-10.0). Wybór zakresu, polityki kont i szczegółów kontraktu wynika z decyzji D01–D04, a nie z przypisania tym źródłom dodatkowych wymagań biznesowych.

### Uprawnienia wynikające z D03

| Zasób / operacja | Anonimowy lub niepoprawny token | Poprawny token bez Admin | Poprawny token z Admin |
| --- | --- | --- | --- |
| Logowanie | Dostępne, wynik zależy od formularza | Dostępne | Dostępne |
| Wszystkie GET/POST/PUT pięciu biznesowych API | 401 | 403 | Dozwolone z walidacją domenową |
| DELETE produktu | 401 | 403 | Dozwolone według D02/P05 |
| Przypisanie pracownika i adresów domyślnych | 401 | 403 | Dozwolone według P05 |
| Swagger i strona React w Development | Dostępne | Dostępne | Dostępne |

Typ domenowy Customer, Supplier lub StationaryStoreEmployee nie nadaje uprawnień administracyjnych. Decyduje rola Identity `Admin` zawarta w ważnym tokenie. Nie ma publicznego odczytu produktów ani dostępu klienta do własnych zamówień w tym sprincie.

## User stories — US1

Kryteria obejmują wymagania PDF, decyzje D01–D04 oraz uzgodnione P01–P06. Cały zakres US1 został zaakceptowany przez lidera i stanowi podstawę implementacji.

### S02-US-001 — uruchamialna warstwa HTTP

**Opis techniczny:** połączyć API z istniejącą aplikacją, aby klient mógł wywoływać usługi Lab1 przez HTTP.

**Źródło:** PDF s. 3–6, 8–9; P01/P04, D01/D04. **Zależności:** K2 Lab1.

- **S02-US-001-KA-01:** aplikacja korzysta z dotychczasowej solucji .NET 10, DI, bazy i pięciu usług; kompilacja obejmuje klienta React.
- **S02-US-001-KA-02:** istnieje wspólny BaseApiController z ApiController, loggerem i mapperem oraz sześć konkretnych kontrolerów wymienionych w PDF, z trasami P04.
- **S02-US-001-KA-03:** routing API, Swagger i React nie przechwytują wzajemnie swoich żądań; nieistniejące API daje 404, a strona startowa pozostaje dostępna.
- **S02-US-001-KA-04:** profil HTTPS i proxy Vite działają według P01; brak wymaganych ustawień JWT zgłaszany jest przed przyjęciem żądań.

### S02-US-002 — logowanie i uzyskanie tokenu

**Opis:** jako posiadacz konta chcę zalogować się i otrzymać token, aby wywoływać API w granicach przyznanych uprawnień.

**Źródło:** PDF s. 4–7, 10–12; P02/P03, D03/D04. **Zależności:** S02-US-001.

- **S02-US-002-KA-01:** poprawny formularz istniejącego użytkownika zwraca token i czas wygaśnięcia według P02, bez sesji cookie.
- **S02-US-002-KA-02:** brak lub niepoprawny format pól daje 400, błędne dane logowania jednolite 401; przypadek UserName różnego od e-maila działa zgodnie z P02.
- **S02-US-002-KA-03:** token ma wymagane claims i podpis; po upływie ważności nie daje dostępu. Sprawdzenia korzystają z kontrolowanego zegara, bez oczekiwania 20 minut.
- **S02-US-002-KA-04:** opcjonalne konto lokalne można przygotować według P03; powtórzenie nie duplikuje konta ani nie zmienia hasła, a wyłączona opcja nie dodaje danych.
- **S02-US-002-KA-05:** żaden badany scenariusz logowania nie ujawnia hasła, tokenu ani klucza w logach; brak klucza uniemożliwia start z czytelną informacją.

### S02-US-003 — egzekwowanie dostępu do API

**Opis:** jako właściciel systemu chcę, aby serwer egzekwował ustalone uprawnienia, aby dane i operacje były dostępne właściwym użytkownikom.

**Źródło:** PDF s. 6, 10–12; P02/P04, D03. **Zależności:** S02-US-001/002.

- **S02-US-003-KA-01:** logowanie jest dostępne bez tokenu; każde biznesowe API wymaga ważnego tokenu z rolą Admin, zgodnie z tabelą uprawnień.
- **S02-US-003-KA-02:** brak tokenu oraz błędny podpis, wystawca, odbiorca lub czas ważności dają 401 bez wywołania operacji zapisu.
- **S02-US-003-KA-03:** Admin może wykonać każdą operację biznesową po spełnieniu jej reguł; konto bez roli Admin oraz konto z inną rolą otrzymują 403 dla odczytów, zapisów, usuwania i przypisań. Odmowa nie zmienia danych.
- **S02-US-003-KA-04:** API nie przyznaje dostępu na podstawie samego cookie ani danych o roli przesłanych w ciele żądania; brak przekierowań do strony logowania.

### S02-US-004 — produkty przez API

**Opis:** jako uprawniona osoba chcę odczytywać i utrzymywać produkty przez HTTP, aby katalog był dostępny dla klientów API.

**Źródło:** PDF s. 7–10; P04/P05, D02/D04; Lab1 S01-US-006/007. **Zależności:** S02-US-001/003.

- **S02-US-004-KA-01:** GET listy i pojedynczego produktu zwraca ProductVm ze stanem ilościowym; zachowuje kolejność i wartości Lab1, a nieznane ID daje 404.
- **S02-US-004-KA-02:** POST i PUT tworzą/aktualizują produkt zgodnie z P04, zwracając właściwy VM i status; naruszenia walidacji Lab1 są odrzucane bez częściowego zapisu.
- **S02-US-004-KA-03:** DELETE istniejącego produktu bez ProductStock i OrderProduct zwraca 204; kolejne GET i DELETE tego ID zwracają 404, lista nie zawiera produktu. Dostawca i kategoria nie są usuwani.
- **S02-US-004-KA-04:** aktualizacja produktu nie zmienia stanów ani historycznych cen zamówień; potwierdzają to testy usług i odczyt przez HTTP.
- **S02-US-004-KA-05:** DELETE produktu mającego dowolny ProductStock (także z ilością 0) lub OrderProduct daje 409; produkt, powiązania i historia pozostają niezmienione. Ta sama reguła jest egzekwowana bezpośrednio w usłudze i sprawdzona na SQL Server.

### S02-US-005 — zamówienia przez API

**Opis:** jako uprawniona osoba chcę zapisywać i odczytywać zamówienia przez HTTP, aby korzystać z ich istniejących reguł bez bezpośredniego dostępu do bazy.

**Źródło:** PDF s. 13; P04, D02/D04; Lab1 S01-US-008. **Zależności:** S02-US-001/003.

- **S02-US-005-KA-01:** GET listy/id, POST i PUT wywołują OrderService i zwracają OrderVm ze wszystkimi pozycjami; brak ID i błędne dane mają odpowiedzi P04.
- **S02-US-005-KA-02:** przykład 2 × 10 + 1 × 5 daje 25; klient nie narzuca cen ani sumy; aktualizacja zachowuje datę zamówienia i zastępuje pozycje według Lab1.
- **S02-US-005-KA-03:** aktualizacja zafakturowanego zamówienia daje 409 i nie zmienia danych; brak produktu/klienta oraz niepoprawne pozycje dają uzgodnione błędy, bez zapisu częściowego.

### S02-US-006 — faktury przez API

**Opis:** jako uprawniona osoba chcę wystawiać i odczytywać faktury przez HTTP, aby rozliczać zestaw zamówień zgodnie z regułami Lab1.

**Źródło:** PDF s. 13; P04, D02/D04; Lab1 S01-US-009. **Zależności:** S02-US-001/003/005.

- **S02-US-006-KA-01:** GET listy/id, POST i PUT wywołują InvoiceService i zwracają InvoiceVm; kwoty 25 i 15 dają fakturę 40 dla jednego klienta.
- **S02-US-006-KA-02:** różni klienci, ponowne fakturowanie, zmiana zestawu zamówień i powtórzony numer dają 409; nieistniejące zamówienie 404, błędne wartości 400, bez częściowych przypisań.
- **S02-US-006-KA-03:** aktualizacja nagłówka zachowuje zestaw zamówień i kwotę; nieznane ID daje 404.

### S02-US-007 — sklepy i personel przez API

**Opis:** jako uprawniona osoba chcę utrzymywać sklepy i przypisania pracowników przez HTTP, aby udostępnić istniejącą funkcjonalność klientom API.

**Źródło:** PDF s. 13; P04/P05, D02/D04; Lab1 S01-US-010. **Zależności:** S02-US-001/003.

- **S02-US-007-KA-01:** GET listy/id, POST i PUT wywołują StoreService; wyniki zawierają nazwę, adresy i identyfikatory personelu, również puste kolekcje.
- **S02-US-007-KA-02:** przypisanie przenosi istniejącego pracownika do istniejącego sklepu według P05 i daje 204; nowe przypisanie jest widoczne w odczycie.
- **S02-US-007-KA-03:** nieistniejący sklep/pracownik, niewłaściwy typ użytkownika i pusta nazwa są odrzucane z odpowiedziami P04/P05, bez zmiany danych.

### S02-US-008 — adresy i adresy domyślne przez API

**Opis:** jako uprawniona osoba chcę zapisywać adresy i wskazania klienta przez HTTP, aby zapewnić zgodne dane adresowe w aplikacjach korzystających z API.

**Źródło:** PDF s. 12–13; P04/P05, D02/D04; Lab1 S01-US-011. **Zależności:** S02-US-001/003/007.

- **S02-US-008-KA-01:** GET listy/id, POST i PUT wywołują AddressService; zwracają AddressVm z dokładnie jednym właścicielem.
- **S02-US-008-KA-02:** zmiana właściciela jest odrzucana jako 409; brak właściciela, dwaj właściciele i błędne pola jako 400, brakujące referencje jako 404.
- **S02-US-008-KA-03:** operacja adresów domyślnych działa według P05, pozwala na ten sam własny adres i wyczyszczenie przez null; cudzy lub nieistniejący adres nie powoduje częściowej zmiany.

### S02-US-009 — dokumentacja i ręczne wywołanie API

**Opis:** jako osoba integrująca aplikację chcę odczytać dokumentację i wykonać wywołania w Swaggerze, aby poznać kontrakt oraz sprawdzić logowanie i pracę z danymi.

**Źródło:** PDF s. 5, 8–12; P01/P06, D01/D04. **Zależności:** S02-US-001–008.

- **S02-US-009-KA-01:** Swagger przedstawia sześć grup kontrolerów, pełen zatwierdzony zestaw operacji, schematy VM, wymagane pola i możliwe statusy.
- **S02-US-009-KA-02:** użytkownik uzyskuje token przez formularz Login i wykonuje chronione żądanie po użyciu Authorize; usunięcie tokenu skutkuje odmową API.
- **S02-US-009-KA-03:** instrukcja opisuje HTTPS, środowisko, konto, JWT, bazę i powtarzalne przykładowe żądania; nie zawiera rzeczywistych sekretów.
- **S02-US-009-KA-04:** istniejąca strona React pozostaje dostępna, bez nowych ekranów biznesowych; widok Swaggera i dokument są niedostępne poza Development.

### S02-US-010 — weryfikacja i oddanie sprintu

**Opis techniczny:** dostarczyć powtarzalne dowody działania nowej warstwy HTTP oraz zachowania fundamentu Lab1, aby lider i recenzent mogli ocenić kompletną iterację.

**Źródło:** zakres zadania PDF s. 13, sprawdzanie żądań s. 9–12, zasady projektu; P06. **Zależności:** wszystkie wcześniejsze stories.

- **S02-US-010-KA-01:** pełna kompilacja oraz dwa kolejne uruchomienia całego pakietu testów kończą się sukcesem, bez pominięć; zachowane są dotychczasowe 83 scenariusze.
- **S02-US-010-KA-02:** nowe testy HTTP pokrywają operacje, błędy, JWT i uprawnienia wymienione w S02-US-001–008; baza i konta są odizolowane, a testy SQL nie są zastępowane providerem InMemory.
- **S02-US-010-KA-03:** po akceptacji konkretnej dostawy kodu recenzent niezależnie sprawdza kryteria i przebieg Swaggera oraz zapisuje wynik każdego kryterium w tym dokumencie.
- **S02-US-010-KA-04:** po pozytywnej recenzji i zgodnie z obowiązującą zgodą na oddanie projektu wynik jest opublikowany na `origin/main`; zdalna referencja potwierdza commit, bez sekretów, wyników kompilacji i plików tymczasowych.
- **S02-US-010-KA-05:** zestaw HTTP sprawdza wspólny kontrakt P04 dla wszystkich pięciu zasobów: POST nie aktualizuje dodatniego Id, PUT nie tworzy dla null/0/brakującego rekordu, utworzenie zwraca Location, a błędy 400/404/409 i kontrolowana awaria 500 mają uzgodniony format bez szczegółów wewnętrznych.
- **S02-US-010-KA-06:** DELETE jest udokumentowany i obsługiwany wyłącznie dla produktu; próba DELETE istniejącej trasy zamówienia, faktury, sklepu lub adresu nie usuwa danych i daje 405.

## Pokrycie źródła

| Fragment PDF | Pokrycie / rozstrzygnięcie |
| --- | --- |
| REST, metody HTTP i kody, s. 1–3 | Kontekst architektoniczny; P04, S02-US-001/003–008. |
| Usunięcie WeatherForecast, s. 3 | Pliki nie występują po Lab1; nie ma czego usuwać. |
| Zależności, konfiguracja bazy, JWT, Identity i pipeline, s. 4–5 | P01–P03, S02-US-001–003; odstępstwa zaakceptowane w D04. |
| JwtOptionsVm/LoginUserVm i BaseApiController, s. 5–6 | P01/P02/P04, S02-US-001/002. |
| AccountApiController, s. 6–7 | S02-US-002/003; D03/D04 rozstrzygają kontrakt i dostęp. |
| CRUD produktu, s. 7–8 | S02-US-004; D02/P05 określają usunięcie bez powiązań, D04/P04 odpowiedzi HTTP. |
| Proxy API/Swagger i uruchomienie, s. 8–9 | P01/P06, S02-US-001/009; dostosowanie do Vite. |
| Swagger, Postman, token i przykłady, s. 9–12 | S02-US-002/003/009/010; narzędzia i przykładowe konta nie są nowymi funkcjami. |
| Cztery pozostałe kontrolery, s. 13 | S02-US-005–008; bez DELETE zgodnie z D02. |
| Logika biznesowa w usługach, s. 13 | P04/P05 oraz S02-US-001/004–008. |
| Wzmianka o frontendzie, s. 3 | D01: bez nowych ekranów React, pozostaje integracja routingu/proxy i Swagger. |

## Implementacja — K1

### Dostarczony zakres

Programista fullstack przygotował K1 dnia 2026-11-21 (Europe/Warsaw), na podstawie zaakceptowanego US1. Poniższe wyniki są sprawdzeniami programisty, nie niezależną recenzją.

| User story | Implementacja | Dowód sprawdzenia |
| --- | --- | --- |
| S02-US-001 | Pipeline w `WebStore.Web/Program.cs`, wspólny BaseApiController, sześć kontrolerów, `Configuration/ApiConfiguration.cs`, HTTPS i proxy w `ClientApp/vite.config.js`. | Pełny build z React; ApiConfigurationTests: routing, brak konfiguracji, przekierowanie, strona startowa; lokalny HTTPS i podgląd Vite. |
| S02-US-002 | `AccountService`, `IAccountService`, LoginUserVm, LoginResultVm, JwtOptionsVm, AccountApiController i BootstrapAccount. | AuthenticationApiTests: e-mail różny od UserName, formularz, claims, UTC, brak cookie i sekretów w logach, powtórzony e-mail; ApiConfigurationTests: przygotowanie konta i kolizje. |
| S02-US-003 | JWT Bearer z walidacją HS256/podpisu/issuer/audience/czasu, rola Admin w BaseApiController, anonimowa wyłącznie akcja logowania. | Macierz odmów dla wszystkich 23 operacji biznesowych (anonimowy, Reader, bez roli), próby cookie/roli w body, błędne i wygasłe tokeny; poprawne wywołania Admin w BusinessApiTests. |
| S02-US-004 | ProductApiController oraz atomowe DeleteProduct w istniejącym ProductService. | Tworzenie, odczyt, aktualizacja, historia cen i stanów; DELETE bez powiązań, ponowne 404, konflikty ProductStock także z ilością 0 i OrderProduct przez HTTP oraz bezpośrednio w usłudze na SQL Server. |
| S02-US-005 | OrderApiController przekazuje operacje do OrderService. | Pełny kontrakt HTTP; suma 25, zastępowanie pozycji, data, odrzucenie narzuconych kwot, błędnych referencji i edycji zafakturowanego zamówienia. |
| S02-US-006 | InvoiceApiController przekazuje operacje do InvoiceService. | Faktura 25 + 15 = 40, aktualizacja nagłówka, różni klienci, duplikaty numerów, powtórne fakturowanie, zmiana zestawu i brak zamówienia bez częściowego zapisu. |
| S02-US-007 | StoreApiController z przypisaniem pracownika. | CRUD bez DELETE, przeniesienie pracownika widoczne w odczycie, brak sklepu/pracownika, niewłaściwy typ, pusta nazwa. |
| S02-US-008 | AddressApiController oraz SetCustomerAddressesVm. | Dokładnie jeden właściciel, niezmienność właściciela, referencje, ustawienie tego samego własnego adresu w obu rolach i wyczyszczenie null, brak częściowej zmiany po błędzie. |
| S02-US-009 | Swagger Development, Bearer i opisy odpowiedzi w ApiDocumentFilter; instrukcja `README.md`. | Test dokumentu: 13 ścieżek, 24 operacje w sześciu grupach, zabezpieczenia, formularz, treści błędów; ręczne logowanie → Authorize → GET 200 → usunięcie tokenu → GET 401; strona React. |
| S02-US-010 | ApiTestHost i trzy zestawy integracyjne HTTP, utrwalone zależności, README i identyfikacja K1. | 117/117 testów w dwóch kolejnych pełnych przebiegach, 0 pominięć; build 0 błędów/ostrzeżeń. Recenzja i publikacja pozostają do wykonania po właściwych bramkach. |

Kontrolery korzystają z istniejących VM i usług. Zachowano model danych, migrację początkową i bazę WebStore. Nową operacją domenową jest DeleteProduct; reguły i obliczenia pozostałych usług pozostają w Lab1. Warstwa HTTP rozdziela POST od PUT i tłumaczy wyjątki na odpowiedzi P04. Nie dodano ekranów biznesowych React ani DELETE dla pozostałych zasobów.

Zależności: JwtBearer i NewtonsoftJson 10.0.13, System.IdentityModel.Tokens.Jwt 8.23.0, Swashbuckle.AspNetCore i jego integracja Newtonsoft 10.3.1, Microsoft.AspNetCore.Mvc.Testing 10.0.13. Wersje utrwalono w plikach lock. AutoMapper zaktualizowano z 16.1.1 do 16.3.0 po wykryciu nowych podatności [GHSA-6vhm-j9h7-f9gh](https://github.com/advisories/GHSA-6vhm-j9h7-f9gh) i [GHSA-gpwp-5797-mjff](https://github.com/advisories/GHSA-gpwp-5797-mjff). Obowiązuje wcześniejsza decyzja lidera: użycie poprawionej wersji i klucz licencji ze środowiska.

### Uruchomienie i ustawienia

Pełna instrukcja odtworzenia, HTTPS, konta, Swaggera, klienta HTTP i Vite znajduje się w [README](../../README.md). Po odtworzeniu pakietów, kompilacji i zastosowaniu istniejącej migracji należy zaufać certyfikatowi deweloperskiemu oraz ustawić `JwtOptions__SecretKey` w środowisku. Serwer działa pod `https://localhost:7080`, HTTP 5080 przekierowuje; Swagger jest dostępny wyłącznie w Development.

Dla nowej lokalnej bazy opcjonalny Bootstrap przygotowuje Admin z danych środowiskowych. Nie ma domyślnego hasła, konta produkcyjnego ani zaszytego klucza. JWT ma domyślnie 20 minut; jego issuer/audience i dodatni czas można skonfigurować. Baza i klucz AutoMappera nadal korzystają z `ConnectionStrings__WebStore` oraz `AUTOMAPPER_LICENSE_KEY`. Ważności rzeczywistej licencji AutoMappera nie potwierdzono — użytkownik nie dostarczył klucza. Nie blokuje to przeprowadzonych sprawdzeń funkcjonalnych.

### Sprawdzenia programisty

Wszystkie poniższe sprawdzenia dotyczą K1, wykonano je 2026-11-21 (Europe/Warsaw). Środowisko: .NET SDK 10.0.115, net10.0, SQL Server LocalDB 2022, Node 22.21.0, npm 10.9.4.

| Sprawdzenie | Wynik |
| --- | --- |
| `dotnet build WebStore.sln --no-restore`, bez pomijania klienta | Sukces; React zbudowany, 0 błędów, 0 ostrzeżeń. |
| `dotnet test WebStore.sln --no-build --no-restore` — pierwszy końcowy przebieg | 117/117, 0 niepowodzeń, 0 pominięć, 15 s. |
| To samo polecenie — drugi kolejny przebieg tej samej wersji | 117/117, 0 niepowodzeń, 0 pominięć, 13 s. |
| Regresja Lab1 | Zachowane 83 scenariusze w pełnym pakiecie; 77 jednostkowych i 6 SQL. |
| Nowe testy Lab2 | 34 scenariusze na SQL Server: 14 uwierzytelniania, 8 biznesowych, 12 konfiguracji; parametryzowane scenariusze wykonują wiele operacji HTTP. Łącznie pakiet zawiera 40 testów SQL. |
| `dotnet list WebStore.sln package --vulnerable --include-transitive --no-restore` | Brak znanych podatnych pakietów w sześciu projektach po aktualizacji AutoMappera. |
| `npm --prefix WebStore.Web/ClientApp audit` | 0 podatności. |
| `git -c core.autocrlf=false -c core.whitespace=cr-at-eol diff --check` | Brak błędów odstępów w zmianach. |
| HTTPS z zaufanym certyfikatem | `Invoke-WebRequest https://localhost:7080/swagger/index.html` zwrócił 200 z normalną walidacją TLS. |
| Swagger w przeglądarce przez Vite | Logowanie 200 i token; Authorize i GET produktów 200; po usunięciu tokenu GET 401 z wyzwaniem Bearer. Brak błędów i ostrzeżeń konsoli. |
| React w przeglądarce | Istniejąca polska strona startowa dostępna; brak nowych ekranów. |

W istniejącym teście `Public_view_models_do_not_expose_credentials` dopasowano kontrolę do zaakceptowanego formularza logowania: wyjątki dotyczą wyłącznie `LoginUserVm.Password` (wejście) i `JwtOptionsVm.SecretKey` (konfiguracja wewnętrzna). Pozostałe modele nadal nie mogą ujawniać pól sekretów; dodano również zakaz SecretKey i sprawdzenie braku JwtOptionsVm w publicznym dokumencie Swaggera. Nie usuwano scenariuszy regresji.

Testy HTTP uruchamiają prawdziwy pipeline ASP.NET Core w WebApplicationFactory z własną bazą SQL i losowymi danymi uwierzytelnienia; nie wywołują wyłącznie metod kontrolera. Każda baza `WebStoreTests_<GUID>` jest usuwana przez infrastrukturę po zakończeniu scenariusza. Zegar w testach JWT jest kontrolowany, a logi są badane pod kątem wartości sekretów.

Wbudowana przeglądarka nie uznała certyfikatu localhost w swoim magazynie zaufania, dlatego sprawdzenie interfejsu wykonano pod lokalnym adresem Vite. Proxy łączyło się z serwerem przez HTTPS z `secure: true` i publicznym certyfikatem dodanym przez `WEBSTORE_DEV_CA_FILE`; nie wyłączano weryfikacji TLS. Sam HTTPS serwera sprawdzono niezależnym klientem z zaufanym certyfikatem. Dowód widoku Authorize (token zamaskowany): [swagger-autoryzacja.jpg](swagger-autoryzacja.jpg).

Podgląd używał własnej bazy `WebStorePreview_<GUID>` i tymczasowego konta. Po sprawdzeniu zatrzymano procesy, usunięto wyłącznie tę bazę, pliki podglądu oraz eksport certyfikatu. Nie pozostawiono działającego podglądu ani rzeczywistych haseł i tokenów w dostawie.

### Identyfikacja dostawy K1

Bazowy commit: `20963dc78759fb607c536b6c133bf02135df9d97` na `main`. K1 oznacza ten stan bazowy oraz poniższe **35 dodanych lub zmienionych plików aplikacji, testów, konfiguracji, zależności i instrukcji uruchomienia**. Sumy SHA-256 odnoszą się do bieżących bajtów plików, bez normalizacji końców linii. Pliki usunięte względem bazy: **brak**. K1 nie ma jeszcze własnego commita.

| Plik | Zmiana | SHA-256 |
| --- | --- | --- |
| `README.md` | Zmieniony | `0afcccbe73d18f2acd2d58c4904df034f0705cae07b91824587ffef6f185afbe` |
| `WebStore.Services/ConcreteServices/AccountService.cs` | Dodany | `d40b6fdbf6d5ecf011876b38ee23f4c1eaf687a5552c2049272f2ea60ab3d48f` |
| `WebStore.Services/ConcreteServices/ProductService.cs` | Zmieniony | `af46cd27f09711dc8192a6cae53ca38651695d2abcc72c81bd4eef5df03ff01c` |
| `WebStore.Services/Interfaces/IAccountService.cs` | Dodany | `5d62846ea1239ec860c867eeb29bbe21cffe9e7841113d264d29a6829cddd27a` |
| `WebStore.Services/Interfaces/IProductService.cs` | Zmieniony | `7b86d4902192af36b43a984b640ac6303230f32264cf73e48683d4b96bc2c076` |
| `WebStore.Services/packages.lock.json` | Zmieniony | `8759d4475221aad0d88909d27cfeec93db6da9741c817893e69a69526b36cb66` |
| `WebStore.Services/WebStore.Services.csproj` | Zmieniony | `0ce7aa60fc45d3ba7b749ec0f8578c864a35ab4be3b9f0ff150eb3b379110d39` |
| `WebStore.Tests/Infrastructure/ApiTestHost.cs` | Dodany | `c631628bd9ad26db6e3a0b0635e25450ea76b8346475b016b4657f8807fec30d` |
| `WebStore.Tests/IntegrationTests/ApiConfigurationTests.cs` | Dodany | `9a4f9806f0f4aec889bbe2f84f009856dd2d3cddb623617e4c258f55bbb22b5d` |
| `WebStore.Tests/IntegrationTests/AuthenticationApiTests.cs` | Dodany | `7056c5e35f308e4c03da4df9d25d54b3ba6710cb4fcba6731b7add69d565f507` |
| `WebStore.Tests/IntegrationTests/BusinessApiTests.cs` | Dodany | `60d9a908b0fec6ebb18c9e352dc583fb124e811465ae2f0e2cfd9afda4cc5b2f` |
| `WebStore.Tests/packages.lock.json` | Zmieniony | `16c10bd030967e8ea4c803c8c15decf7cd1725b319a7372726d3ec81363fd764` |
| `WebStore.Tests/UnitTests/ConfigurationTests.cs` | Zmieniony | `1dc7ad00c4c6daccb9b80ba01b2708468572684fa20ccb64c9c396aca5f2a6c4` |
| `WebStore.Tests/WebStore.Tests.csproj` | Zmieniony | `66f68d2e32822e6f1b6377de07ad950cc222fb6f0907bada064a82e1d8d515cd` |
| `WebStore.ViewModels/VM/JwtOptionsVm.cs` | Dodany | `4f16bf960cdf328da8455da270e586601223f38128dd8176f6d04d5fc2157b43` |
| `WebStore.ViewModels/VM/LoginResultVm.cs` | Dodany | `707b32220432a31c30fd0956c53dee224589cf3a4954090476e4aee54a93b44f` |
| `WebStore.ViewModels/VM/LoginUserVm.cs` | Dodany | `d69773d34e3c262b935ce06776687fed3171a93cfae516292f63981dbe49c627` |
| `WebStore.ViewModels/VM/SetCustomerAddressesVm.cs` | Dodany | `95ef3d7188efafa61b104f09ce427dc8ef545987a390e30910b0468828884831` |
| `WebStore.Web/Api/ApiDocumentFilter.cs` | Dodany | `8e514edf1ba81f293e9ca3898d2d3cdf691a5c632e45730ad95f444d72bed5cb` |
| `WebStore.Web/Api/ApiExceptionFilter.cs` | Dodany | `abe99995913f92e1a74abc1ba91fa5a90ef6d30ab758b347cf16bd80d1fd1aba` |
| `WebStore.Web/appsettings.json` | Zmieniony | `a34a0db6df811b31ed98af864070a995d43c9da56e143c5af4a4d02a093e99fc` |
| `WebStore.Web/ClientApp/vite.config.js` | Zmieniony | `a043d879dd6a153fa5aa25a37460884a534350eff22c8f1621c9ac51a76ce7f7` |
| `WebStore.Web/Configuration/ApiConfiguration.cs` | Dodany | `0b44a7104345e3e13e5205feb6a8dd5d702b1869e9b28fd2cd365c21efe388fb` |
| `WebStore.Web/Configuration/BootstrapAccount.cs` | Dodany | `85a9fd9677b2295e584648336afe9a4958ce2b4de4318525973c773747b0477b` |
| `WebStore.Web/Controllers/AccountApiController.cs` | Dodany | `dec2f13a7776bb1a70becfbe486baf7bcb6cfc4d2ffb6b6ca0717a1a066ae8d7` |
| `WebStore.Web/Controllers/AddressApiController.cs` | Dodany | `a2ad63a3259a58fb18cfdf5942c23942e120ebe2726c92955b7b5a3e99881595` |
| `WebStore.Web/Controllers/BaseApiController.cs` | Dodany | `6bedfd3665a74b82663042b0b9eb2bcf2f37100c4aa1ab174cb0647aebee1181` |
| `WebStore.Web/Controllers/InvoiceApiController.cs` | Dodany | `8e24f2c8756351f5621e4972b2c9eea4d524cbe5e6afc5a48b3ee0f89d5ac6d7` |
| `WebStore.Web/Controllers/OrderApiController.cs` | Dodany | `e842001014bfb8289763b30b590619e6fbca5a901316bb345d494895e03f70ad` |
| `WebStore.Web/Controllers/ProductApiController.cs` | Dodany | `1b31988d66a621be684c660a46b82cd934c66f2c11eda37f3ec0635fd2077f73` |
| `WebStore.Web/Controllers/StoreApiController.cs` | Dodany | `1088b2390fbf58a83bf0e676342da7e0f9cf931bf2a04b102a02b3d60394f2c4` |
| `WebStore.Web/packages.lock.json` | Zmieniony | `882167a47b2f2ffe439d97f3aab1cbc2cfcb7c846c8a2a5c076f6cca8894b7f2` |
| `WebStore.Web/Program.cs` | Zmieniony | `e629fb3facc8225045580e374e334995b91299ad086579a00fc967ef22befa4f` |
| `WebStore.Web/Properties/launchSettings.json` | Zmieniony | `76cd253bef6813e1f12137fa72ae5c6b922860bd81d2f9e0b22071d223cff0fc` |
| `WebStore.Web/WebStore.Web.csproj` | Zmieniony | `6027274ee5879519649927ce855dd665d6a01c83cc639d8c2ce5940aff637a8e` |

Źródłowy PDF, raporty `sprinty/sprint-01/sprint.md` i `sprinty/sprint-02/sprint.md` oraz dowód graficzny są metadanymi procesu poza manifestem kodu. Aktualizacja raportu Lab1 wyłącznie dokumentuje kontrolę wejścia z 2026-11-21; nie zmienia jego zaakceptowanej historycznej dostawy.

## Recenzja K1

Recenzja z 2026-11-21 (Europe/Warsaw) dotyczy US1 i zaakceptowanej dostawy K1. Bazowy commit `20963dc78759fb607c536b6c133bf02135df9d97`, zgodne 35/35 sum SHA-256 i komplet ścieżek manifestu. Potwierdzono też sumę źródłowego PDF. Wynik to **`WYMAGA_POPRAWEK`**. Spośród 40 kryteriów 36 jest spełnionych, 3 są niespełnione, a publikacja pozostaje niezweryfikowana.

### Sprawdzenia recenzenta

- `dotnet build WebStore.sln --no-restore` z budową React zakończyło się bez błędów i ostrzeżeń.
- Dwa kolejne `dotnet test WebStore.sln --no-build --no-restore` zakończyły się wynikiem **117/117**, bez niepowodzeń i pominięć. Każdy przebieg trwał 14 s. Recenzent przejrzał asercje z zestawów AuthenticationApiTests, BusinessApiTests i ApiConfigurationTests oraz powiązane usługi i konfigurację. Błąd danych produktu ujawnił osobny scenariusz.
- Na lokalnym SQL Server LocalDB uruchomiono istniejącą migrację w osobnej bazie recenzji. Serwer HTTPS 7080 zwrócił 200 dla Swaggera z poprawną walidacją certyfikatu. HTTP 5080 zwrócił 307 na adres HTTPS. Proxy Vite działało z publicznym certyfikatem deweloperskim i `secure: true`.
- W Swagger UI przez Vite recenzent uzyskał token z formularza Login, wkleił go do Authorize i wykonał GET produktów z wynikiem 200. Po usunięciu autoryzacji powtórzył GET i uzyskał 401. Sprawdził również polską stronę React, wygenerowane OpenAPI oraz przebieg z README w PowerShell.
- Po sprawdzeniach zatrzymano podgląd i usunięto tymczasowe bazy oraz pliki recenzji. Sprawdzenia funkcjonalne nie obejmowały ważności klucza licencji AutoMappera.

### Wyniki kryteriów

| Kryterium | Wynik | Dowód |
| --- | --- | --- |
| S02-US-001-KA-01 | `SPEŁNIONE` | Kompilacja `WebStore.sln` z Vite i React. Przejrzano rejestracje pięciu usług i uruchomiono istniejącą migrację na LocalDB. Użyto tego samego modelu i konfiguracji bazy co w Lab1. |
| S02-US-001-KA-02 | `SPEŁNIONE` | Przejrzano wspólny BaseApiController z ApiController, loggerem i mapperem. OpenAPI uruchomionego serwera wykazał sześć kontrolerów i trasy P04. |
| S02-US-001-KA-03 | `SPEŁNIONE` | ApiConfigurationTests potwierdził 404 dla nieznanego API i 200 dla strony startowej oraz Swaggera. Stronę React i Swagger zaobserwowano też w przeglądarce. |
| S02-US-001-KA-04 | `SPEŁNIONE` | Bezpośredni HTTPS ze sprawdzanym certyfikatem zwrócił 200, HTTP 5080 zwrócił 307 na HTTPS 7080, a Swagger i API zadziałały przez Vite. Testy odrzuciły start bez wymaganych ustawień JWT. |
| S02-US-002-KA-01 | `SPEŁNIONE` | Logowanie formularzem w Swaggerze i przez HTTPS wydało token bez Set-Cookie. Test loginu sprawdził datę UTC z końcowym Z i nagłówek no-store. |
| S02-US-002-KA-02 | `SPEŁNIONE` | Testy formularza zwróciły 400 dla braków i błędnego formatu, jednakowe 401 dla złego hasła i nieznanego konta. Zadziałał e-mail z innym UserName, spacjami i wielkością liter. |
| S02-US-002-KA-03 | `SPEŁNIONE` | AuthenticationApiTests: wymagane claims, podpis i 20 minut ważności. Kontrolowany zegar dał 200 sekundę przed wygaśnięciem i 401 na granicy. |
| S02-US-002-KA-04 | `SPEŁNIONE` | Bootstrap utworzył konto Admin w osobnej bazie podglądu. Testy potwierdziły powtórzenie bez duplikatu i resetu, brak zmian przy wyłączonej opcji oraz odrzucenie kolizji i Production. |
| S02-US-002-KA-05 | `SPEŁNIONE` | Testy sprawdziły brak wartości hasła, tokenu i klucza w logach oraz błąd startu z komunikatem o JwtOptions dla brakującego lub zbyt krótkiego klucza. |
| S02-US-003-KA-01 | `SPEŁNIONE` | Kod wymusza rolę Admin we wspólnej klasie kontrolerów, z AllowAnonymous na logowaniu. Potwierdzono zachowanie testami HTTP i wywołaniami w Swaggerze. |
| S02-US-003-KA-02 | `SPEŁNIONE` | Macierz testów dała 401 bez tokenu. Oddzielne testy odrzuciły niewłaściwy podpis, issuer, audience, algorytm i czas. Pipeline autoryzacji działa przed wywołaniem usług. |
| S02-US-003-KA-03 | `SPEŁNIONE` | Czytelnik i konto bez roli uzyskały 403 dla wszystkich 23 operacji biznesowych. Testy przykładowych stanów bazy potwierdziły brak zapisów. Scenariusze biznesowe wykonały te operacje z rolą Admin. |
| S02-US-003-KA-04 | `SPEŁNIONE` | Test wysyłał cookie i rolę w ciele. Odpowiedzi 401/403 nie miały Location prowadzącego do logowania. |
| S02-US-004-KA-01 | `SPEŁNIONE` | GET listy i wpisu zwraca ProductVm. Testy potwierdziły kolejność i 404 dla braku. Mapowanie sumuje ProductStock, a testy regresji usług potwierdziły wartości. |
| S02-US-004-KA-02 | `NIESPEŁNIONE` | Podstawowe POST/PUT dają 201/200. Przy braku price albo weight API nadal zapisuje produkt z zerem, a przy braku categoryId albo supplierId zwraca 404 zamiast 400. Usterka S02-K1-U01. |
| S02-US-004-KA-03 | `SPEŁNIONE` | DELETE wolnego produktu zwrócił 204, kolejne GET i DELETE zwróciły 404. Test potwierdził brak produktu w odczycie usługi i zachowanie dostawcy oraz kategorii. Lista czyta z tego samego zbioru produktów. |
| S02-US-004-KA-04 | `SPEŁNIONE` | Scenariusz HTTP zmienił cenę katalogową produktu i potwierdził dotychczasową cenę 5 w zamówieniu, fakturę 40 oraz niezmieniony stan magazynowy. Testy Lab1 przeszły. |
| S02-US-004-KA-05 | `SPEŁNIONE` | Test SQL potwierdził 409 dla dodatniego stanu, stanu zerowego i pozycji zamówienia. Bezpośrednie wywołanie usługi odrzuciło te same przypadki. Powiązania i suma 25 pozostały w bazie. |
| S02-US-005-KA-01 | `SPEŁNIONE` | OrderApiController deleguje do OrderService. Test wspólny i przebieg zamówienie–faktura potwierdziły odczyty, zapis, pozycje i przypadki 400/404. |
| S02-US-005-KA-02 | `SPEŁNIONE` | Test HTTP potwierdził kwoty 25 i 15 po zastąpieniu pozycji oraz zachowaną datę utworzenia. Obliczenia używają cen z bazy, a model wejściowy nie przyjmuje ceny ani sumy. |
| S02-US-005-KA-03 | `SPEŁNIONE` | HTTP zwróciło 409 dla edycji zafakturowanego zamówienia, 404 dla braku klienta lub produktu i 400 dla niedodatniej ilości. Walidacja odbywa się przed zapisem transakcyjnym. |
| S02-US-006-KA-01 | `SPEŁNIONE` | Test wspólny obsłużył wszystkie cztery operacje InvoiceApi. Oddzielny przebieg zsumował zamówienia 25 i 15 do faktury 40. |
| S02-US-006-KA-02 | `SPEŁNIONE` | Różni klienci, ponowne fakturowanie, duplikat i zmiana zestawu dały 409, a brak zamówienia 404. Regresja usług sprawdziła błędne wartości, a HTTP odrzuciło także niepełne dane z 400. Nieprzypisane zamówienie pozostało bez faktury. |
| S02-US-006-KA-03 | `SPEŁNIONE` | Test HTTP zaktualizował numer i potwierdził kwotę 40 oraz blokadę zmiany zestawu. Test wspólny dał 404 dla nieznanego ID. |
| S02-US-007-KA-01 | `SPEŁNIONE` | Test wspólny i przebieg z README utworzyły, odczytały i zaktualizowały sklep. StoreVm obejmuje nazwę, kolekcję adresów i identyfikatory pracowników. |
| S02-US-007-KA-02 | `SPEŁNIONE` | PUT przypisania zwrócił 204. GET obu sklepów i odczyt bazy potwierdziły, że pracownik opuścił poprzedni sklep i jest widoczny w nowym. |
| S02-US-007-KA-03 | `SPEŁNIONE` | Brak sklepu lub pracownika i niewłaściwy typ dały 404. Pusty model sklepu i niedodatnie ID dały 400. Odczyt po próbach potwierdził przypisanie. |
| S02-US-008-KA-01 | `SPEŁNIONE` | Test wspólny wykonał POST/GET/PUT dla adresu. Test przypisań sprawdził adresy klienta i sklepu. Usługa wymusza jednego właściciela. |
| S02-US-008-KA-02 | `SPEŁNIONE` | Test HTTP potwierdził 409 przy zmianie właściciela, 400 dla braku i dwóch właścicieli oraz 404 dla brakującej referencji. Regresja usług potwierdziła walidację pustych pól. |
| S02-US-008-KA-03 | `SPEŁNIONE` | W HTTP ten sam adres można przypisać do obu ról i wyczyścić przez null. Cudzy i brakujący adres dały 409/404. Weryfikacja bazy i przebiegu usługi potwierdziła brak częściowego zapisu. |
| S02-US-009-KA-01 | `NIESPEŁNIONE` | Odczytano sześć grup, 13 ścieżek, 24 operacje, modele, Bearer i statusy. Dokument PUT pięciu zasobów pomija obowiązkowe dodatnie id. Schemat produktu i zachowanie API rozchodzą się dla brakujących pól. S02-K1-U01 i S02-K1-U02. |
| S02-US-009-KA-02 | `SPEŁNIONE` | W Swaggerze recenzent wykonał Login, Authorize, GET produktów 200 oraz ponowny GET po usunięciu tokenu z wynikiem 401. |
| S02-US-009-KA-03 | `SPEŁNIONE` | Przejrzano README i wykonano opisany przebieg PowerShell: login, utworzenie sklepu, odczyt pod Location i zmianę nazwy. Ustawienia i przykłady nie zawierają rzeczywistych sekretów. |
| S02-US-009-KA-04 | `SPEŁNIONE` | Polska strona React załadowała się przez Vite. Brak nowych ekranów potwierdzono w zmianach. Test Production zwrócił 404 dla ścieżek Swaggera i 200 dla strony głównej. |
| S02-US-010-KA-01 | `SPEŁNIONE` | Kompilacja bez błędów i ostrzeżeń. Dwa kolejne pełne przebiegi 117/117 bez pominięć. Zachowano 83 scenariusze Lab1, z dopasowaniem kontroli modeli do nowego formularza wejściowego. |
| S02-US-010-KA-02 | `NIESPEŁNIONE` | Nowe testy używają rzeczywistego potoku ASP.NET Core, lokalnego SQL Server i odizolowanych kont. Brakuje przypadków z pominięciem pojedynczego wymaganego pola modelu wejściowego produktu w POST i PUT, które wykryłyby S02-K1-U01. |
| S02-US-010-KA-03 | `SPEŁNIONE` | Zweryfikowano manifest po akceptacji. Recenzent uruchomił testy i przeprowadził scenariusz w Swaggerze. Wyniki wszystkich 40 kryteriów zapisano w raporcie. |
| S02-US-010-KA-04 | `NIEZWERYFIKOWANE` | Publikacja oczekuje na pozytywną recenzję poprawionej dostawy. K1 wymaga poprawek. |
| S02-US-010-KA-05 | `SPEŁNIONE` | Macierz HTTP dla pięciu zasobów sprawdza dodatnie ID w POST, null/0/brak rekordu w PUT, Location oraz 400/404. Scenariusze domenowe pokrywają 409, a wstrzyknięcie IOException dla pięciu usług potwierdza ogólny 500 w ProblemDetails. |
| S02-US-010-KA-06 | `SPEŁNIONE` | OpenAPI zawiera DELETE tylko produktu. Testy HTTP zwróciły 405 dla pozostałych czterech zasobów, dla których nie ma akcji usuwania. |

### Usterki przekazane programiście

**S02-K1-U01 — brak wymaganych pól produktu może zmienić cenę lub wagę.** Dotyczy S02-US-004-KA-02, S02-US-009-KA-01 i S02-US-010-KA-02.

- W odizolowanej bazie wybierz istniejącą kategorię i dostawcę. Zaloguj się jako Admin. Utwórz produkt z pełnym poprawnym modelem, np. ceną 18,50 i wagą 1,25. Następnie wykonaj POST bez jednego pola oraz PUT tego produktu, zachowując poprawne dodatnie id i pomijając to samo pole. Sprawdź cenę i wagę przez GET.
- Oczekiwane zachowanie według P04 i schematu OpenAPI to 400 w formacie problem+json dla braku pola, bez utworzenia produktu ani zmiany istniejącego.
- Recenzent uzyskał POST 201 i PUT 200 przy pominięciu `price` albo `weight`. W pełnym odczycie GET cena spadła z 18,50 do 0,00, a w odrębnej próbie waga z 1,25 do 0,00. Pominięcie `categoryId` lub `supplierId` dało 404 przy POST i PUT. Istniejący produkt w tych dwóch przypadkach pozostał bez zmian.
- `WebStore.ViewModels/VM/AddOrUpdateProductVm.cs` definiuje omawiane pola jako typy liczbowe z domyślnym zerem. `WebStore.Web/Controllers/ProductApiController.cs` przekazuje model do usługi bez sprawdzenia obecności tych pól. Usługa Lab1 dopuszcza jawne zero dla ceny i wagi, więc na granicy HTTP trzeba odróżnić brak od dozwolonej wartości 0. Do sprawdzeń K2 dodać osobne przypadki pominięcia pól oraz odczyt zachowanych wartości po odrzuceniu żądania.

**S02-K1-U02 — dokumentacja aktualizacji nie wskazuje wymaganego id.** Dotyczy S02-US-009-KA-01.

- Otwórz `/swagger/v1/swagger.json` i przejdź od requestBody w PUT każdego z pięciu zasobów do użytego schematu `AddOrUpdate…Vm`. Sprawdź listę `required` i opis operacji. Dla przykładu PUT sklepu z prawidłową nazwą i bez id zwraca 400 w teście HTTP.
- P04 wymaga dodatniego id w ciele PUT. W żadnym z pięciu schematów id nie figuruje na liście wymaganych pól, a operacje PUT nie wyjaśniają tej reguły. Użytkownik Swaggera i klient korzystający ze schematów otrzymują niepełny kontrakt.
- `WebStore.Web/Api/ApiDocumentFilter.cs` dodaje informacje o błędach i autoryzacji. Dokumentacja powinna także rozróżnić kontrakt id dla POST i PUT zgodnie z `RequireCreateId` i `RequireUpdateId` w BaseApiController.

## Implementacja — K2

Programista fullstack przygotował K2 2026-11-21 (Europe/Warsaw), po recenzji K1 i na podstawie zaakceptowanego US1.

| Usterka | Zmiana | Sprawdzenie |
| --- | --- | --- |
| S02-K1-U01 | Model żądania `ProductWriteRequest` sprawdza obecność wymaganych pól w JSON przed wywołaniem ProductService. Wykorzystuje dotychczasowy model usługi, który nadal akceptuje jawną wartość 0 dla ceny i wagi. | Cztery przypadki pominięcia `price`, `weight`, `categoryId` lub `supplierId` sprawdzają POST i PUT. Każde żądanie otrzymuje 400 w formacie ProblemDetails. Odczyt po próbach potwierdza brak nowego produktu i brak zmian istniejącego. Oddzielny test potwierdza poprawny zapis jawnego zera przy tworzeniu i aktualizacji. |
| S02-K1-U02 | Filtr Swaggera opisuje reguły `id` dla metody i jej schematu wejściowego. PUT wymaga niepustej liczby całkowitej od 1, a przy POST pole można pominąć albo podać null lub 0. | Test czyta dokument `/swagger/v1/swagger.json` dla produktów, zamówień, faktur, sklepów i adresów. Sprawdza wymagane pola, granice `id` i wyłączenie operacji adresów domyślnych spod tej reguły. Testy HTTP wszystkich pięciu zasobów sprawdzają też odpowiedź 400 po pominięciu `id` przy PUT. |

Walidacja HTTP używa istniejącej konfiguracji NewtonsoftJson. Kontrakt klienta pozostaje ograniczony do zaakceptowanego zakresu P04. Uruchomienie i przykłady opisuje [README](../../README.md). Poprawki wykorzystują istniejące zależności i migrację.

### Sprawdzenia programisty K2

- Przed poprawką uruchomiono nowe testy na kodzie K1. Próby zapisu bez ceny lub wagi dały 201, przy braku identyfikatora kategorii lub dostawcy wystąpiło 404. Test dokumentu wykazał brak opisu reguły `id`.
- Końcowe `dotnet build WebStore.sln --no-restore` z klientem React zakończyło się bez błędów i ostrzeżeń.
- Dwa kolejne przebiegi `dotnet test WebStore.sln --no-build --no-restore` dały **123/123**, bez niepowodzeń i pominięć. Trwały 19 i 21 s. Zestaw obejmuje 83 scenariusze Lab1, istniejące 34 scenariusze Lab2 oraz 6 nowych przypadków K2 na odizolowanym SQL Server LocalDB. Test Swaggera sprawdza dokument wygenerowany przez uruchomiony serwer testowy.
- Niezależna recenzja K2 jest kolejnym etapem po akceptacji kodu przez lidera.

### Identyfikacja dostawy K2

Bazowy commit `20963dc78759fb607c536b6c133bf02135df9d97` na `main`. Poniższa tabela obejmuje **36 plików dostawy** względem bazy. Względem K1 zmieniono `README.md`, `ApiConfigurationTests.cs`, `BusinessApiTests.cs`, `ApiDocumentFilter.cs` i `ProductApiController.cs` oraz dodano `ProductWriteRequest.cs`. Brak usuniętych plików. Sumy odnoszą się do bieżących bajtów plików. Raporty, źródłowy PDF i wcześniej zapisany dowód graficzny należą do dokumentacji procesu.

| Plik | Zmiana względem bazy | SHA-256 |
| --- | --- | --- |
| `README.md` | Zmieniony | `6254b60ce0e42c212e793d048e72a13280ea80c879d35a19ee47194ec3def947` |
| `WebStore.Services/ConcreteServices/AccountService.cs` | Dodany | `d40b6fdbf6d5ecf011876b38ee23f4c1eaf687a5552c2049272f2ea60ab3d48f` |
| `WebStore.Services/ConcreteServices/ProductService.cs` | Zmieniony | `af46cd27f09711dc8192a6cae53ca38651695d2abcc72c81bd4eef5df03ff01c` |
| `WebStore.Services/Interfaces/IAccountService.cs` | Dodany | `5d62846ea1239ec860c867eeb29bbe21cffe9e7841113d264d29a6829cddd27a` |
| `WebStore.Services/Interfaces/IProductService.cs` | Zmieniony | `7b86d4902192af36b43a984b640ac6303230f32264cf73e48683d4b96bc2c076` |
| `WebStore.Services/packages.lock.json` | Zmieniony | `8759d4475221aad0d88909d27cfeec93db6da9741c817893e69a69526b36cb66` |
| `WebStore.Services/WebStore.Services.csproj` | Zmieniony | `0ce7aa60fc45d3ba7b749ec0f8578c864a35ab4be3b9f0ff150eb3b379110d39` |
| `WebStore.Tests/Infrastructure/ApiTestHost.cs` | Dodany | `c631628bd9ad26db6e3a0b0635e25450ea76b8346475b016b4657f8807fec30d` |
| `WebStore.Tests/IntegrationTests/ApiConfigurationTests.cs` | Dodany | `f99fd0e85f6f5f3892b8866b1b3641b1ec11d36022165265dcc80ebbcb0030ef` |
| `WebStore.Tests/IntegrationTests/AuthenticationApiTests.cs` | Dodany | `7056c5e35f308e4c03da4df9d25d54b3ba6710cb4fcba6731b7add69d565f507` |
| `WebStore.Tests/IntegrationTests/BusinessApiTests.cs` | Dodany | `524f027dd40a99fbd63f9f512e25bd0c202e901d2442197cdc70deffebbbe4b7` |
| `WebStore.Tests/packages.lock.json` | Zmieniony | `16c10bd030967e8ea4c803c8c15decf7cd1725b319a7372726d3ec81363fd764` |
| `WebStore.Tests/UnitTests/ConfigurationTests.cs` | Zmieniony | `1dc7ad00c4c6daccb9b80ba01b2708468572684fa20ccb64c9c396aca5f2a6c4` |
| `WebStore.Tests/WebStore.Tests.csproj` | Zmieniony | `66f68d2e32822e6f1b6377de07ad950cc222fb6f0907bada064a82e1d8d515cd` |
| `WebStore.ViewModels/VM/JwtOptionsVm.cs` | Dodany | `4f16bf960cdf328da8455da270e586601223f38128dd8176f6d04d5fc2157b43` |
| `WebStore.ViewModels/VM/LoginResultVm.cs` | Dodany | `707b32220432a31c30fd0956c53dee224589cf3a4954090476e4aee54a93b44f` |
| `WebStore.ViewModels/VM/LoginUserVm.cs` | Dodany | `d69773d34e3c262b935ce06776687fed3171a93cfae516292f63981dbe49c627` |
| `WebStore.ViewModels/VM/SetCustomerAddressesVm.cs` | Dodany | `95ef3d7188efafa61b104f09ce427dc8ef545987a390e30910b0468828884831` |
| `WebStore.Web/Api/ApiDocumentFilter.cs` | Dodany | `5fcf6a4f0d38dcf20952e9e3d0452e4b56d5bd5316b6c90718a04499bba1f13f` |
| `WebStore.Web/Api/ApiExceptionFilter.cs` | Dodany | `abe99995913f92e1a74abc1ba91fa5a90ef6d30ab758b347cf16bd80d1fd1aba` |
| `WebStore.Web/Api/ProductWriteRequest.cs` | Dodany | `65ea48f3fac5c5edaf3216344de50e000c94a11f35fa7e6d83ab00d34c2e2e8e` |
| `WebStore.Web/appsettings.json` | Zmieniony | `a34a0db6df811b31ed98af864070a995d43c9da56e143c5af4a4d02a093e99fc` |
| `WebStore.Web/ClientApp/vite.config.js` | Zmieniony | `a043d879dd6a153fa5aa25a37460884a534350eff22c8f1621c9ac51a76ce7f7` |
| `WebStore.Web/Configuration/ApiConfiguration.cs` | Dodany | `0b44a7104345e3e13e5205feb6a8dd5d702b1869e9b28fd2cd365c21efe388fb` |
| `WebStore.Web/Configuration/BootstrapAccount.cs` | Dodany | `85a9fd9677b2295e584648336afe9a4958ce2b4de4318525973c773747b0477b` |
| `WebStore.Web/Controllers/AccountApiController.cs` | Dodany | `dec2f13a7776bb1a70becfbe486baf7bcb6cfc4d2ffb6b6ca0717a1a066ae8d7` |
| `WebStore.Web/Controllers/AddressApiController.cs` | Dodany | `a2ad63a3259a58fb18cfdf5942c23942e120ebe2726c92955b7b5a3e99881595` |
| `WebStore.Web/Controllers/BaseApiController.cs` | Dodany | `6bedfd3665a74b82663042b0b9eb2bcf2f37100c4aa1ab174cb0647aebee1181` |
| `WebStore.Web/Controllers/InvoiceApiController.cs` | Dodany | `8e24f2c8756351f5621e4972b2c9eea4d524cbe5e6afc5a48b3ee0f89d5ac6d7` |
| `WebStore.Web/Controllers/OrderApiController.cs` | Dodany | `e842001014bfb8289763b30b590619e6fbca5a901316bb345d494895e03f70ad` |
| `WebStore.Web/Controllers/ProductApiController.cs` | Dodany | `55a5d6d130cf1577d79e87a9dc46d450ee5ca82c4fb96ffc65da320bc30d373f` |
| `WebStore.Web/Controllers/StoreApiController.cs` | Dodany | `1088b2390fbf58a83bf0e676342da7e0f9cf931bf2a04b102a02b3d60394f2c4` |
| `WebStore.Web/packages.lock.json` | Zmieniony | `882167a47b2f2ffe439d97f3aab1cbc2cfcb7c846c8a2a5c076f6cca8894b7f2` |
| `WebStore.Web/Program.cs` | Zmieniony | `e629fb3facc8225045580e374e334995b91299ad086579a00fc967ef22befa4f` |
| `WebStore.Web/Properties/launchSettings.json` | Zmieniony | `76cd253bef6813e1f12137fa72ae5c6b922860bd81d2f9e0b22071d223cff0fc` |
| `WebStore.Web/WebStore.Web.csproj` | Zmieniony | `6027274ee5879519649927ce855dd665d6a01c83cc639d8c2ce5940aff637a8e` |

## Ponowna recenzja K2

Recenzję wykonano 2026-11-21 w strefie Europe/Warsaw dla US1 i zaakceptowanego K2. Bazowy commit to `20963dc78759fb607c536b6c133bf02135df9d97`. Potwierdzono 36/36 sum SHA-256, komplet ścieżek oraz sumę źródłowego PDF. Ponownie sprawdzono obie usterki K1 i regresję. Po potwierdzonej publikacji wynik to **`ZGODNE`**, spełniono wszystkie 40 kryteriów.

- `dotnet build WebStore.sln --no-restore` zakończyło się bez błędów i ostrzeżeń, z kompilacją React przez Vite. Środowisko używa .NET 10, Node i SQL Server LocalDB.
- Dwa kolejne `dotnet test WebStore.sln --no-build --no-restore` w recenzji dały 123/123 bez pominięć. Każdy pełny przebieg trwał 15 s.
- Niezależny podgląd uruchomiono z własną bazą po zastosowaniu migracji. HTTPS zwrócił 200 z poprawną walidacją certyfikatu. HTTP przekierował na HTTPS, a proxy Vite przekazało Swagger i żądania API.
- **S02-K1-U01 zamknięta.** W 16 żądaniach przez HTTPS pomijano pojedyncze pole produktu lub podawano null. Wszystkie zwróciły 400 z problem+json. Lista i wpis były identyczne przed próbami i po nich. Poprawny zapis z zerową ceną i wagą dał 201 przy tworzeniu oraz 200 przy aktualizacji, a GET zwrócił oba zera.
- **S02-K1-U02 zamknięta.** Sprawdzono osobne reguły POST i PUT w wygenerowanym OpenAPI pięciu zasobów. W Swagger UI potwierdzono komunikat o dodatnim id i przykładową wartość 1 dla PUT produktu. Logowanie, Authorize i GET produktów dały 200, a GET po usunięciu tokenu dał 401.
- Zatrzymano podgląd oraz usunięto tymczasową bazę, konto i pliki podglądu. Sprawdzenia funkcjonalne nie obejmowały ważności klucza licencji AutoMappera.

### Wyniki kryteriów

| Kryterium | Wynik K2 | Dowód |
| --- | --- | --- |
| S02-US-001-KA-01 | `SPEŁNIONE` | Pełna kompilacja rozwiązania .NET 10 wraz z React i Vite. Migracja istniejącego schematu na LocalDB, przegląd rejestracji i testy pięciu usług. |
| S02-US-001-KA-02 | `SPEŁNIONE` | Wspólna klasa kontrolerów i sześć kontrolerów konkretnych. Dokument uruchomionego serwera przedstawia 13 ścieżek i 24 operacje. |
| S02-US-001-KA-03 | `SPEŁNIONE` | Samodzielne żądania HTTPS zwróciły 200 dla React i Swaggera oraz 404 dla nieznanej trasy API. Potwierdzono regresję routingu w ApiConfigurationTests. |
| S02-US-001-KA-04 | `SPEŁNIONE` | HTTP 5080 zwrócił 307 do HTTPS 7080. Certyfikat zweryfikował klient HTTPS. Vite przekazał żądania do HTTPS, a testy sprawdziły odrzucenie niekompletnej konfiguracji JWT przed startem. |
| S02-US-002-KA-01 | `SPEŁNIONE` | Poprawny formularz Swaggera i żądanie HTTPS dały 200 z tokenem, bez Set-Cookie. Test potwierdził datę UTC z końcowym Z i nagłówek no-store. |
| S02-US-002-KA-02 | `SPEŁNIONE` | Testy formularza potwierdziły 400 dla błędnych danych oraz jednakowe 401 dla złego hasła i nieistniejącego konta. Poprawnie zalogowano użytkownika, którego e-mail różni się od UserName. |
| S02-US-002-KA-03 | `SPEŁNIONE` | Testy potwierdziły claims, podpis i 20 minut ważności. Kontrolowany zegar dał 200 sekundę przed wygaśnięciem i 401 na granicy. |
| S02-US-002-KA-04 | `SPEŁNIONE` | Bootstrap utworzył tymczasowego Admina w bazie recenzji. Testy powtórzenia, wyłączenia, kolizji i Production przeszły bez niezamierzonych zmian kont. |
| S02-US-002-KA-05 | `SPEŁNIONE` | Test logowania nie wykrył hasła, tokenu ani klucza w zebranych logach. Próba startu bez klucza zakończyła się komunikatem konfiguracji JwtOptions. |
| S02-US-003-KA-01 | `SPEŁNIONE` | Kod kontrolerów, macierz HTTP i ręczne żądania potwierdziły anonimowe logowanie oraz rolę Admin dla operacji biznesowych. |
| S02-US-003-KA-02 | `SPEŁNIONE` | Testy HTTP dały 401 bez tokenu oraz przy niepoprawnym podpisie, issuer, audience lub czasie. Autoryzacja poprzedza wywołanie usług. |
| S02-US-003-KA-03 | `SPEŁNIONE` | Testy 23 operacji potwierdziły 403 dla innej roli i dla konta bez roli. Testy biznesowe wykonały operacje jako Admin. Po odmowach sprawdzono stan danych. |
| S02-US-003-KA-04 | `SPEŁNIONE` | Macierz HTTP dała 401 lub 403 mimo przesłania cookie albo roli w ciele. Odpowiedzi nie zawierały przekierowania do logowania. |
| S02-US-004-KA-01 | `SPEŁNIONE` | Testy usług potwierdziły sumowanie stanów i kolejność. Testy HTTP sprawdziły listę, odczyt po ID oraz 404 dla braku rekordu. |
| S02-US-004-KA-02 | `SPEŁNIONE` | Osiem kombinacji pominiętego lub null pola w POST i osiem w PUT dało 400 w formacie problem+json. Odczyty przed i po potwierdziły zachowane dane i brak nowego wpisu. Jawne 0 dało 201 i 200. Usterka U01 zamknięta. |
| S02-US-004-KA-03 | `SPEŁNIONE` | Testy SQL i HTTP potwierdziły 204 dla produktu bez powiązań, 404 przy ponownej próbie oraz brak produktu w odczycie przy zachowaniu dostawcy i kategorii. |
| S02-US-004-KA-04 | `SPEŁNIONE` | Scenariusz zamówienie–faktura zachował cenę historyczną, kwotę faktury i stan produktu mimo zmiany ceny katalogowej. Regresja usług Lab1 przeszła. |
| S02-US-004-KA-05 | `SPEŁNIONE` | Test na SQL Server dał 409 dla stanu dodatniego i zerowego oraz powiązania z zamówieniem. Bezpośrednie wywołania usługi również odrzuciły usunięcie, a odczyty potwierdziły dane. |
| S02-US-005-KA-01 | `SPEŁNIONE` | Testy HTTP potwierdziły listę, odczyt, utworzenie i aktualizację przez OrderApiController i OrderService, w tym modele pozycji oraz odpowiedzi 400 i 404. |
| S02-US-005-KA-02 | `SPEŁNIONE` | Test potwierdził sumę 25, następnie 15 po zmianie pozycji, oraz zachowaną datę. Cena pochodzi z produktu, a suma jest obliczana przez usługę. |
| S02-US-005-KA-03 | `SPEŁNIONE` | Test odpowiedzi 409 przy edycji zafakturowanego zamówienia, 404 dla brakujących referencji i 400 dla niedodatnich ilości. Przejrzano walidację oraz granicę transakcji. |
| S02-US-006-KA-01 | `SPEŁNIONE` | Testy odczytu i zapisu przez InvoiceService oraz przepływ zamówień o kwotach 25 i 15, z wynikiem 40 dla jednego klienta. |
| S02-US-006-KA-02 | `SPEŁNIONE` | Testy dały 409 dla innych klientów, ponownego fakturowania, zmiany zestawu i duplikatu. Brak pozycji dał 400, brak zamówienia 404. Odczyt potwierdził zachowane przypisania. |
| S02-US-006-KA-03 | `SPEŁNIONE` | Test zaktualizował nagłówek, zachował kwotę i zestaw zamówień oraz sprawdził 404 dla nieistniejącej faktury. |
| S02-US-007-KA-01 | `SPEŁNIONE` | Ręczne wywołania utworzenia, odczytu z Location i aktualizacji dały 201, 200 i 200. Testy HTTP sprawdziły też kolekcje adresów i pracowników. |
| S02-US-007-KA-02 | `SPEŁNIONE` | PUT przypisania dał 204. Odczyt starego i nowego sklepu oraz SQL potwierdziły przeniesienie pracownika. |
| S02-US-007-KA-03 | `SPEŁNIONE` | Nieistniejący sklep lub pracownik i niewłaściwy typ dały 404. Pusta nazwa i niepoprawne ID dały 400. Test sprawdził utrzymanie poprawnego przypisania po odrzuceniu. |
| S02-US-008-KA-01 | `SPEŁNIONE` | Testy listy, odczytu, utworzenia i aktualizacji adresów klienta oraz sklepu. Usługa wymaga dokładnie jednego właściciela. |
| S02-US-008-KA-02 | `SPEŁNIONE` | Testy potwierdziły 409 dla zmiany właściciela, 400 dla danych z niewłaściwą liczbą właścicieli lub błędnymi polami i 404 dla brakujących referencji. |
| S02-US-008-KA-03 | `SPEŁNIONE` | Testy ustawiły ten sam własny adres w obu rolach, wyczyściły wskazania i potwierdziły, że cudzy lub brakujący adres nie prowadzi do częściowej zmiany. |
| S02-US-009-KA-01 | `SPEŁNIONE` | Swagger udokumentował sześć grup, modele, statusy i Bearer. Ręczny odczyt OpenAPI potwierdził opcjonalne id przy POST i obowiązkowe id od 1 przy PUT we wszystkich pięciu API. W interfejsie PUT produktu pojawił się opis reguły i przykład id równy 1. Usterka U02 zamknięta. |
| S02-US-009-KA-02 | `SPEŁNIONE` | W przeglądarce recenzent wykonał Login 200, Authorize, GET produktów 200 i ponowne GET 401 po usunięciu tokenu. |
| S02-US-009-KA-03 | `SPEŁNIONE` | Sprawdzono README, konfigurację HTTPS i konta oraz wykonano opisany przebieg klientem HTTP z utworzeniem, odczytem i aktualizacją sklepu. |
| S02-US-009-KA-04 | `SPEŁNIONE` | React jest dostępny z wynikiem 200. Przegląd zmian potwierdził zachowanie zakresu ekranów React, a test Production zwrócił 404 dla Swaggera. |
| S02-US-010-KA-01 | `SPEŁNIONE` | Pełna kompilacja bez błędów i ostrzeżeń. Dwa kolejne przebiegi recenzenta po 123/123. W pakiecie pozostały 83 scenariusze Lab1. |
| S02-US-010-KA-02 | `SPEŁNIONE` | 123 testy obejmują autoryzację, operacje, kontrakt błędów i przypadki dodane po K1. Testy relacyjne mają własne bazy SQL oraz konta. Dodatkowa próba przez HTTPS potwierdziła walidację czterech pól przy pominięciu i null. |
| S02-US-010-KA-03 | `SPEŁNIONE` | Recenzent zweryfikował manifest, podjął samodzielne próby i przebieg przeglądarkowy, ponowił pakiet testów i zapisał wyniki kryteriów. |
| S02-US-010-KA-04 | `SPEŁNIONE` | `git push origin main` opublikował commit `7bfdd0371b57a82521c88c63b23e0c1631b1648f`, a `git ls-remote origin refs/heads/main` potwierdził jego identyfikator. Zweryfikowano listę plików oraz zgodność bajtów indeksu. Dostawa nie zawiera sekretów, wyników kompilacji ani tymczasowego podglądu. |
| S02-US-010-KA-05 | `SPEŁNIONE` | Testy pięciu zasobów obejmują reguły identyfikatorów, Location prowadzące do GET oraz ProblemDetails dla 400/404/409. Kontrolowana awaria IOException w pięciu usługach dała 500 z ogólnym komunikatem. |
| S02-US-010-KA-06 | `SPEŁNIONE` | Swagger przedstawia DELETE produktu. Testy czterech pozostałych zasobów zwróciły 405 dla DELETE i nie wywołały operacji zapisu. |

## Stan przekazania

Sprint-02 zamknięto z wynikiem **`ZGODNE`**. Obie usterki K1 zamknięto na K2, a publikację zweryfikowano na `origin/main`. Commit kodu zawiera sprawdzone pliki K2. Późniejszy zapis wyniku publikacji aktualizuje raport sprintu.
