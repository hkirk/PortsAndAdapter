module GiraffeApp.Handlers

open System
open GiraffeApp.Content
open Microsoft.AspNetCore.Http
open Giraffe
open Library.Services.BookService


type Endpoint = HttpFunc -> HttpContext -> HttpFuncResult

let indexHandler (name: string) =
    let greetings = sprintf "Hello %s, from Giraffe!" name
    let model = { Text = greetings }
    let view = Views.index model
    htmlView view

let todo: Endpoint =
        fun next ctx ->
            ServerErrors.NOT_IMPLEMENTED "" next ctx
            
let time2 =
    fun next ctx ->
        text (DateTime.Now.ToString ()) next ctx
            
let borrowBookHandler =
    fun next ctx ->
        task {
            let! response = borrowBookHandler
            return! text $"{response}" next ctx    
        }