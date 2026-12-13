# Konstytucja projektu – `library`

## Źródła prawdy w repozytorium
- `docs/architecture/aggregates-and-invariants.md` oraz `docs/architecture/stateDiagram-*.md` – agregaty, stany i niezmienniki.
- `docs/architecture/context-map.md` – podział na konteksty (`Loans`, `Catalog`, `Readers`), relacje oraz granica ACL.
- `docs/architecture/fitness-functions.md` – reguły architektoniczne (`FF-01`..`FF-07`) oraz polityka wersjonowania.
- `docs/contracts/openapi-payments.yaml` – kontrakt HTTP dla operacji płatniczych (`/api/v1/payments/*`).

## Zakazy bezwzględne (zgodność z `FF-01`..`FF-05`)
1. Nie dodawaj zależności do `Microsoft.EntityFrameworkCore`, `Microsoft.AspNetCore`, `System.Net.Http` ani warstw `Application`/`Infrastructure`/`Presentation` w projektach `library.*.Domain`.
2. Nie twórz publicznych mutowalnych setterów (`set`) na agregatach (`Loan`), stanach (`ILoanState`), Value Objects (`LoanPeriod`) i identyfikatorach (`LoanId`, `ReaderId`, `BookCopyId`).
3. Nie odwołuj się bezpośrednio między różnymi kontekstami (`Loans`, `Catalog`, `Readers`) w kodzie ani nie twórz kluczy obcych / `JOIN` między ich bazami/schematami.
4. Obce modele DTO i adaptery integracyjne trzymaj odizolowane wewnątrz warstwy infrastruktury/ACL, bez wyciekania do domeny.
5. Zmiany w kontraktach `/api/v1/` muszą zachowywać kompatybilność wsteczną.

## Przepływ pracy i weryfikacja
- Najpierw przygotuj krótki plan zmian (`plan.md`: zmieniane pliki, kolejność prac, ryzyka, dowód działania).
- Po każdej zmianie w kodzie uruchom budowanie i testy (`dotnet build`, `dotnet test`) i nie osłabiaj istniejących testów przy naprawie błędów.
