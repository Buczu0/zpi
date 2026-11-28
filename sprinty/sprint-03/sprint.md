# Sprint 03 — Podstawy React.js (Lab3)

## Metryka

| Pole | Wartość |
| --- | --- |
| Sprint | `sprint-03` / Lab3 |
| Data analizy | 2026-11-28, Europe/Warsaw |
| Etap | `ZAKONCZONY` |
| Aktywna osoba | Brak |
| Wersja user stories | `US1`, zaakceptowana 2026-11-28 |
| Wersja kodu | `K2`, zaakceptowana i opublikowana 2026-11-28, commit `8ce0ef22fb04c11c5ecdbe68b1e81fdaa7fcdedf` |
| Źródło | [ZPI_N_Lab3.pdf](../../wymagania%20funkcjonalne/sprint-03/ZPI_N_Lab3.pdf), 12 stron |
| SHA-256 | `02abc466f11e82c9530b1547c083600dfe35838530d10c95db857b13a8bba02d` |
| Źródło kopii | `../Laboratorium/ZPI_N_Lab3.pdf`, oryginał zachowany |
| Podstawa | `main` w stanie `5651b1becf0e856fa63894562ff2aadd090cb147`, po zakończeniu sprintu-02 |
| Wynik recenzji | `ZGODNE`, 37/37 kryteriów |

Przeanalizowano 12 stron instrukcji, w tym przykłady kodu, zrzuty na s. 2–4 i 9 oraz treść wszystkich zadań na s. 11–12. Numery stron poniżej są numerami stron pliku PDF.

## Zakres i stan projektu

Lab3 to zestaw ćwiczeń interfejsu React. Główny wynik to sekcja `/lab3` w istniejącym kliencie WebStore, z osobnymi widokami do zademonstrowania zadań. Dwa warianty listy produktów służą porównaniu sposobów budowania komponentów. Ćwiczenia obejmują stan, zdarzenia, komunikację rodzica z dzieckiem oraz warunkowe wyświetlanie.

WebStore po Lab2 ma stronę startową React, Vite oraz API chronione przez JWT i rolę Admin. Sekcja Lab3 jest publiczna i działa lokalnie w przeglądarce na danych ćwiczeniowych. Nie wymaga konta, połączenia z bazą ani integracji z API WebStore. Model `IProduct` z PDF służy do ćwiczenia i ma własne pole tekstowe `type`; nie reprezentuje modelu `ProductVm` z API.

Instrukcja na s. 2–11 pokazuje przykładowe polecenia tworzenia projektów, dane, style i kod. Zrzuty pokazują etapy ćwiczenia, a nie wzorzec wyglądu do odtworzenia piksel po pikselu. Obowiązują zadania z s. 11–12 i uzgodnienia D01–D05. W szczególności obie listy dostają jednakowy zestaw danych demonstracyjnych. Można użyć przykładowych produktów z PDF: DELL oraz Logitech 2000.

## Ustalenia i akceptacje lidera

Decyzje otrzymane 2026-11-28 w strefie Europe/Warsaw. Lider projektu potwierdził poniższe doprecyzowania.

| ID | Obowiązujące ustalenie | Odpowiedź lidera |
| --- | --- | --- |
| D01 | Sekcja `/lab3` w obecnym kliencie Vite, ćwiczenia w TypeScript. Dane lokalne, bez zależności od API i logowania. Zastępuje odrębne projekty Create React App pokazane w instrukcji. | „Sekcja /lab3 w obecnym Vite, z TypeScript dla Lab3 (zalecane)” |
| D02 | Dwie działające listy, klasowa i funkcyjna, ze wspólnymi stylami. Pole nazwy steruje widocznością pozycji. Formularz dodaje lokalnie produkt z unikalnym dodatnim ID, niepustą nazwą i typem oraz skończoną nieujemną ceną. Po akceptacji danych pola są czyszczone. Porównanie rekomenduje komponenty funkcyjne do następnych ćwiczeń. | „Tak, oba działające warianty z podanym zachowaniem (zalecane)” |
| D03 | Po kliknięciu w ćwiczeniu 3 pojawia się dokładnie `Konrad Buczkowski`. Lider podał tę treść, wiedząc, że znajdzie się w dostawie do GitHuba. | „Konrad Buczkowski” |
| D04 | Dwa tryby i trzy przykładowe linki edukacyjne. Początkowo brak wyboru. Kliknięcie symuluje wybór bez przejścia na adres. W trybie wielokrotnym ponowne kliknięcie odznacza pozycję. W pojedynczym wybór kolejnej zastępuje poprzednią. | „Linki przykładowe i wybór bez przechodzenia na adres (zalecane)” |
| D05 | Trzy lokalne zdjęcia demonstracyjne ze zgodą na użycie. Galeria strzałek zaczyna od pierwszego zdjęcia i sygnalizuje obie granice. Galeria miniatur zaczyna bez zaznaczenia, a wybrana miniatura i osobny podgląd wskazują to samo zdjęcie. | „Tak, taki przebieg i zdjęcia demonstracyjne (zalecane)” |

**Akceptacja US1** — 2026-11-28, Europe/Warsaw, lider projektu. Dokładna wiadomość: „Tak, akceptuję US1 sprintu-03. Rozpocznij implementację jako programista fullstack.” Zakres obejmuje 11 stories, 37 kryteriów i D01–D05.

**Akceptacja K1** — 2026-11-28, Europe/Warsaw, lider projektu. Dokładna wiadomość: „Tak, akceptuję kod K1 sprintu-03. Przejdź do recenzji.” Decyzja obejmuje dostawę z manifestu 14 plików.

**Akceptacja K2** — 2026-11-28, Europe/Warsaw, lider projektu. Dokładna wiadomość: „Tak, akceptuję kod K2 sprintu-03. Przejdź do ponownej recenzji.” Decyzja obejmuje dostawę z manifestu 14 plików.

## Otwarte pytania i blokady

Brak.

## User stories — US1

### S03-US-001 — Uruchomienie ćwiczeń Lab3

**Opis:** jako osoba sprawdzająca chcę otworzyć sekcję Lab3 i przechodzić do każdego ćwiczenia, aby wykonać zadania z instrukcji w jednym miejscu.

**Źródło:** PDF s. 2–3 i 7–8, zad. 1–12 na s. 11–12, D01. **Zależność:** klient WebStore po Lab2.

- **S03-US-001-KA-01:** bezpośrednie otwarcie `/lab3` oraz odświeżenie tej ścieżki wyświetla sekcję Lab3 w podglądzie Vite i w kliencie zbudowanym z WebStore. Strona główna WebStore pozostaje dostępna.
- **S03-US-001-KA-02:** polska nawigacja prowadzi do obu wariantów listy i do każdego ćwiczenia z S03-US-004–010. Tryby linków można sprawdzić osobno, a rozszerzony licznik i pokaz/ukryj zachowują zachowanie z wcześniejszych zadań.
- **S03-US-001-KA-03:** ćwiczenia używają TypeScript, a udokumentowane sprawdzenie typów i budowa klienta kończą się sukcesem.
- **S03-US-001-KA-04:** osoba bez konta może wykonać wszystkie ćwiczenia. W samym przebiegu ćwiczeń klient nie pobiera ani nie zapisuje danych w API WebStore. Ponowny start widoku po pełnym odświeżeniu odtwarza dane początkowe.

### S03-US-002 — Działające listy klasowa i funkcyjna

**Opis:** jako uczestnik zajęć chcę uruchomić ten sam przykład listy w obu rodzajach komponentów, aby porównać przekazywanie danych, przechowywanie stanu i obsługę zdarzeń.

