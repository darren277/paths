namespace Client

open Bolero

open Bolero.Remoting
open Bolero.Remoting.Client // <-- The missing line that enables 'this.Remote

open Bolero.Html

open Elmish

open Shared // Reference the shared types
open Client.Types
open Client.View
open Client.State


// TODO: Work in progress...
// One last compilation error right at the last line here.
// It has to do with conflicting `mkProgram` signatures from dependency packages.
type App() =
    inherit ProgramComponent<Model, Message>()

    override this.Program =
        let pathService = this.Remote<IPathService>()

        // Explicitly annotate the types to guide the compiler
        let initFn : unit -> Model * Cmd<Message> = init
        
        //let updateFn : Message -> Model -> Model * Cmd<Message> = update pathService
        let updateFn (msg: Message) (model: Model) =
            update pathService msg model
        
        //let viewFn : Model -> (Message -> unit) -> Node = view

        // Now, pass the explicitly typed functions to mkProgram
        //Program.mkProgram initFn updateFn viewFn
        //Program.mkProgram<Model, Message> init (update pathService) view
        Program.mkProgram init updateFn view
