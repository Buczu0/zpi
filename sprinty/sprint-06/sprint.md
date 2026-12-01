# Sprint 06 — Integracja WebStore

## Metryka

| Pole | Wartość |
| --- | --- |
| Sprint | `sprint-06`, końcowa integracja po Lab1–Lab5 |
| Etap | `ZAKONCZONY` |
| Aktywna rola | Brak |
| Wersja user stories | `US1`, zaakceptowana wraz z doprecyzowaniami |
| Wersja kodu | `K2`, zaakceptowana i opublikowana 2026-12-01 |
| Wynik recenzji K1 | `WYMAGA_POPRAWEK` |
| Wynik ponownej recenzji K2 | `ZGODNE` |
| Commit dostawy K2 | `dcf5b75f4d4cbd6eb2fac6cf3af27bafee71feef` |
| Źródło | Polecenie lidera o połączeniu funkcji i ujednoliceniu wyglądu. Nowy PDF nie jest przewidziany. |
| Podstawa | `main`, commit `4523e373632fb7343269f6097e5f781cd9d2aee1` po zamknięciu Lab5 |

## Źródło i cel

Lider poprosił o przeanalizowanie dotychczasowych laboratoriów i połączenie ich w funkcjonalną, przejrzystą i spójną aplikację ze wspólnym wyglądem. Funkcje pochodzą z zaakceptowanych raportów [Lab1](../sprint-01/sprint.md), [Lab2](../sprint-02/sprint.md), [Lab3](../sprint-03/sprint.md), [Lab4](../sprint-04/sprint.md) i [Lab5](../sprint-05/sprint.md).

## Stan aplikacji

| Obszar | Dostarczone funkcje | Znaczenie dla integracji |
| --- | --- | --- |
| Lab1 — dane i usługi | SQL Server i usługi produktów, zamówień, faktur, sklepów i adresów. | Te same encje i reguły obsługują panel i ewentualny katalog. Dokumentacja i testy utrwalają reguły powiązań. |
| Lab2 — API | Logowanie istniejącymi kontami WebStore, JWT, zasoby biznesowe chronione rolą `Admin`, Swagger w Development. | Role i autoryzacja operacji obowiązują na serwerze. Publiczny odczyt katalogu wymagałby osobnego kontraktu. |
| Lab3 — React | Osiem publicznych widoków ćwiczeń pod `/lab3`, w tym dwie listy produktów z lokalnymi danymi i galerie. | Ćwiczenia mogą dzielić nawigację i wygląd z WebStore. Dane ćwiczeniowe pozostają lokalne. |
| Lab4 — panel | Formularze, tabele, sortowanie i stronicowanie dla produktów, zamówień, faktur, sklepów i adresów. Obsługa archiwizacji faktur i konfliktów usuwania. | Panel daje działającą ścieżkę obsługi zamówienia. Własny układ nawigacji i sesja wymagają uwzględnienia w integracji aplikacji. |
| Lab5 — czat | SignalR i trzy tryby adresowania. Dostęp dla aktywnych kont, reset rozmowy po opuszczeniu widoku, ochrona przy powrocie z historii Chrome. | Czat może wejść do wspólnej nawigacji. Zmiana sposobu logowania musi zachować rozłączanie huba przy wyjściu i prywatność rozmów. |
| Strona główna i demo | Strona główna prowadzi do widoków laboratoriów. Panel i czat mają oddzielne tryby danych demonstracyjnych. | Strona główna może prowadzić do zadań użytkownika. Wydzielona baza integracyjna umożliwi pokazanie panelu i czatu w jednym uruchomieniu. |

## Ustalenia lidera

Decyzje otrzymano 2026-11-29, Europe/Warsaw.

| ID | Ustalenie |
| --- | --- |
| P01 | Pełny sklep. Klient przegląda katalog, korzysta z koszyka i sam składa zamówienia. Panel i czat należą do tej samej aplikacji. |
| P02 | Publiczna sekcja „Pracownia” zostaje pod `/lab3` i jest dostępna ze stopki. |
| P03 | Jedna sesja w pamięci karty wystarcza do przechodzenia między funkcjami WebStore. Panel wymaga roli `Admin`. Opuszczenie czatu zamyka rozmowę. |
| P04 | Klient może publicznie zarejestrować konto. Gość ogląda katalog i kompletuje koszyk. Złożenie zamówienia i historia wymagają zalogowanego konta klienta. |
| P05 | Płatność przy odbiorze. Metoda zostaje zapisana przy zamówieniu i jest widoczna w panelu. |
| P06 | Bezpłatna dostawa kurierska w Polsce. Klient podaje adres. Wyświetlany termin orientacyjny to 3 dni kalendarzowe od złożenia. |
| P07 | Wspólny stan produktów dla sklepu i panelu. Zapis sprawdza i pomniejsza stan w jednej transakcji. Anulowanie zwraca sztuki. |
| P08 | Klient widzi własne zamówienia i ich statusy. Administrator obsługuje statusy Złożone, W realizacji, Wysłane i Anulowane oraz ręcznie wystawia faktury. |

## Doprecyzowania do akceptacji US1

- Koszyk zawiera identyfikatory produktów i ilości. Zostaje w tej samej karcie po zalogowaniu i odświeżeniu. Wylogowanie i udany zakup czyszczą koszyk. Token pozostaje w pamięci aplikacji do wylogowania, wygaśnięcia lub pełnego opuszczenia dokumentu.
- Rejestracja tworzy konto klienta gotowe do logowania. Płatność przy odbiorze i bezpłatna dostawa kurierska są dostępnymi metodami. Ceny widoczne dla użytkownika są w PLN. Dzień dostawy jest liczony w strefie `Europe/Warsaw`.
- Nowe zamówienie zaczyna jako „Złożone”. Administrator przechodzi przez „W realizacji” do „Wysłane” albo anuluje przed wysyłką. Wysłane zamówienie można zafakturować. W razie błędu anulowanie i ewentualny zwrot zapasu pozostają jedną operacją.
- W zamówieniu złożonym przez klienta potwierdzone pozycje, cena, właściciel i adres stanowią zapis zakupu. Administrator aktualizuje obsługę zamówienia, termin i numer śledzenia. Przy nowym zamówieniu ręcznym pozycje można zmienić przed wysyłką z rozliczeniem różnicy w magazynie. Wcześniejsze zamówienia zachowują reguły Lab4 oraz zapisane kwoty i powiązania.
- Motyw WebStore opiera się na ciemnej zieleni, jaśniejszych odcieniach szałwiowych i jasnych tłach. Komunikaty błędów i powodzenia korzystają z odróżnialnych kolorów oraz czytelnych opisów.
- Strony sklepu mają polskie etykiety. Dotychczasowe odnośniki `/lab3`, `/lab4` z podstronami oraz `/chat` zachowują działanie. O oddaniu na `origin/main` decydują akceptacja kodu i pozytywna recenzja.

## Otwarte pytania i blokady

Brak otwartych pytań zakresowych, usterek i blokad.

## Akceptacja user stories

2026-11-29 (Europe/Warsaw), lider zaakceptował pełną wersję US1 wraz z doprecyzowaniami: „Tak, akceptuję US1 sprintu-06 wraz z doprecyzowaniami. Rozpocznij implementację jako programista fullstack.”

## Akceptacja kodu K1

2026-12-01 (Europe/Warsaw), lider zaakceptował pełną dostawę K1 dla US1: „Tak, akceptuję kod K1 sprintu-06. Przejdź do recenzji.” Zgodne są commit bazowy, 59 sum SHA-256 i wykaz usuniętych plików.

## Akceptacja kodu K2

2026-12-01 (Europe/Warsaw), lider zaakceptował pełną dostawę K2 dla US1: „Tak, akceptuję kod K2 sprintu-06. Przejdź do ponownej recenzji.” Zweryfikowano commit bazowy, wszystkie 59 sum SHA-256 i wykaz usuniętych plików. Względem K1 zmieniło się siedem plików.

## User stories — US1

### S06-US-001 — Wspólny układ i nawigacja WebStore

**Opis** Jako użytkownik chcę korzystać z jednolitej nawigacji i wyglądu, aby łatwo przejść do zakupów, konta, czatu lub dostępnych funkcji administracyjnych.

**Źródło** Polecenie integracyjne, P01–P03 oraz widoki Lab3–Lab5.

- **S06-US-001-KA-01** Strona główna prowadzi do katalogu i koszyka. Wspólny nagłówek pokazuje czat i dostępne akcje konta. Zalogowany administrator widzi odnośnik do panelu. Aktywny widok jest wskazany wizualnie i programowo.
- **S06-US-001-KA-02** Strona główna, katalog, koszyk, zamówienia, panel, czat i pracownia używają wspólnego motywu zieleni, typografii, odstępów i stylów kontrolek. Tabele i formularze panelu korzystają z tego motywu. Komunikaty mają czytelny tekst, a fokus jest widoczny.
- **S06-US-001-KA-03** Przy szerokości 360 px, 768 px i 1440 px można odczytać treść i użyć głównych akcji. Szeroka tabela przewija się we własnym obszarze. Podstawową nawigację i formularze da się obsłużyć klawiaturą.
- **S06-US-001-KA-04** Bezpośrednie wejście i odświeżenie otwierają odpowiadający adresowi widok albo właściwy formularz logowania. Zachowano odnośniki `/lab3`, `/lab4` z podadresami i `/chat`. Nieznana ścieżka pokazuje powrót do sklepu.

### S06-US-002 — Publiczny katalog produktów

**Opis** Jako kupujący chcę przeglądać aktualne produkty i ich szczegóły, aby znaleźć rzecz, którą mogę zamówić.

**Źródło** P01 i P07 oraz produkty z Lab1 i Lab4.

- **S06-US-002-KA-01** Katalog i szczegóły są dostępne przed logowaniem. Produkt dodany lub zmieniony w panelu jest widoczny po odświeżeniu danych katalogu z tej samej bazy.
- **S06-US-002-KA-02** Karta produktu podaje nazwę, cenę w PLN, obraz lub czytelny zastępnik oraz dostępność. Szczegóły pokazują pełny opis. Produkt ze stanem zerowym jest oznaczony jako niedostępny i przycisk dodania jest wyłączony.
- **S06-US-002-KA-03** Wyszukiwanie po nazwie i filtr kategorii działają razem. Brak wyników pozwala wyczyścić filtry. Błąd odczytu pozwala ponowić próbę.
- **S06-US-002-KA-04** Publiczne dane produktu zawierają pola potrzebne kupującemu. Konta, dane dostawców i administracyjne operacje zapisu nadal wymagają właściwych uprawnień. Szczegóły nieistniejącego produktu zwracają 404.

