
### PlantUML diagram (class)  and not the best suited

```
@startuml BorrowBookArchitecture

' --- Layers ---
rectangle "Service Layer" as service {
  class BorrowBookHttpHandler {
    + borrowBookHandler()
  }
}

rectangle "Application Layer" as application {
  class BorrowBookUseCase {
    + Execute(command: BorrowBookCommand)
  }

  interface IBookRepository {
    + GetBook(bookId: BookId)
    + UpdateBook(book: Book)
  }
}

rectangle "Domain Layer" as domain {
  class Book {
    + Id: BookId
    + Title: BookTitle
    + IsBorrowed: bool
  }

  class BorrowBookCommand {
    + UserId: UserId
    + BookId: BookId
    + DueDate: DueDate
  }

  enum BorrowBookError {
    BookNotFound
    BookAlreadyBorrowed
    UserNotAllowedToBorrow
  }
}

rectangle "Infrastructure Layer" as infrastructure {
  class SqlBookRepository {
    + GetBook(bookId: BookId)
    + UpdateBook(book: Book)
  }

  class ExternalBookApi {
    + CheckExternalAvailability(bookId: BookId)
  }
}

' --- Dependencies ---
application ..|> IBookRepository : "depends on port"
infrastructure .|> IBookRepository : "implements port"

service --> application : "calls use case"
application --> domain : "uses domain logic"
infrastructure --> domain : "uses domain types"

@enduml

```