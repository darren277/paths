namespace Shared

open Bolero.Remoting

[<CLIMutable>]
type PathRequest = {
    AdjacencyMatrix: int list list
    StartNode: int
    EndNode: int
}

[<CLIMutable>]
type PathResponse = {
    ShortestDistance: int
    Message: string
}

// Contract that both client and server will use.
type IPathService =
    {
        findShortestPath: PathRequest -> Async<PathResponse>
    }
    interface IRemoteService with
        member this.BasePath = "/api/path"
