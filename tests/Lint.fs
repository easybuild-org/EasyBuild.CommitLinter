module Tests.Lint

open CommitLinter.Commands
open CommitLinter.Commands.Lint
open Workspace
open Tests.Setup
open Faqt

[<Test>]
let ``Lint.run should return 1 when the commit file does not exist`` () =
    Lint.run
        {
            CommitFile = "this-file-does-not-exist"
            Config = None
        }
    |> _.Should().Be(1)
    |> ignore

[<Test>]
let ``Lint.run should return 1 when the config file does not exist`` () =
    Lint.run
        {
            CommitFile = Workspace.fixtures.``shortCommitOnly.txt``
            Config = Some "this-file-does-not-exist"
        }
    |> _.Should().Be(1)
    |> ignore

[<Test>]
let ``Lint.run should return 1 when the config file is invalid`` () =
    Lint.run
        {
            CommitFile = Workspace.fixtures.``shortCommitOnly.txt``
            Config = Some Workspace.fixtures.``invalid-custom-config.json``
        }
    |> _.Should().Be(1)
    |> ignore

[<Test>]
let ``Lint.run use the provided config file`` () =
    Lint.run
        {
            CommitFile = Workspace.fixtures.``custom-type.txt``
            Config = Some Workspace.fixtures.``custom-config.json``
        }
    |> _.Should().Be(0)
    |> ignore

[<Test>]
let ``Lint.run should return 0 when the commit file exists and is valid`` () =
    Lint.run
        {
            CommitFile = Workspace.fixtures.``shortCommitOnly.txt``
            Config = None
        }
    |> _.Should().Be(0)
    |> ignore

    Lint.run
        {
            CommitFile = Workspace.fixtures.``shortCommitWithTag.txt``
            Config = None
        }
    |> _.Should().Be(0)
    |> ignore

    Lint.run
        {
            CommitFile = Workspace.fixtures.``shortCommitWithTags.txt``
            Config = None
        }
    |> _.Should().Be(0)
    |> ignore

    Lint.run
        {
            CommitFile = Workspace.fixtures.``commitWithBody.txt``
            Config = None
        }
    |> _.Should().Be(0)
    |> ignore

    Lint.run
        {
            CommitFile = Workspace.fixtures.``commitWithTagsAndBody.txt``
            Config = None
        }
    |> _.Should().Be(0)
    |> ignore

[<Test>]
let ``Lint.run works with relative file path for the commit file`` () =
    Lint.run
        {
            CommitFile = "../../../fixtures/shortCommitOnly.txt"
            Config = None
        }
    |> _.Should().Be(0)
    |> ignore

[<Test>]
let ``Lint.run works with relative file path for the config file`` () =
    Lint.run
        {
            CommitFile = Workspace.fixtures.``custom-type.txt``
            Config = Some "../../../fixtures/custom-config.json"
        }
    |> _.Should().Be(0)
    |> ignore

[<Test>]
let ``Lint.run should return 1 when the commit file exists and is invalid`` () =
    Lint.run
        {
            CommitFile = Workspace.fixtures.``invalidCommitMissingEmptyLineAfterShortCommit.txt``
            Config = None
        }
    |> _.Should().Be(1)
    |> ignore
