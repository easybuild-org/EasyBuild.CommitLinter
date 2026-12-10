module CommitLinter.Commands.Lint

open System.IO
open CommitLinter
open CommitLinter.ConfigLoader
open EasyBuild.CommitParser

type LintSettings =
    {
        CommitFile: string
        Config: string option
    }

let run (settings: LintSettings) =
    let commitFile = FileInfo(Path.GetFullPath settings.CommitFile)

    if not commitFile.Exists then
        Log.error $"File '%s{commitFile.FullName}' does not exist."
        1
    else
        let commitMessage = File.ReadAllText(commitFile.FullName)

        match tryLoadConfig settings.Config with
        | Error error ->
            Log.error error
            1
        | Ok config ->
            match Parser.tryValidateCommitMessage config commitMessage with
            | Ok _ ->
                Log.success "Commit message is valid."
                0
            | Error error ->
                Log.error error
                1
