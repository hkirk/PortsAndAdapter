namespace Library.Infrastructure

open System.Net.Http
open System.Text.Json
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


module ExternalBookApi =
    let checkExternalAvailability (bookId: BookId) : Async<ExternalAvailability option> = async {
        let (BookId id) = bookId
        use client = new HttpClient()
        let! response = client.GetAsync($"https://api.example.com/books/{id}/availability") |> Async.AwaitTask
        if response.IsSuccessStatusCode then
            let! content = response.Content.ReadAsStringAsync() |> Async.AwaitTask
            let availability =
                try
                    let doc = JsonDocument.Parse(content)
                    let locations = doc.RootElement.GetProperty("locations").EnumerateArray() |> Seq.map (fun x -> x.GetString()) |> Seq.toList
                    Some { BookId = BookId id; AvailableAt = locations }
                with _ -> None
            return availability
        else
            return None
    }    

