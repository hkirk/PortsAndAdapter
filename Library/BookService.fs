namespace Library.Services

open System
open Library.Domain.Types
open Library.Applications.UseCases.BorrowBook
open Library.Infrastructure.BookRepository

type Message = { Message: string }
type Error = { Error: string }

type Response =
    | Message of Message
    | Error of Error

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
        | Failure error ->
            let message =
                match error with
                | BookNotFound -> "Book not found"
                | BookAlreadyBorrowed -> "Book already borrowed"
                | UserNotAllowedToBorrow -> "User not allowed to borrow"
            return Error { Error = message } 
    }