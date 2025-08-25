module Client.View

open Client.Types
open Bolero.Html

// VIEW: The function that renders the HTML UI based on the current model.
let view (model: Model) (dispatch: Message -> unit) =
    div {
        attr.``class`` "container mt-5"

        h1 { "F# Full-Stack Shortest Path Finder" }
        p { "This UI is written in F# and runs on WebAssembly in your browser." }
        p { "It calls a backend API also written in F#, which in turn calls a C function for the core logic." }

        hr

        div {
            attr.``class`` "mb-3"
            label { attr.``for`` "matrix-input"; attr.``class`` "form-label"; "Adjacency Matrix (JSON)" }
            textarea {
                attr.``class`` "form-control font-monospace"
                attr.id "matrix-input"
                attr.rows 12
                attr.value model.MatrixInput
                on.change (fun e -> dispatch (SetMatrixInput (e.Value :?> string)))
            }
        }

        div {
            attr.``class`` "row mb-3"
            div {
                attr.``class`` "col"
                label { attr.``for`` "start-node"; attr.``class`` "form-label"; "Start Node" }
                input {
                    attr.``type`` "number"; attr.``class`` "form-control"
                    attr.id "start-node"; attr.value model.StartNode
                    on.change (fun e -> dispatch (SetStartNode (e.Value :?> string)))
                }
            }
            div {
                attr.``class`` "col"
                label { attr.``for`` "end-node"; attr.``class`` "form-label"; "End Node" }
                input {
                    attr.``type`` "number"; attr.``class`` "form-control"
                    attr.id "end-node"; attr.value model.EndNode
                    on.change (fun e -> dispatch (SetEndNode (e.Value :?> string)))
                }
            }
        }

        button {
            attr.``class`` "btn btn-primary"
            on.click (fun _ -> dispatch SubmitPathRequest)

            let buttonContent =
                if model.IsLoading then
                    // If loading, the list contains a spinner and text.
                    [
                        span {
                            attr.``class`` "spinner-border spinner-border-sm"
                            // TODO: Won't work... attr.role "status"
                            // TODO: not sure if this will even work... attr.create "aria-hidden" "true"
                        }
                        text " Calculating..."
                    ]
                else
                    // If not loading, the list contains only text.
                    [ text "Find Shortest Path" ]
            
            for item in buttonContent do
                item
        }

        // Conditionally render the result section
        match model.Result with
        | Some result ->
            div {
                attr.``class`` "alert alert-success mt-4"
                h4 { attr.``class`` "alert-heading"; result.Message }
                p { $"Shortest Distance: {result.ShortestDistance}" }
            }
        | None -> empty()
    }
