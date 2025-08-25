namespace Client.Types

open Shared

// MODEL: Holds the application's state.
type Model = {
    // We'll use a string for the matrix input for easier editing in a textarea.
    MatrixInput: string
    StartNode: int
    EndNode: int
    // The result from the server, wrapped in an option type.
    Result: PathResponse option
    IsLoading: bool
}

// MESSAGE: Defines the actions that can change the state.
type Message =
    | SetMatrixInput of string
    | SetStartNode of string
    | SetEndNode of string
    | SubmitPathRequest
    | PathResponseReceived of PathResponse
    | PathRequestFailed of exn
