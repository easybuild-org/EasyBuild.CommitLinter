module CommitLinter.Log

open System
open System.IO
open Scriptorium

let private colorsEnabled (isRedirected: bool) =
    not isRedirected
    && isNull (Environment.GetEnvironmentVariable "NO_COLOR")
    && Environment.GetEnvironmentVariable "TERM" <> "dumb"

let private write
    (writer: TextWriter)
    (isRedirected: bool)
    (style: string -> string)
    (label: string)
    (message: string)
    =
    let label =
        if colorsEnabled isRedirected then
            style label
        else
            label

    writer.WriteLine $"%s{label} %s{message}"

let success message =
    write Console.Out Console.IsOutputRedirected Ink.green "Success:" message

let error message =
    write Console.Error Console.IsErrorRedirected Ink.red "Error:" message
