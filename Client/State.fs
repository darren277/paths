module Client.State

open Elmish

open System.Text.Json
open Client.Types
open Shared

// The initial state of our application.
let init () : Model * Cmd<Message> =
    // A default graph for the user to start with.
    let defaultMatrix = """[
    [0, 4, 0, 0, 0, 0, 0, 8, 0],
    [4, 0, 8, 0, 0, 0, 0, 11, 0],
    [0, 8, 0, 7, 0, 4, 0, 0, 2],
    [0, 0, 7, 0, 9, 14, 0, 0, 0],
    [0, 0, 0, 9, 0, 10, 0, 0, 0],
    [0, 0, 4, 14, 10, 0, 2, 0, 0],
    [0, 0, 0, 0, 0, 2, 0, 1, 6],
    [8, 11, 0, 0, 0, 0, 1, 0, 7],
    [0, 0, 2, 0, 0, 0, 6, 7, 0]
]"""
    ({
        MatrixInput = defaultMatrix
        StartNode = 0
        EndNode = 4
        Result = None
        IsLoading = false
    }, Cmd.none)


// UPDATE: The logic to update the state based on messages.
let update (pathService: IPathService) (msg: Message) (model: Model) : Model * Cmd<Message> =
    match msg with
    | SetMatrixInput value -> { model with MatrixInput = value }, Cmd.none
    | SetStartNode value ->
        let startNode = if System.String.IsNullOrWhiteSpace value then 0 else int value
        { model with StartNode = startNode }, Cmd.none
    | SetEndNode value ->
        let endNode = if System.String.IsNullOrWhiteSpace value then 0 else int value
        { model with EndNode = endNode }, Cmd.none
    | SubmitPathRequest ->
        let matrix = JsonSerializer.Deserialize<int list list> model.MatrixInput
        let request: PathRequest = {
            AdjacencyMatrix = matrix
            StartNode = model.StartNode
            EndNode = model.EndNode
        }
        
        let remoteCall () =
            pathService.findShortestPath request

        let cmd =
            Cmd.OfAsync.either
                remoteCall           // 1. The async function
                ()                   // 2. The argument for the function (unit)
                PathResponseReceived // 3. The success message
                PathRequestFailed    // 4. The error message

        { model with IsLoading = true; Result = None }, cmd

    | PathResponseReceived response ->
        // When we get a response, update the model and turn off 'loading'.
        { model with IsLoading = false; Result = Some response }, Cmd.none

    | PathRequestFailed ex ->
        // Handle the error if the API call fails
        printfn "API call failed: %s" ex.Message
        { model with IsLoading = false }, Cmd.none
