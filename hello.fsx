#r "nuget: Suave"
open Suave
open Suave.Filters
open Suave.Operators
open Suave.Successful

let app : WebPart =
  choose [
    GET >=> path "/" >=> OK "Hello from Suave apps"
    GET >=> pathScan "/hello/%s" (sprintf "Hello, %s. How are you?" >> OK)
    GET >=> OK "Default page"]
    
After changing the apps folder in the UI I shouldn't need to push again to trigger the app detection.
