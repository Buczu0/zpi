# Sprint 04 — React i ASP.NET Web API (Lab4)

## Metryka

| Pole | Wartość |
| --- | --- |
| Sprint | `sprint-04` / Lab4 |
| Data analizy | 2026-11-28, Europe/Warsaw |
| Etap | `ZAKONCZONY` |
| Aktywna rola | Brak |
| Wersja user stories | `US1`, zaakceptowana 2026-11-28 |
| Wersja kodu | `K2`, zaakceptowana i opublikowana 2026-11-28, commit `f38619a4cac7cfa6fd247dce8193cbdeadffbbfb` |
| Wynik recenzji | `ZGODNE`, 40/40 kryteriów |
| Źródło | [ZPI_N_Lab4.pdf](../../wymagania%20funkcjonalne/sprint-04/ZPI_N_Lab4.pdf), 19 stron |
| SHA-256 | `6fa1c2f831208a3a3c9806a8a1b3ce723adf53925cab7ecd14e738a46215c0f2` |
| Źródło kopii | `../Laboratorium/ZPI_N_Lab4.pdf`, oryginał zachowany |
| Podstawa | `main`, commit `d80ddafbf81babc7a87c42a795b2b7b8730b161b` po zakończeniu Lab3 |

## Zakres i stan projektu

PDF na s. 2–5 definiuje CRUD adresów z weryfikacją w Swaggerze. Na s. 5–18 przedstawia dwa warianty budowy tego samego interfejsu i pozwala wybrać jeden z nich. Zrzuty na s. 18–19 pokazują tabelę, dodawanie, edycję i potwierdzenie usunięcia. Zadanie na s. 19 rozszerza CRUD na pozostałe zasoby z Lab2, czyli produkty, zamówienia, faktury i sklepy.

Obecny WebStore ma ASP.NET Core na .NET 10, klienta React/Vite, publiczne ćwiczenia `/lab3` i pięć API biznesowych chronionych przez JWT oraz rolę `Admin`. Wszystkie obsługują GET, POST i PUT. Produkt ma DELETE, a pozostałe cztery zasoby wymagają operacji uzgodnionych w D03 i D06. Dane biznesowe panelu pochodzą z istniejącego API i SQL Server.

## Ustalenia lidera

Decyzje otrzymano 2026-11-28 w strefie Europe/Warsaw.

| ID | Obowiązujące ustalenie | Odpowiedź lidera |
| --- | --- | --- |
| D01 | Panel `/lab4` w obecnym WebStore na Vite. Używamy funkcyjnych komponentów React/TypeScript, React Router, Context API i Material UI z MUI DataGrid. Tabele mają po 5 wierszy na stronę, sortowanie i akcje pojedynczego rekordu. Publiczne `/lab3` zachowuje dostępność. Szablon CRA i instalacja Bootstrap z przykładu zostają zastąpione przez obecny Vite i MUI. | „Tak — panel /lab4, MUI, bez dodatkowego Bootstrap (zalecane)” |
| D02 | Panel korzysta z logowania e-mailem i dotychczasowego JWT. Operacje biznesowe są dostępne wyłącznie dla Admina. Token istnieje w pamięci klienta. Odświeżenie strony wymaga ponownego logowania. Panel obsługuje wylogowanie i wygaśnięcie. | „Tak — token tylko w pamięci, odświeżenie strony wymaga logowania (zalecane)” |
| D03 | Produkt usuwa się według Lab2. Adres można usunąć, gdy klient nie wskazuje go jako domyślnego adresu do dostawy ani do rozliczeń. Sklep usuwa się bez przypisanych adresów i pracowników. Niezafakturowane zamówienie usuwa się razem z jego pozycjami. Faktura podlega archiwizacji z zachowaniem numeru, kwoty i powiązań. Konflikt zachowuje dane i daje komunikat. | „Tak — usuwanie z ograniczeniami i archiwizacja faktur (zalecane)” |
| D04 | Zachowujemy modele, reguły i kontrakty Lab1/Lab2, w tym osobne POST i PUT oraz tekstowe numery adresowe i niezmiennego właściciela adresu. Panel ma odczytowe listy kategorii, dostawców i klientów oraz odtwarzalne dane demonstracyjne. Przypisania pracowników i adresów domyślnych nadal obsługują istniejące API. | „Tak — listy wyboru i dane demo, przypisania tylko przez istniejące API (zalecane)” |
| D05 | Formularz produktu przyjmuje plik. Przy edycji bez wybrania nowego zachowuje dotychczasowe bajty. Obowiązuje aktualna walidacja API bez dodatkowego limitu typu lub rozmiaru w panelu. | „Zachowaj obecną walidację API; bez dodatkowego limitu formatu i rozmiaru (zalecane)” |
| D06 | Zarchiwizowana faktura znika z bieżącej listy i pozostaje dostępna tylko do odczytu po ID, także z powiązanego zamówienia. Lab4 obejmuje bieżącą listę i podgląd rekordu. | „Ukryj z listy, zachowaj podgląd po ID (zalecane)” |
| D07 | Panel pokazuje i przyjmuje daty z godzinami w UTC, z widoczną etykietą. API otrzymuje wartości UTC. | „Pokazuj i przyjmuj UTC z widoczną etykietą (zalecane)” |

Oddanie nastąpi do repozytorium `Buczu0/zpi` na gałęzi `main`, zgodnie z dotychczasową decyzją lidera. **Akceptacja US1** — 2026-11-28, Europe/Warsaw, lider projektu. „Tak, akceptuję US1 sprintu-04. Rozpocznij implementację jako programista fullstack.” Akceptacja obejmuje 10 stories, 40 kryteriów i D01–D07.

**Akceptacja K1** — 2026-11-28, Europe/Warsaw, lider projektu. „Tak, akceptuję kod K1 sprintu-04. Przejdź do recenzji.” Akceptacja obejmuje dostawę z manifestu 39 plików.

**Akceptacja K2** — 2026-11-28, Europe/Warsaw, lider projektu. „Tak, akceptuję kod K2 sprintu-04. Przejdź do ponownej recenzji.” Akceptacja obejmuje dostawę z manifestu 45 plików.

## Otwarte pytania i blokady

Brak.

## User stories — US1

### S04-US-001 — Wejście do panelu WebStore

**Opis** Jako administrator chcę otworzyć panel z aplikacji WebStore i wybierać zasoby w jednej nawigacji, aby przejść do właściwego formularza lub tabeli.

**Źródło** PDF s. 2, 12–13, 17–19, D01 i D04. **Zależności** WebStore po Lab3 oraz aktywne API Lab2.

- **S04-US-001-KA-01** Strona główna `/` udostępnia odnośnik do `/lab4` oraz nadal otwiera `/lab3` z działającymi ćwiczeniami bez logowania. Panel pokazuje polską nawigację do adresów, produktów, zamówień, faktur i sklepów.
- **S04-US-001-KA-02** Każdy zasób ma adres tabeli i trasę dodawania, edycji oraz potwierdzenia usunięcia lub archiwizacji. Edycja i potwierdzenie wskazują rekord po ID. Wejście bezpośrednie i odświeżenie trasy prowadzą do właściwego widoku po zalogowaniu.
- **S04-US-001-KA-03** Panel działa w istniejącym kliencie Vite i w zbudowanym kliencie udostępnianym przez ASP.NET Core. W obu trybach łączy się z działającym API. Vite używa istniejącego proxy z weryfikacją TLS.
- **S04-US-001-KA-04** Kontrola TypeScript obejmuje panel. Widoki są funkcyjnymi komponentami React, nawigacja używa React Router, współdzielone dane i operacje korzystają z Context API, a tabele i kontrolki panelu wykorzystują MUI.

### S04-US-002 — Logowanie i dostęp administratora

**Opis** Jako administrator chcę zalogować się e-mailem i hasłem oraz bezpiecznie zakończyć sesję, aby panel obsługiwał dane biznesowe w ramach uprawnień przyznanych przez WebStore.

**Źródło** PDF s. 6, 13–17, kontrakt Lab2 oraz D02. **Zależność** S04-US-001.

- **S04-US-002-KA-01** Wejście na chronioną trasę bez sesji pokazuje polski formularz logowania. Poprawne dane Admina wysłane do `POST /api/AccountApi/Login` jako formularz `multipart/form-data` umożliwiają wejście na wybrany ekran panelu.
- **S04-US-002-KA-02** Nieprawidłowe dane logowania pokazują komunikat i pozostawiają formularz do ponownej próby. Konto bez roli `Admin` otrzymuje komunikat o braku uprawnień. Chronione API zwraca 401 bez prawidłowego tokenu i 403 dla poprawnego tokenu bez roli `Admin`.
- **S04-US-002-KA-03** Klient przekazuje token w nagłówku `Authorization: Bearer` do własnego chronionego API. Token jest przechowywany w pamięci aplikacji. Po odświeżeniu przeglądarki panel ponownie wymaga logowania.
- **S04-US-002-KA-04** Wylogowanie albo osiągnięcie terminu `expires_in` usuwa sesję oraz dane ekranów chronionych z pamięci klienta. Odpowiedź 401 dla żądania z aktywną sesją również przełącza na logowanie. Nawigacja wstecz po wylogowaniu pozostawia trasę chronioną niedostępną do czasu logowania.

### S04-US-003 — Wspólna obsługa tabel i formularzy

**Opis** Jako administrator chcę wykonywać operacje w taki sam sposób w każdym zasobie, aby rozpoznać stan zapisu i móc poprawić błędy bez utraty wpisanych informacji.

**Źródło** PDF s. 8–11, 14–19, D01, D03, D04. **Zależności** S04-US-001 i S04-US-002.

