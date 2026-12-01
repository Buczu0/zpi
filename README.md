# WebStore — projekt ZPI

WebStore łączy ASP.NET Core, React i SQL Server. Lab1 dostarczył model danych oraz usługi produktów, zamówień, faktur, sklepów i adresów. Lab2 udostępnia je przez API z logowaniem JWT, rolą `Admin` i Swaggerem. Lab3 dodaje pracownię ćwiczeń React pod `/lab3`. Lab4 udostępnia panel administratora pod `/lab4`.

Zakres, decyzje lidera i wyniki sprawdzeń są w raportach [sprintu-01](sprinty/sprint-01/sprint.md), [sprintu-02](sprinty/sprint-02/sprint.md) i [sprintu-03](sprinty/sprint-03/sprint.md). Zasady pracy ról opisuje [chatgpt.md](chatgpt.md).

## Sklep, panel i czat

WebStore udostępnia publiczny katalog pod `/katalog`, koszyk pod `/koszyk` oraz rejestrację konta klienta pod `/rejestracja`. Po zalogowaniu klient może zamówić kuriera w Polsce z bezpłatną dostawą i płatnością przy odbiorze. W sekcji **Moje zamówienia** znajdzie status, szczegóły dostawy i wystawioną fakturę.

Jedna sesja w pamięci karty obejmuje sklep, czat `/chat` i panel `/lab4`. Odświeżenie strony wymaga ponownego logowania. Koszyk zachowuje identyfikatory i ilości w tej karcie do wylogowania lub udanego zakupu. Po zerwaniu połączenia podczas zatwierdzania wróć do kasy w tej samej karcie i zaloguj się na to samo konto. Sklep sprawdzi, czy zakup został już zapisany, i otworzy jego potwierdzenie. Z koszyka możesz też wybrać **Sprawdź poprzednie zamówienie**, gdy wyczerpał się zapas. **Pracownia** `/lab3` jest dostępna ze stopki.

### Wspólna demonstracja

Po zbudowaniu aplikacji i przygotowaniu certyfikatu HTTPS wykonaj w PowerShell 7 z katalogu repozytorium. Użyj czterech różnych adresów testowych i zapamiętaj wpisane hasła na czas demonstracji.

```powershell
$env:ConnectionStrings__WebStore = 'Server=(localdb)\MSSQLLocalDB;Database=WebStoreDemo;Integrated Security=true;TrustServerCertificate=true'
$env:JwtOptions__SecretKey = [Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
$env:Bootstrap__Enabled = 'false'
$env:DemoData__Enabled = 'false'
$env:Lab5Demo__Enabled = 'false'
$env:ShopDemo__Enabled = 'true'
foreach ($account in 'Admin','A','B','C') {
    Set-Item "Env:ShopDemo__${account}__Email" (Read-Host "E-mail konta $account")
    Set-Item "Env:ShopDemo__${account}__Password" (Read-Host "Hasło konta $account" -MaskInput)
}
dotnet run --project WebStore.Web --no-build --no-restore
```

Inicjalizacja w profilu Development migruje wydzieloną bazę `WebStoreDemo`. Dopuszcza też nazwy `WebStoreDemo_` z sufiksem z liter ASCII i cyfr. Tworzy administratora, klientów A–C, dwie grupy czatu, produkty ze zdjęciami i zróżnicowanym stanem, sklep, adresy oraz wysłane zamówienie z fakturą. Kolejny start z tą samą konfiguracją zachowuje dane. Przy ponownym użyciu bazy zaloguj się hasłami ustawionymi podczas pierwszego uruchomienia.

1. Otwórz `https://localhost:7080`. Zaloguj się jako administrator i w **Panel → Produkty** zapisz produkt z dostawcą, kategorią i zdjęciem. W akcji **Stan** ustaw liczbę dostępnych sztuk.
2. W oddzielnym profilu przeglądarki wybierz produkt z katalogu, dodaj go do koszyka i przejdź do zamówienia. Zaloguj się jako klient A lub załóż konto. Podaj polski adres i potwierdź zakup.
3. W panelu otwórz to samo zamówienie. Ustaw kolejno **W realizacji** i **Wysłane**, a następnie użyj **Wystaw fakturę**. Po odświeżeniu danych szczegóły zamówienia po stronie klienta pokazują fakturę.
4. W obu sesjach otwórz **Czat** z nagłówka. Do próby grupowej użyj klientów A, B i C w oddzielnych sesjach. Grupy łączą odpowiednio A z B oraz B z C. Opcjonalne `Chat__LongPollingOnly=true` przed startem wymusza Long Polling w Development.

