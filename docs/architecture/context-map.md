# Mapa Kontekstów (Context Map) i Granica ACL – `library`

Dokument opisuje strategiczny podział systemu bibliotecznego **`library`** na konteksty ograniczone (*Bounded Contexts*), ich klasyfikację, dobór mikroarchitektury, relacje na mapie kontekstów oraz granicę warstwy antykorozyjnej (ACL) na tle aktualnego stanu kodu (`library.Loans.*`, `library.Catalog.*`, `library.Readers.*`).

---

## 1. Klasyfikacja poddomen i dobór mikroarchitektury

| Kontekst (Bounded Context) | Klasyfikacja | Główne agregaty (kod / model docelowy) | Uzasadnienie biznesowe | Mikroarchitektura wewnątrz modułu |
| :--- | :--- | :--- | :--- | :--- |
| **`Loans`** (*Wypożyczenia*) | **Core** | `Loan` (z `LoanPeriod`, `LoanId`, `ReaderId`, `BookCopyId` oraz maszyną stanów `ILoanState`) | Stanowi główny proces biznesowy biblioteki – egzekwuje reguły wydania, przedłużania (limit przedłużeń, blokada przy rezerwacji), oznaczania przetrzymania, zwrotu i zagubienia. | **Rich Domain Model + Clean Architecture** – złożone reguły cyklu życia agregatu `Loan` oraz przejścia stanów wymagają bogatego modelu domenowego odizolowanego od infrastruktury i testowanego jednostkowo. |
| **`Catalog`** (*Katalog*) | **Supporting** | `CatalogItem` / `BookCopy` *(docelowo; projekt `library.Catalog.Domain` jest na razie w fazie początkowej)* | Zapewnia ewidencję pozycji i egzemplarzy potrzebną do obsługi wypożyczeń, ale nie buduje unikalnej przewagi konkurencyjnej ani niestandardowej logiki decyzyjnej biblioteki. | **Transaction Script / Active Record** (z prostym modelem pod odczyty) – kluczowa jest sprawna obsługa danych katalogowych i zapytań bez nadmiarowej złożoności domenowej. |
| **`Readers`** (*Czytelnicy i rozliczenia*) | **Supporting** | `Reader` / `Fine` *(docelowo; projekt `library.Readers.Domain` jest na razie w fazie początkowej)* | Wspiera obsługę kont czytelników oraz rozliczeń/kar po opóźnionym zwrocie wypożyczenia, opierając się na standardowych regułach rozliczeniowych. | **Transaction Script + lekki model reguł/integracji** – większość operacji ma charakter administracyjno-rozliczeniowy i opiera się na prostych procedurach oraz integracji z płatnościami. |

---

## 2. Karta Bounded Context Canvas (Kontekst Rdzeniowy: `Loans`)

