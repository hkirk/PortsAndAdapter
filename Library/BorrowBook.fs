namespace Library.Applications.UseCases

open Library.Domain.Types
open Library.Domain.Book

// Port: Interface for the repository
type BookRepository = {
      GetBook: BookId -> Async<Book option>
      UpdateBook: Book -> Async<unit>
    }

module BorrowBook =
    let borrowBook (repository: BookRepository) (command: BorrowBookCommand) : Async<BorrowBookResult> =
        async {
            let! bookOption = repository.GetBook command.BookId
            match bookOption with
            | None -> return Failure BookNotFound
            | Some book ->
                match borrow book with
                | Ok updatedBook ->
                    do! repository.UpdateBook updatedBook
                    return Success
                | Error BookAlreadyBorrowed -> return Failure BookAlreadyBorrowed
                | Error _ -> return Failure UserNotAllowedToBorrow
        }
        
