# Konstytucja projektu – `library`

## Źródła prawdy w repozytorium
- `docs/architecture/aggregates-and-invariants.md` oraz `docs/architecture/stateDiagram-*.md` – agregaty, stany i niezmienniki.
- `docs/architecture/context-map.md` – podział na konteksty (`Loans`, `Catalog`, `Readers`), relacje oraz granica ACL.
- `docs/architecture/fitness-functions.md` – reguły architektoniczne (`FF-01`..`FF-07`) oraz polityka wersjonowania.
- `docs/contracts/openapi-loans.yaml` – kontrakt HTTP dla operacji wypożyczeń (`/api/v1/loans/*`).

## Zakazy bezwzględne (zgodność z `FF-01`..`FF-05`)
1. Nie dodawaj zależności do `Microsoft.EntityFrameworkCore`, `Microsoft.AspNetCore`, `System.Net.Http` ani warstw `Application`/`Infrastructure`/`Presentation` w projektach `library.*.Domain`.
2. Nie twórz publicznych mutowalnych setterów (`set`) na agregatach (`Loan`), stanach (`ILoanState`), Value Objects (`LoanPeriod`) i identyfikatorach (`LoanId`, `ReaderId`, `BookCopyId`).
3. Nie odwołuj się bezpośrednio między różnymi kontekstami (`Loans`, `Catalog`, `Readers`) w kodzie ani nie twórz kluczy obcych / `JOIN` między ich bazami/schematami.
4. Obce modele DTO i adaptery integracyjne trzymaj odizolowane wewnątrz warstwy infrastruktury/ACL, bez wyciekania do domeny.
5. Zmiany w kontraktach `/api/v1/` muszą zachowywać kompatybilność wsteczną.

## Clean Architecture
- Domain zawiera logikę domenową i nie zależy od pozostałych warstw.
- Application zależy od Domain i zawiera przypadki użycia oraz ich interfejsy.
- Infrastructure implementuje zależności zdefiniowane przez Application, np. dostęp do bazy danych i integracje zewnętrzne.
- Presentation obsługuje komunikację HTTP i przekazuje operacje do Application.
- Zależności między warstwami muszą respektować kierunek zależności Clean Architecture.

## CQRS
- Operacje zapisujące dane implementuj jako Commands.
- Operacje odczytujące dane implementuj jako Queries.
- Commands korzystają z ICommand<TResponse> i ICommandHandler<TCommand, TResponse>.
- Queries korzystają z IQuery<TResponse> i IQueryHandler<TQuery, TResponse>.
- Obsługa Commands pobiera agregaty z włączonym śledzeniem zmian (tracking).
- Obsługa Queries używa AsNoTracking() i zwraca DTO.
- Zmiany stanu agregatu wykonuj przez jego metody domenowe, a nie przez bezpośrednią modyfikację właściwości.

## ACL
- Elementy ACL umieszczaj w Infrastructure/Acl.
- Adaptery, translatory i fasady ACL muszą być klasami internal, a nie publicznymi.
- Obce modele DTO nie mogą wyciekać poza warstwę ACL.
- Interfejsy portów (I*Port) umieszczaj w Application/Ports.

## Testy jednostkowe
- Stosuj strukturę `Arrange – Act – Assert` (AAA) oraz czytelne nazwy `Metoda_GdyWarunek_PowinnaRezultat`.
- W testach domeny i translatora ACL testuj prawdziwe obiekty bez użycia bibliotek mockujących (`Moq`). ZAKAZ pisania testów tautologicznych (testujących skonfigurowanego mocka).
- Każdy test powinien weryfikować konkretny przypadek lub zachowanie.
- Testy powinny być niezależne od siebie i nie wymagać rzeczywistej bazy danych ani zewnętrznych usług.
- Testy Translatora muszą weryfikować poprawność mapowania danych między modelem zewnętrznym a modelem wewnętrznym.


## Przepływ pracy i weryfikacja
- Najpierw przygotuj krótki plan zmian (`plan.md`: zmieniane pliki, kolejność prac, ryzyka, dowód działania).
- Pracuj zgodnie z protokołem Plan -> Red -> Green:
  1. **Plan** - określ zakres i kolejność zmian.
  2. **Red** – napisz test i upewnij się, że nie przechodzi z powodu brakującej funkcjonalności.
  3. **Green** – wprowadź minimalną implementację, aby test przechodził.
  4. **Weryfikacja** - sprawdź, czy nie naruszono reguł `CleanArchitectureGuardTests` (`NetArchTest.Rules`).
- Po każdej zmianie w kodzie uruchom budowanie i testy (`dotnet build`, `dotnet test`) i nie osłabiaj istniejących testów przy naprawie błędów.