Przy powrocie do zwykłej bazy wyłącz `ShopDemo__Enabled` i ustaw jej ciąg połączenia. W osobnym oknie PowerShell ustaw potrzebne dane lokalne ponownie.

## Wymagane środowisko

| Narzędzie | Wersja użyta do sprawdzeń |
| --- | --- |
| Windows, PowerShell 7 | SQL Server LocalDB działa lokalnie na Windows; przykłady poniżej używają PowerShell 7 |
| .NET SDK | 10.0.115; `global.json` dopuszcza nowszą poprawkę pasma 10.0.1xx |
| ASP.NET Core / EF Core / Identity | 10.0.13, wszystkie projekty C# mają `net10.0` |
| Node.js / npm | 22.21.0 / 10.9.4; klient wymaga Node `^20.19.0` lub `>=22.12.0` |
| SQL Server Express LocalDB | 2022, silnik 16.0.1000.6, instancja `MSSQLLocalDB` |
| React / Vite | 19.3.1 / 8.3.5 |
| TypeScript | 6.0.3 |
| AutoMapper | 16.3.0 |
| JWT / Swagger | System.IdentityModel.Tokens.Jwt 8.23.0 / Swashbuckle 10.3.1 |

Zainstaluj .NET SDK, Node.js oraz [SQL Server Express LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb?view=sql-server-ver17). LocalDB uruchamia instancję przy pierwszym połączeniu. Można też użyć osobnej instancji SQL Server poprzez konfigurację połączenia. Nie są wymagane płatne usługi chmurowe ani kontenery.

## Odtworzenie i uruchomienie

W katalogu głównym repozytorium wykonaj w PowerShell:

```powershell
dotnet tool restore
dotnet restore WebStore.sln --locked-mode
npm --prefix WebStore.Web/ClientApp ci
dotnet build WebStore.sln --no-restore
dotnet ef database update --project WebStore.DAL --no-build
dotnet dev-certs https --trust
```

Kompilacja solucji buduje również React do `WebStore.Web/wwwroot`; przy braku `node_modules` odtwarza pakiety przez `npm ci`. Po zmianie zależności klienta uruchom ponownie `npm ci`. Pliki `packages.lock.json` i `package-lock.json` utrwalają wersje zależności. Polecenie certyfikatu może wymagać potwierdzenia systemowego.

Polecenie `database update` tworzy bazę i stosuje migracje, w tym `20261129160045_IntegrateShop`. Migracja rozszerza schemat zamówień o status, dane dostawy i zapis nazwy produktu. Wcześniejsze zamówienia zachowują kwoty i powiązania, a stan magazynowy nie zmienia się wstecz. W zwykłym profilu wykonaj migrację przed startem. Wspólna demonstracja przygotowuje swoją bazę przy uruchomieniu.

Przed startem ustaw klucz podpisu JWT w tym samym oknie PowerShell. Poniższe polecenie tworzy losowy klucz lokalnej sesji i nie wypisuje jego wartości:

```powershell
$env:JwtOptions__SecretKey = [Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
dotnet run --project WebStore.Web --no-build --no-restore
```

Otwórz **https://localhost:7080** lub **https://localhost:7080/swagger/index.html**. HTTP na porcie 5080 przekierowuje do HTTPS. Zatrzymaj serwer przez `Ctrl+C`. Profil uruchomienia ustawia Development; poza tym środowiskiem Swagger jest wyłączony. Nie wyłączaj walidacji certyfikatów. Zmiana klucza unieważnia wcześniejsze tokeny; przy trwałym uruchomieniu przechowuj klucz poza repozytorium i dostarczaj go przez środowisko.

## Konfiguracja bazy i licencji

Domyślne połączenie aplikacji i fabryki migracji:

```text
Server=(localdb)\MSSQLLocalDB;Database=WebStore;Integrated Security=true;TrustServerCertificate=true
```

Nazwa `WebStore` oznacza bazę przeznaczoną dla tej aplikacji. Dla innej bazy ustaw **przed migracją i uruchomieniem** zmienną `ConnectionStrings__WebStore`. Przykład wydzielonej bazy lokalnej:

