namespace Library.Infrastructure

open Library.Domain.Types
open Library.Applications.UseCases

module BookRepository =
    // Adapter for a database
    let createSqlBookRepository (connectionString: string) : BookRepository =
        let getBook (bookId: BookId) = async {
            // Simulate database fetch
            let (BookId id) = bookId
            return if id = 1 then Some { Id = BookId 1; Title = BookTitle "The Hobbit"; IsBorrowed = false }
                   else None
        }
    
        let updateBook (book: Book) = async {
            // Simulate database update
            printfn "Updating book %A in database" book
        }
    
        { GetBook = getBook; UpdateBook = updateBook }


