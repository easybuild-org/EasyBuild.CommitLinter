module CommitLinter.Main

open System.Reflection
open EasyBuild.Cli
open CommitLinter.Commands.Lint

let private lint =
    args {
        let! config =
            CliOption.create "--config" Value.file
            |> CliOption.withShort 'c'
            |> CliOption.withHelp "Path to the configuration file"
            |> CliOption.optional

        and! commitFile =
            Argument.create "<COMMIT-FILE>" Value.file
            |> Argument.withHelp "Path to the commit message file"
            |> Argument.required

        return
            {
                CommitFile = commitFile
                Config = config
            }
    }
    |> Command.create "lint"
    |> Command.withHelp "Lint your commit message"
    |> Command.asDefault
    |> Command.hidden

let private version =
    typeof<LintSettings>.Assembly
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
        .InformationalVersion

let private cli =
    Cli.create "commit-linter"
    |> Cli.withHelp
        "Lint your commit message based on EasyBuild.CommitLinter conventions

Learn more at https://github.com/easybuild-org/EasyBuild.CommitLinter"
    |> Cli.withVersion version
    |> Cli.withCommands [ lint ]

[<EntryPoint>]
let main argv =
    cli |> Cli.run argv (fun () settings -> run settings)