```powershell
$env:ConnectionStrings__WebStore = 'Server=(localdb)\MSSQLLocalDB;Database=WebStore_Development;Integrated Security=true;TrustServerCertificate=true'
```

Używaj własnej bazy aplikacji. Połączenie zawierające hasło przechowuj w środowisku, nie w repozytorium. `TrustServerCertificate=true` jest ustawieniem lokalnego środowiska ćwiczeniowego.

AutoMapper odczytuje klucz z **`AUTOMAPPER_LICENSE_KEY`** przy utworzeniu mappera w DI. Ustaw tę zmienną w środowisku procesu serwera i testów, używając posiadanego klucza odpowiadającego wybranej licencji. Nie wpisuj klucza do `appsettings.json`, plików śledzonych przez Git ani rozmowy. Po zmianie zmiennej uruchom proces ponownie. Kod nie wypisuje jej wartości.

Klucz nie jest dostarczany z projektem. Według [dokumentacji AutoMappera](https://docs.automapper.io/en/latest/License-configuration.html) brak poprawnego klucza powoduje komunikat licencyjny w logach, bez blokowania mapowania. Taki wynik testów nie potwierdza ważności licencji. W sprincie-02 AutoMapper zaktualizowano z 16.1.1 do 16.3.0, która usuwa podatności opisane w [GHSA-6vhm-j9h7-f9gh](https://github.com/advisories/GHSA-6vhm-j9h7-f9gh) i [GHSA-gpwp-5797-mjff](https://github.com/advisories/GHSA-gpwp-5797-mjff), zgodnie z wcześniejszą decyzją lidera o używaniu poprawionej wersji.

## JWT i opcjonalne konto lokalne

| Ustawienie środowiskowe | Znaczenie |
| --- | --- |
| `JwtOptions__SecretKey` | Wymagany losowy klucz, co najmniej 32 bajty UTF-8; brak lub błędna wartość blokuje start. |
| `JwtOptions__Issuer` | Domyślnie `WebStore`. |
| `JwtOptions__Audience` | Domyślnie `WebStore.Api`. |
| `JwtOptions__TokenExpirationMinutes` | Domyślnie 20, wymagana liczba dodatnia. |
| `Bootstrap__Enabled` | Domyślnie `false`; przygotowanie konta wyłącznie w Development. |
| `Bootstrap__Email`, `Bootstrap__Password` | Dane tworzonego konta, bez wartości domyślnych. |
| `Bootstrap__FirstName`, `Bootstrap__LastName` | Wymagane imię i nazwisko nowego konta. |

Na własnej bazie deweloperskiej można przygotować konto `Admin`. W tym samym oknie, w którym ustawiono klucz JWT, przed uruchomieniem serwera:

```powershell
$env:Bootstrap__Enabled = 'true'
$env:Bootstrap__Email = Read-Host 'E-mail konta lokalnego'
$env:Bootstrap__Password = Read-Host 'Hasło konta lokalnego' -MaskInput
$env:Bootstrap__FirstName = Read-Host 'Imię'
$env:Bootstrap__LastName = Read-Host 'Nazwisko'
dotnet run --project WebStore.Web --no-build --no-restore
```

E-mail ma 6–50 znaków, hasło 6–100 i spełnia domyślną politykę Identity: co najmniej jedna duża i mała litera, cyfra oraz znak niealfanumeryczny. Nowe konto otrzymuje bazowy typ `User`, rolę Identity `Admin` i wewnętrzny znacznik przygotowania. Powtórzenie rozpoznaje własne konto, nie duplikuje go i nie resetuje hasła. Kolizja z innym kontem blokuje start bez podniesienia jego uprawnień. Włączone przygotowanie w Production jest odrzucane.

Po pierwszym uruchomieniu i zatrzymaniu serwera wyłącz przygotowanie; konto pozostaje w bazie:

```powershell
$env:Bootstrap__Enabled = 'false'
Remove-Item Env:Bootstrap__Password
dotnet run --project WebStore.Web --no-build --no-restore
```

Publiczna rejestracja nadaje typ `Customer`. Rolę Admin otrzymuje konto przygotowane według powyższej instrukcji albo administrator bazy demonstracyjnej. Duplikaty adresów e-mail są odrzucane.

## Wywołania API i Swagger

W Swaggerze rozwiń `AccountApi` → `POST /api/AccountApi/Login` → `Try it out`. Podaj e-mail w polu Login oraz hasło i wybierz Execute. Z odpowiedzi 200 skopiuj `access_token` do okna **Authorize** (sam token, bez prefiksu Bearer). Następnie wykonaj np. GET `/api/ProductApi`. Po wylogowaniu w Authorize ta sama operacja zwróci 401.

Login przyjmuje formularz `multipart/form-data`. E-mail jest wyszukiwany bez rozróżniania wielkości liter i zewnętrznych spacji, niezależnie od UserName; hasło pozostaje bez zmian. `expires_in` to data UTC w ISO 8601 zakończona `Z`, a nie liczba sekund. Token HS256 jest ważny 20 minut przy ustawieniach domyślnych; API sprawdza podpis, wystawcę, odbiorcę i czas bez dodatkowej tolerancji. Nie powstaje sesja cookie; nie ma odświeżania tokenów.

| Trasa | Metody i wynik |
| --- | --- |
| `/api/AccountApi/Login` | POST formularza → 200 z tokenem; dostęp bez uwierzytelnienia. |
| `/api/AccountApi/Register` | Publiczny POST tworzy klienta; zduplikowany e-mail daje 409. |
| `/api/session` | GET zwraca profil zalogowanego konta oraz oznaczenie klienta i administratora. |
| `/api/catalog`, `/api/catalog/{id}`, `/api/catalog/{id}/image` | Publiczny GET listy z filtrami, szczegółów i obrazu produktu. |
| `/api/shop/orders`, `/api/shop/orders/{id}`, `/api/shop/orders/invoices/{id}` | Klient składa zamówienie przez POST i odczytuje własne dane przez GET. |
| `/api/shop/orders/checkout/{key}` | GET sprawdza własne zamówienie zapisane dla identyfikatora zatwierdzenia. |
| `/api/ProductApi`, `/api/OrderApi`, `/api/InvoiceApi`, `/api/StoreApi`, `/api/AddressApi` | GET lista; POST tworzy; PUT aktualizuje. |
| Powyższe trasy z `/{id}` | GET pojedynczego rekordu. |
| `/api/ProductApi/{id}` | DELETE → 204 tylko bez ProductStock i OrderProduct; powiązania, również zerowy stan, dają 409. |
| `/api/AddressApi/{id}`, `/api/StoreApi/{id}`, `/api/OrderApi/{id}` | DELETE → 204 dla adresu lub sklepu bez blokujących powiązań i dla wcześniejszego zamówienia bez faktury. Nowe zamówienia anuluj przez zmianę statusu. |
| `/api/ProductApi/{id}/stock`, `/api/OrderApi/{id}/status` | PUT koryguje zapas lub zmienia status zgodnie z dozwolonym przejściem. |
| `/api/InvoiceApi/{id}` | DELETE → 204 archiwizuje fakturę. Lista zwraca aktywne faktury. GET po ID zwraca też zarchiwizowaną fakturę z polem `isArchived`. |
| `/api/LookupsApi` | GET zwraca etykiety i identyfikatory kategorii, dostawców i klientów. |
| `/api/StoreApi/{storeId}/employees/{employeeId}` | PUT przypisuje/przenosi pracownika → 204. |
| `/api/AddressApi/customer/{customerId}/defaults` | PUT z `billingAddressId` i `shippingAddressId` → 200; null czyści wskazanie. |

Operacje panelu wymagają roli **Admin**. Przy tworzeniu rekordu z panelu pole `id` można pominąć albo przesłać wartość null lub 0. Utworzenie zwraca 201, dane rekordu i Location. Aktualizacja rekordu wymaga dodatniego `id` w treści żądania i zwraca 200 z aktualnymi danymi. Odczyt daje 200, nieistniejący rekord lub referencja 404, błędne dane 400, a konflikt reguły domenowej 409. Brak lub zły token daje 401, brak uprawnień 403. Nieoczekiwana awaria daje ogólny komunikat 500. Błędy z treścią mają format ProblemDetails / ValidationProblemDetails po polsku. Dokument OpenAPI jest dostępny pod `/swagger/v1/swagger.json`.

POST i PUT produktu wymagają podania m.in. `price`, `weight`, `categoryId` i `supplierId`. Brak pola daje 400 bez zapisania zmian. Cena i waga mogą mieć wartość 0, jeśli podano ją jawnie. W POST pole `imageBytes` jest wymagane. PUT z pominiętym `imageBytes` zachowuje aktualny obraz produktu, a przesłanie niepustych bajtów go zastępuje. W obu metodach `null` i pusta zawartość obrazu zwracają 400.

Alternatywny scenariusz w PowerShell 7 po przygotowaniu konta i uruchomieniu serwera (tworzy sklep w bazie aplikacji, a przy ponowieniu kolejny sklep):

```powershell
$api = 'https://localhost:7080'
$login = Read-Host 'E-mail'
$password = Read-Host 'Hasło' -MaskInput
$session = Invoke-RestMethod "$api/api/AccountApi/Login" -Method Post -Form @{ Login = $login; Password = $password }
Remove-Variable password
$headers = @{ Authorization = 'Bearer ' + $session.access_token }
$store = Invoke-RestMethod "$api/api/StoreApi" -Method Post -Headers $headers -ContentType 'application/json' -Body (@{ id = 0; name = 'Sklep lokalny' } | ConvertTo-Json)
Invoke-RestMethod "$api/api/StoreApi/$($store.id)" -Headers $headers
Invoke-RestMethod "$api/api/StoreApi" -Method Put -Headers $headers -ContentType 'application/json' -Body (@{ id = $store.id; name = 'Sklep lokalny po zmianie' } | ConvertTo-Json)
Remove-Variable session,headers
```

## Praca z klientem Vite

Do samych ćwiczeń Lab3 wystarczy klient Vite. W katalogu głównym:

```powershell
npm --prefix WebStore.Web/ClientApp ci
npm --prefix WebStore.Web/ClientApp run typecheck
npm --prefix WebStore.Web/ClientApp run dev
```

Dopisz `/lab3` do adresu wypisanego przez Vite, domyślnie `http://localhost:5173/lab3`. W aplikacji serwowanej przez ASP.NET Core wybierz **Pracownia** w stopce lub użyj `https://localhost:7080/lab3`. Nawigacja Lab3 podaje numery zadań z instrukcji. W liście produktów i wyborze linków oba warianty są dostępne za pomocą przełączników na danym ekranie.

Ćwiczenia korzystają z lokalnych danych i stanu komponentów. Odświeżenie strony przywraca stan początkowy wybranego ćwiczenia. `npm --prefix WebStore.Web/ClientApp run build` sprawdza typy i generuje klienta w katalogu `WebStore.Web/wwwroot`. Kompilacja solucji uruchamia ten sam krok.

### Zdjęcia galerii Lab3

| Plik | Autor i źródło | Licencja i wersja |
| --- | --- | --- |
| `morskie-oko.jpg` | Jkolo95, [Tatry - Morskie Oko](https://commons.wikimedia.org/wiki/File:Tatry_-_Morskie_Oko.jpg) | [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/), oryginał |
| `przedni-staw.jpg` | Cybularny, [2020 Dolina Pięciu Stawów Polskich, 5](https://commons.wikimedia.org/wiki/File:2020_Dolina_Pi%C4%99ciu_Staw%C3%B3w_Polskich,_5.jpg) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/), wersja 1280 px udostępniona przez Wikimedia |
| `giewont.jpg` | Marek Ślusarczyk (Tupungato), [Giewont od wschodu](https://commons.wikimedia.org/wiki/File:Giewont_from_the_East,_Tatry,_Poland.jpg) | [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/), oryginał |

### Połączenie Vite z serwerem API

Serwer ASP.NET Core uruchom jak wyżej. Vite przekazuje `/api`, `/swagger` i `/chatHub` do `https://localhost:7080` z weryfikacją TLS. Ostatnia ścieżka obsługuje również połączenia WebSocket. Gdy lokalny serwer używa innego portu, ustaw jego adres HTTPS w `WEBSTORE_DEV_BACKEND_URL`. Node może nie korzystać z magazynu zaufania Windows. Wyeksportuj publiczny certyfikat deweloperski do lokalnego pliku i dodaj go do zaufanych certyfikatów proxy:

```powershell
$certPath = Join-Path $env:TEMP 'webstore-dev-ca.pem'
dotnet dev-certs https --export-path $certPath --format PEM
$env:WEBSTORE_DEV_CA_FILE = $certPath
npm --prefix WebStore.Web/ClientApp run dev
```

Otwórz adres wypisany przez Vite, a Swagger pod tym adresem z `/swagger/index.html`. Nie ustawiaj `secure: false` ani globalnego wyłączenia TLS. Gotowy build React jest serwowany bez Vite przez ASP.NET Core na 7080. Po zakończeniu pracy można usunąć eksport publicznego certyfikatu z katalogu tymczasowego.

## Panel administratora Lab4

Wejdź na `https://localhost:7080/lab4` lub po zalogowaniu wybierz **Panel** z nagłówka. Użyj konta z rolą `Admin` przygotowanego w sekcji [JWT i opcjonalne konto lokalne](#jwt-i-opcjonalne-konto-lokalne) lub w trybie wspólnej demonstracji. Odświeżenie strony, wylogowanie lub wygaśnięcie tokenu wymaga ponownego logowania. Daty i godziny w panelu są oznaczone jako UTC.

Po kompilacji rozwiązania przygotuj odrębną bazę demonstracyjną i uruchom tryb Development. Ustawienia JWT i konta Bootstrap wczytaj ze środowiska zgodnie z wcześniejszym opisem.

```powershell
$env:ConnectionStrings__WebStore = 'Server=(localdb)\MSSQLLocalDB;Database=WebStoreLab4Demo;Integrated Security=true;TrustServerCertificate=true'
dotnet ef database update --project WebStore.DAL --no-build
dotnet run --project WebStore.Web --launch-profile WebStore -- --DemoData:Enabled=true
```

Jawna opcja `DemoData:Enabled=true` przygotowuje kategorię „Lab4 · Wyposażenie demonstracyjne”, klienta Annę Demo, dostawcę Jana Demo, sześć sklepów i dwa adresy. Kolejny start z tą samą bazą korzysta z tych samych danych. Do pracy w Vite użyj [konfiguracji proxy z zaufanym certyfikatem](#połączenie-vite-z-serwerem-api) i otwórz ścieżkę `/lab4` pod adresem Vite. Polecenie `npm --prefix WebStore.Web/ClientApp run typecheck` obejmuje oba laboratoria.

1. W **Adresach** dodaj adres klienta z numerem budynku `12A` i pustym numerem lokalu. Zmień miasto, anuluj usunięcie, następnie je potwierdź. Adres domyślny Anny Demo pozwala sprawdzić konflikt usuwania.
2. W **Produktach** dodaj pozycję z plikiem obrazu, kategorią, dostawcą, ceną `12,50` i wagą `0`. Edytuj opis z zachowaniem obrazu i ustaw stan. Utwórz też produkt bez stanu i powiązań, aby sprawdzić usunięcie.
3. W **Zamówieniach** dodaj i edytuj zamówienie Anny Demo z produktem dostępnym w magazynie, dodatnią ilością, przyszłym terminem dostawy UTC i numerem śledzenia `0`. Sprawdź kwotę i pozycje w podglądzie. Drugie zamówienie możesz anulować przed wysyłką i sprawdzić zwrot sztuk do magazynu.
4. Oznacz pierwsze zamówienie jako wysłane. W **Fakturach** podaj numer i datę UTC po dacie złożenia zamówienia oraz zaznacz zamówienie. Zmień numer i zarchiwizuj fakturę. Otwórz ją z zamówienia, aby zobaczyć jej status, kwotę i powiązania.
5. W **Sklepach** sprawdź drugą stronę tabeli. Dodaj, zmień nazwę i usuń sklep bez powiązań. `Sklep demo 1` ma adres i jego usunięcie kończy się konfliktem.

W Swaggerze w Development zaloguj się i użyj **Authorize**. Wykonaj POST, GET po nadanym ID, PUT i DELETE dla `/api/AddressApi`. ID klienta uzyskasz z `GET /api/LookupsApi`. Przekaż pola `street`, `buildingNumber`, `apartmentNumber`, `postalCode`, `city`, `country`, `customerId` oraz `stationaryStoreId`, a przy edycji dodaj dodatnie `id` do JSON. Utworzenie zwraca 201, odczyt i edycja 200, a usunięcie wolnego adresu 204. GET po usunięciu daje 404. Usunięcie adresu domyślnego zwraca 409.

## Czat Lab5

Otwórz „Czat” ze strony głównej lub wejdź na `https://localhost:7080/chat`. Zaloguj się aktywnym kontem WebStore. Sesja czatu jest przechowywana w pamięci karty. Odświeżenie strony wymaga zalogowania, a lista wiadomości rozpoczyna się od nowa. Dostarczenie obejmuje tylko aktualnie połączone karty.

### Baza demonstracyjna

W PowerShell ustaw klucz JWT zgodnie z sekcją [JWT i opcjonalne konto lokalne](#jwt-i-opcjonalne-konto-lokalne). Przygotuj trzy różne adresy e-mail oraz trzy hasła spełniające politykę Identity i wczytaj je do środowiska procesu. Uruchom poniższe polecenia w katalogu repozytorium:

```powershell
$env:ConnectionStrings__WebStore = 'Server=(localdb)\MSSQLLocalDB;Database=WebStoreLab5Demo;Integrated Security=true;TrustServerCertificate=true'
$env:Bootstrap__Enabled = 'false'
$env:DemoData__Enabled = 'false'
foreach ($konto in 'A', 'B', 'C') {
    Set-Item -Path "Env:Lab5Demo__${konto}__Email" -Value (Read-Host "E-mail konta $konto")
    Set-Item -Path "Env:Lab5Demo__${konto}__Password" -Value (Read-Host "Hasło konta $konto" -MaskInput)
}
dotnet run --project WebStore.Web --launch-profile WebStore -- --Lab5Demo:Enabled=true
```

Opcja `Lab5Demo:Enabled` stosuje migracje w Development w wydzielonej bazie `WebStoreLab5Demo`. Osobną próbę można przeprowadzić w bazie o nazwie typu `WebStoreLab5Demo_Proba1`. Opcja tworzy Alicję Demo (A), Bartka Demo (B), Celinę Demo (C) oraz grupy „Lab5 · A i B” i „Lab5 · B i C”. Konta służą do pracy w czacie. Kolejne uruchomienie z tymi samymi adresami zachowuje istniejące hasła i członkostwa. Dla zwykłej bazy WebStore migrację `AddChatGroups` stosuje się poleceniem `dotnet ef database update --project WebStore.DAL` po ustawieniu właściwego połączenia.

### Próba w trzech sesjach

1. Otwórz `/chat` w trzech niezależnych kartach i zaloguj A, B i C. A wysyła wpis do wszystkich. Każda karta wyświetla go raz.
2. A wybiera B w trybie „Osoba”. Wiadomość widzą A i B. W trybie „Grupa” wybierz „Lab5 · A i B”. C nie widzi żadnego z tych wpisów. Dodatkowa karta A lub B także odbiera prywatny wpis.
3. Zamknij kartę B. Wyślij wiadomość prywatną do B, zaloguj B ponownie i sprawdź pustą listę. Kolejne wpisy do grupy dochodzą do B ponownie. Przy chwilowej utracie sieci monitoruj stan połączenia i sprawdź, czy szkic pozostał w polu.
4. Użyj Vite z zaufanym certyfikatem i otwórz Chrome DevTools. W **Network** wyszukaj `chatHub`, sprawdź negocjację, połączenie WebSocket i ramki `SendMessage` oraz `ReceiveMessage`. Dla osobnej próby z Long Polling dodaj do polecenia serwera `--Chat:LongPollingOnly=true`. W **Network** zobaczysz po negocjacji żądania wysyłania i pobierania. Opcja działa w Development.
5. W **Sources** zatrzymaj wykonanie przy wywołaniu `send` w `ChatApp.tsx`. Sprawdź treść, tryb i wybranego adresata. W debuggerze C# ustaw punkt przerwania w `ChatHub.SendMessage` przy wywołaniu `Clients.Users`, aby sprawdzić identyfikator autora i wyliczonych odbiorców. Zapisując wynik używaj treści demonstracyjnych, pomijając tokeny i identyfikatory sesji.

## Testy

Pełny pakiet obejmuje **141 testów**. Sprawdza m.in. uwierzytelnianie i SignalR, własność zamówień i faktur, ochronę przed powtórnym zapisem zakupu oraz wspólny stan magazynowy przy równoczesnych zamówieniach. Po kompilacji uruchom testy:

```powershell
dotnet test WebStore.sln --no-build --no-restore
```

Przykłady filtrowania:

```powershell
dotnet test WebStore.Tests/WebStore.Tests.csproj --no-build --no-restore --filter 'FullyQualifiedName~ProductServiceTests'
dotnet test WebStore.Tests/WebStore.Tests.csproj --no-build --no-restore --filter 'Category=SqlServer'
dotnet test WebStore.Tests/WebStore.Tests.csproj --no-build --no-restore --filter 'Category!=SqlServer'
```

Ostatnie polecenie jest szybkim sprawdzeniem bez SQL Server; nie zastępuje pełnego pakietu. Brak SQL Server powoduje błąd testów relacyjnych, a nie ich pominięcie.

Każdy test SQL tworzy osobną bazę `WebStoreTests_<losowy GUID>`, stosuje migrację i usuwa wyłącznie tę bazę po teście. Infrastruktura kontroluje nazwę usuwanej bazy. Nie korzysta z bazy aplikacji `WebStore`. Przygotowanie danych Identity jest oczekiwane przed rozpoczęciem testu. Testy InMemory również otrzymują własne, oddzielne bazy.

Aby uruchomić testy na osobnej instancji SQL Server, ustaw `WEBSTORE_TEST_SQL_CONNECTION` na połączenie z kontem mającym uprawnienia tworzenia i usuwania baz. Infrastruktura zawsze zastępuje `Initial Catalog` własną losową nazwą testową. Nie ustawiaj tej zmiennej na serwer produkcyjny.

Testy SQL sprawdzają ponowne zastosowanie migracji, TPH, daty UTC, precyzję kwot, FK, CHECK, unikalność, zakaz kasowania powiązanych danych, współpracę pięciu usług oraz wycofanie całej transakcji po kontrolowanej awarii zapisu pozycji zamówienia. Dwa testy regresji obejmują ponowne użycie kontekstu po fakturowaniu zamówienia lub zmianie jego klienta w innym kontekście. Nowe testy korzystają z WebApplicationFactory i rzeczywistego pipeline ASP.NET Core: routingu, walidacji, JWT, roli Admin, kontrolerów i usług. Badają wszystkie 23 operacje biznesowe, logowanie, niepoprawne tokeny, statusy i konflikty, Swagger oraz opcjonalne konto. Wygaśnięcie JWT sprawdzane jest kontrolowanym zegarem, bez oczekiwania 20 minut.

## Układ rozwiązania

| Projekt | Odpowiedzialność |
| --- | --- |
| `WebStore.Model` | Encje biznesowe, grupy czatu i użytkownicy Identity z kluczem `int` |
| `WebStore.DAL` | `ApplicationDbContext`, SQL Server, TPH, ograniczenia i migracje |
| `WebStore.ViewModels` | Modele wejściowe i wynikowe `Vm` |
| `WebStore.Services` | Pięć usług domenowych, AccountService, walidacja, mapowanie i transakcje |
| `WebStore.Web` | Kontrolery, JWT, Swagger, SignalR, dane demonstracyjne, DI i serwowanie React |
| `WebStore.Tests` | Testy jednostkowe i integracyjne |

Usługi domenowe działają bez HTTP. Rejestruje je `AddWebStoreServices`; wymagają kontekstu EF i są tworzone w zakresie DI. Modele z `Id = null` lub `0` tworzą rekord, dodatnie ID aktualizuje istniejący. Odczyty są uporządkowane po ID i nie śledzą zmian. Zapis w SQL Server używa transakcji `Serializable`; przed sprawdzeniem reguł odłącza niezmienione encje zapamiętane przez kontekst, dzięki czemu zapytania wczytują bieżący stan bazy. Reguły domenowe opisano w P04–P09 sprintu-01, kontrakt HTTP w P01–P06 sprintu-02. `AddWebStoreApi` rejestruje warstwę HTTP, AccountService i ustawienia JWT.

Przy kolejnej uzgodnionej zmianie modelu utwórz **nową** migrację przez `dotnet ef migrations add NazwaZmiany --project WebStore.DAL`, a następnie zastosuj ją przez `database update`. Nie generuj ponownie migracji początkowej przy zwykłym odtwarzaniu projektu.

Kontrola znanych podatności zależności:

```powershell
dotnet list WebStore.sln package --vulnerable --include-transitive --no-restore
npm --prefix WebStore.Web/ClientApp audit
```

Wyniki kompilacji, `wwwroot`, `node_modules`, lokalne bazy i pliki środowiskowe są wyłączone z Git. Oddanie do `origin/main` następuje według bramek akceptacji i recenzji określonych w `chatgpt.md`.
