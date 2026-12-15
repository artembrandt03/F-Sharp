open System

let sayHello person =
    printfn "Hello %s from my F# program!" person

let isValid person = 
    // [Claude Code explaining] This line ended with a bare `|>`, so it didn't
    //   compile. The lesson finishes it with `|> not`: a valid name is one
    //   that is NOT null or whitespace.
    String.IsNullOrWhiteSpace person |> not

let isAllowed person = 
    person <> "Eve"

[<EntryPoint>]
let main argv =
    argv 
    |> Array.filter isValid 
    |> Array.filter isAllowed
    |> Array.iter sayHello
    printfn "Nice to meet you."
    0