| Sekcja | Opis dla kontekstu `Loans` |
| :--- | :--- |
| **Nazwa i cel** | **`Loans`** – zarządzanie cyklem życia wypożyczenia egzemplarza książki (`Loan`): od utworzenia, przez przedłużenia i kontrolę terminu zwrotu, po zwrot lub zgłoszenie zagubienia. |
| **Klasyfikacja strategiczna** | **Core** (poddomena główna). |
| **Słownik (Ubiquitous Language)** | 1. **Wypożyczenie (`Loan`)** – agregat zarządzający stanem i okresem wypożyczenia egzemplarza.<br>2. **Okres wypożyczenia (`LoanPeriod`)** – niemutowalny Value Object z `StartDate` i `DueDate` (maksymalnie 90 dni, `DueDate` późniejsze niż `StartDate`).<br>3. **Przedłużenie (`Extend`)** – operacja przesuwająca `DueDate` o wskazaną liczbę dni przy zachowaniu limitu przedłużeń i braku oczekującej rezerwacji.<br>4. **Przetrzymanie (`Overdue`)** – stan wypożyczenia po przekroczeniu `DueDate` (`MarkAsOverdue`).<br>5. **Zwrot / Zagubienie (`Return`, `ReportLost`)** – zakończenie wypożyczenia (`Returned` lub `Lost`), blokujące dalsze modyfikacje stanu.<br>6. **Silnie typowane ID** – `LoanId`, `ReaderId`, `BookCopyId`. |
| **Reguły biznesowe (Niezmienniki)** | - Przeterminowanego wypożyczenia (`Overdue`) nie można przedłużyć (`OverdueLoanCannotBeExtendedException`).<br>- Przedłużenie jest odrzucane, gdy występuje oczekująca rezerwacja lub przekroczono limit przedłużeń (`LoanExtensionNotAllowedException`).<br>- Zakończone wypożyczenie (`Returned` / `Lost`) jest zamknięte na kolejne modyfikacje i zwroty (`LoanAlreadyClosedException`).<br>- Okres `LoanPeriod` musi mieć `DueDate` późniejsze niż `StartDate` oraz długość nieprzekraczającą 90 dni. |
| **Komendy i zapytania przychodzące** | Komendy: utworzenie wypożyczenia, `Extend`, `MarkAsOverdue`, `Return`, `ReportLost` (w warstwie aplikacji `ILoanService` / `LoanService`: tworzenie, przedłużanie i zwrot wypożyczenia).<br>Zapytania: pobieranie wypożyczenia po ID oraz listy wypożyczeń. |
| **Zdarzenia wychodzące** | `LoanIssued`, `LoanExtended` (oraz docelowo zdarzenia dla przetrzymania, zwrotu i zagubienia). |
| **Zależności** | - Odwołania do `ReaderId` oraz `BookCopyId` przez identyfikatory wartościowe, bez bezpośredniego sprzężenia domenowego z innymi kontekstami.<br>- Trwałość w `library.Loans.Infrastructure` (`LoansDbContext`, `EfLoanRepository`). |

---

## 3. Diagram Context Map

```mermaid
flowchart LR
    Catalog["Catalog [U]"]
    Loans["Loans [U/D]"]
    Readers["Readers [D]"]
    PaymentGateway["Zewnętrzna Bramka Płatności [U]"]
    NotificationService["Zewnętrzny System Powiadomień [U]"]

    Catalog -->|"Customer-Supplier"| Loans
    Loans -->|"Open Host Service + Published Language"| Readers
    Loans <-->|"Shared Kernel (Money, Currency)"| Readers
    PaymentGateway -->|"Anti-Corruption Layer (ACL)"| Readers
    Loans -->|"Conformist"| NotificationService
    Catalog -.->|"Separate Ways"| Readers
```

### Tabela uzasadnień relacji

| Relacja | Kto dyktuje model | Wybrany wzorzec | Uzasadnienie wyboru | Główne ryzyko |
| :--- | :--- | :--- | :--- | :--- |
| **`Catalog [U] → Loans [D]`** | Upstream (`Catalog`), z uwzględnieniem potrzeb `Loans` | **Customer-Supplier** | Konteksty funkcjonują w ramach jednego systemu `library`; `Loans` potrzebuje spójnej informacji o identyfikatorach i dostępności egzemplarzy. | Zmiany w modelu lub kontraktach `Catalog` mogą wymuszać dostosowania w `Loans`. |
| **`Loans [U] → Readers [D]`** | Upstream (`Loans`) | **Open Host Service + Published Language** | `Loans` emituje zdarzenia domenowe (np. `LoanIssued`, `LoanExtended`), które mogą być konsumowane przez inne moduły bez znajomości jego wewnętrznego stanu. | Brak jawnego wersjonowania schematu zdarzeń może utrudnić ewolucję kontraktów. |
| **`Loans ↔ Readers`** | Wspólnie uzgodniony model prymitywów | **Shared Kernel** | Ujednolicona obsługa wartości pieniężnych (`Money`, `Currency`) przy rozliczaniu kar i opłat. | Dopisanie encji lub agregatów do wspólnego jądra stworzyłoby ukryte sprzężenie między modułami. |
| **`PaymentGateway [U] → Readers [D]`** | Upstream (`PaymentGateway`) | **Anti-Corruption Layer (ACL)** | Zewnętrzny operator płatności narzuca własny format kwot, statusów i kodów błędów, które nie powinny przenikać do modelu `Readers`. | Dodatkowy nakład pracy na utrzymanie translatora i adaptera przy zmianach API dostawcy. |
| **`Loans [D] → NotificationService [U]`** | Upstream (`NotificationService`) | **Conformist** | Powiadomienia to poddomena generyczna; dopasowanie do prostego kontraktu dostawcy jest tańsze niż budowanie własnego modelu komunikacji. | Uzależnienie adaptera od formatu wiadomości zewnętrznego dostawcy. |
| **`Catalog ↔ Readers`** | Brak integracji | **Separate Ways** | Katalog i obsługa kont/rozliczeń czytelników nie wymagają bezpośredniego powiązania w tym obszarze. | Brak istotnego ryzyka – celowe unikanie zbędnych zależności utrzymuje prostotę granic. |

