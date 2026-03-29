# Wypożyczalnia sprzętu

## Instrukcja uruchomienia

1. Otworzyć projekt za pomocą pliku sln w IDE.
2. Uruchomić projekt.

## Enumy

`CameraSensorSize` jest enumem a nie np. parą liczb, bo możliwe wymiary są ustandaryzowane tak, że jest tylko kilka możliwych opcji i one wszystkie mają swoje ogólnie przyjęte nazwy.

Reszta enumów jest uzasadniona naturalnie przez to, że reprezentują wielkości, które mają z góry określoną listę możliwości.

## Modele

`Hardware` i `User` są klasami abstrakcyjnymi, bo nigdy nie chcemy stworzyć obiektów tych klas bezpośrednio. W przypadku `Hardware` zawsze będziemy chcieli stworzyć obiekt bardziej specyficznego typu, opisujący np. laptopa, rzutnik lub kamerę. W przypadku `User` to zawsze będzie albo pracownik, albo student.

Zachowanie wspólne dla wszystkich typów sprzętu jest zaimplementowane w klasie `Hardware`. W klasach odpowiadających bardziej szczegółowym typom sprzętu zaimplementowane są specyficzne dla nich funkcjonalności. Przykładem są property `ShutterCount` i `LensMount` w klasie `Camera`, które nie miałyby sensu dla innych rodzajów sprzętu.

Podobnie klasa `User` implementuje zachowanie wspólne dla wszystkich użytkowników. Klasy `Student` i `Employee` uzupełniają to zachowanie o informację o limicie równoczesnych wypożyczeń, który jest dla każdej z nich różny.

## Serwisy

`UserService` pośredniczy w dostępie do bazy danych użytkowników.

`RentalService` umożliwia dodawanie i zwracanie sprzętu, jak i odczytanie stanu bazy danych wypożyczeń.

`HardwareService` pośredniczy w dostępie do bazy danych sprzętu.

## Loose Coupling

`HardwareService` nic nie wie o poszczególnych typach sprzętu. Te szczegóły są obsłużone przez klasy pochodne `Hardware`.

`UserService` i `RentalService` nic nie wiedzą o poszczególnych typach użytkowników. `RentalService` mimo to potrafi poprawnie wykryć limit wypożyczeń użytkowników, który jest różny dla różnych typów użytkowników. Różnica jest obsłużona w klasach pochodnych `User`.

## Podział odpowiedzialności klas

Klasy zdefiniowane w pliku `Hardware.cs` implementują funkcjonalność związaną wyłącznie ze sprzętem; w `User.cs` -- wyłącznie z użytkownikami. Klasy z `Hardware.cs` nie wiedzą nic o klasach z `User.cs` i vice versa, dzięki czemu można te klasy modyfikować niezależnie od siebie.

Klasa `Rental` reprezentuje wypożyczenie sprzętu. Zależy ona od klas `User` i `Hardware`, więc naturalnie było ją wydzielić.

## Podział plików

Projekt podzielony jest na 4 główne foldery:

1. `Enums` - enumy.
2. `Exceptions` - wyjątki.
3. `Models` - modele.
4. `Services` - serwisy.

Podział ten odpowiada z grubsza poziomowi abstrakcji, do którego należy kod z poszczególnych folderów. Na najwyższym poziomie mamy `Services`, później `Models`, później `Enums` i `Exceptions`. Kod z wyższego poziomu abstrakcji z założenia może używać klas z niższych poziomów abstrakcji, ale nie powinno to się dziać w przeciwnym kierunku.

Oprócz tego w top-levelu jest plik `Program.cs`, który zgodnie z założeniami zadania implementuje scenariusz demonstracyjny, który miał się pojawić w metodzie `Main`. Tutaj metoda `Main` nie jest explicite widoczna w kodzie, ale kod tej metody wzięty jest z tego pliku.
