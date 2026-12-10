module CommitLinter.ConfigLoader

open EasyBuild.CommitParser.Types
open System.IO
open Thoth.Json.System.Text.Json

let tryLoadConfig (configPath: string option) : Result<CommitParserConfig, string> =
    match configPath with
    | Some configFile ->
        let configFile = FileInfo(Path.GetFullPath configFile)

        if not configFile.Exists then
            Error $"Configuration file '%s{configFile.FullName}' does not exist."
        else
            let configContent = File.ReadAllText(configFile.FullName)

            Decode.fromString CommitParserConfig.decoder configContent
            |> Result.mapError (fun error -> $"Failed to parse configuration file:\n\n%s{error}")

    | None -> Ok CommitParserConfig.Default
