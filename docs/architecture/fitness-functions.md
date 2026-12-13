# Architektoniczne funkcje przystosowania (Fitness Functions) – `library`

Dokument definiuje automatyczne strażniki architektury (Fitness Functions) dla systemu **`library`** (`library.Loans.*`, `library.Catalog.*`, `library.Readers.*`), chroniące granice warstw, agregaty domenowe, warstwę ACL, niezależność kontekstów oraz kontrakt sieciowy.

---

## 1. Strażnicy statyczni warstw, domeny i izolacji (`FF-01` .. `FF-05`)

| ID | Nazwa strażnika | Zakres (Warstwa / Przestrzeń nazw) | Reguła weryfikowalna (Predykat techniczny) | Jaki błąd AI / programisty zatrzymuje? | Narzędzie weryfikacji |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **FF-01** | Czystość technologiczna warstwy Domain | `library.*.Domain` (w tym `library.Loans.Domain`, docelowo `library.Catalog.Domain` i `library.Readers.Domain`) | Żaden typ w przestrzeni nazw `library.*.Domain` nie posiada zależności do `library.*.Application`, `library.*.Infrastructure`, `library.*.Presentation`, `Microsoft.EntityFrameworkCore`, `Microsoft.AspNetCore`, `System.Net.Http` ani brokerów wiadomości. | Dodanie atrybutów ORM (np. `[Table]`, `[Column]`), `DbContext` lub klas infrastrukturalnych bezpośrednio do modelu domenowego. | `NetArchTest.Rules` (testy xUnit w CI oraz lokalnie przez `dotnet test`). |
| **FF-02** | Enkapsulacja niezmienników w agregatach i Value Objects | `library.Loans.Domain.Entities` (`Loan`), `library.Loans.Domain.States` (`ILoanState`), `library.Loans.Domain.ValueObjects` (`LoanPeriod`), `library.Loans.Domain.Identifiers` (`LoanId`, `ReaderId`, `BookCopyId`) | Żadna właściwość w agregacie `Loan`, klasach stanów (`ActiveLoanState`, `ExtendedLoanState`, `OverdueLoanState`, `ReturnedLoanState`, `LostLoanState`), obiektach wartości (`LoanPeriod`) ani identyfikatorach nie wystawia publicznego mutowalnego settera (`set`). Chroni to niezmienniki: zakaz przedłużania wypożyczenia w stanie `Overdue`, blokadę przy oczekującej rezerwacji lub przekroczonym limicie przedłużeń, blokadę zmian po `Returned`/`Lost` oraz poprawność `LoanPeriod` (`DueDate > StartDate`, max 90 dni). | Nadpisanie `loan.Status` lub `Period` z zewnątrz z pominięciem metod domenowych (`Extend`, `MarkAsOverdue`, `Return`, `ReportLost`) i wyjątków `DomainException`. | Refleksja / `NetArchTest.Rules` w testach architektury uruchamianych przy każdym PR. |
| **FF-03** | Izolacja warstwy Application i hermetyzacja CQRS / serwisów | `library.*.Application` (w tym `library.Loans.Application`) | Projekt `library.*.Application` nie referuje `library.*.Infrastructure` ani `library.*.Presentation`; klasy typu `*CommandHandler` lub `*QueryHandler` (jeśli występują) są `internal sealed` (lub niepubliczne), a logika użycia opiera się na interfejsach (`ILoanRepository`, `ILoanService`) i typach domenowych/DTO. | Wstrzyknięcie konkretnej klasy repozytorium EF Core (`EfLoanRepository`) lub zależności HTTP/ASP.NET bezpośrednio do warstwy aplikacji. | `NetArchTest.Rules` oraz przegląd zależności projektów w solucji `library.sln`. |
| **FF-04** | Szczelność granicy Anti-Corruption Layer (ACL) | `library.Readers.Application.Ports` oraz `library.Readers.Infrastructure.Acl` | Typy obcego kontraktu integracyjnego (`*Dto`, `*Request`, `*Response` bramki płatności) oraz klasy adaptera/translatora w `*.Infrastructure.Acl` są `internal` i nie występują w sygnaturach interfejsów portów (`IPaymentGatewayPort`) ani w `*.Domain`. | Wyciek obcych struktur danych lub kodów błędów zewnętrznej bramki płatności do domeny `Readers` lub warstwy aplikacji. | `NetArchTest.Rules` (weryfikacja widoczności typów i zależności między `Domain`/`Application` a `Infrastructure.Acl`). |
| **FF-05** | Izolacja pomiędzy kontekstami w kodzie i bazie danych | `library.Loans.*`, `library.Catalog.*`, `library.Readers.*` | Żaden projekt należący do jednego kontekstu (np. `library.Loans.*`) nie odwołuje się do przestrzeni nazw innego kontekstu (`library.Catalog.*`, `library.Readers.*`) poza jawnie uzgodnionym `Shared Kernel` (`Money`, `Currency`), a bazy/schematy danych nie zawierają kluczy obcych (`FOREIGN KEY`) ani złączeń `JOIN` łączących tabele różnych kontekstów. | Dodanie bezpośredniej referencji między kontekstami w kodzie lub powiązanie tabel różnych kontekstów kluczem obcym / `JOIN` w bazie danych. | `NetArchTest.Rules` + kontrola schematu bazy danych / migracji w potoku CI. |

