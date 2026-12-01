open System.IO

let ids = File.ReadLines "./input.txt"

let uniqueIdsWithCount = ids |> Seq.countBy id

let sorted =
    uniqueIdsWithCount
    |> Seq.sortByDescending (fun (_, count) -> count)
    |> Seq.map (fun (id, _) -> id)

let top3 = sorted |> Seq.take 3
let multiplied = top3 |> Seq.map int |> Seq.fold (*) 1

print multiplied 
 