### S06-US-003 — Rejestracja i jedna sesja

**Opis** Jako klient chcę założyć konto i zalogować się raz, aby przechodzić między zakupami, zamówieniami i czatem.

**Źródło** P03–P04 i reguły dostępu Lab2, Lab4 i Lab5.

- **S06-US-003-KA-01** Rejestracja przyjmuje imię, nazwisko, e-mail i hasło zgodne z polityką aplikacji. Tworzy konto klienta gotowe do logowania, bez uprawnień administracyjnych.
- **S06-US-003-KA-02** Pusty lub błędny formularz i próba ponownej rejestracji tego samego e-maila są odrzucane. Porównanie e-maili pomija wielkość liter i skrajne spacje. Żądania równoległe mogą utworzyć najwyżej jedno nowe konto dla danego e-maila.
- **S06-US-003-KA-03** Jeden formularz logowania obsługuje WebStore, korzystając z dotychczasowego JWT. Błędne dane pokazują polski komunikat i pozwalają ponowić próbę. Prawidłowe logowanie przywraca zamierzoną wewnętrzną ścieżkę, również po wejściu z koszyka.
- **S06-US-003-KA-04** Panel i administracyjne API sprawdzają rolę `Admin`. Brak sesji prowadzi do logowania. Zalogowane konto bez tej roli otrzymuje czytelny brak dostępu i odpowiedź 403 z chronionego API.
- **S06-US-003-KA-05** Przejścia w obrębie aplikacji korzystają z tej samej sesji w pamięci karty. Wylogowanie i wygaśnięcie odcinają dostęp do chronionych widoków. Po pełnym odświeżeniu i powrocie z pamięci historii po opuszczeniu dokumentu widok chroniony wymaga logowania.

### S06-US-004 — Koszyk

**Opis** Jako kupujący chcę kompletować i zmieniać koszyk, aby sprawdzić zawartość przed zakupem.

**Źródło** P01, P04 i P07.

- **S06-US-004-KA-01** Gość i klient mogą dodać dostępny produkt, zmienić dodatnią ilość i usunąć pozycję. Dodanie tego samego produktu aktualizuje pozycję. Zmiana aktualizuje liczbę sztuk, wartości pozycji i sumę.
- **S06-US-004-KA-02** Koszyk w tej samej karcie przechodzi przez logowanie i odświeżenie. W pamięci przeglądarki są identyfikatory produktów i ilości. Wylogowanie i udane złożenie zamówienia czyszczą koszyk.
- **S06-US-004-KA-03** Pusty koszyk prowadzi do katalogu. Usunięty lub niedostępny produkt i mniejszy stan są rozpoznawane przed akceptacją zakupu, z możliwością poprawy ilości lub usunięcia pozycji.
- **S06-US-004-KA-04** Podsumowanie odczytuje aktualne dane z serwera, pokazuje aktualną sumę oraz komunikat przy zmianie ceny lub dostępności. W razie błędu użytkownik zachowuje koszyk i może ponowić próbę.

### S06-US-005 — Złożenie zamówienia

**Opis** Jako zalogowany klient chcę potwierdzić zakup z adresem dostawy i pobraniem, aby otrzymać zapisane zamówienie.

**Źródło** P01 i P04–P08 oraz dane zamówienia i adresu z Lab1.

- **S06-US-005-KA-01** Złożenie zamówienia wymaga zalogowanego konta klienta i co najmniej jednej ważnej pozycji. Właściciela ustala serwer na podstawie sesji. Dane przesłane przez klienta nie mogą zmienić właściciela ani naliczonej ceny.
- **S06-US-005-KA-02** Klient podaje adres w Polsce z ulicą, numerem budynku, opcjonalnym lokalem, kodem pocztowym i miejscowością. Podsumowanie pokazuje kuriera, dostawę za 0,00 PLN, płatność przy odbiorze oraz orientacyjną datę o trzy dni kalendarzowe późniejszą w strefie `Europe/Warsaw`.
- **S06-US-005-KA-03** Serwer sprawdza aktualną cenę i dostępność w chwili zatwierdzenia. Zmieniona cena lub niewystarczający zapas wymagają pokazania aktualnych danych i ponownego potwierdzenia poprawionego zakupu. Odrzucona próba nie zapisuje zamówienia ani nie zmienia zapasu.
- **S06-US-005-KA-04** Udane zatwierdzenie zapisuje pozycje, ceny jednostkowe, kwotę, adres użyty w zakupie, dostawę, metodę płatności i status „Złożone”. Potwierdzenie pokazuje numer zamówienia. Ponowienie tego samego zatwierdzenia tworzy najwyżej jedno zamówienie i jedno pomniejszenie zapasu.
- **S06-US-005-KA-05** Nowy rekord pojawia się w historii klienta i panelu administratora. Późniejsza edycja produktu lub adresu nie zmienia danych zapisanego zakupu.

### S06-US-006 — Wspólny magazyn

**Opis** Jako administrator chcę, aby zakupy klientów i zamówienia z panelu korzystały ze wspólnego zapasu, tak aby sprzedaż nie przekroczyła dostępnej ilości.

**Źródło** P07–P08 oraz stany produktów i transakcje z Lab1.

- **S06-US-006-KA-01** Dostępna ilość wynika ze wspólnych stanów produktów. Administrator widzi i może skorygować aktualny zapas z panelu. Katalog odczytuje tę samą dostępność, a produkt bez stanu ma dostępność zero.
- **S06-US-006-KA-02** Nowe zamówienia klienta i nowe ręczne zamówienia w panelu sprawdzają i pomniejszają zapas w tej samej transakcji co zapis zamówienia. Gdy dwa zamówienia konkurują o ostatnią sztukę, najwyżej jedno kończy się sukcesem, a stan pozostaje nieujemny.
- **S06-US-006-KA-03** Przed wysyłką edycja ilości w nowym zamówieniu ręcznym rozlicza różnicę. Zwiększenie sprawdza dostępność, zmniejszenie zwraca sztuki. Brak dostępności pozostawia poprzednie zamówienie i stan bez zmiany.
- **S06-US-006-KA-04** Anulowanie nowego zamówienia zwraca jego aktualnie odliczone sztuki raz. Ponowne lub równoległe żądanie nie zwiększa zapasu drugi raz. Migracja nie odlicza zapasów wstecz i nie zwraca sztuk za wcześniejsze zamówienie, które ich nie odliczyło.

### S06-US-007 — Historia klienta i obsługa zamówienia w panelu

**Opis** Jako klient chcę śledzić własne zamówienie, a jako administrator chcę przeprowadzić to samo zamówienie od złożenia do wysyłki lub anulowania.

**Źródło** P05–P08 i obsługa zamówień oraz faktur w Lab4.

- **S06-US-007-KA-01** Konto klienta pokazuje listę i szczegóły własnych zamówień z datą, pozycjami, sumą, statusem i zapisanym sposobem dostawy oraz płatności. Jeżeli przypisano numer śledzenia, klient widzi go w szczegółach. Próba odczytu zamówienia innego klienta jest odrzucana bez ujawnienia jego danych.
- **S06-US-007-KA-02** Administrator widzi zamówienie klienta z metodą płatności i danymi dostawy. Może ustawić termin oraz numer śledzenia. Potwierdzone pozycje zamówienia klienta, właściciel, kwota, adres i metoda płatności pozostają zapisem zakupu.
- **S06-US-007-KA-03** Rozpoczęcie obsługi przełącza „Złożone” na „W realizacji”, a wysyłka ustawia „Wysłane”. Administrator może anulować z „Złożone” albo „W realizacji”. Nieprawidłowa zmiana statusu i fizyczne usunięcie nowego zamówienia są odrzucane, a zakończone statusy zachowują historię.
- **S06-US-007-KA-04** Administrator ręcznie wystawia fakturę dla nowego wysłanego zamówienia. Fakturę można odnaleźć z panelu zamówienia i historii klienta. Podgląd z konta klienta wymaga własności wszystkich powiązanych zamówień. Archiwizacja nadal zachowuje powiązania i odczyt historyczny.
- **S06-US-007-KA-05** Wcześniejsze zamówienia pozostają dostępne z dotychczasowymi kwotami, pozycjami i fakturami. Reguły Lab4 dla wcześniejszych rekordów i obsługa produktów, adresów oraz sklepów przechodzą regresję. Historia starszego zamówienia pokazuje pola, które zapisano podczas jego tworzenia.

### S06-US-008 — Czat w ramach jednej aplikacji

**Opis** Jako zalogowany użytkownik chcę otworzyć czat z dowolnej części WebStore, aby rozmawiać i wrócić do swoich zadań.

**Źródło** P03 i Lab5, w tym S05-US-007-KA-04.

- **S06-US-008-KA-01** Zalogowane aktywne konto otwiera czat bez drugiego logowania. Czat wykorzystuje wspólną nawigację i motyw. Opuszczenie widoku zatrzymuje połączenie i usuwa szkic oraz listę wiadomości. Powrót wewnątrz aplikacji otwiera nową rozmowę w bieżącej sesji.
- **S06-US-008-KA-02** Tryb ogólny, prywatny i grupowy działają z dotychczasową izolacją. Serwer udostępnia tylko własne grupy i sprawdza członkostwo w chwili wysłania. Etykiety zawierają imię, nazwisko i ID bez e-maili. Treść ma 1–1000 znaków po przycięciu i jest wyświetlana jako tekst.
- **S06-US-008-KA-03** Przełączenie do innej podstrony, wylogowanie i wygaśnięcie JWT kończą odbiór i wysyłanie. Próba „Wstecz” w Chrome po rzeczywistym opuszczeniu dokumentu przy Long Polling potwierdza logowanie i pustą rozmowę w nowej sesji.
- **S06-US-008-KA-04** Czat negocjuje transport i przesyła wiadomości przez WebSocket oraz Long Polling. Po krótkiej przerwie, gdy użytkownik pozostaje na czacie, połączenie wraca, szkic pozostaje, a wiadomości z przerwy nie są odtwarzane.

### S06-US-009 — Pracownia React