* **Zawartość `Shared Kernel`:** wyłącznie małe, niemutowalne typy wartości (`Money` oraz `Currency`); brak encji (`Loan`, `Reader`), agregatów oraz zależności od `DbContext`.

---

## 4. Specyfikacja Anti-Corruption Layer (ACL)

Wybrana granica: **Zewnętrzna Bramka Płatności [U] → Kontekst `Readers` [D]**.

### Diagram przepływu (z obsługą ścieżki błędu)

```mermaid
sequenceDiagram
    participant App as Serwis Aplikacyjny (Readers)
    participant Port as IPaymentGatewayPort (Port)
    participant Trans as PaymentGatewayTranslator (Translator)
    participant Adapter as PaymentGatewayHttpAdapter (Adapter)
    participant Ext as Zewnętrzna Bramka Płatności

    App->>Port: ChargeAsync(ReaderId, Money, PaymentToken, Ct)
    Port->>Trans: MapToGatewayRequest(ReaderId, Money, PaymentToken)
    Trans-->>Port: GatewayChargeRequestDto (kwota w jednostkach cząstkowych, waluta)
    Port->>Adapter: ExecuteChargeAsync(GatewayChargeRequestDto, Ct)
    Adapter->>Ext: Wywołanie API bramki płatności

    alt Płatność zatwierdzona
        Ext-->>Adapter: Odpowiedź sukcesu + identyfikator transakcji
        Adapter-->>Trans: GatewayChargeResponseDto
        Trans-->>Port: PaymentResult (potwierdzenie płatności)
        Port-->>App: PaymentResult
    else Błąd po stronie bramki (np. odrzucenie płatności / kod błędu)
        Ext-->>Adapter: Błąd / kod błędu operatora
        Adapter-->>Trans: GatewayErrorDto
        Trans-->>Port: PaymentRejectedException (wyjątek domenowy)
        Port-->>App: Rzut PaymentRejectedException
    end
```

### Szkic portu domenowego w C# (`library.Readers.Application.Ports`)

```csharp
namespace library.Readers.Application.Ports;

public interface IPaymentGatewayPort
{
    Task<PaymentResult> ChargeAsync(
        Guid readerId,
        decimal amount,
        string currency,
        string paymentToken,
        CancellationToken cancellationToken = default);
}

public sealed record PaymentResult(
    bool IsSucceeded,
    string TransactionReference,
    string? FailureReason = null);
```

### Tabela mapowania pojęć i błędów (Obcy model → Model `library`)

| Element obcego modelu (Bramka płatności) | Typ / Format obcy | Odpowiednik w modelu `library` | Sposób mapowania w Translatorze |
| :--- | :--- | :--- | :--- |
| Kwota w jednostkach cząstkowych + kod waluty | `long` (np. `2500`) + `string` (`"PLN"`) | **`Money`** (niemutowalny Value Object) | Przeliczenie na wartość dziesiętną (np. `25.00m`) i utworzenie obiektu `Money` w docelowym kontekście. |
| Kod / status odrzucenia płatności bramki | `string` (np. `"DECLINED"` / kod błędu) | **`PaymentRejectedException`** | Mapowanie technicznego statusu/kodu bramki na wyjątek domenowy w języku systemu. |
| Status potwierdzonej transakcji | `string` / identyfikator transakcji | **`PaymentResult`** | Mapowanie poprawnej odpowiedzi bramki na znormalizowany obiekt wyniku operacji. |