- **S04-US-003-KA-01** Każda tabela pobiera rekordy z API, pokazuje dodawanie oraz akcje dostępne dla danego wiersza. Przy co najmniej sześciu rekordach można przejść do kolejnej strony po pięciu wierszach. Wybrana kolumna danych sortuje widoczną listę, a akcja nadal dotyczy rekordu o właściwym ID.
- **S04-US-003-KA-02** Oczekiwanie na dane, pusta lista i błąd pobierania mają odrębne stany. Przy błędzie API lub połączenia widać komunikat i można ponowić odczyt.
- **S04-US-003-KA-03** Dodawanie otwiera pusty formularz, a edycja wczytuje aktualny rekord. Anulowanie wraca do tabeli bez zapisu. `POST` tworzy rekord, a `PUT` z dodatnim ID aktualizuje wybrany rekord. Po sukcesie tabela pokazuje aktualne dane z API, również przy ponownym otwarciu po zalogowaniu.
- **S04-US-003-KA-04** Usuwanie lub archiwizacja wymaga potwierdzenia widocznie wskazanego rekordu. Anulowanie zachowuje rekord. Od wysłania żądania do otrzymania wyniku przycisk blokuje ponowne zgłoszenie tej samej operacji. Sukces usuwa wiersz z bieżącej tabeli po potwierdzeniu przez API.
- **S04-US-003-KA-05** Błędy walidacji 400 i konflikty 409 pokazują polski opis i zachowują dane formularza albo rekord. Brak rekordu lub referencji (404) jest sygnalizowany z możliwością powrotu do listy lub poprawienia wyboru. Błąd połączenia lub serwera zachowuje formularz do ponownej próby. Błędny zapis pozostawia dane bazy bez częściowych zmian.

### S04-US-004 — Adresy klientów i sklepów

**Opis** Jako administrator chcę przeglądać, dodawać, zmieniać i usuwać adresy, aby dane klientów i sklepów były aktualne.

**Źródło** PDF s. 2–5, 8–11, 13–19, reguła P09 Lab1, D03 i D04. **Zależności** S04-US-003, S04-US-008 i S04-US-009 w zakresie listy właścicieli.

- **S04-US-004-KA-01** Tabela i edycja pokazują ID, ulicę, numer budynku, numer lokalu, kod pocztowy, miasto, kraj oraz właściciela zwróconego przez `AddressApi`. Kod pocztowy i numery adresowe pozostają tekstem, w tym wartość `12A`. Pusty numer lokalu jest dozwolony.
- **S04-US-004-KA-02** Dodanie adresu z wymaganymi danymi i dokładnie jednym istniejącym właścicielem z listy klientów albo sklepów utrwala adres. Puste wymagane pola, brak lub nadmiar właścicieli oraz nieistniejąca referencja są odrzucane zgodnie z kontraktem Lab2.
- **S04-US-004-KA-03** Edycja zapamiętuje zmienione dane adresowe przy tym samym właścicielu. Właściciel w formularzu jest wyświetlany bez możliwości zmiany, a API odrzuca próbę zmiany właściciela.
- **S04-US-004-KA-04** `DELETE /api/AddressApi/{id}` zwraca 204 dla adresu niewskazanego jako domyślny klienta. Wskazanie do rozliczeń lub dostawy blokuje usunięcie kodem 409. Dane adresowe, właściciel i wskazania pozostają zachowane przy konflikcie.

### S04-US-005 — Produkty i obrazy

**Opis** Jako administrator chcę zarządzać produktami i ich obrazami, aby utrzymać dane wykorzystywane w zamówieniach.

**Źródło** PDF s. 19, kontrakt `ProductApi`, reguły P05–P06 Lab1, D03–D05. **Zależności** S04-US-003 i S04-US-009.

- **S04-US-005-KA-01** Tabela pokazuje produkt z API, w tym ID, nazwę, cenę, wagę, kategorię, dostawcę i ilość magazynową. Formularz wczytuje również opis i informację o istniejącym obrazie. Ilość magazynowa ma charakter informacyjny.
- **S04-US-005-KA-02** Dodanie wymaga nazwy, opisu, pliku z danymi obrazu, wybranej istniejącej kategorii i dostawcy oraz jawnej nieujemnej ceny i wagi. Cena 0 i waga 0 są dozwolone. Reguły precyzji ceny i skończoności wagi odpowiadają walidacji API.
- **S04-US-005-KA-03** W edycji zapis bez wyboru pliku zachowuje dotychczasowy obraz. Wybranie nowego pliku zapisuje jego bajty. Zmienione pola są dostępne po ponownym odczycie z API. Zapis zachowuje stany magazynowe i historyczne ceny pozycji zamówień.
- **S04-US-005-KA-04** Usuwanie używa istniejącego `DELETE /api/ProductApi/{id}`. Produkt bez powiązań znika po potwierdzeniu. Dowolne powiązanie `ProductStock` lub `OrderProduct`, w tym wpis stanu z ilością 0, daje 409 i zachowuje dane.

### S04-US-006 — Zamówienia i pozycje

**Opis** Jako administrator chcę zapisać zamówienie klienta wraz z pozycjami i terminem dostawy, aby przeglądać i zmieniać jego dane do chwili zafakturowania.

**Źródło** PDF s. 19, kontrakt `OrderApi`, reguły P05 i P07 Lab1, D03, D04 i D07. **Zależności** S04-US-003, S04-US-005 i S04-US-009.

- **S04-US-006-KA-01** Lista pokazuje ID zamówienia, klienta, datę utworzenia, termin dostawy, numer śledzenia, kwotę i powiązaną fakturę, jeśli istnieje. Podgląd zamówienia po ID pokazuje pozycje z produktem, ilością i zapisaną ceną jednostkową, także dla zamówienia zafakturowanego. Data utworzenia, ceny pozycji i kwota pochodzą z API.
- **S04-US-006-KA-02** W formularzu można wybrać klienta, termin dostawy w UTC, numer śledzenia oraz dodać i usunąć pozycje wybrane z istniejących produktów. Zamówienie wymaga co najmniej jednej pozycji, różnych produktów i dodatnich całkowitych ilości. Termin dostawy nie poprzedza daty złożenia. Panel poprawnie obsługuje numer 0 i zachowuje dokładność prawidłowego numeru śledzenia z zakresu `long`.
- **S04-US-006-KA-03** Zapis nowego lub zmienionego niezafakturowanego zamówienia utrwala komplet pozycji i pokazuje kwotę wyliczoną przez serwer. Aktualizacja zachowuje pierwotną datę utworzenia. Edycja zafakturowanego zamówienia pozostawia dane bez zmian i daje konflikt w API.
- **S04-US-006-KA-04** `DELETE /api/OrderApi/{id}` usuwa niezafakturowane zamówienie i jego pozycje w jednej operacji, zachowując klienta i produkty. Istniejące powiązanie z fakturą, również zarchiwizowaną, zwraca 409 i zachowuje całe zamówienie.

### S04-US-007 — Faktury i archiwizacja

**Opis** Jako administrator chcę wystawiać i edytować faktury oraz usuwać nieaktywne faktury z bieżącej listy, aby zachować historię powiązanych zamówień.

**Źródło** PDF s. 2 i 19, kontrakt `InvoiceApi`, reguły P05 i P08 Lab1, D03, D04, D06 i D07. **Zależności** S04-US-003 i S04-US-006.

- **S04-US-007-KA-01** Bieżąca lista zwraca aktywne faktury z ID, numerem, datą i kwotą. Odczyt po ID pokazuje również zestaw przypisanych zamówień. Daty mają widoczne oznaczenie UTC, a kwota pozostaje wartością obliczaną przez API.
- **S04-US-007-KA-02** Utworzenie wymaga numeru, daty wystawienia UTC i niepustego zestawu różnych, istniejących i niezafakturowanych zamówień jednego klienta. Data nie jest wcześniejsza od żadnego zamówienia. Po sukcesie lista pokazuje fakturę i kwotę równą sumie kwot zamówień. Duplikat numeru po normalizacji albo niedozwolony zestaw zamówień pozostawia bazę bez zmian.
- **S04-US-007-KA-03** Edycja aktywnej faktury pozwala zmienić numer i datę, pozostawiając powiązania i kwotę zgodne z regułami Lab1. Zestaw zamówień jest tylko do odczytu. API odrzuca żądanie zmiany zestawu.
- **S04-US-007-KA-04** Potwierdzenie „Archiwizuj” wywołuje `DELETE /api/InvoiceApi/{id}` i po 204 usuwa fakturę z bieżącej listy. `GET /api/InvoiceApi/{id}` nadal zwraca jej dane i informację o archiwizacji. Link z zamówienia i bezpośrednie otwarcie podglądu po ID pokazują status i dane bez możliwości edycji.
- **S04-US-007-KA-05** Archiwizacja zachowuje numer, datę, kwotę i identyfikatory wszystkich powiązanych zamówień po ponownym odczycie z bazy. Numer pozostaje zajęty, a zamówienia pozostają zafakturowane. Próba edycji zarchiwizowanej faktury przez API zwraca 409.

### S04-US-008 — Sklepy stacjonarne

**Opis** Jako administrator chcę przeglądać, dodawać, edytować i usuwać sklepy, aby zarządzać listą placówek.

**Źródło** PDF s. 19, kontrakt `StoreApi`, reguła P09 Lab1, D03 i D04. **Zależność** S04-US-003.

- **S04-US-008-KA-01** Tabela pokazuje ID i nazwę sklepu z API oraz informację o powiązanych adresach i pracownikach. Widok sklepu pokazuje powiązane adresy i identyfikatory pracowników zwrócone przez API. Adres sklepu dodaje się w panelu adresów.
- **S04-US-008-KA-02** Poprawna niepusta nazwa pozwala dodać sklep i zmienić nazwę istniejącego sklepu. Edycja zachowuje adresy i pracowników. Pusta nazwa pokazuje błąd i pozostawia bazę bez zmian.
- **S04-US-008-KA-03** `DELETE /api/StoreApi/{id}` zwraca 204 dla sklepu bez adresów i bez pracowników. Każdy z tych typów powiązania samodzielnie blokuje usunięcie kodem 409. Konflikt pozostawia dane bez zmian.