**Źródło:** PDF s. 3–11, zad. 1 na s. 11, D02. **Zależność:** S03-US-001.

- **S03-US-002-KA-01:** dostępne są wariant z komponentami klasowymi i wariant z funkcyjnymi komponentami listy, pozycji i formularza. W pierwszym stan listy i formularza jest aktualizowany mechanizmem klasowym, w drugim z użyciem hooków.
- **S03-US-002-KA-02:** na tym samym zestawie wejściowym oba warianty pokazują te same wartości identyfikatora, nazwy, typu i ceny. Każdą pozycję wyświetla komponent pozycji listy.
- **S03-US-002-KA-03:** po wejściu pole nazwy listy jest puste i pozycje są ukryte. Wpisanie nazwy pokazuje ją oraz pozycje bez zatwierdzania formularza. Wyczyszczenie nazwy ukrywa pozycje, a ponowne wpisanie ujawnia tę samą listę.
- **S03-US-002-KA-04:** podanie nowego dodatniego całkowitego ID, nazwy, typu i skończonej nieujemnej ceny dopisuje dokładnie jeden produkt do bieżącego wariantu, bez przeładowania strony. Nowy produkt jest widoczny przy uzupełnionej nazwie listy, a formularz zostaje wyczyszczony. Jawna cena 0 jest dopuszczalna.
- **S03-US-002-KA-05:** powtórzone, niecałkowite lub niedodatnie ID, brak nazwy lub typu, brak ceny albo cena ujemna lub nieliczbowa nie dodają produktu. Komunikat wskazuje przyczynę, a wpisane dane można poprawić bez ich ponownego wprowadzania.
- **S03-US-002-KA-06:** opis porównania z sekcji poniżej odnosi się do działających wariantów i objaśnia props, stan i aktualizację po zdarzeniu. Wskazuje wariant zalecany do kolejnych ćwiczeń wraz z uzasadnieniem.

#### Porównanie do zadania 1

| Obszar | Komponent klasowy | Komponent funkcyjny |
| --- | --- | --- |
| Dane wejściowe | Właściwości dostępne przez `this.props`. | Właściwości są argumentem funkcji. |
| Stan i zdarzenia | Dane w `this.state`, aktualizacja przez `this.setState`. | Stan i funkcja aktualizacji z `useState`, dostępne bez `this`. |
| Widok | Zwracany w metodzie `render()`. | Zwracany bezpośrednio przez funkcję komponentu. |
| Zastosowanie w Lab3 | Pokazuje sposób spotykany w istniejących komponentach klasowych. | Ułatwia zapis krótkich ćwiczeń opartych na stanie i zdarzeniach. |

Do zadań 3–12 wybieramy komponenty funkcyjne. Mają mniej kodu pomocniczego dla tak małych widoków i są spójne z obecnym klientem WebStore. W obu wariantach dane zmieniają się po tych samych czynnościach użytkownika. Dodanie pozycji aktualizuje stan bez bezpośredniej mutacji tablicy wejściowej.

### S03-US-003 — Czytelne style listy i pozycji

**Opis:** jako osoba przeglądająca listę chcę odróżniać jej nagłówek, poszczególne produkty i formularz, aby odczytywać dane i dodawać pozycje bez pomyłek.

**Źródło:** PDF s. 4–5 i 8–9, zad. 2 na s. 11, D02. **Zależność:** S03-US-002.

- **S03-US-003-KA-01:** oba warianty stosują wspólne style CSS dla ProductList i ProductListItem. Nazwa listy, pozycje i formularz są wizualnie oddzielone, a każde pole produktu ma czytelną etykietę i wartość.
- **S03-US-003-KA-02:** dwa przykładowe produkty oraz formularz można odczytać i obsłużyć na szerokim i wąskim ekranie. Przy szerokości 360 px pozycje i pola nie nachodzą na siebie i nie wymagają poziomego przewijania strony.
- **S03-US-003-KA-03:** pola i przycisk formularza mają polskie etykiety, a fokus klawiatury jest widoczny. Komunikat o błędzie da się odczytać bez rozpoznawania samego koloru.

### S03-US-004 — Wyświetlenie imienia i nazwiska

**Opis:** jako uczestnik chcę wyświetlić podane imię i nazwisko przyciskiem, aby przećwiczyć zmianę stanu po kliknięciu.

**Źródło:** PDF s. 11, zad. 3, D03. **Zależność:** S03-US-001.

- **S03-US-004-KA-01:** jeden komponent ćwiczenia pokazuje paragraf i przycisk. Przed kliknięciem paragraf nie zawiera imienia i nazwiska.
- **S03-US-004-KA-02:** kliknięcie wyświetla w paragrafie dokładnie `Konrad Buczkowski`. Ponowne kliknięcie nie dopisuje drugiego egzemplarza ani nie przeładowuje widoku.

### S03-US-005 — Wielokrotny i pojedynczy wybór linków

**Opis:** jako uczestnik chcę porównać dwa tryby zaznaczania tych samych linków, aby zobaczyć różnicę między zbiorem zaznaczeń a pojedynczym wyborem.

**Źródło:** PDF s. 12, zad. 4–5, D04. **Zależność:** S03-US-001.

- **S03-US-005-KA-01:** trzy przykładowe pozycje są renderowane z tablicy obiektów zawierających nazwę i adres. Oba tryby da się uruchomić osobno, początkowo bez zaznaczenia.
- **S03-US-005-KA-02:** w trybie wielokrotnym kliknięcie A, a następnie B zmienia tło obu pozycji. Ponowne kliknięcie A przywraca jego domyślne tło i zachowuje wyróżnienie B.
- **S03-US-005-KA-03:** w trybie pojedynczym kliknięcie B po A wyróżnia tylko B i przywraca domyślne tło A.
- **S03-US-005-KA-04:** zaznaczenie w obu trybach odbywa się w bieżącym widoku. Kliknięcie pozycji nie otwiera zapisanego adresu ani nowej karty.

### S03-US-006 — Licznik z czterema zmianami

**Opis:** jako uczestnik chcę zmieniać liczbę o 1 lub 2 w obie strony, aby przećwiczyć jedną procedurę reagującą na różne argumenty zdarzenia.

**Źródło:** PDF s. 12, zad. 6–7. **Zależność:** S03-US-001.

- **S03-US-006-KA-01:** po wejściu paragraf pokazuje 0. Widoczne przyciski `+1`, `-1`, `+2` i `-2` są dostępne bez uruchamiania innego widoku.
- **S03-US-006-KA-02:** kliki `+1`, `+2`, `-1`, `-2`, `-2` dają kolejno 1, 3, 2, 0 i -2. Każda zmiana dotyczy aktualnej wartości i od razu pojawia się w paragrafie.
- **S03-US-006-KA-03:** wspólna procedura obsługi czterech przycisków przyjmuje wartość zmiany. Przegląd kodu potwierdza, że obliczenie przyrostu występuje w jednym miejscu.

### S03-US-007 — Galeria poprzedniego i następnego zdjęcia

**Opis:** jako oglądający chcę przewijać zdjęcia przyciskami, aby zobaczyć całą galerię i wiedzieć, kiedy dotarłem do jej granicy.

**Źródło:** PDF s. 12, zad. 8, D05. **Zależność:** S03-US-001.

- **S03-US-007-KA-01:** galeria korzysta z tablicy trzech lokalnych zdjęć demonstracyjnych o udokumentowanym prawie do użycia. Początkowo wyświetla pierwsze zdjęcie.
- **S03-US-007-KA-02:** przyciski „Poprzednie” i „Następne” przechodzą o jedną pozycję w poprawnej kolejności. Po prawidłowym przejściu poprzedni komunikat o granicy znika, jeśli był widoczny.
- **S03-US-007-KA-03:** „Poprzednie” na pierwszym zdjęciu i „Następne” na ostatnim pozostawiają aktualne zdjęcie i pokazują komunikat wskazujący odpowiednio początek lub koniec galerii. Galeria nie zawija kolejności.

