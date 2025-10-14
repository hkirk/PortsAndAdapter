namespace Library.Domain

open Library.Domain.Types

module Book =
    let borrow (book: Book) : Result<Book, BorrowBookError> =
        if book.IsBorrowed then
            Error BookAlreadyBorrowed
        else
            Ok { book with IsBorrowed = true }