### S04-US-009 — Dane do wyboru w formularzach i uruchomienia demonstracji

**Opis** Jako administrator chcę wybierać istniejące rekordy po nazwie lub opisie, aby przejść przez CRUD bez ręcznego ustalania identyfikatorów.

**Źródło** PDF s. 2 i 19, modele i relacje Lab1/Lab2, D04. **Zależności** S04-US-002 i istniejąca baza WebStore.

- **S04-US-009-KA-01** Odczytowe listy istniejących kategorii, dostawców i klientów są chronione jak pozostałe API biznesowe. Zwracają identyfikator i nazwę lub etykietę potrzebną do wyboru. Modele odpowiedzi zawierają wyłącznie dane potrzebne w panelu.
- **S04-US-009-KA-02** Formularze pokazują te etykiety oraz wybory sklepów, produktów i zamówień dostępne z istniejących API. Zapis przekazuje identyfikatory właściwych rekordów. Pusta lista lub nieudany odczyt ma widoczny stan, a wymaganej niedostępnej referencji nie można zapisać.
- **S04-US-009-KA-03** Udokumentowany krok przygotowuje w lokalnej bazie demonstracyjnej co najmniej klienta, dostawcę, kategorię i dane potrzebne do przejścia przez formularze. Opis podaje oddzielny scenariusz dla konta Admin z konfiguracji środowiska i przykładowe dane pozwalające odtworzyć zapisy oraz konflikty. Przygotowanie danych demo wymaga jawnego uruchomienia przez osobę sprawdzającą.

### S04-US-010 — Weryfikacja integracji i oddanie sprintu

**Opis techniczny** Udokumentować powtarzalne uruchomienie WebStore i sprawdzić cały CRUD przez przeglądarkę, API i SQL Server.

**Źródło** PDF s. 5, 13, 18–19, zasady projektu i D01–D07. **Zależności** S04-US-001–009.

- **S04-US-010-KA-01** README opisuje przygotowanie bazy i danych demo, konfigurację konta i logowania, start panelu w Vite i ASP.NET Core oraz sprawdzenie CRUD w Swaggerze w trybie Development. Kroki odtwarzają scenariusz na odrębnej bazie demonstracyjnej.
- **S04-US-010-KA-02** Kompilacja rozwiązania i kontrola typów przechodzą. Pełna regresja Lab1–Lab3 przechodzi z aktualizacją testów uprzednio oczekujących 405 dla czterech nowych operacji DELETE. Testy HTTP i SQL potwierdzają sukces, 401, 403, 404 i konflikty usuwania, integralność relacji oraz trwałość archiwizacji. Migracja archiwizacji zachowuje wcześniejsze faktury jako aktywne wraz z ich danymi i powiązaniami.
- **S04-US-010-KA-03** Programista i, po akceptacji kodu, recenzent sprawdzają logowanie, wygaśnięcie sesji, wylogowanie, listę, dodanie, zmianę, anulowanie i usunięcie lub archiwizację każdego zasobu w przeglądarce. Swagger potwierdza działanie API dla Admina, między innymi CRUD adresów. Wyniki kryteriów trafiają do dokumentu sprintu.
- **S04-US-010-KA-04** Po pozytywnej recenzji oddanie jest potwierdzone identyfikatorem commita na `origin/main`. Dostawa zawiera kod, migrację, źródłowy PDF i dokumentację. Zawartość repozytorium pomija dane uwierzytelniające, instalowane pakiety, wyniki kompilacji i pliki tymczasowe.

## Pokrycie PDF

| Źródło | Odpowiedź w US1 |
| --- | --- |
| S. 2–5 — integracja React, backend CRUD adresów, weryfikacja w Swaggerze | S04-US-001, S04-US-002, S04-US-004, S04-US-010. Obowiązują ustalone kontrakty i uprawnienia Lab2. |
| S. 5–13 — wariant klasowy | PDF dopuszcza wybranie jednego wariantu. D01 wskazuje funkcyjny. Zachowania wspólne pokrywają S04-US-001, S04-US-003 i S04-US-004. |
| S. 13–18 — wariant funkcyjny, Context API, tabela, formularze, routing, uruchomienie | S04-US-001–004 oraz S04-US-010. Uzgodnienia D01–D04 dostosowują przykład do Vite i istniejących API. |
| S. 18–19 — zrzuty tabeli, dodawania, edycji i potwierdzenia | S04-US-003 i S04-US-004. Wymagania dotyczą zachowania pokazanych kontrolek w stylu istniejącego WebStore. |
| S. 19 — CRUD pozostałych zasobów Lab2 | S04-US-005–009. Archiwizacja faktur i ograniczenia usuwania wynikają z D03 i D06. |

## Implementacja — K1

Kod zrealizowano dla US1 i decyzji D01–D07. Panel `/lab4` jest częścią istniejącego WebStore. Przeglądarka używa React/TypeScript, React Router i Context API, a ekrany panelu używają Material UI oraz DataGrid. Kod logowania i kod tabeli są pobierane osobno. Dane i uprawnienia pochodzą z istniejącego ASP.NET Core i SQL Server.

| Zakres US1 | Dostawa |
| --- | --- |
| S04-US-001–003 | Wejście z WebStore, bezpośrednie trasy panelu, sesja JWT w pamięci, polska nawigacja, stronicowanie i sortowanie. Formularze utrzymują dane przy nieudanym zapisie i wymagają potwierdzenia usunięcia. |
| S04-US-004–005 | Adresy z niezmiennym właścicielem i blokadą usuwania adresów domyślnych. Produkty z plikiem obrazu, zachowaniem bajtów podczas edycji i dotychczasowymi ograniczeniami usuwania. |
| S04-US-006–008 | Zamówienia z pozycjami, dokładnym 64-bitowym numerem śledzenia i czasem UTC. Zafakturowane zamówienia zachowują historię. Faktury otrzymują archiwizację i podgląd po ID, a sklepy usuwanie z kontrolą adresów i pracowników. |
| S04-US-009 | `GET /api/LookupsApi` zwraca etykiety kategorii, dostawców i klientów. Dane demonstracyjne są jawnie inicjowane w Development i obejmują scenariusze wyboru, stronicowania oraz konfliktów. |
| S04-US-010 | README opisuje start, dane demonstracyjne i przebiegi weryfikacji. Migracja `20261128123353_ArchiveInvoices` dodaje flagę `IsArchived` z wartością domyślną `false`, zachowując wcześniejsze faktury. |

### Uruchomienie i sprawdzenia