### S03-US-008 — Pokazanie i ukrycie komponentu potomnego

**Opis:** jako uczestnik chcę pokazać komponent przyciskiem rodzica i schować go z wnętrza dziecka, aby przećwiczyć komunikację od dziecka do rodzica.

**Źródło:** PDF s. 12, zad. 9–10. **Zależność:** S03-US-001.

- **S03-US-008-KA-01:** początkowo widoczny jest rodzic z przyciskiem. Kliknięcie pokazuje oddzielny komponent potomny z komunikatem oraz przyciskiem ukrycia.
- **S03-US-008-KA-02:** przycisk potomka prosi rodzica o ukrycie za pomocą funkcji przekazanej przez props. Po kliknięciu dziecko znika, rodzic pozostaje widoczny i może ponownie je wyświetlić.

### S03-US-009 — Pytanie i odpowiedź Tak/Nie

**Opis:** jako uczestnik chcę odpowiedzieć w osobnym komponencie, aby przekazać wybraną odpowiedź do widoku nadrzędnego.

**Źródło:** PDF s. 12, zad. 11. **Zależność:** S03-US-001.

- **S03-US-009-KA-01:** początkowo widoczny jest rodzic z przyciskiem. Kliknięcie otwiera oddzielny komponent z pytaniem „Czy chcesz dalej uczyć się biblioteki React?” oraz przyciskami „Tak” i „Nie”. W pytaniu poprawiono literówkę z PDF.
- **S03-US-009-KA-02:** „Tak” zamyka komponent pytania i pokazuje w rodzicu dokładnie „Cieszę się! Idźmy dalej!”.
- **S03-US-009-KA-03:** po ponownym otwarciu „Nie” zamyka komponent pytania i zastępuje poprzedni wynik tekstem „Przykro mi, że się męczysz!”.

### S03-US-010 — Galeria z miniaturami

**Opis:** jako oglądający chcę wybrać zdjęcie po miniaturze, aby od razu zobaczyć większy podgląd i rozpoznać bieżący wybór.

**Źródło:** PDF s. 12, zad. 12, D05. **Zależność:** S03-US-001. Dane zdjęć mogą być wspólne z S03-US-007.

- **S03-US-010-KA-01:** na szerokim ekranie lewa część widoku pokazuje miniatury trzech lokalnych zdjęć, a prawa jest miejscem podglądu. Początkowo żadna miniatura nie jest wyróżniona i nie ma aktywnego zdjęcia.
- **S03-US-010-KA-02:** kliknięcie miniatury zmienia jej tło i pokazuje odpowiadające zdjęcie w oddzielnym komponencie podglądu. Miniatura i zdjęcie mają opisy alternatywne.
- **S03-US-010-KA-03:** zmiana wyboru przywraca domyślne tło poprzedniej miniatury, wyróżnia dokładnie jedną nową i aktualizuje prawy podgląd bez opuszczania widoku.

### S03-US-011 — Sprawdzenie i oddanie sprintu

**Opis techniczny:** dostarczyć powtarzalne kroki uruchomienia i dowody wykonania wszystkich zadań React oraz zachowania podstaw WebStore.

**Źródło:** zad. 1–12 i wspólne zasady ZPI. **Zależność:** S03-US-001–010.

- **S03-US-011-KA-01:** instrukcja repozytorium podaje kroki otwarcia `/lab3`, sprawdzenia typów, uruchomienia klienta i dojścia do każdego zadania. Podaje też źródło i warunki użycia zdjęć dołączonych do repozytorium.
- **S03-US-011-KA-02:** kompilacja klienta i rozwiązania kończy się sukcesem. Pełny zestaw istniejących 123 scenariuszy Lab1/Lab2 przechodzi z bazami testowymi bez pominięć.
- **S03-US-011-KA-03:** programista wykonuje scenariusze UI obejmujące obie listy, dodanie i odrzucenie produktu, dwa tryby wyboru, licznik, granice galerii, pokaz i ukrycie, „Tak” i „Nie” oraz zmianę miniatury. Po akceptacji kodu recenzent niezależnie weryfikuje wymagane zachowania i wpisuje wyniki do raportu.
- **S03-US-011-KA-04:** po pozytywnej recenzji oddanie na uzgodnione `origin/main` jest potwierdzone identyfikatorem commita. W repozytorium znajduje się kod, potrzebne zdjęcia i dokumentacja, bez instalowanych pakietów, wyników kompilacji i plików tymczasowych.

## Pokrycie zadań PDF

| Zadania | Realizujące stories |
| --- | --- |
| 1 — porównanie klas i funkcji | S03-US-002 |
| 2 — style listy i pozycji | S03-US-003 |
| 3 — imię i nazwisko | S03-US-004 |
| 4–5 — wybór wielokrotny i pojedynczy | S03-US-005 |
| 6–7 — licznik i wspólna procedura | S03-US-006 |
| 8 — poprzednie i następne zdjęcie | S03-US-007 |
| 9–10 — pokazanie i ukrycie dziecka | S03-US-008 |
| 11 — pytanie i odpowiedź | S03-US-009 |
| 12 — miniatury i osobny podgląd | S03-US-010 |

Rozdziały przygotowawcze z s. 2–11 są uwzględnione przez D01–D02, S03-US-001–003. Sprawdzenie i oddanie obejmuje S03-US-011.

## Implementacja — K1

K1 przygotowano 2026-11-28 w strefie Europe/Warsaw według zaakceptowanego US1. Wszystkie ćwiczenia są dostępne pod `/lab3` w dotychczasowym WebStore. Widoki używają TypeScript. Dane, wybory i wpisy formularzy istnieją w stanie React po stronie klienta. Po pełnym odświeżeniu ćwiczenie wraca do stanu początkowego. Porównanie wariantów klasowego i funkcyjnego znajduje się w S03-US-002.

