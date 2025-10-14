namespace Library.Services

open System
open Library.Domain.Types
open Library.Applications.UseCases.BorrowBook
open Library.Infrastructure.BookRepository
open Library.Infrastructure.ExternalBookApi


module BookService =
    type Message = { Message: string }
    type Error = { Error: string }
    type Where = { Location: string list }

    type Response =
        | Message of Message
        | Error of Error
        | AvailableAt of Where
    let parseBorrowBookRequest = async { // ASync because of BindJsonAsync
        // TODO could take input - we add this later
        let command = {
              UserId = UserId 1
              BookId = BookId 1
              DueDate = DueDate (DateTime.Now.AddDays(14))
        }
        return command
    }

    let createRepository () = createSqlBookRepository "connection-string"
    let executeBorrowBook repository command =
        borrowBook repository command

    let handleSuccess  = Message { Message = "Book borrowed successfully" }
    let handleBookNotFound  = Error { Error = "Book not found" } 
    let handleUserNotAllowedToBorrow = Error { Error = "User not allowed to borrow" }
    let checkAndHandleExternalAvailability (bookId: BookId) = async {
        let! availability = checkExternalAvailability bookId
        match availability with
        | Some externalAvailability ->
            return AvailableAt { Location = externalAvailability.AvailableAt }
        | None ->
            return Error { Error = "Book already borrowed and not available elsewhere" }
    }

    let borrowBookHandler = async {
        let! command = parseBorrowBookRequest
        let repository = createRepository ()
        let! result = borrowBook repository command

        match result with
        | Success -> return handleSuccess
        | Failure BookNotFound -> return handleBookNotFound
        | Failure BookAlreadyBorrowed ->
            return! checkAndHandleExternalAvailability command.BookId
        | Failure UserNotAllowedToBorrow -> return handleUserNotAllowedToBorrow
    }