namespace Library.Domain.Types

type BookId = BookId of int
type UserId = UserId of int
type BookTitle = BookTitle of string
type DueDate = DueDate of System.DateTime

type Book =
    { Id: BookId
      Title: BookTitle
      IsBorrowed: bool }

type BorrowBookCommand =
    { UserId: UserId
      BookId: BookId
      DueDate: DueDate }

type BorrowBookError =
    | BookNotFound
    | BookAlreadyBorrowed
    | UserNotAllowedToBorrow

type BorrowBookResult =
    | Success
    | Failure of BorrowBookError
    
type ExternalAvailability =
    { BookId: BookId
      AvailableAt: string list }