| Story | Implementacja | Sprawdzenie programisty |
| --- | --- | --- |
| S03-US-001 | `src/main.jsx` i `src/lab3/LabApp.tsx` otwierają sekcję i pozwalają przejść do ośmiu widoków obejmujących 12 zadań. Powiązane ćwiczenia korzystają z przełączników. `tsconfig.json` obejmuje Lab3. | Bezpośrednie wejście i odświeżenie w Vite i zbudowanym kliencie. Strona główna prowadzi do ćwiczeń. Scenariusze wykonano bez logowania, a przegląd kodu potwierdził brak wywołań API w ćwiczeniach. Kontrola typów przeszła. |
| S03-US-002 | `src/lab3/ProductLists.tsx` zawiera osobne implementacje stanu list i formularzy oraz komponenty pozycji. Oba warianty mają wspólne dane początkowe, reguły walidacji i wygląd. | Każdy wariant zaczął z ukrytymi pozycjami. Po wpisaniu nazwy pokazał DELL i Logitech 2000. Próby duplikatu ID i ceny ujemnej odrzucono z komunikatem i zachowaniem pól. Jawne zero pozwoliło dodać dokładnie jedną pozycję i wyczyściło pola. Po wyczyszczeniu i ponownym wpisaniu nazwy lista wróciła z dodanym produktem. |
| S03-US-003 | `src/lab3/lab.css` nadaje obu listom wspólne style nagłówków, pozycji i formularza, z widocznym fokusem oraz tekstem błędu. | W szerokim widoku i przy szerokości 360 px czytelne były dwa produkty i cztery pola. Szerokość zawartości była równa obszarowi dokumentu po odjęciu paska przewijania. Tab przeniósł fokus z nazwy listy na ID z widoczną obwódką. |
| S03-US-004 | `NameReveal` przechowuje tekst w stanie funkcji i wyświetla go w paragrafie. | Na początku imię i nazwisko było ukryte, a po dwukrotnym kliknięciu widoczny był dokładnie jeden uzgodniony tekst. |
| S03-US-005 | `LinkSelection` pokazuje tablicę trzech pozycji i osobny stan obu trybów. Przyciski zmieniają zaznaczenie i tło. | W trybie wielokrotnym dwa wybory pozostały aktywne jednocześnie, a kolejny klik odznaczył tylko wskazaną pozycję. W pojedynczym drugi wybór zastąpił pierwszy. Adres strony pozostał ten sam. |
| S03-US-006 | `Counter` wywołuje jedną procedurę ze zmianą liczbową dla wszystkich czterech przycisków. | Sekwencja z US1 dała 1, 3, 2, 0 i -2. Odświeżenie tego ćwiczenia przywróciło 0. |
| S03-US-007 | `ArrowGallery` wyświetla tablicę trzech zdjęć po kolei, z komunikatami o krańcach. | Przycisk na początku i na końcu zachował bieżące zdjęcie oraz wyświetlił odpowiedni komunikat. Nawigacja wewnątrz zakresu zmieniła zdjęcie i usunęła poprzedni komunikat. |
| S03-US-008 | `ChildVisibility` pokazuje `ChildMessage` i przekazuje mu funkcję ukrycia. | Dziecko było ukryte na początku. Można je było kolejno pokazać, ukryć własnym przyciskiem i ponownie pokazać. |
| S03-US-009 | `QuestionExercise` odbiera odpowiedź z osobnego komponentu `ReactQuestion`. | „Tak” i „Nie” zamknęły pytanie. Rodzic wyświetlił kolejno „Cieszę się! Idźmy dalej!” i „Przykro mi, że się męczysz!”. |
| S03-US-010 | `ThumbnailGallery` wybiera jedną miniaturę i przekazuje zdjęcie do oddzielnego `PhotoView`. | Na szerokim ekranie potwierdzono trzy miniatury po lewej i podgląd po prawej. Brak początkowego wyboru, po dwóch kolejnych kliknięciach aktywna była tylko ostatnia miniatura. Wszystkie obrazy załadowały się. |
| S03-US-011 | Uzupełniono README o uruchomienie, sprawdzenie typów, nawigację i licencje. | Wykonano sprawdzenia programisty wymienione poniżej. Niezależna recenzja i publikacja pozostają zależne od akceptacji K1. |

### Uruchomienie i sprawdzenia

