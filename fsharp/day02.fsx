let waypoints = ['r', 1; 'o', 2; 'y', 3; 'g', 4; 'b', 5; 'v', 6] |> Map.ofList

let steps (s, e) =
  let s = waypoints |> Map.find s
  let e = waypoints |> Map.find e
  if e > s then e - s
  else e - s + 6

let solve1 (program: string) =
  program
  |> fun p -> p.ToCharArray()
  |> Array.pairwise
  |> Array.map steps
  |> Array.sum

System.IO.File.ReadAllText "inputs/day02.txt"
|> fun i -> i.Trim()
|> fun i -> $"r{i}"
|> solve1