**Opis** Jako osoba korzystająca z projektu chcę nadal otworzyć ćwiczenia Lab3, aby pokazać ich działanie w spójnym WebStore.

**Źródło** P02 i Lab3.

- **S06-US-009-KA-01** „Pracownia” jest publiczna pod `/lab3`, dostępna ze stopki i używa wspólnej nawigacji oraz motywu. Dotychczasowe odnośniki z fragmentami kierują do odpowiednich ćwiczeń.
- **S06-US-009-KA-02** Osiem widoków ćwiczeń, w tym oba warianty list i galerie, zachowuje zachowanie opisane w Lab3. Zmiany w ćwiczeniach pozostają w ich danych lokalnych.

### S06-US-010 — Jedna demonstracja sklepu, panelu i czatu

**Opis techniczny** Przygotować jedno uruchomienie, w którym można przejść pełną ścieżkę zakupu i obsługi.

**Źródło** Polecenie integracyjne, P01–P08 oraz demonstracje Lab4–Lab5.

- **S06-US-010-KA-01** Jedno uruchomienie Development z wydzieloną bazą tworzy administratora, konta klientów do zakupu i trzy aktywne konta do testowania czatu z dwiema grupami o częściowo wspólnym składzie.
- **S06-US-010-KA-02** Baza demonstracyjna zawiera przykładowe produkty w kilku kategoriach z obrazami i różnymi zapasami, adres, sklep oraz powiązane zamówienie i fakturę. Kolejne uruchomienie z tymi samymi danymi nie tworzy duplikatów i nie modyfikuje bazy roboczej.
- **S06-US-010-KA-03** README opisuje jedno uruchomienie, migrację oraz przebieg demonstracji. Dane dostępu i klucze pochodzą z ustawień lokalnych. Przygotowanie demonstracji działa jawnie w Development.

### S06-US-011 — Weryfikacja całości i oddanie

**Opis techniczny** Sprawdzić działanie WebStore od katalogu do panelu administratora oraz zachowanie dotychczasowych funkcji.

**Źródło** Polecenie integracyjne, ustalenia P01–P08 i zasady projektu.

- **S06-US-011-KA-01** W jednej instancji administrator zapisuje produkt i ustawia stan. Gość znajduje go i dodaje do koszyka. Klient loguje się, składa zamówienie i widzi je w historii. Administrator widzi ten sam rekord, przeprowadza go do wysłania i wystawia fakturę. Użycie czatu po przejściu wewnątrz aplikacji korzysta z tej samej sesji.
- **S06-US-011-KA-02** Kompilacja, kontrola TypeScript i testy regresji przechodzą. Testy obejmują ochronę danych klienta, ostatnią sztukę, ponowienie zatwierdzenia, zwrot zapasu po anulowaniu, brak drugiego logowania przy przejściu oraz Chrome „Wstecz” w Long Polling. Przeglądarka potwierdza wykonanie zakupów i użycie panelu na szerokim i wąskim ekranie.
- **S06-US-011-KA-03** Po akceptacji kodu i pozytywnej recenzji końcowa wersja oraz instrukcja demonstracji są potwierdzone na `origin/main`.

## Pokrycie i przekazanie

| Obszar | Pokrycie |
| --- | --- |
| Spójny wygląd, jedna nawigacja i działające dotychczasowe adresy | S06-US-001, S06-US-003, S06-US-008, S06-US-009 |
| Pełny sklep, od katalogu do konta klienta | S06-US-002–007 |
| Wspólny magazyn i obsługa zrealizowanych zakupów przez panel | S06-US-005–007 |
| Uruchomienie i sprawdzenie całości | S06-US-010–011 |

## Implementacja K1

