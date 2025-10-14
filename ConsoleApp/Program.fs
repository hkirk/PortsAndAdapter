open Library.Services.BookService

// For more information see https://aka.ms/fsharp-console-apps
printfn "Hello from F#"

async {
    let! response = borrowBookHandler
    printfn $"{response}"    
} |> Async.RunSynchronously