---

## 2. Dynamiczne i kontraktowe funkcje przystosowania (`FF-06` .. `FF-07`)

| ID | Nazwa strażnika i typ | Warunek weryfikowalny i próg akceptacji (SLO) | Kiedy się uruchamia i co robi przy naruszeniu? |
| :--- | :--- | :--- | :--- |
| **FF-06** | Zgodność kontraktowa HTTP z OpenAPI 3.1 (*Atomowa + Dynamiczna + Wyzwalana*) | 100% żądań i odpowiedzi endpointów `/api/v1/loans/*` (kody statusu HTTP, wymagane pola JSON, ograniczenia typów i format odpowiedzi błędów `application/problem+json`) jest zgodnych ze specyfikacją w `docs/contracts/openapi-loans.yaml`. | Uruchamiana w CI podczas testów integracyjnych/kontraktowych (`WebApplicationFactory` / walidacja schematu). Naruszenie przerywa pipeline i blokuje publikację artefaktu/obrazu. |
| **FF-07** | Wydajność, niezawodność i idempotentność na granicy sieci (*Holistyczna + Dynamiczna + Ciągła*) | Dla synchronicznych wywołań `POST /api/v1/loans` oraz `POST /api/v1/loans/{loanId}/extensions`: czas odpowiedzi `p95 < 400 ms`, odsetek błędów `HTTP 5xx < 0,5%` w oknie 5-minutowym oraz `0` zduplikowanych wypożyczeń lub przedłużeń przy ponowieniu żądania z tym samym nagłówkiem `Idempotency-Key`. | Weryfikowana w testach integracyjnych/obciążeniowych oraz monitorowana w czasie działania systemu (metryki/telemetria). Przekroczenie progu wyzwala alert i bezpiecznik (`Circuit Breaker`). |

---

## 3. Diagram rozmieszczenia strażników (`FF-01` .. `FF-06`)

```mermaid
flowchart TB
    subgraph ConsumerContext["Kontekst konsumenta (Readers / Catalog)"]
        ConsApp["*.Application\n(Porty wyjściowe)\nFF-03: brak Infra/Presentation"]
        ConsAcl["*.Infrastructure.Acl / Klient HTTP\nFF-04: obce DTO internal, brak wycieku do Domain/App"]
        ConsDb["Baza / schemat konsumenta\nFF-05: brak FK i JOIN z bazą Loans"]
    end

    Contract["Kontrakt OpenAPI 3.1\ndocs/contracts/openapi-loans.yaml\n(/api/v1/loans/*)"]

    subgraph LoansContext["Kontekst dawcy: Loans (library.Loans.*)"]
        LoansApi["library.Loans.Presentation\nEndpointy /api/v1/loans/* + ProblemDetails\nFF-06: 100% zgodności z OpenAPI 3.1"]
        LoansApp["library.Loans.Application\n(ILoanService, LoanService)\nFF-03: brak zależności od Infrastructure/Presentation"]
        LoansDomain["library.Loans.Domain\n(Loan, LoanPeriod, ILoanState)\nFF-01: brak EF Core/HTTP\nFF-02: brak public set, ochrona niezmienników"]
        LoansDb["library.Loans.Infrastructure (LoansDbContext)\nFF-05: pełna izolacja schematu bazy"]
    end

    ConsAcl --> ConsApp
    ConsAcl -.->|"FF-05: brak bezpośrednich referencji\nw kodzie między kontekstami"| LoansDomain
    ConsAcl -->|"Wywołanie HTTP zgodne z kontraktem"| Contract
    Contract --> LoansApi
    LoansApi --> LoansApp
    LoansApp --> LoansDomain
    LoansDb --> LoansDomain
```

---

## 4. Polityka wersjonowania i kompatybilności kontraktu OpenAPI

* **Strategia wersjonowania:** stosujemy wersjonowanie wersji głównej w ścieżce URI (`/api/v1/loans/...`).
* **Zasada kompatybilności wstecznej w `v1`:** w ramach `/api/v1/` dopuszczalne są wyłącznie zmiany bezpieczne wstecznie (dodanie opcjonalnego pola z wartością domyślną w żądaniu, dodanie nowego pola w odpowiedzi, dodanie nowego endpointu).
* **Zakaz Breaking Changes in-place:** zmiana nazwy lub typu istniejącego pola, usunięcie pola z odpowiedzi lub dodanie nowego wymaganego pola bez wartości domyślnej jest zabronione w `/api/v1/` i wymaga ścieżki *Expand–Contract* oraz nowej wersji `/api/v2/`.
* **Reguły `Tolerant Reader` dla konsumenta (`Readers` / `Catalog`):**
  * konsument ignoruje nieznane pola dodane w odpowiedzi JSON,
  * konsument używa własnych, minimalnych struktur DTO obejmujących wyłącznie potrzebne pola,
  * wartości statusów (`LoanStatus`) są mapowane z bezpieczną gałęzią domyślną na wypadek pojawienia się nowej wartości.