Panel uruchamia się według [instrukcji w README](../../README.md#panel-administratora-lab4). Do lokalnej demonstracji wystarczają odrębna baza, migracje, jawna opcja `DemoData:Enabled=true` oraz dane konta Admin i klucz JWT przekazywane przez środowisko. Kod używa zatwierdzonego proxy Vite z walidacją certyfikatu HTTPS.

| Sprawdzenie | Wynik |
| --- | --- |
| `dotnet build WebStore.sln --no-restore` | TypeScript, Vite i .NET zbudowane pomyślnie. MSBuild zgłosił 0 błędów i 0 ostrzeżeń. Vite zgłosił ostrzeżenie o rozmiarze ładowanego na żądanie pakietu tabeli, 538,24 kB przed gzip i 160,09 kB po gzip. |
| `dotnet test WebStore.sln --no-build --no-restore` | 129/129 przeszło, 0 pominięć. Sześć nowych testów SQL Server LocalDB sprawdza usuwanie i konflikty, zachowanie historii faktur, listy wyboru oraz migrację bazy z wcześniejszą fakturą. Sprawdzenia autoryzacji i OpenAPI obejmują nowe operacje. |
| Chrome, klient zbudowany w ASP.NET Core oraz Vite | Potwierdzono poprawne i błędne logowanie, ponowne logowanie po odświeżeniu, wylogowanie, ochronę po powrocie w historii i automatyczne wygaśnięcie. Testy HTTP potwierdziły 401 oraz 403 dla konta bez roli Admin. |
| Chrome, zapis i odczyt | Przejścia dla pięciu zasobów objęły dodanie, edycję, anulowanie, usunięcie lub archiwizację. Potwierdzono zachowanie domyślnego adresu i sklepu z adresem przy konflikcie, odtworzenie faktury z zamówienia, pełny numer `9223372036854775807`, pięć wierszy na stronę i sortowanie. |
| Chrome, walidacja i odczyt | W Vite wymuszono błąd połączenia i skutecznie ponowiono odczyt. Panel zachował dane po błędzie zapisu. Cena ujemna i ujemna waga poniżej precyzji liczby zostały odrzucone, a jawne zero zostało zapisane. |
| Swagger Development | Autoryzowany cykl adresu zwrócił kolejno POST 201, GET 200, PUT 200, DELETE 204 i GET 404. |
| Regresja Lab3 | Osiem publicznych widoków działało po zmianie strony głównej. Sprawdzono obie listy i ich walidację ceny, imię i nazwisko, linki, licznik, komponent potomny, odpowiedzi Tak/Nie i obie galerie. |
| Przygotowanie i sprzątanie demonstracji | Dwa starty z włączoną inicjalizacją zachowały sześć sklepów. Weryfikację wykonano na odrębnej bazie. Zatrzymano podglądy testowe, usunięto ich bazę i pliki tymczasowe. |

Kryteria wymagające akceptacji kodu, niezależnej recenzji i oddania na `origin/main` pozostają do realizacji na kolejnych etapach.

### Identyfikacja dostawy K1

Bazowy commit `d80ddafbf81babc7a87c42a795b2b7b8730b161b` na `main`. Manifest obejmuje 39 plików dostawy. Sumy SHA-256 opisują bieżącą treść plików. Brak usuniętych plików. Raport sprintu i źródłowy PDF są dokumentacją przebiegu.
d80ddafbf81babc7a87c42a795b2b7b8730b161b
` na `main`. Manifest obejmuje 39 plików dostawy. Sumy SHA-256 opisują bieżącą treść plików. Brak usuniętych plików. Raport sprintu i źródłowy PDF są dokumentacją przebiegu.

| Ścieżka | Zmiana | SHA-256 |
| --- | --- | --- |
| `README.md` | Zmieniony | `ee271523e8a0b0240e6edb23f1ccf3f6fc043de2b23afbfd9253738bc4d710de` |
| `WebStore.DAL/Migrations/20261128123353_ArchiveInvoices.cs` | Dodany | `d9a8e75a06e7c422050e212ffc6eb2e5e68f698a9272834b0e4fa99d9270b391` |
| `WebStore.DAL/Migrations/20261128123353_ArchiveInvoices.Designer.cs` | Dodany | `11a0a099e980b071e3c73adb89df9ae226a8d885c24d89d15c5f40265500c206` |
| `WebStore.DAL/Migrations/ApplicationDbContextModelSnapshot.cs` | Zmieniony | `657aa79597ff87f13a542ea01ed05fe8a7370bf0dfade3b478675ec9a8cefade` |
| `WebStore.Model/DataModels/Invoice.cs` | Zmieniony | `089eec1c1a0bbdbe7d53334899e2c8ec9925869bac647513ae4cd08df886c913` |
| `WebStore.Services/ConcreteServices/AddressService.cs` | Zmieniony | `3a7c5e4d90db24470229b49788ebc95c9fded2942747212124d87d885b0dae54` |
| `WebStore.Services/ConcreteServices/InvoiceService.cs` | Zmieniony | `7fb76e3c01a868a23b2c2ca895b333900e3bb37962d58c1ba071bc9c12aa1694` |
| `WebStore.Services/ConcreteServices/OrderService.cs` | Zmieniony | `b98727dac859ee7bb9f24bb75caed5f59de22bb459902db77c24a6239474b5b1` |
| `WebStore.Services/ConcreteServices/StoreService.cs` | Zmieniony | `01ff79ef8760d7aa5418332f2b4d06a203ad3fbbb155c76385be3d2d337e35ec` |
| `WebStore.Services/Interfaces/IAddressService.cs` | Zmieniony | `c62a947943865d43c37d26002a2c554c02207523b03b9360e28ed78d725e126b` |
| `WebStore.Services/Interfaces/IInvoiceService.cs` | Zmieniony | `d7b4b8182e2ef7b93bd49c3bd688f54e1d04425da383f297f597e05b61161e0f` |
| `WebStore.Services/Interfaces/IOrderService.cs` | Zmieniony | `1061606b48bfebe79de6a3faffef1c716624672f08b4eb543c9a98a7ca5a0071` |
| `WebStore.Services/Interfaces/IStoreService.cs` | Zmieniony | `e6a8506bb1fe128b5a87ef73f14f9564948e8c8d483aade7e0cd6869e5e2451d` |
| `WebStore.Tests/IntegrationTests/ApiConfigurationTests.cs` | Zmieniony | `ef5bb07682067baf9116e71aa5d9f98450c6d16519ab3939f677b56027604129` |
| `WebStore.Tests/IntegrationTests/AuthenticationApiTests.cs` | Zmieniony | `35325a6cfb739a01d1b2d6679e00b104bdc43f3f82df58a7cc1e18138bf29aa9` |
| `WebStore.Tests/IntegrationTests/BusinessApiTests.cs` | Zmieniony | `212d3c8d3dc81141ad28f5b5b064e2b99441ad5e1b8d2673f6e16720fed86695` |
| `WebStore.Tests/IntegrationTests/Lab4ApiTests.cs` | Dodany | `0d95ac44a2c041d67b4a70d16d6c8b4ea8679dcc6fd7b2eed74ae78e96c5040f` |
| `WebStore.Tests/IntegrationTests/SqlServerTests.cs` | Zmieniony | `1ca5be20c7fe24f779701e39e350f85b1a1a0932173edcc46217dc8b219f6ad9` |
| `WebStore.ViewModels/VM/InvoiceVm.cs` | Zmieniony | `eafee440e58b17af44fd1a6bcdc8e48893f0b875203d6d6395c64e0e07db23ee` |
| `WebStore.ViewModels/VM/LookupsVm.cs` | Dodany | `acf9b6d27270525fb08aa557f3a2ed03146e64b506328bb41d2f4367fc3383ef` |
| `WebStore.Web/ClientApp/package-lock.json` | Zmieniony | `c2688cacec52dfe8e201cb5cbc26bff8226558af8a52a8ff03e07e38bcac6d8b` |
| `WebStore.Web/ClientApp/package.json` | Zmieniony | `a7d3d9d1fed5798dac36347e8712c483239b28318a80afeaf0920a1b4d6675c5` |
| `WebStore.Web/ClientApp/src/lab4/api.tsx` | Dodany | `0fccd2949f4519575d975455e1b00a84f32b7e35ab550679d229b3d6308e021e` |
| `WebStore.Web/ClientApp/src/lab4/forms.tsx` | Dodany | `7c4f66e6469674c2195444396bae8733f5d3155931ef7cad841ac77674448b21` |
| `WebStore.Web/ClientApp/src/lab4/lab4.css` | Dodany | `6c399a633263369d67177710001ba788398b63f5aa4695115b3ddeb0abcba3a8` |
| `WebStore.Web/ClientApp/src/lab4/Lab4App.tsx` | Dodany | `41836bccf5ef9c9283ba7c20bf0ab1f6a41d2642a1b1a3d85b3173d6a930e327` |
| `WebStore.Web/ClientApp/src/lab4/models.ts` | Dodany | `a8b963c0d7f38ea609f9f8ad335388971f413386d67ca20ce073ca07a1eaaf9f` |
| `WebStore.Web/ClientApp/src/lab4/ResourceGrid.tsx` | Dodany | `aba1a03869561728a5046a57320cae1bb0c7f669ce2617a20de8b7fe007f7431` |
| `WebStore.Web/ClientApp/src/lab4/views.tsx` | Dodany | `0f1787247415fade3a073947c595aeb2f47719610b788bc01a59c39a986486c7` |
| `WebStore.Web/ClientApp/src/main.jsx` | Zmieniony | `aa9f6b281dc5b3a513f7c36aa2afc793989f2f8ec4888ce869cf5d36a1c8af6f` |
| `WebStore.Web/ClientApp/src/styles.css` | Zmieniony | `142b72ed2b5c3e15c3ea156e2a82d4cc408315e966b60c3325bc268b3bf0074f` |
| `WebStore.Web/ClientApp/tsconfig.json` | Zmieniony | `f0807965c989d580a75fee967ff6b89401fc8b9e1ed0da03dfd74c6d92fc5a13` |
| `WebStore.Web/Configuration/DemoData.cs` | Dodany | `9501562b80cbcabcb64df77677dd91ec28dff946604863006675fd4114aa3c68` |
| `WebStore.Web/Controllers/AddressApiController.cs` | Zmieniony | `f91f973a73d85af05bbffc4b09ca9d7a5035d861a0edc5e551e9fa0843cb5d53` |
| `WebStore.Web/Controllers/InvoiceApiController.cs` | Zmieniony | `331987c81a83fb5d09a15be831e106ebc85bc6a8a05dab83e4e64afc86eda0a4` |
| `WebStore.Web/Controllers/LookupsApiController.cs` | Dodany | `3d32797bb2974c4c42fa3e716acf82b5d5d83040719eb478f1c6a539eb68bf2e` |
| `WebStore.Web/Controllers/OrderApiController.cs` | Zmieniony | `bd883da5778c51044192ec43544bcb14fa47d3b47873779a4228ba437ff68e5a` |
| `WebStore.Web/Controllers/StoreApiController.cs` | Zmieniony | `6330488289b11d469d2c7005072a8f7f7f38ad2aaa32617b28bfd2ecd21d017f` |
| `WebStore.Web/Program.cs` | Zmieniony | `08c0e1ca517cbd39f9f478e9679fc092c75263b278df3ab019396b1e7b406272` |

## Recenzja K1

Recenzja z 2026-11-28, Europe/Warsaw, dla US1 i zaakceptowanej K1. Potwierdzono zgodność 39 plików z manifestem, bazowy commit `d80ddafbf81babc7a87c42a795b2b7b8730b161b` i skrót źródłowego PDF.

**Wynik `WYMAGA_POPRAWEK`.** Spełniono 38 z 40 kryteriów. S04-US-005-KA-03 jest niespełnione. Kryterium S04-US-010-KA-04 czeka na pozytywną recenzję poprawionej wersji i potwierdzenie publikacji.

- Na Windows niezależnie wykonano `dotnet build WebStore.sln --no-restore`. MSBuild zgłosił zero błędów i ostrzeżeń. Vite zgłosił pakiet tabeli 538,24 kB przed gzip.
- `dotnet test WebStore.sln --no-build --no-restore` potwierdziło **129/129**, bez niepowodzeń i pominięć. Regresja obejmuje testy na SQL Server LocalDB.
- W Chrome sprawdzono panel przez ASP.NET Core i Vite, a także Swagger i Lab3. Weryfikacja korzystała z odrębnej bazy, rzeczywistych kont z rolą Admin i bez roli oraz pomocniczych scenariuszy kontrolowanego błędu połączenia i odpowiedzi 401. Usunięto podglądy, dane i tymczasowe skrypty recenzji.

### Wyniki kryteriów

| Kryterium | Wynik | Sposób sprawdzenia i wynik rzeczywisty |
| --- | --- | --- |
| S04-US-001-KA-01 | `SPEŁNIONE` | Ze strony głównej otwarto panel i Lab3. Panel ma polskie odnośniki do pięciu zasobów. Powtórzono osiem publicznych widoków Lab3 bez logowania. |
| S04-US-001-KA-02 | `SPEŁNIONE` | Sprawdzono nawigację do list, dodawania, edycji według ID i potwierdzenia dla pięciu zasobów. Bezpośrednia chroniona trasa oraz jej odświeżenie po logowaniu prowadzą do właściwego widoku. |
| S04-US-001-KA-03 | `SPEŁNIONE` | Klient z lokalnego `dotnet publish` obsłużył ścieżki przez HTTPS. Klient Vite zalogował użytkownika i pobrał dane z tego samego API przez proxy z zaufanym certyfikatem. |
| S04-US-001-KA-04 | `SPEŁNIONE` | Pełna kompilacja wykonała `tsc --noEmit`. Przegląd potwierdził funkcyjny React/TypeScript, React Router, Context API oraz kontrolki MUI i DataGrid. |
| S04-US-002-KA-01 | `SPEŁNIONE` | Chroniony widok pokazał polski formularz. Poprawny formularz `multipart/form-data` dał 200 dla Admina i udostępnił wybraną trasę. |
| S04-US-002-KA-02 | `SPEŁNIONE` | Błędne hasło dało 401 i możliwość ponowienia. Rzeczywiste konto bez roli zalogowało się z 200, a chronione listy wyboru odpowiedziały 403. Panel pokazał komunikat i formularz. Zestaw HTTP sprawdził także przypadki braku tokenu. |
| S04-US-002-KA-03 | `SPEŁNIONE` | Żądania biznesowe używają nagłówka Bearer. Sprawdzono puste magazyny `localStorage` i `sessionStorage` oraz powrót do logowania po odświeżeniu. |
| S04-US-002-KA-04 | `SPEŁNIONE` | Wylogowanie, powrót w historii, odpowiedź 401 podczas sesji i naturalne wygaśnięcie jednominutowej sesji testowej pokazały logowanie i usunęły chroniony widok. |
| S04-US-003-KA-01 | `SPEŁNIONE` | Każda lista korzysta z API i wspólnej konfiguracji DataGrid. W sklepach pierwsza strona miała pięć rekordów, kolejna szósty. Sortowanie i późniejsze operacje dotyczyły właściwych ID. |
| S04-US-003-KA-02 | `SPEŁNIONE` | Zaobserwowano ładowanie i pustą tabelę oraz błąd po przerwaniu odczytu. Po ponowieniu wróciła tabela z rekordami. |
| S04-US-003-KA-03 | `SPEŁNIONE` | Dla pięciu zasobów wykonano POST i PUT. Formularze wczytują rekord z API. Anulowana zmiana nazwy sklepu pozostawiła dotychczasową wartość, a odczyt po zapisach i ponownym logowaniu pokazywał zapisane dane. |
| S04-US-003-KA-04 | `SPEŁNIONE` | Potwierdzono lub anulowano operację usunięcia albo archiwizacji w pięciu zasobach. Wiersze znikały po odpowiedzi 204. Przy opóźnionej operacji przycisk był zablokowany. Przegląd potwierdził odrębną ochronę wielokrotnego zatwierdzania usunięcia. |
| S04-US-003-KA-05 | `SPEŁNIONE` | Pusta nazwa sklepu dała 400 z polskim komunikatem i zachowaniem pola. Usunięcie powiązanego adresu i sklepu dało 409. Testy HTTP potwierdziły 404 dla braku rekordu lub referencji. Po przerwanym POST formularz zachował wpis i umożliwił ponowienie. Testy SQL potwierdziły integralność. |
| S04-US-004-KA-01 | `SPEŁNIONE` | W tabeli i edycji sprawdzono pola adresu i właściciela. Numer `12A` zachowano jako tekst, a brak lokalu zapisano jako `null`. |
| S04-US-004-KA-02 | `SPEŁNIONE` | Panel pozwolił wybrać istniejącego właściciela i zapisać adres. Testy walidacji odrzuciły brak, dwóch właścicieli i niepoprawne referencje. Przegląd potwierdził wybór sklepu jako właściciela. Test SQL zapisał adres z powiązaniem do sklepu. |
| S04-US-004-KA-03 | `SPEŁNIONE` | Zmiana miasta zachowała ID właściciela. Kontrolka właściciela była zablokowana w edycji. Testy usługi i API potwierdziły odrzucenie zmiany właściciela. |
| S04-US-004-KA-04 | `SPEŁNIONE` | Usunięcie wolnego adresu dało 204 i następnie 404 przy odczycie. Domyślny adres zablokowano w panelu. Test SQL potwierdził obie referencje domyślne oraz zachowanie wskazań. |
| S04-US-005-KA-01 | `SPEŁNIONE` | Sprawdzono tabelę z ceną, wagą, etykietami kategorii i dostawców oraz stanem. Edycja wczytała opis i informację o obrazie. |
| S04-US-005-KA-02 | `SPEŁNIONE` | Próby w Vite odrzuciły cenę `12,501` i wagę `1e39`, a dopuściły oba zera. Zapis i tabela zachowały dokładną cenę `9999999999999999,99`. Regresja HTTP i SQL sprawdziła wymagane dane i referencje. |
| S04-US-005-KA-03 | `NIESPEŁNIONE` | W pojedynczej karcie zapis bez nowego pliku zachowuje obraz, a wybór innego pliku zmienia bajty. W dwóch kartach zapis samego opisu przywrócił starszy obraz już zastąpiony w drugiej karcie. Usterka S04-K1-U01. |
| S04-US-005-KA-04 | `SPEŁNIONE` | Niepowiązany produkt usunięto w Chrome. Powtórzone testy HTTP i SQL potwierdziły konflikty dla powiązania z zamówieniem i stanem magazynowym, również zerowym. |
| S04-US-006-KA-01 | `SPEŁNIONE` | Lista pokazała klienta, czas UTC, numer śledzenia i kwotę. Podgląd pokazał ilość i cenę jednostkową. Po zafakturowaniu podgląd zawierał także link do faktury. |
| S04-US-006-KA-02 | `SPEŁNIONE` | W Chrome zapisano termin w UTC, numer `0` i dokładne `9223372036854775807`, z ponownym odczytem i edycją. Zestaw testów sprawdził brak pozycji, duplikaty, nieprawidłowe ilości, wcześniejszą dostawę i referencje. |
| S04-US-006-KA-03 | `SPEŁNIONE` | Zmiana ilości na 3 podniosła kwotę do 37,50 dla ceny 12,50. Powtórzone testy weryfikują zachowanie daty utworzenia i konflikt edycji zafakturowanego zamówienia. |
| S04-US-006-KA-04 | `SPEŁNIONE` | Usunięto niezafakturowane zamówienie w panelu. Test SQL sprawdził usunięcie pozycji bez utraty klienta i produktów oraz 409 dla zamówienia z fakturą aktywną i zarchiwizowaną. |
| S04-US-007-KA-01 | `SPEŁNIONE` | Aktywna faktura miała numer, datę UTC i kwotę na liście. Podgląd po ID wskazał przypisane zamówienie. |
| S04-US-007-KA-02 | `SPEŁNIONE` | Utworzono fakturę przez wybór istniejącego zamówienia. Kwota wyniosła 37,50, zgodnie z zapisem zamówienia. Testy HTTP i SQL weryfikują reguły dat, klienta, przypisań i unikalności numeru. |
| S04-US-007-KA-03 | `SPEŁNIONE` | Zmieniono numer i datę aktywnej faktury w panelu. Zamówienie miało zablokowaną kontrolkę. Testy API potwierdziły odrzucenie zmiany zestawu. |
| S04-US-007-KA-04 | `SPEŁNIONE` | Po anulowaniu faktura pozostała na liście. DELETE 204 usunęło ją z listy. Status „Zarchiwizowana” i powiązanie były widoczne z zamówienia i po bezpośrednim wejściu po ID. Kod podglądu i edycji zapewnia tryb tylko do odczytu. |
| S04-US-007-KA-05 | `SPEŁNIONE` | Test SQL potwierdził trwałość statusu, numeru, daty, kwoty i powiązań, zajęty numer, blokadę zmiany oraz zachowanie zafakturowania. Podgląd po odświeżeniu pozostał dostępny. |
| S04-US-008-KA-01 | `SPEŁNIONE` | Tabela pokazała ID, nazwę i liczby powiązań. Docelowy widok korzysta z GET po ID i wyświetla adresy oraz identyfikatory pracowników. Regresja API sprawdziła oba rodzaje powiązań. |
| S04-US-008-KA-02 | `SPEŁNIONE` | Dodano i zmieniono nazwę sklepu. Pusta nazwa dała 400. Powtórzone testy sprawdzają zachowanie przypisań i dotychczasowego rekordu po błędnym zapisie. |
| S04-US-008-KA-03 | `SPEŁNIONE` | Sklep bez powiązań usunięto. Sklep demo z adresem zwrócił 409 i pozostał. Osobne przypadki SQL potwierdziły blokadę przez sam adres i przez samego pracownika. |
| S04-US-009-KA-01 | `SPEŁNIONE` | Zweryfikowano rzeczywiste 403 w przeglądarce, 401 i 403 w testach HTTP oraz etykiety i ID w odpowiedzi kategorii, dostawców i klientów. Projekcje DTO obejmują tylko etykiety i ID. |
| S04-US-009-KA-02 | `SPEŁNIONE` | Panel zapisał identyfikatory wybranych encji. W odizolowanej próbie pustych list kategorię i dostawcę oznaczono jako niedostępnych. Awaria odczytu pokazała komunikat, a po przywróceniu połączenia ponowienie przeszło. |
| S04-US-009-KA-03 | `SPEŁNIONE` | Dwie instancje Development uruchomione z jawnym przygotowaniem na tej samej bazie udostępniły sześć sklepów bez duplikacji, wymagane dane wyboru i adresy do próby konfliktu. Konto Admin przygotowano z konfiguracji środowiska. |
| S04-US-010-KA-01 | `SPEŁNIONE` | README opisuje osobną bazę, środowisko, domyślnego administratora jako opcjonalne konto, oba tryby klienta i Swagger. Weryfikację wykonano z osobną bazą oraz lokalnymi Vite i ASP.NET Core. |
| S04-US-010-KA-02 | `SPEŁNIONE` | Kompilacja i kontrola typów przeszły. Wszystkie 129 testów przeszło bez pominięć. Regresja Lab3 przeszła w Chrome. Testy nowych operacji potwierdziły kody HTTP, integralność i migrację aktywnej faktury z wcześniejszego schematu. |
| S04-US-010-KA-03 | `SPEŁNIONE` | Niezależnie sprawdzono logowanie, wylogowanie i wygaśnięcie sesji oraz cykle pięciu zasobów z anulowaniem. Swagger wykonał POST 201, GET 200, PUT 200, DELETE 204, GET 404. Wyniki zapisano w tym raporcie. |
| S04-US-010-KA-04 | `NIEZWERYFIKOWANE` | Przekazanie na `origin/main` czeka na poprawkę S04-K1-U01 i pozytywną recenzję poprawionej dostawy. |

### Usterka S04-K1-U01 — zapis opisu przywraca poprzedni obraz produktu

Powiązanie z S04-US-005-KA-03 i D05. Wpływ operacyjny to utrata obrazu zapisanego w drugiej sesji, mimo że późniejszy zapis nie zawiera wyboru pliku. Sytuacja jest możliwa również dla jednego administratora z dwiema kartami otwartymi równocześnie.

1. Zalogować się w dwóch kartach i otworzyć edycję tego samego produktu z obrazem A.
2. W drugiej karcie wybrać obraz B, zapisać i odczytać odpowiedź 200 z bajtami B.
3. W pierwszej karcie, bez odświeżania, zmienić wyłącznie opis i zapisać.
4. Ponownie odczytać produkt przez jego trasę edycji lub GET po ID.

**Oczekiwany wynik** Zmiana opisu bez wyboru pliku zachowuje zapisany obraz B. Jeżeli operacja nie może być wykonana na odczytanej wcześniej wersji, czytelny konflikt pozwala ponowić edycję po ponownym odczycie.

**Wynik rzeczywisty** Oba zapisy zwróciły 200. Opis zmienił się, a kolejny GET zwrócił ponownie A. Rozmiar obrazu zmienił się z 566 800 na 349 004 bajty w drugiej karcie, a po zapisie opisu wrócił do 566 800 bajtów. Porównanie zawartości potwierdziło powrót do identycznych bajtów A.

**Miejsce w kodzie** `WebStore.Web/ClientApp/src/lab4/forms.tsx:142` używa `record?.imageBytes` z chwili otwarcia formularza jako wartości PUT, gdy pole pliku jest puste. Serwer zapisuje odebraną wartość jako pełną treść obrazu.

## Implementacja — K2

K2 usuwa usterkę S04-K1-U01 z kryterium S04-US-005-KA-03. Zapis formularza bez nowego pliku pomija `imageBytes` w żądaniu PUT. Aktualizacja danych zachowuje w transakcji obraz zapisany w bazie, więc wcześniejsze wczytanie formularza nie wpływa na bajty zachowanego obrazu.

POST nadal wymaga obrazu. PUT z niepustym polem `imageBytes` zastępuje obraz, a PUT z polem pominiętym aktualizuje dane produktu. Jawne `null`, pusty obraz i błędny Base64 zwracają 400. Schemat Swaggera rozróżnia te operacje. Do uruchomienia służy dotychczasowa [instrukcja Lab4 w README](../../README.md#panel-administratora-lab4).

### Sprawdzenia programisty K2

| Sprawdzenie | Wynik |
| --- | --- |
| Chrome z klientem ASP.NET Core i odrębną bazą | Utworzono produkt z obrazem A i otwarto jego edycję w dwóch kartach. Druga karta wysłała obraz B i dostała 200. Starsza karta zapisała zmieniony opis bez pola `imageBytes` i dostała 200. Odpowiedź PUT, ponowny GET i kolejny zapis opisu zwróciły dokładne bajty B. A i B miały odpowiednio 566 800 oraz 349 004 bajty. |
| `dotnet build WebStore.sln --no-restore` | Kompilacja .NET, TypeScript i Vite przeszła. MSBuild zgłosił zero błędów i zero ostrzeżeń. Vite nadal sygnalizuje rozmiar pobieranego na żądanie pakietu tabeli, 538,24 kB przed gzip. |
| `dotnet test WebStore.sln --no-build --no-restore` | **131/131**, bez niepowodzeń i pominięć. Dwa nowe testy HTTP na SQL Server LocalDB sprawdzają zachowanie obrazu zastąpionego po pierwszym odczycie, ilości i zapisanej ceny pozycji zamówienia oraz walidację POST i PUT. Test Swaggera sprawdza wymaganie pola tylko w POST. |

Po próbie usunięto odrębną bazę, lokalny podgląd i pliki tymczasowe.

### Identyfikacja dostawy K2

Bazowy commit `d80ddafbf81babc7a87c42a795b2b7b8730b161b` na `main`. Manifest obejmuje 45 plików dostawy. Od K1 zmieniło się 10 plików związanych z obsługą obrazu, testami i dokumentacją. Brak usuniętych plików. Raport sprintu i PDF stanowią dokumentację przebiegu.

| Ścieżka | Zmiana | SHA-256 |
| --- | --- | --- |
| `README.md` | Zmieniony | `3db028675076567de5775826f23234ff7b90896f560b45bd83691fe1cd132f3f` |
| `WebStore.DAL/Migrations/20261128123353_ArchiveInvoices.cs` | Dodany | `d9a8e75a06e7c422050e212ffc6eb2e5e68f698a9272834b0e4fa99d9270b391` |
| `WebStore.DAL/Migrations/20261128123353_ArchiveInvoices.Designer.cs` | Dodany | `11a0a099e980b071e3c73adb89df9ae226a8d885c24d89d15c5f40265500c206` |
| `WebStore.DAL/Migrations/ApplicationDbContextModelSnapshot.cs` | Zmieniony | `657aa79597ff87f13a542ea01ed05fe8a7370bf0dfade3b478675ec9a8cefade` |
| `WebStore.Model/DataModels/Invoice.cs` | Zmieniony | `089eec1c1a0bbdbe7d53334899e2c8ec9925869bac647513ae4cd08df886c913` |
| `WebStore.Services/ConcreteServices/AddressService.cs` | Zmieniony | `3a7c5e4d90db24470229b49788ebc95c9fded2942747212124d87d885b0dae54` |
| `WebStore.Services/ConcreteServices/InvoiceService.cs` | Zmieniony | `7fb76e3c01a868a23b2c2ca895b333900e3bb37962d58c1ba071bc9c12aa1694` |
| `WebStore.Services/ConcreteServices/OrderService.cs` | Zmieniony | `b98727dac859ee7bb9f24bb75caed5f59de22bb459902db77c24a6239474b5b1` |
| `WebStore.Services/ConcreteServices/ProductService.cs` | Zmieniony | `7d56e9a5b4ac7c35e6561355f0ede643085cdef1328f899ed510288f1ccf96b4` |
| `WebStore.Services/ConcreteServices/StoreService.cs` | Zmieniony | `01ff79ef8760d7aa5418332f2b4d06a203ad3fbbb155c76385be3d2d337e35ec` |
| `WebStore.Services/Configuration/Profiles/MainProfile.cs` | Zmieniony | `e1d3484c531ff40e36f25c315ea17357abc663c2cf9ea762abc6cb848675e657` |
| `WebStore.Services/Interfaces/IAddressService.cs` | Zmieniony | `c62a947943865d43c37d26002a2c554c02207523b03b9360e28ed78d725e126b` |
| `WebStore.Services/Interfaces/IInvoiceService.cs` | Zmieniony | `d7b4b8182e2ef7b93bd49c3bd688f54e1d04425da383f297f597e05b61161e0f` |
| `WebStore.Services/Interfaces/IOrderService.cs` | Zmieniony | `1061606b48bfebe79de6a3faffef1c716624672f08b4eb543c9a98a7ca5a0071` |
| `WebStore.Services/Interfaces/IProductService.cs` | Zmieniony | `3f12bde0fa91cab1439cb3b8180430429c413983b2d03e848dea857db30b1970` |
| `WebStore.Services/Interfaces/IStoreService.cs` | Zmieniony | `e6a8506bb1fe128b5a87ef73f14f9564948e8c8d483aade7e0cd6869e5e2451d` |
| `WebStore.Tests/IntegrationTests/ApiConfigurationTests.cs` | Zmieniony | `0fc1c12bbe09c115a4c162516866ee77ae0fd72db769ef47369e9cb65e309c57` |
| `WebStore.Tests/IntegrationTests/AuthenticationApiTests.cs` | Zmieniony | `35325a6cfb739a01d1b2d6679e00b104bdc43f3f82df58a7cc1e18138bf29aa9` |
| `WebStore.Tests/IntegrationTests/BusinessApiTests.cs` | Zmieniony | `56fd463fa772754c70d199f29fbd27f11102c32f4ff9cc4e5e3188afe187e5c6` |
| `WebStore.Tests/IntegrationTests/Lab4ApiTests.cs` | Dodany | `0d95ac44a2c041d67b4a70d16d6c8b4ea8679dcc6fd7b2eed74ae78e96c5040f` |
| `WebStore.Tests/IntegrationTests/SqlServerTests.cs` | Zmieniony | `1ca5be20c7fe24f779701e39e350f85b1a1a0932173edcc46217dc8b219f6ad9` |
| `WebStore.ViewModels/VM/InvoiceVm.cs` | Zmieniony | `eafee440e58b17af44fd1a6bcdc8e48893f0b875203d6d6395c64e0e07db23ee` |
| `WebStore.ViewModels/VM/LookupsVm.cs` | Dodany | `acf9b6d27270525fb08aa557f3a2ed03146e64b506328bb41d2f4367fc3383ef` |
| `WebStore.Web/Api/ApiDocumentFilter.cs` | Zmieniony | `cc2d1073ac63a89b8e02c4efa63811ac944c389497505aaabc017bd857579084` |
| `WebStore.Web/Api/ProductWriteRequest.cs` | Zmieniony | `1612901c67cb094577c12ab82eaf3ed9713de63d82d275ad8d0388e2f6dafcd2` |
| `WebStore.Web/ClientApp/package-lock.json` | Zmieniony | `c2688cacec52dfe8e201cb5cbc26bff8226558af8a52a8ff03e07e38bcac6d8b` |
| `WebStore.Web/ClientApp/package.json` | Zmieniony | `a7d3d9d1fed5798dac36347e8712c483239b28318a80afeaf0920a1b4d6675c5` |
| `WebStore.Web/ClientApp/src/lab4/api.tsx` | Dodany | `0fccd2949f4519575d975455e1b00a84f32b7e35ab550679d229b3d6308e021e` |
| `WebStore.Web/ClientApp/src/lab4/forms.tsx` | Dodany | `02115a7c6b5f5318c40f18783c3e24a2b12dd0c4510d75c51ba69d9110a6c24d` |
| `WebStore.Web/ClientApp/src/lab4/lab4.css` | Dodany | `6c399a633263369d67177710001ba788398b63f5aa4695115b3ddeb0abcba3a8` |
| `WebStore.Web/ClientApp/src/lab4/Lab4App.tsx` | Dodany | `41836bccf5ef9c9283ba7c20bf0ab1f6a41d2642a1b1a3d85b3173d6a930e327` |
| `WebStore.Web/ClientApp/src/lab4/models.ts` | Dodany | `a8b963c0d7f38ea609f9f8ad335388971f413386d67ca20ce073ca07a1eaaf9f` |
| `WebStore.Web/ClientApp/src/lab4/ResourceGrid.tsx` | Dodany | `aba1a03869561728a5046a57320cae1bb0c7f669ce2617a20de8b7fe007f7431` |
| `WebStore.Web/ClientApp/src/lab4/views.tsx` | Dodany | `0f1787247415fade3a073947c595aeb2f47719610b788bc01a59c39a986486c7` |
| `WebStore.Web/ClientApp/src/main.jsx` | Zmieniony | `aa9f6b281dc5b3a513f7c36aa2afc793989f2f8ec4888ce869cf5d36a1c8af6f` |
| `WebStore.Web/ClientApp/src/styles.css` | Zmieniony | `142b72ed2b5c3e15c3ea156e2a82d4cc408315e966b60c3325bc268b3bf0074f` |
| `WebStore.Web/ClientApp/tsconfig.json` | Zmieniony | `f0807965c989d580a75fee967ff6b89401fc8b9e1ed0da03dfd74c6d92fc5a13` |
| `WebStore.Web/Configuration/DemoData.cs` | Dodany | `9501562b80cbcabcb64df77677dd91ec28dff946604863006675fd4114aa3c68` |
| `WebStore.Web/Controllers/AddressApiController.cs` | Zmieniony | `f91f973a73d85af05bbffc4b09ca9d7a5035d861a0edc5e551e9fa0843cb5d53` |
| `WebStore.Web/Controllers/InvoiceApiController.cs` | Zmieniony | `331987c81a83fb5d09a15be831e106ebc85bc6a8a05dab83e4e64afc86eda0a4` |
| `WebStore.Web/Controllers/LookupsApiController.cs` | Dodany | `3d32797bb2974c4c42fa3e716acf82b5d5d83040719eb478f1c6a539eb68bf2e` |
| `WebStore.Web/Controllers/OrderApiController.cs` | Zmieniony | `bd883da5778c51044192ec43544bcb14fa47d3b47873779a4228ba437ff68e5a` |
| `WebStore.Web/Controllers/ProductApiController.cs` | Zmieniony | `b99f76a9239a89847990844aa110b76feb6fc9e807c9c08b1ebe4c4c746b8896` |
| `WebStore.Web/Controllers/StoreApiController.cs` | Zmieniony | `6330488289b11d469d2c7005072a8f7f7f38ad2aaa32617b28bfd2ecd21d017f` |
| `WebStore.Web/Program.cs` | Zmieniony | `08c0e1ca517cbd39f9f478e9679fc092c75263b278df3ab019396b1e7b406272` |

## Recenzja K2

Ponowną recenzję przeprowadzono 2026-11-28 w strefie Europe/Warsaw dla US1 oraz zaakceptowanej wersji K2. Sprawdzono 45/45 sum SHA-256 dostawy i sumę PDF. Podstawą jest commit `d80ddafbf81babc7a87c42a795b2b7b8730b161b`. Potwierdzono zakres 10 zmienionych plików od K1.

**Wynik `ZGODNE`.** Potwierdzono wszystkie 40 kryteriów, w tym oddanie na `origin/main`. Usterkę S04-K1-U01 zamknięto.

- Na Windows niezależnie wykonano `dotnet build WebStore.sln --no-restore`. Kontrola typów, Vite i .NET zakończyły się sukcesem. MSBuild zgłosił zero błędów i ostrzeżeń. Vite nadal zgłasza rozmiar pobieranego na żądanie pakietu tabeli, 538,24 kB przed gzip.
- `dotnet test WebStore.sln --no-build --no-restore` dało **131/131**, bez pominięć. Zestaw obejmuje SQL Server LocalDB, dwa nowe przypadki zapisu obrazu oraz schemat Swaggera.
- Chrome potwierdził działanie pięciu zasobów, sesji i publicznego Lab3 w kliencie zbudowanym i udostępnionym przez ASP.NET Core. Vite zalogował administratora i pobrał dane przez proxy HTTPS z walidacją certyfikatu. W Swaggerze wykonano CRUD adresu i sprawdzono schemat pola produktu.
- Dla zachowań wspólnych uwzględniono scenariusze K1, które zachowały tę samą implementację, oraz powtórzoną regresję K2. Podglądy, dane i pomocnicze skrypty recenzji usunięto.

### Wyniki kryteriów

| Kryterium | Wynik | Sposób sprawdzenia i wynik rzeczywisty |
| --- | --- | --- |
| S04-US-001-KA-01 | `SPEŁNIONE` | Ze strony głównej otwarto panel i Lab3. Panel ma polskie odnośniki do pięciu zasobów. Powtórzono osiem publicznych widoków Lab3 bez logowania. |
| S04-US-001-KA-02 | `SPEŁNIONE` | Sprawdzono nawigację do list, dodawania, edycji według ID i potwierdzenia dla pięciu zasobów. Bezpośrednia chroniona trasa oraz jej odświeżenie po logowaniu prowadzą do właściwego widoku. |
| S04-US-001-KA-03 | `SPEŁNIONE` | Klient z lokalnego `dotnet publish` obsłużył ścieżki przez HTTPS. Klient Vite zalogował użytkownika i pobrał dane z tego samego API przez proxy z zaufanym certyfikatem. |
| S04-US-001-KA-04 | `SPEŁNIONE` | Pełna kompilacja wykonała `tsc --noEmit`. Przegląd potwierdził funkcyjny React/TypeScript, React Router, Context API oraz kontrolki MUI i DataGrid. |
| S04-US-002-KA-01 | `SPEŁNIONE` | Chroniony widok pokazał polski formularz. Poprawny formularz `multipart/form-data` dał 200 dla Admina i udostępnił wybraną trasę. |
| S04-US-002-KA-02 | `SPEŁNIONE` | W K2 błędne hasło zwróciło 401 i pozwoliło ponowić logowanie. Testy HTTP K2 potwierdziły 401 oraz 403 dla konta bez roli. Niezmienione logowanie i obsługa odpowiedzi 403 zostały wcześniej sprawdzone w Chrome z kontem bez roli w K1. |
| S04-US-002-KA-03 | `SPEŁNIONE` | Żądania biznesowe używają nagłówka Bearer. Sprawdzono puste magazyny `localStorage` i `sessionStorage` oraz powrót do logowania po odświeżeniu. |
| S04-US-002-KA-04 | `SPEŁNIONE` | Wylogowanie, powrót w historii, odpowiedź 401 podczas sesji i naturalne wygaśnięcie jednominutowej sesji testowej pokazały logowanie i usunęły chroniony widok. |
| S04-US-003-KA-01 | `SPEŁNIONE` | Każda lista korzysta z API i wspólnej konfiguracji DataGrid. W sklepach pierwsza strona miała pięć rekordów, kolejna szósty. Sortowanie i późniejsze operacje dotyczyły właściwych ID. |
| S04-US-003-KA-02 | `SPEŁNIONE` | Zaobserwowano ładowanie i pustą tabelę oraz błąd po przerwaniu odczytu. Po ponowieniu wróciła tabela z rekordami. |
| S04-US-003-KA-03 | `SPEŁNIONE` | Dla pięciu zasobów wykonano POST i PUT. Formularze wczytują rekord z API. Anulowana zmiana nazwy sklepu pozostawiła dotychczasową wartość, a odczyt po zapisach i ponownym logowaniu pokazywał zapisane dane. |
| S04-US-003-KA-04 | `SPEŁNIONE` | W Chrome sprawdzono anulowanie i zatwierdzenie usunięcia lub archiwizacji w pięciu zasobach. Wiersze znikały po potwierdzeniu 204. Kod blokujący wielokrotne zatwierdzanie zachowuje zachowanie sprawdzone przy opóźnionym żądaniu w K1. |
| S04-US-003-KA-05 | `SPEŁNIONE` | W K2 pusta nazwa sklepu i pusty plik dały 400 z polskim komunikatem i zachowaniem wpisanych pól. Konflikty adresu i sklepu dały 409. Testy HTTP potwierdziły 404, a w Chrome ponowienie przerwanego odczytu przywróciło tabelę. Testy SQL potwierdziły integralność danych. |
| S04-US-004-KA-01 | `SPEŁNIONE` | W tabeli i edycji sprawdzono pola adresu i właściciela. Numer `12A` zachowano jako tekst, a brak lokalu zapisano jako `null`. |
| S04-US-004-KA-02 | `SPEŁNIONE` | Panel pozwolił wybrać istniejącego właściciela i zapisać adres. Testy walidacji odrzuciły brak, dwóch właścicieli i niepoprawne referencje. Przegląd potwierdził wybór sklepu jako właściciela. Test SQL zapisał adres z powiązaniem do sklepu. |
| S04-US-004-KA-03 | `SPEŁNIONE` | Zmiana miasta zachowała ID właściciela. Kontrolka właściciela była zablokowana w edycji. Testy usługi i API potwierdziły odrzucenie zmiany właściciela. |
| S04-US-004-KA-04 | `SPEŁNIONE` | Usunięcie wolnego adresu dało 204 i następnie 404 przy odczycie. Domyślny adres zablokowano w panelu. Test SQL potwierdził obie referencje domyślne oraz zachowanie wskazań. |
| S04-US-005-KA-01 | `SPEŁNIONE` | Tabela pokazała pola produktu i powiązania z API. Formularz wczytał opis oraz informację o bieżącym obrazie. Stan magazynowy pozostaje polem odczytu, co potwierdzają kod i testy HTTP. |
| S04-US-005-KA-02 | `SPEŁNIONE` | Kompilacja i testy HTTP potwierdziły wymagane pola przy tworzeniu, dopuszczalne zera i odrzucenie braku, jawnego null, pustego pliku oraz błędnego Base64. W Chrome zapis i tabela zachowały cenę 9999999999999999,99 oraz zdjęcie z pliku. Walidacja precyzji i wagi zachowuje sprawdzone reguły K1. |
| S04-US-005-KA-03 | `SPEŁNIONE` | W dwóch kartach wymieniono obraz A na B, potem zapisano sam opis z karty otwartej wcześniej. Żądanie nie zawierało `imageBytes`. Odpowiedź PUT i ponowny GET potwierdziły opis oraz identyczne bajty B. Pusty plik dał 400, a ponowienie bez pliku zachowało B. Test SQL potwierdził także ilość magazynową i historyczną cenę pozycji zamówienia. |
| S04-US-005-KA-04 | `SPEŁNIONE` | Niepowiązany produkt usunięto w Chrome. Powtórzone testy HTTP i SQL potwierdziły konflikty dla powiązania z zamówieniem i stanem magazynowym, również zerowym. |
| S04-US-006-KA-01 | `SPEŁNIONE` | Lista pokazała klienta, czas UTC, numer śledzenia i kwotę. Podgląd pokazał ilość i cenę jednostkową. Po zafakturowaniu podgląd zawierał także link do faktury. |
| S04-US-006-KA-02 | `SPEŁNIONE` | W Chrome zapisano termin w UTC, numer `0` i dokładne `9223372036854775807`, z ponownym odczytem i edycją. Zestaw testów sprawdził brak pozycji, duplikaty, nieprawidłowe ilości, wcześniejszą dostawę i referencje. |
| S04-US-006-KA-03 | `SPEŁNIONE` | Zmiana ilości na 3 podniosła kwotę do 37,50 dla ceny 12,50. Powtórzone testy weryfikują zachowanie daty utworzenia i konflikt edycji zafakturowanego zamówienia. |
| S04-US-006-KA-04 | `SPEŁNIONE` | Usunięto niezafakturowane zamówienie w panelu. Test SQL sprawdził usunięcie pozycji bez utraty klienta i produktów oraz 409 dla zamówienia z fakturą aktywną i zarchiwizowaną. |
| S04-US-007-KA-01 | `SPEŁNIONE` | Aktywna faktura miała numer, datę UTC i kwotę na liście. Podgląd po ID wskazał przypisane zamówienie. |
| S04-US-007-KA-02 | `SPEŁNIONE` | Utworzono fakturę przez wybór istniejącego zamówienia. Kwota wyniosła 37,50, zgodnie z zapisem zamówienia. Testy HTTP i SQL weryfikują reguły dat, klienta, przypisań i unikalności numeru. |
| S04-US-007-KA-03 | `SPEŁNIONE` | Zmieniono numer i datę aktywnej faktury w panelu. Zamówienie miało zablokowaną kontrolkę. Testy API potwierdziły odrzucenie zmiany zestawu. |
| S04-US-007-KA-04 | `SPEŁNIONE` | Po anulowaniu faktura pozostała na liście. DELETE 204 usunęło ją z listy. Status „Zarchiwizowana” i powiązanie były widoczne z zamówienia i po bezpośrednim wejściu po ID. Kod podglądu i edycji zapewnia tryb tylko do odczytu. |
| S04-US-007-KA-05 | `SPEŁNIONE` | Test SQL potwierdził trwałość statusu, numeru, daty, kwoty i powiązań, zajęty numer, blokadę zmiany oraz zachowanie zafakturowania. Podgląd po odświeżeniu pozostał dostępny. |
| S04-US-008-KA-01 | `SPEŁNIONE` | Tabela pokazała ID, nazwę i liczby powiązań. Docelowy widok korzysta z GET po ID i wyświetla adresy oraz identyfikatory pracowników. Regresja API sprawdziła oba rodzaje powiązań. |
| S04-US-008-KA-02 | `SPEŁNIONE` | Dodano i zmieniono nazwę sklepu. Pusta nazwa dała 400. Powtórzone testy sprawdzają zachowanie przypisań i dotychczasowego rekordu po błędnym zapisie. |
| S04-US-008-KA-03 | `SPEŁNIONE` | Sklep bez powiązań usunięto. Sklep demo z adresem zwrócił 409 i pozostał. Osobne przypadki SQL potwierdziły blokadę przez sam adres i przez samego pracownika. |
| S04-US-009-KA-01 | `SPEŁNIONE` | Zweryfikowano rzeczywiste 403 w przeglądarce, 401 i 403 w testach HTTP oraz etykiety i ID w odpowiedzi kategorii, dostawców i klientów. Projekcje DTO obejmują tylko etykiety i ID. |
| S04-US-009-KA-02 | `SPEŁNIONE` | W Chrome wybory istniejących encji zapisały oczekiwane identyfikatory. Kontrolowana awaria odczytu pokazała komunikat, a ponowienie przeszło. Kod obsługi pustych list nie zmienił się od próby K1 z niedostępną kategorią i dostawcą. |
| S04-US-009-KA-03 | `SPEŁNIONE` | Dwie instancje Development uruchomione z jawnym przygotowaniem na tej samej bazie udostępniły sześć sklepów bez duplikacji, wymagane dane wyboru i adresy do próby konfliktu. Konto Admin przygotowano z konfiguracji środowiska. |
| S04-US-010-KA-01 | `SPEŁNIONE` | README opisuje osobną bazę, środowisko, domyślnego administratora jako opcjonalne konto, oba tryby klienta i Swagger. Weryfikację wykonano z osobną bazą oraz lokalnymi Vite i ASP.NET Core. |
| S04-US-010-KA-02 | `SPEŁNIONE` | Pełna kompilacja .NET i kontrola typów przeszły. Testy K2 zakończyły się 131/131 bez pominięć. Regresja Lab3 przeszła w Chrome. Testy SQL i HTTP potwierdziły kody błędów, relacje oraz migrację wcześniejszej faktury. |
| S04-US-010-KA-03 | `SPEŁNIONE` | Powtórzono scenariusze sesji i operacji pięciu zasobów w Chrome, w tym zapis obrazu w dwóch kartach. Swagger pokazał właściwy schemat POST i PUT produktu, a operacje adresu dały kolejno 201, 200, 200, 204 i 404. |
| S04-US-010-KA-04 | `SPEŁNIONE` | Zdalna gałąź main potwierdziła commit `f38619a4cac7cfa6fd247dce8193cbdeadffbbfb`. Oddanie obejmuje 45 plików z manifestu, źródłowy PDF i raport. Sprawdzono zakres 47 plików oraz pominięcie danych uwierzytelniających, instalowanych pakietów, wyników kompilacji i plików tymczasowych. |

### Ponowne sprawdzenie S04-K1-U01

**Usterka zamknięta.** W osobnej bazie otwarto edycję tego samego produktu w dwóch kartach Chrome. Obraz A miał 566 800 bajtów. Druga karta przesłała obraz B, 383 939 bajtów, i dostała 200. Starsza karta zapisała wyłącznie opis, a jej żądanie PUT pominęło `imageBytes`. Odpowiedź zapisu i kolejny GET zwróciły zmieniony opis oraz identyczne bajty B.

Następnie celowo przesłano pusty plik. API zwróciło 400, panel zachował wpisany opis, a ponowienie zapisu bez pliku zwróciło 200 z obrazem B. Testy SQL potwierdziły zachowanie stanów magazynowych i cen historycznych oraz odpowiedź 404 dla brakującego produktu.

## Stan przekazania

Sprint-04 został zakończony. Zdalne `main` potwierdziło dostawę K2 w repozytorium [Buczu0/zpi](https://github.com/Buczu0/zpi/commit/f38619a4cac7cfa6fd247dce8193cbdeadffbbfb).
