namespace Library.Services

open System
open Library.Domain.Types
open Library.Applications.UseCases.BorrowBook
open Library.Infrastructure.BookRepository
open Library.Infrastructure.ExternalBookApi

type Message = { Message: string }
type Error = { Error: string }
type Where = { Location: string list }

type Response =
    | Message of Message
    | Error of Error
    | AvailableAt of Where

module BookService =
    let borrowBookHandler = async {
        let command = {
              UserId = UserId 1
              BookId = BookId 1
              DueDate = DueDate (DateTime.Now.AddDays(14.0))
           }
    
        let repository = createSqlBookRepository "connection-string"
        let! result = borrowBook repository command
    
        match result with
        | Success -> return Message { Message = "Book borrowed successfully" }
        | Failure BookAlreadyBorrowed ->
            // Call external API to check availability
            let! availability = checkExternalAvailability command.BookId
            match availability with
            | Some externalAvailability ->
                return AvailableAt {
                          Location = externalAvailability.AvailableAt } 
            | None ->
                return Error { Error = "Book already borrowed and not available elsewhere" }
        | Failure error ->
            let message =
                match error with
                | BookNotFound -> "Book not found"
                | BookAlreadyBorrowed -> "Book already borrowed"
                | UserNotAllowedToBorrow -> "User not allowed to borrow"

            return Error { Error = message } 
    }