Instrukcja znajduje się w [README](../../README.md#praca-z-klientem-vite). Vite wystarcza do uruchomienia ćwiczeń bez bazy danych. Serwer ASP.NET Core używa standardowych ustawień WebStore opisanych w README. Przekazanie do Vite i publikacja używają tych samych plików klienta. Źródła i licencje trzech zdjęć są w README, a autor i odnośnik do licencji są też widoczne przy zdjęciu.

Kompilacja solucji wykazała błąd wcześniejszej integracji Vite z ASP.NET Core. .NET odczytywał listę zasobów przed przebudową Vite, która usuwała poprzednie pliki JS i CSS. Zmieniono `WebStore.Web.csproj`, aby zebrać pliki `wwwroot` po przebudowie i uwzględnić je w publikacji. Próba z pozostawionym wcześniej testowym plikiem JS potwierdziła poprawkę. Po zbudowaniu pozostało pięć identycznych zasobów, bez starego pliku.

| Sprawdzenie | Wynik |
| --- | --- |
| `npm --prefix WebStore.Web/ClientApp ci` | Odtworzono zależności z lockfile. |
| `npm --prefix WebStore.Web/ClientApp run typecheck` | Sukces z TypeScript 6.0.3. |
| `dotnet build WebStore.sln --no-restore` | Pełna kompilacja z kontrolą typów i Vite, 0 błędów i ostrzeżeń. |
| `dotnet test WebStore.sln --no-build --no-restore` | **123/123**, 0 pominięć i 0 niepowodzeń. W tym 46 scenariuszy integracyjnych SQL Server LocalDB. |
| `npm --prefix WebStore.Web/ClientApp audit` | 0 znanych podatności. |
| Lokalna publikacja `dotnet publish` i HTTPS | `/`, `/lab3` i kolejne żądanie `/lab3` zwróciły 200 z weryfikacją TLS. Pobrano JS, CSS i trzy zdjęcia. Plik wejściowy odpowiadał zbudowanemu klientowi sprawdzonemu w przeglądarce. Publikację do katalogu tymczasowego usunięto po teście. |
| Przeglądarka, Vite i zbudowany klient | Wykonano scenariusze z tabeli. Sprawdzono także nawigację między stroną główną i Lab3 oraz odświeżenie w Vite. W sprawdzonych przebiegach konsola nie zgłosiła błędów ani ostrzeżeń. [Zrzut galerii](lab3-galeria.jpg) przedstawia wybraną miniaturę i podgląd. |

### Identyfikacja dostawy K1

Bazowy commit `5651b1becf0e856fa63894562ff2aadd090cb147` na `main`. Dostawa obejmuje poniższe **14 plików**. Sumy SHA-256 dotyczą bajtów w katalogu roboczym, z bieżącymi końcami linii. Pliki usunięte względem bazy: brak. Raport, źródłowy PDF i zrzut ekranu należą do metadanych sprintu.

| Plik | Zmiana | SHA-256 |
| --- | --- | --- |
| `README.md` | Zmieniony | `1ecae757f8daebdbdab912539ebe89fd3fb78f76e892e3cbf39e28adcd442a62` |
| `WebStore.Web/ClientApp/package-lock.json` | Zmieniony | `5a9a808daaee3b9d844efc20c84e79c19b87bddfe806b2a88e5df2d15001aca7` |
| `WebStore.Web/ClientApp/package.json` | Zmieniony | `eecf4751e4c98969945720d6ddc01eb721ced3c03b3e66eacf7393b2fa6ff9f2` |
| `WebStore.Web/ClientApp/src/lab3/Galleries.tsx` | Dodany | `c39954a4b3ec431b2660748170596ecea4c7f7c8e22f6d2b7bc753dfe467fe1e` |
| `WebStore.Web/ClientApp/src/lab3/lab.css` | Dodany | `f17dcf620d75246802e1b6bf2756eadc52178dae7447bc67e98a38ce4cd2ede8` |
| `WebStore.Web/ClientApp/src/lab3/LabApp.tsx` | Dodany | `b6af605c09e8fd4e02b0d412fd338c012b185f306d2c1b154648a20bcc45bd6c` |
| `WebStore.Web/ClientApp/src/lab3/photos/giewont.jpg` | Dodany | `c67581b3056f09daa338f3c73d3d01021f8d56faca5d642e003fda0c7fb1f495` |
| `WebStore.Web/ClientApp/src/lab3/photos/morskie-oko.jpg` | Dodany | `935b945b7ac36fccd756ee83cd0646b16a3a32b271861b951555a5de629d9907` |
| `WebStore.Web/ClientApp/src/lab3/photos/przedni-staw.jpg` | Dodany | `c1a4492472dc0b25a21dcd58889f1cbc06ecd3fa654a5d7d4705550d9570144c` |
| `WebStore.Web/ClientApp/src/lab3/ProductLists.tsx` | Dodany | `98337a0db95c0ab4d1e6cd635bfd0274ebd2458539d5849bed35237344257861` |
| `WebStore.Web/ClientApp/src/lab3/StateExercises.tsx` | Dodany | `32c57f7707cdb998a36a943b58073878718cb606f2ef808ba5e45faf5031ffc8` |
| `WebStore.Web/ClientApp/src/main.jsx` | Zmieniony | `09dade5c664cb961c0b956be5948e33c5fa094468840184df5ea3ac4a1947a74` |
| `WebStore.Web/ClientApp/tsconfig.json` | Dodany | `2093a262217f2a4c8aa514a43107d79225a3e28ff2c795806f0c1cb8b9753ef8` |
| `WebStore.Web/WebStore.Web.csproj` | Zmieniony | `8edec3c7e3aae95f154d9709f5ca7add416bb196c4b998b47c706e49b7736fae` |

## Recenzja K1

Recenzję wykonano 2026-11-28 w strefie Europe/Warsaw dla US1 oraz zaakceptowanej wersji K1. Sprawdzono bazowy commit `5651b1becf0e856fa63894562ff2aadd090cb147`, zgodność 14/14 plików i sumy SHA-256 źródłowego PDF.

**Wynik `WYMAGA_POPRAWEK`.** Spełniono 35 z 37 kryteriów. S03-US-002-KA-05 jest niespełnione w obu wariantach listy. Kryterium publikacji oczekuje na poprawę i pozytywną recenzję.

- Powtórzone `dotnet build WebStore.sln --no-restore` sprawdziło TypeScript i zbudowało React oraz .NET. Wynik: 0 błędów i 0 ostrzeżeń.
- `dotnet test WebStore.sln --no-build --no-restore` dało **123/123**, 0 niepowodzeń i pominięć. W pakiecie jest 46 testów integracyjnych na SQL Server LocalDB. Przebieg trwał 31 s.
- Niezależnie wykonano lokalną publikację ASP.NET Core i sprawdzono odpowiedzi HTTPS z normalną walidacją certyfikatu. Odczytano bieżący pakiet JS, CSS i trzy dołączone zdjęcia. API produktów nadal wymagało tokenu (401), a nieistniejąca trasa API zwróciła 404.
- Scenariusze ćwiczeń wykonano z lokalnego Vite bez aktywnego zaplecza na porcie używanym przez jego proxy. Sprawdzono także stronę główną, odświeżenie oraz obie listy przy 360 px. Konsola nie wykazała błędów ani ostrzeżeń. Usunięto tymczasowe podglądy i ich pliki.

### Wyniki kryteriów

| Kryterium | Wynik | Dowód |
| --- | --- | --- |
| S03-US-001-KA-01 | `SPEŁNIONE` | Vite otworzył `/lab3` bezpośrednio. Odświeżenie zachowało wybrane ćwiczenie i przywróciło dane początkowe. ASP.NET Core po lokalnym `dotnet publish` zwrócił 200 dla `/`, `/lab3` i ponownego `/lab3`. Pobrano JS, CSS i trzy zdjęcia z weryfikacją TLS. |
| S03-US-001-KA-02 | `SPEŁNIONE` | Nawigacja po polsku otworzyła osiem widoków. Oba warianty listy i oba tryby linków są dostępne przez przełączniki. Licznik ma cztery przyciski, a dziecko można pokazać i ukryć. |
| S03-US-001-KA-03 | `SPEŁNIONE` | Kod ćwiczeń jest w TSX, a pełny `dotnet build` wykonał `tsc --noEmit` i Vite z wynikiem 0 błędów i ostrzeżeń. |
| S03-US-001-KA-04 | `SPEŁNIONE` | Wszystkie działania wykonano w publicznej sesji Vite przy wyłączonym porcie API używanym przez jego proxy. Kod ćwiczeń korzysta ze stanu i lokalnych zasobów. Odświeżenie licznika przywróciło 0. |
| S03-US-002-KA-01 | `SPEŁNIONE` | Przegląd kodu potwierdził klasową i funkcyjną implementację listy, pozycji i formularza. Klasy używają setState, a funkcje hooka useState. Obie wersje uruchomiono. |
| S03-US-002-KA-02 | `SPEŁNIONE` | W obu listach odczytano ID 1, DELL, Komputery, 4000 oraz ID 2, Logitech 2000, Myszy, 30. Każdy rekord ma własny komponent pozycji. |
| S03-US-002-KA-03 | `SPEŁNIONE` | Obie listy zaczęły z ukrytymi pozycjami. Wpisanie tytułu odsłoniło listę, wyczyszczenie ją ukryło, a ponowne wpisanie przywróciło te same pozycje. |
| S03-US-002-KA-04 | `SPEŁNIONE` | W każdym wariancie poprawne pola i jawna cena 0 dodały dokładnie jeden produkt. Formularz wyczyszczono, a lista zachowała tytuł i rekord po ponownym pokazaniu. |
| S03-US-002-KA-05 | `NIESPEŁNIONE` | Oba warianty odrzuciły powtórzone, niecałkowite i niedodatnie ID, brak nazwy, typu lub ceny, zwykłą cenę ujemną, tekst i przepełnienie. Cenę `-1e-400` przyjęły jako 0 i dopisały produkt. Usterka S03-K1-U01. |
| S03-US-002-KA-06 | `SPEŁNIONE` | Porównanie wskazuje props, stan, aktualizację i renderowanie obu uruchomionych wariantów. Wyjaśnia wybór komponentów funkcyjnych dla kolejnych ćwiczeń. |
| S03-US-003-KA-01 | `SPEŁNIONE` | Ponowne sprawdzenie potwierdziło wspólne style listy, karty, tytułu i formularza. Etykiety i wartości widoczne w obu wariantach. |
| S03-US-003-KA-02 | `SPEŁNIONE` | Przy 360 px w obu wariantach dwie karty mieszczą się w obszarze dokumentu, są ułożone pionowo, a cztery pola są dostępne. Zmierzona szerokość przewijania nie przekracza szerokości obszaru widocznego po odjęciu paska przewijania. |
| S03-US-003-KA-03 | `SPEŁNIONE` | Pola mają polskie etykiety, Tab przenosi fokus do ID, a CSS definiuje widoczny obrys. Błędne ID pokazuje polski komunikat tekstowy w obu wariantach. |
| S03-US-004-KA-01 | `SPEŁNIONE` | Funkcyjny komponent pokazuje paragraf i przycisk. Paragraf zaczyna od pustej wartości. |
| S03-US-004-KA-02 | `SPEŁNIONE` | Dwa kliknięcia pozostawiły w paragrafie dokładnie jeden tekst „Konrad Buczkowski”. |
| S03-US-005-KA-01 | `SPEŁNIONE` | Kod zawiera tablicę trzech obiektów z nazwami i adresami. W obu trybach wszystkie trzy pozycje zaczynały bez zaznaczenia. |
| S03-US-005-KA-02 | `SPEŁNIONE` | Kliknięcie React i MDN zaznaczyło obie pozycje. Ponowne kliknięcie React odznaczyło tylko tę pozycję. CSS zmienia tło według zaznaczenia. |
| S03-US-005-KA-03 | `SPEŁNIONE` | W trybie pojedynczym kliknięcie MDN po React pozostawiło zaznaczone tylko MDN. |
| S03-US-005-KA-04 | `SPEŁNIONE` | Adres widoku pozostał ten sam. Zaznaczanie jest obsługiwane przyciskami bez otwierania adresów. |
| S03-US-006-KA-01 | `SPEŁNIONE` | Początkowy paragraf miał wartość 0 oraz dostępne cztery przyciski. |
| S03-US-006-KA-02 | `SPEŁNIONE` | Sekwencja US1 zwróciła kolejno 1, 3, 2, 0 i -2. |
| S03-US-006-KA-03 | `SPEŁNIONE` | Kod używa jednej procedury `change(amount)` dla wszystkich przycisków i oblicza zmianę względem bieżącej wartości. |
| S03-US-007-KA-01 | `SPEŁNIONE` | Tablica wskazuje trzy lokalne zdjęcia. Pierwszy widok pokazuje Morskie Oko. README i podpisy podają źródła, autorów i licencje. |
| S03-US-007-KA-02 | `SPEŁNIONE` | Przejście z Morskiego Oka do Przedniego Stawu Polskiego oraz cofnięcie z Giewontu zmieniało obraz o jedną pozycję i usuwało komunikat o granicy. |
| S03-US-007-KA-03 | `SPEŁNIONE` | Poprzednie na pierwszym i Następne na ostatnim zachowały zdjęcie, pokazując odrębne komunikaty krańcowe. |
| S03-US-008-KA-01 | `SPEŁNIONE` | Na starcie przycisk rodzica był widoczny, a osobne dziecko ukryte. Kliknięcie ujawniło komunikat dziecka i przycisk ukrycia. |
| S03-US-008-KA-02 | `SPEŁNIONE` | Potomek wywołał przekazane przez props `onHide`. Po ukryciu rodzic zachował przycisk i mógł pokazać dziecko ponownie. |
| S03-US-009-KA-01 | `SPEŁNIONE` | Pytanie było ukryte na starcie. Kliknięcie w rodzicu pokazało osobny komponent z tekstem i przyciskami Tak oraz Nie. |
| S03-US-009-KA-02 | `SPEŁNIONE` | Kliknięcie Tak schowało pytanie i pokazało w rodzicu „Cieszę się! Idźmy dalej!”. |
| S03-US-009-KA-03 | `SPEŁNIONE` | Kliknięcie Nie po ponownym pokazaniu pytania schowało je i zastąpiło poprzedni wynik tekstem „Przykro mi, że się męczysz!”. |
| S03-US-010-KA-01 | `SPEŁNIONE` | Desktopowy widok miał trzy miniatury po lewej i obszar podglądu po prawej. Żadna miniatura nie była zaznaczona, a obszar nie zawierał obrazu. |
| S03-US-010-KA-02 | `SPEŁNIONE` | Pierwszy wybór ujawnił odpowiadające zdjęcie w osobnym `PhotoView`. Atrybuty opisów alternatywnych były obecne. Zaznaczenie uruchamia osobny styl tła. |
| S03-US-010-KA-03 | `SPEŁNIONE` | Po zmianie wyboru z Morskiego Oka na Giewont pozostało jedno zaznaczenie. Podgląd zmienił się, a wszystkie obrazki wczytały się z lokalnych adresów. |
| S03-US-011-KA-01 | `SPEŁNIONE` | README opisuje Vite, sprawdzanie typów, drogę z WebStore do `/lab3` i wybór ćwiczenia. Tabela wskazuje źródło, autora, licencję i wersję wszystkich trzech zdjęć. |
| S03-US-011-KA-02 | `SPEŁNIONE` | Pełna kompilacja z kontrolą typów i klientem przeszła bez ostrzeżeń i błędów. Wszystkie 123 testy Lab1/Lab2, w tym 46 integracyjnych na SQL Server LocalDB, przeszły bez pominięć. |
| S03-US-011-KA-03 | `SPEŁNIONE` | Po akceptacji recenzent samodzielnie powtórzył przebiegi w przeglądarce, kompilację i regresję, z dodatkową kontrolą pól formularza. Wynik każdego kryterium zapisano tutaj. |
| S03-US-011-KA-04 | `NIEZWERYFIKOWANE` | Oddanie na `origin/main` wymaga pozytywnej recenzji. Otwarta usterka walidacji blokuje publikację K1. |

### Usterka przekazana programiście

**S03-K1-U01 — bardzo mała ujemna cena zostaje zapisana jako 0.** Dotyczy S03-US-002-KA-05 i wspólnej walidacji w `WebStore.Web/ClientApp/src/lab3/ProductLists.tsx`.

1. Wejdź w `/lab3`, otwórz „Lista produktów” i wybierz wariant klasowy lub funkcyjny.
2. Nadaj liście nazwę. W formularzu podaj unikalne dodatnie ID (np. `7`), nazwę produktu, typ i cenę `-1e-400`.
3. Kliknij „Dodaj produkt”.

**Oczekiwane zachowanie.** Ujemna cena powoduje komunikat i zostawia produkt poza listą. Wpisane dane pozostają w formularzu do poprawy.

**Rzeczywiste zachowanie.** W obu wariantach produkt pojawił się na liście z ceną `0`, a formularz się wyczyścił. Konwersja `Number('-1e-400')` zaokrągla wartość do ujemnego zera, które jest skończone i przechodzi sprawdzenie `price < 0`.

Poprawka ma zachować możliwość wpisania jawnego zera i odróżniać ujemne wartości, które parser zaokrągla do zera. Powtórne sprawdzenie powinno objąć ten przypadek w obu wariantach, zachowanie danych po odrzuceniu oraz akceptację jawnego zera i poprawnych cen dziesiętnych.

## Implementacja — K2

K2 przygotowano 2026-11-28 w strefie Europe/Warsaw na podstawie zaakceptowanego US1 i uwagi z recenzji K1. Poprawka S03-K1-U01 obejmuje kryterium S03-US-002-KA-05 i zachowuje akceptację jawnego zera z S03-US-002-KA-04.

Wspólna walidacja w `ProductLists.tsx` sprawdza znak i cyfry mantysy w zapisie ceny. Dzięki temu wartość matematycznie ujemna nie przechodzi po zaokrągleniu przez `Number` do ujemnego zera. Cyfry wykładnika nie przesądzają o tym, czy cena ma wartość zero. Oba warianty używają tej samej reguły, zwracają dotychczasowy komunikat przy błędzie i zachowują wszystkie pola do poprawienia. Dopuszczalne są jawne zero i poprawne ceny dziesiętne z kropką lub przecinkiem.

### Sprawdzenia programisty K2

| Sprawdzenie | Wynik |
| --- | --- |
| `dotnet build WebStore.sln --no-restore` | Sukces z kontrolą typów TypeScript i budową Vite. 0 błędów i 0 ostrzeżeń. |
| `dotnet test WebStore.sln --no-build --no-restore` | **123/123** testów regresji Lab1 i Lab2, w tym 46 scenariuszy SQL Server LocalDB. 0 niepowodzeń i pominięć. |
| Wersja zbudowana w Vite, odrzucenia | Po 9 prób w każdym wariancie. Przykłady to `-1e-400`, `-0,1e-399`, `-.000001E-400`, `-5e-324`, `-0,01`, `-2`, tekst `abc`, przepełnienie `1e309` i brak ceny. Każda próba pokazała komunikat, zachowała cztery pola i nie zmieniła liczby produktów. |
| Wersja zbudowana w Vite, poprawne ceny | Po 7 prób w każdym wariancie. Cena `0`, `-0e-400`, `-0,000E+12`, `12,50`, `12.5`, `1e-4` i `5e-324` pozwoliły dodać po jednym produkcie z oczekiwaną ceną i wyczyściły formularz. |

Sprawdzenia formularzy wykonano w przeglądarce na `/lab3` po zbudowaniu K2. Podgląd i jego pliki tymczasowe uprzątnięto. Sposób uruchomienia podaje [README](../../README.md#praca-z-klientem-vite).

### Identyfikacja dostawy K2

Bazowy commit `5651b1becf0e856fa63894562ff2aadd090cb147` na `main`. Poniższy manifest obejmuje **14 plików dostawy** względem bazy. Jedyną zmianą względem K1 jest `WebStore.Web/ClientApp/src/lab3/ProductLists.tsx`. Brak usuniętych plików. Sumy SHA-256 dotyczą bieżących bajtów plików. Raport, źródłowy PDF i wcześniejszy zrzut galerii są dokumentacją sprintu.

| Plik | Zmiana | SHA-256 |
| --- | --- | --- |
| `README.md` | Zmieniony | `1ecae757f8daebdbdab912539ebe89fd3fb78f76e892e3cbf39e28adcd442a62` |
| `WebStore.Web/ClientApp/package-lock.json` | Zmieniony | `5a9a808daaee3b9d844efc20c84e79c19b87bddfe806b2a88e5df2d15001aca7` |
| `WebStore.Web/ClientApp/package.json` | Zmieniony | `eecf4751e4c98969945720d6ddc01eb721ced3c03b3e66eacf7393b2fa6ff9f2` |
| `WebStore.Web/ClientApp/src/lab3/Galleries.tsx` | Dodany | `c39954a4b3ec431b2660748170596ecea4c7f7c8e22f6d2b7bc753dfe467fe1e` |
| `WebStore.Web/ClientApp/src/lab3/lab.css` | Dodany | `f17dcf620d75246802e1b6bf2756eadc52178dae7447bc67e98a38ce4cd2ede8` |
| `WebStore.Web/ClientApp/src/lab3/LabApp.tsx` | Dodany | `b6af605c09e8fd4e02b0d412fd338c012b185f306d2c1b154648a20bcc45bd6c` |
| `WebStore.Web/ClientApp/src/lab3/photos/giewont.jpg` | Dodany | `c67581b3056f09daa338f3c73d3d01021f8d56faca5d642e003fda0c7fb1f495` |
| `WebStore.Web/ClientApp/src/lab3/photos/morskie-oko.jpg` | Dodany | `935b945b7ac36fccd756ee83cd0646b16a3a32b271861b951555a5de629d9907` |
| `WebStore.Web/ClientApp/src/lab3/photos/przedni-staw.jpg` | Dodany | `c1a4492472dc0b25a21dcd58889f1cbc06ecd3fa654a5d7d4705550d9570144c` |
| `WebStore.Web/ClientApp/src/lab3/ProductLists.tsx` | Dodany | `a2d197bf33a439c71836009d81e75ebabc95de36157dc25cebfef0e1521ec7c3` |
| `WebStore.Web/ClientApp/src/lab3/StateExercises.tsx` | Dodany | `32c57f7707cdb998a36a943b58073878718cb606f2ef808ba5e45faf5031ffc8` |
| `WebStore.Web/ClientApp/src/main.jsx` | Zmieniony | `09dade5c664cb961c0b956be5948e33c5fa094468840184df5ea3ac4a1947a74` |
| `WebStore.Web/ClientApp/tsconfig.json` | Dodany | `2093a262217f2a4c8aa514a43107d79225a3e28ff2c795806f0c1cb8b9753ef8` |
| `WebStore.Web/WebStore.Web.csproj` | Zmieniony | `8edec3c7e3aae95f154d9709f5ca7add416bb196c4b998b47c706e49b7736fae` |

## Recenzja K2

Ponowną recenzję przeprowadzono 2026-11-28 w strefie Europe/Warsaw dla US1 i zaakceptowanej K2. Potwierdzono zgodność 14 plików z manifestem K2, podstawę `5651b1becf0e856fa63894562ff2aadd090cb147` oraz SHA-256 PDF. Od K1 zmienił się tylko `WebStore.Web/ClientApp/src/lab3/ProductLists.tsx`.

**Wynik `ZGODNE`.** Potwierdzono wszystkie 37 kryteriów, w tym oddanie na `origin/main`. Usterkę S03-K1-U01 zamknięto.

- Na Windows, z .NET SDK 10 i Node.js 22, `dotnet build WebStore.sln --no-restore` wykonało kontrolę TypeScript i kompilację klienta Vite oraz .NET. Wynik: 0 błędów i 0 ostrzeżeń.
- `dotnet test WebStore.sln --no-build --no-restore` zakończyło się wynikiem **123/123**, w tym 46 testów integracyjnych na SQL Server LocalDB. Nie było niepowodzeń ani pominięć. Raportowany czas testów wyniósł 15 s.
- W publicznym podglądzie Vite wykonano 36 prób obu formularzy oraz scenariusze pozostałych ćwiczeń. Port zaplecza używany przez proxy Vite był wyłączony. Konsola przeglądarki nie zgłosiła błędów ani ostrzeżeń.
- Tymczasowa publikacja lokalna ASP.NET Core potwierdziła sekcję `/lab3` i pięć bieżących zasobów klienta przez HTTPS. Chronione API produktów zwróciło 401, a nieistniejąca trasa API 404. Podglądy i tymczasowe pliki recenzji usunięto.

### Wyniki kryteriów

| Kryterium | Wynik | Dowód |
| --- | --- | --- |
| S03-US-001-KA-01 | `SPEŁNIONE` | Vite otworzył `/lab3` bezpośrednio. Powrót przez stronę główną i odnośnik „Ćwiczenia Lab3” otworzył listę produktów. Odświeżenie zachowało ćwiczenie i przywróciło dane początkowe. ASP.NET Core obsłużył `/`, `/lab3` i kolejne żądanie `/lab3` kodem 200. Pobrano bieżący JS, CSS i trzy zdjęcia przez HTTPS. |
| S03-US-001-KA-02 | `SPEŁNIONE` | Nawigacja po polsku otworzyła osiem widoków. Oba warianty listy i oba tryby linków są dostępne przez przełączniki. Licznik ma cztery przyciski, a dziecko można pokazać i ukryć. |
| S03-US-001-KA-03 | `SPEŁNIONE` | Kod ćwiczeń jest w TSX, a pełny `dotnet build` wykonał `tsc --noEmit` i Vite z wynikiem 0 błędów i ostrzeżeń. |
| S03-US-001-KA-04 | `SPEŁNIONE` | Wszystkie działania wykonano w publicznej sesji Vite przy wyłączonym porcie API używanym przez jego proxy. Kod ćwiczeń korzysta ze stanu i lokalnych zasobów. Odświeżenie licznika przywróciło 0. |
| S03-US-002-KA-01 | `SPEŁNIONE` | Przegląd kodu potwierdził klasową i funkcyjną implementację listy, pozycji i formularza. Klasy używają setState, a funkcje hooka useState. Obie wersje uruchomiono. |
| S03-US-002-KA-02 | `SPEŁNIONE` | W obu listach odczytano ID 1, DELL, Komputery, 4000 oraz ID 2, Logitech 2000, Myszy, 30. Każdy rekord ma własny komponent pozycji. |
| S03-US-002-KA-03 | `SPEŁNIONE` | Obie listy zaczęły z ukrytymi pozycjami. Wpisanie tytułu odsłoniło listę, wyczyszczenie ją ukryło, a ponowne wpisanie przywróciło te same pozycje. |
| S03-US-002-KA-04 | `SPEŁNIONE` | Każdy wariant dodał po jednym produkcie dla cen `0`, `-0,000E+12`, `12,50`, `12.5`, `1e-4` i `5e-324`. Formularz wyczyścił cztery pola po każdym dodaniu. Ponowne pokazanie listy zachowało wszystkie sześć dodanych rekordów. |
| S03-US-002-KA-05 | `SPEŁNIONE` | Każdy wariant odrzucił 12 zestawów danych. Próby obejmowały duplikat ID, ID ułamkowe i 0, brak nazwy lub typu, brak ceny, tekst, przepełnienie `1e999` oraz ujemne ceny `-0,01`, `-5e-324`, `-1e-400` i `-0,1E-399`. Komunikat wskazał przyczynę, liczba pozycji się nie zmieniła, a wszystkie wpisane wartości pozostały w formularzu. |
| S03-US-002-KA-06 | `SPEŁNIONE` | Porównanie wskazuje props, stan, aktualizację i renderowanie obu uruchomionych wariantów. Wyjaśnia wybór komponentów funkcyjnych dla kolejnych ćwiczeń. |
| S03-US-003-KA-01 | `SPEŁNIONE` | Ponowne sprawdzenie potwierdziło wspólne style listy, karty, tytułu i formularza. Etykiety i wartości widoczne w obu wariantach. |
| S03-US-003-KA-02 | `SPEŁNIONE` | W recenzji K1 przy 360 px obie listy i formularze mieściły się bez poziomego przewijania. W K2 porównanie kodu potwierdziło zgodność CSS i struktury widoków z K1. Na szerokim ekranie ponownie potwierdzono widoczność kart i pól obu list. |
| S03-US-003-KA-03 | `SPEŁNIONE` | Oba warianty mają polskie etykiety i komunikaty tekstowe. Tab przeniósł fokus z nazwy listy do pola ID w każdym wariancie. Niezmieniony CSS zapewnia obrys fokusu. |
| S03-US-004-KA-01 | `SPEŁNIONE` | Funkcyjny komponent pokazuje paragraf i przycisk. Paragraf zaczyna od pustej wartości. |
| S03-US-004-KA-02 | `SPEŁNIONE` | Dwa kliknięcia pozostawiły w paragrafie dokładnie jeden tekst „Konrad Buczkowski”. |
| S03-US-005-KA-01 | `SPEŁNIONE` | Kod zawiera tablicę trzech obiektów z nazwami i adresami. W obu trybach wszystkie trzy pozycje zaczynały bez zaznaczenia. |
| S03-US-005-KA-02 | `SPEŁNIONE` | Kliknięcie React i MDN zaznaczyło obie pozycje. Ponowne kliknięcie React odznaczyło tylko tę pozycję. CSS zmienia tło według zaznaczenia. |
| S03-US-005-KA-03 | `SPEŁNIONE` | W trybie pojedynczym kliknięcie MDN po React pozostawiło zaznaczone tylko MDN. |
| S03-US-005-KA-04 | `SPEŁNIONE` | Adres widoku pozostał ten sam. Zaznaczanie jest obsługiwane przyciskami bez otwierania adresów. |
| S03-US-006-KA-01 | `SPEŁNIONE` | Początkowy paragraf miał wartość 0 oraz dostępne cztery przyciski. |
| S03-US-006-KA-02 | `SPEŁNIONE` | Sekwencja US1 zwróciła kolejno 1, 3, 2, 0 i -2. |
| S03-US-006-KA-03 | `SPEŁNIONE` | Kod używa jednej procedury `change(amount)` dla wszystkich przycisków i oblicza zmianę względem bieżącej wartości. |
| S03-US-007-KA-01 | `SPEŁNIONE` | Tablica wskazuje trzy lokalne zdjęcia. Pierwszy widok pokazuje Morskie Oko. README i podpisy podają źródła, autorów i licencje. |
| S03-US-007-KA-02 | `SPEŁNIONE` | Przejście z Morskiego Oka do Przedniego Stawu Polskiego oraz cofnięcie z Giewontu zmieniało obraz o jedną pozycję i usuwało komunikat o granicy. |
| S03-US-007-KA-03 | `SPEŁNIONE` | Poprzednie na pierwszym i Następne na ostatnim zachowały zdjęcie, pokazując odrębne komunikaty krańcowe. |
| S03-US-008-KA-01 | `SPEŁNIONE` | Na starcie przycisk rodzica był widoczny, a osobne dziecko ukryte. Kliknięcie ujawniło komunikat dziecka i przycisk ukrycia. |
| S03-US-008-KA-02 | `SPEŁNIONE` | Potomek wywołał przekazane przez props `onHide`. Po ukryciu rodzic zachował przycisk i mógł pokazać dziecko ponownie. |
| S03-US-009-KA-01 | `SPEŁNIONE` | Pytanie było ukryte na starcie. Kliknięcie w rodzicu pokazało osobny komponent z tekstem i przyciskami Tak oraz Nie. |
| S03-US-009-KA-02 | `SPEŁNIONE` | Kliknięcie Tak schowało pytanie i pokazało w rodzicu „Cieszę się! Idźmy dalej!”. |
| S03-US-009-KA-03 | `SPEŁNIONE` | Kliknięcie Nie po ponownym pokazaniu pytania schowało je i zastąpiło poprzedni wynik tekstem „Przykro mi, że się męczysz!”. |
| S03-US-010-KA-01 | `SPEŁNIONE` | Desktopowy widok miał trzy miniatury po lewej i obszar podglądu po prawej. Żadna miniatura nie była zaznaczona, a obszar nie zawierał obrazu. |
| S03-US-010-KA-02 | `SPEŁNIONE` | Pierwszy wybór ujawnił odpowiadające zdjęcie w osobnym `PhotoView`. Atrybuty opisów alternatywnych były obecne. Zaznaczenie uruchamia osobny styl tła. |
| S03-US-010-KA-03 | `SPEŁNIONE` | Po zmianie wyboru z Morskiego Oka na Giewont pozostało jedno zaznaczenie. Podgląd zmienił się, a wszystkie obrazki wczytały się z lokalnych adresów. |
| S03-US-011-KA-01 | `SPEŁNIONE` | README opisuje Vite, sprawdzanie typów, drogę z WebStore do `/lab3` i wybór ćwiczenia. Tabela wskazuje źródło, autora, licencję i wersję wszystkich trzech zdjęć. |
| S03-US-011-KA-02 | `SPEŁNIONE` | Pełna kompilacja z kontrolą typów i klientem przeszła bez ostrzeżeń i błędów. Wszystkie 123 testy Lab1/Lab2, w tym 46 integracyjnych na SQL Server LocalDB, przeszły bez pominięć. |
| S03-US-011-KA-03 | `SPEŁNIONE` | Po akceptacji K2 recenzent samodzielnie powtórzył ćwiczenia w przeglądarce, 36 prób w obu formularzach, kompilację, regresję i lokalne uruchomienie ASP.NET Core. Wynik każdego kryterium zapisano w tabeli. |
| S03-US-011-KA-04 | `SPEŁNIONE` | GitHub potwierdził na `refs/heads/main` commit `8ce0ef22fb04c11c5ecdbe68b1e81fdaa7fcdedf`. Sprawdzono 17 plików dostawy, w tym 14 plików z manifestu K2, trzy zdjęcia w kodzie klienta, raport, zrzut i PDF. W dostawie nie ma zainstalowanych pakietów, wyników kompilacji ani plików tymczasowych. |

### Wynik ponownego sprawdzenia usterki

**S03-K1-U01 — zamknięta.** K2 wykrywa znak ujemny i niezerową mantysę przed oceną ceny w typie `number`. Oba formularze odrzucają także `-1e-400` i `-0,1E-399`, które po konwersji miałyby wartość `-0`. Jawne zero, w tym `-0,000E+12`, pozostaje dozwolone. W obu wariantach potwierdzono zachowanie danych po błędzie oraz czyszczenie pól po udanym dodaniu.

## Stan przekazania

Sprint-03 został zakończony. Zaakceptowaną dostawę K2 opublikowano na `origin/main` w repozytorium [Buczu0/zpi](https://github.com/Buczu0/zpi/commit/8ce0ef22fb04c11c5ecdbe68b1e81fdaa7fcdedf).
