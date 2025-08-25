namespace Server

open System.Runtime.InteropServices
open Microsoft.AspNetCore.Builder
open Microsoft.AspNetCore.Http
open Microsoft.Extensions.DependencyInjection
open Microsoft.Extensions.Hosting
open Giraffe
open Shared // Reference the shared types

// P/Invoke binding for our C function remains the same.
module NativeDijkstra =
    [<DllImport("dijkstra.dll")>] // On Linux/macOS, use "./dijkstra.so"
    extern int find_shortest_path(int[] graph, int V, int src, int dest)

let pathHandler =
    fun (next: HttpFunc) (ctx: HttpContext) ->
        task {
            let! req = ctx.BindJsonAsync<PathRequest>()
            let V = req.AdjacencyMatrix.Length
            let graphFlat = req.AdjacencyMatrix |> List.concat |> Array.ofList
            let distance =
                NativeDijkstra.find_shortest_path(graphFlat, V, req.StartNode, req.EndNode)
            let response = {
                ShortestDistance = distance
                Message = if distance = -1 then "No path found." else "Path found."
            }
            return! json response next ctx
        }

let helloHandler = text "Hello, World from F# and Giraffe!"

let webApp =
    choose [
        GET >=> route "/hello" >=> helloHandler
        POST >=> route "/path" >=> pathHandler
    ]

let builder = WebApplication.CreateBuilder(args)

// Add Blazor services to host the Wasm app
builder.Services.AddRazorPages() |> ignore
builder.Services.AddServerSideBlazor() |> ignore

let app = builder.Build()

app.UseBlazorFrameworkFiles()
app.UseStaticFiles()
app.UseRouting()

// Mount our Giraffe API and the Blazor fallback route
app.UseEndpoints(fun endpoints ->
    endpoints.MapGiraffe(webApp)
    endpoints.MapFallbackToPage("/_Host")
)

app.Run()