| User stories | Dostarczona zmiana |
| --- | --- |
| S06-US-001–002 | Wspólny układ React/TypeScript z zielonym motywem oraz publiczny katalog z wyszukiwaniem, kategoriami, cenami, zdjęciami i aktualnym stanem. Panel i katalog odczytują produkty z tej samej bazy. |
| S06-US-003–004 | Publiczna rejestracja klienta, wspólny formularz i token w pamięci karty. Koszyk przechowuje identyfikatory oraz ilości w tej karcie. Przejście do logowania zachowuje docelowy widok. |
| S06-US-005–007 | Zamówienie z dostawą kurierską w Polsce i płatnością przy odbiorze. Zapis zakupu obejmuje ceny, pozycje i adres. Zamówienia obydwu kanałów korzystają z jednego magazynu. Panel obsługuje zmiany statusu, anulowanie ze zwrotem sztuk oraz ręczne fakturowanie po wysyłce. Klient odczytuje własne zakupy i faktury. |
| S06-US-008–009 | Czat korzysta ze wspólnej sesji i zamyka połączenie po wyjściu z widoku. Pracownia jest publiczna pod `/lab3` i dostępna ze stopki. |
| S06-US-010–011 | Wydzielona demonstracja Development obejmuje jedno uruchomienie dla sklepu, panelu i czatu. Instrukcja jest w sekcji „Wspólna demonstracja” w [README](../../README.md#wspólna-demonstracja). |

### Kompilacja i testy

| Sprawdzenie | Wynik |
| --- | --- |
| `dotnet test WebStore.sln --no-restore --logger 'trx;LogFileName=sprint06.trx' --logger 'console;verbosity=minimal'` | Kompilacja .NET, TypeScript i build Vite przeszły. **139/139 testów**, bez pominięć. Vite zachował istniejące ostrzeżenie o rozmiarze pakietu DataGrid panelu (538,29 kB przed gzip). |
| `dotnet ef migrations has-pending-model-changes --project WebStore.DAL --no-build` | Model jest zgodny z najnowszą migracją. |
| SQL Server LocalDB | Sprawdzono własność zamówień i faktur, odrzucenie zmienionej ceny, jednokrotny zapis potwierdzenia, rywalizację klienta i administratora o ostatnią sztukę, jednorazowy zwrot zapasu oraz zachowanie wcześniejszych zamówień, faktur i zapasu przy migracji. |
| `git diff --check` z obsługą końców CRLF | Kontrola białych znaków przeszła. |

### Sprawdzenie w Chrome

- **Zakupy i panel.** Administrator zapisał produkt ze zdjęciem przy 1440 px, ustawił trzy sztuki przy 360 px i zobaczył tę samą dostępność w publicznym katalogu. Kupujący wyszukał produkt, zachował koszyk po odświeżeniu, zarejestrował konto i po logowaniu wrócił do finalizacji. Po zakupie stan spadł do dwóch sztuk, a koszyk się wyczyścił. Administrator przy 1440 px przeprowadził to samo zamówienie do wysyłki i wystawił fakturę. Kupujący otworzył ją ze swojej historii. Drugi zakup przy 1440 px użył sesji rozpoczętej w czacie i zmniejszył stan do jednej sztuki.
- **Układ.** Sprawdzono 360, 768 i 1440 px, fokus klawiatury, samodzielny poziomy obszar przewijania tabeli administratora oraz publiczną Pracownię ze stopki.
- **Sesja i czat.** Przejście do czatu użyło wspólnego logowania. Po wyjściu z widoku i powrocie wewnątrz aplikacji połączenie wznowiło się z pustym szkicem i listą. Przy Long Polling Chrome rzeczywiście przywrócił poprzedni dokument z pamięci historii (`pageshow.persisted=true`). Wstecz pokazał logowanie, a po logowaniu rozmowa była pusta. Próba WebSocket potwierdziła dostawę, rozdzielenie grup i zachowanie szkicu po ponownym połączeniu. Wiadomości z przerwy nie pojawiły się po wznowieniu.
- **Dane demonstracyjne.** Uruchomiono jedną instancję HTTPS na odrębnym porcie 7521 z własną bazą LocalDB. Ponowny start obsłużył te same konta i grupy oraz zachował katalog z dodanym w próbie produktem.

### Identyfikacja dostawy K1

Commit bazowy `4523e373632fb7343269f6097e5f781cd9d2aee1`. Dostawa znajduje się w katalogu roboczym. Usunięty plik `WebStore.Web/ClientApp/src/main.jsx` zastąpiono przez `WebStore.Web/ClientApp/src/main.tsx`.

| Plik | SHA-256 |
| --- | --- |
| `README.md` | `2434acbff1b981ce9ca24aa7ef98cebb754fc14f4ed9fafd113bcddbc1c58d61` |
| `WebStore.DAL/EF/ApplicationDbContext.cs` | `2cb653c4dc7ecef6200ba3d32a2ab6e6f652e278872cf74f3e47a8ad03c11103` |
| `WebStore.DAL/Migrations/20261129160045_IntegrateShop.cs` | `b7f7a2f317ac52482d1cf0a8722ad01bc7babc5a3930c44d8987b9eca520cb3a` |
| `WebStore.DAL/Migrations/20261129160045_IntegrateShop.Designer.cs` | `6bd3e54f91d131bb2535fe08d962ad23699d3d2d8af5189e174be72baf1f2f69` |
| `WebStore.DAL/Migrations/ApplicationDbContextModelSnapshot.cs` | `20e5292af0209cbfcdfd5a3222e50e1e4c8d51f171293ae093f08efabcfcf689` |
| `WebStore.Model/DataModels/Order.cs` | `1b3af73ac8af384c0f1f5bcb5c214b2ddafc842fa83b7ed26781d65e0174b70d` |
| `WebStore.Model/DataModels/OrderDelivery.cs` | `6d1eeca9511918223d1f63351673b9f5f08e7eefe536f1738edff9e296988e47` |
| `WebStore.Model/DataModels/OrderProduct.cs` | `2cadb3fbe19c62fe6901139f925e7bb0fa2533cc3527e98e5cf9ba103f083d88` |
| `WebStore.Model/DataModels/OrderStatus.cs` | `97d814c350a83ccb6889f336de71366a5f31b96c563a748633317f0329be6bb7` |
| `WebStore.Services/ConcreteServices/BaseService.cs` | `d5aaa3d55f1eed6d6da3973e578ec0c983583735e8ee0a1110e37b234c70ccf0` |
| `WebStore.Services/ConcreteServices/InvoiceService.cs` | `62c93f23ff17a79b88219982b0f4c5a1234a9c7ca33955192282263275ee9b5e` |
| `WebStore.Services/ConcreteServices/OrderService.cs` | `9806dcdab89ee36cd6688268965830658dc0f8f2ab9525b27920faabe49cb59d` |
| `WebStore.Services/ConcreteServices/ProductService.cs` | `c0482fd12a848815f24eacc919f70eee9cacf1d1449ecab0adcd1009b17cd6ce` |
| `WebStore.Services/ConcreteServices/StockLedger.cs` | `197200f239530c655cfdaf270461cf402f45cce63f96df8d0589951d96756c15` |
| `WebStore.Services/Configuration/Profiles/MainProfile.cs` | `b454a0774ab8c044bc22e6f15176d00d1b4b7afc847025de756603da7186e3a8` |
| `WebStore.Services/Interfaces/IOrderService.cs` | `bd644fc1c4390c69f7a926daaeafd0123b850777981d7b9199939fb10d56ec75` |
| `WebStore.Services/Interfaces/IProductService.cs` | `dc987d22ae89745ab5e56ea585b7989c1aa9c3f62a2cc5008da46a68df74e40c` |
| `WebStore.Tests/Infrastructure/TestEnvironment.cs` | `d688e80f6e0086dca95a83c34ff393a2b2c7e9297658852657f25c0eb5f3f716` |
| `WebStore.Tests/IntegrationTests/ApiConfigurationTests.cs` | `82ceb29a4f9a9f2f38e1be98d174c94e924a19e04a7b37e17e7030dbef35a849` |
| `WebStore.Tests/IntegrationTests/BusinessApiTests.cs` | `969536ada143a7fc990fb2bdcbad39bea3e2f47857b615290cee5075b71ad61e` |
| `WebStore.Tests/IntegrationTests/Lab4ApiTests.cs` | `8ba71c056dbc86d1d05a98dc7c9257eb45584727b5ad368681259053c40ea40a` |
| `WebStore.Tests/IntegrationTests/ShopTests.cs` | `141208a7045debbc076300990b10c61aa86f929cb7b3f31ffef18fcf1308c80f` |
| `WebStore.Tests/IntegrationTests/SqlServerTests.cs` | `e2c89990c82fed5d521edca4ee7b09f066f8c07abbf5c4f0da8a5de1f20e5321` |
| `WebStore.Tests/UnitTests/InvoiceServiceTests.cs` | `87e876ce8e69164f98830fc716cd805dc9011e9f5b7c9dbf68377ac87cd9db58` |
| `WebStore.Tests/UnitTests/OrderServiceTests.cs` | `6e98e342c4ca6887a7c0292e49986cd731e35d22522e175cb815b656eabc0ecd` |
| `WebStore.ViewModels/VM/CheckoutVm.cs` | `1b66216770844a61b26506210cabf3213d48c3294a180f6b59c864314fc14b98` |
| `WebStore.ViewModels/VM/OrderProductVm.cs` | `7ac800ac1f57ac4bfd05135f03d4286110a0b6ad710c7fa80db128a3c365aeb2` |
| `WebStore.ViewModels/VM/OrderVm.cs` | `19823d25ca4ffdf790d6aa95d912acda3a8064c0ab795b3172836c0e0189c36c` |
| `WebStore.Web/ClientApp/index.html` | `9930dfefdd6a29549bf14259ade0b333c5bc13db15e333e01fd29c06f059e97e` |
| `WebStore.Web/ClientApp/src/app/api.ts` | `226e319ec267353a16ebeb7387d91c14d8f68a792d10bf5f8b3db38d82a3b099` |
| `WebStore.Web/ClientApp/src/app/AuthPage.tsx` | `f8694dee5a1f5960b3ba402ea4faf481f8c73b881ed8e498e2f26f2f815a674e` |
| `WebStore.Web/ClientApp/src/app/cart.tsx` | `b71b1c7a3b2a282632978c6e613bd40f86d2a780a225dd82a0d0c83a8a2e6fff` |
| `WebStore.Web/ClientApp/src/app/session.tsx` | `901f5792ebcdcc040a595ea7b71206b3a6b5ac3ad3dab6763ddc2db7d35b7475` |
| `WebStore.Web/ClientApp/src/app/useData.ts` | `86094b806d73deb782bc0a2d7b9aafd85214f5f9cf2ef418332ef421e4eb019a` |
| `WebStore.Web/ClientApp/src/chat/chat.css` | `70a0f6a43c7951554f878161cc40a9108d9aba7c06ecd8eeaa6aa71d05b361cc` |
| `WebStore.Web/ClientApp/src/chat/ChatApp.tsx` | `47b3b90c7395b76abefb6edb2ab2b4ce675a264ff7f07ce5908534395ad5d992` |
| `WebStore.Web/ClientApp/src/lab3/lab.css` | `7ba6ffe7c9058706775b0c2a0d6c0b7d1d6442aa10c5f001e0e214a2b8fe5a21` |
| `WebStore.Web/ClientApp/src/lab3/LabApp.tsx` | `a839f6b673861b52116d9fa96f8afca363427ba01c9fbaf8e582a33592eef2e9` |
| `WebStore.Web/ClientApp/src/lab4/api.tsx` | `5de8e77e5599e4a625ad208b905f060146a5a3dadae24492416a7cfe89bfd8cf` |
| `WebStore.Web/ClientApp/src/lab4/forms.tsx` | `719f3ba381cfc71742b73dd6db91eeb20b625ed1b846acd8225418523068249f` |
| `WebStore.Web/ClientApp/src/lab4/lab4.css` | `deb72df65f20cd157febf74f9fabf41f5d934882970ec44b4d57373072db6c82` |
| `WebStore.Web/ClientApp/src/lab4/Lab4App.tsx` | `43fcdbe2275a6c617931080d27a4a1343881b35855c3eef7aeff054efb9b3dfa` |
| `WebStore.Web/ClientApp/src/lab4/models.ts` | `69215c6e63a5df3638161654a8093c313d7a10681d99c05359f173d9cd6d0763` |
| `WebStore.Web/ClientApp/src/lab4/views.tsx` | `5fbb38a2da4d9389c437d17627cbc5c7059760f9fbcb7e2968edac1a0f3ea9cc` |
| `WebStore.Web/ClientApp/src/main.tsx` | `baac9a140fdd11e18b8d5d49b6a22c8325fc98bba04f57551fb0a8e7192c5723` |
| `WebStore.Web/ClientApp/src/shop/Catalog.tsx` | `1dd748dbcb1dd0249ecde753225aa4e41df47bf1f9fd94db9a9f228b45d6ff8e` |
| `WebStore.Web/ClientApp/src/shop/Checkout.tsx` | `f5656939b8c08a8a95a98dc54bb793166829499d91cd5cf7bd4fe69f54e9f4fe` |
| `WebStore.Web/ClientApp/src/shop/data.ts` | `2db69843fff4809d2dc49e0adf4d33af2eb5feb649d0b152428582721d5fa992` |
| `WebStore.Web/ClientApp/src/shop/Orders.tsx` | `d68a4020da3240839990a0999030878bd7753b39d833f76ee07b18fa5239b529` |
| `WebStore.Web/ClientApp/src/styles.css` | `e8cac3d03fdc1e35e3bc5b184bcfcf9bef39265f9cdf3e4f403c90866321757c` |
| `WebStore.Web/ClientApp/tsconfig.json` | `9823461eb741dbf5293b10b74596d0f71e6a894de90837aa4a42d58816c7a29b` |
| `WebStore.Web/Configuration/ShopDemoData.cs` | `b475645cb59de176a5bfc309c8c89a252fe05e4321040f57e2565bc1da7d0b98` |
| `WebStore.Web/Controllers/AccountApiController.cs` | `18224737aabbd7c88b9f330eba7e630696f5001f4b09bccbf79472cdcfe152bc` |
| `WebStore.Web/Controllers/CatalogController.cs` | `c39c73d2c7a3e0bbe33269e9712c102417120702b073492c1ee51ee11ec539d9` |
| `WebStore.Web/Controllers/CustomerOrdersController.cs` | `4f930935b6eb41796ff2686b231a94c40936126e8c8ed332d847e2765a2a8551` |
| `WebStore.Web/Controllers/OrderApiController.cs` | `7335d1f511228c3422c5824d81b3c10610683683efa8f6f7fe99e8dd4a4e0443` |
| `WebStore.Web/Controllers/ProductApiController.cs` | `d0b1f26394af2a8755057b67696f6ebd514e6392e07c3b843ec95cb14d3c670f` |
| `WebStore.Web/Program.cs` | `3a1fdc805197970fb8290fe3e50bc1fb29a821443d53b5abd85bd9fbaee2506d` |
| `WebStore.Web/WebStore.Web.csproj` | `541dc50ddb3afa649ac5d190febd4faa89894ae00bea589bc3cfb5d208fb596d` |

## Recenzja K1

2026-12-01, Europe/Warsaw. Recenzent sprawdził US1 na zaakceptowanej dostawie K1. Potwierdzono `main` na commicie bazowym `4523e373632fb7343269f6097e5f781cd9d2aee1`, zgodność wszystkich 59 sum SHA-256 i usunięcie jednego wskazanego pliku.

### Wykonane sprawdzenia

- `dotnet test WebStore.sln --no-restore --logger 'console;verbosity=minimal'` przebudowało .NET, sprawdziło TypeScript i zbudowało klienta Vite. Przeszło 139/139 testów, bez pominięć. Vite zgłosił ostrzeżenie o rozmiarze istniejącego pakietu DataGrid.
- `dotnet ef migrations has-pending-model-changes --project WebStore.DAL --no-build` potwierdziło zgodność modelu z ostatnią migracją. SQL Server LocalDB przeszedł m.in. regresję danych historycznych, konflikt o ostatnią sztukę i ponowne anulowanie.
- Niezależna próba Chrome na `https://localhost:7523` korzystała z jednorazowej bazy `WebStoreDemo_Review06…` i osobnych kontekstów administratora oraz klientów. W panelu zapisano produkt z obrazem i ustawiono zapas, kupujący wyszukał go w katalogu, zalogował się, zaakceptował zaktualizowaną cenę po konflikcie i złożył zamówienie. Administrator uzupełnił śledzenie, oznaczył wysyłkę i wystawił fakturę. Klient otworzył ją ze swojej historii również po archiwizacji.
- Czat sprawdzono w Chrome przez Long Polling i po ponownym starcie przez negocjowany WebSocket. Wymuszono krótką przerwę, potwierdzono zachowanie szkicu i odbiór kolejnej wiadomości po powrocie. Próba „Wstecz” w Long Polling przywróciła dokument z pamięci historii, a czat wymagał logowania i rozpoczął się z pustą listą. Osobna próba z tokenem ważnym minutę potwierdziła zamknięcie czatu po wygaśnięciu.

### Kryteria akceptacji K1

| Kryterium | Wynik | Dowód |
| --- | --- | --- |
| S06-US-001-KA-01 | `SPEŁNIONE` | Nagłówek prowadził do katalogu, koszyka, czatu i konta. Odnośnik panelu widział administrator, a aktywne adresy używają `NavLink` oraz stylu `aria-current`. |
| S06-US-001-KA-02 | `SPEŁNIONE` | Wspólne style i motyw MUI sprawdzono w katalogu, koszyku, koncie, panelu, czacie i Pracowni. Komunikaty o konflikcie ceny i braku połączenia były czytelne. |
| S06-US-001-KA-03 | `SPEŁNIONE` | Chrome 360, 768 i 1440 px. Tab ustawił fokus na odnośniku pomijającym nawigację. Tabela przewijała się we własnym obszarze; formularz zakupu działał przy 360 px, a panel przy 360 i 1440 px. |
| S06-US-001-KA-04 | `SPEŁNIONE` | Bezpośrednie wejścia w podadresy panelu i czat wymagały logowania. Odświeżenie koszyka zachowało jego widok. `/lab3#licznik` otworzyło ćwiczenie, a nieznana ścieżka umożliwiła powrót do sklepu. |
| S06-US-002-KA-01 | `SPEŁNIONE` | Produkt utworzony przez panel pojawił się w katalogu gościa, a gość odczytał stan zmieniony w panelu. |
| S06-US-002-KA-02 | `SPEŁNIONE` | Nowy JPEG i pełny opis pojawiły się w katalogu i szczegółach. Zerowy stan „Kartka Giewont” blokował dodanie. Zastępnik jest obsługiwany przez `ProductImage`. |
| S06-US-002-KA-03 | `SPEŁNIONE` | Po utracie odpowiedzi GET przycisk ponowił odczyt. Wyszukiwanie i kategoria zwróciły wspólny wynik, a wyczyszczenie filtrów po pustym wyniku przywróciło katalog. |
| S06-US-002-KA-04 | `SPEŁNIONE` | Publiczne dane produktu zawierały siedem pól katalogu bez informacji o dostawcy. Nieistniejący produkt dał 404, a chronione operacje przeszły regresję autoryzacji. |
| S06-US-003-KA-01 | `NIESPEŁNIONE` | Konto ze zwykłym adresem zostało utworzone jako klient. Adres z apostrofem, akceptowany przez formularz, został odrzucony mimo poprawnego hasła. Usterka `S06-K1-U02`. |
| S06-US-003-KA-02 | `SPEŁNIONE` | Puste imię i słabe hasło dały 400. Równoczesna rejestracja tego samego e-maila z różną wielkością liter i spacjami zwróciła dokładnie 201 i 409. |
| S06-US-003-KA-03 | `SPEŁNIONE` | Błędne hasło wyświetliło polski komunikat. Poprawne przywróciło `/kasa` z istniejącym koszykiem. |
| S06-US-003-KA-04 | `SPEŁNIONE` | Panel wymusił logowanie przy bezpośrednim wejściu. Klient otrzymał 403 z API, a `RequireAccess` pokazuje brak dostępu dla niewłaściwej roli. |
| S06-US-003-KA-05 | `SPEŁNIONE` | Zakup i czat współdzieliły sesję. Odświeżenie, przywrócenie dokumentu z pamięci historii, wylogowanie i wygaśnięcie JWT wymagały ponownego logowania do chronionego widoku. |
| S06-US-004-KA-01 | `SPEŁNIONE` | Dwa dodania połączyły się w jednej pozycji. Zmiana ilości zmieniła wycenę, a usunięcie wyczyściło pozycję. |
| S06-US-004-KA-02 | `SPEŁNIONE` | Po odświeżeniu w `sessionStorage` były wyłącznie ID i ilość. Koszyk przeszedł przez logowanie i wyczyścił się po zakupie oraz po wylogowaniu. |
| S06-US-004-KA-03 | `SPEŁNIONE` | Ilość większa niż dostępny stan zablokowała kasę i pokazała limit. Usunięcie pozycji umożliwiło powrót do katalogu. Odpowiedź 404 jest obsługiwana jako niedostępna pozycja. |
| S06-US-004-KA-04 | `SPEŁNIONE` | Zmiana ceny z 24,90 zł na 26,90 zł spowodowała konflikt, zachowała koszyk i wyświetliła aktualną kwotę do zatwierdzenia. |
| S06-US-005-KA-01 | `SPEŁNIONE` | Gość przechodził do logowania. Kontroler ustala właściciela z zalogowanego konta, a SQL sprawdza aktualny produkt, cenę i ilość. |
| S06-US-005-KA-02 | `SPEŁNIONE` | Zakup zapisał ulicę, numer, lokal i kod polskiego adresu oraz metodę wysyłki i płatności. Przeglądarka pokazała bezpłatnego kuriera i dostawę 4 grudnia dla zakupu 1 grudnia. Test SQL sprawdza granicę dnia i zmianę czasu w strefie Warszawy. |
| S06-US-005-KA-03 | `SPEŁNIONE` | Po konflikcie ceny stan pozostał na 6, a historia była pusta. Zapis nastąpił dopiero po zaakceptowaniu nowej kwoty. Test SQL potwierdził odrzucenie równoległej próby przy braku ostatniej sztuki. |
| S06-US-005-KA-04 | `NIESPEŁNIONE` | Prawidłowa odpowiedź zawierała pozycje, adres, kwotę, status i numer. Ponowienie po utracie już zapisanej odpowiedzi i odświeżeniu utworzyło drugi rekord. Usterka `S06-K1-U01`. |
| S06-US-005-KA-05 | `SPEŁNIONE` | Ten sam rekord był widoczny w historii i panelu. Test SQL potwierdził zachowanie nazwy i ceny po zmianie produktu, a adres jest zapisany przy zamówieniu jako odrębna wartość. |
| S06-US-006-KA-01 | `SPEŁNIONE` | Ustawienie 6 sztuk przy 360 px zaktualizowało katalog, a przed korektą nowy produkt miał stan zero. |
| S06-US-006-KA-02 | `SPEŁNIONE` | Niezależnie uruchomiony test SQL klienta i administratora o ostatnią sztukę zwrócił 201 i 409 oraz stan zero. |
| S06-US-006-KA-03 | `SPEŁNIONE` | Regresja pięciu usług SQL przeszła przy zmianie składu ręcznego zamówienia. `StockLedger` zapisuje różnicę w tej samej transakcji i odrzuca zbyt duże zwiększenie przed zapisem. |
| S06-US-006-KA-04 | `SPEŁNIONE` | Testy SQL potwierdziły jednokrotny zwrot po ponowieniu anulowania oraz zachowanie wcześniejszego stanu przy migracji. Próba anulowania wcześniejszego rekordu została odrzucona. |
| S06-US-007-KA-01 | `SPEŁNIONE` | Kupujący zobaczył szczegóły dostawy i numer śledzenia 7654321. Klient B otrzymał 404 przy odczycie cudzego zamówienia. |
| S06-US-007-KA-02 | `SPEŁNIONE` | Administrator widział adres i pobranie oraz zapisał śledzenie. Edycja dopuszcza termin, a serwer sprawdza zgodność klienta i pozycji przed zmianą któregokolwiek z tych pól. |
| S06-US-007-KA-03 | `SPEŁNIONE` | Panel wykonał przejście od „Złożone” przez „W realizacji” do „Wysłane”. Próby niedozwolonego przejścia i fizycznego usunięcia zwracały konflikt w testach SQL. |
| S06-US-007-KA-04 | `SPEŁNIONE` | W Chrome wystawiono fakturę po wysyłce. Inny klient otrzymał 404, a po archiwizacji właściciel nadal odczytał fakturę z zachowanym powiązaniem. |
| S06-US-007-KA-05 | `SPEŁNIONE` | Test ponownej migracji zachował dawne pozycje, kwotę i fakturę. Testy API oraz usług Lab4 przeszły. Pole statusu i dostawy może pozostać puste dla starszych rekordów. |
| S06-US-008-KA-01 | `SPEŁNIONE` | Przejście do czatu użyło sesji zakupów i panelu. Wyjście i powrót utworzyły nową rozmowę z pustym szkicem. |
| S06-US-008-KA-02 | `SPEŁNIONE` | W Chrome grupa A–B dostarczyła wpis do B i pominęła C. Testy SignalR dla obu transportów sprawdziły też tryb prywatny, grupę obcą, etykiety, długość i walidację wiadomości. Wpisy są renderowane jako tekst React. |
| S06-US-008-KA-03 | `SPEŁNIONE` | Long Polling potwierdzony żądaniami GET do huba. Chrome przywrócił dokument z `pageshow.persisted=true`, po czym wyświetlił logowanie. Po ponownym wejściu lista była pusta. Minutowy JWT zakończył widok czatu po wygaśnięciu. |
| S06-US-008-KA-04 | `SPEŁNIONE` | Zdarzenia sieciowe potwierdziły WebSocket i Long Polling. Po chwilowym rozłączeniu WebSocket szkic pozostał, wpisy z przerwy nie pojawiły się, a nowa wiadomość dotarła. |
| S06-US-009-KA-01 | `SPEŁNIONE` | Stopka gościa otworzyła Pracownię ze wspólnym nagłówkiem. Sprawdzono osiem fragmentów i bezpośredni adres z fragmentem. |
| S06-US-009-KA-02 | `SPEŁNIONE` | W Chrome otwarto wszystkie ćwiczenia, przełączono obie listy i użyto obu galerii, komponentu potomnego i pytania. Kod ćwiczeń zachował lokalny stan i pliki danych Lab3. |
| S06-US-010-KA-01 | `SPEŁNIONE` | W jednej instancji działały konto administratora, zakup i trzy konta A–C. Ich listy grup miały odpowiednio 1, 2 i 1 wpis. |
| S06-US-010-KA-02 | `SPEŁNIONE` | Demo zawierało katalog ze zdjęciami i zróżnicowanym stanem oraz rekordy określone w seederze. W panelu potwierdzono fakturę DEMO/01, a restart zachował katalog z produktem recenzenta oraz skład grup. Użyto wydzielonej bazy LocalDB. |
| S06-US-010-KA-03 | `SPEŁNIONE` | Próbę uruchomiono zgodnie z kontraktem README, z losowymi danymi w zmiennych procesu. `ShopDemoData` sprawdza Development i nazwę bazy przed migracją. |
| S06-US-011-KA-01 | `SPEŁNIONE` | Jedna instancja obsłużyła produkt, zapas, koszyk, zakup, historię, śledzenie, wysyłkę, fakturę oraz przejście z panelu i historii do czatu. |
| S06-US-011-KA-02 | `NIESPEŁNIONE` | Kompilacja i wszystkie 139 testów repozytorium przeszły. Niezależna próba ponowienia zakupu po utracie odpowiedzi i odświeżeniu ujawniła `S06-K1-U01`. Pozostałe wskazane sprawdzenia wykonano. |
| S06-US-011-KA-03 | `NIEZWERYFIKOWANE` | Publikacja i sprawdzenie `origin/main` następują po pozytywnej recenzji. |

### Usterka S06-K1-U01 — podwójne zamówienie po odświeżeniu

**Kryteria** S06-US-005-KA-04 oraz S06-US-011-KA-02.

**Odtworzenie.** Zalogować klienta, dodać jedną sztukę dostępnego produktu i uzupełnić adres. Przepuścić POST `/api/shop/orders` do serwera i zerwać odpowiedź dopiero po odebraniu przez narzędzie diagnostyczne HTTP 201. Po komunikacie o połączeniu odświeżyć tę samą kartę, zalogować się ponownie i zatwierdzić zachowany koszyk z tym samym adresem.

**Oczekiwane.** Ponowienie tego zakupu prowadzi do wcześniejszego zamówienia i jednokrotnego pomniejszenia zapasu.

**Rzeczywiste.** Wysłano dwa różne `checkoutKey` z identycznym adresem, produktem, ilością i ceną. Powstały zamówienia #3 i #4, a stan zmienił się z 5 na 4 i następnie na 3. Klucz jest przechowywany w `useRef` tylko w widoku finalizacji. Serwer rozpoznaje ponowienie według klucza i klienta, więc kolejny klucz tworzy nowy zakup. [Checkout.tsx](../../WebStore.Web/ClientApp/src/shop/Checkout.tsx#L92) · [OrderService.cs](../../WebStore.Services/ConcreteServices/OrderService.cs#L114)

### Usterka S06-K1-U02 — rejestracja zgłasza błąd hasła dla adresu z apostrofem

**Kryterium** S06-US-003-KA-01.

**Odtworzenie.** W rejestracji podać imię, nazwisko, wolny adres `jan.o'brien@review.example.test` i hasło spełniające politykę. Pole typu `email` przechodzi walidację Chrome, a żądanie trafia do `POST /api/AccountApi/Register`.

**Oczekiwane.** Poprawny adres z hasłem spełniającym wymagania tworzy konto klienta.

**Rzeczywiste.** API zwraca 400 i komunikat „Hasło musi mieć co najmniej 6 znaków, małą i wielką literę, cyfrę i znak specjalny”. Kontroler przepisuje adres do `UserName`, gdzie domyślna walidacja Identity odrzuca apostrof. Pozostałe błędy Identity są mapowane na komunikat o haśle, więc klient nie ma wskazówki pozwalającej rozpoznać przyczynę. [AccountApiController.cs](../../WebStore.Web/Controllers/AccountApiController.cs#L45)

### Decyzja

`WYMAGA_POPRAWEK`. Recenzent przekazuje obie usterki do poprawy. Wersja K2 wymaga jawnej akceptacji lidera przed ponowną recenzją. Publikacja na `origin/main` pozostaje uzależniona od pozytywnej recenzji.

## Implementacja K2

2026-12-01, Europe/Warsaw. Programista fullstack poprawił `S06-K1-U01` i `S06-K1-U02` na polecenie lidera. Zakres US1 stanowi podstawę obu poprawek.

### Ponowienie zakupu po utracie odpowiedzi

Przed pierwszym zapisem kasa zachowuje w pamięci karty losowy identyfikator zatwierdzenia pod osobnym kluczem `webstore.checkout`. Po powrocie do kasy serwer wyszukuje zamówienie według identyfikatora oraz zalogowanego klienta. Gdy zakup już zapisano, aplikacja otwiera jego potwierdzenie i czyści koszyk oraz identyfikator. Gdy serwer nie znajduje zamówienia, ponowny zapis używa tego samego identyfikatora. Adres dostawy i ceny są przechowywane przy zamówieniu na serwerze. W przeglądarce koszyk przechowuje identyfikatory produktów i ilości, a JWT pozostaje w pamięci aplikacji.

Próba Chrome działała na `https://localhost:7524` z wydzieloną bazą SQL Server LocalDB. Narzędzie przerwało pierwszą odpowiedź dopiero po uzyskaniu HTTP 201 od serwera. Po odświeżeniu tej samej karty i ponownym logowaniu kasa otworzyła to samo zamówienie. Potwierdzono jedno żądanie POST, jeden rekord i jednokrotny spadek zapasu. Po zakupie ostatniej sztuki i późniejszej zmianie ceny przycisk „Sprawdź poprzednie zamówienie” otworzył zapisany zakup z pierwotną ceną. Przy zerwaniu przed dostarczeniem żądania serwerowi formularz pozwolił potwierdzić ten sam koszyk z zachowanym identyfikatorem i zapisał zakup raz. Test SQL sprawdza także odpowiedzi 401 dla gościa i 404 dla innego zalogowanego klienta.

### Rejestracja e-maila z apostrofem

Publiczna rejestracja nadaje osobną nazwę techniczną w Identity. Użytkownik rejestruje się i loguje pod swoim e-mailem. Komunikat o polityce hasła odpowiada błędom walidacji hasła.

W Chrome wypełniono formularz syntetycznym adresem `jan.o'brien@k2.example.test`, utworzono konto klienta, zalogowano je i użyto do zakupu. Powtórzenie rejestracji z inną wielkością liter i skrajnymi spacjami zwróciło 409. Test SQL z równoczesnymi próbami potwierdził jedną odpowiedź 201, jedną 409, jedno konto oraz skuteczne logowanie.

### Testy i kompilacja

- `dotnet test WebStore.sln --no-restore --logger 'console;verbosity=minimal'` przebudowało .NET, sprawdziło TypeScript i zbudowało Vite. Przeszło **141/141 testów**, bez pominięć. Vite zachował istniejące ostrzeżenie o rozmiarze pakietu DataGrid.
- `dotnet ef migrations has-pending-model-changes --project WebStore.DAL --no-build` potwierdziło zgodność modelu z ostatnią migracją.

### Identyfikacja dostawy K2

Commit bazowy `4523e373632fb7343269f6097e5f781cd9d2aee1`. Dostawa znajduje się w katalogu roboczym. Usunięty plik `WebStore.Web/ClientApp/src/main.jsx` zastąpiono przez `WebStore.Web/ClientApp/src/main.tsx` w K1. Względem K1 zmieniło się siedem plików obejmujących kasę, rejestrację, sprawdzanie zatwierdzonego zamówienia, regresję API i instrukcję uruchomienia.

| Plik | SHA-256 |
| --- | --- |
| `README.md` | `f21e3a5b12c4b9603cb59cf7dd4b2e3d078a6eab9ddb7abac01533514465d7b2` |
| `WebStore.DAL/EF/ApplicationDbContext.cs` | `2cb653c4dc7ecef6200ba3d32a2ab6e6f652e278872cf74f3e47a8ad03c11103` |
| `WebStore.DAL/Migrations/20261129160045_IntegrateShop.cs` | `b7f7a2f317ac52482d1cf0a8722ad01bc7babc5a3930c44d8987b9eca520cb3a` |
| `WebStore.DAL/Migrations/20261129160045_IntegrateShop.Designer.cs` | `6bd3e54f91d131bb2535fe08d962ad23699d3d2d8af5189e174be72baf1f2f69` |
| `WebStore.DAL/Migrations/ApplicationDbContextModelSnapshot.cs` | `20e5292af0209cbfcdfd5a3222e50e1e4c8d51f171293ae093f08efabcfcf689` |
| `WebStore.Model/DataModels/Order.cs` | `1b3af73ac8af384c0f1f5bcb5c214b2ddafc842fa83b7ed26781d65e0174b70d` |
| `WebStore.Model/DataModels/OrderDelivery.cs` | `6d1eeca9511918223d1f63351673b9f5f08e7eefe536f1738edff9e296988e47` |
| `WebStore.Model/DataModels/OrderProduct.cs` | `2cadb3fbe19c62fe6901139f925e7bb0fa2533cc3527e98e5cf9ba103f083d88` |
| `WebStore.Model/DataModels/OrderStatus.cs` | `97d814c350a83ccb6889f336de71366a5f31b96c563a748633317f0329be6bb7` |
| `WebStore.Services/ConcreteServices/BaseService.cs` | `d5aaa3d55f1eed6d6da3973e578ec0c983583735e8ee0a1110e37b234c70ccf0` |
| `WebStore.Services/ConcreteServices/InvoiceService.cs` | `62c93f23ff17a79b88219982b0f4c5a1234a9c7ca33955192282263275ee9b5e` |
| `WebStore.Services/ConcreteServices/OrderService.cs` | `9806dcdab89ee36cd6688268965830658dc0f8f2ab9525b27920faabe49cb59d` |
| `WebStore.Services/ConcreteServices/ProductService.cs` | `c0482fd12a848815f24eacc919f70eee9cacf1d1449ecab0adcd1009b17cd6ce` |
| `WebStore.Services/ConcreteServices/StockLedger.cs` | `197200f239530c655cfdaf270461cf402f45cce63f96df8d0589951d96756c15` |
| `WebStore.Services/Configuration/Profiles/MainProfile.cs` | `b454a0774ab8c044bc22e6f15176d00d1b4b7afc847025de756603da7186e3a8` |
| `WebStore.Services/Interfaces/IOrderService.cs` | `bd644fc1c4390c69f7a926daaeafd0123b850777981d7b9199939fb10d56ec75` |
| `WebStore.Services/Interfaces/IProductService.cs` | `dc987d22ae89745ab5e56ea585b7989c1aa9c3f62a2cc5008da46a68df74e40c` |
| `WebStore.Tests/Infrastructure/TestEnvironment.cs` | `d688e80f6e0086dca95a83c34ff393a2b2c7e9297658852657f25c0eb5f3f716` |
| `WebStore.Tests/IntegrationTests/ApiConfigurationTests.cs` | `dec9d9af7605508ae1a12f83be407399d3f6948542168207d14d4e60dd1bd7ea` |
| `WebStore.Tests/IntegrationTests/BusinessApiTests.cs` | `969536ada143a7fc990fb2bdcbad39bea3e2f47857b615290cee5075b71ad61e` |
| `WebStore.Tests/IntegrationTests/Lab4ApiTests.cs` | `8ba71c056dbc86d1d05a98dc7c9257eb45584727b5ad368681259053c40ea40a` |
| `WebStore.Tests/IntegrationTests/ShopTests.cs` | `99d8b8df4dd7ab954d9c51acae3f67e772272d5c54eabd21cad9e197ba438ade` |
| `WebStore.Tests/IntegrationTests/SqlServerTests.cs` | `e2c89990c82fed5d521edca4ee7b09f066f8c07abbf5c4f0da8a5de1f20e5321` |
| `WebStore.Tests/UnitTests/InvoiceServiceTests.cs` | `87e876ce8e69164f98830fc716cd805dc9011e9f5b7c9dbf68377ac87cd9db58` |
| `WebStore.Tests/UnitTests/OrderServiceTests.cs` | `6e98e342c4ca6887a7c0292e49986cd731e35d22522e175cb815b656eabc0ecd` |
| `WebStore.ViewModels/VM/CheckoutVm.cs` | `1b66216770844a61b26506210cabf3213d48c3294a180f6b59c864314fc14b98` |
| `WebStore.ViewModels/VM/OrderProductVm.cs` | `7ac800ac1f57ac4bfd05135f03d4286110a0b6ad710c7fa80db128a3c365aeb2` |
| `WebStore.ViewModels/VM/OrderVm.cs` | `19823d25ca4ffdf790d6aa95d912acda3a8064c0ab795b3172836c0e0189c36c` |
| `WebStore.Web/ClientApp/index.html` | `9930dfefdd6a29549bf14259ade0b333c5bc13db15e333e01fd29c06f059e97e` |
| `WebStore.Web/ClientApp/src/app/api.ts` | `226e319ec267353a16ebeb7387d91c14d8f68a792d10bf5f8b3db38d82a3b099` |
| `WebStore.Web/ClientApp/src/app/AuthPage.tsx` | `f8694dee5a1f5960b3ba402ea4faf481f8c73b881ed8e498e2f26f2f815a674e` |
| `WebStore.Web/ClientApp/src/app/cart.tsx` | `3bf552c3908dcd35a3415897b6f6cf68a0059f82ac7fa42097ca8c505094748d` |
| `WebStore.Web/ClientApp/src/app/session.tsx` | `901f5792ebcdcc040a595ea7b71206b3a6b5ac3ad3dab6763ddc2db7d35b7475` |
| `WebStore.Web/ClientApp/src/app/useData.ts` | `86094b806d73deb782bc0a2d7b9aafd85214f5f9cf2ef418332ef421e4eb019a` |
| `WebStore.Web/ClientApp/src/chat/chat.css` | `70a0f6a43c7951554f878161cc40a9108d9aba7c06ecd8eeaa6aa71d05b361cc` |
| `WebStore.Web/ClientApp/src/chat/ChatApp.tsx` | `47b3b90c7395b76abefb6edb2ab2b4ce675a264ff7f07ce5908534395ad5d992` |
| `WebStore.Web/ClientApp/src/lab3/lab.css` | `7ba6ffe7c9058706775b0c2a0d6c0b7d1d6442aa10c5f001e0e214a2b8fe5a21` |
| `WebStore.Web/ClientApp/src/lab3/LabApp.tsx` | `a839f6b673861b52116d9fa96f8afca363427ba01c9fbaf8e582a33592eef2e9` |
| `WebStore.Web/ClientApp/src/lab4/api.tsx` | `5de8e77e5599e4a625ad208b905f060146a5a3dadae24492416a7cfe89bfd8cf` |
| `WebStore.Web/ClientApp/src/lab4/forms.tsx` | `719f3ba381cfc71742b73dd6db91eeb20b625ed1b846acd8225418523068249f` |
| `WebStore.Web/ClientApp/src/lab4/lab4.css` | `deb72df65f20cd157febf74f9fabf41f5d934882970ec44b4d57373072db6c82` |
| `WebStore.Web/ClientApp/src/lab4/Lab4App.tsx` | `43fcdbe2275a6c617931080d27a4a1343881b35855c3eef7aeff054efb9b3dfa` |
| `WebStore.Web/ClientApp/src/lab4/models.ts` | `69215c6e63a5df3638161654a8093c313d7a10681d99c05359f173d9cd6d0763` |
| `WebStore.Web/ClientApp/src/lab4/views.tsx` | `5fbb38a2da4d9389c437d17627cbc5c7059760f9fbcb7e2968edac1a0f3ea9cc` |
| `WebStore.Web/ClientApp/src/main.tsx` | `baac9a140fdd11e18b8d5d49b6a22c8325fc98bba04f57551fb0a8e7192c5723` |
| `WebStore.Web/ClientApp/src/shop/Catalog.tsx` | `1dd748dbcb1dd0249ecde753225aa4e41df47bf1f9fd94db9a9f228b45d6ff8e` |
| `WebStore.Web/ClientApp/src/shop/Checkout.tsx` | `a15de085cdabf0d3579e01a809d2d0d549e8343bf5e56bc3bcdaef1701eac076` |
| `WebStore.Web/ClientApp/src/shop/data.ts` | `2db69843fff4809d2dc49e0adf4d33af2eb5feb649d0b152428582721d5fa992` |
| `WebStore.Web/ClientApp/src/shop/Orders.tsx` | `d68a4020da3240839990a0999030878bd7753b39d833f76ee07b18fa5239b529` |
| `WebStore.Web/ClientApp/src/styles.css` | `e8cac3d03fdc1e35e3bc5b184bcfcf9bef39265f9cdf3e4f403c90866321757c` |
| `WebStore.Web/ClientApp/tsconfig.json` | `9823461eb741dbf5293b10b74596d0f71e6a894de90837aa4a42d58816c7a29b` |
| `WebStore.Web/Configuration/ShopDemoData.cs` | `b475645cb59de176a5bfc309c8c89a252fe05e4321040f57e2565bc1da7d0b98` |
| `WebStore.Web/Controllers/AccountApiController.cs` | `1d24b15b8d0a64354bf26c165b998371b2a148eaca642ea4663f8f69ee5a8e2d` |
| `WebStore.Web/Controllers/CatalogController.cs` | `c39c73d2c7a3e0bbe33269e9712c102417120702b073492c1ee51ee11ec539d9` |
| `WebStore.Web/Controllers/CustomerOrdersController.cs` | `a922436f4525f8ad6ccf9c978b0bee49c76a6bc4802d915975a6c31dce3e1feb` |
| `WebStore.Web/Controllers/OrderApiController.cs` | `7335d1f511228c3422c5824d81b3c10610683683efa8f6f7fe99e8dd4a4e0443` |
| `WebStore.Web/Controllers/ProductApiController.cs` | `d0b1f26394af2a8755057b67696f6ebd514e6392e07c3b843ec95cb14d3c670f` |
| `WebStore.Web/Program.cs` | `3a1fdc805197970fb8290fe3e50bc1fb29a821443d53b5abd85bd9fbaee2506d` |
| `WebStore.Web/WebStore.Web.csproj` | `541dc50ddb3afa649ac5d190febd4faa89894ae00bea589bc3cfb5d208fb596d` |

## Ponowna recenzja K2

2026-12-01, Europe/Warsaw. Recenzent sprawdził zaakceptowaną dostawę K2 dla US1. Wszystkie 59 sum SHA-256, usunięcie pliku i commit bazowy zgadzają się z metryką. Siedem zmienionych plików sprawdzono ponownie. Dla obszarów o identycznej treści zachowano dowody z niezależnej recenzji K1 i ponowiono cały pakiet regresji.

### Ponowienie zakupu po utracie odpowiedzi

W Chrome na `https://localhost:7526` z wydzieloną bazą LocalDB przerwano odpowiedź HTTP 201 po zapisie zamówienia. Po odświeżeniu i logowaniu pod tym samym kontem kasa otworzyła to samo zamówienie. Chrome zarejestrował jeden POST, historia zawierała jeden rekord, a stan produktu zmienił się z 8 na 7. Odczyt według identyfikatora zatwierdzenia zwrócił 401 dla gościa, 404 dla innego klienta i zapisane zamówienie dla właściciela.

Druga próba potwierdziła odzyskanie ostatniej sztuki z koszyka po zmianie ceny. Zamówienie zachowało cenę pierwotną, a katalog stan zero. Przy przerwaniu żądania przed zapisem identyfikator przetrwał odświeżenie. Konflikt zmienionej w międzyczasie ceny pozostawił zapas i historię bez zmiany. Po zaakceptowaniu nowej ceny kolejne zatwierdzenie użyło tego samego identyfikatora i zapisało jeden nowy zakup. Usterka `S06-K1-U01` zamknięta.

### Rejestracja e-maila z apostrofem

W Chrome założono konto z innym adresem testowym z apostrofem, zalogowano je przy użyciu adresu zapisanego wielkimi literami i użyto do zakupów. Profil miał uprawnienia klienta. Próba ponownej rejestracji z dużymi literami i skrajnymi spacjami zwróciła 409. Regresja SQL potwierdziła pojedyncze konto także przy równoległych zgłoszeniach. Usterka `S06-K1-U02` zamknięta.

### Kompilacja, testy i regresje

- `dotnet test WebStore.sln --no-restore --logger 'console;verbosity=minimal'` przebudowało .NET, sprawdziło TypeScript i zbudowało Vite. Przeszło **141/141 testów**, bez pominięć. Vite ponownie zgłosił ostrzeżenie o rozmiarze istniejącego pakietu DataGrid.
- `dotnet ef migrations has-pending-model-changes --project WebStore.DAL --no-build` potwierdziło zgodność modelu z ostatnią migracją. `git diff --check` z obsługą końców CRLF przeszło.
- Chrome ponownie obsłużył zakup na 360 i 1440 px, fakturowanie po wysyłce oraz podgląd faktury przez kupującego. Administrator i kupujący przeszli do czatu w swoich dotychczasowych sesjach. Przy Long Polling Chrome rzeczywiście przywrócił dokument z pamięci historii, a czat wymagał logowania i po zalogowaniu miał pustą listę wpisów.

### Kryteria akceptacji K2

| Kryterium | Wynik | Dowód |
| --- | --- | --- |
| S06-US-001-KA-01 | `SPEŁNIONE` | Nawigacja sklepu, panelu i czatu działała podczas prób Chrome. Mechanizm aktywnych odnośników zachował treść z recenzji K1. |
| S06-US-001-KA-02 | `SPEŁNIONE` | Wspólny motyw zachował treść z K1. Kasa, koszyk i ich komunikaty działały w przeglądarce po poprawce. |
| S06-US-001-KA-03 | `SPEŁNIONE` | Zakup i odzyskanie sprawdzono przy 360 i 1440 px. Wcześniejsza próba 768 px, klawiatury i odrębnego przewijania tabeli zachowuje ważność dla tych samych stylów. |
| S06-US-001-KA-04 | `SPEŁNIONE` | Zweryfikowano bezpośredni adres panelu, powrót do kasy po odświeżeniu i ochronę czatu. Trasy Lab3 i reguły nieznanej ścieżki zachowały treść z K1. |
| S06-US-002-KA-01 | `SPEŁNIONE` | Katalog pokazał stan i cenę zmienione przez administratora. Odczyt produktu działał przed zalogowaniem w K1 na tym samym kodzie katalogu. |
| S06-US-002-KA-02 | `SPEŁNIONE` | Katalog zachował projekcję i wyświetlanie danych z K1, w tym zdjęcia oraz blokadę dodania niedostępnego produktu. Sprawdzono reakcję na zapas zero. |
| S06-US-002-KA-03 | `SPEŁNIONE` | Wyszukiwanie działało z publicznym katalogiem. Próbę K1 filtrów, braku wyników i ponowienia odczytu odniesiono do zgodnych sum kodu katalogu. |
| S06-US-002-KA-04 | `SPEŁNIONE` | Przeszła regresja publicznego kontraktu katalogu, 404 i ochrony administracyjnego API. |
| S06-US-003-KA-01 | `SPEŁNIONE` | Konto z apostrofem powstało w Chrome, zalogowało się e-mailem, otrzymało profil klienta i złożyło zakup. |
| S06-US-003-KA-02 | `SPEŁNIONE` | Testy walidacji przeszły. Powtórzenie z inną wielkością liter i spacjami wróciło 409, a test równoległy utworzył jedno konto. |
| S06-US-003-KA-03 | `SPEŁNIONE` | Wspólny formularz przywrócił kasę. Odrzucenie złych danych pokrywają regresja API i niezmieniony formularz zweryfikowany w K1. |
| S06-US-003-KA-04 | `SPEŁNIONE` | Bezpośrednie wejście do panelu wymagało logowania administratora. Testy API ponownie potwierdziły 403 dla klienta. |
| S06-US-003-KA-05 | `SPEŁNIONE` | Zakupy, panel i czat współdzieliły sesje w swojej karcie. Odświeżenie i Chrome „Wstecz” wymagały logowania. Regresja JWT i potwierdzony przebieg wygaśnięcia z K1 dotyczą tej samej logiki sesji. |
| S06-US-004-KA-01 | `SPEŁNIONE` | Dodanie pozycji do koszyka z katalogu działało. Reguły zmiany ilości, sumy i usuwania zachowały logikę sprawdzoną w K1. |
| S06-US-004-KA-02 | `SPEŁNIONE` | Koszyk przetrwał odświeżenie, a potwierdzenie zakupu wyczyściło pozycje i osobny identyfikator. Wylogowanie używa tego samego czyszczenia bez utrwalania JWT. |
| S06-US-004-KA-03 | `SPEŁNIONE` | Koszyk pokazał niedostępny produkt po zakupie ostatniej sztuki i umożliwił odzyskanie potwierdzenia. Pozostałe warunki dostępności zachowały zachowanie K1. |
| S06-US-004-KA-04 | `SPEŁNIONE` | Po konflikcie cena zmieniła się z 49,90 zł na 54,10 zł w podsumowaniu. Koszyk pozostał gotowy do ponownego potwierdzenia. |
| S06-US-005-KA-01 | `SPEŁNIONE` | Finalizacja wymagała sesji klienta. Testy zachowały weryfikację właściciela, ceny i pozycji po stronie serwera. |
| S06-US-005-KA-02 | `SPEŁNIONE` | Formularz polskiego adresu działał w Chrome, a test SQL ponownie potwierdził kuriera, pobranie i termin liczony w strefie Warszawy. |
| S06-US-005-KA-03 | `SPEŁNIONE` | Zmiana ceny przed zapisem została odrzucona, a zapas i historia pozostały bez zmian. Test ostatniej sztuki przeszedł na LocalDB. |
| S06-US-005-KA-04 | `SPEŁNIONE` | Po utracie odpowiedzi odzyskano pierwotne zamówienie z jednym POST i jednokrotnym pobraniem zapasu. Po przerwaniu przed zapisem ponowiono ten sam identyfikator. |
| S06-US-005-KA-05 | `SPEŁNIONE` | Ten sam rekord znalazł się w historii i panelu. Zmiana ceny katalogowej po zapisie nie zmieniła kwoty wcześniejszego zamówienia. |
| S06-US-006-KA-01 | `SPEŁNIONE` | Ustawienie stanu na jeden było widoczne w katalogu. Po zakupie widoczny był stan zero. Próba korekty w panelu z K1 dotyczy identycznego kodu panelu. |
| S06-US-006-KA-02 | `SPEŁNIONE` | Regresja klienta i administratora konkurujących o ostatnią sztukę ponownie przeszła na SQL Server. |
| S06-US-006-KA-03 | `SPEŁNIONE` | Ponowiona regresja usług sprawdziła rozliczenie zmiany ręcznego zamówienia na niezmienionym kodzie transakcji. |
| S06-US-006-KA-04 | `SPEŁNIONE` | Test ponownego anulowania i zachowania zapasu przy migracji przeszedł. |
| S06-US-007-KA-01 | `SPEŁNIONE` | Historia wyświetlała własny zakup, a próba odczytu przez inne konto zwróciła 404. Śledzenie z K1 dotyczy tych samych widoków i modeli. |
| S06-US-007-KA-02 | `SPEŁNIONE` | Panel wyświetlił metodę płatności i dane zamówienia. Próba ustawienia śledzenia z K1 zachowuje ważność na tych samych plikach. |
| S06-US-007-KA-03 | `SPEŁNIONE` | Chrome przeprowadził zakup do wysyłki. Testy ponownie sprawdziły odrzucanie niepoprawnego przejścia, fizycznego usunięcia i zwrot przy anulowaniu. |
| S06-US-007-KA-04 | `SPEŁNIONE` | Administrator wystawił fakturę, a kupujący otworzył ją ze swojego zamówienia. Regresje dostępu i archiwizacji przeszły. |
| S06-US-007-KA-05 | `SPEŁNIONE` | Migracja zachowała dawne zamówienia, kwoty i faktury. Przeszły testy produktów, adresów i sklepów z Lab4. |
| S06-US-008-KA-01 | `SPEŁNIONE` | Panel i konto użyły czatu bez kolejnego logowania. Próba zmiany podstrony w K1 zachowuje ważność dla tego samego cyklu życia połączenia. |
| S06-US-008-KA-02 | `SPEŁNIONE` | Ponowiona regresja SignalR potwierdziła tryby dostawy, izolację i walidację, a czat wysłał wpis w Chrome. |
| S06-US-008-KA-03 | `SPEŁNIONE` | Chrome przy Long Polling wykazał `pageshow.persisted=true`, formularz logowania po powrocie i pustą rozmowę po zalogowaniu. Testy sesji i regresja K1 pokrywają wylogowanie i wygaśnięcie. |
| S06-US-008-KA-04 | `SPEŁNIONE` | Testy ponownie pokryły oba transporty. Próba ponownego łączenia, zachowania szkicu i braku odtwarzania z K1 dotyczy identycznego kodu czatu. |
| S06-US-009-KA-01 | `SPEŁNIONE` | Publiczna Pracownia, stopka i fragmenty zachowały sumy K1, w którym sprawdzono je w Chrome. |
| S06-US-009-KA-02 | `SPEŁNIONE` | Pliki i dane ośmiu ćwiczeń zachowały treść sprawdzoną w Chrome w K1. |
| S06-US-010-KA-01 | `SPEŁNIONE` | Uruchomiono istniejący tryb demonstracyjny z kontami administratora i klientów. Seed grup ma tę samą treść co w recenzji K1. |
| S06-US-010-KA-02 | `SPEŁNIONE` | Uruchomienie dostarczyło katalog z różnym zapasem w osobnej bazie. Próba zachowania danych i grup po restarcie dotyczy identycznego seeda. |
| S06-US-010-KA-03 | `SPEŁNIONE` | Uruchomienie wykorzystało udokumentowane ustawienia środowiska. README uzupełniono o odzyskanie zamówienia. |
| S06-US-011-KA-01 | `SPEŁNIONE` | Pełna ścieżka dostawy z K1 pozostaje aktualna dla panelu i katalogu. Powtórzono zakup, widoczność w historii, wysyłkę, wystawienie faktury i wspólne logowanie w czacie. |
| S06-US-011-KA-02 | `SPEŁNIONE` | Kompilacja, TypeScript i 141 testów przeszły. W Chrome sprawdzono zakupy przy 360 i 1440 px, panel, zakup po utracie odpowiedzi i Long Polling „Wstecz”. |
| S06-US-011-KA-03 | `SPEŁNIONE` | `git ls-remote origin refs/heads/main` potwierdziło publikację commita `dcf5b75f4d4cbd6eb2fac6cf3af27bafee71feef` z zaakceptowanym kodem, README oraz raportem sprintu. |

### Decyzja i stan przekazania

`ZGODNE`. Potwierdzono wszystkie 43 kryteria US1 i zamknięto obie usterki K1. Sprint-06 zakończono po niezależnej ponownej recenzji i publikacji na `origin/main`. [Commit dostawy K2](https://github.com/Buczu0/zpi/commit/dcf5b75f4d4cbd6eb2fac6cf3af27bafee71feef).
